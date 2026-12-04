using System;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    // V9 합성 단계를 유지한 독립 검수 패스. 자세 기록과 후속 방전만 이 패스에서 소유한다.
    internal sealed class BlackFlashV9TimingPreview : IDisposable
    {
        internal const float Pitch = BlackFlashCodexV7Preview.Pitch;
        internal const string CompositeShader = "Hidden/JJK/BlackFlashClaudeV9Composite", FlowShader = "Hidden/JJK/BlackFlashClaudeV9Flow";
        internal static BlackFlashCohesionProfile StageProfile => BlackFlashCodexV7Preview.StageProfile;

        readonly BlackFlashClaudeV9Profile settings;
        BlackFlashCohesionPreview baseline;
        readonly BlackFlashImpactPressureProfile pressure;
        readonly PreviewRenderUtility utility;
        readonly GameObject root;
        readonly Material composite;
        readonly BlackFlashClaudeV9Geometry geometry;
        readonly BlackFlashClaudeV9Geometry second;
        readonly Transform firstRoot, secondRoot;
        readonly BlackFlashV9TimingProfile timing;
        readonly V9TimingMotion motion;
        readonly BlackFlashV9TimingResidue residue;
        BlackFlashV9TimingStage performance;
        BlackFlashCodexV7Road road;
        RenderTexture stage, matte, own, visible, emit, wake, flow, air, source, scratch, tight, wide, result, moved;
        bool disposed;

        internal bool Screen = true, CameraImpulse = true, RuptureOnly, AirOnly, White, ActorsOnly;
        internal V9TimingOptions Options;
        internal float PoseTime { get; private set; }
        internal float EffectAge { get; private set; }
        internal int ActivePulses => residue?.Pulses ?? 0;
        internal int ResidueContacts => residue?.ActiveContacts ?? 0;
        internal int StageMeshes => performance?.SurfaceCount ?? 0;
        internal Vector3 Marker(bool victim) => performance.Marker(victim);
        internal Vector4 LastCamera { get; private set; }
        internal BlackFlashClaudeV9Geometry Geometry => geometry;
        internal BlackFlashClaudeV9Profile Settings => settings;
        internal RenderTexture Own => own;
        internal RenderTexture Visible => visible;
        internal int RoadMeshes => road?.MeshCount ?? 0;
        // 임팩트 프레임 검수용 읽기 접근. 마지막 Render의 카메라·무대(캐릭터+거리, 효과 없음)·렌더러.
        internal Camera Camera => utility.camera;
        internal RenderTexture Stage => stage;
        internal BlackFlashV9TimingStage Performance => performance;
        // 화면 등급(흑백 반전·적색 세계·방사 블러)만 쓰는 시각의 하한(초). 기본은 제한 없음.
        internal float ScreenFloor = float.NegativeInfinity;

        internal BlackFlashV9TimingPreview(BlackFlashClaudeV9Profile settings, BlackFlashClaudeV6Profile legacy, BlackFlashV9TimingProfile timing, V9TimingMotion motion)
        {
            this.settings = settings;
            this.timing = timing;
            this.motion = motion;
            var basis = StageProfile;
            Shader shader = Shader.Find(CompositeShader), flowShader = Shader.Find(FlowShader);
            if (basis == null || legacy == null || shader == null || flowShader == null || legacy.maskShader == null || legacy.emitShader == null)
                throw new InvalidOperationException("흑섬 검수 무대와 합성 셰이더를 불러올 수 없습니다.");
            pressure = basis.current.baseline.source;
            try
            {
                composite = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
                utility = new PreviewRenderUtility();
                utility.camera.allowHDR = true;
                utility.camera.clearFlags = CameraClearFlags.SolidColor;
                utility.camera.backgroundColor = Color.clear;
                utility.camera.nearClipPlane = .05f;
                utility.camera.farClipPlane = 100;
                root = new GameObject("V9 Timing 검수") { hideFlags = HideFlags.HideAndDontSave };
                utility.AddSingleGO(root);
                firstRoot = HitRoot("V9 Timing 타격 1");
                geometry = new BlackFlashClaudeV9Geometry(settings, legacy, flowShader, firstRoot);
                if (motion != null)
                {
                    residue = new BlackFlashV9TimingResidue(root.transform, legacy.maskShader);
                    if (motion.contacts.Length == 2)
                    {
                        secondRoot = HitRoot("V9 Timing 타격 2");
                        second = new BlackFlashClaudeV9Geometry(settings, legacy, flowShader, secondRoot);
                    }
                }
                White = settings.whiteCore;

                Transform HitRoot(string name)
                {
                    var item = new GameObject(name) { hideFlags = HideFlags.HideAndDontSave };
                    item.transform.SetParent(root.transform, false);
                    return item.transform;
                }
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
            bool animated = motion != null;
            int hit = animated ? Mathf.Max(0, V9TimingClock.Latest(motion, age)) : 0;
            float baseTiming = Mathf.Clamp(s.timing, .45f, 2);
            float t = animated ? (age - motion.contacts[hit].time) / baseTiming : age / baseTiming;
            EffectAge = t;
            PoseTime = animated ? V9TimingClock.Pose(motion, age, Options, timing) : age;
            Vector3 anchor = animated ? motion.contacts[hit].point : Vector3.zero;
            var activeGeometry = hit == 1 ? second : geometry;
            LastCamera = new Vector4(0, 0, 1, 0);
            bool color = s.featColor, air9 = s.featAir;
            float size = Mathf.Clamp(s.scale, .25f, 3) * s.bodyScale;
            var previous = RenderTexture.active;
            try
            {
                var camera = utility.camera;
                camera.aspect = rect.width / rect.height;
                if (animated || shot == 2)
                {
                    if (animated)
                    {
                        performance ??= new BlackFlashV9TimingStage(root.transform, StageProfile.connectedMask, motion);
                        performance.Pose(PoseTime);
                    }
                    else road ??= new BlackFlashCodexV7Road(root.transform, StageProfile.connectedMask);
                    Vector3 focus = animated ? motion.contacts[0].point + Vector3.right * (motion.contacts.Length == 2 ? .48f : .22f) : Vector3.zero;
                    camera.transform.position = focus + Quaternion.Euler(pitch, yaw, 0) * new Vector3(0, 0, -10.3f);
                    camera.transform.LookAt(focus);
                    camera.fieldOfView = 43 * close;
                    try
                    {
                        camera.backgroundColor = new Color(.17f, .22f, .28f);
                        UseDepth(false);
                        Draw(rect, 26, stage);
                        camera.backgroundColor = Color.clear;
                        UseDepth(true);
                        Draw(rect, 26, matte);
                    }
                    finally
                    {
                        UseDepth(false);
                        camera.backgroundColor = Color.clear;
                    }

                    void UseDepth(bool depth)
                    {
                        if (animated) performance.UseDepth(depth);
                        else road.UseDepth(depth);
                    }
                }
                else
                {
                    baseline ??= new BlackFlashCohesionPreview(StageProfile, 0) { Main = false, Pressure = false };
                    Graphics.Blit(baseline.Render(rect, 0, yaw, pitch, shot), stage);
                    baseline.Render(rect, 0, yaw, pitch, shot, 4);
                    Graphics.Blit(baseline.Mask, matte);
                    var view = baseline.G.Camera;
                    camera.transform.SetPositionAndRotation(view.transform.position, view.transform.rotation);
                    camera.fieldOfView = view.fieldOfView * close;
                }
                if (ActorsOnly) return stage;
                float airGain = s.airStrength;
                bool press = !animated && !air9 && shot != 2 && !RuptureOnly && airGain > 0 && t >= .042f && t < .31f;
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

                bool airflow = !RuptureOnly && (air9 ? s.flowStrength + s.glareStrength + s.lineStrength > 0 : s.arcStrength > 0);
                if (animated)
                {
                    SampleHit(0, geometry, firstRoot);
                    if (second != null) SampleHit(1, second, secondRoot);
                    residue.Sample(motion, age, timing, Options.Residue && !AirOnly);
                }
                else geometry.Sample(t, camera.transform.position, White, !RuptureOnly && !AirOnly, airflow);
                if (AirOnly)
                {
                    geometry.HideInk();
                    second?.HideInk();
                }
                void SampleHit(int i, BlackFlashClaudeV9Geometry part, Transform pivot)
                {
                    var contact = motion.contacts[i];
                    pivot.SetPositionAndRotation(contact.point, Quaternion.FromToRotation(Vector3.right, contact.direction));
                    float ageAtHit = (age - contact.time) / baseTiming;
                    part.Sample(ageAtHit, pivot.InverseTransformPoint(camera.transform.position), White, !RuptureOnly && !AirOnly, airflow);
                }
                Draw(rect, BlackFlashClaudeV9Geometry.InkLayer, own);
                composite.SetTexture("_Matte", matte);
                composite.SetTexture("_Own", own);
                Graphics.Blit(null, visible, composite, 0);
                geometry.SetVisibility(visible);
                second?.SetVisibility(visible);
                Draw(rect, BlackFlashClaudeV9Geometry.LightLayer, emit);
                Draw(rect, BlackFlashClaudeV9Geometry.WakeLayer, wake);
                if (air9) Draw(rect, BlackFlashClaudeV9Geometry.FlowLayer, flow);
                composite.SetTexture("_Flow", air9 ? (Texture)flow : Texture2D.blackTexture);
                composite.SetTexture("_Visibility", visible);
                composite.SetTexture("_Emit", emit);
                composite.SetTexture("_Smoke", wake);
                composite.SetVector("_Glow", new Vector4(.94f * s.haloStrength, s.glowWide * s.haloStrength, 1, .34f));
                // 후광 원본 패스도 이 값을 쓰므로 먼저 설정한다.
                composite.SetVector("_Paint", color ? new Vector4(s.paintStrength, s.paintWidth, .45f, 0) : new Vector4(0, 0, 1, 0));
                Graphics.Blit(null, source, composite, 1);
                Blur(source, tight, 3.5f);
                Blur(source, wide, 12);

                var impact = camera.WorldToViewportPoint(anchor);
                var up = camera.WorldToViewportPoint(anchor + camera.transform.up);
                composite.SetVector("_Impact", new Vector4(impact.x, impact.y, impact.z / 20, Mathf.Abs(up.y - impact.y)));
                bool solo = RuptureOnly || AirOnly;
                float scene = Screen && !solo ? s.screen : 0;
                float screenAge = Mathf.Max(t, ScreenFloor);
                float invert = Window(screenAge, 0, .006f, .032f, .055f);
                // 화면 전체가 검붉은 이중톤으로 바뀌고, 타격점 쪽이 더 밝은 빨강이다.
                float world = Screen && !solo ? s.redWorld : 0;
                float red = Window(screenAge, s.redStart, s.redPeak, s.redHold, s.redEnd);
                composite.SetVector("_Mode", new Vector4(0, 1, 10, 1));
                composite.SetVector("_Grade", new Vector4(s.redRadius, s.redEdge, color ? s.worldContrast : s.redContrast, color ? 1 : 0));
                composite.SetColor("_WorldDark", s.worldDark);
                composite.SetColor("_WorldLight", s.worldLight);
                composite.SetVector("_Screen", new Vector4(scene * invert, world * red * (color ? 1.1f : 1), world * red * s.radialBlur, scene * invert * .036f));
                // 풍압 앞면이 지나간 안쪽부터 적색 세계가 걷힌다 (같은 앞면 함수).
                composite.SetVector("_Clear", air9 ? new Vector4(activeGeometry.Front(t), s.flowClear * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.12f, .24f, t)), 4f, 0) : Vector4.zero);
                composite.SetColor("_PaintColor", s.paintColor);
                composite.SetFloat("_SoftDepth", color ? 1 : 0);
                composite.SetFloat("_ContactBody", color ? .003f : .17f);
                composite.SetTexture("_Air", press ? (Texture)air : Texture2D.blackTexture);
                composite.SetVector("_AirP", press ? new Vector4(airGain, s.airSize, 0, 0) : Vector4.zero);
                float shock = Mathf.InverseLerp(.015f, .25f, t);
                float shockRadius = Mathf.Lerp(.55f, s.shockReach * size, 1 - Mathf.Pow(1 - shock, 2.2f));
                composite.SetVector("_Shock", !RuptureOnly && t >= 0
                    ? new Vector4(air9 ? activeGeometry.Front(t) * 1.25f + .4f : shockRadius, s.shock * (1 - shock), .33f + shock * .64f, 0)
                    : Vector4.zero);
                if (!air9 && !RuptureOnly && t >= s.streakStart && t < s.streakEnd)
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
                float field = AirOnly ? 0 : Window(t, 0, .048f, .16f, .32f);
                composite.SetVector("_Field", new Vector4(field * s.fieldStrength * s.haloStrength, s.fieldRadius * size, s.fieldStreaks * (color ? .25f : 1), Mathf.Floor(t * 30) % 97));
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
                composite.SetFloat("_SmokeOcclude", s.massOcclude);
                // 흑백 반전 동안은 흰 화면에 묻히므로 반전이 끝날 때까지 세기를 유지하고, 적색 세계 위에서 줄어든다.
                float life = Mathf.Max(.08f, s.contactLife), hold = .06f;
                float age01 = Mathf.Clamp01(t / life);
                float decay = t < hold ? 1 : Mathf.Pow(1 - Mathf.Clamp01((t - hold) / (life - hold)), 1.6f);
                composite.SetVector("_Contact", new Vector4(!solo && t >= 0 && t < life ? s.impactContact * decay : 0,
                    s.contactSize * size * (1 + .6f * age01), s.contactSpikes, (s.seed % 13) * .48f + age01 * .3f));
                composite.SetColor("_ContactColor", new Color(2.4f, 1.65f, 1.77f));
                if (!air9 && !RuptureOnly && t >= s.blastStart && t < s.blastEnd)
                {
                    // 적색 해제 섬광: 두껍고 부드러운 흰 고리가 타격점에서 퍼지며 사라진다.
                    float ph = Mathf.InverseLerp(s.blastStart, s.blastEnd, t);
                    float grow = 1 - Mathf.Pow(1 - ph, 3f);
                    composite.SetVector("_Pop", new Vector4(Mathf.Lerp(.35f, s.blastRadius, grow) * size,
                        s.blastStrength * Mathf.Pow(1 - ph, 1.5f) * Mathf.SmoothStep(0, 1, ph / .15f), s.blastWidth * size * (.7f + .8f * ph), 3.7f + s.seed % 7));
                }
                else composite.SetVector("_Pop", Vector4.zero);
                Graphics.Blit(stage, result, composite, 3);

                if (!solo && animated && Options.Camera)
                {
                    var toward = camera.WorldToViewportPoint(anchor + motion.contacts[hit].direction) - impact;
                    var direction = new Vector2(toward.x, toward.y).normalized;
                    LastCamera = V9TimingClock.Camera(age - motion.contacts[hit].time, timing.cameraImpact, direction);
                }
                else if (!solo && CameraImpulse && t >= 0 && t < .19f)
                {
                    float punch = Mathf.Pow(1 - t / .19f, 2.4f);
                    var offset = new Vector2(Mathf.Sin(t * 158), Mathf.Sin(t * 191 + .7f)) * (punch * .007f);
                    LastCamera = new Vector4(offset.x, offset.y, 1 + punch * s.cameraPunch, offset.y * .27f);
                }
                if (LastCamera.z > 1)
                {
                    composite.SetVector("_Cam", LastCamera);
                    Graphics.Blit(result, moved, composite, 4);
                    return moved;
                }
                return result;
            }
            finally { RenderTexture.active = previous; }
        }

        // 다른 화면에 마지막 Render와 같은 카메라 피드백(줌 펀치·흔들림)을 적용한다.
        internal Texture ApplyCamera(Texture source)
        {
            if (LastCamera.z <= 1) return source;
            composite.SetVector("_Cam", LastCamera);
            Graphics.Blit(source, moved, composite, 4);
            return moved;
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
                    name = "V9 Timing " + name, hideFlags = HideFlags.HideAndDontSave,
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
            flow = Make("풍압 결");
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
            foreach (var buffer in new[] { stage, matte, own, visible, emit, wake, flow, air, source, scratch, tight, wide, result, moved })
                if (buffer != null) { buffer.Release(); Object.DestroyImmediate(buffer); }
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            Release();
            road?.Dispose();
            performance?.Dispose();
            residue?.Dispose();
            second?.Dispose();
            geometry?.Dispose();
            if (root != null) Object.DestroyImmediate(root);
            if (composite != null) Object.DestroyImmediate(composite);
            utility?.Cleanup();
            baseline?.Dispose();
        }
    }
}
