using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace JJKGame.Shibuya.EditorTools
{
    public sealed class BlackFlashClaudeV10Window : EditorWindow
    {
        internal static readonly string[] Names =
        {
            "설정 에셋", "A · 기존 V9 즉시 폭발", "B · 기존 Timing QA", "C · 150ms 정적 후 폭발",
            "D · 300ms 정적 후 폭발", "E · 500ms 정적 후 폭발 (사용자 제안)", "F · 500ms + 미세 주력 후 폭발"
        };
        static readonly (string name, float yaw, float pitch, float close)[] Views =
        {
            ("옆 관전", -12, 15, 1), ("플레이어 어깨 뒤 (근사)", 71, 16, .93f), ("시부야 대각", 36, 24, 1)
        };

        BlackFlashClaudeV10Profile profile;
        BlackFlashClaudeV10Preview preview;
        AudioClip sound;
        V10Candidate candidate = V10Candidate.E;
        float time, speed = 1, yaw = -12, pitch = 15, close = 1;
        double clock;
        bool playing, chain, actorsOnly, hud = true;
        int stamp;
        string error;

        [MenuItem("JJK Game/시부야 PASS4H/흑섬 CLAUDE-V10 지연 폭발 비교")]
        static void Open() => GetWindow<BlackFlashClaudeV10Window>("흑섬 CLAUDE-V10");

        void OnEnable()
        {
            profile = BlackFlashClaudeV10Profile.Load();
            EditorApplication.update += Tick;
        }

        void OnDisable()
        {
            EditorApplication.update -= Tick;
            Release();
        }

        void Release()
        {
            playing = false;
            Audio("StopAllPreviewClips");
            if (sound != null) DestroyImmediate(sound);
            preview?.Dispose();
            preview = null;
        }

        void Tick()
        {
            if (!playing || preview == null) return;
            time = Mathf.Min(preview.Line.End, (float)(EditorApplication.timeSinceStartup - clock) * speed);
            playing = time < preview.Line.End;
            Repaint();
        }

        // Unity 편집기의 공개되지 않은 미리듣기 기능. 없으면 소리만 나지 않고 화면 비교는 계속된다.
        static bool Audio(string method, params object[] args)
        {
            foreach (var m in typeof(AudioImporter).Assembly.GetType("UnityEditor.AudioUtil")?.GetMethods(BindingFlags.Static | BindingFlags.Public) ?? Array.Empty<MethodInfo>())
                if (m.Name == method && m.GetParameters().Length == args.Length) { m.Invoke(null, args); return true; }
            return false;
        }

        // 배치 검사: 모든 후보에서 창의 프리뷰·소리 준비 경로를 실제로 실행한다.
        internal static string Smoke()
        {
            var window = CreateInstance<BlackFlashClaudeV10Window>();
            try
            {
                int made = 0;
                for (int i = 0; i < Names.Length * 2; i++)
                {
                    window.Release();
                    window.preview = new BlackFlashClaudeV10Preview(window.profile, (V10Candidate)(i % Names.Length), i >= Names.Length);
                    window.Play();
                    window.Tick();
                    if (window.sound != null && window.sound.samples > 0 && window.playing) made++;
                }
                return $"후보 {made}/{Names.Length * 2}, 미리듣기 재생 함수 {(Audio("PlayPreviewClip", window.sound, 0, false) ? "있음" : "없음")}, 정지 함수 {(Audio("StopAllPreviewClips") ? "있음" : "없음")}";
            }
            finally { DestroyImmediate(window); }
        }

        void Play()
        {
            time = 0;
            if (sound != null) DestroyImmediate(sound);
            if (Mathf.Approximately(speed, 1))
            {
                var mix = V10Sound.Mix(preview.Line, profile, 0, preview.Line.End);
                sound = AudioClip.Create("CLAUDE-V10 검수 소리", mix.Length, 1, V10Sound.Rate, false);
                sound.hideFlags = HideFlags.HideAndDontSave;
                sound.SetData(mix, 0);
                Audio("StopAllPreviewClips");
                Audio("PlayPreviewClip", sound, 0, false);
            }
            clock = EditorApplication.timeSinceStartup;
            playing = true;
        }

        void OnGUI()
        {
            if (profile == null)
            {
                EditorGUILayout.HelpBox("CLAUDE-V10 검수 설정 에셋이 없습니다.", MessageType.Warning);
                if (GUILayout.Button("검수 설정 만들기")) profile = BlackFlashClaudeV10Profile.LoadOrCreate();
                return;
            }
            if (error != null)
            {
                EditorGUILayout.HelpBox(error, MessageType.Error);
                if (GUILayout.Button("다시 불러오기")) error = null;
                return;
            }
            EditorGUI.BeginChangeCheck();
            candidate = (V10Candidate)EditorGUILayout.Popup("비교 후보", (int)candidate, Names);
            chain = EditorGUILayout.Toggle("연속 흑섬 2회 기록", chain);
            bool changed = EditorGUI.EndChangeCheck();
            int now = EditorUtility.GetDirtyCount(profile);
            if (changed || now != stamp) { stamp = now; time = 0; Release(); }
            try
            {
                preview ??= new BlackFlashClaudeV10Preview(profile, candidate, chain);
                var line = preview.Line;
                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button("처음부터 재생 (소리 포함)")) Play();
                    if (GUILayout.Button("일시 정지")) { playing = false; Audio("StopAllPreviewClips"); }
                    if (GUILayout.Button("설정 선택")) Selection.activeObject = profile;
                }
                float chosen = EditorGUILayout.Slider("속도 (1배속에서만 소리)", speed, .1f, 1);
                if (!Mathf.Approximately(chosen, speed))
                {
                    speed = chosen;
                    playing = false;
                    Audio("StopAllPreviewClips");
                }
                EditorGUI.BeginChangeCheck();
                time = EditorGUILayout.Slider("재생 위치 (초)", time, 0, line.End);
                if (EditorGUI.EndChangeCheck()) { playing = false; Audio("StopAllPreviewClips"); }
                float afterTouch = time - line.touch[0], afterFlash = time - line.Explosion(0);
                EditorGUILayout.LabelField("첫 타격 기준", $"적중 {afterTouch * 1000:+0;-0}ms · 폭발 {afterFlash * 1000:+0;-0}ms · 자세 해제 {(time - line.release[0]) * 1000:+0;-0}ms");
                using (new EditorGUILayout.HorizontalScope())
                    foreach (var v in Views)
                        if (GUILayout.Button(v.name)) (yaw, pitch, close) = (v.yaw, v.pitch, v.close);
                yaw = EditorGUILayout.Slider("카메라 좌우각", yaw, -180, 180);
                pitch = EditorGUILayout.Slider("카메라 높이각", pitch, 5, 55);
                using (new EditorGUILayout.HorizontalScope())
                {
                    actorsOnly = GUILayout.Toggle(actorsOnly, "자세만 보기");
                    hud = GUILayout.Toggle(hud, "모의 데미지·체력 표시");
                }
                var area = GUILayoutUtility.GetAspectRect(16f / 9);
                if (Event.current.type != EventType.Repaint) return;
                preview.View.ActorsOnly = actorsOnly;
                float width = Mathf.Clamp(area.width, 64, 1280);
                GUI.DrawTexture(area, preview.Render(new Rect(0, 0, width, width * 9 / 16), time, yaw, pitch, close), ScaleMode.ScaleToFit, false);
                if (hud) Hud(area, line);
            }
            catch (Exception problem)
            {
                Release();
                error = problem.Message;
                Repaint();
            }
        }

        void Hud(Rect area, V10Timeline line)
        {
            var bar = new Rect(area.center.x - area.width * .18f, area.y + 12, area.width * .36f, 12);
            EditorGUI.DrawRect(bar, new Color(0, 0, 0, .65f));
            EditorGUI.DrawRect(new Rect(bar.x + 1, bar.y + 1, (bar.width - 2) * line.MockHealth(time) / V10Timeline.MockMaxHealth, bar.height - 2), new Color(.78f, .12f, .14f));
            for (int i = 0; i < line.touch.Length; i++)
            {
                float age = time - line.Explosion(i);
                if (age < 0 || age > .9f) continue;
                var at = preview.ScreenPoint(line.motion.contacts[i].point + Vector3.up * .75f, area.width / area.height, yaw, pitch, close);
                var style = new GUIStyle(EditorStyles.boldLabel) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.RoundToInt(area.height * .06f * Mathf.Lerp(1.6f, 1, age / .14f)) };
                style.normal.textColor = new Color(1, .12f, .2f, 1 - Mathf.InverseLerp(.6f, .9f, age));
                GUI.Label(new Rect(area.x + at.x * area.width - 120, area.y + at.y * area.height - 45 - age * area.height * .1f, 240, 90), $"흑섬!\n{line.motion.contacts[i].loss:0}", style);
            }
        }
    }
}
