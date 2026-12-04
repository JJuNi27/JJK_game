using System;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    [Flags]
    public enum ClaudeV2Layers
    {
        None = 0, L0 = 1, L1 = 2, L2 = 4, L3 = 8, L4 = 16, L5 = 32, L6 = 64, L7 = 128, All = 255
    }

    // CLAUDE-V2 FULL COMPOSITE 프리뷰. 기존 Cohesion 후보 0(BASE)에서 무대 색·무대 깊이·P-CT만 받아 쓰고,
    // L0–L7은 이 폴더의 형상과 합성으로 만든다. 기존 후보의 설정·렌더는 읽기만 한다.
    public sealed class BlackFlashClaudeV2Preview : IDisposable
    {
        public ClaudeV2Layers Layers = ClaudeV2Layers.All;
        public float ScreenGain = 1;
        public Vector4 LastScreen { get; private set; }
        public Camera Camera => utility.camera;
        internal BlackFlashClaudeV2Geometry Geometry { get; private set; }
        internal RenderTexture Visibility => visibility;
        internal RenderTexture Emit => emit;
        internal RenderTexture Own => own;
        internal RenderTexture StageMatte => stageMask;
        public BlackFlashClaudeV2Profile Profile => profile;

        readonly BlackFlashClaudeV2Profile profile;
        readonly BlackFlashCohesionPreview baseline;
        readonly BlackFlashImpactPressureProfile pressure;
        readonly PreviewRenderUtility utility;
        readonly GameObject root;
        readonly Material compose;
        RenderTexture stage, stageMask, air, own, visibility, emit, smoke, glowSrc, glowTmp, glowA, glowQ, glowQTmp, glowB, result;
        bool disposed;

        public BlackFlashClaudeV2Preview(BlackFlashCohesionProfile basis, BlackFlashClaudeV2Profile settings)
        {
            if (basis == null || settings == null) throw new ArgumentException("기존 G·P-CT 설정과 CLAUDE-V2 설정이 필요합니다.");
            profile = settings;
            pressure = basis.current.baseline.source;
            try
            {
                baseline = new BlackFlashCohesionPreview(basis, 0);
                var cs = settings.compositeShader;
                if (cs == null || !cs.isSupported) throw new InvalidOperationException("CLAUDE-V2 합성 셰이더를 불러올 수 없습니다.");
                compose = new Material(cs) { name = "CLAUDE-V2 compose", hideFlags = HideFlags.HideAndDontSave };
                utility = new PreviewRenderUtility();
                Camera.allowHDR = true;
                Camera.clearFlags = CameraClearFlags.SolidColor;
                Camera.backgroundColor = Color.clear;
                Camera.nearClipPlane = .05f;
                Camera.farClipPlane = 100;
                root = new GameObject("CLAUDE-V2 preview root") { hideFlags = HideFlags.HideAndDontSave };
                utility.AddSingleGO(root);
                Geometry = new BlackFlashClaudeV2Geometry(settings, root.transform);
            }
            catch { Dispose(); throw; }
        }

        public float Duration => profile.Duration;

        static float Smooth(float x) { x = Mathf.Clamp01(x); return x * x * (3 - 2 * x); }

        public Texture Render(Rect rect, float age, float yaw, float pitch, int shot)
        {
            int w = Mathf.Clamp((int)rect.width, 32, 1600), h = Mathf.Clamp((int)rect.height, 32, 1600);
            rect = new Rect(0, 0, w, h);
            Buffers(w, h);
            var prior = RenderTexture.active;
            try
            {
                var p = profile;
                float t = age / Mathf.Max(.1f, p.timeScale);
                bool On(ClaudeV2Layers f) => (Layers & f) != 0;

                baseline.Main = false;
                baseline.Pressure = false;
                Graphics.Blit(baseline.Render(rect, 0, yaw, pitch, shot), stage);
                baseline.Render(rect, 0, yaw, pitch, shot, 4);
                Graphics.Blit(baseline.Mask, stageMask);
                bool wantAir = On(ClaudeV2Layers.L4) && p.pctStrength > 0 && p.l4.Active(t);
                if (wantAir)
                {
                    baseline.Pressure = true;
                    float tp = Mathf.Lerp(pressure.start, pressure.End, p.l4.Phase(t));
                    Graphics.Blit(baseline.Render(rect, tp, yaw, pitch, shot), air);
                    baseline.Pressure = false;
                }

                var source = baseline.G.Camera;
                Camera.transform.SetPositionAndRotation(source.transform.position, source.transform.rotation);
                Camera.fieldOfView = source.fieldOfView;
                Geometry.Sample(age, Camera.transform.position, Layers);

                Graphics.Blit(Raw(rect, BlackFlashClaudeV2Geometry.BlackLayer), own);
                compose.SetTexture("_Matte", stageMask);
                compose.SetTexture("_Own", own);
                Graphics.Blit(null, visibility, compose, 0);

                Geometry.SetVisibility(visibility);
                Graphics.Blit(Raw(rect, BlackFlashClaudeV2Geometry.EmitLayer), emit);
                Graphics.Blit(Raw(rect, BlackFlashClaudeV2Geometry.SmokeLayer), smoke);

                // 발광: 반 해상도 근접 + 1/4 해상도 넓은 블러
                bool l3 = On(ClaudeV2Layers.L3) && p.l3.Active(t);
                compose.SetTexture("_Visibility", visibility);
                compose.SetTexture("_Emit", emit);
                compose.SetVector("_Glow", new Vector4(p.glowTight * p.l3.strength, p.glowWide * p.l3.strength, l3 ? 1 : 0, 1));
                Graphics.Blit(null, glowSrc, compose, 1);
                float scale480 = h / 480f;
                BlurPair(glowSrc, glowTmp, glowA, p.glowTightRadius * scale480 / 2 / 4);
                Graphics.Blit(glowSrc, glowQ);
                BlurPair(glowQ, glowQTmp, glowB, p.glowWideRadius * scale480 / 4 / 4);

                var impact = Camera.WorldToViewportPoint(Vector3.zero);
                var oneUp = Camera.WorldToViewportPoint(Camera.transform.up);
                float perMeter = Mathf.Abs(oneUp.y - impact.y);
                compose.SetVector("_Impact", new Vector4(impact.x, impact.y, impact.z / 20, perMeter));

                // L0
                float gain = On(ClaudeV2Layers.L0) && p.l0.Active(t) ? ScreenGain * p.l0.strength : 0;
                float neg = t < p.negativeEnd ? p.negativeStrength * (1 - Smooth((t - p.negativeEnd * .75f) / (p.negativeEnd * .25f))) : 0;
                float grade = p.gradeStrength * Smooth((t - p.gradeStart) / .03f) * (1 - Smooth((t - p.gradeStart - .05f) / Mathf.Max(.01f, p.gradeEnd - p.gradeStart - .05f)));
                float radial = p.radialBlur * Smooth((t - p.negativeEnd * .6f) / .02f) * (1 - Smooth((t - p.negativeEnd) / Mathf.Max(.01f, p.radialBlurEnd - p.negativeEnd)));
                float pinch = t < p.pinchEnd ? p.pinchStrength * (1 - t / Mathf.Max(.001f, p.pinchEnd)) : 0;
                LastScreen = gain * new Vector4(neg, grade, radial, pinch);
                compose.SetVector("_Screen", LastScreen);
                compose.SetVector("_Grade", new Vector4(p.gradeRadius, p.gradeEdge, 0, 0));

                // L4 충격파·속도선·P-CT
                bool l4 = On(ClaudeV2Layers.L4) && p.l4.Active(t);
                float s4 = p.size * p.l4.size;
                float shockPh = Mathf.Clamp01((t - p.l4.start) / Mathf.Max(.01f, p.l4.lifetime * .6f));
                compose.SetVector("_Shock", l4 ? new Vector4(p.shockRadius * s4 * (1 - Mathf.Pow(1 - shockPh, 3)), p.shockStrength * p.l4.strength * (1 - shockPh), p.shockWidth * s4 * (.5f + shockPh), 0) : Vector4.zero);
                float stPh = Mathf.Clamp01((t - p.l4.start) / Mathf.Max(.01f, p.l4.lifetime * .55f));
                float stEnv = stPh < .1f ? stPh / .1f : 1 - Mathf.Pow((stPh - .1f) / .9f, 1.5f);
                var streak = l4 && stPh < 1 ? new Vector4(p.streakStrength * p.l4.strength * stEnv, p.streakInner * s4, Mathf.Lerp(p.streakInner + 2, p.streakOuter, 1 - (1 - stPh) * (1 - stPh)) * s4, p.streakCount) : Vector4.zero;
                // 방출 풍압: 주획이 무너지고 파편·번개가 나가는 시점의 두 번째 흰 압력 (첫 속도선과 별도 맥동)
                float rlPh = (t - p.releaseStart) / Mathf.Max(.01f, p.releaseLife);
                if (l4 && rlPh >= 0 && rlPh < 1 && p.releaseStrength > 0)
                {
                    float rlEnv = rlPh < .12f ? rlPh / .12f : 1 - Mathf.Pow((rlPh - .12f) / .88f, 1.3f);
                    var rel = new Vector4(p.releaseStrength * p.l4.strength * rlEnv, (p.streakInner * .6f + 1.5f * rlPh) * s4, Mathf.Lerp(p.streakInner + 1.5f, p.streakOuter * .85f, 1 - (1 - rlPh) * (1 - rlPh)) * s4, p.streakCount * .7f);
                    if (rel.x > streak.x) streak = rel;
                }
                compose.SetVector("_Streak", streak);
                compose.SetColor("_StreakColor", p.streakColor);
                compose.SetTexture("_Air", wantAir ? (Texture)air : Texture2D.blackTexture);
                compose.SetVector("_AirP", wantAir ? new Vector4(p.pctStrength * p.l4.strength, p.pctSize * p.size, 0, 0) : Vector4.zero);

                // L3 에너지장·외곽
                int poseSeed = p.Step > 0 ? Mathf.FloorToInt(age / p.Step + 1e-4f) : 0;
                float fieldEnv = Smooth((t - p.l3.start) / .03f) * (1 - Smooth((t - p.fieldEnd * .45f) / Mathf.Max(.01f, p.fieldEnd * .55f)));
                if (t >= p.reigniteAt && t <= p.reigniteEnd) fieldEnv = Mathf.Max(fieldEnv, .55f * (1 - Smooth((t - p.reigniteAt) / Mathf.Max(.01f, p.reigniteEnd - p.reigniteAt))));
                compose.SetVector("_Field", l3 ? new Vector4(p.fieldStrength * p.l3.strength * fieldEnv, p.fieldRadius * p.size * p.l3.size * (.75f + .25f * Smooth((t - p.l3.start) / .08f)), p.fieldStreaks, poseSeed % 97) : Vector4.zero);
                compose.SetColor("_FieldColor", p.fieldColor);
                compose.SetColor("_FieldHot", p.fieldHotColor);
                compose.SetColor("_GlowColor", p.glowColor);
                compose.SetTexture("_GlowA", glowA);
                compose.SetTexture("_GlowB", glowB);
                compose.SetVector("_Rim", l3 ? new Vector4(1, p.rimWidth, poseSeed % 89, 0) : Vector4.zero);
                compose.SetColor("_RimColor", p.rimColor);
                compose.SetColor("_BlackColor", p.blackColor);

                // L1
                bool l1 = On(ClaudeV2Layers.L1) && p.l1.Active(t);
                float ph1 = p.l1.Phase(t);
                compose.SetVector("_Contact", l1 ? new Vector4(p.l1.strength * Mathf.Pow(1 - ph1, 1.6f), p.contactSize * p.size * p.l1.size * (1 + .6f * ph1), p.contactSpikes, (p.seed % 13) * .48f + ph1 * .3f) : Vector4.zero);
                compose.SetColor("_ContactColor", p.contactColor);
                float popPh = Mathf.Clamp01(t / Mathf.Max(.01f, p.l1.lifetime * .75f));
                compose.SetVector("_Pop", l1 && popPh < 1 ? new Vector4(p.popRadius * p.size * p.l1.size * (1 - Mathf.Pow(1 - popPh, 3)), p.popStrength * p.l1.strength * Mathf.Pow(1 - popPh, 1.5f), .3f * p.size * (.5f + popPh), 0) : Vector4.zero);

                compose.SetTexture("_Smoke", smoke);
                compose.SetTexture("_Matte", stageMask);
                Graphics.Blit(stage, result, compose, 3);
                return result;
            }
            finally { RenderTexture.active = prior; }
        }

        void BlurPair(RenderTexture src, RenderTexture tmp, RenderTexture dst, float texels)
        {
            texels = Mathf.Max(.5f, texels);
            compose.SetVector("_BlurDir", new Vector4(texels / src.width, 0, 0, 0));
            Graphics.Blit(src, tmp, compose, 2);
            compose.SetVector("_BlurDir", new Vector4(0, texels / src.height, 0, 0));
            Graphics.Blit(tmp, dst, compose, 2);
        }

        public Texture2D Capture(float age, float yaw, float pitch, int shot, int width, int height)
        {
            var src = Render(new Rect(0, 0, width, height), age, yaw, pitch, shot);
            var rt = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var prior = RenderTexture.active;
            try
            {
                Graphics.Blit(src, rt);
                RenderTexture.active = rt;
                var tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
                tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                tex.Apply();
                return tex;
            }
            finally { RenderTexture.active = prior; RenderTexture.ReleaseTemporary(rt); }
        }

        internal Color[] Read(RenderTexture rt)
        {
            var prior = RenderTexture.active;
            try
            {
                RenderTexture.active = rt;
                var t = new Texture2D(rt.width, rt.height, TextureFormat.RGBAFloat, false, true);
                t.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
                t.Apply();
                var c = t.GetPixels();
                Object.DestroyImmediate(t);
                return c;
            }
            finally { RenderTexture.active = prior; }
        }

        Texture Raw(Rect rect, int layer)
        {
            Camera.cullingMask = 1 << layer;
            utility.BeginPreview(rect, GUIStyle.none);
            try { utility.Render(true); }
            catch { utility.EndPreview(); throw; }
            return utility.EndPreview();
        }

        void Buffers(int w, int h)
        {
            if (stage != null && stage.width == w && stage.height == h) return;
            Release();
            RenderTexture Create(string name, int cw, int ch, RenderTextureFormat format, FilterMode filter)
            {
                var rt = new RenderTexture(cw, ch, 0, format) { name = "CLAUDE-V2 " + name, hideFlags = HideFlags.HideAndDontSave, filterMode = filter, wrapMode = TextureWrapMode.Clamp };
                rt.Create();
                return rt;
            }
            int hw = Mathf.Max(8, w / 2), hh = Mathf.Max(8, h / 2), qw = Mathf.Max(4, w / 4), qh = Mathf.Max(4, h / 4);
            stage = Create("stage", w, h, RenderTextureFormat.ARGBHalf, FilterMode.Bilinear);
            air = Create("P-CT", w, h, RenderTextureFormat.ARGBHalf, FilterMode.Bilinear);
            stageMask = Create("stage matte", w, h, RenderTextureFormat.ARGBFloat, FilterMode.Point);
            own = Create("black bodies", w, h, RenderTextureFormat.ARGBFloat, FilterMode.Point);
            visibility = Create("visibility", w, h, RenderTextureFormat.ARGBFloat, FilterMode.Point);
            emit = Create("emit", w, h, RenderTextureFormat.ARGBHalf, FilterMode.Bilinear);
            smoke = Create("smoke", w, h, RenderTextureFormat.ARGBHalf, FilterMode.Bilinear);
            glowSrc = Create("glow src", hw, hh, RenderTextureFormat.RHalf, FilterMode.Bilinear);
            glowTmp = Create("glow tmp", hw, hh, RenderTextureFormat.RHalf, FilterMode.Bilinear);
            glowA = Create("glow tight", hw, hh, RenderTextureFormat.RHalf, FilterMode.Bilinear);
            glowQ = Create("glow quarter", qw, qh, RenderTextureFormat.RHalf, FilterMode.Bilinear);
            glowQTmp = Create("glow quarter tmp", qw, qh, RenderTextureFormat.RHalf, FilterMode.Bilinear);
            glowB = Create("glow wide", qw, qh, RenderTextureFormat.RHalf, FilterMode.Bilinear);
            result = Create("result", w, h, RenderTextureFormat.ARGBHalf, FilterMode.Bilinear);
        }

        void Release()
        {
            foreach (var rt in new[] { stage, stageMask, air, own, visibility, emit, smoke, glowSrc, glowTmp, glowA, glowQ, glowQTmp, glowB, result })
            {
                if (rt == null) continue;
                if (RenderTexture.active == rt) RenderTexture.active = null;
                rt.Release();
                Object.DestroyImmediate(rt);
            }
            stage = stageMask = air = own = visibility = emit = smoke = glowSrc = glowTmp = glowA = glowQ = glowQTmp = glowB = result = null;
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            Release();
            Geometry?.Dispose();
            if (root != null) Object.DestroyImmediate(root);
            utility?.Cleanup();
            if (compose != null) Object.DestroyImmediate(compose);
            baseline?.Dispose();
        }
    }
}
