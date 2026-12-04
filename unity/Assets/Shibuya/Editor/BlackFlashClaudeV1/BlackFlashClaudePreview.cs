using System;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    // CLAUDE-V1 비교 프리뷰.
    // 기존 BlackFlashCohesionPreview(MOTION-REFINED 경로)를 수정 없이 호출해 G·P-CT·L1·L5를 얻고,
    // CLAUDE 모드에서는 기존 L7(C)을 끈 뒤 독립 L7을 같은 카메라·깊이 버퍼 위에 합성한다.
    public sealed class BlackFlashClaudePreview : IDisposable
    {
        public readonly bool Claude;
        public bool Main = true, Pressure = true, L7 = true, ContactLight, Haze, ScreenImpact;
        public int Layer;

        readonly BlackFlashCohesionPreview cohesion;
        readonly BlackFlashClaudeProfile profile;
        readonly BlackFlashClaudeGeometry geometry;
        readonly PreviewRenderUtility utility;
        readonly GameObject root;
        readonly Material mask, compose;
        RenderTexture mineRT, visRT, blurRT, glowRT, outRT;
        bool disposed;

        internal BlackFlashClaudeGeometry Geometry => geometry;
        public RenderTexture Visibility => visRT;
        public Camera Camera => cohesion.Camera;
        public float LastNegative { get; private set; }
        public float LastGrade { get; private set; }
        public float LastRadial { get; private set; }

        public BlackFlashClaudePreview(BlackFlashCohesionProfile baseline, BlackFlashMotionProfile motion, BlackFlashClaudeProfile settings, bool claude)
        {
            if (baseline == null || motion == null || settings == null || settings.maskShader == null || settings.compositeShader == null)
                throw new ArgumentException("기존 Cohesion·Motion 설정과 CLAUDE-V1 설정·셰이더가 필요합니다.");
            Claude = claude;
            profile = Object.Instantiate(settings);
            profile.hideFlags = HideFlags.HideAndDontSave;
            profile.ValidateValues();
            try
            {
                cohesion = new BlackFlashCohesionPreview(baseline, BlackFlashCohesionPreview.MotionCandidate, motion);
                geometry = new BlackFlashClaudeGeometry();
                utility = new PreviewRenderUtility();
                utility.camera.cullingMask = 1 << 31;
                utility.camera.allowHDR = true;
                utility.camera.clearFlags = CameraClearFlags.SolidColor;
                utility.camera.backgroundColor = Color.clear;
                utility.camera.nearClipPlane = .05f;
                utility.camera.farClipPlane = 100;
                root = new GameObject("CLAUDE-V1 owned preview") { hideFlags = HideFlags.HideAndDontSave, layer = 31 };
                utility.AddSingleGO(root);
                mask = new Material(profile.maskShader) { name = "CLAUDE-V1 owned mask", hideFlags = HideFlags.HideAndDontSave };
                compose = new Material(profile.compositeShader) { name = "CLAUDE-V1 owned composite", hideFlags = HideFlags.HideAndDontSave };
                var go = new GameObject("CLAUDE-V1 owned L7") { hideFlags = HideFlags.HideAndDontSave, layer = 31 };
                go.transform.SetParent(root.transform, false);
                go.AddComponent<MeshFilter>().sharedMesh = geometry.Mesh;
                var r = go.AddComponent<MeshRenderer>();
                r.sharedMaterial = mask;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                r.receiveShadows = false;
            }
            catch { Dispose(); throw; }
        }

        public float Duration => Mathf.Max(profile.Duration, .7f);

        RenderTexture Buffer(RenderTexture current, int w, int h, RenderTextureFormat format, string name)
        {
            if (current != null && current.width == w && current.height == h) return current;
            Free(current);
            var rt = new RenderTexture(w, h, 0, format) { name = "CLAUDE-V1 owned " + name, hideFlags = HideFlags.HideAndDontSave, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            rt.Create();
            return rt;
        }

        static void Free(RenderTexture rt)
        {
            if (rt == null) return;
            if (RenderTexture.active == rt) RenderTexture.active = null;
            rt.Release();
            Object.DestroyImmediate(rt);
        }

        void ScreenImpactAt(float age)
        {
            float q = BlackFlashClaudeGeometry.Quantize(age, profile.poseStep);
            float negative = 0;
            if (ScreenImpact)
            {
                if (q < profile.negativeDuration) negative = 1;
                if (profile.reignitionNegative && profile.thornSets != null)
                    for (int i = 1; i < profile.thornSets.Length; i++)
                    {
                        var s = profile.thornSets[i];
                        if (s != null && s.enabled && s.negativeFlash && q >= s.ignite && q < s.ignite + profile.reignitionNegativeDuration) negative = 1;
                    }
            }
            float gradeK = 1 - Mathf.Clamp01((q - profile.negativeDuration) / Mathf.Max(.01f, profile.redGradeEnd - profile.negativeDuration));
            float radialK = 1 - Mathf.Clamp01(q / Mathf.Max(.01f, profile.radialBlurEnd));
            LastNegative = negative;
            LastGrade = ScreenImpact && negative < .5f && q >= profile.negativeDuration ? profile.redGrade * Mathf.Pow(gradeK, .7f) : 0;
            LastRadial = ScreenImpact && negative < .5f ? profile.radialBlur * radialK * radialK : 0;
        }

        public Texture Render(Rect rect, float age, float yaw, float pitch, int stage = 0)
        {
            cohesion.Main = Main;
            cohesion.Pressure = Pressure;
            cohesion.Fixture = 0;
            cohesion.ContactLight = ContactLight;
            cohesion.Haze = Haze;
            bool existingL7 = !Claude && L7;
            cohesion.Core = cohesion.Outgoing = existingL7;
            cohesion.Connected = cohesion.Independent = true;
            var baseTex = cohesion.Render(rect, age, yaw, pitch, stage, 0);
            ScreenImpactAt(age);
            bool own = Claude && L7;
            if (!own && !ScreenImpact && Layer == 0) return baseTex;

            int w = Mathf.Clamp((int)rect.width, 32, 1600), h = Mathf.Clamp((int)rect.height, 32, 1600);
            mineRT = Buffer(mineRT, w, h, RenderTextureFormat.ARGBFloat, "mask");
            visRT = Buffer(visRT, w, h, RenderTextureFormat.ARGBHalf, "visibility");
            blurRT = Buffer(blurRT, w, h, RenderTextureFormat.RHalf, "blur");
            glowRT = Buffer(glowRT, w, h, RenderTextureFormat.RHalf, "glow");
            outRT = Buffer(outRT, w, h, RenderTextureFormat.ARGBHalf, "composite");

            var prior = RenderTexture.active;
            try
            {
                if (own) geometry.Build(profile, age);
                else geometry.Mesh.Clear();
                var cam = utility.camera;
                var src = cohesion.Camera;
                cam.transform.SetPositionAndRotation(src.transform.position, src.transform.rotation);
                cam.fieldOfView = src.fieldOfView;
                utility.BeginPreview(new Rect(0, 0, w, h), GUIStyle.none);
                Texture raw;
                try { utility.Render(true); }
                finally { raw = utility.EndPreview(); }
                Graphics.Blit(raw, mineRT);

                compose.SetTexture("_Mine", mineRT);
                compose.SetTexture("_Shared", cohesion.Mask != null ? (Texture)cohesion.Mask : Texture2D.blackTexture);
                compose.SetFloat("_UseShared", cohesion.Mask != null ? 1 : 0);
                Graphics.Blit(null, visRT, compose, 0);

                float px = h / 480f;
                compose.SetTexture("_Vis", visRT);
                compose.SetFloat("_BlurRadius", profile.glowRadius * px);
                compose.SetVector("_BlurDir", new Vector4(1f / w, 0, 0, 0));
                Graphics.Blit(visRT, blurRT, compose, 1);
                compose.SetTexture("_Vis", blurRT);
                compose.SetVector("_BlurDir", new Vector4(0, 1f / h, 0, 0));
                Graphics.Blit(blurRT, glowRT, compose, 1);

                Vector3 impact = src.WorldToViewportPoint(Vector3.zero);
                compose.SetTexture("_Vis", visRT);
                compose.SetTexture("_Glow", glowRT);
                compose.SetColor("_Black", profile.blackColor);
                compose.SetColor("_Rim", profile.rimColor);
                compose.SetColor("_GlowColor", profile.glowColor);
                compose.SetFloat("_RimWidth", profile.rimWidth * px);
                compose.SetFloat("_GlowStrength", own ? profile.glowStrength : 0);
                compose.SetFloat("_Layer", Layer);
                compose.SetFloat("_Negative", LastNegative);
                compose.SetFloat("_Grade", LastGrade);
                compose.SetFloat("_Radial", LastRadial);
                compose.SetVector("_Impact", new Vector4(impact.x, impact.y, 0, 0));
                Graphics.Blit(baseTex, outRT, compose, 2);
                return outRT;
            }
            finally { RenderTexture.active = prior; }
        }

        public Texture2D Capture(float age, float yaw, float pitch, int stage, int width, int height)
        {
            var src = Render(new Rect(0, 0, width, height), age, yaw, pitch, stage);
            var rt = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32);
            var prior = RenderTexture.active;
            try
            {
                Graphics.Blit(src, rt);
                RenderTexture.active = rt;
                var t = new Texture2D(width, height, TextureFormat.RGBA32, false);
                t.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                t.Apply();
                return t;
            }
            finally { RenderTexture.active = prior; RenderTexture.ReleaseTemporary(rt); }
        }

        public Color[] ReadVisibility()
        {
            if (visRT == null) return Array.Empty<Color>();
            var prior = RenderTexture.active;
            try
            {
                RenderTexture.active = visRT;
                var t = new Texture2D(visRT.width, visRT.height, TextureFormat.RGBAFloat, false, true);
                t.ReadPixels(new Rect(0, 0, visRT.width, visRT.height), 0, 0);
                t.Apply();
                var c = t.GetPixels();
                Object.DestroyImmediate(t);
                return c;
            }
            finally { RenderTexture.active = prior; }
        }

        public Color[] ReadShared()
        {
            var m = cohesion.Mask;
            if (m == null) return Array.Empty<Color>();
            var prior = RenderTexture.active;
            try
            {
                RenderTexture.active = m;
                var t = new Texture2D(m.width, m.height, TextureFormat.RGBAFloat, false, true);
                t.ReadPixels(new Rect(0, 0, m.width, m.height), 0, 0);
                t.Apply();
                var c = t.GetPixels();
                Object.DestroyImmediate(t);
                return c;
            }
            finally { RenderTexture.active = prior; }
        }

        public Color[] ReadMine()
        {
            if (mineRT == null) return Array.Empty<Color>();
            var prior = RenderTexture.active;
            try
            {
                RenderTexture.active = mineRT;
                var t = new Texture2D(mineRT.width, mineRT.height, TextureFormat.RGBAFloat, false, true);
                t.ReadPixels(new Rect(0, 0, mineRT.width, mineRT.height), 0, 0);
                t.Apply();
                var c = t.GetPixels();
                Object.DestroyImmediate(t);
                return c;
            }
            finally { RenderTexture.active = prior; }
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            Free(mineRT); Free(visRT); Free(blurRT); Free(glowRT); Free(outRT);
            mineRT = visRT = blurRT = glowRT = outRT = null;
            geometry?.Dispose();
            if (root != null) Object.DestroyImmediate(root);
            if (mask != null) Object.DestroyImmediate(mask);
            if (compose != null) Object.DestroyImmediate(compose);
            utility?.Cleanup();
            cohesion?.Dispose();
            if (profile != null) Object.DestroyImmediate(profile);
        }
    }
}
