using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace JJKGame.Shibuya.EditorTools {
    public enum CohesionRole { Connected, Independent }
    [Serializable] public sealed class CohesionCore {
        public string role;
        public bool enabled=true;
        public int parentLong=-1;
        public float start,rise=.008f,holdUntil,reformUntil,end;
        public float thickness=.045f;
        public CrackleKnot[] knots;
    }
    public sealed class BlackFlashCohesionProfile:ScriptableObject {
        public BlackFlashCrackleProfile current;
        public Shader connectedMask,compositeShader;
        public CohesionRole[] longRoles={CohesionRole.Connected,CohesionRole.Connected,CohesionRole.Independent,CohesionRole.Independent,CohesionRole.Independent};
        public CohesionCore[] cores;
        [Range(1,8)] public int maxActiveCore=4;
        [Min(.1f)] public float coreRadius=.85f;
        [Range(.2f,2)] public float coreWidth=1,coreDepth=1;
        [Min(.005f)] public float outburstDuration=.038f;
        [Range(.1f,1)] public float outburstInitialLength=.42f;
        [Range(0,.03f)] public float dynamicStagger=.008f;
        [Range(0,.6f)] public float reignitionTravel=.28f;
        [Range(1,2)] public float inspectionMargin=1.55f;
        static CrackleKnot K(float x,float y,float z,float w,float dx=0,float dy=0,float dz=0)=>new CrackleKnot{initial=new Vector3(x,y,z),reformed=new Vector3(x+dx,y+dy,z+dz),width=w};
        public void Defaults(){cores=new[]{
            new CohesionCore{role="타격점→좌상 방출의 연결근",parentLong=0,start=.012f,holdUntil=.058f,reformUntil=.080f,end=.155f,knots=new[]{K(-.04f,.04f,-.24f,.035f),K(-.22f,.18f,-.4f,.07f,.04f,.06f),K(-.12f,.38f,-.55f,.035f,-.07f,-.03f),K(-.54f,.53f,-.64f,.035f)}},
            new CohesionCore{role="뒤층의 짧은 교차 파열",start=.019f,holdUntil=.054f,reformUntil=.076f,end=.120f,knots=new[]{K(.08f,-.12f,.75f,.025f),K(.41f,.12f,.62f,.065f,-.10f,.09f,.10f),K(.15f,.42f,.94f,.025f,.14f,-.05f,-.08f),K(-.38f,.65f,.65f,.002f,.16f,.05f)}},
            new CohesionCore{role="타격점→하우 방출의 연결근",parentLong=1,start=.035f,holdUntil=.090f,reformUntil=.115f,end=.190f,knots=new[]{K(.08f,-.04f,.12f,.025f),K(.18f,-.31f,.45f,.07f,-.03f,.04f),K(.38f,-.22f,.61f,.032f,.04f,-.04f),K(.54f,-.6f,.75f,.025f)}},
            new CohesionCore{role="중심 뒤편의 후행 재점화",start=.104f,holdUntil=.145f,reformUntil=.170f,end=.220f,knots=new[]{K(-.16f,.06f,-.40f,.024f),K(.10f,.25f,-.60f,.065f,-.11f,-.04f,.06f),K(-.25f,.47f,-.45f,.024f,.09f,.03f,-.06f),K(.18f,.60f,-.25f,.002f,-.14f,.12f)}}
        };}
        public void ValidateValues(){maxActiveCore=Mathf.Clamp(maxActiveCore,1,8);coreRadius=Mathf.Clamp(coreRadius,.2f,1.5f);coreWidth=Mathf.Clamp(coreWidth,.2f,2);coreDepth=Mathf.Clamp(coreDepth,.2f,2);outburstDuration=Mathf.Clamp(outburstDuration,.005f,.12f);outburstInitialLength=Mathf.Clamp(outburstInitialLength,.1f,1);dynamicStagger=Mathf.Clamp(dynamicStagger,0,.03f);reignitionTravel=Mathf.Clamp(reignitionTravel,0,.6f);inspectionMargin=Mathf.Clamp(inspectionMargin,1,2);}
        void OnValidate()=>ValidateValues();
    }
    [CustomEditor(typeof(BlackFlashCohesionProfile)),CanEditMultipleObjects]
    public sealed class BlackFlashCohesionInspector:UnityEditor.Editor {
        static readonly Dictionary<string,string> Names=new Dictionary<string,string>{{"current","보존 CURRENT-DEPTH 설정"},{"connectedMask","연결형 외곽 우선 소거 셰이더"},{"compositeShader","연결근·독립 파열 합성 셰이더"},{"longRoles","기존 장획의 역할 분류"},{"cores","중심부 파열 설계"},{"role","역할"},{"enabled","사용"},{"parentLong","연결할 장획 번호 (-1은 독립)"},{"start","점화 시각"},{"rise","점화 전개 시간"},{"holdUntil","초기 포즈 유지 종료"},{"reformUntil","재구성 완료 시각"},{"end","소멸 종료 시각"},{"thickness","실제 두께 (m)"},{"knots","설계한 파열 마디"},{"maxActiveCore","동시 중심 파열 상한"},{"coreRadius","중심 파열 가로·세로 반경 (m)"},{"coreWidth","중심 파열 폭 배율"},{"coreDepth","중심 파열 깊이 분포 배율"},{"outburstDuration","연결형 방출 전개 시간"},{"outburstInitialLength","연결형 방출 초기 길이 비율"},{"dynamicStagger","종합 후보 점화 시차"},{"reignitionTravel","종합 후보 독립 재점화 이동 (m)"},{"inspectionMargin","검수 거리 여백 배율"}};
        static void Draw(SerializedProperty p){if(p.propertyType==SerializedPropertyType.Enum){p.enumValueIndex=EditorGUILayout.Popup("파열 역할",p.enumValueIndex,new[]{"연결형 방출","독립 재점화"});return;}string name=Names.TryGetValue(p.name,out var s)?s:p.name.StartsWith("data[")?"항목 "+p.name.Substring(5).TrimEnd(']'):null;if(name==null){BlackFlashCrackleInspector.Draw(p);return;}
            if(p.isArray&&p.propertyType!=SerializedPropertyType.String){p.isExpanded=EditorGUILayout.Foldout(p.isExpanded,name,true);if(p.isExpanded){EditorGUI.indentLevel++;p.arraySize=Mathf.Max(0,EditorGUILayout.IntField("항목 수",p.arraySize));for(int i=0;i<p.arraySize;i++)Draw(p.GetArrayElementAtIndex(i));EditorGUI.indentLevel--;}return;}
            if(p.propertyType==SerializedPropertyType.Generic){p.isExpanded=EditorGUILayout.Foldout(p.isExpanded,name,true);if(p.isExpanded){EditorGUI.indentLevel++;var it=p.Copy();var end=p.GetEndProperty();bool enter=true;while(it.NextVisible(enter)&&!SerializedProperty.EqualContents(it,end)){Draw(it);enter=false;}EditorGUI.indentLevel--;}return;}
            EditorGUILayout.PropertyField(p,new GUIContent(name),true);
        }
        public override void OnInspectorGUI(){serializedObject.Update();var p=serializedObject.GetIterator();bool enter=true;while(p.NextVisible(enter)){enter=false;if(p.name!="m_Script")Draw(p);}serializedObject.ApplyModifiedProperties();EditorGUILayout.HelpBox("독립 L7 후보만 조절합니다. 기존 G/L4/CURRENT 원본과 실제 전투는 변경하지 않습니다. 장획 값은 기존 프로필을 읽어 재사용합니다.",MessageType.Info);}
    }
}
