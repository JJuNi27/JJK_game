using UnityEditor;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    // CLAUDE-V10 Delayed Impact 검수값. 실제 전투는 이 값을 읽지 않는다.
    public sealed class BlackFlashClaudeV10Profile : ScriptableObject
    {
        internal const string Folder = "Assets/Shibuya/Editor/BlackFlashClaudeV10/";
        internal const string Path = Folder + "흑섬 CLAUDE-V10 지연 폭발 QA.asset";

        [SerializeField, Range(0, 1)] internal float delay = .5f;
        [SerializeField] internal bool linkRelease = true;
        [SerializeField, Range(0, 1.2f)] internal float poseHold = .5f;
        [SerializeField, Range(0, .3f)] internal float releaseOffset;
        [SerializeField] internal bool alignContact = true;
        [SerializeField, Range(0, .12f)] internal float contactPress = .04f;

        [SerializeField] internal bool hitSound = true;
        [SerializeField, Range(0, 1)] internal float hitVolume = .35f;
        [SerializeField] internal bool flashSound = true;
        [SerializeField, Range(0, 1)] internal float flashVolume = .9f;
        [SerializeField] internal AudioClip flashClip;

        [SerializeField] internal bool foreshadow;
        [SerializeField, Range(0, .8f)] internal float foreshadowStart = .3f;
        [SerializeField, Range(0, .2f)] internal float foreshadowQuiet = .06f;
        [SerializeField, Range(.1f, 1)] internal float foreshadowSize = .3f;
        [SerializeField, Range(.055f, .16f)] internal float foreshadowGap = .11f;

        [SerializeField, Range(0, 3)] internal float cameraShock = 1;
        [SerializeField] internal bool tail;
        [SerializeField, Range(.7f, 1.3f)] internal float tailEnd = 1.02f;
        [SerializeField, Range(.055f, .16f)] internal float tailGap = .084f;

        internal static BlackFlashClaudeV10Profile Load() => AssetDatabase.LoadAssetAtPath<BlackFlashClaudeV10Profile>(Path);

        internal static BlackFlashClaudeV10Profile LoadOrCreate()
        {
            var profile = Load();
            if (profile != null) return profile;
            profile = CreateInstance<BlackFlashClaudeV10Profile>();
            AssetDatabase.CreateAsset(profile, Path);
            AssetDatabase.SaveAssetIfDirty(profile);
            return profile;
        }
    }

    [CustomEditor(typeof(BlackFlashClaudeV10Profile)), CanEditMultipleObjects]
    sealed class BlackFlashClaudeV10ProfileInspector : Editor
    {
        static readonly (string title, (string field, string label, string tip)[] rows)[] Groups =
        {
            ("시간 · 적중에서 폭발까지", new[]
            {
                ("delay", "폭발 지연 시간 (초)", "적중부터 폭발까지의 정적. 데미지 표시, 흑섬 소리, V9 이펙트가 이 시각 하나를 함께 쓴다."),
                ("linkRelease", "폭발에 맞춰 자세 해제", "켜면 접촉 자세를 폭발 시각까지 유지한다."),
                ("poseHold", "접촉 자세 유지 시간 (초)", "위 항목을 껐을 때만 쓰는 독립 유지 시간"),
                ("releaseOffset", "정지 해제·피격 반응 시점 (폭발 후 초)", "0이면 폭발과 동시에 자세가 풀리고 피격 반응이 시작된다."),
                ("alignContact", "접촉 자세 보정", "채집된 적중 자세는 피격자가 이미 밀려나 있다. 켜면 맞기 직전의 피격자와 뻗은 주먹이 맞닿은 순간에서 멈춘다."),
                ("contactPress", "주먹이 파고드는 깊이 (m)", null),
            }),
            ("소리", new[]
            {
                ("hitSound", "평타 적중음 사용", "적중 순간에 재생한다. 현재 전투의 임시 적중음과 같은 파형이다."),
                ("hitVolume", "평타 적중음 크기", null),
                ("flashSound", "흑섬 사운드 사용", "폭발 시각에 재생한다."),
                ("flashVolume", "흑섬 사운드 크기", null),
                ("flashClip", "흑섬 사운드 파일", "비우면 코드로 합성한 임시 폭발음을 쓴다. 최종 소리가 아니다."),
            }),
            ("정적 중 미세 주력", new[]
            {
                ("foreshadow", "정적 중 미세 주력 효과", "접촉점에 아주 작은 검붉은 전류가 간헐적으로 지나간다."),
                ("foreshadowStart", "시작 시점 (지연 시간 대비 비율)", null),
                ("foreshadowQuiet", "폭발 직전 완전 정적 (초)", "폭발 직전에는 전류도 멈춘다."),
                ("foreshadowSize", "전류 크기", null),
                ("foreshadowGap", "전류 점화 간격 (초)", null),
            }),
            ("폭발 이후", new[]
            {
                ("cameraShock", "카메라 충격 강도 (배율)", "1이면 V9 값 그대로"),
                ("tail", "후속 잔류 방전 (기존 Timing QA)", "끄면 V9 자체 잔류만 남는다."),
                ("tailEnd", "잔류 전체 수명 (폭발 후 초)", null),
                ("tailGap", "잔류 점화 간격 (초)", null),
            }),
        };

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            foreach (var (title, rows) in Groups)
            {
                EditorGUILayout.LabelField(title, EditorStyles.boldLabel);
                foreach (var (field, label, tip) in rows)
                {
                    bool off = field == "poseHold" && serializedObject.FindProperty("linkRelease").boolValue
                        || field == "releaseOffset" && !serializedObject.FindProperty("linkRelease").boolValue;
                    using (new EditorGUI.DisabledScope(off))
                        EditorGUILayout.PropertyField(serializedObject.FindProperty(field), new GUIContent(label, tip));
                }
                EditorGUILayout.Space();
            }
            EditorGUILayout.HelpBox("독립 검수 화면 전용이다. 데미지와 체력은 모의 표시이며 실제 전투 규칙은 바뀌지 않는다.", MessageType.Info);
            serializedObject.ApplyModifiedProperties();
        }
    }
}
