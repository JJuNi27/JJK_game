using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    public sealed class BlackFlashClaudeV11Window : EditorWindow
    {
        internal static readonly string[] Names =
        {
            "설정 에셋", "A · 기준 (V9 + 300ms + 미세 주력)", "B · 중심 채움", "C · 정점 표시 정지", "D · 작은 조각 줄이기", "E · 조합 (B+C+D)"
        };
        static readonly (string name, float yaw, float pitch, float close)[] Views =
        {
            ("옆 관전", -12, 15, 1), ("플레이어 어깨 뒤 (근사)", 71, 16, .93f), ("시부야 대각", 36, 24, 1)
        };

        BlackFlashClaudeV11Profile profile;
        BlackFlashClaudeV11Preview preview;
        AudioClip sound;
        V11Candidate candidate = V11Candidate.Mix;
        float time, speed = 1, yaw = -12, pitch = 15, close = 1;
        double clock;
        bool playing;
        int stamp;
        string error;

        [MenuItem("JJK Game/시부야 PASS4H/흑섬 CLAUDE-V11 속 채움 원인 비교")]
        static void Open() => GetWindow<BlackFlashClaudeV11Window>("흑섬 CLAUDE-V11");

        void OnEnable()
        {
            profile = BlackFlashClaudeV11Profile.Load();
            EditorApplication.update += Tick;
        }

        void OnDisable()
        {
            EditorApplication.update -= Tick;
            Release();
        }

        void Release()
        {
            Stop();
            if (sound != null) DestroyImmediate(sound);
            preview?.Dispose();
            preview = null;
        }

        void Stop()
        {
            playing = false;
            Audio("StopAllPreviewClips");
        }

        void Tick()
        {
            if (!playing || preview == null) return;
            time = Mathf.Min(preview.Line.End, (float)(EditorApplication.timeSinceStartup - clock) * speed);
            playing = time < preview.Line.End;
            Repaint();
        }

        // Unity 편집기의 공개되지 않은 미리듣기 기능. 없으면 소리만 나지 않는다.
        static void Audio(string method, params object[] args)
        {
            foreach (var m in typeof(AudioImporter).Assembly.GetType("UnityEditor.AudioUtil")?.GetMethods(BindingFlags.Static | BindingFlags.Public) ?? Array.Empty<MethodInfo>())
                if (m.Name == method && m.GetParameters().Length == args.Length) { m.Invoke(null, args); return; }
        }

        internal static string Smoke()
        {
            var window = CreateInstance<BlackFlashClaudeV11Window>();
            try
            {
                int made = 0;
                for (int i = 0; i < Names.Length; i++)
                {
                    window.Release();
                    window.preview = new BlackFlashClaudeV11Preview(window.profile, (V11Candidate)i);
                    window.Play();
                    window.Tick();
                    if (window.sound != null && window.sound.samples > 0 && window.playing) made++;
                }
                return $"{made}/{Names.Length}";
            }
            finally { DestroyImmediate(window); }
        }

        void Play()
        {
            time = 0;
            Audio("StopAllPreviewClips");
            if (sound != null) DestroyImmediate(sound);
            if (Mathf.Approximately(speed, 1))
            {
                var mix = V10Sound.Mix(preview.Line, preview.Sound, 0, preview.Line.End);
                sound = AudioClip.Create("CLAUDE-V11 검수 소리", mix.Length, 1, V10Sound.Rate, false);
                sound.hideFlags = HideFlags.HideAndDontSave;
                sound.SetData(mix, 0);
                Audio("PlayPreviewClip", sound, 0, false);
            }
            clock = EditorApplication.timeSinceStartup;
            playing = true;
        }

        void OnGUI()
        {
            if (profile == null)
            {
                EditorGUILayout.HelpBox("CLAUDE-V11 검수 설정 에셋이 없습니다.", MessageType.Warning);
                if (GUILayout.Button("검수 설정 만들기")) profile = BlackFlashClaudeV11Profile.LoadOrCreate();
                return;
            }
            if (error != null)
            {
                EditorGUILayout.HelpBox(error, MessageType.Error);
                if (GUILayout.Button("다시 불러오기")) error = null;
                return;
            }
            EditorGUI.BeginChangeCheck();
            candidate = (V11Candidate)EditorGUILayout.Popup("비교 후보", (int)candidate, Names);
            int now = EditorUtility.GetDirtyCount(profile);
            if (EditorGUI.EndChangeCheck() || now != stamp) { stamp = now; time = 0; Release(); }
            try
            {
                preview ??= new BlackFlashClaudeV11Preview(profile, candidate);
                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button("처음부터 재생 (소리 포함)")) Play();
                    if (GUILayout.Button("일시 정지")) Stop();
                    if (GUILayout.Button("설정 선택")) Selection.activeObject = profile;
                }
                float chosen = EditorGUILayout.Slider("속도 (1배속에서만 소리)", speed, .1f, 1);
                if (!Mathf.Approximately(chosen, speed)) { speed = chosen; Stop(); }
                EditorGUI.BeginChangeCheck();
                time = EditorGUILayout.Slider("재생 위치 (초)", time, 0, preview.Line.End);
                if (EditorGUI.EndChangeCheck()) Stop();
                float explosion = preview.Line.Explosion(0);
                EditorGUILayout.LabelField("현재 시각", $"적중 {(time - preview.Line.touch[0]) * 1000:+0;-0}ms · 폭발 {(time - explosion) * 1000:+0;-0}ms · 표시 시계 {(preview.Shown(time) - explosion) * 1000:+0;-0}ms");
                using (new EditorGUILayout.HorizontalScope())
                    foreach (var v in Views)
                        if (GUILayout.Button(v.name)) (yaw, pitch, close) = (v.yaw, v.pitch, v.close);
                yaw = EditorGUILayout.Slider("카메라 좌우각", yaw, -180, 180);
                pitch = EditorGUILayout.Slider("카메라 높이각", pitch, 5, 55);
                var area = GUILayoutUtility.GetAspectRect(16f / 9);
                if (Event.current.type != EventType.Repaint) return;
                float width = Mathf.Clamp(area.width, 64, 1280);
                GUI.DrawTexture(area, preview.Render(new Rect(0, 0, width, width * 9 / 16), time, yaw, pitch, close), ScaleMode.ScaleToFit, false);
            }
            catch (Exception problem)
            {
                Release();
                error = problem.Message;
                Repaint();
            }
        }
    }
}
