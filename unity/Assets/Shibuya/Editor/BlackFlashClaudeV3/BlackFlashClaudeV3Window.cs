using System;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    // CLAUDE-V3 비교 창. V1·Codex Full V1·V2는 V2 비교 창의 Viewer를 그대로 읽어 쓰고(수정 없음), V3만 이 폴더에서 렌더한다.
    public sealed class BlackFlashClaudeV3Window : EditorWindow
    {
        public static readonly string[] Candidates = { "A · CLAUDE-V1 전체 합성", "B · Codex FULL COMPOSITE V1", "C · CLAUDE-V2 FULL COMPOSITE", "D · CLAUDE-V3" };
        public static readonly string[] Stages = { "설정 그대로", "2단계 · 적색 유지 + 정점 밀도", "3단계 · + 실루엣 교체·번개망·방사 블러", "4단계 · + 카메라 피드백" };
        static readonly string[] LayerNames = { "L0 화면", "L1 접촉광", "L2 검은 주획", "L3 외곽·발광·에너지장", "L4 풍압·공간 압력", "L5 파편·잔류 점·연무", "L6 번개망·방출 번개·잔류 방전", "L7 중심 파지직·재점화" };
        static readonly string[] Shots = { "효과 단독 배경", "도로·캐릭터 대리물" };
        static readonly string[] Views = { "정면", "45도", "측면" };
        static readonly string[] Speeds = { "1배속", "0.5배속", "0.25배속" };
        static readonly float[] Rates = { 1, .5f, .25f };
        static readonly string[] Impacts = { "기본", "저강도", "끔" };
        static readonly string[] Frames = { "설정 그대로", "잉크 반전", "백지 섬광", "흑백 임팩트" };

        BlackFlashClaudeV3Profile profile;
        Viewer viewer;
        ClaudeV3Layers layers = ClaudeV3Layers.All;
        int index = 3, shot = 1, speed, impact, stage, frame;
        float age, yaw, pitch = 18.435f;
        double last;
        bool playing, loop = true, rupture, orbit, cameraOn = true;

        [MenuItem("JJK Game/시부야 PASS4H/흑섬 CLAUDE-V3 비교")]
        static void Open() => GetWindow<BlackFlashClaudeV3Window>("흑섬 CLAUDE-V3");

        // 개선 단계별 설정: 자산을 바꾸지 않도록 복제본에 적용한다.
        public static BlackFlashClaudeV3Profile StageProfile(BlackFlashClaudeV3Profile source, int stage, int frame = 0)
        {
            if (stage == 0 && frame == 0) return source;
            var p = Object.Instantiate(source);
            p.hideFlags = HideFlags.HideAndDontSave;
            if (stage > 0)
            {
                p.featRedHold = p.featPeakDensity = true;
                p.featSwaps = p.featWeb = p.featRadial = stage >= 2;
                p.featCamera = stage >= 3;
            }
            if (frame > 0) p.impactFrame = (ClaudeV3ImpactFrame)(frame - 1);
            return p;
        }

        public sealed class Viewer : IDisposable
        {
            public readonly int Index;
            public readonly BlackFlashClaudeV2Window.Viewer Older;
            public readonly BlackFlashClaudeV3Preview V3;
            readonly BlackFlashClaudeV3Profile owned;

            public Viewer(int index, BlackFlashClaudeV3Profile v3Profile, int stage = 0, int frame = 0)
            {
                Index = index;
                if (index < 3) Older = new BlackFlashClaudeV2Window.Viewer(index, BlackFlashClaudeV2Profile.Load());
                else
                {
                    var p = StageProfile(v3Profile, stage, frame);
                    if (p != v3Profile) owned = p;
                    var baseline = AssetDatabase.LoadAssetAtPath<BlackFlashCohesionProfile>(BlackFlashCohesionPreview.ProfilePath);
                    V3 = new BlackFlashClaudeV3Preview(baseline, p);
                }
            }

            public void Configure(bool rupture, ClaudeV3Layers layers, int impactMode, bool cameraOn)
            {
                Older?.Configure(rupture, (ClaudeV2Layers)(int)layers, impactMode);
                if (V3 != null)
                {
                    V3.Layers = rupture ? ClaudeV3Layers.L2 | ClaudeV3Layers.L3 | ClaudeV3Layers.L7 : layers;
                    V3.ScreenGain = impactMode == 0 ? 1 : impactMode == 1 ? V3.Profile.lowIntensity : 0;
                    V3.CameraFeedback = cameraOn && !rupture;
                }
            }

            public Texture Render(Rect rect, float age, float yaw, float pitch, int shot) =>
                V3 != null ? V3.Render(rect, age, yaw, pitch, shot) : Older.Render(rect, age, yaw, pitch, shot);

            public void Dispose()
            {
                Older?.Dispose();
                V3?.Dispose();
                if (owned != null) Object.DestroyImmediate(owned);
            }
        }

        void OnEnable()
        {
            profile = BlackFlashClaudeV3Profile.Load();
            last = EditorApplication.timeSinceStartup;
            EditorApplication.update += Tick;
        }

        void OnDisable() { EditorApplication.update -= Tick; Release(); }
        void Release() { viewer?.Dispose(); viewer = null; }
        float Duration => profile != null ? Mathf.Max(1f, profile.Duration) : 1f;

        void Tick()
        {
            double now = EditorApplication.timeSinceStartup;
            float dt = (float)(now - last);
            last = now;
            if (orbit) { yaw += dt * 30; Repaint(); }
            if (!playing || profile == null) return;
            age += dt * Rates[speed];
            if (age >= Duration)
            {
                age = loop ? Mathf.Repeat(age, Duration) : Duration;
                if (!loop) playing = false;
            }
            Repaint();
        }

        void OnGUI()
        {
            EditorGUI.BeginChangeCheck();
            profile = (BlackFlashClaudeV3Profile)EditorGUILayout.ObjectField("CLAUDE-V3 설정", profile, typeof(BlackFlashClaudeV3Profile), false);
            index = EditorGUILayout.Popup("비교 후보", index, Candidates);
            if (index == 3)
            {
                stage = EditorGUILayout.Popup("개선 단계", stage, Stages);
                frame = EditorGUILayout.Popup("임팩트 프레임 방식", frame, Frames);
            }
            if (EditorGUI.EndChangeCheck()) Release();
            if (profile == null)
            {
                if (GUILayout.Button("CLAUDE-V3 설정 준비")) profile = BlackFlashClaudeV3Profile.Prepare();
                return;
            }

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button(playing ? "일시정지" : "재생")) { if (age >= Duration) age = 0; playing = !playing; last = EditorApplication.timeSinceStartup; }
                if (GUILayout.Button("처음")) age = 0;
                loop = GUILayout.Toggle(loop, "반복");
                speed = EditorGUILayout.Popup(speed, Speeds);
                shot = EditorGUILayout.Popup(shot, Shots);
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                rupture = GUILayout.Toggle(rupture, "동일 조건 파열 단독");
                orbit = GUILayout.Toggle(orbit, "회전 카메라");
                if (index == 3) cameraOn = GUILayout.Toggle(cameraOn, "카메라 피드백 (끄면 VFX만)");
                if (GUILayout.Button("설정 선택")) Selection.activeObject = profile;
                if (GUILayout.Button("설정 다시 읽기")) Release();
                for (int i = 0; i < Views.Length; i++)
                    if (GUILayout.Button(Views[i])) { yaw = i * 45; pitch = 18.435f; orbit = false; }
            }
            if (!rupture)
            {
                impact = EditorGUILayout.Popup("화면 임팩트 (L0)", impact, Impacts);
                if (index >= 2)
                    for (int row = 0; row < 2; row++)
                        using (new EditorGUILayout.HorizontalScope())
                            for (int i = row * 4; i < row * 4 + 4; i++)
                            {
                                var flag = (ClaudeV3Layers)(1 << i);
                                if (GUILayout.Toggle((layers & flag) != 0, LayerNames[i])) layers |= flag; else layers &= ~flag;
                            }
            }
            age = EditorGUILayout.Slider("타격 후 시각 (초)", age, 0, Duration);
            EditorGUILayout.LabelField(rupture ? "파열 단독: A=관통 가시 세트, B=L7, C·D=L2+L3+L7" : "D의 L0는 첫 적중에만 반응합니다. 카메라 피드백은 이 창 안의 화면 변환이며 실제 전투 카메라를 바꾸지 않습니다.", EditorStyles.miniLabel);

            var rect = GUILayoutUtility.GetRect(32, 120, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
            if (Event.current.type == EventType.MouseDrag && rect.Contains(Event.current.mousePosition))
            {
                yaw += Event.current.delta.x * .6f;
                pitch = Mathf.Clamp(pitch + Event.current.delta.y * .4f, -75, 80);
                Event.current.Use();
                Repaint();
            }
            if (Event.current.type != EventType.Repaint) return;
            try
            {
                if (viewer == null) viewer = new Viewer(index, profile, stage, frame);
                viewer.Configure(rupture, layers, impact, cameraOn);
                GUI.DrawTexture(rect, viewer.Render(rect, age, yaw, pitch, shot), ScaleMode.StretchToFill, false);
            }
            catch (Exception error)
            {
                playing = false;
                GUI.Label(rect, error.Message);
            }
        }
    }
}
