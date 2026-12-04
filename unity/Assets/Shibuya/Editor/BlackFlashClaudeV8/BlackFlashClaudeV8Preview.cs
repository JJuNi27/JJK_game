using System;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    // CODEX-V7 프리뷰(무대·깊이·후광 경로)를 그대로 따르고, 개선 단계가 켜진 묶음만 합성 값을 바꾼다.
    internal sealed class BlackFlashClaudeV8Preview : IDisposable
    {
        internal const float Pitch = BlackFlashCodexV7Preview.Pitch;
        internal const string CompositeShader = "Hidden/JJK/BlackFlashClaudeV8Composite";
        internal static BlackFlashCohesionProfile StageProfile => BlackFlashCodexV7Preview.StageProfile;

        readonly BlackFlashClaudeV8Profile settings;
        readonly BlackFlashCohesionPreview baseline;
        readonly BlackFlashImpactPressureProfile pressure;
        readonly PreviewRenderUtility utility;
        readonly GameObject root;
        readonly Material composite;
        readonly BlackFlashClaudeV8Geometry geometry;
        BlackFlashCodexV7Road road;
        RenderTexture stage, matte, own, visible, emit, wake, air, source, scratch, tight, wide, result, moved;
        bool disposed;

        internal bool Screen = true, CameraImpulse = true, RuptureOnly, White;
        internal BlackFlashClaudeV8Geometry Geometry => geometry;
        internal BlackFlashClaudeV8Profile Settings => settings;
        internal RenderTexture Own => own;
        internal RenderTexture Visible => visible;
        internal int RoadMeshes => road?.MeshCount ?? 0;

        internal BlackFlashClaudeV8Preview(BlackFlashClaudeV8Profile settings, BlackFlashClaudeV6Profile legacy)
        {
            this.settings = settings;
            var basis = StageProfile;
            var shader = Shader.Find(CompositeShader);
            if (basis == null || legacy == null || shader == null || legacy.maskShader == null || legacy.emitShader == null)
                throw new InvalidOperationException("흑섬 검수 무대와 합성 셰이더를 불러올 수 없습니다.");
            pressure = basis.current.baseline.source;
            try
            {
                baseline = new BlackFlashCohesionPreview(basis, 0) { Main = false, Pressure = false };
                composite = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
                utility = new PreviewRenderUtility();
                utility.camera.allowHDR = true;
                utility.camera.clearFlags = CameraClearFlags.SolidColor;
                utility.camera.backgroundColor = Color.clear;
                utility.camera.nearClipPlane = .05f;
                utility.camera.farClipPlane = 100;
                root = new GameObject("CLAUDE-V8 검수") { hideFlags = HideFlags.HideAndDontSave };
                utility.AddSingleGO(root);
                geometry = new BlackFlashClaudeV8Geometry(settings, legacy, root.transform);
                White = settings.whiteCore;
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        internal Texture Render(Rect rect, float age, float yaw, float pitch, int shot, float close = 1)
        {
            rect = new Rect(0, 0, Mathf.Clamp((int)rect.width, 32, 1600), Mathf.Clamp((int)rect.height, 32, 1600));
            Buffers((int)rect.width, (int)rect.height);
            var s = settings;
            float t = age / Mathf.Clamp(s.timing, .45f, 2);
            bool vScreen = s.featScreen, vAir = s.featPressure, vInk = s.featSpatter;
            float size = Mathf.Clamp(s.scale, .25f, 3) * (vInk ? s.bodyScale : 1);
            var previous = RenderTexture.active;
            try
            {
                var camera = utility.camera;
                camera.aspect = rect.width / rect.height;
                if (shot == 2)
                {
                    road ??= new BlackFlashCodexV7Road(root.transform, StageProfile.connectedMask);
                    camera.transform.position = Quaternion.Euler(pitch, yaw, 0) * new Vector3(0, 0, -10.3f);
                    camera.transform.LookAt(Vector3.zero);
                    camera.fieldOfView = 43 * close;
                    try
                    {
                        camera.backgroundColor = new Color(.17f, .22f, .28f);
                        road.UseDepth(false);
                        Draw(rect, 26, stage);
                        camera.backgroundColor = Color.clear;
                        road.UseDepth(true);
                        Draw(rect, 26, matte);
                    }
                    finally
                    {
                        road.UseDepth(false);
                        camera.backgroundColor = Color.clear;
                    }
                }
                else
                {
                    Graphics.Blit(baseline.Render(rect, 0, yaw, pitch, shot), stage);
                    baseline.Render(rect, 0, yaw, pitch, shot, 4);
                    Graphics.Blit(baseline.Mask, matte);
                    var view = baseline.G.Camera;
                    camera.transform.SetPositionAndRotation(view.transform.position, view.transform.rotation);
                    camera.fieldOfView = view.fieldOfView * close;
                }
                float airGain = vAir ? s.airStrength : s.pressure * .67f;
                bool press = shot != 2 && !RuptureOnly && airGain > 0 && t >= .042f && t < .31f;
                if (press)
                {
                    baseline.Pressure = true;
                    try
                    {
                        float phase = Mathf.InverseLerp(.042f, .31f, t);
                        Graphics.Blit(baseline.Render(rect, Mathf.Lerp(pressure.start, pressure.End, phase), yaw, pitch, shot), air);
                    }
                    finally { baseline.Pressure = false; }
                }

                bool airflow = !RuptureOnly && (vAir ? s.arcStrength > 0 : s.pressure > 0);
                geometry.Sample(t, camera.transform.position, White, !RuptureOnly, airflow);
                Draw(rect, BlackFlashClaudeV8Geometry.InkLayer, own);
                composite.SetTexture("_Matte", matte);
                composite.SetTexture("_Own", own);
                Graphics.Blit(null, visible, composite, 0);
                geometry.SetVisibility(visible);
                Draw(rect, BlackFlashClaudeV8Geometry.LightLayer, emit);
                Draw(rect, BlackFlashClaudeV8Geometry.WakeLayer, wake);
                composite.SetTexture("_Visibility", visible);
                composite.SetTexture("_Emit", emit);
                composite.SetTexture("_Smoke", wake);
                float wideGlow = vScreen ? s.glowWide : .39f;
                composite.SetVector("_Glow", new Vector4(.94f * s.haloStrength, wideGlow * s.haloStrength, 1, .34f));
                Graphics.Blit(null, source, composite, 1);
                Blur(source, tight, 3.5f);
                Blur(source, wide, 12);

                var impact = camera.WorldToViewportPoint(Vector3.zero);
                var up = camera.WorldToViewportPoint(camera.transform.up);
                composite.SetVector("_Impact", new Vector4(impact.x, impact.y, impact.z / 20, Mathf.Abs(up.y - impact.y)));
                float scene = Screen && !RuptureOnly ? s.screen : 0;
                float invert = Window(t, 0, .006f, .032f, .055f);
                if (vScreen)
                {
                    // 화면 전체가 검붉은 이중톤으로 바뀌고, 타격점 쪽이 더 밝은 빨강이다.
                    float world = Screen && !RuptureOnly ? s.redWorld : 0;
                    float red = Window(t, s.redStart, s.redPeak, s.redHold, s.redEnd);
                    composite.SetVector("_Mode", new Vector4(0, 1, 10, 1));
                    composite.SetVector("_Grade", new Vector4(s.redRadius, s.redEdge, s.redContrast, 0));
                    composite.SetVector("_Screen", new Vector4(scene * invert, world * red, world * red * s.radialBlur, scene * invert * .036f));
                }
                else
                {
                    float red = Window(t, .037f, .072f, .129f, .227f);
                    composite.SetVector("_Mode", new Vector4(0, 1, 10, 0));
                    composite.SetVector("_Grade", new Vector4(.39f, .06f, 1.45f, 0));
                    composite.SetVector("_Screen", new Vector4(scene * invert, scene * red * .61f, scene * red * .067f, scene * invert * .036f));
                }
                composite.SetTexture("_Air", press ? (Texture)air : Texture2D.blackTexture);
                composite.SetVector("_AirP", press ? new Vector4(airGain, vAir ? s.airSize : 1.09f, 0, 0) : Vector4.zero);
                float shock = Mathf.InverseLerp(.015f, .25f, t);
                float shockGain = vAir ? s.shock : s.pressure * .046f;
                float shockReach = vAir ? s.shockReach * size : 5.9f;
                composite.SetVector("_Shock", !RuptureOnly && t >= 0
                    ? new Vector4(Mathf.Lerp(.55f, shockReach, 1 - Mathf.Pow(1 - shock, 2.2f)), shockGain * (1 - shock), .33f + shock * .64f, 0)
                    : Vector4.zero);
                if (vAir && !RuptureOnly && t >= s.streakStart && t < s.streakEnd)
                {
                    // 속도선은 타격점 가까이에서 시작해 바깥으로 달려 나간다.
                    float ph = Mathf.InverseLerp(s.streakStart, s.streakEnd, t);
                    float run = 1 - Mathf.Pow(1 - ph, 2);
                    float gain = s.streakStrength * Mathf.SmoothStep(0, 1, ph / .15f) * (1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.55f, 1, ph)));
                    composite.SetVector("_Streak", new Vector4(gain, Mathf.Lerp(1.3f, 2.6f, run) * size, Mathf.Lerp(2.4f, s.streakReach, run) * size, s.streakCount));
                    var dir = camera.WorldToViewportPoint(s.strike.sqrMagnitude > 1e-6f ? s.strike.normalized : Vector3.right);
                    var screenDir = new Vector2((dir.x - impact.x) * camera.aspect, dir.y - impact.y);
                    screenDir = screenDir.sqrMagnitude > 1e-8f ? screenDir.normalized : Vector2.right;
                    composite.SetVector("_StrikeDir", new Vector4(screenDir.x, screenDir.y, s.streakBias, 0));
                    composite.SetColor("_StreakColor", s.streakColor);
                }
                else composite.SetVector("_Streak", Vector4.zero);
                float field = Window(t, 0, .048f, vScreen ? .16f : .122f, vScreen ? .32f : .275f);
                composite.SetVector("_Field", vScreen
                    ? new Vector4(field * s.fieldStrength * s.haloStrength, s.fieldRadius * size, s.fieldStreaks, Mathf.Floor(t * 30) % 97)
                    : new Vector4(field * .48f * s.haloStrength, s.radius * .86f, .08f, 0));
                composite.SetColor("_FieldColor", new Color(.72f, .006f, .017f));
                composite.SetColor("_FieldHot", new Color(.86f, .009f, .024f));
                composite.SetColor("_GlowColor", s.halo);
                composite.SetTexture("_GlowA", tight);
                composite.SetTexture("_GlowB", wide);
                float rimGain = Mathf.Lerp(.49f, 1, 1 - Mathf.InverseLerp(.16f, .49f, t));
                composite.SetVector("_Rim", new Vector4(rimGain, s.rimWidth, Mathf.Floor(t * 30) % 89, 0));
                composite.SetColor("_RimColor", s.rim);
                composite.SetColor("_BlackColor", s.ink.linear);
                composite.SetFloat("_BodyProtect", .17f);
                composite.SetFloat("_SmokeOcclude", vInk ? s.massOcclude : 0);
                if (vScreen)
                {
                    // 흑백 반전 동안은 흰 화면에 묻히므로 반전이 끝날 때까지 세기를 유지하고, 적색 세계 위에서 줄어든다.
                    float life = Mathf.Max(.08f, s.contactLife), hold = .06f;
                    float ph = Mathf.Clamp01(t / life);
                    float decay = t < hold ? 1 : Mathf.Pow(1 - Mathf.Clamp01((t - hold) / (life - hold)), 1.6f);
                    float gain = !RuptureOnly && t >= 0 && t < life ? s.impactContact * decay : 0;
                    composite.SetVector("_Contact", new Vector4(gain, s.contactSize * size * (1 + .6f * ph), s.contactSpikes, (s.seed % 13) * .48f + ph * .3f));
                }
                else
                {
                    float contact = !RuptureOnly ? Mathf.Pow(1 - Mathf.InverseLerp(0, .056f, t), 2.3f) * s.contact : 0;
                    composite.SetVector("_Contact", new Vector4(t >= 0 ? contact : 0, .195f * s.scale, 4, .36f));
                }
                composite.SetColor("_ContactColor", new Color(2.4f, 1.65f, 1.77f));
                if (vAir && !RuptureOnly && t >= s.blastStart && t < s.blastEnd)
                {
                    // 적색 해제 섬광: 두껍고 부드러운 흰 고리가 타격점에서 퍼지며 사라진다.
                    float ph = Mathf.InverseLerp(s.blastStart, s.blastEnd, t);
                    float grow = 1 - Mathf.Pow(1 - ph, 3f);
                    composite.SetVector("_Pop", new Vector4(Mathf.Lerp(.35f, s.blastRadius, grow) * size,
                        s.blastStrength * Mathf.Pow(1 - ph, 1.5f) * Mathf.SmoothStep(0, 1, ph / .15f), s.blastWidth * size * (.7f + .8f * ph), 3.7f + s.seed % 7));
                }
                else composite.SetVector("_Pop", Vector4.zero);
                Graphics.Blit(stage, result, composite, 3);

                if (!RuptureOnly && CameraImpulse && t >= 0 && t < .19f)
                {
                    float punch = Mathf.Pow(1 - t / .19f, 2.4f);
                    var offset = new Vector2(Mathf.Sin(t * 158), Mathf.Sin(t * 191 + .7f)) * (punch * .007f);
                    composite.SetVector("_Cam", new Vector4(offset.x, offset.y, 1 + punch * (vScreen ? s.cameraPunch : .048f), offset.y * .27f));
                    Graphics.Blit(result, moved, composite, 4);
                    return moved;
                }
                return result;
            }
            finally { RenderTexture.active = previous; }
        }

        static float Window(float age, float start, float attack, float release, float end) =>
            Mathf.SmoothStep(0, 1, Mathf.InverseLerp(start, attack, age)) *
            (1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(release, end, age)));

        void Draw(Rect rect, int layer, RenderTexture target)
        {
            utility.camera.cullingMask = 1 << layer;
            utility.BeginPreview(rect, GUIStyle.none);
            try { utility.Render(true); }
            catch { utility.EndPreview(); throw; }
            Graphics.Blit(utility.EndPreview(), target);
        }

        void Blur(RenderTexture input, RenderTexture output, float pixels)
        {
            float amount = pixels / 960;
            composite.SetVector("_BlurDir", new Vector4(amount * input.height / input.width, 0, 0, 0));
            Graphics.Blit(input, scratch, composite, 2);
            composite.SetVector("_BlurDir", new Vector4(0, amount, 0, 0));
            Graphics.Blit(scratch, output, composite, 2);
        }

        void Buffers(int width, int height)
        {
            if (stage != null && stage.width == width && stage.height == height) return;
            Release();
            RenderTexture Make(string name, RenderTextureFormat format = RenderTextureFormat.ARGBHalf, bool half = false, bool point = false)
            {
                var target = new RenderTexture(half ? width / 2 : width, half ? height / 2 : height, 0, format)
                {
                    name = "CLAUDE-V8 " + name, hideFlags = HideFlags.HideAndDontSave,
                    wrapMode = TextureWrapMode.Clamp, filterMode = point ? FilterMode.Point : FilterMode.Bilinear
                };
                target.Create();
                return target;
            }
            stage = Make("무대");
            matte = Make("무대 깊이", RenderTextureFormat.ARGBFloat, point: true);
            own = Make("파열 깊이", RenderTextureFormat.ARGBFloat, point: true);
            visible = Make("합성 깊이", RenderTextureFormat.ARGBFloat, point: true);
            emit = Make("방전");
            wake = Make("잔흔");
            air = Make("풍압");
            source = Make("후광 원본", RenderTextureFormat.RHalf, half: true);
            scratch = Make("후광 가로", RenderTextureFormat.RHalf, half: true);
            tight = Make("좁은 후광", RenderTextureFormat.RHalf, half: true);
            wide = Make("넓은 후광", RenderTextureFormat.RHalf, half: true);
            result = Make("합성");
            moved = Make("카메라 피드백");
        }

        void Release()
        {
            foreach (var buffer in new[] { stage, matte, own, visible, emit, wake, air, source, scratch, tight, wide, result, moved })
                if (buffer != null) { buffer.Release(); Object.DestroyImmediate(buffer); }
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            Release();
            road?.Dispose();
            geometry?.Dispose();
            if (root != null) Object.DestroyImmediate(root);
            if (composite != null) Object.DestroyImmediate(composite);
            utility?.Cleanup();
            baseline?.Dispose();
        }
    }
}
