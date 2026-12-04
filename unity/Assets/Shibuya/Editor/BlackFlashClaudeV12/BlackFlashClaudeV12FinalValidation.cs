using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    // 최종 프리셋(E + 150ms + VFX 같은 배율 + 엇갈림)의 조합 검증과 검수 프레임.
    public static partial class BlackFlashClaudeV12Validation
    {
        public static void FinalCapture()
        {
            string root = Arg("-claudeOut");
            string frames = Arg("-claudeFrames", Path.Combine(root, "frames"));
            var p = Settings();
            var final = BlackFlashClaudeV12Profile.LoadFinalOrCreate();
            var report = new List<string>();
            int errors = 0;
            void Check(string key, bool ok, string value)
            {
                report.Add($"{(ok ? "PASS" : "FAIL")} {key} {value}");
                if (!ok) errors++;
            }
            var scene = EditorSceneManager.GetActiveScene();
            float scale = Time.timeScale;
            int owned = Owned();
            string Sources() => EditorJsonUtility.ToJson(BlackFlashClaudeV9Profile.Load()) + EditorJsonUtility.ToJson(BlackFlashV9TimingProfile.Load())
                + EditorJsonUtility.ToJson(BlackFlashClaudeV10Profile.Load()) + EditorJsonUtility.ToJson(BlackFlashClaudeV11Profile.Load()) + EditorJsonUtility.ToJson(p);
            string original = Sources();
            Check("GPU", SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null, $"{Application.unityVersion} {SystemInfo.graphicsDeviceType} {SystemInfo.graphicsDeviceName}");

            // QA 에셋과 다른 값은 감속 길이와 VFX 추종 두 개뿐이어야 한다.
            var differences = new List<string>();
            using (var left = new SerializedObject(p))
            using (var right = new SerializedObject(final))
            {
                var field = left.GetIterator();
                for (bool enter = true; field.NextVisible(enter); enter = false)
                    if (field.name != "m_Script" && !SerializedProperty.DataEquals(field, right.FindProperty(field.name))) differences.Add(field.name);
            }
            Check("preset-values", final.slow && final.core && final.network && Mathf.Approximately(final.slowLength, .15f) && Mathf.Approximately(final.effectFollow, 1)
                && final.holdMode == V12Hold.Stagger && differences.SequenceEqual(new[] { "slowLength", "effectFollow" }), $"QA 에셋과 다른 항목: {string.Join(", ", differences)}");

            var view = Views[0];
            Color32[] At(BlackFlashClaudeV12Preview v, float wall) => Pixels(v.Render(Wide, wall, view.yaw, view.pitch, view.close));

            foreach (bool chain in new[] { false, true })
            {
                string tag = chain ? "chain" : "single";
                using var a = new BlackFlashClaudeV12Preview(p, V12Candidate.A, chain);
                using var d = new BlackFlashClaudeV12Preview(p, V12Candidate.D, chain);
                using var f = new BlackFlashClaudeV12Preview(p, V12Candidate.Final, chain);
                float hit = f.Clock.Contact(0);
                if (!chain)
                {
                    int before = Enumerable.Range(1, 12).Max(i => Difference(At(a, hit - i / 60f + .0005f), At(f, hit - i / 60f + .0005f), 0));
                    Check("no-wait-before-hit", before == 0 && Mathf.Abs(a.Clock.Contact(0) - hit) < .001f, $"적중 전 12프레임 V9와 최대 차이 {before}px, 적중 시각 {hit:0.000}s 동일");
                }
                for (int i = 0; i < f.Clock.wall.Length; i++)
                {
                    float at = f.Clock.Contact(i);
                    f.Render(Half, at + .0005f, view.yaw, view.pitch, view.close);
                    float age = f.View.EffectAge;
                    var mix = f.Clock.Mix(Sounds, at - .05f, at + .05f);
                    float loudAfter = mix.Skip(Mathf.RoundToInt(.05f * V10Sound.Rate)).Take(480).Max(Mathf.Abs);
                    Check($"{tag}-hit{i + 1}-simultaneous", age >= 0 && age < .002f && f.Clock.MockHealth(at) < f.Clock.MockHealth(at - .001f) && loudAfter > .05f,
                        $"적중 +0.5ms: VFX 경과 {age * 1000:0.0}ms, 모의 피해 감소, 소리 최대 {loudAfter:0.000}");
                }
                // Same: 자세 시계와 VFX 시계가 한 몸이다.
                float gap = Enumerable.Range(0, 1500).Max(i =>
                {
                    float t = hit + i / 1000f;
                    return Mathf.Abs((f.Clock.Pose(t) - f.Clock.source.contacts[0].time) - (f.Clock.Effect(t) - f.Clock.motion.contacts[0].time));
                });
                Check($"{tag}-same-clock", gap < .001f, $"자세와 VFX 경과 최대 차이 {gap * 1000:0.000}ms");
                // 최종 화면 = 감속 없는 D 화면을 시간만 늘린 것. 형태 유지·소멸·잔류가 따로 놀지 않는지 확인한다.
                int worst = 0;
                float last = f.Clock.Contact(f.Clock.wall.Length - 1);
                var samples = new List<float> { .0005f, .033f, .067f, .1f, .15f, .2f, .25f, .33f, .45f, .7f }.Select(x => hit + x).ToList();
                if (chain) samples.AddRange(new[] { .0005f, .067f, .15f, .25f, .45f }.Select(x => last + x));
                foreach (float t in samples) worst = Mathf.Max(worst, Difference(At(f, t), At(d, d.Clock.Wall(f.Clock.Effect(t))), 8));
                Check($"{tag}-equals-D-time-warped", worst < 600, $"{samples.Count}개 시각에서 최대 {worst}px / {960 * 540}px 차이 (임계 8)");
                var stills = Enumerable.Range(0, 24).Select(i => At(f, hit + i / 60f + .0005f)).ToArray();
                int still = Enumerable.Range(1, stills.Length - 1).Min(i => Difference(stills[i - 1], stills[i], 4));
                Check($"{tag}-never-frozen", still > 400, $"적중 후 24프레임에서 이웃 프레임 최소 차이 {still}px");
                if (chain)
                {
                    float gapA = (a.Clock.Contact(1) - a.Clock.Contact(0)) * 1000, gapF = (last - hit) * 1000;
                    Check("chain-gap", gapF > gapA && gapF - gapA < final.slowLength * 1000, $"두 적중 간격 V9 {gapA:0}ms → 최종 {gapF:0}ms (+{gapF - gapA:0}ms)");
                    continue;
                }
                float debt = (a.Clock.Pose(hit + .5f) - f.Clock.Pose(hit + .5f)) * 1000;
                Check("recovers", Mathf.Abs(f.Clock.PoseSpeed(hit + final.slowLength + .001f) - 1) < 1e-4f && debt > 0 && debt < final.slowLength * 1000,
                    $"150ms 뒤 정상 속도, 누적 지연 {debt:0}ms, 최저 속도 {Enumerable.Range(0, 150).Min(i => f.Clock.PoseSpeed(hit + i / 1000f)):0.00}배");
                var seek = At(f, hit + .117f);
                At(f, hit + 1); At(f, hit - .4f);
                Check("reverse-seek", Difference(seek, At(f, hit + .117f), 0) == 0, "");
                // 엇갈림: 세 조각 이상 살아 있을 때 한 프레임에 모두 바뀌는 순간이 없다.
                var rows = new List<(int changed, int both)>();
                float[] previous = null;
                for (int i = 0; i < 18; i++)
                {
                    f.Render(Half, hit + i / 60f + .0005f, view.yaw, view.pitch, view.close);
                    var now = f.Burst.Keys.ToArray();
                    if (previous != null) rows.Add((now.Where((k, j) => !float.IsNaN(k) && !float.IsNaN(previous[j]) && Mathf.Abs(k - previous[j]) > 1e-5f).Count(), now.Where((k, j) => !float.IsNaN(k) && !float.IsNaN(previous[j])).Count()));
                    previous = now;
                }
                var full = rows.Where(r => r.both >= 3).ToList();
                Check("hold-stagger", full.All(r => r.changed < r.both) && full.Count(r => r.changed > 0) >= 4, $"프레임별 교체 조각/살아 있는 조각 {string.Join(" ", rows.Select(r => $"{r.changed}/{r.both}"))}");
            }

            // 형태 유지·소멸·잔류가 실제 시간으로 언제 끝나는지. A(V9), D(감속 없음), E(200ms·VFX 실제 시간), 최종.
            var timing = new List<string> { "candidate,chain,hit,first_swap_ms,fragments_gone_ms,network_on_ms,network_gone_ms,core_mesh_gone_ms,ink_gone_ms" };
            var ends = new Dictionary<string, (float fragments, float network, float ink)>();
            foreach (bool chain in new[] { false, true })
                foreach (var c in new[] { V12Candidate.A, V12Candidate.D, V12Candidate.E, V12Candidate.Final })
                {
                    using var v = new BlackFlashClaudeV12Preview(p, c, chain);
                    for (int h = 0; h < v.Clock.wall.Length; h++)
                    {
                        float hit = v.Clock.Contact(h), until = h + 1 < v.Clock.wall.Length ? v.Clock.Contact(h + 1) - hit : 1.4f;
                        float fragments = -1, networkOn = -1, networkOff = -1, mesh = -1, ink = -1, swap = -1;
                        float[] first = null;
                        for (int m = 0; m * .004f < until; m++)
                        {
                            float since = m * .004f;
                            v.Render(Half, hit + since + .0005f, view.yaw, view.pitch, view.close);
                            var burst = v.Burst;
                            // 연속 흑섬의 두 번째 타격은 형태 수치를 따로 읽지 않고 화면 잉크만 본다.
                            if (h == 0)
                            {
                                var keys = burst.Keys.ToArray();
                                first ??= keys;
                                if (swap < 0 && keys.Where((k, j) => !float.IsNaN(k) && !float.IsNaN(first[j]) && Mathf.Abs(k - first[j]) > 1e-5f).Any()) swap = since * 1000;
                                if (burst.Drawings.Any(x => x >= 0)) fragments = since * 1000;
                                if (burst.Lines > 0) { if (networkOn < 0) networkOn = since * 1000; networkOff = since * 1000; }
                                if (burst.CoreVertices > 0) mesh = since * 1000;
                            }
                            if (Pixels(v.View.Visible).Any(x => x.r > 16 || x.g > 16 || x.b > 16)) ink = since * 1000;
                        }
                        timing.Add(FormattableString.Invariant($"{c},{chain},{h + 1},{swap:F0},{fragments:F0},{networkOn:F0},{networkOff:F0},{mesh:F0},{ink:F0}"));
                        if (!chain) ends[c.ToString()] = (fragments, networkOff, ink);
                        if (chain && c == V12Candidate.Final) report.Add($"INFO chain-hit{h + 1}-ink 마지막 잉크 적중+{ink:0}ms (다음 적중까지 {until * 1000:0}ms)");
                    }
                }
            File.WriteAllLines(Path.Combine(root, "timing.csv"), timing);
            var fin = ends["Final"];
            var plain = ends["D"];
            using (var f = new BlackFlashClaudeV12Preview(p, V12Candidate.Final))
            {
                float lag = (f.Clock.Wall(f.Clock.motion.contacts[0].time + 1) - f.Clock.Contact(0) - 1) * 1000;
                Check("lifetime-stretch", fin.network - plain.network > 0 && fin.network - plain.network <= lag + 8 && fin.ink - plain.ink >= 0 && fin.ink - plain.ink <= lag + 8,
                    $"D 대비 균열망 소멸 +{fin.network - plain.network:0}ms, 마지막 잉크 +{fin.ink - plain.ink:0}ms, 중심 파열 소멸 {plain.fragments:0}→{fin.fragments:0}ms (감속 누적 지연 {lag:0}ms)");
                Check("residue-ends", fin.ink >= 0 && fin.ink < 1390 && f.Clock.Contact(0) + fin.ink / 1000 < f.Clock.End, $"마지막 잉크 적중+{fin.ink:0}ms, 검수 재생 끝 적중+{(f.Clock.End - f.Clock.Contact(0)) * 1000:0}ms");
            }

            var timeline = new List<string> { "candidate,chain,frame,wall_ms_from_hit,pose_speed,pose_ms_from_hit,effect_ms_from_hit,mock_health,victim_x" };
            if (!Environment.GetCommandLineArgs().Contains("-claudeChecksOnly"))
            {
                Record(frames, p, timeline, V12Candidate.A, false, Views.Take(1));
                Record(frames, p, timeline, V12Candidate.Final, false, Views.Take(1));
                Record(frames, p, timeline, V12Candidate.Final, true, Views.Take(1));
                File.WriteAllLines(Path.Combine(root, "timeline.csv"), timeline);
            }

            Check("window", BlackFlashClaudeV12Window.Smoke() == $"{BlackFlashClaudeV12Window.Names.Length}/{BlackFlashClaudeV12Window.Names.Length}", BlackFlashClaudeV12Window.Smoke());
            Check("isolated", Time.timeScale == scale && EditorSceneManager.GetActiveScene() == scene, $"timeScale={Time.timeScale}");
            Check("source-profiles-untouched", original == Sources(), "V9·Timing·V10·V11·V12 QA 설정 에셋 값 비교");
            Check("resource-cleanup", Owned() == owned, $"before={owned}, after={Owned()}");
            File.WriteAllText(Path.Combine(root, "profile.json"), EditorJsonUtility.ToJson(final, true));
            File.WriteAllLines(Path.Combine(root, "results.txt"), report.Prepend($"{report.Count(l => l.StartsWith("PASS"))} PASS / {errors} FAIL"));
            foreach (string line in report) Debug.Log("[CLAUDE-V12] " + line);
            if (errors > 0) throw new InvalidOperationException($"검수 실패 {errors}개");
        }
    }
}
