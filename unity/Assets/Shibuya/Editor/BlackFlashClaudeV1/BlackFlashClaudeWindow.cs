using UnityEditor;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    public sealed class BlackFlashClaudeWindow : EditorWindow
    {
        public static readonly string[] Candidates =
        {
            "C · 기존 MOTION-REFINED",
            "F · 기존 C + L1 + L5",
            "CLAUDE-V1 · 독립 L7",
            "CLAUDE-V1 + L1 + L5 (F와 같은 보조 효과)",
            "C + L0 화면 임팩트 (L0 단독 기여 확인)",
            "CLAUDE-V1 + L0 화면 임팩트",
            "CLAUDE-V1 + L0 + L1 + L5 (전체 합성)",
        };

        public static void Apply(BlackFlashClaudePreview view, int candidate)
        {
            view.ContactLight = view.Haze = candidate == 1 || candidate == 3 || candidate == 6;
            view.ScreenImpact = candidate >= 4;
        }

        public static bool IsClaude(int candidate) => candidate == 2 || candidate == 3 || candidate == 5 || candidate == 6;

        BlackFlashClaudeProfile profile;
        BlackFlashClaudePreview preview;
        int candidate = 2, stage, layer;
        float age, yaw, pitch = 18.435f, speed = 1;
        bool play, loop = true, orbit, main = true, pressure = true, l7 = true;
        double last;

        [MenuItem("JJK Game/시부야 PASS4H/흑섬 CLAUDE-V1 독립 후보")]
        public static void Open() => GetWindow<BlackFlashClaudeWindow>("흑섬 CLAUDE-V1 QA");

        void OnEnable()
        {
            profile = BlackFlashClaudeProfile.Load();
            EditorApplication.update += Tick;
            last = EditorApplication.timeSinceStartup;
        }

        void OnDisable()
        {
            EditorApplication.update -= Tick;
            preview?.Dispose();
            preview = null;
        }

        float Duration => preview != null ? preview.Duration : 1;

        void Tick()
        {
            double now = EditorApplication.timeSinceStartup;
            float dt = (float)(now - last);
            last = now;
            if (play)
            {
                age += dt * speed;
                if (age >= Duration) { age = loop ? Mathf.Repeat(age, Duration) : Duration; if (!loop) play = false; }
                Repaint();
            }
            if (orbit) { yaw += dt * 90; Repaint(); }
        }

        void Build()
        {
            preview?.Dispose();
            preview = null;
            var baseline = AssetDatabase.LoadAssetAtPath<BlackFlashCohesionProfile>(BlackFlashCohesionPreview.ProfilePath);
            var motion = BlackFlashMotionProfile.Load();
            if (profile == null || baseline == null || motion == null) return;
            preview = new BlackFlashClaudePreview(baseline, motion, profile, IsClaude(candidate));
        }

        void OnGUI()
        {
            EditorGUILayout.HelpBox("PASS4H 독립 연구 · CLAUDE-V1은 기존 C의 L7 자리에 별도 L7을 넣어 비교합니다. G·P-CT·A–F·실제 전투 REV1은 변경하지 않습니다. L0는 별도 후보로만 켭니다.", MessageType.Info);
            EditorGUI.BeginChangeCheck();
            profile = (BlackFlashClaudeProfile)EditorGUILayout.ObjectField("CLAUDE-V1 설정", profile, typeof(BlackFlashClaudeProfile), false);
            candidate = EditorGUILayout.Popup("비교 후보", candidate, Candidates);
            if (EditorGUI.EndChangeCheck()) Build();
            if (profile == null)
            {
                if (GUILayout.Button("CLAUDE-V1 설정 만들기")) { profile = BlackFlashClaudeProfile.Prepare(); Build(); }
                return;
            }
            if (preview == null) Build();
            if (preview == null) { EditorGUILayout.HelpBox("기존 Cohesion/Motion QA 설정을 찾지 못했습니다.", MessageType.Error); return; }

            EditorGUILayout.BeginHorizontal();
            main = GUILayout.Toggle(main, "메인 G");
            pressure = GUILayout.Toggle(pressure, "풍압 P-CT");
            l7 = GUILayout.Toggle(l7, "L7");
            if (GUILayout.Button("L7 단독")) { main = pressure = false; l7 = true; }
            if (GUILayout.Button("전체 합성")) main = pressure = l7 = true;
            stage = EditorGUILayout.Popup(stage, new[] { "효과만", "도로·캐릭터 대리물" });
            EditorGUILayout.EndHorizontal();
            layer = EditorGUILayout.Popup("표시 레이어", layer, new[] { "전체 합성", "CLAUDE 검정 단독", "검정 + 발광" });

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button(play ? "일시정지" : "재생")) { play = !play; if (play && age >= Duration) age = 0; last = EditorApplication.timeSinceStartup; }
            if (GUILayout.Button("처음")) age = 0;
            loop = GUILayout.Toggle(loop, "반복");
            bool quarter = GUILayout.Toggle(speed == .25f, "0.25배속");
            bool half = GUILayout.Toggle(speed == .5f, "0.5배속");
            speed = quarter && speed != .25f ? .25f : half && speed != .5f ? .5f : quarter ? .25f : half ? .5f : 1;
            orbit = GUILayout.Toggle(orbit, "360도 회전");
            EditorGUILayout.EndHorizontal();
            age = EditorGUILayout.Slider("타격 후 시각 (초)", age, 0, Duration);

            EditorGUILayout.BeginHorizontal();
            string[] views = { "정면", "45도", "측면", "후면", "상단" };
            for (int i = 0; i < views.Length; i++)
                if (GUILayout.Button(views[i])) { yaw = new[] { 0, 45, 90, 180, 0 }[i]; pitch = i == 4 ? 78 : 18.435f; }
            if (GUILayout.Button("설정 선택")) Selection.activeObject = profile;
            if (GUILayout.Button("설정 다시 읽기")) Build();
            EditorGUILayout.EndHorizontal();

            preview.Main = main;
            preview.Pressure = pressure;
            preview.L7 = l7;
            preview.Layer = layer;
            Apply(preview, candidate);

            var r = GUILayoutUtility.GetRect(100, 100, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
            if (Event.current.type == EventType.MouseDrag && r.Contains(Event.current.mousePosition))
            {
                yaw += Event.current.delta.x * .6f;
                pitch = Mathf.Clamp(pitch + Event.current.delta.y * .4f, -70, 85);
                Event.current.Use();
                Repaint();
            }
            try
            {
                if (Event.current.type == EventType.Repaint)
                    GUI.DrawTexture(r, preview.Render(r, age, yaw, pitch, stage), ScaleMode.StretchToFill, false);
            }
            catch (System.Exception e)
            {
                play = orbit = false;
                EditorGUILayout.HelpBox(e.ToString(), MessageType.Error);
            }
        }
    }
}
