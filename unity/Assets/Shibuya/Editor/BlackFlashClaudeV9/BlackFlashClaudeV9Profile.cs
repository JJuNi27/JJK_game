using UnityEditor;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    // CLAUDE-V9: V8의 먹물 파열 위에 파열 밀도, 색 분리, 파열과 이어진 풍압을 단계적으로 더한 독립 검수 후보.
    // 개선 단계를 모두 끄면 CLAUDE-V8과 같은 값·같은 경로로 그린다.
    public sealed class BlackFlashClaudeV9Profile : ScriptableObject
    {
        internal const string Path = "Assets/Shibuya/Editor/BlackFlashClaudeV9/흑섬 CLAUDE-V9 QA.asset";

        // ── 개선 단계 (모두 끄면 CLAUDE-V8) ──
        [SerializeField] internal bool featDensity = true, featColor = true, featAir = true;

        // ── 파열 밀도·형태 ──
        [SerializeField, Range(0, 28)] internal int mediumCount = 16;
        [SerializeField, Range(.3f, 2f)] internal float mediumLength = 1;
        [SerializeField, Range(.3f, 2f)] internal float mediumWidth = 1;
        [SerializeField, Range(.5f, 2f)] internal float mediumLife = 1;
        [SerializeField, Range(0, 1f)] internal float bridgeRatio = .18f;
        [SerializeField, Range(0, 32)] internal int crackleCount = 28;
        [SerializeField, Range(.5f, 2f)] internal float crackleSpeed = 1.25f;

        // ── 검붉은 색·화면 ──
        [SerializeField, ColorUsage(false, true)] internal Color worldDark = new Color(.018f, .001f, .003f);
        [SerializeField, ColorUsage(false, true)] internal Color worldLight = new Color(.28f, .006f, .009f);
        [SerializeField, Range(.5f, 5f)] internal float worldContrast = 4f;
        [SerializeField, ColorUsage(false, true)] internal Color paintColor = new Color(1.02f, .008f, .02f);
        [SerializeField, Range(0, 1f)] internal float paintStrength = .85f;
        [SerializeField, Range(.5f, 5f)] internal float paintWidth = 2.4f;

        // ── 풍압·속도선·파편 반응 (같은 타격 데이터) ──
        [SerializeField, ColorUsage(false, true)] internal Color flowColor = new Color(1.1f, .98f, .93f);
        [SerializeField, Range(0, 2f)] internal float flowStrength = 1;
        [SerializeField, Min(0)] internal float flowStart = .046f;
        [SerializeField, Range(1, 8f)] internal float flowReach = 6.2f;
        [SerializeField, Range(.03f, .4f)] internal float flowTau = .12f;
        [SerializeField, Range(0, 2f)] internal float flowForward = .6f;
        [SerializeField, Range(0, 2f)] internal float glareStrength = 1;
        [SerializeField, Range(0, 2f)] internal float lineStrength = .5f;
        [SerializeField, Range(0, 4f)] internal float flowPush = 2f;
        [SerializeField, Range(0, 1f)] internal float flowClear = .35f;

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

        internal static BlackFlashClaudeV9Profile Load() =>
            AssetDatabase.LoadAssetAtPath<BlackFlashClaudeV9Profile>(Path);

        [MenuItem("Assets/Create/JJK Game/흑섬 CLAUDE-V9 검수 설정")]
        static void CreateProfile() => ProjectWindowUtil.CreateAsset(CreateInstance<BlackFlashClaudeV9Profile>(), "흑섬 CLAUDE-V9 QA.asset");
    }

    [CustomEditor(typeof(BlackFlashClaudeV9Profile)), CanEditMultipleObjects]
    sealed class BlackFlashClaudeV9ProfileInspector : Editor
    {
        internal static readonly (string Field, string Label, string Tip)[][] Groups =
        {
            new (string, string, string)[]
            {
                ("featDensity", "파열 밀도 (중형 파열·이음 균열·빠른 파지직)", "끄면 CLAUDE-V8의 큰 획과 짧은 파열만 남습니다."),
                ("featColor", "검붉은 색 분리 (어두운 배경·칠해지는 적색 띠)", "끄면 CLAUDE-V8의 적색 세계와 더하기 후광으로 돌아갑니다."),
                ("featAir", "파열과 이어진 풍압·파편 반응", "끄면 CLAUDE-V8의 속도선·풍압 호·해제 섬광으로 돌아갑니다."),
            },
            new (string, string, string)[]
            {
                ("mediumCount", "중형 파열 수", "큰 획 사이를 채우는 쐐기·휜 붓·이음 균열의 자리 수."),
                ("mediumLength", "중형 파열 길이 배율", null), ("mediumWidth", "중형 파열 굵기 배율", null),
                ("mediumLife", "중형 파열 수명 배율", "작을수록 빠르게 바뀝니다."),
                ("bridgeRatio", "이음 균열 비율", "큰 획과 큰 획 사이를 잇는 가는 균열로 바꾸는 비율."),
                ("crackleCount", "짧은 파지직 수", null), ("crackleSpeed", "짧은 파지직 변화 속도", "높을수록 빨리 점화·소멸합니다."),
            },
            new (string, string, string)[]
            {
                ("worldDark", "적색 세계 어두운 색 (HDR)", null), ("worldLight", "적색 세계 밝은 색 (HDR)", "외곽 적색보다 어둡게 두어야 검붉은 획이 분리됩니다."),
                ("worldContrast", "적색 세계 대비", null),
                ("paintColor", "획을 감싸는 적색 띠 색 (HDR)", "빛을 더하지 않고 덮어 칠하므로 흰 풍압 위에서도 빨강이 남습니다."),
                ("paintStrength", "적색 띠 농도", null), ("paintWidth", "적색 띠 번짐 폭", null),
            },
            new (string, string, string)[]
            {
                ("flowColor", "풍압 색 (HDR)", null), ("flowStrength", "풍압 세기", null),
                ("flowStart", "풍압 시작 (초)", "파열이 겹치는 정점 안에서 시작해야 같은 타격으로 읽힙니다."),
                ("flowReach", "풍압 도달 거리 (m)", null), ("flowTau", "풍압 감속 시간 (초)", "클수록 늦게까지 밀려 나갑니다."),
                ("flowForward", "타격 방향 쏠림", null), ("glareStrength", "타격 뒤편 압력광 세기", null),
                ("lineStrength", "속도선 존재감", "풍압 안의 가는 결. 0이면 풍압만 남습니다."),
                ("flowPush", "파편이 풍압에 밀리는 거리 (m)", "풍압 앞면이 닿은 순간부터 방울·잔류·짧은 파열이 밀립니다."),
                ("flowClear", "풍압이 적색 세계를 밀어내는 정도", null),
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
                ("screen", "화면 임팩트 세기 (흑백 반전, L0)", null),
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

        static readonly string[] Titles = { "개선 단계", "파열 밀도·형태", "검붉은 색·화면", "풍압·속도선·파편 반응", "고급 · 본체 (V8 값)", "고급 · 화면 임팩트 (V8 값)", "고급 · V8 풍압 (풍압 단계를 끌 때 사용)", "고급 · 먹물 방울·덩어리·잔류 (V8 값)" };
        const int Core = 4;
        static bool advanced;

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            EditorGUILayout.HelpBox("개선 단계를 모두 끄면 CLAUDE-V8과 같은 화면이 됩니다. 자주 만질 값은 위 네 묶음이며, 아래 고급 값은 V8에서 이어받은 기반입니다.", MessageType.Info);
            for (int g = 0; g < Groups.Length; g++)
            {
                if (g == Core) advanced = EditorGUILayout.Foldout(advanced, "고급 (V8 기반 값)", true);
                if (g >= Core && !advanced) break;
                EditorGUILayout.Space();
                EditorGUILayout.LabelField(Titles[g], EditorStyles.boldLabel);
                foreach (var (field, label, tip) in Groups[g])
                    EditorGUILayout.PropertyField(serializedObject.FindProperty(field), new GUIContent(label, tip), true);
            }
            serializedObject.ApplyModifiedProperties();
        }
    }
}
