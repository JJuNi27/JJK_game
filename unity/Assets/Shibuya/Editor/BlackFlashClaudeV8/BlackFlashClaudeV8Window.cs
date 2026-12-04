using System;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    public sealed class BlackFlashClaudeV8Window : EditorWindow
    {
        internal static readonly string[] Candidates = { "CLAUDE-V6", "CODEX-V7", "CLAUDE-V7", "CLAUDE-V8" };
        internal static readonly string[] Steps =
        {
            "설정 그대로", "1 · CODEX-V7 그대로", "2 · + 화면 임팩트·적색 세계", "3 · + 풍압·속도선·공간 왜곡", "4 · + 먹물 방울·덩어리·잔류 (최종)"
        };
        static readonly string[] Stages = { "단색 무대", "비교용 도로", "시부야 씬 블록아웃" };
        static readonly string[] Angles = { "정면", "45도", "측면", "자유 각도" };
        static readonly string[] WhiteModes = { "설정값 (기본 끔)", "끔", "켬" };
        const float Length = 1;

        [SerializeField] BlackFlashClaudeV8Profile profile;
        [SerializeField] int candidate = 3, step;
        int stage = 1, angle, white;
        float age = .117f, yaw, pitch = BlackFlashClaudeV8Preview.Pitch, speed = 1;
        bool playing, screen = true, impulse = true, rupture;
        double started;
        string error;
        IDisposable viewer;
        BlackFlashClaudeV8Profile staged;

        [MenuItem("JJK Game/시부야 PASS4H/흑섬 CLAUDE-V8 비교")]
        static void Open()
        {
            var view = GetWindow<BlackFlashClaudeV8Window>("흑섬 CLAUDE-V8");
            view.minSize = new Vector2(460, 400);
        }

        // 개선 단계 1–4를 메모리 복제본에 적용한다. 0은 설정 에셋 그대로.
        internal static BlackFlashClaudeV8Profile StageProfile(BlackFlashClaudeV8Profile source, int step)
        {
            if (step <= 0) return source;
            var copy = Object.Instantiate(source);
            copy.hideFlags = HideFlags.HideAndDontSave;
            copy.featScreen = step >= 2;
            copy.featPressure = step >= 3;
            copy.featSpatter = step >= 4;
            return copy;
        }

        void OnEnable()
        {
            if (profile == null) profile = BlackFlashClaudeV8Profile.Load();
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
            var chosen = (BlackFlashClaudeV8Profile)EditorGUILayout.ObjectField("V8 검수 설정", profile, typeof(BlackFlashClaudeV8Profile), false);
            if (EditorGUI.EndChangeCheck())
            {
                Release();
                profile = chosen;
                error = null;
            }
            if (profile == null)
            {
                EditorGUILayout.HelpBox("V8 검수 설정을 불러와야 합니다.", MessageType.Warning);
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
                int next = EditorGUILayout.Popup("V8 개선 단계", step, Steps);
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
                rupture = GUILayout.Toggle(rupture, "파열만");
            }
            if (candidate == 3) white = EditorGUILayout.Popup("V8 흰 심 방전", white, WhiteModes);
            if (stage == 2 && (candidate == 0 || candidate == 2))
            {
                EditorGUILayout.HelpBox("시부야 씬 블록아웃은 CODEX-V7 계열 프리뷰(CODEX-V7, CLAUDE-V8)만 지원합니다.", MessageType.Info);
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
                float p = angle == 3 ? pitch : BlackFlashClaudeV8Preview.Pitch;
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
            switch (candidate)
            {
                case 0:
                {
                    var v6 = (BlackFlashClaudeV6Preview)(viewer ??= new BlackFlashClaudeV6Preview(BlackFlashClaudeV8Preview.StageProfile, BlackFlashClaudeV6Profile.Load()));
                    v6.ScreenGain = screen && !rupture ? 1 : 0;
                    v6.CameraFeedback = impulse && !rupture;
                    v6.Layers = rupture ? ClaudeV6Layers.L2 | ClaudeV6Layers.L3 | ClaudeV6Layers.L7 : ClaudeV6Layers.All;
                    return v6.Render(size, age, y, p, stage);
                }
                case 1:
                {
                    var codex = (BlackFlashCodexV7Preview)(viewer ??= new BlackFlashCodexV7Preview(BlackFlashCodexV7Profile.Load(), BlackFlashClaudeV6Profile.Load()));
                    codex.Screen = screen;
                    codex.CameraImpulse = impulse;
                    codex.RuptureOnly = rupture;
                    codex.White = false;
                    return codex.Render(size, age, y, p, stage);
                }
                case 2:
                {
                    var v7 = (BlackFlashClaudeV7Window.Viewer)(viewer ??= new BlackFlashClaudeV7Window.Viewer(3, BlackFlashClaudeV7Profile.Load()));
                    v7.Configure(rupture, ClaudeV7Layers.All, screen ? 0 : 2, impulse);
                    return v7.Render(size, age, y, p, stage);
                }
                default:
                {
                    if (viewer == null)
                    {
                        staged = StageProfile(profile, step);
                        viewer = new BlackFlashClaudeV8Preview(staged, BlackFlashClaudeV6Profile.Load());
                    }
                    var v8 = (BlackFlashClaudeV8Preview)viewer;
                    v8.Screen = screen;
                    v8.CameraImpulse = impulse;
                    v8.RuptureOnly = rupture;
                    v8.White = white == 0 ? v8.Settings.whiteCore : white == 2;
                    return v8.Render(size, age, y, p, stage);
                }
            }
        }
    }
}
