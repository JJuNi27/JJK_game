using UnityEditor;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    public sealed class BlackFlashCodexV7Profile : ScriptableObject
    {
        internal const string Path = "Assets/Shibuya/Editor/BlackFlashCodexV7/흑섬 CODEX-V7 QA.asset";

        [SerializeField, Min(0)] internal int seed = 147;
        [SerializeField, Range(.25f, 3f)] internal float scale = 1;
        [SerializeField] internal Vector3 strike = Vector3.right;
        [SerializeField, Range(.7f, 4f)] internal float radius = 2.45f;
        [SerializeField, Range(.3f, 2f)] internal float sweep = 1.12f;
        [SerializeField, Range(.25f, 2f)] internal float width = 1.12f;
        [SerializeField, Range(0, 32)] internal int localCount = 21;
        [SerializeField, Range(.45f, 2f)] internal float timing = 1;
        [SerializeField, ColorUsage(false)] internal Color ink = new Color(.023f, .006f, .014f);
        [SerializeField, ColorUsage(false, true)] internal Color rim = new Color(.79f, .004f, .024f);
        [SerializeField, Range(.5f, 4f)] internal float rimWidth = 2.25f;
        [SerializeField, ColorUsage(false, true)] internal Color halo = new Color(1.15f, .008f, .043f);
        [SerializeField, Range(0, 2f)] internal float haloStrength = .67f;
        [SerializeField, Range(0, 2f)] internal float contact = .9f;
        [SerializeField, Range(0, 2f)] internal float pressure = .48f;
        [SerializeField, Range(0, 1f)] internal float screen = .72f;
        [SerializeField, Range(0, 1f)] internal float wake = .61f;
        [SerializeField] internal bool whiteCore;
        [SerializeField, Range(0, 2f)] internal float whiteStrength = 1.05f;

        internal float Duration => Mathf.Max(1, .86f * timing);

        internal static BlackFlashCodexV7Profile Load() =>
            AssetDatabase.LoadAssetAtPath<BlackFlashCodexV7Profile>(Path);

        [MenuItem("Assets/Create/JJK Game/흑섬 CODEX-V7 검수 설정")]
        static void CreateProfile() => ProjectWindowUtil.CreateAsset(CreateInstance<BlackFlashCodexV7Profile>(), "흑섬 CODEX-V7 QA.asset");
    }

    [CustomEditor(typeof(BlackFlashCodexV7Profile)), CanEditMultipleObjects]
    sealed class BlackFlashCodexV7ProfileInspector : Editor
    {
        void Draw(string field, string label, string tip = null) =>
            EditorGUILayout.PropertyField(serializedObject.FindProperty(field), new GUIContent(label, tip));

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            EditorGUILayout.LabelField("파열 형상과 시간", EditorStyles.boldLabel);
            Draw("seed", "형상 시드");
            Draw("scale", "전체 크기 배율");
            Draw("strike", "월드 타격 방향");
            Draw("radius", "중심 파열 분포 반경 (m)");
            Draw("sweep", "큰 획 도달 거리 배율");
            Draw("width", "검은 획 폭 배율");
            Draw("localCount", "짧은 파열의 발생 밀도");
            Draw("timing", "연출 시간 배율", "1보다 크면 각 단계가 더 오래 유지됩니다.");
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("색과 합성", EditorStyles.boldLabel);
            Draw("ink", "검은 먹물 색");
            Draw("rim", "붉은 외곽선 색 (HDR)");
            Draw("rimWidth", "붉은 외곽선 폭 (높이 480 기준 px)");
            Draw("halo", "붉은 후광 색 (HDR)");
            Draw("haloStrength", "붉은 후광 세기");
            Draw("contact", "흰 접촉광 세기");
            Draw("pressure", "풍압과 공간 왜곡 세기");
            Draw("screen", "화면 임팩트 세기 (L0)");
            Draw("wake", "먹물 잔흔 세기");
            Draw("whiteCore", "흰 심 방전 기본 사용");
            Draw("whiteStrength", "흰 심 방전 밝기");
            serializedObject.ApplyModifiedProperties();
        }
    }
}
