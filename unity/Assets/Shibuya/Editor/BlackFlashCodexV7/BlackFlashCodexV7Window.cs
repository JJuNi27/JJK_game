using System;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    public sealed class BlackFlashCodexV7Window : EditorWindow
    {
        static readonly string[] Stages = { "단색 무대", "비교용 도로", "시부야 씬 블록아웃" };
        static readonly string[] Angles = { "정면", "45도", "측면", "자유 각도" };
        static readonly string[] WhiteModes = { "V7 설정값", "끔", "켬" };

        [SerializeField] BlackFlashCodexV7Profile profile;
        [SerializeField] int candidate = 1;
        BlackFlashClaudeV6Profile legacy, legacyNoWhite;
        BlackFlashClaudeV6Preview v6;
        BlackFlashCodexV7Preview v7;
        int stage = 1, angle, white;
        float age = .117f, yaw, pitch = BlackFlashCodexV7Preview.Pitch, speed = 1;
        bool playing, screen = true, impulse = true, rupture, removeLegacyWhite;
        double started;
        string error;

        [MenuItem("JJK Game/시부야 PASS4H/흑섬 CODEX-V7 비교")]
        static void Open()
        {
            var view = GetWindow<BlackFlashCodexV7Window>("흑섬 CODEX-V7");
            view.minSize = new Vector2(440, 370);
        }

        void OnEnable()
        {
            if (profile == null) profile = BlackFlashCodexV7Profile.Load();
            legacy = BlackFlashClaudeV6Profile.Load();
            EditorApplication.update += Tick;
        }

        void OnDisable()
        {
            EditorApplication.update -= Tick;
            Release();
        }

        void Release()
        {
            v7?.Dispose();
            v7 = null;
            v6?.Dispose();
            v6 = null;
            if (legacyNoWhite != null) Object.DestroyImmediate(legacyNoWhite);
            legacyNoWhite = null;
        }

        void Tick()
        {
            if (!playing || profile == null) return;
            age = Mathf.Min(profile.Duration, (float)(EditorApplication.timeSinceStartup - started) * speed);
            playing = age < profile.Duration;
            Repaint();
        }

        void OnGUI()
        {
            EditorGUI.BeginChangeCheck();
            var chosen = (BlackFlashCodexV7Profile)EditorGUILayout.ObjectField("V7 검수 설정", profile, typeof(BlackFlashCodexV7Profile), false);
            if (EditorGUI.EndChangeCheck())
            {
                Release();
                profile = chosen;
                error = null;
            }
            if (profile == null || legacy == null)
            {
                EditorGUILayout.HelpBox("V7과 V6 검수 설정을 불러와야 합니다.", MessageType.Warning);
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
            age = EditorGUILayout.Slider("타격 후 시간 (초)", age, 0, profile.Duration);
            if (EditorGUI.EndChangeCheck()) playing = false;
            stage = EditorGUILayout.Popup("무대", stage, Stages);
            if (stage != 2)
            {
                int next = GUILayout.Toolbar(candidate, new[] { "CLAUDE-V6", "CODEX-V7" });
                if (next != candidate) { Release(); candidate = next; }
            }
            else if (candidate == 0)
            {
                Release();
                candidate = 1;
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
            white = EditorGUILayout.Popup("V7 흰 심 방전", white, WhiteModes);
            if (candidate == 0)
            {
                bool disabled = EditorGUILayout.Toggle("V6 흰 심 끄기", removeLegacyWhite);
                if (disabled != removeLegacyWhite) { Release(); removeLegacyWhite = disabled; }
            }
            if (error != null)
            {
                EditorGUILayout.HelpBox(error, MessageType.Error);
                if (GUILayout.Button("다시 불러오기")) { Release(); error = null; }
                return;
            }

            Draw(candidate == 1 ? "CODEX-V7" : "CLAUDE-V6", candidate == 1);
        }

        void Draw(string name, bool isV7)
        {
            using (new EditorGUILayout.VerticalScope())
            {
                EditorGUILayout.LabelField(name, EditorStyles.boldLabel);
                var rect = GUILayoutUtility.GetAspectRect(16f / 9, GUILayout.ExpandWidth(true));
                if (Event.current.type != EventType.Repaint) return;
                try
                {
                    float y = angle == 3 ? yaw : angle * 45;
                    float p = angle == 3 ? pitch : BlackFlashCodexV7Preview.Pitch;
                    var size = new Rect(0, 0, Mathf.Clamp(rect.width, 64, 960), Mathf.Clamp(rect.height, 36, 540));
                    Texture texture;
                    if (isV7)
                    {
                        v7 ??= new BlackFlashCodexV7Preview(profile, legacy);
                        v7.Screen = screen;
                        v7.CameraImpulse = impulse;
                        v7.RuptureOnly = rupture;
                        v7.White = white == 0 ? profile.whiteCore : white == 2;
                        texture = v7.Render(size, age, y, p, stage);
                    }
                    else
                    {
                        var viewer = LegacyViewer();
                        viewer.ScreenGain = screen && !rupture ? 1 : 0;
                        viewer.CameraFeedback = impulse && !rupture;
                        viewer.Layers = rupture ? ClaudeV6Layers.L2 | ClaudeV6Layers.L3 | ClaudeV6Layers.L7 : ClaudeV6Layers.All;
                        texture = viewer.Render(size, age, y, p, stage);
                    }
                    GUI.DrawTexture(rect, texture, ScaleMode.ScaleToFit, false);
                }
                catch (Exception problem)
                {
                    Release();
                    error = problem.Message;
                    Repaint();
                }
            }
        }

        BlackFlashClaudeV6Preview LegacyViewer()
        {
            if (!removeLegacyWhite) return v6 ??= new BlackFlashClaudeV6Preview(BlackFlashCodexV7Preview.StageProfile, legacy);
            if (v6 != null) return v6;
            var shader = Shader.Find("Hidden/JJK/BlackFlashCodexV7LegacyNoWhite");
            if (shader == null) throw new InvalidOperationException("V6 흰 심 비교 셰이더가 없습니다.");
            legacyNoWhite = Object.Instantiate(legacy);
            legacyNoWhite.hideFlags = HideFlags.HideAndDontSave;
            legacyNoWhite.emitShader = shader;
            return v6 = new BlackFlashClaudeV6Preview(BlackFlashCodexV7Preview.StageProfile, legacyNoWhite);
        }
    }
}
