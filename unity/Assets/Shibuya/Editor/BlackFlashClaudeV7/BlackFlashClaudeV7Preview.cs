using System;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    [Flags]
    public enum ClaudeV7Layers
    {
        None = 0, L0 = 1, L1 = 2, L2 = 4, L3 = 8, L4 = 16, L5 = 32, L6 = 64, L7 = 128, All = 255
    }

    // CLAUDE-V7 FULL COMPOSITE 프리뷰. 기존 Cohesion 후보 0(BASE)에서 무대 색·무대 깊이·P-CT만 받아 쓰고,
    // L0–L7은 이 폴더의 형상과 합성으로 만든다. 기존 후보의 설정·렌더는 읽기만 한다.
    public sealed class BlackFlashClaudeV7Preview : IDisposable
    {
        public ClaudeV7Layers Layers = ClaudeV7Layers.All;
        public float ScreenGain = 1;
        public bool CameraFeedback = true;   // VFX만 / VFX + 카메라 피드백 비교
        public Vector4 LastCamera { get; private set; }
        public Vector4 LastScreen { get; private set; }
        public Camera Camera => utility.camera;
        internal BlackFlashClaudeV7Geometry Geometry { get; private set; }
        internal RenderTexture Visibility => visibility;
        internal RenderTexture Emit => emit;
        internal RenderTexture Own => own;
        internal RenderTexture StageMatte => stageMask;
        public BlackFlashClaudeV7Profile Profile => profile;

        readonly BlackFlashClaudeV7Profile profile;
        readonly BlackFlashCohesionPreview baseline;
        readonly BlackFlashImpactPressureProfile pressure;
        readonly PreviewRenderUtility utility;
        readonly GameObject root;
        readonly Material compose;
        RenderTexture stage, stageMask, air, own, visibility, emit, smoke, glowSrc, glowTmp, glowA, glowQ, glowQTmp, glowB, result, shaken;
        bool disposed;

        public BlackFlashClaudeV7Preview(BlackFlashCohesionProfile basis, BlackFlashClaudeV7Profile settings)
        {
            if (basis == null || settings == null) throw new ArgumentException("기존 G·P-CT 설정과 CLAUDE-V7 설정이 필요합니다.");
            profile = settings;
            pressure = basis.current.baseline.source;
            try
            {
                baseline = new BlackFlashCohesionPreview(basis, 0);
                var cs = settings.compositeShader;
                if (cs == null || !cs.isSupported) throw new InvalidOperationException("CLAUDE-V7 합성 셰이더를 불러올 수 없습니다.");
                compose = new Material(cs) { name = "CLAUDE-V7 compose", hideFlags = HideFlags.HideAndDontSave };
                utility = new PreviewRenderUtility();
                Camera.allowHDR = true;
                Camera.clearFlags = CameraClearFlags.SolidColor;
                Camera.backgroundColor = Color.clear;
                Camera.nearClipPlane = .05f;
                Camera.farClipPlane = 100;
                root = new GameObject("CLAUDE-V7 preview root") { hideFlags = HideFlags.HideAndDontSave };
                utility.AddSingleGO(root);
                Geometry = new BlackFlashClaudeV7Geometry(settings, root.transform);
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
                bool On(ClaudeV7Layers f) => (Layers & f) != 0;

                baseline.Main = false;
                baseline.Pressure = false;
                Graphics.Blit(baseline.Render(rect, 0, yaw, pitch, shot), stage);
                baseline.Render(rect, 0, yaw, pitch, shot, 4);
                Graphics.Blit(baseline.Mask, stageMask);
                bool wantAir = On(ClaudeV7Layers.L4) && p.pctStrength > 0 && p.l4.Active(t);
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

                Graphics.Blit(Raw(rect, BlackFlashClaudeV7Geometry.BlackLayer), own);
                compose.SetTexture("_Matte", stageMask);
                compose.SetTexture("_Own", own);
                Graphics.Blit(null, visibility, compose, 0);

                Geometry.SetVisibility(visibility);
                Graphics.Blit(Raw(rect, BlackFlashClaudeV7Geometry.EmitLayer), emit);
                Graphics.Blit(Raw(rect, BlackFlashClaudeV7Geometry.SmokeLayer), smoke);

                // 발광: 반 해상도 근접 + 1/4 해상도 넓은 블러
                bool l3 = On(ClaudeV7Layers.L3) && p.l3.Active(t);
                compose.SetTexture("_Visibility", visibility);
                compose.SetTexture("_Emit", emit);
                float thinGlow = p.featThin ? p.thinGlowScale : 1;
                compose.SetVector("_Glow", new Vector4(p.glowTight * p.l3.strength * thinGlow, p.glowWide * p.l3.strength * thinGlow * (p.featDarkRed ? p.darkGlowWide : 1), l3 ? 1 : 0, 1));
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
                float gain = On(ClaudeV7Layers.L0) && p.l0.Active(t) ? ScreenGain * p.l0.strength : 0;
                float neg = t < p.negativeEnd ? p.negativeStrength * (1 - Smooth((t - p.negativeEnd * .75f) / (p.negativeEnd * .25f))) : 0;
                float grade, radial;
                if (p.featRedHold)
                {
                    // 붉은 정점 유지: 임팩트 프레임 직후 빠르게 차오른 뒤 유지 종료까지 평탄, 이후 감쇠 종료까지 부드럽게 빠진다
                    grade = p.gradeStrength * Smooth((t - p.gradeStart) / .02f) * (1 - Smooth((t - p.gradeHoldEnd) / Mathf.Max(.01f, p.gradeEnd - p.gradeHoldEnd)));
                }
                else grade = .8f * Smooth((t - .07f) / .03f) * (1 - Smooth((t - .12f) / .18f));
                if (p.featRadial)
                    radial = p.radialBlur * Smooth((t - p.negativeEnd * .6f) / .02f) * (1 - Smooth((t - p.gradeHoldEnd) / Mathf.Max(.01f, p.radialBlurEnd - p.gradeHoldEnd)));
                else radial = .09f * Smooth((t - .05f) / .02f) * (1 - Smooth((t - .083f) / .177f));
                float pinch = t < p.pinchEnd ? p.pinchStrength * (1 - t / Mathf.Max(.001f, p.pinchEnd)) : 0;
                LastScreen = gain * new Vector4(neg, grade, radial, pinch);
                compose.SetVector("_Screen", LastScreen);
                compose.SetVector("_Grade", p.featRedHold ? new Vector4(p.gradeRadius, p.gradeEdge, p.featDarkRed ? p.darkGradeContrast : p.gradeContrast, 0) : new Vector4(.75f, .25f, 0, 0));
                compose.SetVector("_Mode", new Vector4((int)p.impactFrame, p.featRedHold ? 1 : 0, p.featRadial ? 10 : 6, p.featDarkRed ? 1 : 0));
                var strikeScreen = Camera.WorldToViewportPoint(p.strikeDirection.normalized) - impact;
                var sd2 = new Vector2(strikeScreen.x * Camera.aspect, strikeScreen.y);
                sd2 = sd2.sqrMagnitude > 1e-8f ? sd2.normalized : Vector2.right;
                compose.SetVector("_StrikeDir", new Vector4(sd2.x, sd2.y, p.featRadial ? p.directionalBias : 0, 0));

                // L4 충격파·속도선·P-CT
                bool l4 = On(ClaudeV7Layers.L4) && p.l4.Active(t);
                float s4 = p.size * p.l4.size;
                float shockPh = Mathf.Clamp01((t - p.l4.start) / Mathf.Max(.01f, p.l4.lifetime * .6f));
                compose.SetVector("_Shock", l4 ? new Vector4(p.shockRadius * s4 * (1 - Mathf.Pow(1 - shockPh, 3)), p.shockStrength * p.l4.strength * (1 - shockPh), p.shockWidth * s4 * (.5f + shockPh), 0) : Vector4.zero);
                float stPh = Mathf.Clamp01((t - p.l4.start) / Mathf.Max(.01f, p.l4.lifetime * .55f));
                float stEnv = stPh < .1f ? stPh / .1f : 1 - Mathf.Pow((stPh - .1f) / .9f, 1.5f);
                var streak = l4 && stPh < 1 ? new Vector4(p.streakStrength * p.l4.strength * stEnv, p.streakInner * s4, Mathf.Lerp(p.streakInner + 2, p.streakOuter, 1 - (1 - stPh) * (1 - stPh)) * s4, p.streakCount) : Vector4.zero;
                // 방출 풍압: 주획이 무너지고 파편·번개가 나가는 시점의 두 번째 흰 압력 (첫 속도선과 별도 맥동)
                float relLife = p.featRadial ? p.releaseLife : .17f, relStrength = p.featRadial ? p.releaseStrength : .5f;
                float rlPh = (t - p.releaseStart) / Mathf.Max(.01f, relLife);
                if (l4 && rlPh >= 0 && rlPh < 1 && relStrength > 0)
                {
                    float rlEnv = rlPh < .12f ? rlPh / .12f : 1 - Mathf.Pow((rlPh - .12f) / .88f, 1.3f);
                    var rel = new Vector4(relStrength * p.l4.strength * rlEnv, (p.streakInner * .6f + 1.5f * rlPh) * s4, Mathf.Lerp(p.streakInner + 1.5f, p.streakOuter * .85f, 1 - (1 - rlPh) * (1 - rlPh)) * s4, p.streakCount * .7f);
                    if (rel.x > streak.x) streak = rel;
                }
                compose.SetVector("_Streak", p.featPressure ? Vector4.zero : streak);
                compose.SetColor("_StreakColor", p.streakColor);
                compose.SetTexture("_Air", wantAir ? (Texture)air : Texture2D.blackTexture);
                compose.SetVector("_AirP", wantAir ? new Vector4(p.pctStrength * p.l4.strength, p.pctSize * p.size, 0, 0) : Vector4.zero);

                // L3 에너지장·외곽
                int poseSeed = p.Step > 0 ? Mathf.FloorToInt(age / p.Step + 1e-4f) : 0;
                float fieldEnv = Smooth((t - p.l3.start) / .03f) * (1 - Smooth((t - p.fieldEnd * .45f) / Mathf.Max(.01f, p.fieldEnd * .55f)));
                if (t >= p.reigniteAt && t <= p.reigniteEnd) fieldEnv = Mathf.Max(fieldEnv, .55f * (1 - Smooth((t - p.reigniteAt) / Mathf.Max(.01f, p.reigniteEnd - p.reigniteAt))));
                compose.SetVector("_Field", l3 ? new Vector4(p.fieldStrength * p.l3.strength * fieldEnv * (p.featDarkRed ? p.darkFieldScale : 1), p.fieldRadius * p.size * p.l3.size * (.75f + .25f * Smooth((t - p.l3.start) / .08f)), p.fieldStreaks, poseSeed % 97) : Vector4.zero);
                compose.SetColor("_FieldColor", p.fieldColor);
                compose.SetColor("_FieldHot", p.featDarkRed ? p.darkFieldHot : p.fieldHotColor);
                compose.SetColor("_GlowColor", p.featDarkRed ? p.darkGlowColor : p.glowColor);
                compose.SetTexture("_GlowA", glowA);
                compose.SetTexture("_GlowB", glowB);
                compose.SetVector("_Rim", l3 ? new Vector4(1, p.rimWidth * (p.featThin ? p.thinRimScale : 1) * (p.featDarkRed ? p.darkRimScale : 1), poseSeed % 89, 0) : Vector4.zero);
                compose.SetColor("_RimColor", p.featDarkRed ? p.darkRimColor : p.rimColor);
                compose.SetColor("_BlackColor", p.featDeepBlack ? p.inkBlack : p.blackColor);
                compose.SetFloat("_BodyProtect", p.featDarkRed ? p.darkBodyProtect : p.featDeepBlack ? p.bodyProtect : 1);
                compose.SetFloat("_SmokeOcclude", p.featSphere ? p.cloudOcclude : 0);

                // L1
                bool l1 = On(ClaudeV7Layers.L1) && p.l1.Active(t);
                float ph1 = p.l1.Phase(t);
                compose.SetVector("_Contact", l1 ? new Vector4(p.l1.strength * Mathf.Pow(1 - ph1, 1.6f), p.contactSize * p.size * p.l1.size * (1 + .6f * ph1), p.contactSpikes, (p.seed % 13) * .48f + ph1 * .3f) : Vector4.zero);
                compose.SetColor("_ContactColor", p.contactColor);
                float popPh = Mathf.Clamp01(t / Mathf.Max(.01f, p.l1.lifetime * .75f));
                compose.SetVector("_Pop", l1 && popPh < 1 ? new Vector4(p.popRadius * p.size * p.l1.size * (1 - Mathf.Pow(1 - popPh, 3)), p.popStrength * p.l1.strength * Mathf.Pow(1 - popPh, 1.5f), .3f * p.size * (.5f + popPh), 0) : Vector4.zero);

                compose.SetTexture("_Smoke", smoke);
                compose.SetTexture("_Matte", stageMask);
                Graphics.Blit(stage, result, compose, 3);

                // 카메라 피드백 (독립 QA 화면 변환). 실제 전투 카메라·히트스톱은 건드리지 않는다.
                LastCamera = Vector4.zero;
                if (CameraFeedback && p.featCamera && p.cameraFeedback && t >= 0)
                {
                    float shakeEnv = t < p.shakeEnd ? Mathf.Pow(1 - t / Mathf.Max(.01f, p.shakeEnd), 2) : 0;
                    float f = t * p.shakeFrequency;
                    float nx = Mathf.Sin(f * 6.283f) * .6f + Mathf.Sin(f * 11.7f + 1.3f) * .4f;
                    float ny = Mathf.Sin(f * 7.9f + 2.1f) * .6f + Mathf.Sin(f * 13.3f + .4f) * .4f;
                    float amp = p.shakeAmplitude * shakeEnv;
                    float zoom = 1 + p.zoomPunch * (t < p.zoomEnd ? Mathf.Pow(1 - t / Mathf.Max(.01f, p.zoomEnd), 2.2f) : 0);
                    var off = new Vector2(nx * amp, ny * amp);
                    zoom = Mathf.Max(zoom, 1 + 2.2f * Mathf.Max(Mathf.Abs(off.x), Mathf.Abs(off.y)));
                    float rot = (nx - ny) * .5f * amp * 1.5f;
                    LastCamera = new Vector4(off.x, off.y, zoom, rot);
                    if (zoom > 1.0001f || amp > 1e-6f)
                    {
                        compose.SetVector("_Cam", LastCamera);
                        Graphics.Blit(result, shaken, compose, 4);
                        return shaken;
                    }
                }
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
                var rt = new RenderTexture(cw, ch, 0, format) { name = "CLAUDE-V7 " + name, hideFlags = HideFlags.HideAndDontSave, filterMode = filter, wrapMode = TextureWrapMode.Clamp };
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
            shaken = Create("camera feedback", w, h, RenderTextureFormat.ARGBHalf, FilterMode.Bilinear);
        }

        void Release()
        {
            foreach (var rt in new[] { stage, stageMask, air, own, visibility, emit, smoke, glowSrc, glowTmp, glowA, glowQ, glowQTmp, glowB, result, shaken })
            {
                if (rt == null) continue;
                if (RenderTexture.active == rt) RenderTexture.active = null;
                rt.Release();
                Object.DestroyImmediate(rt);
            }
            stage = stageMask = air = own = visibility = emit = smoke = glowSrc = glowTmp = glowA = glowQ = glowQTmp = glowB = result = shaken = null;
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
