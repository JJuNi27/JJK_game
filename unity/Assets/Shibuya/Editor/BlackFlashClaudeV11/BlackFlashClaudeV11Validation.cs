using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    public static class BlackFlashClaudeV11Validation
    {
        static readonly Rect Wide = new Rect(0, 0, 960, 540), Half = new Rect(0, 0, 480, 270);
        static readonly (string key, float yaw, float pitch, float close)[] Views = { ("side", -12, 15, 1), ("player", 71, 16, .93f), ("street", 36, 24, 1) };

        static string Out()
        {
            var args = Environment.GetCommandLineArgs();
            int at = Array.IndexOf(args, "-claudeOut");
            if (at < 0 || at + 1 >= args.Length) throw new InvalidOperationException("-claudeOut 폴더가 필요합니다.");
            return args[at + 1];
        }

        static BlackFlashClaudeV11Profile Settings()
        {
            if (Environment.GetCommandLineArgs().Contains("-claudeResetProfile")) AssetDatabase.DeleteAsset(BlackFlashClaudeV11Profile.Path);
            return BlackFlashClaudeV11Profile.LoadOrCreate();
        }

        // 조정용 빠른 렌더: 폭발 기준 프레임 번호로 저장한다.
        public static void Quick()
        {
            string root = Out();
            var p = Settings();
            foreach (var c in new[] { V11Candidate.Base, V11Candidate.Fill, V11Candidate.Hold, V11Candidate.Fewer, V11Candidate.Mix })
            {
                using var v = new BlackFlashClaudeV11Preview(p, c);
                foreach (var view in Views)
                    for (int f = 2; f <= 24; f += 2)
                        BlackFlashCodexV7Validation.Read(v.Render(Wide, v.Line.Explosion(0) + f / 60f + .0005f, view.yaw, view.pitch, view.close), Path.Combine(root, $"{view.key}-{c}", $"{f / 2 - 1:D2}.png"));
            }
        }

        static readonly V11Candidate[] Fixed = { V11Candidate.Base, V11Candidate.Fill, V11Candidate.Hold, V11Candidate.Fewer, V11Candidate.Mix };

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
            var side = Views[0];
            var scene = EditorSceneManager.GetActiveScene();
            float scale = Time.timeScale;
            int owned = Owned();
            string Sources() => EditorJsonUtility.ToJson(BlackFlashClaudeV9Profile.Load()) + EditorJsonUtility.ToJson(BlackFlashV9TimingProfile.Load()) + EditorJsonUtility.ToJson(BlackFlashClaudeV10Profile.Load());
            string original = Sources();
            Check("GPU", SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null, $"{Application.unityVersion} {SystemInfo.graphicsDeviceType} {SystemInfo.graphicsDeviceName}");

            // 폭발 기준 시각(초)에서의 화면
            int[] after = { 0, 2, 4, 5, 8, 12, 18, 26, 40 };
            Color32[] At(BlackFlashClaudeV11Preview v, float offset) => Pixels(v.Render(Wide, v.Line.Explosion(0) + offset, side.yaw, side.pitch, side.close));
            var plain = new List<Color32[]>();
            var still = new List<Color32[]>();
            using (var v = new BlackFlashClaudeV11Preview(p, V11Candidate.Base))
            {
                foreach (int f in after) plain.Add(At(v, f / 60f + .0005f));
                for (int f = -18; f < 0; f++) still.Add(At(v, f / 60f + .0005f));
                v.View.ActorsOnly = true;
                var actors = At(v, -.3f + .0005f);
                v.View.ActorsOnly = false;
                var seen = still.Select(x => Difference(actors, x, 8)).ToArray();
                Check("foreshadow-300ms", seen.Count(x => x > 0) >= 6 && seen.Max() < 518400 * .03f && seen[0] == 0 && seen[^1] == 0 && seen[^2] == 0,
                    $"정적 18프레임 중 보이는 프레임 {seen.Count(x => x > 0)}, 최대 {seen.Max() / 5184f:0.00}%, 프레임별 {string.Join(",", seen)}");
                var mid = At(v, .117f);
                At(v, 1); At(v, -.5f);
                Check("reverse-seek", Difference(mid, At(v, .117f), 0) == 0, "");
            }
            using (var v = new BlackFlashClaudeV10Preview(BlackFlashClaudeV10Profile.Load(), V10Candidate.D, false))
                Check("base-equals-V10-D", after.Select((f, i) => Difference(plain[i], Pixels(v.Render(Wide, v.Line.Explosion(0) + f / 60f + .0005f, side.yaw, side.pitch, side.close)), 0)).Max() == 0, "폭발 이후 9시점, 픽셀 차이 0 기준");
            float gain = p.holdLength * (1 - p.holdCreep);
            foreach (var c in Fixed.Skip(1))
            {
                using var v = new BlackFlashClaudeV11Preview(p, c);
                int before = Enumerable.Range(0, 18).Max(i => Difference(still[i], At(v, (i - 18) / 60f + .0005f), 0));
                Check($"{c}-silence-unchanged", before == 0, $"폭발 전 18프레임 최대 차이 {before}px");
                bool held = c == V11Candidate.Hold || c == V11Candidate.Mix;
                Check($"{c}-changes-explosion", Enumerable.Range(0, after.Length).Max(i => Difference(plain[i], At(v, after[i] / 60f + .0005f), 8)) > 2000, "");
                Check($"{c}-event-clock", v.Line.MockHealth(v.Line.Explosion(0) - .0001f) == V10Timeline.MockMaxHealth && v.Line.MockHealth(v.Line.Explosion(0)) < V10Timeline.MockMaxHealth
                    && Mathf.Abs(v.Line.Explosion(0) - v.Line.touch[0] - p.delay) < 1e-4f, "모의 데미지·소리는 폭발 시각 그대로");
                if (c != V11Candidate.Hold) continue;
                int early = Enumerable.Range(0, after.Length).Where(i => after[i] / 60f + .0005f <= p.holdAt).Max(i => Difference(plain[i], At(v, after[i] / 60f + .0005f), 0));
                int late = Enumerable.Range(0, after.Length).Where(i => after[i] / 60f > p.holdAt).Max(i => Difference(plain[i], At(v, after[i] / 60f + .0005f + gain), 2));
                Check("Hold-only-shifts-display", early == 0 && late <= 120, $"정지 전 차이 {early}px, 해제 뒤 {gain * 1000:0}ms 늦은 같은 화면과 차이 {late}px (부동소수 오차 허용 120px)");
            }

            foreach (var c in Fixed)
            {
                using var v = new BlackFlashClaudeV11Preview(p, c);
                float start = v.Line.touch[0] - 32 / 60f;
                int count = Mathf.CeilToInt((v.Line.End - start) * 60);
                foreach (var view in Views)
                {
                    string folder = Path.Combine(root, "frames", view.key, c.ToString());
                    for (int i = 0; i < count; i++)
                        BlackFlashCodexV7Validation.Read(v.Render(Wide, start + i / 60f + .0005f, view.yaw, view.pitch, view.close), Path.Combine(folder, $"{i:D4}.png"));
                    File.WriteAllBytes(Path.Combine(folder, "mix.wav"), V10Sound.Wav(V10Sound.Mix(v.Line, v.Sound, start, start + count / 60f)));
                }
                Export(Path.Combine(root, "measure", c.ToString()), v.View, v.Line, (t, view) => v.Render(Half, t, view.yaw, view.pitch, view.close), v.ScreenPoint);
            }
            Check("window", BlackFlashClaudeV11Window.Smoke() == "6/6", BlackFlashClaudeV11Window.Smoke());
            Check("isolated", Time.timeScale == scale && EditorSceneManager.GetActiveScene() == scene, $"timeScale={Time.timeScale}");
            Check("source-profiles-untouched", original == Sources(), "V9·Timing·V10 설정 에셋 값 비교");
            Check("resource-cleanup", Owned() == owned, $"before={owned}, after={Owned()}");
            File.WriteAllText(Path.Combine(root, "profile.json"), EditorJsonUtility.ToJson(p, true));
            File.WriteAllLines(Path.Combine(root, "results.txt"), report.Prepend($"{report.Count - errors} PASS / {errors} FAIL"));
            foreach (string line in report) Debug.Log("[CLAUDE-V11] " + line);
            if (errors > 0) throw new InvalidOperationException($"검수 실패 {errors}개");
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

        // 480x270 화면 색과 정확한 본체 마스크를 폭발 후 0~500ms, 60fps로 내보낸다.
        static void Export(string root, BlackFlashV9TimingPreview layers, V10Timeline line, Func<float, (string key, float yaw, float pitch, float close), Texture> render, Func<Vector3, float, float, float, float, Vector2> point)
        {
            layers.CameraImpulse = false;
            foreach (var view in Views)
            {
                for (int f = 0; f <= 30; f++)
                {
                    BlackFlashCodexV7Validation.Read(render(line.Explosion(0) + f / 60f + .0005f, view), Path.Combine(root, view.key, "color", $"{f:D2}.png"));
                    BlackFlashCodexV7Validation.Read(layers.Visible, Path.Combine(root, view.key, "mask", $"{f:D2}.png"));
                }
                var at = point(line.motion.contacts[0].point, 480f / 270, view.yaw, view.pitch, view.close);
                File.WriteAllText(Path.Combine(root, view.key, "impact.txt"), FormattableString.Invariant($"{at.x * 480:F1} {at.y * 270:F1} 0"));
            }
        }

        // 원인 분석용: V9 본체의 정확한 마스크와 화면 색, 그리고 요소를 하나씩 뺀 마스크를 내보낸다.
        public static void Measure()
        {
            string root = Out();
            foreach (var (name, tune) in new (string, Action<BlackFlashClaudeV9Profile>)[]
            {
                ("V9", _ => { }),
                ("V9-sweeps-only", s => { s.mediumCount = 0; s.crackleCount = 0; s.dropCount = 0; }),
                ("V9-no-medium", s => s.mediumCount = 0),
                ("V9-no-crackle", s => s.crackleCount = 0),
                ("V8-body", s => { s.featDensity = false; s.dropCount = 0; }),
            })
            {
                using var v = new BlackFlashClaudeV10Preview(BlackFlashClaudeV10Profile.Load(), V10Candidate.A, false);
                tune(v.View.Settings);
                Export(Path.Combine(root, name), v.View, v.Line, (t, view) => v.Render(Half, t, view.yaw, view.pitch, view.close), v.ScreenPoint);
            }
            Debug.Log("[CLAUDE-V11] 측정 프레임 완료");
        }
    }
}
