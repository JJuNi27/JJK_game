using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    public sealed class BlackFlashImpactFrameWindow : EditorWindow
    {
        internal static readonly string[] Names =
        {
            "A · V12 최종 프리셋 (기존 흰 화면)",
            "B · 백색 개선 (33ms, 광구 축소)",
            "C · 검은 실루엣 (50ms)",
            "D · 만화풍 흑백 (50ms)",
            "E · 만화풍 + 접촉점 검붉은 색 (50ms)",
            "시간 · D 17ms",
            "시간 · D 33ms",
            "시간 · D 67ms",
            "D2 · 선·명암 흑백, 점무늬 없음 (67ms)",
            "D3 · 선 중심, 공격자 백·피격자 흑 (67ms, 마무리 후보)",
        };
        static readonly string[] Stages = { "흑섬 V12 (시부야 블록 캐릭터)", "다른 모델 · Gojo 펀치 (검수용 자세)", "다른 모델 · Gojo 킥 (검수용 자세)" };
        static readonly (string name, float yaw, float pitch, float close)[] Views =
        {
            ("플레이어 어깨 뒤 (게임 카메라 근사)", 71, 16, .93f), ("시부야 사선", 36, 24, 1), ("근접 (명암 확인용)", 50, 12, .32f)
        };

        BlackFlashImpactFrameQAProfile qa;
        BlackFlashClaudeV10Profile sounds;
        BlackFlashImpactFramePreview preview;
        ImpactFrameCharacterStage stage;
        AudioClip sound;
        ImpactCandidate candidate = ImpactCandidate.D3;
        int scene;
        float time, speed = 1, yaw = 71, pitch = 16, close = .93f;
        double clock;
        bool playing, chain;
        string error;

        [MenuItem("JJK Game/시부야 PASS4H/흑섬 임팩트 프레임 V1 비교")]
        static void Open() => GetWindow<BlackFlashImpactFrameWindow>("임팩트 프레임 V1");

        void OnEnable()
        {
            qa = AssetDatabase.LoadAssetAtPath<BlackFlashImpactFrameQAProfile>(BlackFlashImpactFrameQAProfile.Path);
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
            stage?.Dispose();
            preview = null;
            stage = null;
        }

        void Stop()
        {
            playing = false;
            Audio("StopAllPreviewClips");
        }

        float End => scene == 0 ? preview.Clock.End : 1.1f;

        void Tick()
        {
            if (!playing || (preview == null && stage == null)) return;
            time = Mathf.Min(End, (float)(EditorApplication.timeSinceStartup - clock) * speed);
            playing = time < End;
            Repaint();
        }

        static void Audio(string method, params object[] args)
        {
            foreach (var m in typeof(AudioImporter).Assembly.GetType("UnityEditor.AudioUtil")?.GetMethods(BindingFlags.Static | BindingFlags.Public) ?? Array.Empty<MethodInfo>())
                if (m.Name == method && m.GetParameters().Length == args.Length) { m.Invoke(null, args); return; }
        }

        void Build()
        {
            if (scene == 0) preview ??= new BlackFlashImpactFramePreview(qa, candidate, chain);
            else stage ??= new ImpactFrameCharacterStage(scene == 1 ? StrikeKind.Punch : StrikeKind.Kick);
        }

        internal static string Smoke()
        {
            var window = CreateInstance<BlackFlashImpactFrameWindow>();
            try
            {
                window.qa = BlackFlashImpactFrameQAProfile.LoadOrCreate();
                window.sounds = BlackFlashClaudeV10Profile.Load();
                int made = 0, total = Names.Length + Stages.Length - 1;
                for (int i = 0; i < Names.Length; i++)
                {
                    window.Release();
                    window.scene = 0;
                    window.candidate = (ImpactCandidate)i;
                    window.Build();
                    window.Play();
                    window.Tick();
                    if (window.sound != null && window.playing) made++;
                }
                for (int s = 1; s < Stages.Length; s++)
                {
                    window.Release();
                    window.scene = s;
                    window.Build();
                    window.Play();
                    window.Tick();
                    if (window.sound != null && window.playing) made++;
                }
                return $"{made}/{total}";
            }
            finally
            {
                window.Release();
                DestroyImmediate(window);
            }
        }

        void Play()
        {
            time = 0;
            Audio("StopAllPreviewClips");
            if (sound != null) DestroyImmediate(sound);
            var mix = scene == 0 ? preview.Clock.Mix(sounds, 0, End) : BlackFlashImpactFrameValidation.HitMix(ImpactFrameCharacterStage.Hit, 0, End);
            sound = AudioClip.Create("임팩트 프레임 검수 소리", mix.Length, 1, V10Sound.Rate, false);
            sound.hideFlags = HideFlags.HideAndDontSave;
            sound.SetData(mix, 0);
            if (Mathf.Approximately(speed, 1)) Audio("PlayPreviewClip", sound, 0, false);
            clock = EditorApplication.timeSinceStartup;
            playing = true;
        }

        void OnGUI()
        {
            if (qa == null)
            {
                EditorGUILayout.HelpBox("임팩트 프레임 QA 설정 에셋이 없습니다.", MessageType.Warning);
                if (GUILayout.Button("검수 설정 만들기")) qa = BlackFlashImpactFrameQAProfile.LoadOrCreate();
                return;
            }
            if (error != null)
            {
                EditorGUILayout.HelpBox(error, MessageType.Error);
                if (GUILayout.Button("다시 불러오기")) error = null;
                return;
            }
            EditorGUI.BeginChangeCheck();
            scene = EditorGUILayout.Popup("무대", scene, Stages);
            using (new EditorGUI.DisabledScope(scene != 0))
            {
                candidate = (ImpactCandidate)EditorGUILayout.Popup("비교 후보", (int)candidate, Names);
                chain = EditorGUILayout.Toggle("연속 흑섬 (2회)", chain);
            }
            if (EditorGUI.EndChangeCheck()) { time = 0; Release(); }
            try
            {
                Build();
                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button("처음부터 재생 (소리 포함)")) Play();
                    if (GUILayout.Button("일시 정지")) Stop();
                    if (GUILayout.Button("QA 설정 선택")) Selection.activeObject = qa;
                    if (GUILayout.Button("선택 후보 프리셋")) Selection.activeObject = qa.For(candidate);
                    if (GUILayout.Button("설정 다시 읽기")) { time = 0; Release(); Build(); }
                }
                float chosen = EditorGUILayout.Slider("재생 속도 (1배속에서만 소리)", speed, .05f, 1);
                if (!Mathf.Approximately(chosen, speed)) { speed = chosen; Stop(); }
                EditorGUI.BeginChangeCheck();
                time = EditorGUILayout.Slider("재생 위치 (실제 초)", time, 0, End);
                if (EditorGUI.EndChangeCheck()) Stop();
                float hit = scene == 0 ? preview.Clock.Contact(0) : ImpactFrameCharacterStage.Hit;
                EditorGUILayout.LabelField("현재 시각", $"적중 {(time - hit) * 1000:+0;-0}ms · 임팩트 프레임 세기 {(scene == 0 ? preview.LastWeight : stage.LastWeight):0.00}");
                using (new EditorGUILayout.HorizontalScope())
                    foreach (var v in Views)
                        if (GUILayout.Button(v.name)) (yaw, pitch, close) = (v.yaw, v.pitch, v.close);
                yaw = EditorGUILayout.Slider("카메라 좌우각", yaw, -180, 180);
                pitch = EditorGUILayout.Slider("카메라 높이각", pitch, 5, 55);
                close = EditorGUILayout.Slider("시야 배율 (작을수록 확대)", close, .2f, 1);
                EditorGUILayout.HelpBox("게임 카메라 근사는 QA 화면 구도이며 실제 전투 카메라가 아니다. 설정 에셋을 바꾼 뒤에는 '설정 다시 읽기'를 누른다.", MessageType.None);
                var area = GUILayoutUtility.GetAspectRect(16f / 9);
                if (Event.current.type != EventType.Repaint) return;
                float width = Mathf.Clamp(area.width, 64, 1280);
                var rect = new Rect(0, 0, width, width * 9 / 16);
                var image = scene == 0 ? preview.Render(rect, time, yaw, pitch, close) : stage.Render(rect, time, yaw, pitch, 10.3f, close, qa.For(candidate == ImpactCandidate.A ? ImpactCandidate.D : candidate));
                GUI.DrawTexture(area, image, ScaleMode.ScaleToFit, false);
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
