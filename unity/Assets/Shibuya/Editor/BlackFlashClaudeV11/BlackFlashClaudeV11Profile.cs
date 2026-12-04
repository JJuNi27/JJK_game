using UnityEditor;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    internal enum V11Candidate { Custom, Base, Fill, Hold, Fewer, Mix }

    // CLAUDE-V11: "속이 빈 느낌"의 원인을 하나씩 나눠 보는 검수값. 실제 전투는 이 값을 읽지 않는다.
    public sealed class BlackFlashClaudeV11Profile : ScriptableObject
    {
        internal const string Path = "Assets/Shibuya/Editor/BlackFlashClaudeV11/흑섬 CLAUDE-V11 속 채움 QA.asset";

        [SerializeField] internal bool fill = true, hold = true, fewer = true;

        [SerializeField, Range(0, 1)] internal float delay = .3f;
        [SerializeField] internal bool foreshadow = true;
        [SerializeField, Range(0, .8f)] internal float foreshadowStart = .15f;
        [SerializeField, Range(0, .2f)] internal float foreshadowQuiet = .05f;
        [SerializeField, Range(.1f, 1)] internal float foreshadowSize = .3f;
        [SerializeField, Range(.055f, .16f)] internal float foreshadowGap = .08f;

        [SerializeField, Range(0, 12)] internal int strokeCount = 8;
        [SerializeField, Range(.3f, 2)] internal float strokeLength = 1;
        [SerializeField, Range(.3f, 2)] internal float strokeWidth = .72f;
        [SerializeField, Range(0, 12)] internal int lumpCount = 7;
        [SerializeField, Range(.2f, 2)] internal float lumpSize = .7f;
        [SerializeField, Range(0, 1.2f)] internal float fillForward = .5f;
        [SerializeField, Range(0, .15f)] internal float fillStart = .03f;
        [SerializeField, Range(.1f, .6f)] internal float fillEnd = .43f;
        [SerializeField, Range(.016f, .12f)] internal float drawingTime = .067f;

        [SerializeField, Range(0, .3f)] internal float holdAt = .1f;
        [SerializeField, Range(0, .3f)] internal float holdLength = .1f;
        [SerializeField, Range(0, 1)] internal float holdCreep = .08f;

        [SerializeField, Range(0, 32)] internal int crackleCount = 10;
        [SerializeField, Range(0, 120)] internal int dropCount = 24;

        internal static BlackFlashClaudeV11Profile Load() => AssetDatabase.LoadAssetAtPath<BlackFlashClaudeV11Profile>(Path);

        internal static BlackFlashClaudeV11Profile LoadOrCreate()
        {
            var profile = Load();
            if (profile != null) return profile;
            profile = CreateInstance<BlackFlashClaudeV11Profile>();
            AssetDatabase.CreateAsset(profile, Path);
            AssetDatabase.SaveAssetIfDirty(profile);
            return profile;
        }
    }

    [CustomEditor(typeof(BlackFlashClaudeV11Profile)), CanEditMultipleObjects]
    sealed class BlackFlashClaudeV11ProfileInspector : Editor
    {
        static readonly (string title, (string field, string label, string tip)[] rows)[] Groups =
        {
            ("설정 에셋 후보에서 켤 원인 (고정 후보는 이 세 칸을 무시)", new[]
            {
                ("fill", "중심 채움", "타격점을 관통하는 검은 획과 중심 덩어리"),
                ("hold", "정점 표시 정지", "화면 표시만 멈춘다. 판정·소리·데미지 시각은 그대로다."),
                ("fewer", "작은 조각 줄이기", null),
            }),
            ("적중에서 폭발까지", new[]
            {
                ("delay", "폭발 지연 시간 (초)", "사용자 기준 기본값 0.3초"),
                ("foreshadow", "정적 중 미세 주력", null),
                ("foreshadowStart", "미세 주력 시작 시점 (지연 시간 대비 비율)", null),
                ("foreshadowQuiet", "폭발 직전 완전 정적 (초)", null),
                ("foreshadowSize", "미세 주력 크기", null),
                ("foreshadowGap", "미세 주력 점화 간격 (초)", null),
            }),
            ("중심 채움", new[]
            {
                ("strokeCount", "관통 획 수", "타격점에서 모여 바깥으로 넓어지는 찢긴 붓획"),
                ("strokeLength", "관통 획 길이 (배율)", null),
                ("strokeWidth", "관통 획 굵기 (배율)", null),
                ("lumpCount", "중심 덩어리 수", null),
                ("lumpSize", "중심 덩어리 크기 (배율)", null),
                ("fillForward", "카메라 쪽으로 당김 (m)", "맞은 몸이 중심 덩어리를 가리지 않게 한다."),
                ("fillStart", "시작 (폭발 후 초)", null),
                ("fillEnd", "끝 (폭발 후 초)", null),
                ("drawingTime", "한 그림을 유지하는 시간 (초)", "레퍼런스는 같은 실루엣을 약 0.067초씩 붙잡는다."),
            }),
            ("정점 표시 정지", new[]
            {
                ("holdAt", "멈추는 시점 (폭발 후 초)", null),
                ("holdLength", "멈추는 시간 (초)", null),
                ("holdCreep", "멈춘 동안의 진행 속도", "0이면 완전히 정지"),
            }),
            ("작은 조각 (V9 기본: 파지직 28, 방울 64)", new[]
            {
                ("crackleCount", "파지직 수", "작게 튀는 검은 조각과 붉은 방전"),
                ("dropCount", "먹물 방울 수", null),
            }),
        };

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            foreach (var (title, rows) in Groups)
            {
                EditorGUILayout.LabelField(title, EditorStyles.boldLabel);
                foreach (var (field, label, tip) in rows)
                    EditorGUILayout.PropertyField(serializedObject.FindProperty(field), new GUIContent(label, tip));
                EditorGUILayout.Space();
            }
            EditorGUILayout.HelpBox("독립 검수 화면 전용이다. V9 외형 설정은 복제본에서만 바꾸며 원본과 실제 전투는 그대로다.", MessageType.Info);
            serializedObject.ApplyModifiedProperties();
        }
    }
}
