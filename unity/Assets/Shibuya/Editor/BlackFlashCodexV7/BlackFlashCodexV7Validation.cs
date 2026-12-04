using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    public static class BlackFlashCodexV7Validation
    {
        const float Pitch = BlackFlashCodexV7Preview.Pitch;
        const float Peak = .117f;
        const int Width = 640, Height = 360;
        const string RegressionKey = "BlackFlashCodexV7.Regression";

        static string Out()
        {
            var args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, "-codexOut");
            if (index < 0 || index + 1 >= args.Length)
                throw new InvalidOperationException("검수 출력 폴더를 -codexOut으로 지정해 주세요.");
            var path = args[index + 1];
            Directory.CreateDirectory(path);
            return path;
        }

        static BlackFlashCodexV7Profile Profile()
        {
            var profile = BlackFlashCodexV7Profile.Load();
            if (profile != null) return profile;
            profile = ScriptableObject.CreateInstance<BlackFlashCodexV7Profile>();
            AssetDatabase.CreateAsset(profile, BlackFlashCodexV7Profile.Path);
            AssetDatabase.SaveAssetIfDirty(profile);
            return profile;
        }

        internal static Color32[] Read(Texture texture, string png = null)
        {
            var target = RenderTexture.GetTemporary(texture.width, texture.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var previous = RenderTexture.active;
            var copy = new Texture2D(texture.width, texture.height, TextureFormat.RGBA32, false);
            try
            {
                Graphics.Blit(texture, target);
                RenderTexture.active = target;
                copy.ReadPixels(new Rect(0, 0, texture.width, texture.height), 0, 0);
                if (png == null) return copy.GetPixels32();
                Directory.CreateDirectory(Path.GetDirectoryName(png));
                File.WriteAllBytes(png, copy.EncodeToPNG());
                return null;
            }
            finally
            {
                Object.DestroyImmediate(copy);
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(target);
            }
        }

        public static void Rough()
        {
            var root = Out();
            using var v7 = new BlackFlashCodexV7Preview(Profile(), BlackFlashClaudeV6Profile.Load());
            var frame = new Rect(0, 0, Width, Height);
            for (int step = 0; step < 15; step++)
            {
                float time = step / 30f;
                Read(v7.Render(frame, time, 0, Pitch, 1), Path.Combine(root, "full", $"{step:D3}.png"));
                v7.RuptureOnly = true;
                Read(v7.Render(frame, time, 45, Pitch, 0, .7f), Path.Combine(root, "ink", $"{step:D3}.png"));
                v7.RuptureOnly = false;
                Read(v7.Render(frame, time, 18, Pitch, 2), Path.Combine(root, "shibuya", $"{step:D3}.png"));
            }
        }

        // Reuse the existing runner so its Play Mode fixtures write to a fresh QA directory.
        public static void Regression()
        {
            string root = Out();
            string relative = Path.GetRelativePath(Directory.GetCurrentDirectory(), root).Replace('\\', '/');
            string result = Path.Combine(root, "results.xml");
            if (File.Exists(result)) throw new InvalidOperationException("이미 검증 결과가 있는 디렉터리입니다.");
            SessionState.SetString(RegressionKey, result);
            WatchRegression();
            ShibuyaPass3CTestRunner.RunFiltered("ShibuyaPass4H", relative);
        }

        [InitializeOnLoadMethod]
        static void WatchRegression()
        {
            if (Application.isBatchMode && SessionState.GetString(RegressionKey, "").Length > 0)
            {
                EditorApplication.update -= FinishRegression;
                EditorApplication.update += FinishRegression;
            }
        }

        static void FinishRegression()
        {
            string result = SessionState.GetString(RegressionKey, "");
            if (!File.Exists(result)) return;
            EditorApplication.update -= FinishRegression;
            SessionState.EraseString(RegressionKey);
            var summary = XDocument.Load(result).Root;
            EditorApplication.Exit((int?)summary?.Attribute("failed") == 0 ? 0 : 1);
        }

        public static void RunAndCapture()
        {
            string root = Out();
            var profile = Profile();
            var legacy = BlackFlashClaudeV6Profile.Load();
            var stage = BlackFlashCodexV7Preview.StageProfile;
            var ablation = Object.Instantiate(legacy);
            ablation.hideFlags = HideFlags.HideAndDontSave;
            ablation.emitShader = Shader.Find("Hidden/JJK/BlackFlashCodexV7LegacyNoWhite");
            if (ablation.emitShader == null)
            {
                Object.DestroyImmediate(ablation);
                throw new InvalidOperationException("V6 흰 심 비교 셰이더가 없습니다.");
            }
            try
            {
                var notes = new List<string>();
                int failures = 0;
                void Check(string name, bool pass, string detail)
                {
                    notes.Add($"{(pass ? "PASS" : "FAIL")} {name} {detail}");
                    if (!pass) failures++;
                }

                var shot = new Rect(0, 0, Width, Height);
                var close = new Rect(0, 0, 960, 540);
                int[] angles = { 0, 45, 90 };
                Check("hardware", SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null,
                    $"{Application.unityVersion} {SystemInfo.graphicsDeviceType} {SystemInfo.graphicsDeviceName}");
                int shaderErrors = new[] { legacy.maskShader, legacy.emitShader, legacy.compositeShader, ablation.emitShader }
                    .Count(shader => !shader.isSupported || ShaderUtil.ShaderHasError(shader));
                Check("shaders", shaderErrors == 0, $"errors={shaderErrors}");

                // Each legacy viewer recursively owns preview scenes. Keep one viewer alive at a time.
                Color32[] legacyWhite, legacyInactive;
                float afterLegacy = legacy.Duration + .01f;
                using (var v6 = new BlackFlashClaudeV6Preview(stage, legacy))
                {
                    foreach (int yaw in angles)
                        Sequence($"full-{yaw}", "V6", 60, 60, time => v6.Render(shot, time, yaw, Pitch, 0));
                    Sequence("road", "V6", 60, 60, time => v6.Render(shot, time, 0, Pitch, 1));
                    v6.ScreenGain = 0;
                    Sequence("road-l0-off", "V6", 60, 60, time => v6.Render(shot, time, 0, Pitch, 1));
                    v6.CameraFeedback = false;
                    legacyWhite = Read(v6.Render(shot, .15f, 0, Pitch, 1));
                    legacyInactive = Read(v6.Render(shot, afterLegacy, 0, Pitch, 1));
                    Sequence("white", "V6-on", 60, 60, time => v6.Render(shot, time, 0, Pitch, 1));
                    v6.Layers = ClaudeV6Layers.L2 | ClaudeV6Layers.L3 | ClaudeV6Layers.L7;
                    foreach (int yaw in angles)
                        Sequence($"rupture-{yaw}", "V6", 60, 60, time => v6.Render(shot, time, yaw, Pitch, 0));
                    Sequence("peak", "V6", 84, 240, time => v6.Render(close, time, 45, Pitch, 0));
                }
                using (var noWhite = new BlackFlashClaudeV6Preview(stage, ablation))
                {
                    noWhite.ScreenGain = 0;
                    noWhite.CameraFeedback = false;
                    int v6White = Diff(legacyWhite, Read(noWhite.Render(shot, .15f, 0, Pitch, 1)));
                    Check("v6-white-isolation", v6White > 10, $"different pixels={v6White}");
                    int inactive = Diff(legacyInactive, Read(noWhite.Render(shot, afterLegacy, 0, Pitch, 1)));
                    Check("v6-white-outside-discharge", inactive == 0, $"different pixels={inactive} after candidate duration");
                    Sequence("white", "V6-off", 60, 60, time => noWhite.Render(shot, time, 0, Pitch, 1));
                }
                using (var v7 = new BlackFlashCodexV7Preview(profile, legacy))
                {
                    v7.White = false;
                    v7.Screen = false;
                    v7.CameraImpulse = false;
                    var sample = Read(v7.Render(shot, Peak, 0, Pitch, 1));
                    int ink = v7.Geometry.InkVertices, lights = v7.Geometry.LightVertices;
                    var whiteOffMask = Read(v7.Own);
                    v7.White = true;
                    var whiteOn = Read(v7.Render(shot, Peak, 0, Pitch, 1));
                    Check("v7-white-switch", Diff(sample, whiteOn) > 10 && Diff(whiteOffMask, Read(v7.Own)) == 0,
                        $"color pixels={Diff(sample, whiteOn)}, same body mask");
                    v7.White = false;
                    Read(v7.Render(shot, .9f * profile.timing, 90, Pitch, 1));
                    Check("finite-lifetime", v7.Geometry.InkVertices + v7.Geometry.LightVertices + v7.Geometry.WakeVertices == 0,
                        $"peak ink vertices={ink}, light vertices={lights}");
                    var second = Read(v7.Render(shot, Peak, 0, Pitch, 1));
                    Check("reverse-seek", Diff(sample, second) == 0, $"different pixels={Diff(sample, second)}");
                    int viewChange = Diff(sample, Read(v7.Render(shot, Peak, 90, Pitch, 1)));
                    Check("free-camera", viewChange > 100 && v7.Geometry.InkVertices == ink, $"side pixels={viewChange}");
                    int hidden = HiddenInk(v7, shot);
                    Check("road-depth-occlusion", hidden > 0, $"clipped ink pixels={hidden}");

                    v7.Screen = true;
                    v7.CameraImpulse = true;
                    foreach (int yaw in angles)
                        Sequence($"full-{yaw}", "V7", 60, 60, time => v7.Render(shot, time, yaw, Pitch, 0));
                    Sequence("road", "V7", 60, 60, time => v7.Render(shot, time, 0, Pitch, 1));
                    v7.Screen = false;
                    Sequence("road-l0-off", "V7", 60, 60, time => v7.Render(shot, time, 0, Pitch, 1));

                    v7.CameraImpulse = false;
                    Sequence("white", "V7-off", 60, 60, time => v7.Render(shot, time, 0, Pitch, 1));
                    v7.White = true;
                    Sequence("white", "V7-on", 60, 60, time => v7.Render(shot, time, 0, Pitch, 1));
                    v7.White = false;
                    v7.RuptureOnly = true;
                    foreach (int yaw in angles)
                        Sequence($"rupture-{yaw}", "V7", 60, 60, time => v7.Render(shot, time, yaw, Pitch, 0));
                    Sequence("peak", "V7", 84, 240, time => v7.Render(close, time, 45, Pitch, 0));
                    v7.RuptureOnly = false;
                    Sequence("shibuya", "V7", 60, 60, time => v7.Render(shot, time, 18, Pitch, 2));
                    Check("shibuya-scene-context", v7.RoadMeshes > 20, $"stage and stand-in meshes={v7.RoadMeshes}");
                }
                int remaining = Resources.FindObjectsOfTypeAll<Mesh>().Count(mesh => mesh.name.StartsWith("CODEX-V7 ", StringComparison.Ordinal))
                    + Resources.FindObjectsOfTypeAll<RenderTexture>().Count(texture => texture.name.StartsWith("CODEX-V7 ", StringComparison.Ordinal));
                Check("owned-render-resources", remaining == 0, $"remaining={remaining}");
                File.WriteAllLines(Path.Combine(root, "results.txt"), notes.Prepend($"{notes.Count - failures} PASS / {failures} FAIL"));
                File.WriteAllText(Path.Combine(root, "profile.json"), EditorJsonUtility.ToJson(profile, true));
                foreach (string note in notes) Debug.Log("[CODEX-V7] " + note);
                if (failures > 0) throw new InvalidOperationException($"CODEX-V7 checks failed: {failures}");

                void Sequence(string name, string take, int count, float fps, Func<float, Texture> render)
                {
                    for (int frame = 0; frame < count; frame++)
                        Read(render(frame / fps), Path.Combine(root, "frames", name, take, $"{frame:D4}.png"));
                }
            }
            finally { Object.DestroyImmediate(ablation); }
        }

        static int Diff(Color32[] a, Color32[] b)
        {
            int count = 0;
            for (int i = 0; i < a.Length; i++)
                if (Mathf.Abs(a[i].r - b[i].r) > 2 || Mathf.Abs(a[i].g - b[i].g) > 2 || Mathf.Abs(a[i].b - b[i].b) > 2)
                    count++;
            return count;
        }

        static int HiddenInk(BlackFlashCodexV7Preview preview, Rect shot)
        {
            // Some of the normal sweep is behind the road proxy at these ages and views.
            preview.Render(shot, .087f, 0, Pitch, 1);
            int Detect()
            {
                var own = Read(preview.Own);
                var visible = Read(preview.Visible);
                return own.Where((pixel, i) => pixel.r > 220 && visible[i].r < 220).Count();
            }
            int hidden = Detect();
            if (hidden > 0) return hidden;
            preview.Render(shot, .164f, 90, Pitch, 1);
            return Detect();
        }
    }
}
