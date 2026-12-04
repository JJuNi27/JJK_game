using System;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    public sealed class BlackFlashClaudeV9Window : EditorWindow
    {
        internal static readonly string[] Candidates = { "CODEX-V7", "CLAUDE-V7", "CLAUDE-V8", "CLAUDE-V9" };
        internal static readonly string[] Steps =
        {
            "설정 그대로", "1 · CLAUDE-V8 그대로", "2 · + 파열 밀도", "3 · + 검붉은 색 분리", "4 · + 이어진 풍압·파편 반응 (최종)"
        };
        static readonly string[] Stages = { "단색 무대", "비교용 도로", "시부야 씬 블록아웃" };
        static readonly string[] Angles = { "정면", "45도", "측면", "자유 각도" };
        static readonly string[] Views = { "전체", "파열만", "풍압만" };
        static readonly string[] WhiteModes = { "설정값 (기본 끔)", "끔", "켬" };
        const float Length = 1;

        [SerializeField] BlackFlashClaudeV9Profile profile;
        [SerializeField] int candidate = 3, step;
        int stage = 1, angle, white, part;
        float age = .117f, yaw, pitch = BlackFlashClaudeV9Preview.Pitch, speed = 1;
        bool playing, screen = true, impulse = true;
        double started;
        string error;
        IDisposable viewer;
        BlackFlashClaudeV9Profile staged;

        [MenuItem("JJK Game/시부야 PASS4H/흑섬 CLAUDE-V9 비교")]
        static void Open()
        {
            var view = GetWindow<BlackFlashClaudeV9Window>("흑섬 CLAUDE-V9");
            view.minSize = new Vector2(460, 400);
        }

        // 개선 단계 1–4를 메모리 복제본에 적용한다. 0은 설정 에셋 그대로.
        internal static BlackFlashClaudeV9Profile StageProfile(BlackFlashClaudeV9Profile source, int step)
        {
            if (step <= 0) return source;
            var copy = Object.Instantiate(source);
            copy.hideFlags = HideFlags.HideAndDontSave;
            copy.featDensity = step >= 2;
            copy.featColor = step >= 3;
            copy.featAir = step >= 4;
            return copy;
        }

        void OnEnable()
        {
            if (profile == null) profile = BlackFlashClaudeV9Profile.Load();
            EditorApplication.update += Tick;
        }

        void OnDisable()
        {
            EditorApplication.update -= Tick;
            Release();
        }

        void Release()
        {
            viewer?.Dispose();
            viewer = null;
            if (staged != null && staged != profile) Object.DestroyImmediate(staged);
            staged = null;
        }

        void Tick()
        {
            if (!playing) return;
            age = Mathf.Min(Length, (float)(EditorApplication.timeSinceStartup - started) * speed);
            playing = age < Length;
            Repaint();
        }

        void OnGUI()
        {
            EditorGUI.BeginChangeCheck();
            var chosen = (BlackFlashClaudeV9Profile)EditorGUILayout.ObjectField("V9 검수 설정", profile, typeof(BlackFlashClaudeV9Profile), false);
            if (EditorGUI.EndChangeCheck())
            {
                Release();
                profile = chosen;
                error = null;
            }
            if (profile == null)
            {
                EditorGUILayout.HelpBox("V9 검수 설정을 불러와야 합니다.", MessageType.Warning);
                return;
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("설정 선택")) Selection.activeObject = profile;
                if (GUILayout.Button("타격 재생"))
                {
                    started = EditorApplication.timeSinceStartup;
                    age = 0;
                    playing = true;
                }
                if (GUILayout.Button("일시 정지")) playing = false;
                float next = EditorGUILayout.Slider("속도", speed, .25f, 1);
                if (!Mathf.Approximately(next, speed))
                {
                    speed = next;
                    if (playing) started = EditorApplication.timeSinceStartup - age / speed;
                }
            }
            EditorGUI.BeginChangeCheck();
            age = EditorGUILayout.Slider("타격 후 시간 (초)", age, 0, Length);
            if (EditorGUI.EndChangeCheck()) playing = false;
            stage = EditorGUILayout.Popup("무대", stage, Stages);
            int pick = GUILayout.Toolbar(candidate, Candidates);
            if (pick != candidate) { Release(); candidate = pick; }
            if (candidate == 3)
            {
                int next = EditorGUILayout.Popup("V9 개선 단계", step, Steps);
                if (next != step) { Release(); step = next; }
            }
            angle = EditorGUILayout.Popup("시점", angle, Angles);
            if (angle == 3)
            {
                yaw = EditorGUILayout.Slider("좌우 각도", yaw, -180, 180);
                pitch = EditorGUILayout.Slider("높이 각도", pitch, -5, 70);
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                screen = GUILayout.Toggle(screen, "화면 임팩트 (L0)");
                impulse = GUILayout.Toggle(impulse, "카메라 충격");
            }
            part = GUILayout.Toolbar(part, Views);
            if (part == 2 && candidate != 3)
            {
                EditorGUILayout.HelpBox("풍압만 보기는 CLAUDE-V9에서 지원합니다. V8 풍압은 V9 개선 단계 1에서 볼 수 있습니다.", MessageType.Info);
                return;
            }
            if (candidate == 3) white = EditorGUILayout.Popup("V9 흰 심 방전", white, WhiteModes);
            if (stage == 2 && candidate == 1)
            {
                EditorGUILayout.HelpBox("시부야 씬 블록아웃은 CODEX-V7 계열 프리뷰(CODEX-V7, CLAUDE-V8, CLAUDE-V9)만 지원합니다.", MessageType.Info);
                return;
            }
            if (error != null)
            {
                EditorGUILayout.HelpBox(error, MessageType.Error);
                if (GUILayout.Button("다시 불러오기")) { Release(); error = null; }
                return;
            }

            EditorGUILayout.LabelField(Candidates[candidate] + (candidate == 3 && step > 0 ? " · " + Steps[step] : ""), EditorStyles.boldLabel);
            var rect = GUILayoutUtility.GetAspectRect(16f / 9, GUILayout.ExpandWidth(true));
            if (Event.current.type != EventType.Repaint) return;
            try
            {
                float y = angle == 3 ? yaw : angle * 45;
                float p = angle == 3 ? pitch : BlackFlashClaudeV9Preview.Pitch;
                if (stage == 2 && angle != 3) y = 18;
                var size = new Rect(0, 0, Mathf.Clamp(rect.width, 64, 960), Mathf.Clamp(rect.height, 36, 540));
                GUI.DrawTexture(rect, Render(size, y, p), ScaleMode.ScaleToFit, false);
            }
            catch (Exception problem)
            {
                Release();
                error = problem.Message;
                Repaint();
            }
        }

        // 기존 비교 창과 같이 프리뷰는 한 번에 하나만 소유한다(기존 프리뷰의 씬 마스크 한도).
        Texture Render(Rect size, float y, float p)
        {
            bool rupture = part == 1;
            switch (candidate)
            {
                case 0:
                {
                    var codex = (BlackFlashCodexV7Preview)(viewer ??= new BlackFlashCodexV7Preview(BlackFlashCodexV7Profile.Load(), BlackFlashClaudeV6Profile.Load()));
                    codex.Screen = screen;
                    codex.CameraImpulse = impulse;
                    codex.RuptureOnly = rupture;
                    codex.White = false;
                    return codex.Render(size, age, y, p, stage);
                }
                case 1:
                {
                    var v7 = (BlackFlashClaudeV7Window.Viewer)(viewer ??= new BlackFlashClaudeV7Window.Viewer(3, BlackFlashClaudeV7Profile.Load()));
                    v7.Configure(rupture, ClaudeV7Layers.All, screen ? 0 : 2, impulse);
                    return v7.Render(size, age, y, p, stage);
                }
                case 2:
                {
                    var v8 = (BlackFlashClaudeV8Preview)(viewer ??= new BlackFlashClaudeV8Preview(BlackFlashClaudeV8Profile.Load(), BlackFlashClaudeV6Profile.Load()));
                    v8.Screen = screen;
                    v8.CameraImpulse = impulse;
                    v8.RuptureOnly = rupture;
                    return v8.Render(size, age, y, p, stage);
                }
                default:
                {
                    if (viewer == null)
                    {
                        staged = StageProfile(profile, step);
                        viewer = new BlackFlashClaudeV9Preview(staged, BlackFlashClaudeV6Profile.Load());
                    }
                    var v9 = (BlackFlashClaudeV9Preview)viewer;
                    v9.Screen = screen;
                    v9.CameraImpulse = impulse;
                    v9.RuptureOnly = rupture;
                    v9.AirOnly = part == 2;
                    v9.White = white == 0 ? v9.Settings.whiteCore : white == 2;
                    return v9.Render(size, age, y, p, stage);
                }
            }
        }
    }
}
