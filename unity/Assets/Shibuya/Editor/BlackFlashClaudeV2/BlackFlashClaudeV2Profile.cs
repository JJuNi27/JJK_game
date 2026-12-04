using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    // CLAUDE-V2 FULL COMPOSITE. 독립 Editor QA 후보 설정. 실제 전투 REV1과 기존 후보 설정을 바꾸지 않는다.

    [Serializable]
    public sealed class ClaudeV2Beat
    {
        public float start, lifetime = .2f, strength = 1, size = 1;
        public float End => start + lifetime;
        public float Phase(float age) => lifetime <= 0 ? 1 : Mathf.Clamp01((age - start) / lifetime);
        public bool Active(float age) => age >= start && age <= End;
        public ClaudeV2Beat() { }
        public ClaudeV2Beat(float s, float l, float k = 1, float z = 1) { start = s; lifetime = l; strength = k; size = z; }
    }

    [Serializable]
    public sealed class ClaudeV2StrokeWave
    {
        public string label = "주 파열";
        public bool enabled = true;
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

    public sealed class BlackFlashClaudeV2Profile : ScriptableObject
    {
        public const string Folder = "Assets/Shibuya/Editor/BlackFlashClaudeV2/";
        public const string AssetPath = Folder + "Black Flash CLAUDE-V2 QA.asset";

        public Shader maskShader, emitShader, compositeShader;

        // 전체
        public float size = 1, timeScale = 1, poseStep = 1f / 30;
        public int seed = 2911;
        public Vector3 strikeDirection = Vector3.right;
        public float playback = 1;

        // L0 화면
        public ClaudeV2Beat l0 = new ClaudeV2Beat(0, .3f);
        public float negativeEnd = .083f, negativeStrength = 1;
        public float pinchEnd = .03f, pinchStrength = .05f;
        public float gradeStart = .07f, gradeEnd = .3f, gradeStrength = .8f, gradeRadius = .75f, gradeEdge = .25f;
        public float radialBlurEnd = .26f, radialBlur = .09f;
        public float lowIntensity = .35f;

        // L1 접촉광
        public ClaudeV2Beat l1 = new ClaudeV2Beat(0, .13f, 1, 1);
        public Color contactColor = new Color(4, 3.7f, 3.9f, 1);
        public float contactSize = .55f, popRadius = 2.6f, popStrength = .9f;
        public int contactSpikes = 6;

        // L2 검은 주획
        public ClaudeV2Beat l2 = new ClaudeV2Beat(0, .6f);
        public ClaudeV2StrokeWave[] waves;
        public Color blackColor = new Color(.012f, .004f, .006f, 1);

        // L3 외곽·발광·에너지장
        public ClaudeV2Beat l3 = new ClaudeV2Beat(0, .62f);
        public Color rimColor = new Color(2.4f, .16f, .14f, 1);
        public float rimWidth = 2.1f;
        public Color glowColor = new Color(1.6f, .05f, .07f, 1);
        public float glowTight = 1.1f, glowWide = 1.4f, glowTightRadius = 5, glowWideRadius = 26;
        public Color fieldColor = new Color(1.5f, .08f, .07f, 1), fieldHotColor = new Color(2.6f, .7f, .55f, 1);
        public float fieldStrength = 1.1f, fieldRadius = 3.6f, fieldStreaks = .55f, fieldEnd = .36f;

        // L4 풍압·공간 압력
        public ClaudeV2Beat l4 = new ClaudeV2Beat(.015f, .3f);
        public float pctStrength = 1, pctSize = 1.35f;
        public float shockStrength = .028f, shockRadius = 7, shockWidth = .9f;
        public float streakStrength = .55f, streakCount = 46, streakInner = 1.2f, streakOuter = 9;
        public Color streakColor = new Color(1.4f, 1.35f, 1.4f, 1);
        public float releaseStart = .2f, releaseLife = .17f, releaseStrength = .5f;

        // L5 파편·잔류 점·연무
        public ClaudeV2Beat l5 = new ClaudeV2Beat(.02f, .9f);
        public int chipCount = 42;
        public float chipSizeMin = .07f, chipSizeMax = .24f, chipClingRadius = .9f;
        public float ejectStart = .15f, ejectSpread = .12f, ejectSpeedMin = 7, ejectSpeedMax = 17, ejectDrag = 3.5f, chipLife = .5f, chipGravity = 5;
        public int speckCount = 26;
        public float speckSizeMin = .05f, speckSizeMax = .15f, speckSpawnStart = .14f, speckSpawnEnd = .4f, speckRadiusMin = 1, speckRadiusMax = 4.6f, speckLife = .45f, speckDrift = .9f;
        public int smokeCount = 9;
        public float smokeStart = .1f, smokeLife = .75f, smokeSizeStart = .7f, smokeSizeEnd = 2.6f, smokeOpacity = .5f, smokeTravel = 1.6f;
        public Color smokeColor = new Color(.2f, .17f, .17f, 1), smokeGlow = new Color(.6f, .04f, .04f, 1);

        // L6 방출 번개·잔류 방전
        public ClaudeV2Beat l6 = new ClaudeV2Beat(.15f, .75f);
        public int boltCount = 6;
        public float boltSpread = .14f, boltLengthMin = 5, boltLengthMax = 9.5f, boltTravel = .075f, boltLife = .26f, boltWidth = .085f;
        public int crawlCount = 9;
        public float crawlStart = .4f, crawlEnd = .88f, crawlLife = .1f, crawlLength = 1.6f;
        public Color boltColor = new Color(3.2f, .22f, .18f, 1);

        // L7 중심 파지직·재점화
        public ClaudeV2Beat l7 = new ClaudeV2Beat(0, .58f);
        public float nestRadius = 1.35f, nestEnd = .34f, nestFade = .08f;
        public int nestCount = 22;
        public float nestBlackRatio = .42f, nestWidth = .075f, nestSegment = .26f;
        public Color nestHotColor = new Color(4.2f, .55f, .42f, 1);
        public float reigniteAt = .42f, reigniteEnd = .6f;
        public int reigniteCount = 11;
        public int orbCount = 3;
        public float orbRadiusMin = .17f, orbRadiusMax = .3f, orbEnd = .34f;

        public float Duration => Mathf.Max(playback, l0.End, l1.End, l2.End, l3.End, l4.End, l5.End, l6.End, l7.End) * Mathf.Max(.1f, timeScale);
        public float Step => poseStep <= 0 ? 0 : poseStep;

        public void Defaults()
        {
            waves = new[]
            {
                new ClaudeV2StrokeWave { label = "A 첫 파열", seed = 11, ignite = 0, holdUntil = .085f, eraseEnd = .13f, dominant = 2, secondary = 5, lengthMin = 8, lengthMax = 11, widthMax = .62f, dominantSeparation = 100 },
                new ClaudeV2StrokeWave { label = "B 실루엣 교체", seed = 23, ignite = .095f, holdUntil = .2f, eraseEnd = .27f, dominant = 2, secondary = 4, lengthMin = 7, lengthMax = 10, widthMax = .56f, dominantSeparation = 72, passOffset = .2f },
                new ClaudeV2StrokeWave { label = "C 재점화", seed = 37, ignite = .42f, holdUntil = .5f, eraseEnd = .58f, dominant = 1, secondary = 3, lengthMin = 2.6f, lengthMax = 3.6f, widthMax = .3f, dominantSeparation = 90, kinks = 2, barbs = 2, center = new Vector3(.15f, .2f, -.1f) },
            };
        }

        public static BlackFlashClaudeV2Profile Load() => AssetDatabase.LoadAssetAtPath<BlackFlashClaudeV2Profile>(AssetPath);

        public static BlackFlashClaudeV2Profile Prepare()
        {
            var existing = Load();
            if (existing != null) { existing.BindShaders(); return existing; }
            var p = CreateInstance<BlackFlashClaudeV2Profile>();
            p.Defaults();
            p.BindShaders();
            AssetDatabase.CreateAsset(p, AssetPath);
            AssetDatabase.SaveAssets();
            return p;
        }

        void BindShaders()
        {
            if (maskShader == null) maskShader = AssetDatabase.LoadAssetAtPath<Shader>(Folder + "BlackFlashClaudeV2Mask.shader");
            if (emitShader == null) emitShader = AssetDatabase.LoadAssetAtPath<Shader>(Folder + "BlackFlashClaudeV2Emit.shader");
            if (compositeShader == null) compositeShader = AssetDatabase.LoadAssetAtPath<Shader>(Folder + "BlackFlashClaudeV2Composite.shader");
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
            contactSpikes = Mathf.Clamp(contactSpikes, 0, 12);
        }
    }

    [CustomEditor(typeof(BlackFlashClaudeV2Profile))]
    public sealed class BlackFlashClaudeV2ProfileInspector : Editor
    {
        static readonly Dictionary<string, string> Names = new Dictionary<string, string>
        {
            {"maskShader","검은 본체 가시영역·깊이 셰이더"},{"emitShader","발광선·연무 셰이더"},{"compositeShader","합성·화면 효과 셰이더"},
            {"size","전체 크기 배율"},{"timeScale","전체 재생 시간 배율"},{"poseStep","포즈 유지 간격 (초, 0=연속)"},{"seed","시드"},{"strikeDirection","타격 방향 (월드)"},{"playback","최소 재생 길이 (초)"},
            {"start","시작 (초)"},{"lifetime","수명 (초)"},{"strength","세기"},
            {"l0","L0 화면 임팩트"},{"negativeEnd","네거티브 종료 (초)"},{"negativeStrength","네거티브 강도"},{"pinchEnd","공간 수축 종료 (초)"},{"pinchStrength","공간 수축 왜곡 세기"},
            {"gradeStart","적색 화면 시작 (초)"},{"gradeEnd","적색 화면 종료 (초)"},{"gradeStrength","적색 화면 강도"},{"gradeRadius","적색 집중 반경 (화면 높이 비율)"},{"gradeEdge","화면 가장자리 적색 비율"},
            {"radialBlurEnd","방사 블러 종료 (초)"},{"radialBlur","방사 블러 강도"},{"lowIntensity","저강도 모드 배율"},
            {"l1","L1 접촉광"},{"contactColor","접촉광 색 (HDR)"},{"contactSize","접촉광 크기 (m)"},{"contactSpikes","섬광 가시 수"},{"popRadius","펑 고리 최대 반경 (m)"},{"popStrength","펑 고리 세기"},
            {"l2","L2 검은 주획"},{"waves","주획 파열 세트"},{"blackColor","검정 본체 색"},
            {"label","이름"},{"enabled","사용"},{"ignite","점화 (초)"},{"holdUntil","실루엣 유지 종료 (초)"},{"eraseEnd","소거 종료 (초)"},
            {"dominant","주획 수"},{"secondary","보조 주획 수"},{"lengthMin","주획 최소 길이 (m)"},{"lengthMax","주획 최대 길이 (m)"},{"secondaryScale","보조 주획 크기 비율"},
            {"widthMax","최대 폭 (m)"},{"bodyPosition","가장 두꺼운 몸통 위치 (0~1)"},{"shortSideRatio","관통 반대쪽 길이 비율"},{"passOffset","타격점 비켜 지나가는 거리 (m)"},
            {"kinks","꺾임 수"},{"barbs","곁가시 수"},{"kinkAmount","꺾임 세기 (길이 비율)"},{"jitter","포즈마다 형태 흔들림 비율"},{"dominantSeparation","주획 사이 각도 (도)"},{"center","세트 중심 이동 (m)"},
            {"l3","L3 붉은 외곽·발광·에너지장"},{"rimColor","날카로운 외곽 색 (HDR)"},{"rimWidth","외곽 폭 (480 높이 기준 px)"},{"glowColor","발광 색 (HDR)"},
            {"glowTight","근접 발광 세기"},{"glowWide","넓은 발광 세기"},{"glowTightRadius","근접 발광 반경 (px)"},{"glowWideRadius","넓은 발광 반경 (px)"},
            {"fieldColor","에너지장 색 (HDR)"},{"fieldHotColor","에너지장 중심 색 (HDR)"},{"fieldStrength","에너지장 세기"},{"fieldRadius","에너지장 반경 (m)"},{"fieldStreaks","에너지장 방사 줄무늬 비율"},{"fieldEnd","에너지장 종료 (초)"},
            {"l4","L4 풍압·공간 압력"},{"pctStrength","기존 P-CT 풍압 세기"},{"pctSize","P-CT 크기 배율"},{"shockStrength","충격파 왜곡 세기"},{"shockRadius","충격파 최대 반경 (m)"},{"shockWidth","충격파 두께 (m)"},
            {"streakStrength","흰 속도선 세기"},{"streakCount","흰 속도선 밀도"},{"streakInner","속도선 안쪽 반경 (m)"},{"streakOuter","속도선 바깥 반경 (m)"},{"streakColor","속도선 색 (HDR)"},{"releaseStart","방출 풍압 시작 (초)"},{"releaseLife","방출 풍압 수명 (초)"},{"releaseStrength","방출 풍압 세기"},
            {"l5","L5 파편·잔류 점·연무"},{"chipCount","파편 수"},{"chipSizeMin","파편 최소 크기 (m)"},{"chipSizeMax","파편 최대 크기 (m)"},{"chipClingRadius","타격점 부착 반경 (m)"},
            {"ejectStart","방출 시작 (초)"},{"ejectSpread","방출 시각 분산 (초)"},{"ejectSpeedMin","방출 최소 속도 (m/s)"},{"ejectSpeedMax","방출 최대 속도 (m/s)"},{"ejectDrag","공기 저항"},{"chipLife","방출 후 수명 (초)"},{"chipGravity","중력 (m/s²)"},
            {"speckCount","검붉은 잔류 점 수"},{"speckSizeMin","잔류 점 최소 크기 (m)"},{"speckSizeMax","잔류 점 최대 크기 (m)"},{"speckSpawnStart","잔류 점 등장 시작 (초)"},{"speckSpawnEnd","잔류 점 등장 마감 (초)"},
            {"speckRadiusMin","잔류 점 최소 거리 (m)"},{"speckRadiusMax","잔류 점 최대 거리 (m)"},{"speckLife","잔류 점 수명 (초)"},{"speckDrift","잔류 점 이동 거리 (m)"},
            {"smokeCount","연무 수"},{"smokeStart","연무 시작 (초)"},{"smokeLife","연무 수명 (초)"},{"smokeSizeStart","연무 시작 크기 (m)"},{"smokeSizeEnd","연무 최종 크기 (m)"},{"smokeOpacity","연무 불투명도"},{"smokeTravel","연무 이동 거리 (m)"},
            {"smokeColor","연무 색"},{"smokeGlow","연무 붉은 반사광"},
            {"l6","L6 방출 번개·잔류 방전"},{"boltCount","방출 번개 수"},{"boltSpread","방출 시각 분산 (초)"},{"boltLengthMin","번개 최소 길이 (m)"},{"boltLengthMax","번개 최대 길이 (m)"},
            {"boltTravel","번개 선단 도달 시간 (초)"},{"boltLife","번개 유지 (초)"},{"boltWidth","번개 폭 (m)"},{"crawlCount","잔류 방전 수"},{"crawlStart","잔류 방전 시작 (초)"},{"crawlEnd","잔류 방전 마감 (초)"},
            {"crawlLife","잔류 방전 1회 수명 (초)"},{"crawlLength","잔류 방전 길이 (m)"},{"boltColor","방전 색 (HDR)"},
            {"l7","L7 중심 파지직·재점화"},{"nestRadius","중심 파지직 반경 (m)"},{"nestEnd","중심 파지직 유지 종료 (초)"},{"nestFade","중심 파지직 감쇠 (초)"},{"nestCount","중심 파지직 수"},
            {"nestBlackRatio","검은 심선 비율 (나머지는 발광선)"},{"nestWidth","파지직 선 폭 (m)"},{"nestSegment","파지직 마디 길이 (m)"},{"nestHotColor","파지직 발광 색 (HDR)"},
            {"reigniteAt","재점화 시각 (초)"},{"reigniteEnd","재점화 종료 (초)"},{"reigniteCount","재점화 파지직 수"},{"orbCount","중심 검은 응집체 수"},{"orbRadiusMin","응집체 최소 반지름 (m)"},{"orbRadiusMax","응집체 최대 반지름 (m)"},{"orbEnd","응집체 종료 (초)"},
            {"x","X"},{"y","Y"},{"z","Z"},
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
            EditorGUILayout.HelpBox("CLAUDE-V2 FULL COMPOSITE 독립 연구 후보 설정입니다. 기존 CLAUDE-V1, Codex A–F·FULL COMPOSITE V1, G/P-CT, 실제 전투 REV1은 변경하지 않습니다. 값을 바꾼 뒤 QA 창의 '설정 다시 읽기'를 누르세요.", MessageType.Info);
        }
    }
}
