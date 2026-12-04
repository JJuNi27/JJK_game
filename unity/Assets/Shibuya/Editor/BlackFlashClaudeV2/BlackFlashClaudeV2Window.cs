using System;
using UnityEditor;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    // 세 후보를 같은 카메라·타격 위치·FOV·무대에서 비교한다. 기존 후보는 각자의 원래 합성 구성으로 읽기만 한다.
    public sealed class BlackFlashClaudeV2Window : EditorWindow
    {
        public static readonly string[] Candidates = { "A · CLAUDE-V1 전체 합성", "B · Codex FULL COMPOSITE V1", "C · CLAUDE-V2 FULL COMPOSITE" };
        static readonly string[] LayerNames = { "L0 화면", "L1 접촉광", "L2 검은 주획", "L3 외곽·발광·에너지장", "L4 풍압·공간 압력", "L5 파편·잔류 점·연무", "L6 방출 번개·잔류 방전", "L7 중심 파지직·재점화" };
        static readonly string[] Shots = { "효과 단독 배경", "도로·캐릭터 대리물" };
        static readonly string[] Views = { "정면", "45도", "측면" };
        static readonly string[] Speeds = { "1배속", "0.5배속", "0.25배속" };
        static readonly float[] Rates = { 1, .5f, .25f };
        static readonly string[] Impacts = { "기본", "저강도", "끔" };

        BlackFlashClaudeV2Profile profile;
        Viewer viewer;
        ClaudeV2Layers layers = ClaudeV2Layers.All;
        int index = 2, shot = 1, speed, impact;
        float age, yaw, pitch = 18.435f;
        double last;
        bool playing, loop = true, rupture, orbit;

        [MenuItem("JJK Game/시부야 PASS4H/흑섬 CLAUDE-V2 FULL COMPOSITE 비교")]
        static void Open() => GetWindow<BlackFlashClaudeV2Window>("흑섬 CLAUDE-V2");

        // 창과 배치 검증이 같은 방식으로 후보를 만든다.
        public sealed class Viewer : IDisposable
        {
            public readonly int Index;
            public readonly BlackFlashClaudePreview V1;
            public readonly BlackFlashFullPreview Full;
            public readonly BlackFlashClaudeV2Preview V2;
            public Viewer(int index, BlackFlashClaudeV2Profile v2Profile)
            {
                Index = index;
                var baseline = AssetDatabase.LoadAssetAtPath<BlackFlashCohesionProfile>(BlackFlashCohesionPreview.ProfilePath);
                if (index == 0) { V1 = new BlackFlashClaudePreview(baseline, BlackFlashMotionProfile.Load(), BlackFlashClaudeProfile.Load(), true); BlackFlashClaudeWindow.Apply(V1, 6); }
                else if (index == 1) Full = new BlackFlashFullPreview(baseline, BlackFlashFullProfile.Load());
                else V2 = new BlackFlashClaudeV2Preview(baseline, v2Profile);
            }
            public float Duration => V2 != null ? V2.Duration : 1f;

            // rupture: 동일 조건 파열 단독. A=관통 가시 세트만, B=L7만, C=L2+L3+L7 (C는 붉은 외곽을 L3가 소유)
            public void Configure(bool rupture, ClaudeV2Layers layers, int impactMode)
            {
                if (V1 != null)
                {
                    V1.Main = V1.Pressure = !rupture;
                    V1.L7 = true;
                    if (rupture) { V1.ContactLight = V1.Haze = V1.ScreenImpact = false; }
                    else { BlackFlashClaudeWindow.Apply(V1, 6); if (impactMode == 2) V1.ScreenImpact = false; }
                }
                if (Full != null)
                {
                    Full.Layers = rupture ? FullFlashLayers.L7 : FullFlashLayers.All;
                    Full.ScreenGain = impactMode == 0 ? 1 : impactMode == 1 ? .35f : 0;
                }
                if (V2 != null)
                {
                    V2.Layers = rupture ? ClaudeV2Layers.L2 | ClaudeV2Layers.L3 | ClaudeV2Layers.L7 : layers;
                    V2.ScreenGain = impactMode == 0 ? 1 : impactMode == 1 ? V2.Profile.lowIntensity : 0;
                }
            }

            public Texture Render(Rect rect, float age, float yaw, float pitch, int shot)
            {
                if (V1 != null) return V1.Render(rect, age, yaw, pitch, shot);
                if (Full != null) return Full.Render(rect, age, yaw, pitch, shot);
                return V2.Render(rect, age, yaw, pitch, shot);
            }

            public void Dispose() { V1?.Dispose(); Full?.Dispose(); V2?.Dispose(); }
        }

        void OnEnable()
        {
            profile = BlackFlashClaudeV2Profile.Load();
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
            profile = (BlackFlashClaudeV2Profile)EditorGUILayout.ObjectField("CLAUDE-V2 설정", profile, typeof(BlackFlashClaudeV2Profile), false);
            index = EditorGUILayout.Popup("비교 후보", index, Candidates);
            if (EditorGUI.EndChangeCheck()) Release();
            if (profile == null)
            {
                if (GUILayout.Button("CLAUDE-V2 설정 준비")) profile = BlackFlashClaudeV2Profile.Prepare();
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
                if (GUILayout.Button("설정 선택")) Selection.activeObject = profile;
                if (GUILayout.Button("설정 다시 읽기")) Release();
                for (int i = 0; i < Views.Length; i++)
                    if (GUILayout.Button(Views[i])) { yaw = i * 45; pitch = 18.435f; orbit = false; }
            }
            if (!rupture)
            {
                impact = EditorGUILayout.Popup("화면 임팩트 (L0)", impact, Impacts);
                if (index == 2)
                    for (int row = 0; row < 2; row++)
                        using (new EditorGUILayout.HorizontalScope())
                            for (int i = row * 4; i < row * 4 + 4; i++)
                            {
                                var flag = (ClaudeV2Layers)(1 << i);
                                if (GUILayout.Toggle((layers & flag) != 0, LayerNames[i])) layers |= flag; else layers &= ~flag;
                            }
            }
            age = EditorGUILayout.Slider("타격 후 시각 (초)", age, 0, Duration);
            EditorGUILayout.LabelField(rupture ? "파열 단독: A=관통 가시 세트, B=L7, C=L2+L3+L7 (C의 붉은 외곽은 L3 소유)" : "C의 L0는 첫 적중에만 반응하며 내부 재점화에는 화면 반전을 걸지 않습니다.", EditorStyles.miniLabel);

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
                if (viewer == null) viewer = new Viewer(index, profile);
                viewer.Configure(rupture, layers, impact);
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
