using System;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    internal sealed class BlackFlashCodexV7Preview : IDisposable
    {
        internal const float Pitch = 18.435f;
        internal static BlackFlashCohesionProfile StageProfile =>
            AssetDatabase.LoadAssetAtPath<BlackFlashCohesionProfile>(BlackFlashCohesionPreview.ProfilePath);

        readonly BlackFlashCodexV7Profile settings;
        readonly BlackFlashCohesionPreview baseline;
        readonly BlackFlashImpactPressureProfile pressure;
        readonly PreviewRenderUtility utility;
        readonly GameObject root;
        readonly Material composite;
        readonly BlackFlashCodexV7Geometry geometry;
        BlackFlashCodexV7Road road;
        RenderTexture stage, matte, own, visible, emit, wake, air, source, scratch, tight, wide, result, moved;
        bool disposed;

        internal bool Screen = true, CameraImpulse = true, RuptureOnly, White;
        internal BlackFlashCodexV7Geometry Geometry => geometry;
        internal RenderTexture Matte => matte;
        internal RenderTexture Own => own;
        internal RenderTexture Visible => visible;
        internal int RoadMeshes => road?.MeshCount ?? 0;

        internal BlackFlashCodexV7Preview(BlackFlashCodexV7Profile settings, BlackFlashClaudeV6Profile legacy)
        {
            this.settings = settings;
            var basis = StageProfile;
            if (basis == null || legacy == null || legacy.compositeShader == null || legacy.maskShader == null || legacy.emitShader == null)
                throw new InvalidOperationException("흑섬 검수 무대와 합성 셰이더를 불러올 수 없습니다.");
            pressure = basis.current.baseline.source;
            try
            {
                baseline = new BlackFlashCohesionPreview(basis, 0) { Main = false, Pressure = false };
                composite = new Material(legacy.compositeShader) { hideFlags = HideFlags.HideAndDontSave };
                utility = new PreviewRenderUtility();
                utility.camera.allowHDR = true;
                utility.camera.clearFlags = CameraClearFlags.SolidColor;
                utility.camera.backgroundColor = Color.clear;
                utility.camera.nearClipPlane = .05f;
                utility.camera.farClipPlane = 100;
                root = new GameObject("CODEX-V7 검수") { hideFlags = HideFlags.HideAndDontSave };
                utility.AddSingleGO(root);
                geometry = new BlackFlashCodexV7Geometry(settings, legacy, root.transform);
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
            float t = age / Mathf.Clamp(settings.timing, .45f, 2);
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
                bool press = shot != 2 && !RuptureOnly && settings.pressure > 0 && t >= .042f && t < .31f;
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

                geometry.Sample(t, camera.transform.position, White, !RuptureOnly, !RuptureOnly && settings.pressure > 0);
                Draw(rect, BlackFlashCodexV7Geometry.InkLayer, own);
                composite.SetTexture("_Matte", matte);
                composite.SetTexture("_Own", own);
                Graphics.Blit(null, visible, composite, 0);
                geometry.SetVisibility(visible);
                Draw(rect, BlackFlashCodexV7Geometry.LightLayer, emit);
                Draw(rect, BlackFlashCodexV7Geometry.WakeLayer, wake);
                composite.SetTexture("_Visibility", visible);
                composite.SetTexture("_Emit", emit);
                composite.SetTexture("_Smoke", wake);
                composite.SetVector("_Glow", new Vector4(.94f * settings.haloStrength, .39f * settings.haloStrength, 1, .34f));
                Graphics.Blit(null, source, composite, 1);
                Blur(source, tight, 3.5f);
                Blur(source, wide, 12);

                var impact = camera.WorldToViewportPoint(Vector3.zero);
                var up = camera.WorldToViewportPoint(camera.transform.up);
                composite.SetVector("_Impact", new Vector4(impact.x, impact.y, impact.z / 20, Mathf.Abs(up.y - impact.y)));
                composite.SetVector("_Mode", new Vector4(0, 1, 10, 0));
                composite.SetVector("_Grade", new Vector4(.39f, .06f, 1.45f, 0));
                float scene = Screen && !RuptureOnly ? settings.screen : 0;
                float invert = Window(t, 0, .006f, .032f, .055f);
                float red = Window(t, .037f, .072f, .129f, .227f);
                composite.SetVector("_Screen", new Vector4(scene * invert, scene * red * .61f, scene * red * .067f, scene * invert * .036f));
                composite.SetTexture("_Air", press ? (Texture)air : Texture2D.blackTexture);
                composite.SetVector("_AirP", press ? new Vector4(settings.pressure * .67f, 1.09f, 0, 0) : Vector4.zero);
                float shock = Mathf.InverseLerp(.015f, .25f, t);
                composite.SetVector("_Shock", !RuptureOnly && t >= 0
                    ? new Vector4(Mathf.Lerp(.55f, 5.9f, 1 - Mathf.Pow(1 - shock, 2.2f)), settings.pressure * .046f * (1 - shock), .33f + shock * .64f, 0)
                    : Vector4.zero);
                composite.SetVector("_Streak", Vector4.zero);
                float field = Window(t, 0, .048f, .122f, .275f);
                composite.SetVector("_Field", new Vector4(field * .48f * settings.haloStrength, settings.radius * .86f, .08f, 0));
                composite.SetColor("_FieldColor", new Color(.72f, .006f, .017f));
                composite.SetColor("_FieldHot", new Color(.86f, .009f, .024f));
                composite.SetColor("_GlowColor", settings.halo);
                composite.SetTexture("_GlowA", tight);
                composite.SetTexture("_GlowB", wide);
                float rimGain = Mathf.Lerp(.49f, 1, 1 - Mathf.InverseLerp(.16f, .49f, t));
                composite.SetVector("_Rim", new Vector4(rimGain, settings.rimWidth, Mathf.Floor(t * 30) % 89, 0));
                composite.SetColor("_RimColor", settings.rim);
                composite.SetColor("_BlackColor", settings.ink.linear);
                composite.SetFloat("_BodyProtect", .17f);
                float contact = !RuptureOnly ? Mathf.Pow(1 - Mathf.InverseLerp(0, .056f, t), 2.3f) * settings.contact : 0;
                composite.SetVector("_Contact", new Vector4(t >= 0 ? contact : 0, .195f * settings.scale, 4, .36f));
                composite.SetColor("_ContactColor", new Color(2.4f, 1.65f, 1.77f));
                composite.SetVector("_Pop", Vector4.zero);
                Graphics.Blit(stage, result, composite, 3);

                if (!RuptureOnly && CameraImpulse && t >= 0 && t < .19f)
                {
                    float punch = Mathf.Pow(1 - t / .19f, 2.4f);
                    var offset = new Vector2(Mathf.Sin(t * 158), Mathf.Sin(t * 191 + .7f)) * (punch * .007f);
                    composite.SetVector("_Cam", new Vector4(offset.x, offset.y, 1 + punch * .048f, offset.y * .27f));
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
                    name = "CODEX-V7 " + name, hideFlags = HideFlags.HideAndDontSave,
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
