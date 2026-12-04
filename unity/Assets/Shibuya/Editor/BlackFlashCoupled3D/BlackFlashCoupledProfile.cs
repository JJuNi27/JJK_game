using System;
using UnityEditor;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    [Serializable]public sealed class CoupledFlowPart
    {
        [Range(0,2)]public int role;
        public float delay,duration=1,phase;
        public Vector3 direction,angles;
    }
    public sealed class BlackFlashCoupledProfile:ScriptableObject
    {
        public GameObject model;
        public BlackFlashDirectionalProfile oldEM;
        public BlackFlashRoughCompositeProfile context;
        public Shader blackShader,edgeShader;
        [Min(.1f)]public float size=1,flowWidth=1,strokeLength=1,depth=1,birthSpeed=1;
        [Range(0,.5f)]public float flutter=.16f;
        [Range(5,100)]public float flutterRate=47;
        public float peak=.040f,tearStart=.045f,outerStart=.075f,outerDuration=.160f,coreDelay=.105f,coreDuration=.075f,life=.320f;
        [Range(0,.15f)]public float noise=.045f;
        [Range(0,.12f)]public float crack=.024f;
        public Color blackColor=new Color(.002f,.001f,.003f,1);
        [ColorUsage(true,true)]public Color redColor=new Color(3.5f,.006f,.020f,1);
        [Range(.005f,.45f)]public float edgeWidth=.065f;
        [Range(0,8)]public float brightness=1.4f;
        [Range(0,1)]public float irregularity=.75f,coverage=1,rim=.10f;
        [Range(0,2)]public int arcCount=2;
        [Range(.1f,2)]public float arcLength=1;
        [Range(0,.4f)]public float arcFlutter=.16f;
        [Range(0,1)]public float arcFlicker=.55f;
        public float arcDelay=.016f,arcTail=.035f;
        public AnimationCurve birth=new AnimationCurve(new Keyframe(0,0),new Keyframe(.15f,.65f),new Keyframe(.5f,.97f),new Keyframe(1,1));
        public CoupledFlowPart[] parts={
            Part(0,0,.95f,new Vector3(.18f,.12f,.06f),1),Part(0,.004f,1.10f,new Vector3(-.15f,-.08f,.10f),3),Part(0,.008f,1,new Vector3(-.08f,-.15f,-.18f),5),
            Part(1,.006f,.80f,new Vector3(.25f,.32f,-.16f),7),Part(1,.012f,1.20f,new Vector3(-.32f,-.15f,.28f),9),
            Part(2,.015f,.70f,new Vector3(.85f,.50f,.35f),11),Part(2,.022f,.90f,new Vector3(-.70f,.35f,.45f),13)
        };
        static CoupledFlowPart Part(int role,float delay,float duration,Vector3 direction,float phase)=>new CoupledFlowPart{role=role,delay=delay,duration=duration,direction=direction,phase=phase};
        static float Safe(float x,float min,float max,float fallback)=>Mathf.Clamp(float.IsFinite(x)?x:fallback,min,max);
        public void ValidateValues(){
            size=Safe(size,.1f,3,1);flowWidth=Safe(flowWidth,.2f,2,1);strokeLength=Safe(strokeLength,.2f,2,1);depth=Safe(depth,.2f,3,1);birthSpeed=Safe(birthSpeed,.2f,4,1);flutter=Safe(flutter,0,.5f,.16f);flutterRate=Safe(flutterRate,5,100,47);
            peak=Safe(peak,.015f,.12f,.04f);life=Safe(life,.15f,1,.32f);tearStart=Safe(tearStart,.005f,life-.02f,.045f);outerStart=Safe(outerStart,.02f,life-.04f,.075f);outerDuration=Safe(outerDuration,.01f,life-outerStart,.16f);coreDelay=Safe(coreDelay,.01f,life-outerStart-.01f,.105f);coreDuration=Safe(coreDuration,.01f,life-outerStart-coreDelay,.075f);
            edgeWidth=Safe(edgeWidth,.005f,.45f,.12f);brightness=Safe(brightness,0,8,1.4f);noise=Safe(noise,0,.15f,.045f);crack=Safe(crack,0,.12f,.024f);coverage=Safe(coverage,0,1,1);irregularity=Safe(irregularity,0,1,.75f);rim=Safe(rim,0,1,.35f);arcCount=Mathf.Clamp(arcCount,0,2);arcLength=Safe(arcLength,.1f,2,1);arcFlutter=Safe(arcFlutter,0,.4f,.16f);arcFlicker=Safe(arcFlicker,0,1,.55f);arcDelay=Safe(arcDelay,0,life-.05f,.016f);arcTail=Safe(arcTail,0,.12f,.035f);
            redColor=new Color(Safe(redColor.r,0,12,3.5f),Safe(redColor.g,0,12,.006f),Safe(redColor.b,0,12,.02f),1);
            if(birth==null||birth.length<2)birth=AnimationCurve.EaseInOut(0,0,1,1);
            if(parts!=null)foreach(var s in parts){if(s==null)continue;s.role=Mathf.Clamp(s.role,0,2);s.delay=Safe(s.delay,0,life*.5f,0);s.duration=Safe(s.duration,.2f,2,1);s.phase=Safe(s.phase,0,100,1);var v=s.direction;s.direction=new Vector3(Safe(v.x,-3,3,0),Safe(v.y,-3,3,0),Safe(v.z,-3,3,0));v=s.angles;s.angles=new Vector3(Safe(v.x,-180,180,0),Safe(v.y,-180,180,0),Safe(v.z,-180,180,0));}
        }
        void OnValidate()=>ValidateValues();
    }
    [CustomEditor(typeof(BlackFlashCoupledProfile)),CanEditMultipleObjects]
    public sealed class BlackFlashCoupledInspector:UnityEditor.Editor
    {
        public override void OnInspectorGUI(){
            serializedObject.Update();EditorGUILayout.HelpBox("독립 L2/L3 결합 QA · 붉은 경계는 같은 변형 메시와 소거 계산을 공유합니다. 실제 전투 REV1은 유지됩니다.",MessageType.Info);
            string[] f={"model","oldEM","context","blackShader","edgeShader","size","flowWidth","strokeLength","depth","birthSpeed","peak","birth","flutter","flutterRate","tearStart","outerStart","outerDuration","coreDelay","coreDuration","life","noise","crack","blackColor","redColor","edgeWidth","brightness","irregularity","coverage","rim","arcCount","arcLength","arcFlutter","arcFlicker","arcDelay","arcTail"};
            string[] l={"새 Blender 파열 모델","보호된 기존 EM","읽기 전용 도로 구도 설정","검은 본체 셰이더","붉은 경계 셰이더","새 본체 전체 크기","파열 단면 폭 배율","긴 획 길이 배율","앞뒤 깊이 배율","초기 분출 속도 배율","기준 분출 시간 (초)","분출 가속 곡선","검은 획 휘날림 강도","휘날림 변화 속도","찢김 시작 (초)","외곽 소거 시작 (초)","외곽 소거 기간 (초)","중심 소거 지연 (외곽 기준 초)","중심 붕괴 기간 (초)","새 파열 전체 수명 (초)","소거 불규칙 강도","내부 찢김 폭","검은 주력 색","붉은 주력 색","붉은 외곽 폭 (표면 기준)","붉은 발광 밝기","외곽 폭·밝기 불규칙성","넓은 외곽 추종 강도","화면 실루엣 보조 강도","독립 방전 개수","독립 방전 길이 배율","방전 휘날림 강도","방전 깜빡임 강도","독립 방전 시작 지연 (초)","짧은 방전 후행 수명 (초)"};
            for(int i=0;i<f.Length;i++)EditorGUILayout.PropertyField(serializedObject.FindProperty(f[i]),new GUIContent(l[i]),true);
            var a=serializedObject.FindProperty("parts");a.isExpanded=EditorGUILayout.Foldout(a.isExpanded,"파열별 방향·분출 설정 (모델 순서)",true);if(a.isExpanded)for(int i=0;i<a.arraySize;i++){
                var s=a.GetArrayElementAtIndex(i);s.isExpanded=EditorGUILayout.Foldout(s.isExpanded,"파열 "+i,true);if(!s.isExpanded)continue;
                string[] fields={"role","delay","duration","direction","angles","phase"};string[] labels={"소거 역할 (0 질량 / 1 긴 획 / 2 분리)","출현 지연 (초)","분출 시간 배율","실제 분출·분리 방향","기본 방향 분포 (도)","독립 변화 위상"};EditorGUI.indentLevel++;for(int j=0;j<fields.Length;j++)EditorGUILayout.PropertyField(s.FindPropertyRelative(fields[j]),new GUIContent(labels[j]),true);EditorGUI.indentLevel--;
            }
            serializedObject.ApplyModifiedProperties();
        }
    }
}
