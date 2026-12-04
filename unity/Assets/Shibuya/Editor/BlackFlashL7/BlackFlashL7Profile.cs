using System;
using UnityEngine;
using UnityEditor;

namespace JJKGame.Shibuya.EditorTools {
    public enum L7BaselineL4 { LiteCT, PressureCT, OriginalLite }
    [Serializable]public sealed class L7RuptureSet {
        public string role;
        public int firstStroke,secondStroke=-1;
        public float start=.045f,duration=.11f;
        public Vector3 offset,rotation,scale=Vector3.one;
        public float tick=.016f,sectionShift=.08f,bendDegrees=18,gapWidth=.023f,gapTravel=.08f;
        public int blinkEvery,phaseOffset;
        public float rimScale=.72f,rimBrightness=.9f,glowScale=.65f,glowStrength=.65f;
    }
    public sealed class BlackFlashL7Profile:ScriptableObject {
        public BlackFlashPressureVisibilityProfile baseline;
        public L7BaselineL4 baselineL4=L7BaselineL4.PressureCT;
        public Shader maskShader,compositeShader;
        public int seed=417701;
        public float inspectionMargin=1.35f;
        public float templateAge=.055f,depthTolerance=.001f;
        public L7RuptureSet[] sets={
            new L7RuptureSet{role="A · 비스듬히 교차하는 긴 파열",firstStroke=0,secondStroke=2,start=.045f,duration=.11f,offset=new Vector3(.38f,.24f,.28f),rotation=new Vector3(26,32,57),scale=new Vector3(.78f,.60f,.8f),phaseOffset=1},
            new L7RuptureSet{role="B · 뒤쪽에서 끊어지는 짧은 파열",firstStroke=1,secondStroke=3,start=.073f,duration=.092f,offset=new Vector3(-.36f,-.24f,.84f),rotation=new Vector3(-35,-48,-48),scale=new Vector3(.52f,.57f,.66f),tick=.014f,sectionShift=.11f,bendDegrees=22,gapWidth=.032f,blinkEvery=4,phaseOffset=2,rimScale=.64f,glowStrength=.5f},
            new L7RuptureSet{role="C · 뒤늦게 남는 가는 깊이 방전",firstStroke=0,secondStroke=-1,start=.112f,duration=.095f,offset=new Vector3(.36f,-.22f,-.64f),rotation=new Vector3(18,78,-22),scale=new Vector3(.78f,.30f,.58f),tick=.012f,sectionShift=.10f,bendDegrees=24,gapWidth=.030f,blinkEvery=5,phaseOffset=1,rimScale=.58f,glowScale=.5f,glowStrength=.5f}
        };
        public void ValidateValues(){inspectionMargin=F(inspectionMargin,1,1.6f,1.35f);templateAge=F(templateAge,.025f,.09f,.055f);depthTolerance=F(depthTolerance,.00001f,.004f,.001f);seed=Mathf.Clamp(seed,1,999999);if(sets!=null)foreach(var a in sets)if(a!=null){a.firstStroke=Mathf.Clamp(a.firstStroke,0,4);a.secondStroke=Mathf.Clamp(a.secondStroke,-1,4);a.start=F(a.start,.025f,.18f,.045f);a.duration=F(a.duration,.04f,.16f,.1f);a.tick=F(a.tick,.008f,.04f,.016f);a.sectionShift=F(a.sectionShift,0,.25f,.08f);a.bendDegrees=F(a.bendDegrees,0,40,18);a.gapWidth=F(a.gapWidth,0,.06f,.023f);a.gapTravel=F(a.gapTravel,0,.18f,.08f);a.blinkEvery=Mathf.Clamp(a.blinkEvery,0,8);a.phaseOffset=Mathf.Clamp(a.phaseOffset,0,20);a.rimScale=F(a.rimScale,.3f,1,.72f);a.rimBrightness=F(a.rimBrightness,0,1.5f,.9f);a.glowScale=F(a.glowScale,.2f,1,.65f);a.glowStrength=F(a.glowStrength,0,1.2f,.65f);a.offset=Safe(a.offset,-1,1);a.rotation=Safe(a.rotation,-180,180);a.scale=Safe(a.scale,.15f,1.2f);}}
        static float F(float x,float lo,float hi,float d)=>Mathf.Clamp(float.IsFinite(x)?x:d,lo,hi);
        static Vector3 Safe(Vector3 v,float lo,float hi)=>new Vector3(F(v.x,lo,hi,lo),F(v.y,lo,hi,lo),F(v.z,lo,hi,lo));
        void OnValidate()=>ValidateValues();
    }
    [CustomEditor(typeof(BlackFlashL7Profile)),CanEditMultipleObjects]public sealed class BlackFlashL7Inspector:UnityEditor.Editor {
        public override void OnInspectorGUI(){serializedObject.Update();EditorGUILayout.HelpBox("G·L4 원본은 참조만 합니다. A/B/C는 기존 입체 원형의 일부 획을 재사용하는 추가 파열이며 실제 전투에는 연결하지 않습니다.",MessageType.Info);
            foreach(var pair in new[]{new[]{"baseline","보존된 G·L4 기준 설정"},new[]{"maskShader","세트 식별·깊이 셰이더"},new[]{"compositeShader","깊이 기반 세트 외곽 셰이더"},new[]{"seed","고정 파열 시드"},new[]{"templateAge","원형 채취 시각 (초)"},new[]{"inspectionMargin","넓은 검수 구도의 거리 배율"},new[]{"depthTolerance","가림 깊이 오차 (정규화 깊이)"}})EditorGUILayout.PropertyField(serializedObject.FindProperty(pair[0]),new GUIContent(pair[1]),true);
            var b=serializedObject.FindProperty("baselineL4");var br=EditorGUILayout.GetControlRect();var bl=new GUIContent("BASE의 L4");EditorGUI.BeginProperty(br,bl,b);b.enumValueIndex=EditorGUI.Popup(br,bl.text,b.enumValueIndex,new[]{"DP-Lite-CT · 최신 풍압+약한 속도선","P-CT · 최신 풍압만","DP-Lite · 가시성 개선 전"});EditorGUI.EndProperty();
            var a=serializedObject.FindProperty("sets");a.isExpanded=EditorGUILayout.Foldout(a.isExpanded,"추가 파열 세트 A/B/C",true);if(a.isExpanded)for(int i=0;i<a.arraySize;i++)EditorGUILayout.PropertyField(a.GetArrayElementAtIndex(i),new GUIContent("보조 세트 "+(char)('A'+i)),true);serializedObject.ApplyModifiedProperties();}
    }
    [CustomPropertyDrawer(typeof(L7RuptureSet))]public sealed class L7SetDrawer:PropertyDrawer {
        static readonly string[] Fields={"role","firstStroke","secondStroke","start","duration","offset","rotation","scale","tick","sectionShift","bendDegrees","gapWidth","gapTravel","blinkEvery","phaseOffset","rimScale","rimBrightness","glowScale","glowStrength"};
        static readonly string[] Labels={"파열 역할","첫 원형 획 번호 (0~4)","둘째 원형 획 번호 (-1=없음)","점화 시작 (초)","지속 시간 (초)","타격 기준 위치·깊이 (m)","기본 방향 (도)","길이·폭·깊이 배율","불연속 변화 간격 (초)","획 구간별 위치 변화 (m)","획 중간 꺾임 (도)","절단 폭 (정규화 길이)","절단 위치 변화","주기적 소등 간격 (0=없음)","점화·절단 위상","메인 대비 외곽 폭","붉은 외곽 밝기 배율","메인 대비 후광 반경","붉은 후광 강도 배율"};
        public override float GetPropertyHeight(SerializedProperty p,GUIContent l)=>(p.isExpanded?Fields.Length+1:1)*(EditorGUIUtility.singleLineHeight+2);
        public override void OnGUI(Rect r,SerializedProperty p,GUIContent l){EditorGUI.BeginProperty(r,l,p);r.height=EditorGUIUtility.singleLineHeight;p.isExpanded=EditorGUI.Foldout(r,p.isExpanded,l,true);if(p.isExpanded){EditorGUI.indentLevel++;for(int i=0;i<Fields.Length;i++){r.y+=r.height+2;EditorGUI.PropertyField(r,p.FindPropertyRelative(Fields[i]),new GUIContent(Labels[i]),true);}EditorGUI.indentLevel--;}EditorGUI.EndProperty();}
    }
}
