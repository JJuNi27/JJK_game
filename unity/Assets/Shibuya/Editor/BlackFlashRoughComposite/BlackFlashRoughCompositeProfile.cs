using System;
using UnityEditor;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    [Serializable] public sealed class RoughEnergyStroke
    {
        public Vector3 anchor;
        public Vector3[] points;
        public float start,end,grow,hold,length,width,brightness,travel,tip,breaks,phase;
    }
    public sealed class BlackFlashRoughCompositeProfile:ScriptableObject
    {
        public BlackFlashDirectionalProfile em;
        public Shader strokeShader,stageShader;
        [Range(0,5)]public int pressureCount=3;
        [Range(0,4)]public int dischargeCount=3;
        [Min(.05f)]public float pressureLength=1,pressureWidth=1,pressureBrightness=1;
        [Min(.05f)]public float dischargeLength=1,dischargeWidth=1,dischargeBrightness=1;
        [ColorUsage(true,true)]public Color pressureColor=new Color(2.4f,.035f,.012f,1),dischargeColor=new Color(4.0f,.015f,.028f,1);
        public Color darkColor=new Color(.028f,.001f,.004f,.90f);
        [Range(0,.3f)]public float dischargeBend=.08f;
        [Range(1,80)]public float dischargeMotion=32;
        [Range(0,.25f)]public float dischargeCoreGlow=.02f;
        public AnimationCurve pressureNarrow=new AnimationCurve(new Keyframe(0,.8f),new Keyframe(.2f,1),new Keyframe(1,0));
        public AnimationCurve pressureFade=new AnimationCurve(new Keyframe(0,1),new Keyframe(.35f,1),new Keyframe(1,0));
        public AnimationCurve dischargeNarrow=new AnimationCurve(new Keyframe(0,1),new Keyframe(.35f,.70f),new Keyframe(1,0));
        public AnimationCurve dischargeFade=new AnimationCurve(new Keyframe(0,1),new Keyframe(.4f,.75f),new Keyframe(1,0));
        public float stageDistance=6.5f,stageFieldOfView=60,stageFocusHeight=.15f;
        public RoughEnergyStroke[] pressure={
            P(new Vector3(.80f,.57f,.18f),.008f,.080f,.016f,3.15f,.028f,.55f,1),
            P(new Vector3(-.80f,-.38f,.27f),.015f,.095f,.020f,2.55f,.021f,.42f,2),
            P(new Vector3(.45f,.20f,-.85f),.025f,.105f,.014f,1.95f,.018f,.32f,3),
            P(new Vector3(-.50f,.70f,-.35f),.018f,.085f,.018f,1.45f,.014f,.25f,4),
            P(new Vector3(.22f,-.75f,.62f),.030f,.102f,.017f,1.25f,.012f,.22f,5)
        };
        public RoughEnergyStroke[] discharges={
            D(new Vector3(.30f,.35f,.12f),new[]{Vector3.zero,new Vector3(.28f,.27f,.10f),new Vector3(.50f,.18f,-.07f),new Vector3(.62f,.49f,.12f),new Vector3(.95f,.52f,.23f),new Vector3(1.15f,.82f,.05f),new Vector3(1.48f,.91f,.22f)},.105f,.455f,.065f,3.1f,.030f,.64f,.88f,1),
            D(new Vector3(-.45f,-.23f,.20f),new[]{Vector3.zero,new Vector3(-.27f,-.23f,-.12f),new Vector3(-.50f,-.18f,.05f),new Vector3(-.65f,-.45f,.22f),new Vector3(-1.0f,-.49f,.32f),new Vector3(-1.30f,-.71f,.18f)},.145f,.490f,.080f,2.65f,.025f,.30f,.72f,3),
            D(new Vector3(-.58f,.58f,-.32f),new[]{Vector3.zero,new Vector3(-.18f,.20f,.17f),new Vector3(-.32f,.15f,.34f),new Vector3(-.50f,.38f,.42f),new Vector3(-.70f,.36f,.53f)},.185f,.410f,.040f,1.25f,.019f,.85f,.92f,6),
            D(new Vector3(.42f,-.48f,-.28f),new[]{Vector3.zero,new Vector3(.12f,-.2f,-.12f),new Vector3(.32f,-.17f,-.15f),new Vector3(.50f,-.37f,-.05f)},.210f,.440f,.035f,1.0f,.017f,.5f,.88f,8)
        };
        static RoughEnergyStroke P(Vector3 direction,float start,float end,float grow,float length,float width,float travel,float phase)=>new RoughEnergyStroke{anchor=Vector3.zero,points=new[]{Vector3.zero,direction.normalized*.35f,direction.normalized},start=start,end=end,grow=grow,hold=0,length=length,width=width,brightness=1,travel=travel,tip=.9f,breaks=.3f,phase=phase};
        static RoughEnergyStroke D(Vector3 anchor,Vector3[] points,float start,float end,float hold,float length,float width,float tip,float breaks,float phase)=>new RoughEnergyStroke{anchor=anchor,points=points,start=start,end=end,grow=.016f,hold=hold,length=length,width=width,brightness=1,travel=.10f,tip=tip,breaks=breaks,phase=phase};
        static float Safe(float x,float min,float max,float fallback)=>Mathf.Clamp(float.IsFinite(x)?x:fallback,min,max);
        public void ValidateValues(){
            pressureCount=Mathf.Clamp(pressureCount,0,pressure==null?0:Mathf.Min(5,pressure.Length));dischargeCount=Mathf.Clamp(dischargeCount,0,discharges==null?0:Mathf.Min(4,discharges.Length));
            pressureLength=Safe(pressureLength,.05f,5,1);dischargeLength=Safe(dischargeLength,.05f,5,1);pressureWidth=Safe(pressureWidth,.05f,5,1);dischargeWidth=Safe(dischargeWidth,.05f,5,1);pressureBrightness=Safe(pressureBrightness,0,8,1);dischargeBrightness=Safe(dischargeBrightness,0,8,1);
            dischargeBend=Safe(dischargeBend,0,.3f,.08f);dischargeMotion=Safe(dischargeMotion,1,80,32);stageDistance=Safe(stageDistance,2,20,6.5f);stageFieldOfView=Safe(stageFieldOfView,25,90,60);stageFocusHeight=Safe(stageFocusHeight,-.5f,2,.15f);
            dischargeCoreGlow=Safe(dischargeCoreGlow,0,.25f,.02f);
            foreach(var array in new[]{pressure,discharges})if(array!=null)foreach(var s in array){
                if(s==null)continue;s.start=Safe(s.start,0,2,0);s.end=Safe(s.end,s.start+.01f,s.start+2,s.start+.1f);s.grow=Safe(s.grow,.001f,s.end-s.start,.016f);s.hold=Safe(s.hold,0,(s.end-s.start)*.9f,0);s.length=Safe(s.length,.05f,12,2);s.width=Safe(s.width,.001f,.30f,.02f);s.brightness=Safe(s.brightness,0,15,1);s.travel=Safe(s.travel,0,3,.1f);s.tip=Safe(s.tip,0,1,.6f);s.breaks=Safe(s.breaks,0,1,.8f);s.phase=Safe(s.phase,0,100,1);
                if(s.points==null||s.points.Length<2)s.points=new[]{Vector3.zero,Vector3.right};
                for(int i=0;i<s.points.Length;i++){var v=s.points[i];s.points[i]=new Vector3(Safe(v.x,-10,10,0),Safe(v.y,-10,10,0),Safe(v.z,-10,10,0));}
                float arc=0;for(int i=1;i<s.points.Length;i++)arc+=Vector3.Distance(s.points[i-1],s.points[i]);if(arc<.001f)s.points[s.points.Length-1]=s.points[0]+Vector3.right;
                var a=s.anchor;s.anchor=new Vector3(Safe(a.x,-5,5,0),Safe(a.y,-5,5,0),Safe(a.z,-5,5,0));
            }
            if(pressureNarrow==null||pressureNarrow.length<2)pressureNarrow=AnimationCurve.Linear(0,1,1,0);if(pressureFade==null||pressureFade.length<2)pressureFade=AnimationCurve.Linear(0,1,1,0);if(dischargeNarrow==null||dischargeNarrow.length<2)dischargeNarrow=AnimationCurve.Linear(0,1,1,0);if(dischargeFade==null||dischargeFade.length<2)dischargeFade=AnimationCurve.Linear(0,1,1,0);
            pressureColor=SafeColor(pressureColor);dischargeColor=SafeColor(dischargeColor);darkColor=SafeColor(darkColor);
        }
        static Color SafeColor(Color c)=>new Color(Safe(c.r,0,16,1),Safe(c.g,0,16,0),Safe(c.b,0,16,0),Safe(c.a,0,1,1));
        void OnValidate()=>ValidateValues();
    }
    [CustomEditor(typeof(BlackFlashRoughCompositeProfile)),CanEditMultipleObjects]
    public sealed class BlackFlashRoughCompositeInspector:UnityEditor.Editor
    {
        void Field(string name,string label)=>EditorGUILayout.PropertyField(serializedObject.FindProperty(name),new GUIContent(label),true);
        public override void OnInspectorGUI(){
            serializedObject.Update();EditorGUILayout.HelpBox("독립 QA · 모든 후보의 L2는 동일한 EM입니다. 최종 L3 또는 전체 완성형이 아닙니다.",MessageType.Info);
            string[] f={"em","strokeShader","stageShader","pressureCount","pressureLength","pressureWidth","pressureBrightness","pressureColor","pressureNarrow","pressureFade","dischargeCount","dischargeLength","dischargeWidth","dischargeBrightness","dischargeColor","darkColor","dischargeBend","dischargeMotion","dischargeNarrow","dischargeFade","stageDistance","stageFieldOfView","stageFocusHeight"};
            string[] l={"보호된 EM 설정","공간 획 셰이더","검수 배경 셰이더","L4 압력선 개수","L4 길이 배율","L4 두께 배율","L4 밝기 배율","L4 압력선 색","L4 폭 변화 곡선","L4 발광 소멸 곡선","L6 방전 개수","L6 길이 배율","L6 두께 배율","L6 밝기 배율","L6 붉은 방전 색","L6 어두운 중심 색","L6 형상 변화 크기","L6 형상 변화 속도","L6 폭 감소 곡선","L6 발광 소멸 곡선","도로 구도 카메라 거리","도로 구도 시야각","도로 구도 초점 높이"};
            for(int i=0;i<f.Length;i++)Field(f[i],l[i]);
            Field("dischargeCoreGlow","L6 중심부 발광 번짐");
            foreach(string name in new[]{"pressure","discharges"}){
                var array=serializedObject.FindProperty(name);bool after=name=="discharges";array.isExpanded=EditorGUILayout.Foldout(array.isExpanded,after?"L6 방전별 설정":"L4 압력선별 설정",true);
                if(!array.isExpanded)continue;
                EditorGUILayout.PropertyField(array.FindPropertyRelative("Array.size"),new GUIContent("설정 수"));
                for(int i=0;i<array.arraySize;i++){
                    var s=array.GetArrayElementAtIndex(i);s.isExpanded=EditorGUILayout.Foldout(s.isExpanded,(after?"방전 ":"압력선 ")+i,true);if(!s.isExpanded)continue;
                    string[] sf={"anchor","start","end","grow","hold","length","width","brightness","travel","tip","breaks","phase"};string[] sl={"접촉점 기준 시작 위치","시작 지연 (초)","소멸 시각 (초)","뻗는 기간 (초)","소멸 전 유지 시간 (초)","기준 경로 길이 (m)","기준 반두께 (m)","개별 밝기 배율","분출 이동 거리 (m)","끝 후퇴 강도","구간 끊김 강도","고정 위상"};
                    EditorGUI.indentLevel++;for(int j=0;j<sf.Length;j++){if(!after&&sf[j]=="hold")continue;EditorGUILayout.PropertyField(s.FindPropertyRelative(sf[j]),new GUIContent(sl[j]),true);}
                    var points=s.FindPropertyRelative("points");points.isExpanded=EditorGUILayout.Foldout(points.isExpanded,"3D 경로 제어점",true);if(points.isExpanded){EditorGUILayout.PropertyField(points.FindPropertyRelative("Array.size"),new GUIContent("제어점 수"));for(int j=0;j<points.arraySize;j++)EditorGUILayout.PropertyField(points.GetArrayElementAtIndex(j),new GUIContent("제어점 "+j));}EditorGUI.indentLevel--;
                }
            }
            serializedObject.ApplyModifiedProperties();
        }
    }
}
