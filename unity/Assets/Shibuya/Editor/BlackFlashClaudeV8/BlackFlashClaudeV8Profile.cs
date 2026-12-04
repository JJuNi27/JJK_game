using UnityEditor;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    // CLAUDE-V8: CODEX-V7의 먹물 파열을 본체로 두고, 화면·풍압·먹물 방울·잔류를 단계적으로 더한 독립 검수 후보.
    // 개선 단계를 모두 끄면 CODEX-V7과 같은 값·같은 경로로 그린다.
    public sealed class BlackFlashClaudeV8Profile : ScriptableObject
    {
        internal const string Path = "Assets/Shibuya/Editor/BlackFlashClaudeV8/흑섬 CLAUDE-V8 QA.asset";

        // ── 개선 단계 ──
        [SerializeField] internal bool featScreen = true, featPressure = true, featSpatter = true;

        // ── 본체 (CODEX-V7 값) ──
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

        // ── 본체 크기 (먹물 방울 단계에서 적용) ──
        [SerializeField, Range(.5f, 2f)] internal float bodyScale = 1.22f;
        [SerializeField, Range(.5f, 2f)] internal float bodyReach = 1.12f;
        [SerializeField, Range(.5f, 2f)] internal float residueLife = 1.3f;

        // ── 화면 임팩트·적색 세계 ──
        [SerializeField, Range(0, 1.2f)] internal float redWorld = .9f;
        [SerializeField, Range(.1f, 2f)] internal float redRadius = .85f;
        [SerializeField, Range(0, 1f)] internal float redEdge = .95f;
        [SerializeField, Range(.5f, 5f)] internal float redContrast = 3f;
        [SerializeField, Min(0)] internal float redStart = .036f, redPeak = .062f, redHold = .19f, redEnd = .3f;
        [SerializeField, Range(0, .5f)] internal float radialBlur = .17f;
        [SerializeField, Range(0, 3f)] internal float impactContact = 1.6f;
        [SerializeField, Range(.05f, 1.5f)] internal float contactSize = .5f;
        [SerializeField, Range(0, 12)] internal int contactSpikes = 0;
        [SerializeField, Range(.08f, .3f)] internal float contactLife = .16f;
        [SerializeField, Range(0, 2f)] internal float fieldStrength = .55f;
        [SerializeField, Range(.5f, 6f)] internal float fieldRadius = 2.7f;
        [SerializeField, Range(0, 1f)] internal float fieldStreaks = .35f;
        [SerializeField, Range(0, 2f)] internal float glowWide = .55f;
        [SerializeField, Range(0, 1f)] internal float cameraPunch = .07f;

        // ── 풍압·속도선·공간 왜곡 ──
        [SerializeField, Range(0, 2f)] internal float airStrength = 1.3f;
        [SerializeField, Range(.5f, 2.5f)] internal float airSize = 1.25f;
        [SerializeField, Range(0, 2f)] internal float arcStrength = 1.1f;
        [SerializeField, Range(0, 6)] internal int arcCount = 4;
        [SerializeField, Range(.5f, 3f)] internal float arcReach = 1f;
        [SerializeField, ColorUsage(false, true)] internal Color arcColor = new Color(1.45f, 1.36f, 1.4f);
        [SerializeField, Range(0, 1.5f)] internal float streakStrength = .25f;
        [SerializeField, Range(8, 80)] internal float streakCount = 72;
        [SerializeField, Range(1, 14f)] internal float streakReach = 7f;
        [SerializeField, Range(0, 3f)] internal float streakBias = 1.1f;
        [SerializeField, Min(0)] internal float streakStart = .045f, streakEnd = .2f;
        [SerializeField, ColorUsage(false, true)] internal Color streakColor = new Color(1.3f, 1.22f, 1.26f);
        [SerializeField, Range(0, 2f)] internal float blastStrength = .3f;
        [SerializeField, Range(.5f, 5f)] internal float blastRadius = 3.2f;
        [SerializeField, Range(.1f, 2f)] internal float blastWidth = .4f;
        [SerializeField, Min(0)] internal float blastStart = .18f, blastEnd = .3f;
        [SerializeField, Range(0, .15f)] internal float shock = .055f;
        [SerializeField, Range(1, 12f)] internal float shockReach = 7f;

        // ── 먹물 방울·덩어리·잔류 ──
        [SerializeField, Range(0, 120)] internal int dropCount = 64;
        [SerializeField, Min(0)] internal float dropSpawnStart = .055f, dropSpawnEnd = .21f;
        [SerializeField, Min(.02f)] internal float dropLifeMin = .26f, dropLifeMax = .62f;
        [SerializeField, Min(0)] internal float dropSpeedMin = 2.5f, dropSpeedMax = 9f;
        [SerializeField, Min(.005f)] internal float dropSizeMin = .045f, dropSizeMax = .2f;
        [SerializeField, Range(0, 12f)] internal float dropDrag = 4.2f;
        [SerializeField, Range(0, 12f)] internal float dropGravity = 3.2f;
        [SerializeField, Range(0, 1f)] internal float dropStretch = .55f;
        [SerializeField, Range(0, 12)] internal int massCount = 6;
        [SerializeField, Min(0)] internal float massStart = .05f, massEnd = .5f;
        [SerializeField, Min(.05f)] internal float massSizeStart = .6f, massSizeEnd = 2.2f;
        [SerializeField, Range(0, 1f)] internal float massOpacity = .9f;
        [SerializeField, Range(0, 1f)] internal float massOcclude = .85f;

        internal float Duration => Mathf.Max(1, .86f * timing);

        internal static BlackFlashClaudeV8Profile Load() =>
            AssetDatabase.LoadAssetAtPath<BlackFlashClaudeV8Profile>(Path);

        [MenuItem("Assets/Create/JJK Game/흑섬 CLAUDE-V8 검수 설정")]
        static void CreateProfile() => ProjectWindowUtil.CreateAsset(CreateInstance<BlackFlashClaudeV8Profile>(), "흑섬 CLAUDE-V8 QA.asset");
    }

    [CustomEditor(typeof(BlackFlashClaudeV8Profile)), CanEditMultipleObjects]
    sealed class BlackFlashClaudeV8ProfileInspector : Editor
    {
        internal static readonly (string Field, string Label, string Tip)[][] Groups =
        {
            new (string, string, string)[]
            {
                ("featScreen", "화면 임팩트·적색 세계 강화", "끄면 CODEX-V7의 국소 적색과 작은 접촉광으로 돌아갑니다."),
                ("featPressure", "풍압·속도선·공간 왜곡 강화", "끄면 CODEX-V7의 약한 풍압으로 돌아갑니다."),
                ("featSpatter", "먹물 방울·먹물 덩어리·잔류 + 본체 크기", "끄면 CODEX-V7의 본체 크기와 잔흔으로 돌아갑니다."),
            },
            new (string, string, string)[]
            {
                ("seed", "형상 시드", null), ("scale", "전체 크기 배율", null), ("strike", "월드 타격 방향", null),
                ("radius", "중심 파열 분포 반경 (m)", null), ("sweep", "큰 획 도달 거리 배율", null),
                ("width", "검은 획 폭 배율", null), ("localCount", "짧은 파열의 발생 밀도", null),
                ("timing", "연출 시간 배율", "1보다 크면 각 단계가 더 오래 유지됩니다."),
                ("ink", "검은 먹물 색", null), ("rim", "붉은 외곽선 색 (HDR)", null),
                ("rimWidth", "붉은 외곽선 폭 (높이 480 기준 px)", null), ("halo", "붉은 후광 색 (HDR)", null),
                ("haloStrength", "붉은 후광 세기", null), ("wake", "먹물 잔흔 세기", null),
                ("whiteCore", "흰 심 방전 기본 사용", "일반 흑섬 기본값은 끔. 흰 접촉광·흰 풍압과는 별개입니다."),
                ("whiteStrength", "흰 심 방전 밝기", null),
                ("bodyScale", "본체 크기 배율 (V8)", "먹물 방울 단계에서 적용. 게임 카메라 거리에서 본체가 작게 읽히지 않도록 키웁니다."),
                ("bodyReach", "큰 획 도달 거리 추가 배율 (V8)", null),
                ("residueLife", "잔흔·국소 방전 수명 배율 (V8)", null),
            },
            new (string, string, string)[]
            {
                ("screen", "화면 임팩트 세기 (흑백 반전, L0)", null), ("contact", "흰 접촉광 세기 (CODEX-V7)", null),
                ("redWorld", "적색 세계 세기", "타격 직후 화면 전체가 검붉게 바뀌는 정도."),
                ("redRadius", "적색 집중 반경 (화면 높이)", null),
                ("redEdge", "화면 가장자리 적색 비율", "CODEX-V7은 0.06이라 화면 끝이 거의 물들지 않았습니다."),
                ("redContrast", "적색 세계 밝기·대비", "높을수록 배경이 밝은 빨강, 낮을수록 검붉게."),
                ("redStart", "적색 시작 (초)", null), ("redPeak", "적색 최대 도달 (초)", null), ("redHold", "적색 유지 끝 (초)", null), ("redEnd", "적색 종료 (초)", null),
                ("radialBlur", "방사 블러 세기", null),
                ("impactContact", "흰 접촉광 세기 (V8)", null), ("contactSize", "흰 접촉광 크기 (m)", null),
                ("contactSpikes", "흰 접촉광 가시 수", null), ("contactLife", "흰 접촉광 수명 (초)", null),
                ("fieldStrength", "붉은 에너지장 세기", null), ("fieldRadius", "붉은 에너지장 반경 (m)", null),
                ("fieldStreaks", "붉은 에너지장 결", null), ("glowWide", "넓은 붉은 후광 세기", null),
                ("cameraPunch", "카메라 줌 펀치", null),
            },
            new (string, string, string)[]
            {
                ("pressure", "풍압과 공간 왜곡 세기 (CODEX-V7)", null),
                ("airStrength", "흰 압력층 세기 (P-CT)", "시부야 무대에서는 사용하지 않습니다."),
                ("airSize", "흰 압력층 크기 (P-CT)", null),
                ("arcStrength", "풍압 호 세기", null), ("arcCount", "풍압 호 수", null),
                ("arcReach", "풍압 호 도달 거리 배율", null), ("arcColor", "풍압 호 색 (HDR)", null),
                ("streakStrength", "속도선 세기", null), ("streakCount", "속도선 수", null),
                ("streakReach", "속도선 도달 거리 (m)", null), ("streakBias", "타격 방향 쏠림", null),
                ("streakStart", "속도선 시작 (초)", null), ("streakEnd", "속도선 종료 (초)", null), ("streakColor", "속도선 색 (HDR)", null),
                ("blastStrength", "적색 해제 섬광 세기", "적색이 빠지는 순간 타격점에서 퍼지는 넓은 흰 풍압 섬광."),
                ("blastRadius", "해제 섬광 최대 반경 (m)", null), ("blastWidth", "해제 섬광 두께 (m)", null),
                ("blastStart", "해제 섬광 시작 (초)", null), ("blastEnd", "해제 섬광 종료 (초)", null),
                ("shock", "충격파 굴절 세기", null), ("shockReach", "충격파 도달 반경 (m)", null),
            },
            new (string, string, string)[]
            {
                ("dropCount", "먹물 방울 수", null), ("dropSpawnStart", "먹물 방울 발생 시작 (초)", null), ("dropSpawnEnd", "먹물 방울 발생 끝 (초)", null),
                ("dropLifeMin", "먹물 방울 최소 수명 (초)", null), ("dropLifeMax", "먹물 방울 최대 수명 (초)", null), ("dropSpeedMin", "먹물 방울 최소 초속 (m/s)", null), ("dropSpeedMax", "먹물 방울 최대 초속 (m/s)", null),
                ("dropSizeMin", "먹물 방울 최소 크기 (m)", null), ("dropSizeMax", "먹물 방울 최대 크기 (m)", null), ("dropDrag", "먹물 방울 감속", null),
                ("dropGravity", "먹물 방울 중력", null), ("dropStretch", "빠를 때 늘어나는 정도", null),
                ("massCount", "중심 먹물 덩어리 수", null), ("massStart", "먹물 덩어리 시작 (초)", null), ("massEnd", "먹물 덩어리 끝 (초)", null),
                ("massSizeStart", "먹물 덩어리 시작 크기 (m)", null), ("massSizeEnd", "먹물 덩어리 최대 크기 (m)", null), ("massOpacity", "먹물 덩어리 불투명도", null),
                ("massOcclude", "먹물 덩어리가 붉은 후광을 가리는 정도", null),
            },
        };

        static readonly string[] Titles = { "개선 단계", "검붉은 파열 본체", "화면 임팩트·적색 세계", "풍압·속도선·공간 왜곡", "먹물 방울·덩어리·잔류" };

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            EditorGUILayout.HelpBox("개선 단계를 모두 끄면 CODEX-V7과 같은 화면이 됩니다. 각 묶음의 값은 해당 단계가 켜졌을 때만 쓰입니다.", MessageType.Info);
            for (int g = 0; g < Groups.Length; g++)
            {
                EditorGUILayout.Space();
                EditorGUILayout.LabelField(Titles[g], EditorStyles.boldLabel);
                foreach (var (field, label, tip) in Groups[g])
                    EditorGUILayout.PropertyField(serializedObject.FindProperty(field), new GUIContent(label, tip), true);
            }
            serializedObject.ApplyModifiedProperties();
        }
    }
}
