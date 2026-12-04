using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    public sealed class BlackFlashClaudeV12Window : EditorWindow
    {
        internal static readonly string[] Names =
        {
            "설정 에셋",
            "A · V9 즉시 발동 기준",
            "B · 순간 감속만 (200ms)",
            "C · 중심 교차 파열·방출만",
            "D · C + 후행 균열망·타격점 미세 주력",
            "E · B + D 조합",
            "시간 비교 · 감속 150ms",
            "시간 비교 · 감속 250ms",
            "시간 비교 · VFX도 절반만 감속",
            "시간 비교 · VFX도 같은 배율 감속",
            "형태 비교 · 모든 획 동시 교체",
            "형태 비교 · 유지 없이 연속 변화",
            "최종 프리셋 · E + 150ms + VFX 같은 배율 + 엇갈림",
        };
        static readonly (string name, float yaw, float pitch, float close)[] Views =
        {
            ("플레이어 어깨 뒤 (게임 카메라 근사)", 71, 16, .93f), ("시부야 사선", 36, 24, 1), ("측면", -12, 15, 1)
        };

        BlackFlashClaudeV12Profile profile;
        BlackFlashClaudeV10Profile sounds;
        BlackFlashClaudeV12Preview preview;
        AudioClip sound;
        V12Candidate candidate = V12Candidate.Final;
        float time, speed = 1, yaw = 71, pitch = 16, close = .93f;
        double clock;
        bool playing, chain, hud = true;
        int stamp;
        string error;

        [MenuItem("JJK Game/시부야 PASS4H/흑섬 CLAUDE-V12 즉시 작렬·순간 감속 비교")]
        static void Open() => GetWindow<BlackFlashClaudeV12Window>("흑섬 CLAUDE-V12");

        void OnEnable()
        {
            profile = BlackFlashClaudeV12Profile.Load();
            sounds = BlackFlashClaudeV10Profile.Load();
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
            time = Mathf.Min(preview.Clock.End, (float)(EditorApplication.timeSinceStartup - clock) * speed);
            playing = time < preview.Clock.End;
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
            var window = CreateInstance<BlackFlashClaudeV12Window>();
            try
            {
                int made = 0;
                for (int i = 0; i < Names.Length; i++)
                {
                    window.Release();
                    window.preview = new BlackFlashClaudeV12Preview(window.profile, (V12Candidate)i);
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
                var mix = preview.Clock.Mix(sounds, 0, preview.Clock.End);
                sound = AudioClip.Create("CLAUDE-V12 검수 소리", mix.Length, 1, V10Sound.Rate, false);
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
                EditorGUILayout.HelpBox("CLAUDE-V12 검수 설정 에셋이 없습니다.", MessageType.Warning);
                if (GUILayout.Button("검수 설정 만들기")) profile = BlackFlashClaudeV12Profile.LoadOrCreate();
                return;
            }
            if (error != null)
            {
                EditorGUILayout.HelpBox(error, MessageType.Error);
                if (GUILayout.Button("다시 불러오기")) error = null;
                return;
            }
            EditorGUI.BeginChangeCheck();
            candidate = (V12Candidate)EditorGUILayout.Popup("비교 후보", (int)candidate, Names);
            chain = EditorGUILayout.Toggle("연속 흑섬 (2회)", chain);
            int now = EditorUtility.GetDirtyCount(profile) + (preview != null ? EditorUtility.GetDirtyCount(preview.Profile) : 0);
            if (EditorGUI.EndChangeCheck() || now != stamp) { stamp = now; time = 0; Release(); }
            try
            {
                if (preview == null)
                {
                    preview = new BlackFlashClaudeV12Preview(profile, candidate, chain);
                    stamp = EditorUtility.GetDirtyCount(profile) + EditorUtility.GetDirtyCount(preview.Profile);
                }
                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button("처음부터 재생 (소리 포함)")) Play();
                    if (GUILayout.Button("일시 정지")) Stop();
                    if (GUILayout.Button("설정 선택")) Selection.activeObject = preview.Profile;
                    hud = GUILayout.Toggle(hud, "모의 피해·체력 표시");
                }
                float chosen = EditorGUILayout.Slider("재생 속도 (1배속에서만 소리)", speed, .1f, 1);
                if (!Mathf.Approximately(chosen, speed)) { speed = chosen; Stop(); }
                EditorGUI.BeginChangeCheck();
                time = EditorGUILayout.Slider("재생 위치 (실제 초)", time, 0, preview.Clock.End);
                if (EditorGUI.EndChangeCheck()) Stop();
                var line = preview.Clock;
                EditorGUILayout.LabelField("현재 시각", $"적중 {(time - line.Contact(0)) * 1000:+0;-0}ms · 자세 속도 {line.PoseSpeed(time):0.00}배 · VFX 시계 {(line.Effect(time) - line.motion.contacts[0].time) * 1000:+0;-0}ms");
                using (new EditorGUILayout.HorizontalScope())
                    foreach (var v in Views)
                        if (GUILayout.Button(v.name)) (yaw, pitch, close) = (v.yaw, v.pitch, v.close);
                yaw = EditorGUILayout.Slider("카메라 좌우각", yaw, -180, 180);
                pitch = EditorGUILayout.Slider("카메라 높이각", pitch, 5, 55);
                var area = GUILayoutUtility.GetAspectRect(16f / 9);
                if (Event.current.type != EventType.Repaint) return;
                float width = Mathf.Clamp(area.width, 64, 1280);
                GUI.DrawTexture(area, preview.Render(new Rect(0, 0, width, width * 9 / 16), time, yaw, pitch, close), ScaleMode.ScaleToFit, false);
                if (!hud) return;
                var bar = new Rect(area.x + 12, area.y + 12, Mathf.Min(260, area.width * .3f), 14);
                EditorGUI.DrawRect(bar, new Color(0, 0, 0, .7f));
                EditorGUI.DrawRect(new Rect(bar.x + 1, bar.y + 1, (bar.width - 2) * line.MockHealth(time) / V12Clock.MockMaxHealth, bar.height - 2), new Color(.78f, .12f, .14f));
                if (time >= line.Contact(0) && time < line.Contact(0) + .6f)
                    GUI.Label(new Rect(bar.x, bar.yMax + 2, 200, 20), $"흑섬 -{line.source.contacts[0].loss:0} (모의)", EditorStyles.whiteBoldLabel);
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
