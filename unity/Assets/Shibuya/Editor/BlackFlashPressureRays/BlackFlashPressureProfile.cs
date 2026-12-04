using System;
using UnityEngine;
using UnityEditor;

namespace JJKGame.Shibuya.EditorTools {
    [Serializable]public sealed class BlackFlashPressureRay {
        public string role;
        public Vector3 anchor,direction;
        public float length=2,width=.02f,brightness=1,travel=.6f,bend=.04f;
    }
    public sealed class BlackFlashPressureProfile : ScriptableObject {
        public BlackFlashRoughCompositeProfile legacy;
        public BlackFlashSpatialGlowProfile reference;
        public Shader compositeShader;
        public int referenceCandidate=2;
        public int seed=401304,rayCount=5,shape=1;
        public float lengthVariation=.05f,widthVariation=.07f,angleVariation=3;
        [ColorUsage(true,true)]public Color pressureColor=new Color(1.65f,1.80f,1.92f,.65f);
        public float startMultiplier=.4f,durationMultiplier=.62f,growMultiplier=.55f;
        public float referencePriority=.90f;
        public BlackFlashPressureRay[] rays={
            new BlackFlashPressureRay{role="주 방향 압력",anchor=new Vector3(.08f,.06f,-.04f),direction=new Vector3(1,.18f,.22f),length=2.65f,width=.026f,brightness=1.3f,travel=.15f,bend=.025f},
            new BlackFlashPressureRay{role="사선 전방 압력",anchor=new Vector3(.05f,-.05f,.08f),direction=new Vector3(.72f,-.4f,-.56f),length=2.20f,width=.020f,brightness=1,travel=.40f,bend=-.04f},
            new BlackFlashPressureRay{role="짧은 반동 압력",anchor=new Vector3(-.15f,.04f,.10f),direction=new Vector3(-.70f,.45f,.55f),length=1.5f,width=.013f,brightness=.60f,travel=.55f,bend=.045f},
            new BlackFlashPressureRay{role="뒤쪽 공간 압력",anchor=new Vector3(.03f,.12f,-.10f),direction=new Vector3(.45f,.50f,.78f),length=1.8f,width=.014f,brightness=.65f,travel=.70f,bend=.055f},
            new BlackFlashPressureRay{role="하단 스침 압력",anchor=new Vector3(-.07f,-.08f,-.04f),direction=new Vector3(.36f,-.75f,.55f),length=1.2f,width=.011f,brightness=.45f,travel=.45f,bend=-.03f}
        };
        static float F(float v,float lo,float hi,float d)=>Mathf.Clamp(float.IsFinite(v)?v:d,lo,hi);
        public void ValidateValues(){rayCount=Mathf.Clamp(rayCount,0,rays==null?0:Mathf.Min(5,rays.Length));shape=Mathf.Clamp(shape,0,2);referenceCandidate=Mathf.Clamp(referenceCandidate,0,3);lengthVariation=F(lengthVariation,0,.3f,.05f);widthVariation=F(widthVariation,0,.3f,.07f);angleVariation=F(angleVariation,0,15,3);startMultiplier=F(startMultiplier,0,2,.4f);durationMultiplier=F(durationMultiplier,.2f,1,.62f);growMultiplier=F(growMultiplier,.2f,1,.55f);referencePriority=F(referencePriority,0,1,.9f);
            if(rays!=null)foreach(var r in rays)if(r!=null){r.length=F(r.length,.2f,5,2);r.width=F(r.width,.003f,.08f,.02f);r.brightness=F(r.brightness,0,3,1);r.travel=F(r.travel,0,1.5f,.6f);r.bend=F(r.bend,-.15f,.15f,.04f);if(!float.IsFinite(r.direction.sqrMagnitude)||r.direction.sqrMagnitude<.001f)r.direction=Vector3.right;r.anchor=new Vector3(F(r.anchor.x,-.4f,.4f,0),F(r.anchor.y,-.4f,.4f,0),F(r.anchor.z,-.4f,.4f,0));}
            pressureColor=new Color(F(pressureColor.r,0,5,1.65f),F(pressureColor.g,0,5,1.8f),F(pressureColor.b,0,5,1.92f),F(pressureColor.a,0,1,.65f));
        }
        void OnValidate()=>ValidateValues();
    }
    [CustomEditor(typeof(BlackFlashPressureProfile)),CanEditMultipleObjects]public sealed class BlackFlashPressureInspector : UnityEditor.Editor {
        public override void OnInspectorGUI(){serializedObject.Update();EditorGUILayout.HelpBox("BASE=기존 붉은 L4 그대로 / T=원본 시간만 / D=방향·역할·밝은 압력색 / DT=결합. 사용자 지정 보조 배경은 G입니다. 실제 전투 연결 없음.",MessageType.Info);
            string[] f={"legacy","reference","compositeShader","seed","rayCount","pressureColor","lengthVariation","widthVariation","angleVariation","startMultiplier","durationMultiplier","growMultiplier","referencePriority"};
            string[] l={"보존된 러프 L4 설정","읽기 전용 L2·L3 참고 설정","보조 비교 합성 셰이더","재현용 고정 시드","방향성 압력선 개수","방향성 압력선 색·투명도","길이 편차","두께 편차","방향 편차 (도)","T · 시작 시각 배율","T · 지속시간 배율","T · 뻗는 시간 배율","검붉은 외곽 우선 강도"};for(int i=0;i<f.Length;i++)EditorGUILayout.PropertyField(serializedObject.FindProperty(f[i]),new GUIContent(l[i]),true);
            var reference=serializedObject.FindProperty("referenceCandidate");reference.intValue=EditorGUILayout.Popup("L2·L3 참고 후보",reference.intValue,new[]{"BASE · V2 D","M · 공간 움직임","G · V2 D + 후광 (사용자 지정)","MG · 움직임+후광"});var shape=serializedObject.FindProperty("shape");shape.intValue=EditorGUILayout.Popup("D · 경로 형태 비교",shape.intValue,new[]{"직선","약한 곡선","작게 찢긴 경로"});
            var a=serializedObject.FindProperty("rays");a.isExpanded=EditorGUILayout.Foldout(a.isExpanded,"D · 압력선별 방향과 역할",true);if(a.isExpanded){EditorGUI.indentLevel++;for(int i=0;i<a.arraySize;i++)EditorGUILayout.PropertyField(a.GetArrayElementAtIndex(i),new GUIContent("압력선 "+i),true);EditorGUI.indentLevel--;}serializedObject.ApplyModifiedProperties();}
    }
    [CustomPropertyDrawer(typeof(BlackFlashPressureRay))]public sealed class BlackFlashPressureRayDrawer : PropertyDrawer {
        public override float GetPropertyHeight(SerializedProperty p,GUIContent l)=>p.isExpanded?9*(EditorGUIUtility.singleLineHeight+2):EditorGUIUtility.singleLineHeight;
        public override void OnGUI(Rect r,SerializedProperty p,GUIContent l){EditorGUI.BeginProperty(r,l,p);r.height=EditorGUIUtility.singleLineHeight;p.isExpanded=EditorGUI.Foldout(r,p.isExpanded,l,true);if(p.isExpanded){EditorGUI.indentLevel++;string[] f={"role","anchor","direction","length","width","brightness","travel","bend"},n={"역할","타격점 기준 시작 위치 (m)","타격 좌표계 분출 방향","경로 길이 (m)","반두께 (m)","개별 밝기","분출 이동 거리 (m)","경로 굴곡"};for(int i=0;i<f.Length;i++){r.y+=r.height+2;EditorGUI.PropertyField(r,p.FindPropertyRelative(f[i]),new GUIContent(n[i]),true);}EditorGUI.indentLevel--;}EditorGUI.EndProperty();}
    }
}
