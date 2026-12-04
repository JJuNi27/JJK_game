using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    public static partial class BlackFlashClaudeV12Validation
    {
        static readonly Rect Wide = new Rect(0, 0, 960, 540), Half = new Rect(0, 0, 480, 270);
        static readonly (string key, float yaw, float pitch, float close)[] Views = { ("player", 71, 16, .93f), ("street", 36, 24, 1), ("side", -12, 15, 1) };
        static readonly V12Candidate[] Main = { V12Candidate.A, V12Candidate.B, V12Candidate.C, V12Candidate.D, V12Candidate.E };
        static readonly V12Candidate[] Extra = { V12Candidate.Slow150, V12Candidate.Slow250, V12Candidate.SlowHalf, V12Candidate.SlowSame, V12Candidate.HoldSync, V12Candidate.HoldFree };

        static string Arg(string key, string fallback = null)
        {
            var args = Environment.GetCommandLineArgs();
            int at = Array.IndexOf(args, key);
            if (at >= 0 && at + 1 < args.Length) return args[at + 1];
            return fallback ?? throw new InvalidOperationException($"{key} 값이 필요합니다.");
        }

        static BlackFlashClaudeV12Profile Settings()
        {
            if (Environment.GetCommandLineArgs().Contains("-claudeResetProfile")) AssetDatabase.DeleteAsset(BlackFlashClaudeV12Profile.Path);
            return BlackFlashClaudeV12Profile.LoadOrCreate();
        }

        static BlackFlashClaudeV10Profile Sounds => BlackFlashClaudeV10Profile.Load();

        // 조정용 빠른 렌더: 적중 기준 실제 시각 프레임을 저장한다.
        public static void Quick()
        {
            string root = Arg("-claudeOut");
            var p = Settings();
            var only = Arg("-claudeOnly", "C,D,E").Split(',').Select(s => (V12Candidate)Enum.Parse(typeof(V12Candidate), s)).ToArray();
            foreach (var c in only)
            {
                using var v = new BlackFlashClaudeV12Preview(p, c);
                foreach (var view in Views)
                    for (int f = -2; f <= 24; f += 2)
                    {
                        BlackFlashCodexV7Validation.Read(v.Render(Wide, v.Clock.Contact(0) + f / 60f + .0005f, view.yaw, view.pitch, view.close), Path.Combine(root, $"{view.key}-{c}", $"{f + 2:D2}.png"));
                        if (view.key == "side") Debug.Log($"[CLAUDE-V12] {c} {f * 1000 / 60}ms core={v.Burst.CoreVertices} lines={v.Burst.Lines}/{v.Burst.LineVertices} reignite={v.Burst.Reignites} spark={v.SparkPulses}");
                    }
            }
        }

        public static void Capture()
        {
            string root = Arg("-claudeOut");
            string frames = Arg("-claudeFrames", Path.Combine(root, "frames"));
            var p = Settings();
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
                + EditorJsonUtility.ToJson(BlackFlashClaudeV10Profile.Load()) + EditorJsonUtility.ToJson(BlackFlashClaudeV11Profile.Load());
            string original = Sources();
            Check("GPU", SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null, $"{Application.unityVersion} {SystemInfo.graphicsDeviceType} {SystemInfo.graphicsDeviceName}");
            var player = Views[0];
            Color32[] At(BlackFlashClaudeV12Preview v, float wall) => Pixels(v.Render(Wide, wall, player.yaw, player.pitch, player.close));

            using (var a = new BlackFlashClaudeV12Preview(p, V12Candidate.A))
            using (var b = new BlackFlashClaudeV12Preview(p, V12Candidate.B))
            using (var c = new BlackFlashClaudeV12Preview(p, V12Candidate.C))
            using (var e = new BlackFlashClaudeV12Preview(p, V12Candidate.E))
            {
                float hit = a.Clock.Contact(0);
                Check("same-contact-moment", new[] { b, c, e }.All(x => Mathf.Abs(x.Clock.Contact(0) - hit) < .001f), $"적중 실제 시각 {hit:0.000}s, 모든 후보 동일");
                // 적중 전에는 모든 후보가 같은 화면이다(전조·지연 없음).
                int before = Enumerable.Range(1, 12).Max(i => new[] { b, c, e }.Max(x => Difference(At(a, hit - i / 60f + .0005f), At(x, hit - i / 60f + .0005f), 0)));
                Check("no-wait-before-hit", before == 0, $"적중 전 12프레임 최대 차이 {before}px");
                // 적중 첫 프레임에 VFX·모의 피해·소리가 함께 시작된다.
                foreach (var x in new[] { a, b, e })
                {
                    x.Render(Half, hit + .0005f, player.yaw, player.pitch, player.close);
                    float age = x.View.EffectAge;
                    var mix = x.Clock.Mix(Sounds, hit - .05f, hit + .05f);
                    float loudBefore = mix.Take(Mathf.RoundToInt(.049f * V10Sound.Rate)).Max(Mathf.Abs), loudAfter = mix.Skip(Mathf.RoundToInt(.05f * V10Sound.Rate)).Take(480).Max(Mathf.Abs);
                    Check($"{Name(x)}-simultaneous", age >= 0 && age < .002f && x.Clock.MockHealth(hit - .0001f) == V12Clock.MockMaxHealth && x.Clock.MockHealth(hit) < V12Clock.MockMaxHealth && loudBefore == 0 && loudAfter > .05f,
                        $"적중 +0.5ms: VFX 경과 {age * 1000:0.0}ms, 모의 피해 감소, 소리 시작 (직전 최대 {loudBefore:0.000}, 직후 {loudAfter:0.000})");
                }
                // 감속은 자세에만. B의 VFX 시계는 A와 같고, 자세 시계만 느리다. 완전 정지는 없다.
                float minStep = float.MaxValue, effectGap = 0;
                for (int i = 0; i < 24; i++)
                {
                    float t0 = hit + i / 60f, t1 = t0 + 1 / 60f;
                    minStep = Mathf.Min(minStep, (b.Clock.Pose(t1) - b.Clock.Pose(t0)) * 60);
                    effectGap = Mathf.Max(effectGap, Mathf.Abs(b.Clock.Effect(t0) - a.Clock.Effect(t0)));
                }
                Check("B-pose-slows-not-stops", minStep >= p.slowFloor * .95f && minStep < .5f, $"적중 후 400ms 동안 프레임당 최소 자세 진행 {minStep:0.000}배 (0이면 정지)");
                Check("B-effect-real-time", effectGap < 1e-4f, $"B와 A의 VFX 시계 최대 차이 {effectGap * 1000:0.000}ms");
                float debt = (a.Clock.Pose(hit + .5f) - b.Clock.Pose(hit + .5f)) * 1000;
                Check("B-recovers", Mathf.Abs(b.Clock.PoseSpeed(hit + p.slowLength + .001f) - 1) < 1e-4f && debt > 0 && debt < p.slowLength * 1000, $"감속 {p.slowLength * 1000:0}ms 뒤 정상 속도, 자세 누적 지연 {debt:0}ms");
                // 연속 프레임은 항상 달라진다(형태 유지 중에도 VFX 전체가 멈추지 않는다).
                foreach (var x in new[] { b, c, e })
                {
                    var frames2 = Enumerable.Range(0, 16).Select(i => At(x, hit + i / 60f + .0005f)).ToArray();
                    int still = Enumerable.Range(1, frames2.Length - 1).Min(i => Difference(frames2[i - 1], frames2[i], 4));
                    Check($"{Name(x)}-never-frozen", still > 400, $"적중 후 16프레임에서 이웃 프레임 최소 차이 {still}px");
                }
                var seek = At(e, hit + .117f);
                At(e, hit + 1); At(e, hit - .4f);
                Check("reverse-seek", Difference(seek, At(e, hit + .117f), 0) == 0, "");
            }
            // 그림 교체: 엇갈림은 조각마다 다른 프레임에 바뀌고, 동시는 한꺼번에, 연속은 매 프레임 바뀐다.
            foreach (var (candidate, expect) in new[] { (V12Candidate.C, "stagger"), (V12Candidate.HoldSync, "sync"), (V12Candidate.HoldFree, "free") })
            {
                using var v = new BlackFlashClaudeV12Preview(p, candidate);
                float hit = v.Clock.Contact(0);
                var rows = new List<(int changed, int both)>();
                float[] last = null;
                for (int i = 0; i < 12; i++)
                {
                    v.Render(Half, hit + i / 60f + .0005f, player.yaw, player.pitch, player.close);
                    var now = v.Burst.Keys.ToArray();
                    if (last != null) rows.Add((now.Where((k, j) => !float.IsNaN(k) && !float.IsNaN(last[j]) && Mathf.Abs(k - last[j]) > 1e-5f).Count(), now.Where((k, j) => !float.IsNaN(k) && !float.IsNaN(last[j])).Count()));
                    last = now;
                }
                var full = rows.Where(r => r.both >= 3).ToList();
                int moments = full.Count(r => r.changed > 0);
                // 엇갈림: 세 조각 이상 살아 있을 때 한꺼번에 바뀌는 순간이 없다. 동시: 바뀔 때는 모두 함께. 연속: 매 프레임 바뀐다.
                bool ok = expect == "stagger" ? full.All(r => r.changed < r.both) && moments >= 4
                    : expect == "sync" ? full.All(r => r.changed == 0 || r.changed == r.both) && moments <= 3
                    : full.All(r => r.changed == r.both);
                Check($"hold-{expect}", ok, $"200ms 동안 프레임별 교체 조각/살아 있는 조각 {string.Join(" ", rows.Select(r => $"{r.changed}/{r.both}"))}");
            }
            using (var chainA = new BlackFlashClaudeV12Preview(p, V12Candidate.A, true))
            using (var chainE = new BlackFlashClaudeV12Preview(p, V12Candidate.E, true))
            {
                float gapA = (chainA.Clock.Contact(1) - chainA.Clock.Contact(0)) * 1000, gapE = (chainE.Clock.Contact(1) - chainE.Clock.Contact(0)) * 1000;
                Check("chain-second-hit", gapE > gapA && chainE.Clock.MockHealth(chainE.Clock.Contact(1)) < chainE.Clock.MockHealth(chainE.Clock.Contact(1) - .001f),
                    $"두 적중 간격 A {gapA:0}ms → E {gapE:0}ms (+{gapE - gapA:0}ms). 레퍼런스 영상의 흑섬 뒤 간격 증가 +233/+267ms");
            }

            // 프레임·소리·시간표
            var timeline = new List<string> { "candidate,chain,frame,wall_ms_from_hit,pose_speed,pose_ms_from_hit,effect_ms_from_hit,mock_health,victim_x" };
            bool frames3 = !Environment.GetCommandLineArgs().Contains("-claudeChecksOnly");
            if (frames3) foreach (var c in Main) Record(frames, p, timeline, c, false, Views);
            if (frames3)
            {
                foreach (var c in Extra) Record(frames, p, timeline, c, false, Views.Take(2));
                foreach (var c in new[] { V12Candidate.A, V12Candidate.B, V12Candidate.E }) Record(frames, p, timeline, c, true, Views.Take(1));
                File.WriteAllLines(Path.Combine(root, "timeline.csv"), timeline);
                Measure(Path.Combine(root, "measure"), p);
            }

            Check("window", BlackFlashClaudeV12Window.Smoke() == $"{BlackFlashClaudeV12Window.Names.Length}/{BlackFlashClaudeV12Window.Names.Length}", BlackFlashClaudeV12Window.Smoke());
            Check("isolated", Time.timeScale == scale && EditorSceneManager.GetActiveScene() == scene, $"timeScale={Time.timeScale}");
            Check("source-profiles-untouched", original == Sources(), "V9·Timing·V10·V11 설정 에셋 값 비교");
            Check("resource-cleanup", Owned() == owned, $"before={owned}, after={Owned()}");
            File.WriteAllText(Path.Combine(root, "profile.json"), EditorJsonUtility.ToJson(p, true));
            File.WriteAllLines(Path.Combine(root, "results.txt"), report.Prepend($"{report.Count - errors} PASS / {errors} FAIL"));
            foreach (string line in report) Debug.Log("[CLAUDE-V12] " + line);
            if (errors > 0) throw new InvalidOperationException($"검수 실패 {errors}개");
        }

        static void Record(string frames, BlackFlashClaudeV12Profile p, List<string> timeline, V12Candidate c, bool chain, IEnumerable<(string key, float yaw, float pitch, float close)> views)
        {
            using var v = new BlackFlashClaudeV12Preview(p, c, chain);
            float hit = v.Clock.Contact(0), start = hit - 20 / 60f, end = v.Clock.Contact(v.Clock.wall.Length - 1) + 1f;
            int count = Mathf.CeilToInt((end - start) * 60);
            string name = chain ? c + "-chain" : c.ToString();
            foreach (var view in views)
            {
                string folder = Path.Combine(frames, view.key, name);
                for (int i = 0; i < count; i++)
                    BlackFlashCodexV7Validation.Read(v.Render(Wide, start + i / 60f + .0005f, view.yaw, view.pitch, view.close), Path.Combine(folder, $"{i:D4}.png"));
                File.WriteAllBytes(Path.Combine(folder, "mix.wav"), V10Sound.Wav(v.Clock.Mix(Sounds, start, start + count / 60f)));
                File.WriteAllText(Path.Combine(folder, "hit.txt"), string.Join(" ", v.Clock.wall.Select(w => ((w - start) * 1000).ToString("F1", CultureInfo.InvariantCulture))));
            }
            for (int i = 0; i < count; i++)
            {
                float t = start + i / 60f + .0005f;
                var torso = V12Clock.Sample(v.Clock.motion, v.Clock.Effect(t)).dummy[0];
                timeline.Add(FormattableString.Invariant($"{c},{chain},{i},{(t - hit) * 1000:F1},{v.Clock.PoseSpeed(t):F3},{(v.Clock.Pose(t) - v.Clock.source.contacts[0].time) * 1000:F1},{(v.Clock.Effect(t) - v.Clock.motion.contacts[0].time) * 1000:F1},{v.Clock.MockHealth(t):F0},{torso.position.x:F3}"));
            }
        }

        static string Name(BlackFlashClaudeV12Preview v) => v.Slow ? v.Network ? "E" : "B" : v.Network ? "D" : v.Core ? "C" : "A";

        // 480x270 화면 색과 가시 본체 마스크(Codex 측정과 같은 형식). V11 Fill은 300ms 지연 뒤 폭발 기준.
        public static void Measure() => Measure(Path.Combine(Arg("-claudeOut"), "measure"), Settings());

        static void Measure(string root, BlackFlashClaudeV12Profile p)
        {
            int[] ms = { 17, 33, 50, 67, 100, 133, 167, 200, 250 };
            foreach (var c in new[] { V12Candidate.A, V12Candidate.C, V12Candidate.D, V12Candidate.HoldSync })
            {
                using var v = new BlackFlashClaudeV12Preview(p, c);
                v.View.CameraImpulse = false;
                Export(Path.Combine(root, c.ToString()), v.View, ms, v.Clock.Contact(0), t => v.Render(Half, t.wall, t.yaw, t.pitch, t.close), view => v.ScreenPoint(v.Clock.motion.contacts[0].point, 480f / 270, view.yaw, view.pitch, view.close));
            }
            using var fill = new BlackFlashClaudeV11Preview(BlackFlashClaudeV11Profile.LoadOrCreate(), V11Candidate.Fill);
            fill.View.CameraImpulse = false;
            Export(Path.Combine(root, "V11-Fill"), fill.View, ms, fill.Line.Explosion(0), t => fill.Render(Half, t.wall, t.yaw, t.pitch, t.close), view => fill.ScreenPoint(fill.Line.motion.contacts[0].point, 480f / 270, view.yaw, view.pitch, view.close));
        }

        static void Export(string root, BlackFlashV9TimingPreview layers, int[] ms, float hit, Func<(float wall, float yaw, float pitch, float close), Texture> render, Func<(string key, float yaw, float pitch, float close), Vector2> point)
        {
            foreach (var view in Views)
            {
                foreach (int m in ms)
                {
                    BlackFlashCodexV7Validation.Read(render((hit + m / 1000f + .0005f, view.yaw, view.pitch, view.close)), Path.Combine(root, view.key, "color", $"{m:D3}.png"));
                    BlackFlashCodexV7Validation.Read(layers.Visible, Path.Combine(root, view.key, "mask", $"{m:D3}.png"));
                }
                var at = point(view);
                File.WriteAllText(Path.Combine(root, view.key, "impact.txt"), FormattableString.Invariant($"{at.x * 480:F1} {at.y * 270:F1}"));
            }
        }

        static Color32[] Pixels(Texture t) => BlackFlashCodexV7Validation.Read(t);

        static int Difference(Color32[] a, Color32[] b, int threshold)
        {
            int n = 0;
            for (int i = 0; i < a.Length; i++)
                if (Mathf.Abs(a[i].r - b[i].r) > threshold || Mathf.Abs(a[i].g - b[i].g) > threshold || Mathf.Abs(a[i].b - b[i].b) > threshold) n++;
            return n;
        }

        static int Owned() => Resources.FindObjectsOfTypeAll<Mesh>().Count(m => Ours(m.name)) + Resources.FindObjectsOfTypeAll<RenderTexture>().Count(t => Ours(t.name))
            + Resources.FindObjectsOfTypeAll<GameObject>().Count(g => Ours(g.name)) + Resources.FindObjectsOfTypeAll<Material>().Count(m => Ours(m.name));

        static bool Ours(string name) => name.StartsWith("V9 Timing ", StringComparison.Ordinal) || name.StartsWith("CLAUDE-V", StringComparison.Ordinal);
    }
}
