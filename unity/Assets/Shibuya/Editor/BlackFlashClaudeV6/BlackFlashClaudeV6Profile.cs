using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    // CLAUDE-V6 FULL COMPOSITE. 독립 Editor QA 후보 설정. 실제 전투 REV1과 기존 후보 설정을 바꾸지 않는다.

    [Serializable]
    public sealed class ClaudeV6Beat
    {
        public float start, lifetime = .2f, strength = 1, size = 1;
        public float End => start + lifetime;
        public float Phase(float age) => lifetime <= 0 ? 1 : Mathf.Clamp01((age - start) / lifetime);
        public bool Active(float age) => age >= start && age <= End;
        public ClaudeV6Beat() { }
        public ClaudeV6Beat(float s, float l, float k = 1, float z = 1) { start = s; lifetime = l; strength = k; size = z; }
    }

    public enum ClaudeV6ImpactFrame
    {
        [InspectorName("잉크 반전 (흰 종이 위 검은 파열)")] InkNegative,
        [InspectorName("백지 섬광 (거의 흰 화면)")] WhiteFlash,
        [InspectorName("흑백 임팩트")] Monochrome,
    }

    [Serializable]
    public sealed class ClaudeV6StrokeWave
    {
        public string label = "주 파열";
        public bool enabled = true, peak = true;
        public int seed = 1;
        public float ignite, holdUntil = .16f, eraseEnd = .26f;
        public int dominant = 2, secondary = 4;
        public float lengthMin = 6, lengthMax = 8.5f, secondaryScale = .55f;
        public float widthMax = .5f, bodyPosition = .3f, shortSideRatio = .45f, passOffset = .12f;
        public int kinks = 3, barbs = 3;
        public float kinkAmount = .07f, jitter = .3f;
        public float dominantSeparation = 75;
        public Vector3 center;
    }

    // V5 방향 다발: 슬롯마다 개체가 이어지며, 개체는 기준점·방향을 유지한 채 윤곽만 다시 그려진다
    [Serializable]
    public sealed class ClaudeV6Family
    {
        public string label = "다발";
        public bool enabled = true;
        public float azimuth, elevation = 30, parallelSpread = 8;
        public int slots = 3;
        public float lengthMin = 6, lengthMax = 10, widthMin = .3f, widthMax = .6f;
        public float lateralSpread = 1.2f, depthSpread = .8f;
        public Vector3 offset;
        public float startDelay;
        public float curveChance = .2f, broadChance, chipChance;
        public float accent = 1;
        public float thinScale = .45f;   // V6 가는 파열: V5 폭 대비 배율
    }

    public sealed class BlackFlashClaudeV6Profile : ScriptableObject
    {
        public const string Folder = "Assets/Shibuya/Editor/BlackFlashClaudeV6/";
        public const string AssetPath = Folder + "Black Flash CLAUDE-V6 QA.asset";

        // 개선 단계: 끄면 해당 항목이 V2 방식으로 동작한다 (단계별 비교용)
        public bool featDeepBlack = true, featThin = true, featInk = true, featRedraw = true, featPressure = true, featRedHold = true, featPeakDensity = true, featSwaps = true, featWeb = true, featRadial = true, featCamera = true;

        public Shader maskShader, emitShader, compositeShader;

        // 전체
        public float size = 1, timeScale = 1, poseStep = 1f / 30;
        public int seed = 2911;
        public Vector3 strikeDirection = Vector3.right;
        public float playback = 1;

        // L0 화면
        public ClaudeV6Beat l0 = new ClaudeV6Beat(0, .3f);
        public ClaudeV6ImpactFrame impactFrame = ClaudeV6ImpactFrame.InkNegative;
        public float negativeEnd = .067f, negativeStrength = 1;
        public float pinchEnd = .03f, pinchStrength = .05f;
        public float gradeStart = .045f, gradeHoldEnd = .25f, gradeEnd = .42f, gradeStrength = .92f, gradeRadius = .75f, gradeEdge = .72f, gradeContrast = 1.7f;
        public float radialBlurEnd = .36f, radialBlur = .24f;
        public float lowIntensity = .35f;

        // L1 접촉광
        public ClaudeV6Beat l1 = new ClaudeV6Beat(0, .13f, 1, 1);
        public Color contactColor = new Color(4, 3.7f, 3.9f, 1);
        public float contactSize = .55f, popRadius = 2.6f, popStrength = .9f;
        public int contactSpikes = 6;

        // L2 검은 주획
        public ClaudeV6Beat l2 = new ClaudeV6Beat(0, .6f);
        public ClaudeV6StrokeWave[] waves;
        public bool autoSwap = true;
        public float swapInterval = .067f, swapOverlap = .03f, strokeLengthScale = 1, strokeWidthScale = 1;

        // V5 다시 그리기 (featRedraw)
        public ClaudeV6Family[] families;
        public float redrawStep = 1f / 30, lifeMin = .067f, lifeMax = .133f, holdChance = .45f, gapChance = .25f, thinDeathChance = .3f, strokeEnd = .27f;
        public float angleJitter = 6, lengthJitter = .2f, widthJitter = .35f, contourJitter = .8f, asymmetry = .45f, kinkAmount = .05f, barbChance = .5f, companionChance = .35f, reigniteScale = .45f;

        // V5 흰 압력층 (featPressure)
        public float pressureStart = .05f, pressureLife = .42f, pressureLength = 6f, pressureAngle = 40, pressureOffset = .4f, pressureOpacity = .6f;
        public int pressurePetals = 7;
        public Color pressureColor = new Color(1.25f, 1.2f, 1.22f, 1);
        public float arcStart = .1f, arcLife = .3f, arcRadius = 3.2f, arcWidth = .14f, arcStrength = .9f;

        // V6 짙은 검정 (featDeepBlack)
        public Color inkBlack = new Color(.0012f, 0, .0005f, 1);
        public float bodyProtect = .3f;
        // V6 가는 파열 (featThin)
        public float thinJitter = .35f, thinRimScale = .62f, thinGlowScale = .85f, thinKinkBoost = 1.6f;
        // V6 먹물 질감 (featInk)
        public float inkEdge = .45f, inkTip = .16f, inkScale = 9, inkDissolveBase = .12f, inkDeathDissolve = .62f;
        public float inkResidue = .2f, inkSmudgeOpacity = .5f, inkSmudgeWidth = 2.4f;
        public int inkDropCount = 3;
        public Color inkSmudgeColor = new Color(.05f, .008f, .012f, 1);
        public Color blackColor = new Color(.012f, .004f, .006f, 1);

        // L3 외곽·발광·에너지장
        public ClaudeV6Beat l3 = new ClaudeV6Beat(0, .62f);
        public Color rimColor = new Color(2.4f, .16f, .14f, 1);
        public float rimWidth = 2.1f;
        public Color glowColor = new Color(1.6f, .05f, .07f, 1);
        public float glowTight = 1.1f, glowWide = 1.4f, glowTightRadius = 5, glowWideRadius = 26;
        public Color fieldColor = new Color(1.5f, .08f, .07f, 1), fieldHotColor = new Color(2.6f, .7f, .55f, 1);
        public float fieldStrength = 1.1f, fieldRadius = 3.6f, fieldStreaks = .55f, fieldEnd = .36f;

        // L4 풍압·공간 압력
        public ClaudeV6Beat l4 = new ClaudeV6Beat(.015f, .3f);
        public float pctStrength = 1, pctSize = 1.35f;
        public float shockStrength = .028f, shockRadius = 7, shockWidth = .9f;
        public float streakStrength = .55f, streakCount = 46, streakInner = 1.2f, streakOuter = 9;
        public Color streakColor = new Color(1.4f, 1.35f, 1.4f, 1);
        public float releaseStart = .2f, releaseLife = .24f, releaseStrength = .8f, directionalBias = 1.2f;

        // L5 파편·잔류 점·연무
        public ClaudeV6Beat l5 = new ClaudeV6Beat(.02f, .9f);
        public int chipCount = 56;
        public float chipSizeMin = .07f, chipSizeMax = .24f, chipClingRadius = .9f;
        public float ejectStart = .15f, ejectSpread = .12f, ejectSpeedMin = 7, ejectSpeedMax = 17, ejectDrag = 3.5f, chipLife = .5f, chipGravity = 5;
        public int speckCount = 26;
        public float speckSizeMin = .05f, speckSizeMax = .15f, speckSpawnStart = .14f, speckSpawnEnd = .4f, speckRadiusMin = 1, speckRadiusMax = 4.6f, speckLife = .45f, speckDrift = .9f;
        public int peakSpeckCount = 34;
        public float peakSpeckStart = .067f, peakSpeckEnd = .2f, peakSpeckLife = .22f, peakSpeckRadiusMin = 1.2f, peakSpeckRadiusMax = 6.5f;
        public int smokeCount = 9;
        public float smokeStart = .1f, smokeLife = .75f, smokeSizeStart = .7f, smokeSizeEnd = 2.6f, smokeOpacity = .5f, smokeTravel = 1.6f;
        public Color smokeColor = new Color(.2f, .17f, .17f, 1), smokeGlow = new Color(.6f, .04f, .04f, 1);

        // L6 방출 번개·잔류 방전
        public ClaudeV6Beat l6 = new ClaudeV6Beat(.06f, .84f);
        public float webStart = .067f, webEnd = .27f, webLengthMin = 2.5f, webLengthMax = 7.5f, webWidth = .05f;
        public int webCount = 14;
        public Color webColor = new Color(3.6f, .2f, .16f, 1);
        public float boltStart = .1f;
        public int boltCount = 6;
        public float boltSpread = .14f, boltLengthMin = 5, boltLengthMax = 9.5f, boltTravel = .075f, boltLife = .26f, boltWidth = .085f;
        public int crawlCount = 9;
        public float crawlStart = .4f, crawlEnd = .88f, crawlLife = .1f, crawlLength = 1.6f;
        public Color boltColor = new Color(3.2f, .22f, .18f, 1);

        // L7 중심 파지직·재점화
        public ClaudeV6Beat l7 = new ClaudeV6Beat(0, .58f);
        public float nestRadius = 1.35f, nestEnd = .34f, nestFade = .08f;
        public int nestCount = 22;
        public float nestBlackRatio = .42f, nestWidth = .075f, nestSegment = .26f;
        public Color nestHotColor = new Color(4.2f, .55f, .42f, 1);
        public float reigniteAt = .42f, reigniteEnd = .6f;
        public int peakNestBonus = 8;

        // 카메라 피드백 (독립 QA 전용 화면 변환. 실제 전투 카메라를 바꾸지 않는다)
        public bool cameraFeedback = true;
        public float shakeAmplitude = .011f, shakeFrequency = 30, shakeEnd = .22f, zoomPunch = .06f, zoomEnd = .26f;
        public int reigniteCount = 11;
        public int orbCount = 3;
        public float orbRadiusMin = .17f, orbRadiusMax = .3f, orbEnd = .34f;

        public float Duration => Mathf.Max(playback, l0.End, l1.End, l2.End, l3.End, l4.End, l5.End, l6.End, l7.End) * Mathf.Max(.1f, timeScale);
        public float Step => poseStep <= 0 ? 0 : poseStep;

        public void Defaults()
        {
            families = new[]
            {
                new ClaudeV6Family { label = "A 주 관통 다발", azimuth = 214, elevation = 40, parallelSpread = 7, slots = 3, lengthMin = 8.5f, lengthMax = 12.5f, widthMin = .58f, widthMax = .95f, lateralSpread = 1.3f, depthSpread = .7f, curveChance = .12f, accent = 1, thinScale = .58f },
                new ClaudeV6Family { label = "B 교차 다발", azimuth = 46, elevation = 34, parallelSpread = 9, slots = 3, lengthMin = 7.5f, lengthMax = 10.5f, widthMin = .48f, widthMax = .78f, lateralSpread = 1.1f, depthSpread = .8f, offset = new Vector3(.1f, .1f, 0), startDelay = .033f, curveChance = .25f, broadChance = .12f, accent = .8f, thinScale = .42f },
                new ClaudeV6Family { label = "C 낮은 조각 다발", azimuth = 148, elevation = -18, parallelSpread = 14, slots = 4, lengthMin = 3, lengthMax = 6, widthMin = .25f, widthMax = .5f, lateralSpread = 1.6f, depthSpread = 1, offset = new Vector3(-.2f, -.15f, .1f), startDelay = .05f, curveChance = .15f, broadChance = .3f, chipChance = .3f, accent = .6f, thinScale = .28f },
            };
            waves = new[]
            {
                new ClaudeV6StrokeWave { label = "A 첫 파열", seed = 11, dominant = 2, secondary = 5, lengthMin = 8, lengthMax = 11, widthMax = .62f, dominantSeparation = 100 },
                new ClaudeV6StrokeWave { label = "B 교체", seed = 23, dominant = 3, secondary = 3, lengthMin = 7, lengthMax = 10, widthMax = .56f, dominantSeparation = 72, passOffset = .2f },
                new ClaudeV6StrokeWave { label = "C 교체", seed = 41, dominant = 1, secondary = 7, lengthMin = 9, lengthMax = 12.5f, widthMax = .7f, dominantSeparation = 120, secondaryScale = .45f, kinks = 4, center = new Vector3(-.2f, .1f, .15f) },
                new ClaudeV6StrokeWave { label = "D 교체", seed = 59, dominant = 2, secondary = 4, lengthMin = 6, lengthMax = 9, widthMax = .5f, dominantSeparation = 55, passOffset = .3f, center = new Vector3(.25f, -.1f, -.1f) },
                new ClaudeV6StrokeWave { label = "E 재점화", seed = 37, peak = false, ignite = .42f, holdUntil = .5f, eraseEnd = .58f, dominant = 1, secondary = 3, lengthMin = 2.6f, lengthMax = 3.6f, widthMax = .3f, dominantSeparation = 90, kinks = 2, barbs = 2, center = new Vector3(.15f, .2f, -.1f) },
            };
        }

        public static BlackFlashClaudeV6Profile Load() => AssetDatabase.LoadAssetAtPath<BlackFlashClaudeV6Profile>(AssetPath);

        public static BlackFlashClaudeV6Profile Prepare()
        {
            var existing = Load();
            if (existing != null) { existing.BindShaders(); return existing; }
            var p = CreateInstance<BlackFlashClaudeV6Profile>();
            p.Defaults();
            p.BindShaders();
            AssetDatabase.CreateAsset(p, AssetPath);
            AssetDatabase.SaveAssets();
            return p;
        }

        void BindShaders()
        {
            if (maskShader == null) maskShader = AssetDatabase.LoadAssetAtPath<Shader>(Folder + "BlackFlashClaudeV6Mask.shader");
            if (emitShader == null) emitShader = AssetDatabase.LoadAssetAtPath<Shader>(Folder + "BlackFlashClaudeV6Emit.shader");
            if (compositeShader == null) compositeShader = AssetDatabase.LoadAssetAtPath<Shader>(Folder + "BlackFlashClaudeV6Composite.shader");
        }

        void OnValidate()
        {
            size = Mathf.Max(.05f, size);
            timeScale = Mathf.Max(.1f, timeScale);
            poseStep = Mathf.Max(0, poseStep);
            if (strikeDirection.sqrMagnitude < 1e-4f) strikeDirection = Vector3.right;
            chipCount = Mathf.Clamp(chipCount, 0, 256);
            speckCount = Mathf.Clamp(speckCount, 0, 256);
            smokeCount = Mathf.Clamp(smokeCount, 0, 64);
            boltCount = Mathf.Clamp(boltCount, 0, 32);
            crawlCount = Mathf.Clamp(crawlCount, 0, 64);
            nestCount = Mathf.Clamp(nestCount, 0, 64);
            reigniteCount = Mathf.Clamp(reigniteCount, 0, 64);
            orbCount = Mathf.Clamp(orbCount, 0, 16);
            pressurePetals = Mathf.Clamp(pressurePetals, 0, 24);
            inkDropCount = Mathf.Clamp(inkDropCount, 0, 8);
            redrawStep = Mathf.Max(1f / 120, redrawStep);
            lifeMax = Mathf.Max(lifeMin, lifeMax);
            webCount = Mathf.Clamp(webCount, 0, 64);
            peakSpeckCount = Mathf.Clamp(peakSpeckCount, 0, 256);
            swapInterval = Mathf.Max(.01f, swapInterval);
            contactSpikes = Mathf.Clamp(contactSpikes, 0, 12);
        }
    }

    [CustomEditor(typeof(BlackFlashClaudeV6Profile))]
    public sealed class BlackFlashClaudeV6ProfileInspector : Editor
    {
        static readonly Dictionary<string, string> Names = new Dictionary<string, string>
        {
            {"maskShader","검은 본체 가시영역·깊이 셰이더"},{"emitShader","발광선·연무 셰이더"},{"compositeShader","합성·화면 효과 셰이더"},
            {"size","전체 크기 배율"},{"timeScale","전체 재생 시간 배율"},{"poseStep","포즈 유지 간격 (초, 0=연속)"},{"seed","시드"},{"featRedHold","[개선] 적색 정점 유지"},{"featPeakDensity","[개선] 정점 동시 밀도 (파편·잔류 점·파지직)"},{"featSwaps","[개선] 정점 실루엣 연속 교체"},{"featWeb","[개선] 붉은 번개망"},{"featRadial","[개선] 방사 블러·방향성 풍압 강화"},{"featCamera","[개선] 카메라 피드백"},{"strikeDirection","타격 방향 (월드)"},{"playback","최소 재생 길이 (초)"},
            {"start","시작 (초)"},{"lifetime","수명 (초)"},{"strength","세기"},
            {"l0","L0 화면 임팩트"},{"impactFrame","임팩트 프레임 방식"},{"negativeEnd","임팩트 프레임 종료 (초)"},{"negativeStrength","네거티브 강도"},{"pinchEnd","공간 수축 종료 (초)"},{"pinchStrength","공간 수축 왜곡 세기"},
            {"gradeStart","적색 화면 시작 (초)"},{"gradeHoldEnd","적색 정점 유지 종료 (초)"},{"gradeEnd","적색 감쇠 종료 (초)"},{"gradeContrast","적색 명암 대비"},{"gradeStrength","적색 화면 강도"},{"gradeRadius","적색 집중 반경 (화면 높이 비율)"},{"gradeEdge","화면 가장자리 적색 비율"},
            {"radialBlurEnd","방사 블러 종료 (초)"},{"radialBlur","방사 블러 강도"},{"lowIntensity","저강도 모드 배율"},
            {"l1","L1 접촉광"},{"contactColor","접촉광 색 (HDR)"},{"contactSize","접촉광 크기 (m)"},{"contactSpikes","섬광 가시 수"},{"popRadius","펑 고리 최대 반경 (m)"},{"popStrength","펑 고리 세기"},
            {"l2","L2 검은 주획"},{"waves","주획 파열 세트"},{"blackColor","검정 본체 색"},
            {"label","이름"},{"enabled","사용"},{"peak","정점 교체 세트 (자동 간격 적용)"},{"autoSwap","정점 세트 자동 교체 간격 사용"},{"swapInterval","실루엣 교체 간격 (초)"},{"swapOverlap","교체 겹침·소거 (초)"},{"strokeLengthScale","주획 길이 배율"},{"strokeWidthScale","주획 폭 배율"},{"ignite","점화 (초)"},{"holdUntil","실루엣 유지 종료 (초)"},{"eraseEnd","소거 종료 (초)"},
            {"dominant","주획 수"},{"secondary","보조 주획 수"},{"lengthMin","주획 최소 길이 (m)"},{"lengthMax","주획 최대 길이 (m)"},{"secondaryScale","보조 주획 크기 비율"},
            {"widthMax","최대 폭 (m)"},{"bodyPosition","가장 두꺼운 몸통 위치 (0~1)"},{"shortSideRatio","관통 반대쪽 길이 비율"},{"passOffset","타격점 비켜 지나가는 거리 (m)"},
            {"kinks","꺾임 수"},{"barbs","곁가시 수"},{"kinkAmount","꺾임 세기 (길이 비율)"},{"jitter","포즈마다 형태 흔들림 비율"},{"dominantSeparation","주획 사이 각도 (도)"},{"center","세트 중심 이동 (m)"},
            {"l3","L3 붉은 외곽·발광·에너지장"},{"rimColor","날카로운 외곽 색 (HDR)"},{"rimWidth","외곽 폭 (480 높이 기준 px)"},{"glowColor","발광 색 (HDR)"},
            {"glowTight","근접 발광 세기"},{"glowWide","넓은 발광 세기"},{"glowTightRadius","근접 발광 반경 (px)"},{"glowWideRadius","넓은 발광 반경 (px)"},
            {"fieldColor","에너지장 색 (HDR)"},{"fieldHotColor","에너지장 중심 색 (HDR)"},{"fieldStrength","에너지장 세기"},{"fieldRadius","에너지장 반경 (m)"},{"fieldStreaks","에너지장 방사 줄무늬 비율"},{"fieldEnd","에너지장 종료 (초)"},
            {"l4","L4 풍압·공간 압력"},{"pctStrength","기존 P-CT 풍압 세기"},{"pctSize","P-CT 크기 배율"},{"shockStrength","충격파 왜곡 세기"},{"shockRadius","충격파 최대 반경 (m)"},{"shockWidth","충격파 두께 (m)"},
            {"streakStrength","흰 속도선 세기"},{"streakCount","흰 속도선 밀도"},{"streakInner","속도선 안쪽 반경 (m)"},{"streakOuter","속도선 바깥 반경 (m)"},{"streakColor","속도선 색 (HDR)"},{"releaseStart","방출 풍압 시작 (초)"},{"releaseLife","방출 풍압 수명 (초)"},{"releaseStrength","방출 풍압 세기"},{"directionalBias","충돌 방향 풍압 강조"},
            {"l5","L5 파편·잔류 점·연무"},{"chipCount","파편 수"},{"chipSizeMin","파편 최소 크기 (m)"},{"chipSizeMax","파편 최대 크기 (m)"},{"chipClingRadius","타격점 부착 반경 (m)"},
            {"ejectStart","방출 시작 (초)"},{"ejectSpread","방출 시각 분산 (초)"},{"ejectSpeedMin","방출 최소 속도 (m/s)"},{"ejectSpeedMax","방출 최대 속도 (m/s)"},{"ejectDrag","공기 저항"},{"chipLife","방출 후 수명 (초)"},{"chipGravity","중력 (m/s²)"},
            {"speckCount","검붉은 잔류 점 수"},{"speckSizeMin","잔류 점 최소 크기 (m)"},{"speckSizeMax","잔류 점 최대 크기 (m)"},{"speckSpawnStart","잔류 점 등장 시작 (초)"},{"speckSpawnEnd","잔류 점 등장 마감 (초)"},
            {"speckRadiusMin","잔류 점 최소 거리 (m)"},{"speckRadiusMax","잔류 점 최대 거리 (m)"},{"speckLife","잔류 점 수명 (초)"},{"speckDrift","잔류 점 이동 거리 (m)"},
            {"peakSpeckCount","정점 잔류 점 수"},{"peakSpeckStart","정점 잔류 점 시작 (초)"},{"peakSpeckEnd","정점 잔류 점 마감 (초)"},{"peakSpeckLife","정점 잔류 점 수명 (초)"},{"peakSpeckRadiusMin","정점 잔류 점 최소 거리 (m)"},{"peakSpeckRadiusMax","정점 잔류 점 최대 거리 (m)"},{"smokeCount","연무 수"},{"smokeStart","연무 시작 (초)"},{"smokeLife","연무 수명 (초)"},{"smokeSizeStart","연무 시작 크기 (m)"},{"smokeSizeEnd","연무 최종 크기 (m)"},{"smokeOpacity","연무 불투명도"},{"smokeTravel","연무 이동 거리 (m)"},
            {"smokeColor","연무 색"},{"smokeGlow","연무 붉은 반사광"},
            {"l6","L6 방출 번개·잔류 방전"},{"webStart","번개망 시작 (초)"},{"webEnd","번개망 종료 (초)"},{"webLengthMin","번개망 최소 길이 (m)"},{"webLengthMax","번개망 최대 길이 (m)"},{"webWidth","번개망 폭 (m)"},{"webCount","번개망 가닥 수"},{"webColor","번개망 색 (HDR)"},{"boltStart","방출 번개 시작 (초)"},{"boltCount","방출 번개 수"},{"boltSpread","방출 시각 분산 (초)"},{"boltLengthMin","번개 최소 길이 (m)"},{"boltLengthMax","번개 최대 길이 (m)"},
            {"boltTravel","번개 선단 도달 시간 (초)"},{"boltLife","번개 유지 (초)"},{"boltWidth","번개 폭 (m)"},{"crawlCount","잔류 방전 수"},{"crawlStart","잔류 방전 시작 (초)"},{"crawlEnd","잔류 방전 마감 (초)"},
            {"crawlLife","잔류 방전 1회 수명 (초)"},{"crawlLength","잔류 방전 길이 (m)"},{"boltColor","방전 색 (HDR)"},
            {"l7","L7 중심 파지직·재점화"},{"nestRadius","중심 파지직 반경 (m)"},{"nestEnd","중심 파지직 유지 종료 (초)"},{"nestFade","중심 파지직 감쇠 (초)"},{"nestCount","중심 파지직 수"},
            {"nestBlackRatio","검은 심선 비율 (나머지는 발광선)"},{"nestWidth","파지직 선 폭 (m)"},{"nestSegment","파지직 마디 길이 (m)"},{"nestHotColor","파지직 발광 색 (HDR)"},
            {"reigniteAt","재점화 시각 (초)"},{"reigniteEnd","재점화 종료 (초)"},{"reigniteCount","재점화 파지직 수"},{"peakNestBonus","정점 추가 파지직 수"},{"cameraFeedback","카메라 피드백 사용"},{"shakeAmplitude","흔들림 크기 (화면 높이 비율)"},{"shakeFrequency","흔들림 빈도 (Hz)"},{"shakeEnd","흔들림 종료 (초)"},{"zoomPunch","줌 펀치 크기"},{"zoomEnd","줌 펀치 종료 (초)"},{"orbCount","중심 검은 응집체 수"},{"orbRadiusMin","응집체 최소 반지름 (m)"},{"orbRadiusMax","응집체 최대 반지름 (m)"},{"orbEnd","응집체 종료 (초)"},
            {"featRedraw","[개선] 방향 다발 + 같은 파열 다시 그리기 (끄면 V3 세트 교체)"},{"featPressure","[개선] 넓은 흰 압력층 (끄면 V3 속도선)"},{"families","파열 방향 다발"},{"azimuth","방향 (수평 각, 도)"},{"elevation","방향 (올려본 각, 도)"},{"parallelSpread","다발 안 방향 퍼짐 (도)"},{"slots","동시에 있는 파열 수 (슬롯)"},{"widthMin","최소 폭 (m)"},{"lateralSpread","옆 간격 퍼짐 (m)"},{"depthSpread","깊이 퍼짐 (m)"},{"offset","다발 중심 이동 (m)"},{"startDelay","첫 등장 지연 (초)"},{"curveChance","굽은 획 비율"},{"broadChance","넓은 찢김 비율"},{"chipChance","작은 조각 비율"},{"accent","외곽 강조"},{"redrawStep","다시 그리기 기본 간격 (초)"},{"lifeMin","같은 파열 최소 수명 (초)"},{"lifeMax","같은 파열 최대 수명 (초)"},{"holdChance","2간격 유지 비율"},{"gapChance","교체 사이 빈틈 비율"},{"thinDeathChance","가늘어지며 끊기는 소멸 비율"},{"strokeEnd","검은 획 종료 (초)"},{"angleJitter","다시 그릴 때 방향 변화 (도)"},{"lengthJitter","다시 그릴 때 길이 변화 비율"},{"widthJitter","다시 그릴 때 폭 변화 비율"},{"contourJitter","다시 그릴 때 굴곡 변화 비율"},{"asymmetry","좌우 비대칭"},{"barbChance","가시 등장 비율"},{"companionChance","옆 평행 획 등장 비율"},{"reigniteScale","재점화 크기 비율"},{"pressureStart","흰 압력층 시작 (초)"},{"pressureLife","흰 압력층 수명 (초)"},{"pressureLength","흰 압력층 길이 (m)"},{"pressureAngle","흰 압력층 퍼짐 각 (도)"},{"pressureOffset","흰 압력층 시작 거리 (m)"},{"pressureOpacity","흰 압력층 불투명도"},{"pressurePetals","흰 압력층 겹 수"},{"pressureColor","흰 압력층 색 (HDR)"},{"arcStart","충격 호 시작 (초)"},{"arcLife","충격 호 수명 (초)"},{"arcRadius","충격 호 최대 반경 (m)"},{"arcWidth","충격 호 두께 (m)"},{"arcStrength","충격 호 세기"},{"featDeepBlack","[개선] 짙은 먹물 검정·합성"},{"featThin","[개선] 가는 파열 (V5 폭 대비 축소)"},{"featInk","[개선] 먹물 질감 (거친 윤곽·끝 흐트러짐·소멸·잔흔)"},{"thinScale","가는 파열 폭 배율 (V5 대비)"},{"inkBlack","먹물 검정 색 (선형)"},{"bodyProtect","검은 몸체 위 발광 허용 비율"},{"thinJitter","가는 파열 폭 개체 차이"},{"thinRimScale","가는 파열 외곽 폭 배율"},{"thinGlowScale","가는 파열 발광 배율"},{"thinKinkBoost","가는 파열 꺾임 강조"},{"inkEdge","윤곽 거칠기"},{"inkTip","끝 흐트러짐 길이 (비율)"},{"inkScale","먹물 결 촘촘함"},{"inkDissolveBase","평소 먹물 구멍"},{"inkDeathDissolve","소멸 포즈 먹물 깎임"},{"inkResidue","먹물 잔흔 수명 (초)"},{"inkSmudgeOpacity","흐린 잔흔 불투명도"},{"inkSmudgeWidth","흐린 잔흔 폭 배율"},{"inkDropCount","먹물 방울 수"},{"inkSmudgeColor","흐린 잔흔 색"},{"x","X"},{"y","Y"},{"z","Z"},
        };

        static void Draw(SerializedProperty p)
        {
            string name = Names.TryGetValue(p.name, out var s) ? s : p.name.StartsWith("data[") ? "항목 " + p.name.Substring(5).TrimEnd(']') : p.name;
            if (p.name == "size" && p.propertyPath.Contains(".")) name = "레이어 크기 배율";
            if (p.isArray && p.propertyType != SerializedPropertyType.String)
            {
                p.isExpanded = EditorGUILayout.Foldout(p.isExpanded, name, true);
                if (!p.isExpanded) return;
                EditorGUI.indentLevel++;
                p.arraySize = Mathf.Max(0, EditorGUILayout.DelayedIntField("항목 수", p.arraySize));
                for (int i = 0; i < p.arraySize; i++)
                {
                    var e = p.GetArrayElementAtIndex(i);
                    var label = e.FindPropertyRelative("label");
                    var head = label != null && !string.IsNullOrEmpty(label.stringValue) ? label.stringValue : "항목 " + i;
                    e.isExpanded = EditorGUILayout.Foldout(e.isExpanded, head, true);
                    if (!e.isExpanded) continue;
                    EditorGUI.indentLevel++;
                    DrawChildren(e);
                    EditorGUI.indentLevel--;
                }
                EditorGUI.indentLevel--;
                return;
            }
            if (p.propertyType == SerializedPropertyType.Generic)
            {
                p.isExpanded = EditorGUILayout.Foldout(p.isExpanded, name, true);
                if (!p.isExpanded) return;
                EditorGUI.indentLevel++;
                DrawChildren(p);
                EditorGUI.indentLevel--;
                return;
            }
            EditorGUILayout.PropertyField(p, new GUIContent(name), true);
        }

        static void DrawChildren(SerializedProperty p)
        {
            var it = p.Copy();
            var end = p.GetEndProperty();
            bool enter = true;
            while (it.NextVisible(enter) && !SerializedProperty.EqualContents(it, end)) { Draw(it); enter = false; }
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            var p = serializedObject.GetIterator();
            bool enter = true;
            while (p.NextVisible(enter)) { enter = false; if (p.name != "m_Script") Draw(p); }
            serializedObject.ApplyModifiedProperties();
            EditorGUILayout.HelpBox("CLAUDE-V6 독립 연구 후보 설정입니다. [개선] 짙은 검정·가는 파열·먹물 질감을 끄면 V5와 같아집니다. 기존 CLAUDE-V5, CLAUDE-V4, CLAUDE-V3, CLAUDE-V2, CLAUDE-V1, Codex A–F·FULL COMPOSITE V1, G/P-CT, 실제 전투 REV1은 변경하지 않습니다. 값을 바꾼 뒤 QA 창의 '설정 다시 읽기'를 누르세요.", MessageType.Info);
        }
    }
}
