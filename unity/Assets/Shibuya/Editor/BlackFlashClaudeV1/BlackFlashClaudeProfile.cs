using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    // CLAUDE-V1 독립 연구 후보. 기존 A–F 후보·G·P-CT·실제 전투 REV1과 분리된 Editor 전용 설정이다.
    [Serializable]
    public sealed class ClaudeThornSet
    {
        public string role = "";
        public bool enabled = true;
        public int seed = 1;
        public int count = 6;
        public float ignite;
        public float growTime = .05f;
        public float holdUntil = .16f;
        public float retractEnd = .26f;
        [Range(.1f, 1)] public float initialLength = .55f;
        public float baseAngle;
        [Range(0, 40)] public float angleJitter = 12;
        public float lengthMin = 2.2f, lengthMax = 4.4f;
        [Range(.1f, 1)] public float shortSideRatio = .55f;
        public float widthMax = .30f;
        public float passOffset = .22f;
        public float depthSpread = 1.1f;
        [Range(0, 60)] public float tilt = 28;
        [Range(0, 4)] public int barbs = 2;
        public Vector2 center;
        public bool negativeFlash;
        [Range(0, 4)] public int dominant = 2;
        [Range(10, 120)] public float dominantSpread = 72;
        [Range(.2f, 1)] public float secondaryScale = .55f;
        [Range(.1f, .9f)] public float bodyPosition = .5f;
    }

    public sealed class BlackFlashClaudeProfile : ScriptableObject
    {
        public const string Folder = "Assets/Shibuya/Editor/BlackFlashClaudeV1/";
        public const string AssetPath = Folder + "Black Flash CLAUDE-V1 QA.asset";

        public Shader maskShader, compositeShader;

        [Min(.2f)] public float overallScale = 1;
        [Range(0, .1f)] public float poseStep = 1f / 30;
        [Range(0, .4f)] public float crackleJitter = .14f;
        [Range(0, 15)] public float crackleRotation = 4;
        [Range(.2f, 1)] public float thicknessRatio = .5f;
        public ClaudeThornSet[] thornSets;

        public bool chipsEnabled = true;
        [Range(0, 80)] public int chipCount = 44;
        public float chipRadius = .65f;
        public float chipSizeMin = .07f, chipSizeMax = .24f;
        public float chipHoldUntil = .24f;
        public float chipEjectEnd = .66f;
        public float chipEjectDistance = 2.8f;

        public bool orbsEnabled = true;
        [Range(0, 20)] public int orbCount = 9;
        public float orbRadiusMin = .05f, orbRadiusMax = .17f;
        public float orbSpawnRadius = .55f;
        public float orbAppearEnd = .28f;
        public float orbDrift = 1.4f;
        public float orbLife = .9f;

        public Color blackColor = new Color(.015f, 0, .008f, 1);
        [ColorUsage(false, true)] public Color rimColor = new Color(1.25f, .05f, .08f, 1);
        [Range(0, 8)] public float rimWidth = 2.2f;
        [ColorUsage(false, true)] public Color glowColor = new Color(1f, .02f, .05f, 1);
        [Range(0, 48)] public float glowRadius = 22;
        [Range(0, 4)] public float glowStrength = 1.8f;

        public float negativeDuration = .1f;
        public bool reignitionNegative = true;
        public float reignitionNegativeDuration = 1f / 30;
        [Range(0, 1)] public float redGrade = .85f;
        public float redGradeEnd = .5f;
        [Range(0, .3f)] public float radialBlur = .08f;
        public float radialBlurEnd = .36f;

        public float Duration
        {
            get
            {
                float end = Mathf.Max(chipEjectEnd, orbAppearEnd + orbLife);
                if (thornSets != null)
                    foreach (var s in thornSets)
                        if (s != null && s.enabled) end = Mathf.Max(end, s.retractEnd);
                return Mathf.Max(.3f, end + .05f);
            }
        }

        public void Defaults()
        {
            thornSets = new[]
            {
                new ClaudeThornSet { role = "첫 폭발 · 타격점을 관통하는 대형 가시", seed = 11, count = 8, ignite = 0, growTime = .067f, holdUntil = .22f, retractEnd = .32f, initialLength = .5f, baseAngle = 28, lengthMin = 4f, lengthMax = 7.5f, widthMax = .42f, passOffset = .38f, depthSpread = 1.2f, tilt = 26, barbs = 2, bodyPosition = .42f, secondaryScale = .62f },
                new ClaudeThornSet { role = "재점화 · 다른 방향과 깊이의 가시", seed = 23, count = 4, ignite = .22f, growTime = .04f, holdUntil = .34f, retractEnd = .44f, initialLength = .5f, baseAngle = 74, lengthMin = 3f, lengthMax = 5.6f, widthMax = .3f, passOffset = .45f, depthSpread = 1.6f, tilt = 34, barbs = 2, center = new Vector2(.12f, .08f), negativeFlash = true, bodyPosition = .55f, dominant = 1, secondaryScale = .6f },
                new ClaudeThornSet { role = "잔파열 · 짧고 가는 후행 가시", seed = 37, count = 3, ignite = .37f, growTime = .033f, holdUntil = .45f, retractEnd = .53f, initialLength = .6f, baseAngle = -15, lengthMin = 1.8f, lengthMax = 3.4f, widthMax = .17f, passOffset = .5f, depthSpread = 1.8f, tilt = 40, barbs = 1, center = new Vector2(-.15f, .12f), bodyPosition = .6f, dominant = 0 },
            };
        }

        public static BlackFlashClaudeProfile Load() => AssetDatabase.LoadAssetAtPath<BlackFlashClaudeProfile>(AssetPath);

        public static BlackFlashClaudeProfile Prepare()
        {
            var existing = Load();
            if (existing != null) return existing;
            var p = CreateInstance<BlackFlashClaudeProfile>();
            p.Defaults();
            p.maskShader = AssetDatabase.LoadAssetAtPath<Shader>(Folder + "BlackFlashClaudeMask.shader");
            p.compositeShader = AssetDatabase.LoadAssetAtPath<Shader>(Folder + "BlackFlashClaudeComposite.shader");
            AssetDatabase.CreateAsset(p, AssetPath);
            AssetDatabase.SaveAssets();
            return p;
        }

        public void ValidateValues()
        {
            overallScale = Mathf.Max(.2f, overallScale);
            chipSizeMax = Mathf.Max(chipSizeMin, chipSizeMax);
            orbRadiusMax = Mathf.Max(orbRadiusMin, orbRadiusMax);
            chipEjectEnd = Mathf.Max(chipHoldUntil + .01f, chipEjectEnd);
            orbLife = Mathf.Max(.05f, orbLife);
            if (thornSets == null) return;
            foreach (var s in thornSets)
            {
                if (s == null) continue;
                s.count = Mathf.Clamp(s.count, 0, 12);
                s.growTime = Mathf.Max(.001f, s.growTime);
                s.holdUntil = Mathf.Max(s.ignite + s.growTime, s.holdUntil);
                s.retractEnd = Mathf.Max(s.holdUntil + .01f, s.retractEnd);
                s.lengthMax = Mathf.Max(s.lengthMin, s.lengthMax);
            }
        }

        void OnValidate() => ValidateValues();
    }

    [CustomEditor(typeof(BlackFlashClaudeProfile)), CanEditMultipleObjects]
    public sealed class BlackFlashClaudeProfileInspector : UnityEditor.Editor
    {
        static readonly Dictionary<string, string> Names = new Dictionary<string, string>
        {
            {"maskShader","가시영역·깊이 셰이더"},{"compositeShader","외곽·발광·화면 임팩트 합성 셰이더"},
            {"overallScale","전체 크기 배율"},{"poseStep","포즈 유지 간격 (초, 0=연속)"},{"crackleJitter","파지직 형태 흔들림 비율"},{"crackleRotation","파지직 회전 흔들림 (도)"},{"thicknessRatio","가시 단면 두께 비율"},
            {"thornSets","관통 가시 세트"},{"role","역할"},{"enabled","사용"},{"seed","시드"},{"count","가시 수"},{"ignite","점화 시각 (초)"},{"growTime","최대 길이 도달 시간 (초)"},{"holdUntil","유지 종료 시각 (초)"},{"retractEnd","소거 종료 시각 (초)"},{"initialLength","점화 첫 포즈 길이 비율"},
            {"baseAngle","기준 방향 (도)"},{"angleJitter","방향 무작위 폭 (도)"},{"lengthMin","가시 최소 길이 (m)"},{"lengthMax","가시 최대 길이 (m)"},{"shortSideRatio","짧은 쪽 길이 비율"},{"widthMax","최대 폭 (m)"},{"passOffset","타격점 비켜 지나가는 거리 (m)"},{"depthSpread","깊이 분포 (m)"},{"tilt","화면 평면 밖 기울기 (도)"},{"barbs","곁가시 수"},{"center","세트 중심 이동 (m)"},{"negativeFlash","이 세트 점화 시 L0 네거티브"},{"dominant","주획 수"},{"dominantSpread","주획 사이 각도 (도)"},{"secondaryScale","보조 가시 크기 비율"},{"bodyPosition","가장 두꺼운 몸통 위치 (0~1)"},
            {"chipsEnabled","중심 파편 사용"},{"chipCount","중심 파편 수"},{"chipRadius","응축 반경 (m)"},{"chipSizeMin","파편 최소 크기 (m)"},{"chipSizeMax","파편 최대 크기 (m)"},{"chipHoldUntil","타격점 부착 유지 종료 (초)"},{"chipEjectEnd","방출 종료 (초)"},{"chipEjectDistance","방출 거리 (m)"},
            {"orbsEnabled","검은 구체 사용"},{"orbCount","구체 수"},{"orbRadiusMin","구체 최소 반지름 (m)"},{"orbRadiusMax","구체 최대 반지름 (m)"},{"orbSpawnRadius","구체 발생 반경 (m)"},{"orbAppearEnd","구체 등장 마감 (초)"},{"orbDrift","구체 이동 거리 (m)"},{"orbLife","구체 수명 (초)"},
            {"blackColor","검정 색"},{"rimColor","날카로운 외곽 색"},{"rimWidth","외곽 폭 (480 높이 기준 px)"},{"glowColor","붉은 발광 색"},{"glowRadius","발광 반경 (480 높이 기준 px)"},{"glowStrength","발광 세기"},
            {"negativeDuration","L0 첫 네거티브 지속 (초)"},{"reignitionNegative","L0 재점화 네거티브 전체 사용"},{"reignitionNegativeDuration","L0 재점화 네거티브 지속 (초)"},{"redGrade","L0 적색 화면 강도"},{"redGradeEnd","L0 적색 화면 종료 (초)"},{"radialBlur","L0 방사 블러 강도"},{"radialBlurEnd","L0 방사 블러 종료 (초)"},
        };

        static void Draw(SerializedProperty p)
        {
            string name = Names.TryGetValue(p.name, out var s) ? s : p.name.StartsWith("data[") ? "항목 " + p.name.Substring(5).TrimEnd(']') : p.name;
            if (p.isArray && p.propertyType != SerializedPropertyType.String)
            {
                p.isExpanded = EditorGUILayout.Foldout(p.isExpanded, name, true);
                if (!p.isExpanded) return;
                EditorGUI.indentLevel++;
                p.arraySize = Mathf.Max(0, EditorGUILayout.DelayedIntField("항목 수", p.arraySize));
                for (int i = 0; i < p.arraySize; i++) Draw(p.GetArrayElementAtIndex(i));
                EditorGUI.indentLevel--;
                return;
            }
            if (p.propertyType == SerializedPropertyType.Generic)
            {
                p.isExpanded = EditorGUILayout.Foldout(p.isExpanded, name, true);
                if (!p.isExpanded) return;
                EditorGUI.indentLevel++;
                var it = p.Copy();
                var end = p.GetEndProperty();
                bool enter = true;
                while (it.NextVisible(enter) && !SerializedProperty.EqualContents(it, end)) { Draw(it); enter = false; }
                EditorGUI.indentLevel--;
                return;
            }
            EditorGUILayout.PropertyField(p, new GUIContent(name), true);
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            var p = serializedObject.GetIterator();
            bool enter = true;
            while (p.NextVisible(enter)) { enter = false; if (p.name != "m_Script") Draw(p); }
            serializedObject.ApplyModifiedProperties();
            EditorGUILayout.HelpBox("CLAUDE-V1 독립 연구 후보 설정입니다. 기존 A–F 후보, G/P-CT, 실제 전투 REV1은 변경하지 않습니다. 구조를 바꾼 뒤에는 QA 창의 '설정 다시 읽기'를 누르세요.", MessageType.Info);
        }
    }
}
