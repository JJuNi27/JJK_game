using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    [Serializable]
    public sealed class BlackFlashMotionStroke
    {
        public string role;
        public bool enabled = true;
        public bool core;
        public bool anchored;
        [Min(0)] public float start;
        [Min(.002f)] public float extension;
        [Min(.002f)] public float retract;
        [Min(.004f)] public float end;
        [Range(.04f, 1)] public float initialLength;
        [Min(.004f)] public float thickness;
        public Vector3 drift;
        public CrackleKnot[] knots;
    }

    [Serializable]
    public sealed class BlackFlashContactLight
    {
        [Min(.01f)] public float size = 1.65f;
        [Min(0)] public float intensity = 2.65f;
        [ColorUsage(false, true)] public Color color = new Color(1, .89f, .81f);
        [Min(0)] public float start;
        [Min(0)] public float hold = .025f;
        [Min(.001f)] public float fade = .035f;
        public AnimationCurve sizeCurve = AnimationCurve.EaseInOut(0, .73f, 1, 1);
        public AnimationCurve fadeCurve = AnimationCurve.EaseInOut(0, 1, 1, 0);
    }

    [Serializable]
    public sealed class BlackFlashHaze
    {
        internal const float EmissionSpan = .041f;
        public Vector3 offset = new Vector3(.13f, -.18f, .32f);
        public Vector3 spread = new Vector3(.86f, .43f, .98f);
        [Min(.01f)] public float size = 1.95f;
        public Color color = new Color(.34f, .26f, .29f, 1);
        [Range(0, 1)] public float opacity = .44f;
        [Min(0)] public float speed = 3.1f;
        public Vector3 direction = new Vector3(.95f, .18f, .52f);
        [Min(0)] public float start = .073f;
        [Min(.001f)] public float lifetime = .32f;
    }

    public sealed class BlackFlashMotionProfile : ScriptableObject
    {
        public const string AssetPath = BlackFlashCohesionPreview.Folder + "Black Flash Motion Refinement QA.asset";
        public BlackFlashMotionStroke[] strokes = AuthoredStrokes();
        public AnimationCurve growth = new AnimationCurve(new Keyframe(0, 0, 0, 2.8f), new Keyframe(1, 1, 0, 0));
        public AnimationCurve deformation = AnimationCurve.EaseInOut(0, 0, 1, 1);
        public AnimationCurve recession = new AnimationCurve(new Keyframe(0, 0, 0, .42f), new Keyframe(1, 1, 1.9f, 0));
        public BlackFlashContactLight contact = new BlackFlashContactLight();
        public BlackFlashHaze haze = new BlackFlashHaze();

        public float Duration
        {
            get
            {
                float duration = Mathf.Max(.5f, contact.start + contact.hold + contact.fade,
                    haze.start + haze.lifetime + BlackFlashHaze.EmissionSpan);
                foreach (var stroke in strokes)
                    if (stroke != null && stroke.enabled)
                        duration = Mathf.Max(duration, stroke.end);
                return duration;
            }
        }

        static CrackleKnot K(float x, float y, float z, float width,
            float dx = 0, float dy = 0, float dz = 0, float roll = 0)
        {
            var position = new Vector3(x, y, z);
            return new CrackleKnot {
                initial = position, reformed = position + new Vector3(dx, dy, dz), width = width, roll = roll
            };
        }

        static BlackFlashMotionStroke Stroke(string role, bool core, bool anchored, float start, float growth,
            float retract, float end, float visible, float thickness, Vector3 drift, params CrackleKnot[] knots)
        {
            return new BlackFlashMotionStroke {
                role = role, core = core, anchored = anchored, start = start, extension = growth, retract = retract,
                end = end, initialLength = visible, thickness = thickness, drift = drift, knots = knots
            };
        }

        static BlackFlashMotionStroke[] AuthoredStrokes()
        {
            return new[] {
                Stroke("접촉점 앞층, 짧게 감기는 점화", true, true, .004f, .029f, .029f, .092f, .36f, .064f, Vector3.zero,
                    K(0, 0, 0, .048f), K(-.24f, -.12f, -.28f, .08f, -.04f, -.10f, -.04f),
                    K(-.58f, .06f, -.44f, .068f, -.06f, .12f, -.15f, 22),
                    K(-.43f, .35f, -.51f, .033f, .18f, .18f, -.16f),
                    K(-.12f, .46f, -.70f, .005f, .36f, .10f, -.27f)),
                Stroke("뒤층 안쪽 점화, 낮게 치고 올라오는 꺾임", true, false, .022f, .028f, .036f, .115f, .46f, .063f,
                    new Vector3(.20f, -.08f, .28f),
                    K(.29f, -.31f, .55f, .029f), K(.05f, -.49f, .70f, .094f, .02f, -.16f, .08f),
                    K(-.28f, -.23f, .94f, .065f, -.22f, -.12f, .01f),
                    K(-.33f, .26f, 1.05f, .003f, -.29f, -.19f, .18f)),
                Stroke("첫 방출, 접촉점에서 우측 앞층으로 뻗는 주획", false, true, .038f, .049f, .049f, .149f, .24f, .105f, Vector3.zero,
                    K(0, 0, 0, .069f), K(.26f, .07f, -.28f, .106f, -.03f, .08f, -.11f),
                    K(.64f, .32f, -.48f, .073f, .04f, .16f, -.16f, 24),
                    K(1.12f, .22f, -.78f, .156f, .30f, .36f, -.21f, 14),
                    K(1.54f, .43f, -1.22f, .059f, .53f, .37f, -.38f),
                    K(2.31f, .34f, -1.45f, .114f, .73f, .63f, -.56f, -17),
                    K(3.05f, .52f, -2.06f, .004f, .55f, 1.10f, -.68f)),
                Stroke("첫 방출 사이에서 위로 튀는 앞층 중심 재점화", true, false, .071f, .024f, .026f, .134f, .53f, .042f,
                    new Vector3(-.12f, .13f, -.16f),
                    K(.29f, .15f, -.83f, .032f), K(.12f, .36f, -.97f, .066f, -.12f, -.02f, -.12f),
                    K(.32f, .59f, -1.18f, .045f, -.13f, .16f, -.19f, 32),
                    K(.16f, .98f, -1.14f, .003f, -.51f, .22f, -.16f)),
                Stroke("둘째 방출, 뒤층에서 좌측 위로 휘는 독립 주획", false, false, .119f, .041f, .054f, .218f, .39f, .089f,
                    new Vector3(-.24f, .16f, .41f),
                    K(-.24f, .24f, .69f, .048f), K(-.52f, .45f, .99f, .109f, -.03f, .28f, .09f),
                    K(-.86f, .39f, 1.32f, .063f, -.34f, .27f, .22f, -17),
                    K(-1.29f, .75f, 1.53f, .162f, -.49f, .59f, .27f, 22),
                    K(-1.42f, 1.20f, 1.77f, .067f, -.58f, .55f, .30f),
                    K(-1.91f, 1.66f, 2.03f, .004f, -.86f, .36f, .49f)),
                Stroke("퇴장 중 낮은 앞층의 짧은 재점화", true, false, .169f, .024f, .030f, .226f, .53f, .051f,
                    new Vector3(.19f, -.13f, -.33f),
                    K(.36f, -.17f, -.57f, .039f), K(.66f, -.25f, -.88f, .077f, .14f, .01f, -.04f),
                    K(.75f, -.54f, -.76f, .033f, .17f, -.16f, -.15f, 25),
                    K(1.14f, -.69f, -1.03f, .004f, .28f, -.17f, -.24f)),
                Stroke("상부 후행 재점화, 짧은 비대칭 갈고리", false, false, .212f, .031f, .027f, .274f, .50f, .057f,
                    new Vector3(-.12f, .30f, .24f),
                    K(.09f, .60f, .36f, .032f), K(.31f, .94f, .59f, .079f, .05f, .12f, .08f, -30),
                    K(.10f, 1.23f, .88f, .06f, -.13f, .30f, .15f),
                    K(.45f, 1.61f, 1.19f, .004f, -.31f, .35f, .34f))
            };
        }

        public static BlackFlashMotionProfile Load() => AssetDatabase.LoadAssetAtPath<BlackFlashMotionProfile>(AssetPath);

        public static BlackFlashMotionProfile Prepare()
        {
            var existing = Load();
            if (existing != null)
                return existing;
            var profile = CreateInstance<BlackFlashMotionProfile>();
            AssetDatabase.CreateAsset(profile, AssetPath);
            AssetDatabase.SaveAssetIfDirty(profile);
            return profile;
        }
    }

    [CustomEditor(typeof(BlackFlashMotionProfile))]
    public sealed class BlackFlashMotionInspector : UnityEditor.Editor
    {
        static readonly Dictionary<string, string> Labels = new Dictionary<string, string> {
            ["strokes"] = "L7 파열 시간표와 경로", ["role"] = "역할", ["enabled"] = "사용",
            ["core"] = "중심 파열", ["anchored"] = "타격점에 루트 고정", ["start"] = "점화 / 발생 시각 (초)",
            ["extension"] = "방출 전개 시간 (초)", ["retract"] = "팁에서 루트까지 소거 시간 (초)",
            ["end"] = "완전 소멸 시각 (초)", ["initialLength"] = "최초 길이 비율", ["thickness"] = "입체 단면 반두께 (m)",
            ["drift"] = "독립 루트 이동량 (m)", ["knots"] = "경로 마디", ["initial"] = "초기 위치 (m)",
            ["reformed"] = "변형 도착 위치 (m)", ["width"] = "검은 획 반폭 (m)", ["roll"] = "단면 비틀림 (도)",
            ["growth"] = "팁 전개 곡선", ["deformation"] = "중간 경로 변형 곡선", ["recession"] = "외곽 우선 소거 곡선",
            ["contact"] = "L1 접촉광", ["size"] = "크기 (m)", ["intensity"] = "강도", ["color"] = "색상",
            ["hold"] = "최대 강도 유지 시간 (초)", ["fade"] = "소멸 시간 (초)", ["sizeCurve"] = "크기 변화 곡선",
            ["fadeCurve"] = "소멸 밝기 곡선", ["haze"] = "L5 연무", ["offset"] = "발생 위치 (m)",
            ["spread"] = "발생 범위 (m)", ["opacity"] = "불투명도", ["speed"] = "확산 속도 (m/s)",
            ["direction"] = "방출 방향", ["lifetime"] = "수명 (초)"
        };

        static void Draw(SerializedProperty property, string elementLabel = null)
        {
            var label = new GUIContent(elementLabel ?? Labels[property.name]);
            if (property.isArray && property.propertyType != SerializedPropertyType.String)
            {
                property.isExpanded = EditorGUILayout.Foldout(property.isExpanded, label, true);
                if (property.isExpanded)
                {
                    using (new EditorGUI.IndentLevelScope())
                    {
                        EditorGUILayout.PropertyField(property.FindPropertyRelative("Array.size"), new GUIContent("항목 수"));
                        for (int i = 0; i < property.arraySize; i++)
                            Draw(property.GetArrayElementAtIndex(i), $"항목 {i + 1}");
                    }
                }
                return;
            }
            if (property.propertyType != SerializedPropertyType.Generic)
            {
                EditorGUILayout.PropertyField(property, label);
                return;
            }

            property.isExpanded = EditorGUILayout.Foldout(property.isExpanded, label, true);
            if (!property.isExpanded)
                return;
            using (new EditorGUI.IndentLevelScope())
            {
                var child = property.Copy();
                var end = property.GetEndProperty();
                bool enter = true;
                while (child.NextVisible(enter) && !SerializedProperty.EqualContents(child, end))
                {
                    Draw(child);
                    enter = false;
                }
            }
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            var property = serializedObject.GetIterator();
            bool enter = true;
            while (property.NextVisible(enter))
            {
                if (property.name != "m_Script")
                    Draw(property);
                enter = false;
            }
            serializedObject.ApplyModifiedProperties();
        }
    }
}
