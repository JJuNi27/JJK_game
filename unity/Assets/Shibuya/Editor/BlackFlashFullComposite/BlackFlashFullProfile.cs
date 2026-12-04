using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    [Serializable]
    public sealed class FullFlashBeat
    {
        [Min(0)] public float start;
        [Min(.01f)] public float lifetime;
        [Range(0, 3)] public float strength = 1;
        [Range(.25f, 2.5f)] public float size = 1;

        public FullFlashBeat(float start, float lifetime) { this.start = start; this.lifetime = lifetime; }
        public float End => start + lifetime;
        public bool Active(float t) => strength > 0 && t >= start && t < End;
        public float Phase(float t) => Mathf.InverseLerp(start, End, t);
        public float At(float t, float authoredEnd) => Phase(t) * authoredEnd;
    }

    public sealed class BlackFlashFullProfile : ScriptableObject
    {
        public const string Folder = "Assets/Shibuya/Editor/BlackFlashFullComposite/";
        public const string Path = Folder + "Black Flash Full Composite V1 QA.asset";

        [Range(.5f, 1.5f)] public float size = 1;
        [Min(.3f)] public float playback = 1.1f;
        public int seed = 417701;
        public FullFlashBeat l0 = new FullFlashBeat(0, .245f);
        public FullFlashBeat l1 = new FullFlashBeat(.004f, .079f);
        public FullFlashBeat l2 = new FullFlashBeat(0, .28f);
        public FullFlashBeat l3 = new FullFlashBeat(0, .28f);
        public FullFlashBeat l4 = new FullFlashBeat(.019f, .27f);
        public FullFlashBeat l5 = new FullFlashBeat(.025f, .64f);
        public FullFlashBeat l6 = new FullFlashBeat(.17f, .30f);
        public FullFlashBeat l7 = new FullFlashBeat(0, .41f) {size=1.16f};

        [Range(0, .1f)] public float monochrome = .055f;
        [Range(0, 1)] public float contrast = .90f;
        [Range(0, 1)] public float colorWash = .48f;
        [Range(0, .09f)] public float distortion = .041f;
        [Range(0, .13f)] public float radialBlur = .075f;
        [ColorUsage(false, true)] public Color contactColor = new Color(1, .89f, .82f);
        [ColorUsage(false, true)] public Color rimColor = new Color(1.4f, .036f, .075f);
        [ColorUsage(false, true)] public Color glowColor = new Color(.65f, .012f, .023f);
        [ColorUsage(false, true)] public Color arcColor = new Color(3.3f, .11f, .18f);
        [Range(0, .075f)] public float poseStep = .025f;
        [Range(0, 50)] public int debrisCount = 24;
        [Range(0, .26f)] public float debrisHold = .078f;
        [Range(.2f, 12)] public float debrisSpeed = 5.3f;
        [Range(.01f, .28f)] public float debrisSize = .102f;
        [Range(0, 1)] public float dustOpacity = .38f;
        [Range(0, 1)] public float smokeOpacity = .43f;
        [Min(.1f)] public float dustSize = 1.85f;
        [Min(.1f)] public float smokeSize = 2.6f;
        [Min(0)] public float smokeSpeed = 3.7f;
        public Color dustColor = new Color(.44f, .28f, .24f);
        public Color smokeColor = new Color(.29f, .19f, .22f);
        [Range(.006f, .13f)] public float arcWidth = .041f;
        [Range(1, 3)] public int arcCount = 3;
        public BlackFlashMotionStroke[] ruptures = CreateRuptures();

        public float Duration => Mathf.Max(playback,l0.End,l1.End,l2.End,l3.End,l4.End,l5.End,l6.End,l7.End);
        internal FullFlashBeat Beat(int index) => index switch { 0=>l0, 1=>l1, 2=>l2, 3=>l3, 4=>l4, 5=>l5, 6=>l6, _=>l7 };

        static CrackleKnot K(float x,float y,float z,float width,float dx=0,float dy=0,float dz=0,float roll=0)
        {
            var p = new Vector3(x,y,z);
            return new CrackleKnot { initial=p, reformed=p+new Vector3(dx,dy,dz), width=width, roll=roll };
        }

        static BlackFlashMotionStroke Stroke(string role, bool core, bool anchored, float start, float grow, float end,
            float retract, float length, float thickness, Vector3 drift, params CrackleKnot[] knots)
        {
            return new BlackFlashMotionStroke { role=role, core=core, anchored=anchored, start=start, extension=grow,
                end=end, retract=retract, initialLength=length, thickness=thickness, drift=drift, knots=knots };
        }

        static BlackFlashMotionStroke[] CreateRuptures() => new[] {
            Stroke("접촉근 · 앞층을 감는 어깨",true,true,.004f,.029f,.155f,.045f,.35f,.13f,Vector3.zero,
                K(0,0,0,.12f),K(-.33f,-.21f,-.25f,.20f,-.11f,-.04f,-.16f),K(-.92f,-.14f,-.68f,.19f,.09f,.17f,-.18f,22),
                K(-.73f,.30f,-1.04f,.11f,.22f,.26f,.01f),K(-.13f,.43f,-1.30f,.007f,.28f,.32f,-.30f)),
            Stroke("접촉근 · 뒤층의 짧은 받침",true,false,.019f,.034f,.137f,.052f,.34f,.12f,new Vector3(.05f,-.08f,.17f),
                K(.22f,-.18f,.48f,.10f),K(.77f,-.46f,.74f,.23f,-.16f,-.30f,.13f,33),
                K(.51f,-.77f,1.26f,.08f,-.16f,-.17f,.36f),K(-.32f,-.92f,1.55f,.007f,-.42f,.03f,.44f)),
            Stroke("첫 중량 파열 · 낮은 우측과 전방으로 방출",false,true,.031f,.073f,.192f,.061f,.28f,.22f,Vector3.zero,
                K(0,0,0,.13f),K(.54f,.09f,-.45f,.23f,-.16f,.12f,-.18f),K(1.24f,-.03f,-.81f,.34f,.08f,.23f,-.17f,31),
                K(2.05f,.16f,-1.48f,.43f,.30f,.38f,-.40f,17),K(2.61f,.30f,-1.70f,.10f,.47f,.58f,-.56f),
                K(3.52f,.41f,-2.40f,.025f,.46f,.86f,-.56f),K(4.16f,.61f,-2.95f,.004f,.60f,.96f,-.61f)),
            Stroke("엇박 중심 재점화 · 상단 앞층",true,false,.076f,.024f,.159f,.041f,.56f,.08f,new Vector3(.07f,.12f,-.23f),
                K(.13f,.34f,-.73f,.06f),K(-.32f,.88f,-1.00f,.19f,-.39f,.11f,-.26f,-27),
                K(-.25f,1.13f,-1.35f,.08f,-.44f,.27f,-.33f),K(-.68f,1.56f,-1.78f,.006f,-.53f,.22f,-.37f)),
            Stroke("둘째 중량 파열 · 왼쪽과 후방을 찢는 축 교체",false,false,.135f,.060f,.304f,.067f,.36f,.19f,new Vector3(-.14f,.11f,.24f),
                K(-.35f,.16f,.58f,.09f),K(-.86f,.22f,1.25f,.19f,-.12f,.23f,.22f,-18),K(-1.59f,.26f,1.88f,.39f,-.29f,.43f,.31f,20),
                K(-1.81f,.66f,2.54f,.26f,-.43f,.50f,.43f),K(-2.88f,.94f,3.21f,.15f,-.56f,.59f,.47f),
                K(-3.64f,1.54f,3.79f,.004f,-.37f,.80f,.57f)),
            Stroke("후행 파열 · 낮은 옆면에서 짧게 방출",false,false,.229f,.045f,.386f,.072f,.37f,.11f,new Vector3(.38f,-.04f,-.31f),
                K(.33f,-.30f,-.34f,.07f),K(.82f,-.64f,-.86f,.23f,.24f,-.08f,.18f),K(1.47f,-.68f,-1.27f,.09f,.37f,.04f,.08f),
                K(1.86f,-1.14f,-1.78f,.12f,.55f,.27f,-.22f,41),K(2.59f,-1.28f,-2.04f,.004f,.67f,.39f,-.30f)),
            Stroke("첫 방출을 받치는 위쪽 뒤층 갈고리",true,false,.049f,.037f,.151f,.040f,.34f,.13f,new Vector3(-.08f,.08f,.16f),
                K(-.06f,.30f,.38f,.07f),K(-.41f,.64f,.86f,.25f,-.31f,.07f,.08f,30),
                K(-1.09f,.67f,1.35f,.12f,-.13f,.34f,.24f),K(-1.49f,1.18f,1.69f,.18f,-.29f,.40f,.34f),
                K(-2.34f,1.44f,1.95f,.004f,-.20f,.48f,.49f)),
            Stroke("둘째 방출과 엇갈리는 앞층 갈래",false,false,.158f,.031f,.234f,.034f,.43f,.12f,new Vector3(.12f,-.08f,-.18f),
                K(.35f,.36f,-.48f,.07f),K(.87f,.51f,-.84f,.24f,.13f,.25f,-.16f,28),
                K(1.27f,.91f,-1.29f,.09f,.27f,.24f,-.25f),K(1.91f,1.43f,-1.55f,.004f,.31f,.30f,-.43f))
        };

        public static BlackFlashFullProfile Load() => AssetDatabase.LoadAssetAtPath<BlackFlashFullProfile>(Path);
        public static BlackFlashFullProfile Prepare()
        {
            var current = Load();
            if (current != null) return current;
            var fresh = CreateInstance<BlackFlashFullProfile>();
            AssetDatabase.CreateAsset(fresh, Path);
            AssetDatabase.SaveAssetIfDirty(fresh);
            return fresh;
        }
    }

    [CustomEditor(typeof(BlackFlashFullProfile))]
    public sealed class BlackFlashFullInspector : UnityEditor.Editor
    {
        static readonly Dictionary<string,string> Labels = new Dictionary<string,string> {
            ["size"]="크기 배율",["playback"]="전체 재생 길이 (초)",["seed"]="비교 시드",
            ["l0"]="L0 화면 임팩트",["l1"]="L1 접촉광",["l2"]="L2 G 검은 본체",["l3"]="L3 G 외곽·후광",
            ["l4"]="L4 P-CT 풍압",["l5"]="L5 파편·먼지·연무",["l6"]="L6 붉은 잔류 방전",["l7"]="L7 중심 응축·방출",
            ["start"]="시작 (초)",["lifetime"]="레이어 수명 (초)",["strength"]="강도 배율",
            ["monochrome"]="흑백 충격 길이 (초)",["contrast"]="흑백 강도",["colorWash"]="붉은 색 보정 강도",
            ["distortion"]="국소 화면 왜곡 강도",["radialBlur"]="방사 블러 강도",
            ["contactColor"]="접촉광 색",["rimColor"]="L7 외곽 색",["glowColor"]="L7 후광 색",["arcColor"]="잔류 방전 색",
            ["poseStep"]="주획 포즈 유지 간격 (초, 0은 연속)",["debrisCount"]="검은 파편 수",["debrisHold"]="중심에 붙어 있는 시간 (초)",
            ["debrisSpeed"]="파편 방출 속도 (m/s)",["debrisSize"]="파편 반경 (m)",["dustOpacity"]="먼지 불투명도",
            ["smokeOpacity"]="연무 불투명도",["dustSize"]="먼지 크기 (m)",["smokeSize"]="연무 크기 (m)",["smokeSpeed"]="연무 확산 속도 (m/s)",
            ["dustColor"]="먼지 색",["smokeColor"]="연무 색",["arcWidth"]="잔류 방전 폭 (m)",["arcCount"]="방전 사건 수",
            ["ruptures"]="L7 파열 시간표와 경로",["role"]="역할",["enabled"]="사용",["core"]="중심 획",
            ["anchored"]="타격점 고정",["extension"]="팁 전개 시간 (초)",["retract"]="외곽 소거 시간 (초)",["end"]="종료 (초)",
            ["initialLength"]="최초 팁 길이 비율",["thickness"]="반두께 (m)",["drift"]="독립 루트 이동 (m)",
            ["knots"]="경로 마디",["initial"]="마디 시작 위치 (m)",["reformed"]="마디 변형 위치 (m)",["width"]="반폭 (m)",["roll"]="단면 회전 (도)"
        };

        static void Draw(SerializedProperty p, string element = null)
        {
            var label = new GUIContent(element ?? Labels[p.name]);
            if (p.isArray && p.propertyType != SerializedPropertyType.String)
            {
                p.isExpanded = EditorGUILayout.Foldout(p.isExpanded,label,true);
                if (!p.isExpanded) return;
                using var indent = new EditorGUI.IndentLevelScope();
                EditorGUILayout.PropertyField(p.FindPropertyRelative("Array.size"),new GUIContent("항목 수"));
                for (int i=0;i<p.arraySize;i++) Draw(p.GetArrayElementAtIndex(i),$"항목 {i+1}");
                return;
            }
            if (p.propertyType != SerializedPropertyType.Generic) { EditorGUILayout.PropertyField(p,label); return; }
            p.isExpanded = EditorGUILayout.Foldout(p.isExpanded,label,true);
            if (!p.isExpanded) return;
            using var scope = new EditorGUI.IndentLevelScope();
            var child = p.Copy();
            var end = p.GetEndProperty();
            bool enter = true;
            while (child.NextVisible(enter) && !SerializedProperty.EqualContents(child,end)) { Draw(child); enter=false; }
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            var p=serializedObject.GetIterator();
            bool enter=true;
            while (p.NextVisible(enter)) { if (p.name!="m_Script") Draw(p); enter=false; }
            serializedObject.ApplyModifiedProperties();
            EditorGUILayout.HelpBox("타이밍과 경로 값을 수정한 뒤 프리뷰 창에서 설정 다시 읽기를 누르세요.",MessageType.Info);
        }
    }
}
