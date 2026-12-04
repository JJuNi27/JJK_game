using System;
using UnityEditor;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    public sealed class BlackFlashV9TimingWindow : EditorWindow
    {
        static readonly string[] Modes =
        {
            "설정 에셋", "A · 기존 V9", "B · 잔류", "C · 잔류와 자세 유지",
            "D · 느린 복귀 추가", "E · 방향 충격 카메라"
        };
        BlackFlashV9TimingProfile profile;
        BlackFlashV9TimingPreview preview;
        V9TimingMotion motion;
        float time, speed = 1, yaw = -12, pitch = 15;
        double clock;
        bool playing, chain, actorsOnly, screen = true, camera = true;
        int mode;
        string error;

        [MenuItem("JJK Game/시부야 PASS4H/흑섬 V9 타이밍 비교")]
        static void Open() => GetWindow<BlackFlashV9TimingWindow>("흑섬 V9 타이밍");

        void OnEnable()
        {
            profile = BlackFlashV9TimingProfile.Load();
            EditorApplication.update += Tick;
        }

        void OnDisable()
        {
            EditorApplication.update -= Tick;
            Release();
        }

        void Release()
        {
            preview?.Dispose();
            preview = null;
            motion = null;
        }

        void Tick()
        {
            if (!playing || motion == null) return;
            time = Mathf.Min(motion.Duration, (float)(EditorApplication.timeSinceStartup - clock) * speed);
            playing = time < motion.Duration;
            Repaint();
        }

        void OnGUI()
        {
            if (profile == null)
            {
                EditorGUILayout.HelpBox("흑섬 V9 타이밍 QA 설정 에셋을 불러올 수 없습니다.", MessageType.Warning);
                if (GUILayout.Button("검수 설정 만들기")) profile = BlackFlashV9TimingBatch.LoadProfile();
                return;
            }
            if (error != null)
            {
                EditorGUILayout.HelpBox(error, MessageType.Error);
                if (GUILayout.Button("다시 불러오기")) error = null;
                return;
            }
            mode = EditorGUILayout.Popup("비교 조건", mode, Modes);
            bool next = EditorGUILayout.Toggle("실제 연속 흑섬 기록", chain);
            if (next != chain)
            {
                chain = next;
                playing = false;
                time = 0;
                Release();
            }
            try
            {
                motion ??= BlackFlashV9TimingStage.Load(chain);
                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button("처음부터 재생"))
                    {
                        time = 0;
                        clock = EditorApplication.timeSinceStartup;
                        playing = true;
                    }
                    if (GUILayout.Button("일시 정지")) playing = false;
                    if (GUILayout.Button("설정 선택")) Selection.activeObject = profile;
                }
                float playbackSpeed = EditorGUILayout.Slider("속도", speed, .25f, 1);
                if (!Mathf.Approximately(speed, playbackSpeed))
                {
                    speed = playbackSpeed;
                    if (playing) clock = EditorApplication.timeSinceStartup - time / speed;
                }
                EditorGUI.BeginChangeCheck();
                time = EditorGUILayout.Slider("재생 위치 (초)", time, 0, motion.Duration);
                if (EditorGUI.EndChangeCheck()) playing = false;
                yaw = EditorGUILayout.Slider("시부야 카메라 좌우각", yaw, -150, 150);
                pitch = EditorGUILayout.Slider("카메라 높이각", pitch, 5, 55);
                using (new EditorGUILayout.HorizontalScope())
                {
                    actorsOnly = GUILayout.Toggle(actorsOnly, "자세만");
                    screen = GUILayout.Toggle(screen, "화면 임팩트");
                    camera = GUILayout.Toggle(camera, "기존 V9 카메라");
                }
                var area = GUILayoutUtility.GetAspectRect(16f / 9);
                if (Event.current.type != EventType.Repaint) return;
                preview ??= new BlackFlashV9TimingPreview(BlackFlashClaudeV9Profile.Load(), BlackFlashClaudeV6Profile.Load(), profile, motion);
                preview.ActorsOnly = actorsOnly;
                preview.Screen = screen;
                preview.CameraImpulse = camera;
                preview.Options = mode switch
                {
                    1 => BlackFlashV9TimingBatch.Base,
                    2 => BlackFlashV9TimingBatch.Tail,
                    3 => BlackFlashV9TimingBatch.Hold,
                    4 => BlackFlashV9TimingBatch.Slow,
                    5 => BlackFlashV9TimingBatch.Camera,
                    _ => new V9TimingOptions(profile.residue, profile.hold, profile.slow, profile.camera)
                };
                float width = Mathf.Clamp(area.width, 64, 960);
                var image = preview.Render(new Rect(0, 0, width, width * 9 / 16), time, yaw, pitch, 2);
                GUI.DrawTexture(area, image, ScaleMode.ScaleToFit, false);
            }
            catch (Exception problem)
            {
                playing = false;
                Release();
                error = problem.Message;
                Repaint();
            }
        }
    }
}
