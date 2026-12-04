using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;
using Object = UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    // 배치 전용: -executeMethod JJKGame.Shibuya.EditorTools.BlackFlashClaudeV8Validation.{Quick|RunAndCapture} -claudeOut <폴더>
    public static class BlackFlashClaudeV8Validation
    {
        const float Pitch = BlackFlashClaudeV8Preview.Pitch;
        const int Width = 640, Height = 360;
        static readonly Rect Shot = new Rect(0, 0, Width, Height);

        static string Out()
        {
            var args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, "-claudeOut");
            if (index < 0 || index + 1 >= args.Length) throw new InvalidOperationException("검수 출력 폴더를 -claudeOut으로 지정해 주세요.");
            Directory.CreateDirectory(args[index + 1]);
            return args[index + 1];
        }

        static BlackFlashClaudeV8Profile Profile()
        {
            var profile = BlackFlashClaudeV8Profile.Load();
            if (profile != null && Array.IndexOf(Environment.GetCommandLineArgs(), "-claudeResetProfile") >= 0)
            {
                // 이 후보 전용 검수 에셋을 코드 기본값으로 되돌린다 (조정 반복용).
                var defaults = ScriptableObject.CreateInstance<BlackFlashClaudeV8Profile>();
                EditorUtility.CopySerialized(defaults, profile);
                Object.DestroyImmediate(defaults);
                profile.name = Path.GetFileNameWithoutExtension(BlackFlashClaudeV8Profile.Path);
                EditorUtility.SetDirty(profile);
                AssetDatabase.SaveAssetIfDirty(profile);
            }
            if (profile != null) return profile;
            profile = ScriptableObject.CreateInstance<BlackFlashClaudeV8Profile>();
            AssetDatabase.CreateAsset(profile, BlackFlashClaudeV8Profile.Path);
            AssetDatabase.SaveAssetIfDirty(profile);
            return profile;
        }

        static Color32[] Read(Texture texture, string png = null) => BlackFlashCodexV7Validation.Read(texture, png);

        static int Diff(Color32[] a, Color32[] b)
        {
            int count = 0;
            for (int i = 0; i < a.Length; i++)
                if (Mathf.Abs(a[i].r - b[i].r) > 2 || Mathf.Abs(a[i].g - b[i].g) > 2 || Mathf.Abs(a[i].b - b[i].b) > 2) count++;
            return count;
        }

        static void Sequence(string root, string set, string take, int count, float fps, Func<float, Texture> render)
        {
            for (int frame = 0; frame < count; frame++)
                Read(render(frame / fps), Path.Combine(root, "frames", set, take, $"{frame:D4}.png"));
        }

        // 조정용 빠른 렌더: 1단계 동일성 + 최종 V8 대표 프레임.
        public static void Quick()
        {
            string root = Out();
            var profile = Profile();
            var legacy = BlackFlashClaudeV6Profile.Load();
            var notes = new List<string>();
            Equivalence(profile, legacy, notes);
            using (var v8 = new BlackFlashClaudeV8Preview(profile, legacy))
            {
                for (int step = 0; step < 20; step++)
                {
                    float time = step / 30f;
                    Read(v8.Render(Shot, time, 0, Pitch, 1), Path.Combine(root, "road", $"{step:D3}.png"));
                    Read(v8.Render(Shot, time, 18, Pitch, 2), Path.Combine(root, "shibuya", $"{step:D3}.png"));
                    v8.RuptureOnly = true;
                    Read(v8.Render(Shot, time, 45, Pitch, 0), Path.Combine(root, "rupture", $"{step:D3}.png"));
                    v8.RuptureOnly = false;
                }
            }
            // 레이어 하나씩 끈 비교 (조정용)
            var variants = new (string Name, Action<BlackFlashClaudeV8Profile> Edit)[]
            {
                ("final", p => { }), ("no-streak", p => p.streakStrength = 0), ("no-pct", p => p.airStrength = 0),
                ("no-arc", p => p.arcStrength = 0), ("no-mass", p => p.massOpacity = 0), ("no-drop", p => p.dropCount = 0),
            };
            foreach (var (name, edit) in variants)
            {
                var copy = Object.Instantiate(profile);
                copy.hideFlags = HideFlags.HideAndDontSave;
                edit(copy);
                try
                {
                    using var v = new BlackFlashClaudeV8Preview(copy, legacy);
                    foreach (float age in new[] { .1f, .167f, .267f })
                        Read(v.Render(Shot, age, 0, Pitch, 1), Path.Combine(root, "layers", $"{name}-{age * 1000:000}.png"));
                }
                finally { Object.DestroyImmediate(copy); }
            }
            File.WriteAllLines(Path.Combine(root, "quick.txt"), notes);
            foreach (var note in notes) Debug.Log("[CLAUDE-V8] " + note);
        }

        // 개선 단계 1(모두 끔)이 CODEX-V7 프리뷰와 같은 화면인지 확인한다.
        static int Equivalence(BlackFlashClaudeV8Profile profile, BlackFlashClaudeV6Profile legacy, List<string> notes)
        {
            var samples = new (float Age, float Yaw, int Shot, bool Rupture)[]
            {
                (0, 0, 1, false), (.033f, 0, 1, false), (.083f, 0, 1, false), (.117f, 0, 1, false), (.2f, 0, 1, false), (.35f, 0, 1, false),
                (.117f, 45, 0, true), (.15f, 90, 0, false), (.117f, 18, 2, false)
            };
            var codexFrames = new List<Color32[]>();
            using (var codex = new BlackFlashCodexV7Preview(BlackFlashCodexV7Profile.Load(), legacy))
                foreach (var s in samples)
                {
                    codex.RuptureOnly = s.Rupture;
                    codexFrames.Add(Read(codex.Render(Shot, s.Age, s.Yaw, Pitch, s.Shot)));
                }
            var first = BlackFlashClaudeV8Window.StageProfile(profile, 1);
            int worst = 0;
            try
            {
                using var v8 = new BlackFlashClaudeV8Preview(first, legacy);
                for (int i = 0; i < samples.Length; i++)
                {
                    v8.RuptureOnly = samples[i].Rupture;
                    worst = Mathf.Max(worst, Diff(codexFrames[i], Read(v8.Render(Shot, samples[i].Age, samples[i].Yaw, Pitch, samples[i].Shot))));
                }
            }
            finally { Object.DestroyImmediate(first); }
            notes.Add($"{(worst == 0 ? "PASS" : "FAIL")} codex-equivalence stage 1 vs CODEX-V7, {samples.Length} samples (road, rupture 45, side, Shibuya), max different pixels={worst}");
            return worst;
        }

        public static void RunAndCapture()
        {
            string root = Out();
            var profile = Profile();
            var legacy = BlackFlashClaudeV6Profile.Load();
            var notes = new List<string>();
            int failures = 0;
            void Check(string name, bool pass, string detail)
            {
                notes.Add($"{(pass ? "PASS" : "FAIL")} {name} {detail}");
                if (!pass) failures++;
            }

            Check("hardware", SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null,
                $"{Application.unityVersion} {SystemInfo.graphicsDeviceType} {SystemInfo.graphicsDeviceName}");
            var composite = Shader.Find(BlackFlashClaudeV8Preview.CompositeShader);
            int shaderErrors = new[] { composite, legacy.maskShader, legacy.emitShader }.Count(s => s == null || !s.isSupported || ShaderUtil.ShaderHasError(s));
            Check("shaders", shaderErrors == 0, $"errors={shaderErrors}");
            int equivalence = Equivalence(profile, legacy, notes);
            if (equivalence != 0) failures++;

            // ── 기존 후보: 한 번에 하나의 프리뷰만 연다 ──
            using (var v6 = new BlackFlashClaudeV6Preview(BlackFlashClaudeV8Preview.StageProfile, legacy))
            {
                Sequence(root, "road", "A-CLAUDE-V6", 60, 60, t => v6.Render(Shot, t, 0, Pitch, 1));
            }
            using (var codex = new BlackFlashCodexV7Preview(BlackFlashCodexV7Profile.Load(), legacy))
            {
                Sequence(root, "road", "B-CODEX-V7", 60, 60, t => codex.Render(Shot, t, 0, Pitch, 1));
                Sequence(root, "road-quarter", "B-CODEX-V7", 108, 240, t => codex.Render(Shot, t, 0, Pitch, 1));
                Sequence(root, "shibuya", "B-CODEX-V7", 60, 60, t => codex.Render(Shot, t, 18, Pitch, 2));
                Sequence(root, "full-90", "B-CODEX-V7", 60, 60, t => codex.Render(Shot, t, 90, Pitch, 0));
                codex.Screen = false;
                Sequence(root, "road-l0-off", "B-CODEX-V7", 60, 60, t => codex.Render(Shot, t, 0, Pitch, 1));
                codex.Screen = true;
                codex.RuptureOnly = true;
                Sequence(root, "rupture-45", "B-CODEX-V7", 60, 60, t => codex.Render(Shot, t, 45, Pitch, 0));
            }
            using (var v7 = new BlackFlashClaudeV7Window.Viewer(3, BlackFlashClaudeV7Profile.Load()))
            {
                v7.Configure(false, ClaudeV7Layers.All, 0, true);
                Sequence(root, "road", "C-CLAUDE-V7", 60, 60, t => v7.Render(Shot, t, 0, Pitch, 1));
                Sequence(root, "road-quarter", "C-CLAUDE-V7", 108, 240, t => v7.Render(Shot, t, 0, Pitch, 1));
                Sequence(root, "full-90", "C-CLAUDE-V7", 60, 60, t => v7.Render(Shot, t, 90, Pitch, 0));
                v7.Configure(false, ClaudeV7Layers.All, 2, true);
                Sequence(root, "road-l0-off", "C-CLAUDE-V7", 60, 60, t => v7.Render(Shot, t, 0, Pitch, 1));
                v7.Configure(true, ClaudeV7Layers.All, 0, true);
                Sequence(root, "rupture-45", "C-CLAUDE-V7", 60, 60, t => v7.Render(Shot, t, 45, Pitch, 0));
            }

            // ── 기존 결과와 같은지: 같은 렌더 환경과 기존 후보 보존 ──
            Check("codex-v7-untouched", SameAsRecorded(root, "road", "B-CODEX-V7", "unity/Logs/ShibuyaPass4HCodexV7QA/20261202/run-03/frames/road/V7", out string codexDetail), codexDetail);
            Check("claude-v7-untouched", SameAsRecorded(root, "road", "C-CLAUDE-V7", "unity/Logs/ShibuyaPass4HClaudeV7QA/20261202/run-03/frames/road/D-V7", out string claudeDetail), claudeDetail);

            // ── V8 ──
            var timer = new Stopwatch();
            int frames = 0;
            using (var v8 = new BlackFlashClaudeV8Preview(profile, legacy))
            {
                Check("white-default-off", !profile.whiteCore && !v8.White, $"whiteCore={profile.whiteCore}");
                v8.CameraImpulse = false;
                var off = Read(v8.Render(Shot, .117f, 0, Pitch, 1));
                var mask = Read(v8.Own);
                int ink = v8.Geometry.InkVertices;
                v8.White = true;
                var on = Read(v8.Render(Shot, .117f, 0, Pitch, 1));
                Check("white-switch", Diff(off, on) > 10 && Diff(mask, Read(v8.Own)) == 0, $"color pixels={Diff(off, on)}, same body mask");
                v8.White = false;
                Read(v8.Render(Shot, profile.Duration, 90, Pitch, 1));
                int left = v8.Geometry.InkVertices + v8.Geometry.LightVertices + v8.Geometry.WakeVertices;
                Check("finite-lifetime", left == 0, $"peak ink vertices={ink}, remaining at {profile.Duration:0.00}s={left}");
                var again = Read(v8.Render(Shot, .117f, 0, Pitch, 1));
                Check("reverse-seek", Diff(off, again) == 0, $"different pixels={Diff(off, again)}");
                int hidden = 0;
                foreach (var (age, yaw) in new[] { (.087f, 0f), (.164f, 90f), (.25f, 0f) })
                {
                    v8.Render(Shot, age, yaw, Pitch, 1);
                    var own = Read(v8.Own);
                    var visible = Read(v8.Visible);
                    hidden += own.Where((pixel, i) => pixel.r > 220 && visible[i].r < 220).Count();
                }
                Check("road-depth-occlusion", hidden > 0, $"clipped ink pixels={hidden}");

                // 검은 본체가 붉은 발광에 묻히지 않는지: 본체가 보이는 화소의 최종 색.
                v8.CameraImpulse = true;
                float bodyLuma = 0; int bodyPixels = 0;
                foreach (float age in new[] { .083f, .117f, .15f, .2f })
                {
                    var color = Read(v8.Render(Shot, age, 0, Pitch, 1));
                    var visible = Read(v8.Visible);
                    for (int i = 0; i < color.Length; i++)
                    {
                        if (visible[i].r < 250 || visible[i].g < 90) continue;   // 본체 내부(커버리지 최대, 종류 3 이상)
                        bodyPixels++;
                        bodyLuma += .2126f * color[i].r + .7152f * color[i].g + .0722f * color[i].b;
                    }
                }
                bodyLuma /= Mathf.Max(1, bodyPixels);
                Check("ink-body-dark", bodyPixels > 500 && bodyLuma < 24, $"body pixels={bodyPixels}, mean sRGB luma={bodyLuma:0.0}");

                timer.Start();
                Sequence(root, "road", "D-CLAUDE-V8", 60, 60, t => { frames++; return v8.Render(Shot, t, 0, Pitch, 1); });
                timer.Stop();
                Sequence(root, "road-quarter", "D-CLAUDE-V8", 108, 240, t => v8.Render(Shot, t, 0, Pitch, 1));
                Sequence(root, "shibuya", "D-CLAUDE-V8", 60, 60, t => v8.Render(Shot, t, 18, Pitch, 2));
                Check("shibuya-scene-context", v8.RoadMeshes > 20, $"stage and stand-in meshes={v8.RoadMeshes}");
                Sequence(root, "full-90", "D-CLAUDE-V8", 60, 60, t => v8.Render(Shot, t, 90, Pitch, 0));
                Sequence(root, "full-45", "D-CLAUDE-V8", 60, 60, t => v8.Render(Shot, t, 45, Pitch, 0));
                v8.Screen = false;
                Sequence(root, "road-l0-off", "D-CLAUDE-V8", 60, 60, t => v8.Render(Shot, t, 0, Pitch, 1));
                v8.Screen = true;
                v8.CameraImpulse = false;
                v8.White = true;
                Sequence(root, "white", "D-CLAUDE-V8-on", 60, 60, t => v8.Render(Shot, t, 0, Pitch, 1));
                v8.White = false;
                Sequence(root, "white", "D-CLAUDE-V8-off", 60, 60, t => v8.Render(Shot, t, 0, Pitch, 1));
                v8.CameraImpulse = true;
                v8.RuptureOnly = true;
                Sequence(root, "rupture-45", "D-CLAUDE-V8", 60, 60, t => v8.Render(Shot, t, 45, Pitch, 0));
                Sequence(root, "peak", "D-CLAUDE-V8", 84, 240, t => v8.Render(new Rect(0, 0, 960, 540), t, 45, Pitch, 0));
            }
            using (var codex = new BlackFlashCodexV7Preview(BlackFlashCodexV7Profile.Load(), legacy))
            {
                codex.RuptureOnly = true;
                Sequence(root, "peak", "B-CODEX-V7", 84, 240, t => codex.Render(new Rect(0, 0, 960, 540), t, 45, Pitch, 0));
            }
            // 보조 효과 추가 전후: 개선 단계 1–3 (4는 최종과 같음)
            for (int step = 1; step <= 3; step++)
            {
                var staged = BlackFlashClaudeV8Window.StageProfile(profile, step);
                try
                {
                    using var v = new BlackFlashClaudeV8Preview(staged, legacy);
                    Sequence(root, "road", "S" + step, 60, 60, t => v.Render(Shot, t, 0, Pitch, 1));
                }
                finally { Object.DestroyImmediate(staged); }
            }

            int remaining = Resources.FindObjectsOfTypeAll<Mesh>().Count(mesh => mesh.name.StartsWith("CLAUDE-V8 ", StringComparison.Ordinal))
                + Resources.FindObjectsOfTypeAll<RenderTexture>().Count(texture => texture.name.StartsWith("CLAUDE-V8 ", StringComparison.Ordinal));
            Check("owned-render-resources", remaining == 0, $"remaining={remaining}");
            notes.Add($"INFO render-time {timer.Elapsed.TotalMilliseconds / Mathf.Max(1, frames):0.0} ms/frame (Editor preview incl. readback, 640x360)");

            File.WriteAllLines(Path.Combine(root, "results.txt"), notes.Prepend($"{notes.Count(n => n.StartsWith("PASS"))} PASS / {failures} FAIL"));
            File.WriteAllText(Path.Combine(root, "profile.json"), EditorJsonUtility.ToJson(profile, true));
            File.WriteAllText(Path.Combine(root, "environment.txt"),
                $"Unity {Application.unityVersion}\n{SystemInfo.graphicsDeviceType} {SystemInfo.graphicsDeviceName}\n" +
                "60 fps explicit age step (frame/60 s), 640x360, same baseline camera, FOV and impact for all candidates (road = shot 1, yaw 0, pitch 18.435).\n" +
                "road-quarter = 240 Hz samples 0-0.446 s. shibuya = CODEX-V7 Shibuya blockout, yaw 18. peak = 960x540 rupture only, 45 deg, 240 Hz.\n" +
                "Camera feedback on unless noted. No hit-stop, no audio.\n");
            foreach (string note in notes) Debug.Log("[CLAUDE-V8] " + note);
            if (failures > 0) throw new InvalidOperationException($"CLAUDE-V8 checks failed: {failures}");
        }

        static bool SameAsRecorded(string root, string set, string take, string recorded, out string detail)
        {
            string dir = Path.Combine(Directory.GetParent(Application.dataPath).Parent.FullName, recorded);
            int worst = 0, compared = 0;
            var texture = new Texture2D(2, 2);
            try
            {
                foreach (int frame in new[] { 0, 4, 6, 8, 12, 20, 30 })
                {
                    string a = Path.Combine(root, "frames", set, take, $"{frame:D4}.png"), b = Path.Combine(dir, $"{frame:D4}.png");
                    if (!File.Exists(b)) { detail = $"missing recorded frame {b}"; return false; }
                    texture.LoadImage(File.ReadAllBytes(a));
                    var mine = texture.GetPixels32();
                    texture.LoadImage(File.ReadAllBytes(b));
                    worst = Mathf.Max(worst, Diff(mine, texture.GetPixels32()));
                    compared++;
                }
            }
            finally { Object.DestroyImmediate(texture); }
            detail = $"{compared} frames vs recorded run-03, max different pixels={worst}";
            return worst == 0;
        }
    }
}
