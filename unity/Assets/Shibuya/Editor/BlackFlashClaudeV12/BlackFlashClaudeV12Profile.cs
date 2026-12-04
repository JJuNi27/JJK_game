using UnityEditor;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    internal enum V12Candidate { Custom, A, B, C, D, E, Slow150, Slow250, SlowHalf, SlowSame, HoldSync, HoldFree, Final }

    // 큰 파열의 그림 교체 방식. 같은 실루엣을 잠시 붙잡아도 위치·굵기·발광은 계속 움직인다.
    internal enum V12Hold
    {
        [InspectorName("엇갈림")] Stagger,
        [InspectorName("동시")] Sync,
        [InspectorName("연속 (유지 없음)")] Continuous
    }

    // CLAUDE-V12: 적중 즉시 흑섬 + 순간 감속 + 검붉은 주력 응집. 실제 전투는 이 값을 읽지 않는다.
    public sealed class BlackFlashClaudeV12Profile : ScriptableObject
    {
        internal const string Path = "Assets/Shibuya/Editor/BlackFlashClaudeV12/흑섬 CLAUDE-V12 즉시 작렬 QA.asset";

        // 사용자가 비교 영상에서 고른 설정을 묶은 별도 에셋. 비교 후보가 읽는 QA 에셋은 바꾸지 않는다.
        internal const string FinalPath = "Assets/Shibuya/Editor/BlackFlashClaudeV12/흑섬 CLAUDE-V12 최종 프리셋.asset";

        [SerializeField] internal bool slow = true, core = true, network = true;

        [SerializeField, Range(0, .35f)] internal float slowLength = .2f;
        [SerializeField, Range(.05f, 1)] internal float slowFloor = .28f;
        [SerializeField, Range(0, .05f)] internal float slowAttack = .016f;
        [SerializeField, Range(.1f, .9f)] internal float slowRecover = .55f;
        [SerializeField, Range(0, 1)] internal float effectFollow;

        [SerializeField, Range(0, 8)] internal int fragmentCount = 6;
        [SerializeField, Range(.4f, 1.8f)] internal float fragmentLength = 1;
        [SerializeField, Range(.4f, 1.8f)] internal float fragmentWidth = 1;
        [SerializeField, Range(0, .5f)] internal float coreFront = .16f;
        [SerializeField, Range(.1f, .3f)] internal float coreLife = .17f;
        [SerializeField, Range(0, .6f)] internal float emission = .32f;
        [SerializeField] internal V12Hold holdMode = V12Hold.Stagger;
        [SerializeField, Range(.016f, .12f)] internal float drawingTime = .067f;
        [SerializeField, Range(0, 8)] internal int reigniteCount = 5;
        [SerializeField, Range(0, 1)] internal float glare = .5f;

        [SerializeField, Range(0, 10)] internal int lineCount = 7;
        [SerializeField, Range(.4f, 2)] internal float lineWidth = 1;
        [SerializeField, Range(0, .35f)] internal float lineMargin = .2f;
        [SerializeField, Range(.04f, .2f)] internal float networkStart = .09f;
        [SerializeField, Range(.08f, .4f)] internal float networkLife = .24f;
        [SerializeField] internal bool inherit = true;
        [SerializeField] internal bool anchorSpark = true;
        [SerializeField, Range(.1f, .8f)] internal float sparkSize = .36f;
        [SerializeField, Range(.055f, .16f)] internal float sparkGap = .08f;
        [SerializeField, Range(.7f, 1.3f)] internal float sparkEnd = .95f;

        internal static BlackFlashClaudeV12Profile Load() => AssetDatabase.LoadAssetAtPath<BlackFlashClaudeV12Profile>(Path);

        internal static BlackFlashClaudeV12Profile LoadOrCreate()
        {
            var profile = Load();
            if (profile != null) return profile;
            profile = CreateInstance<BlackFlashClaudeV12Profile>();
            AssetDatabase.CreateAsset(profile, Path);
            AssetDatabase.SaveAssetIfDirty(profile);
            return profile;
        }

        // QA 에셋 값을 복사한 뒤 선택된 항목(E 조합, 150ms, VFX 같은 배율, 엇갈림)만 맞춘다. 이미 있으면 그대로 읽는다.
        internal static BlackFlashClaudeV12Profile LoadFinalOrCreate()
        {
            var profile = AssetDatabase.LoadAssetAtPath<BlackFlashClaudeV12Profile>(FinalPath);
            if (profile != null) return profile;
            profile = Instantiate(LoadOrCreate());
            profile.name = System.IO.Path.GetFileNameWithoutExtension(FinalPath);
            profile.slow = profile.core = profile.network = true;
            profile.slowLength = .15f;
            profile.effectFollow = 1;
            profile.holdMode = V12Hold.Stagger;
            AssetDatabase.CreateAsset(profile, FinalPath);
            AssetDatabase.SaveAssetIfDirty(profile);
            return profile;
        }
    }

    [CustomEditor(typeof(BlackFlashClaudeV12Profile)), CanEditMultipleObjects]
    sealed class BlackFlashClaudeV12ProfileInspector : Editor
    {
        static readonly (string title, (string field, string label, string tip)[] rows)[] Groups =
        {
            ("설정 에셋·최종 프리셋에서 켤 요소 (고정 후보는 이 세 칸을 무시)", new[]
            {
                ("slow", "순간 감속", "캐릭터 자세만 느려진다. 전역 Time.timeScale은 바꾸지 않는다."),
                ("core", "중심 교차 파열·방출", "검은 구 없이 깊이가 다른 중형 파열의 교차로 중심 밀도를 만든다."),
                ("network", "후행 균열망·타격점 미세 주력", null),
            }),
            ("순간 감속 (적중과 동시에 시작)", new[]
            {
                ("slowLength", "감속 구간 길이 (초)", "적중부터 정상 속도로 돌아올 때까지. 0이면 감속 없음."),
                ("slowFloor", "가장 느릴 때 자세 속도", "0보다 커야 한다. 완전 정지는 쓰지 않는다."),
                ("slowAttack", "느려지는 데 걸리는 시간 (초)", null),
                ("slowRecover", "복귀 곡선이 차지하는 비율", "구간 끝부분에서 이 비율만큼 부드럽게 정상 속도로 돌아온다."),
                ("effectFollow", "VFX가 감속을 따르는 정도", "0이면 VFX는 실제 시간, 1이면 캐릭터와 같은 배율로 느려진다."),
            }),
            ("중심 교차 파열·방출", new[]
            {
                ("fragmentCount", "교차 중형 파열 수", "타격점을 스치거나 가로지르는 찢긴 붓 조각"),
                ("fragmentLength", "파열 길이 (배율)", null),
                ("fragmentWidth", "파열 굵기 (배율)", null),
                ("coreFront", "공격자 쪽으로 내놓는 거리 (m)", "피격자 앞면 바깥에 중심을 둔다. 카메라 방향 당김은 쓰지 않는다."),
                ("coreLife", "중심 파열 수명 (초)", "끝으로 갈수록 제자리에서 가늘어진다."),
                ("emission", "타격 방향 방출 거리 (m)", null),
                ("holdMode", "그림 교체 방식", "엇갈림: 조각마다 교체 시점이 다르다 · 동시: 한꺼번에 교체 · 연속: 붙잡지 않는다"),
                ("drawingTime", "한 실루엣 유지 시간 (초)", "윤곽 일부·위치·발광은 이 동안에도 움직인다."),
                ("reigniteCount", "외곽 독립 재점화 수", null),
                ("glare", "중심 흰 압력광 배율", "V9 타격 뒤편 압력광이 중심의 검붉은 밀도를 덮지 않게 줄인다. 1이면 V9 그대로."),
            }),
            ("후행 균열망 (피격자를 따라감)과 타격점 미세 주력 (제자리)", new[]
            {
                ("lineCount", "균열선 수", null),
                ("lineWidth", "균열선 굵기 (배율)", null),
                ("lineMargin", "몸에서 띄우는 거리 (m)", "피부 위 낙서처럼 붙지 않도록 몸 둘레 공간에 둔다."),
                ("networkStart", "등장 (적중 후 초)", "큰 파열이 가늘어지는 동안 짧게 겹친다."),
                ("networkLife", "유지 (초)", null),
                ("inherit", "직전 파열 방향 이어받기", "첫 그림의 일부 선이 중심 파열 방향을 따른다."),
                ("anchorSpark", "타격점 미세 주력 (V10)", "피격자가 밀려나도 타격 지점에 남는다."),
                ("sparkSize", "미세 주력 크기", null),
                ("sparkGap", "미세 주력 점화 간격 (초)", null),
                ("sparkEnd", "미세 주력 끝 (적중 후 초)", null),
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
            EditorGUILayout.HelpBox("독립 검수 화면 전용이다. 실제 판정·피해·패링·입력 시간은 바뀌지 않는다. 표시 감속을 실전에 붙일 때 판정과 화면 위치가 어긋날 수 있어 별도 검토가 필요하다.", MessageType.Info);
            serializedObject.ApplyModifiedProperties();
        }
    }
}
