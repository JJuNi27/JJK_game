using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    public static class BlackFlashClaudeV10Validation
    {
        static readonly Rect Wide = new Rect(0, 0, 960, 540);
        internal const float Lead = 32 / 60f;
        static readonly (float yaw, float pitch, float close) Side = (-12, 15, 1), Player = (71, 16, .93f), Street = (36, 24, 1);

        static string Out()
        {
            var args = Environment.GetCommandLineArgs();
            int at = Array.IndexOf(args, "-claudeOut");
            if (at < 0 || at + 1 >= args.Length) throw new InvalidOperationException("-claudeOut 폴더가 필요합니다.");
            return args[at + 1];
        }

        static BlackFlashClaudeV10Profile Settings()
        {
            if (Environment.GetCommandLineArgs().Contains("-claudeResetProfile"))
                AssetDatabase.DeleteAsset(BlackFlashClaudeV10Profile.Path);
            return BlackFlashClaudeV10Profile.LoadOrCreate();
        }

        // 조정용 빠른 렌더
        public static void Quick()
        {
            string root = Out();
            var p = Settings();
            foreach (var (key, view) in new[] { ("side", Side), ("player", Player), ("street", Street) })
                foreach (var c in new[] { V10Candidate.E, V10Candidate.F })
                {
                    using var v = new BlackFlashClaudeV10Preview(p, c, false);
                    foreach (int f in new[] { -16, -6, 0, 12, 15, 18, 22, 26, 29, 30, 31, 34, 37, 42, 48, 56 })
                        BlackFlashCodexV7Validation.Read(v.Render(Wide, v.Line.touch[0] + f / 60f + .0005f, view.yaw, view.pitch, view.close),
                            Path.Combine(root, $"{key}-{c}", $"{f + 100:D3}.png"));
                    if (key != "side") continue;
                    foreach (int f in new[] { -8, -5, -3, -2, -1, 0, 11, 15, 18, 20, 23, 29, 30, 32, 34, 37 })
                    {
                        v.View.ActorsOnly = c == V10Candidate.E;
                        BlackFlashCodexV7Validation.Read(v.Render(Wide, v.Line.touch[0] + f / 60f + .0005f, view.yaw, view.pitch, .38f), Path.Combine(root, $"zoom-{c}", $"{f + 100:D3}.png"));
                    }
                }
        }

        public static void WindowSmoke() => Debug.Log("[CLAUDE-V10] 창 검사 " + BlackFlashClaudeV10Window.Smoke());

        public static void Capture()
        {
            string root = Out();
            var p = Settings();
            var report = new List<string>();
            int errors = 0;
            void Check(string key, bool ok, string value)
            {
                report.Add($"{(ok ? "PASS" : "FAIL")} {key} {value}");
                if (!ok) errors++;
            }
            float scale = Time.timeScale;
            var scene = EditorSceneManager.GetActiveScene();
            int owned = Owned();
            string original = EditorJsonUtility.ToJson(BlackFlashClaudeV9Profile.Load()) + EditorJsonUtility.ToJson(BlackFlashV9TimingProfile.Load());

            Check("GPU", SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null, $"{Application.unityVersion} {SystemInfo.graphicsDeviceType} {SystemInfo.graphicsDeviceName}");

            // 기준 화면: 기존 Timing 프리뷰의 A(V9)와 C(사용자가 검수한 Timing QA)
            int[] phases = { -10, 0, 1, 3, 6, 8, 12, 18, 26, 40, 55 };
            var solo = BlackFlashV9TimingStage.Load(false);
            float first = solo.contacts[0].time;
            var baseV9 = new List<Color32[]>();
            var baseTiming = new List<Color32[]>();
            using (var old = new BlackFlashV9TimingPreview(BlackFlashClaudeV9Profile.Load(), BlackFlashClaudeV6Profile.Load(), BlackFlashV9TimingProfile.Load(), solo))
                foreach (var (store, options) in new[] { (baseV9, BlackFlashV9TimingBatch.Base), (baseTiming, BlackFlashV9TimingBatch.Hold) })
                {
                    old.Options = options;
                    foreach (int f in phases) store.Add(Pixels(old.Render(Wide, first + f / 60f + .0005f, Side.yaw, Side.pitch, 2)));
                }
            // V9 시간표 비교는 자세 보정을 끈 원본 기록으로 한다.
            var raw = UnityEngine.Object.Instantiate(p);
            raw.hideFlags = HideFlags.HideAndDontSave;
            raw.alignContact = false;
            // 대조군: 원본 V9의 시각만 부동소수 최소 단위(±1, ±2칸) 옮겼을 때 생기는 차이. 시간을 옮긴 후보가 피할 수 없는 계산 오차다.
            int noise = 0;
            using (var old = new BlackFlashV9TimingPreview(BlackFlashClaudeV9Profile.Load(), BlackFlashClaudeV6Profile.Load(), BlackFlashV9TimingProfile.Load(), solo) { Options = BlackFlashV9TimingBatch.Base })
                for (int i = 0; i < phases.Length; i++)
                    foreach (int step in new[] { -2, -1, 1, 2 })
                    {
                        float t = first + phases[i] / 60f + .0005f;
                        t = BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(t) + step);
                        noise = Mathf.Max(noise, Difference(baseV9[i], Pixels(old.Render(Wide, t, Side.yaw, Side.pitch, 2)), 2));
                    }
            int Parity(V10Candidate c, List<Color32[]> expected, int from, int threshold)
            {
                int diff = 0;
                using var v = new BlackFlashClaudeV10Preview(raw, c, false);
                for (int i = 0; i < phases.Length; i++)
                    if (phases[i] >= from) diff = Mathf.Max(diff, Difference(expected[i], Pixels(v.Render(Wide, v.Line.Explosion(0) + phases[i] / 60f + .0005f, Side.yaw, Side.pitch)), threshold));
                return diff;
            }
            Check("A-equals-V9", Parity(V10Candidate.A, baseV9, -99, 0) == 0, $"samples={phases.Length}, 픽셀 차이 0 기준");
            Check("B-equals-TimingQA", Parity(V10Candidate.B, baseTiming, -99, 0) == 0, $"samples={phases.Length}, 픽셀 차이 0 기준");
            foreach (var c in new[] { V10Candidate.C, V10Candidate.D, V10Candidate.E, V10Candidate.F })
            {
                int diff = Parity(c, baseV9, 0, 2);
                Check($"{c}-explosion-equals-V9-timeline", diff <= noise, $"폭발 기준 같은 시각 비교, 8비트 채널차 3 이상 최대 {diff}px / 원본 V9 자체의 부동소수 오차 {noise}px / 전체 518400px");
            }

            UnityEngine.Object.DestroyImmediate(raw);

            // 정적 구간: E는 무대 렌더와 같고 프레임끼리도 같아야 한다.
            using (var v = new BlackFlashClaudeV10Preview(p, V10Candidate.E, false))
            {
                float touch = v.Line.touch[0];
                v.View.ActorsOnly = true;
                var still = Pixels(v.Render(Wide, touch + .0005f, Side.yaw, Side.pitch));
                v.View.ActorsOnly = false;
                int vfx = 0, moved = 0;
                Color32[] one = null;
                for (int f = 0; f < 30; f++)
                {
                    var now = Pixels(v.Render(Wide, touch + f / 60f + .0005f, Side.yaw, Side.pitch));
                    one ??= now;
                    vfx = Mathf.Max(vfx, Difference(still, now, 2));
                    moved = Mathf.Max(moved, Difference(one, now, 0));
                }
                Check("E-silence-has-no-VFX", vfx == 0, $"30프레임, 캐릭터만 렌더와 최대 차이 {vfx}px");
                Check("E-silence-is-frozen", moved == 0, $"30프레임 사이 최대 차이 {moved}px");
                var boom = Pixels(v.Render(Wide, v.Line.Explosion(0) + .0005f + 1 / 60f, Side.yaw, Side.pitch));
                Check("E-explosion-starts-on-event", Difference(still, boom, 8) > Wide.width * Wide.height * .3f, $"폭발 다음 프레임에 {Difference(still, boom, 8)}px 변화");
                var a = Pixels(v.Render(Wide, v.Line.Explosion(0) + .117f, Side.yaw, Side.pitch));
                Pixels(v.Render(Wide, v.Line.End, Side.yaw, Side.pitch));
                Pixels(v.Render(Wide, 0, Side.yaw, Side.pitch));
                Check("reverse-seek", Difference(a, Pixels(v.Render(Wide, v.Line.Explosion(0) + .117f, Side.yaw, Side.pitch)), 0) == 0, "");
            }
            using (var v = new BlackFlashClaudeV10Preview(p, V10Candidate.F, false))
            {
                v.View.ActorsOnly = true;
                var still = Pixels(v.Render(Wide, v.Line.touch[0] + .0005f, Side.yaw, Side.pitch));
                v.View.ActorsOnly = false;
                int most = 0, lit = 0, quiet = 0, early = 0;
                for (int f = 0; f < 30; f++)
                {
                    int diff = Difference(still, Pixels(v.Render(Wide, v.Line.touch[0] + f / 60f + .0005f, Side.yaw, Side.pitch)), 8);
                    most = Mathf.Max(most, diff);
                    if (diff > 0) lit++;
                    if (f < 9) early = Mathf.Max(early, diff);
                    if (f > 26) quiet = Mathf.Max(quiet, diff);
                }
                Check("F-foreshadow-faint", lit > 4 && most < Wide.width * Wide.height * .03f && quiet == 0 && early == 0,
                    $"보이는 프레임 {lit}/30, 최대 {most}px ({most / (Wide.width * Wide.height) * 100:0.00}%), 초반 150ms {early}px, 직전 50ms {quiet}px");
            }

            // 공유 이벤트와 소리 파형
            foreach (var c in new[] { V10Candidate.A, V10Candidate.C, V10Candidate.D, V10Candidate.E, V10Candidate.F })
            {
                var line = new V10Timeline(solo, p, c);
                float at = line.Explosion(0);
                float gap = at - line.touch[0];
                bool shared = line.MockHealth(at - .0001f) == V10Timeline.MockMaxHealth && line.MockHealth(at) < V10Timeline.MockMaxHealth && Mathf.Abs(line.release[0] - at) < 1e-5f;
                Check($"{c}-shared-explosion-event", shared, $"적중→폭발 {gap * 1000:0.0}ms, 데미지 표시·소리·VFX·자세 해제가 같은 시각");
            }
            var captured = Path.Combine(Directory.GetCurrentDirectory(), "Logs/ShibuyaPass4HV9TimingQA/20261203/motion-02/legacy/ShibuyaPass4HV9TimingQA/motion/impact.json");
            if (File.Exists(captured))
            {
                var real = JsonUtility.FromJson<Samples>(File.ReadAllText(captured)).samples;
                var mine = V10Sound.HitSource();
                Check("hit-sound-equals-game", real.Length == mine.Length && real.Zip(mine, (x, y) => Mathf.Abs(x - y)).Max() < 1e-4f, "Play Mode에서 채집한 현재 적중음과 파형 비교");
            }

            // 영상 소스
            Sequence("side", V10Candidate.A, false, Side);
            Sequence("side", V10Candidate.B, false, Side);
            Sequence("side", V10Candidate.C, false, Side);
            Sequence("side", V10Candidate.D, false, Side);
            Sequence("side", V10Candidate.E, false, Side);
            Sequence("side", V10Candidate.F, false, Side);
            foreach (var c in new[] { V10Candidate.A, V10Candidate.B, V10Candidate.E, V10Candidate.F }) Sequence("player", c, false, Player);
            foreach (var c in new[] { V10Candidate.A, V10Candidate.E }) Sequence("street", c, false, Street);
            foreach (var c in new[] { V10Candidate.B, V10Candidate.E }) Sequence("poses", c, false, Side, true);
            foreach (var c in new[] { V10Candidate.A, V10Candidate.C, V10Candidate.E }) Sequence("chain", c, true, Side);
            // 잔류 비교와 정지 해제 비교는 설정 에셋 경로로 만든다.
            var alt = UnityEngine.Object.Instantiate(p);
            alt.hideFlags = HideFlags.HideAndDontSave;
            alt.delay = .5f; alt.linkRelease = true; alt.releaseOffset = 0; alt.foreshadow = false; alt.tail = true;
            Sequence("variant", V10Candidate.Custom, false, Side, false, alt, "E-timing-residue");
            alt.tail = false; alt.releaseOffset = .065f;
            Sequence("variant", V10Candidate.Custom, false, Side, false, alt, "E-release-65ms");
            UnityEngine.Object.DestroyImmediate(alt);

            Check("isolated", Time.timeScale == scale && EditorSceneManager.GetActiveScene() == scene, $"timeScale={Time.timeScale}");
            Check("source-profiles-untouched", original == EditorJsonUtility.ToJson(BlackFlashClaudeV9Profile.Load()) + EditorJsonUtility.ToJson(BlackFlashV9TimingProfile.Load()), "V9·Timing 설정 에셋 값 비교");
            Check("resource-cleanup", Owned() == owned, $"before={owned}, after={Owned()}");
            File.WriteAllText(Path.Combine(root, "profile.json"), EditorJsonUtility.ToJson(p, true));
            File.WriteAllLines(Path.Combine(root, "results.txt"), report.Prepend($"{report.Count - errors} PASS / {errors} FAIL"));
            foreach (string line in report) Debug.Log("[CLAUDE-V10] " + line);
            if (errors > 0) throw new InvalidOperationException($"검수 실패 {errors}개");

            void Sequence(string set, V10Candidate c, bool chain, (float yaw, float pitch, float close) view, bool actors = false, BlackFlashClaudeV10Profile settings = null, string name = null)
            {
                settings ??= p;
                string folder = Path.Combine(root, "frames", set, name ?? c.ToString());
                using var v = new BlackFlashClaudeV10Preview(settings, c, chain);
                v.View.ActorsOnly = actors;
                var line = v.Line;
                float start = line.touch[0] - Lead;
                int count = Mathf.CeilToInt((line.End - start) * 60);
                var rows = new List<string> { "frame,video_ms,after_touch_ms,after_explosion_ms,pose_time,vfx_age,attacker_x,victim_x,mock_health" };
                for (int i = 0; i < count; i++)
                {
                    // 이벤트가 프레임 경계에 정확히 놓이므로 반올림 오차를 피하려고 0.5ms 뒤를 본다.
                    float t = start + i / 60f + .0005f;
                    BlackFlashCodexV7Validation.Read(v.Render(Wide, t, view.yaw, view.pitch, view.close), Path.Combine(folder, $"{i:D4}.png"));
                    rows.Add(FormattableString.Invariant($"{i},{i * 1000 / 60f:F1},{(t - line.touch[0]) * 1000:F1},{(t - line.Explosion(0)) * 1000:F1},{v.View.PoseTime:F4},{v.View.EffectAge:F4},{v.View.Marker(false).x:F4},{v.View.Marker(true).x:F4},{line.MockHealth(t):F0}"));
                }
                File.WriteAllLines(Path.Combine(folder, "clocks.csv"), rows);
                File.WriteAllLines(Path.Combine(folder, "events.csv"), line.Events(settings).OrderBy(e => e.time)
                    .Select(e => FormattableString.Invariant($"{(e.time - start) * 1000:F1},{(e.time - line.touch[0]) * 1000:F1},{e.owner},{e.name}")).Prepend("video_ms,after_first_touch_ms,hit,event"), new UTF8Encoding(true));
                File.WriteAllBytes(Path.Combine(folder, "mix.wav"), V10Sound.Wav(V10Sound.Mix(line, settings, start, start + count / 60f)));
                File.WriteAllText(Path.Combine(folder, "hud.ass"), Hud(v, start, count / 60f, view, actors));
            }
        }

        // 모의 데미지·체력 표시를 같은 타임라인에서 자막으로 내보낸다.
        static string Hud(BlackFlashClaudeV10Preview v, float start, float length, (float yaw, float pitch, float close) view, bool actors)
        {
            var line = v.Line;
            string T(float s) => TimeSpan.FromSeconds(Mathf.Max(0, s)).ToString(@"h\:mm\:ss\.ff", CultureInfo.InvariantCulture);
            var text = new StringBuilder("[Script Info]\nScriptType: v4.00+\nPlayResX: 960\nPlayResY: 540\n\n[V4+ Styles]\nFormat: Name,Fontname,Fontsize,PrimaryColour,SecondaryColour,OutlineColour,BackColour,Bold,Italic,Underline,StrikeOut,ScaleX,ScaleY,Spacing,Angle,BorderStyle,Outline,Shadow,Alignment,MarginL,MarginR,MarginV,Encoding\n"
                + "Style: D,Malgun Gothic,34,&H00331FFF,&H0,&H00000000,&H0,-1,0,0,0,100,100,0,0,1,2,0,5,0,0,0,1\nStyle: B,Malgun Gothic,13,&H00FFFFFF,&H0,&H00000000,&H0,-1,0,0,0,100,100,0,0,1,1,0,7,0,0,0,1\n\n[Events]\nFormat: Layer,Start,End,Style,Name,MarginL,MarginR,MarginV,Effect,Text\n");
            float from = 0;
            for (int i = 0; i <= line.touch.Length; i++)
            {
                float to = i < line.touch.Length ? line.Explosion(i) - start : length;
                float health = line.MockHealth(start + (from + to) * .5f);
                int w = Mathf.RoundToInt(320 * health / V10Timeline.MockMaxHealth);
                text.Append($"Dialogue: 0,{T(from)},{T(to)},B,,0,0,0,,{{\\pos(320,14)\\p1\\bord0\\1c&H000000&\\1a&H60&}}m 0 0 l 320 0 320 12 0 12\n");
                text.Append($"Dialogue: 1,{T(from)},{T(to)},B,,0,0,0,,{{\\pos(320,14)\\p1\\bord0\\1c&H2420C8&}}m 0 0 l {w} 0 {w} 12 0 12\n");
                text.Append($"Dialogue: 2,{T(from)},{T(to)},B,,0,0,0,,{{\\pos(645,10)}}{health:0} / {V10Timeline.MockMaxHealth:0} (모의)\n");
                from = to;
            }
            for (int i = 0; i < line.touch.Length; i++)
            {
                float at = line.Explosion(i) - start;
                var s = v.ScreenPoint(line.motion.contacts[i].point + Vector3.up * .75f, 960f / 540, view.yaw, view.pitch, view.close);
                int x = Mathf.RoundToInt(s.x * 960), y = Mathf.RoundToInt(s.y * 540);
                text.Append($"Dialogue: 3,{T(at)},{T(at + .9f)},D,,0,0,0,,{{\\move({x},{y},{x},{y - 54})\\fscx160\\fscy160\\t(0,140,\\fscx100\\fscy100)\\fad(0,300)}}흑섬!\\N{line.motion.contacts[i].loss:0}\n");
            }
            return text.ToString();
        }

        [Serializable] sealed class Samples { public int rate; public float[] samples; }

        static Color32[] Pixels(Texture t) => BlackFlashCodexV7Validation.Read(t);

        static int Difference(Color32[] a, Color32[] b, int threshold)
        {
            int n = 0;
            for (int i = 0; i < a.Length; i++)
                if (Mathf.Abs(a[i].r - b[i].r) > threshold || Mathf.Abs(a[i].g - b[i].g) > threshold || Mathf.Abs(a[i].b - b[i].b) > threshold) n++;
            return n;
        }

        static int Owned() => Resources.FindObjectsOfTypeAll<Mesh>().Count(m => Ours(m.name)) + Resources.FindObjectsOfTypeAll<RenderTexture>().Count(t => Ours(t.name))
            + Resources.FindObjectsOfTypeAll<GameObject>().Count(g => Ours(g.name));

        static bool Ours(string name) => name.StartsWith("V9 Timing ", StringComparison.Ordinal) || name.StartsWith("CLAUDE-V", StringComparison.Ordinal);
    }
}
