using System;
using UnityEditor;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    [Serializable] public sealed class SecondaryRuptureTiming
    {
        public float start=.022f,peak=.049f,tear=.048f,outer=.068f,core=.105f,end=.16f;
        public Vector3 offset=new Vector3(-.3f,.15f,.55f),travel=new Vector3(-.35f,.20f,.35f),rotation=new Vector3(10,-18,15);
        public float size=.95f;
    }
    public sealed class BlackFlashDirectionalProfile:ScriptableObject
    {
        public BlackFlashBurstPolishProfile control;
        public GameObject maskedPrimary,secondaryModel;
        public Shader directionalShader;
        public float outerStart=.065f,outerDuration=.125f,coreDelay=.115f,coreDuration=.065f,end=.34f;
        public AnimationCurve outerCurve=AnimationCurve.Linear(0,0,1,1),coreCurve=AnimationCurve.EaseInOut(0,0,1,1);
        [Range(0,.25f)]public float noise=.08f;
        [Range(0,1)]public float tip=.65f,width=.90f,segments=.90f;
        public float longStrokeStart=.075f,longStrokeDuration=.195f;
        public int[] longStrokeParts={1,5,6,7};
        [Min(.1f)]public float sparkLife=1,sparkTravel=1;
        public AnimationCurve secondaryBirth=new AnimationCurve(new Keyframe(0,0),new Keyframe(.2f,.78f),new Keyframe(1,1));
        public SecondaryRuptureTiming[] secondary={new SecondaryRuptureTiming(),new SecondaryRuptureTiming{start=.037f,peak=.063f,tear=.067f,outer=.085f,core=.126f,end=.185f,offset=new Vector3(.28f,-.2f,-.58f),travel=new Vector3(.36f,-.12f,-.25f),rotation=new Vector3(-15,28,-12),size=1.05f}};
    }
    [CustomEditor(typeof(BlackFlashDirectionalProfile)),CanEditMultipleObjects]
    public sealed class BlackFlashDirectionalInspector:UnityEditor.Editor
    {
        public override void OnInspectorGUI(){
            serializedObject.Update();EditorGUILayout.HelpBox("독립 QA · CONTROL=기존 TF. E=소거만 / M=추가 파열만 / EM=결합. 기존 자산은 수정하지 않습니다.",MessageType.Info);
            string[] f={"control","maskedPrimary","secondaryModel","directionalShader","outerStart","outerDuration","coreDelay","coreDuration","end","outerCurve","coreCurve","noise","tip","width","segments","sparkLife","sparkTravel","secondaryBirth"};
            string[] l={"보호된 TF 비교 설정","방향성 마스크 본체","보조 파열 모델","방향성 소거 셰이더","외곽 소거 시작 (초)","외곽 소거 기간 (초)","중심 소거 지연 (외곽 시작 기준 초)","중심 붕괴 기간 (초)","실험 전체 종료 (초)","외곽 소거 곡선","중심 붕괴 곡선","불규칙 노이즈 강도","긴 획 끝 후퇴 강도","긴 획 두께 감소 강도","긴 획 구간 끊김 강도","E 계열 획 수명 배율","E 계열 획 이동 거리 배율","보조 파열 초기 가속 곡선"};
            for(int i=0;i<f.Length;i++)EditorGUILayout.PropertyField(serializedObject.FindProperty(f[i]),new GUIContent(l[i]),true);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("longStrokeStart"),new GUIContent("본체 긴 획 소멸 시작 (초)"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("longStrokeDuration"),new GUIContent("본체 긴 획 소멸 기간 (초)"));
            var ids=serializedObject.FindProperty("longStrokeParts");ids.isExpanded=EditorGUILayout.Foldout(ids.isExpanded,"긴 획 정책을 적용할 본체 부분",true);
            if(ids.isExpanded)for(int i=0;i<ids.arraySize;i++)EditorGUILayout.PropertyField(ids.GetArrayElementAtIndex(i),new GUIContent("부분 번호 "+i));
            var a=serializedObject.FindProperty("secondary");a.isExpanded=EditorGUILayout.Foldout(a.isExpanded,"독립 보조 파열 시간·공간",true);
            if(a.isExpanded)for(int i=0;i<a.arraySize;i++){
                var s=a.GetArrayElementAtIndex(i);s.isExpanded=EditorGUILayout.Foldout(s.isExpanded,"보조 파열 "+i,true);if(!s.isExpanded)continue;
                string[] sf={"start","peak","tear","outer","core","end","offset","travel","rotation","size"};string[] sl={"시작 지연 (초)","최대 확장 시각 (초)","찢김 시작 (초)","외곽 소거 시작 (초)","중심 소거 시작 (초)","종료 시각 (초)","접촉점 기준 위치·깊이","분리 이동 (m)","분리 회전 (도)","크기 배율"};
                EditorGUI.indentLevel++;for(int j=0;j<sf.Length;j++)EditorGUILayout.PropertyField(s.FindPropertyRelative(sf[j]),new GUIContent(sl[j]),true);EditorGUI.indentLevel--;
            }
            serializedObject.ApplyModifiedProperties();
        }
    }
}
