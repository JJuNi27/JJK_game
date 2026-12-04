using System;
using UnityEngine;
using UnityEditor;

namespace JJKGame.Shibuya.EditorTools {
    [Serializable] public sealed class BlackFlashSpatialPath {
        public string role;
        public Vector3 sweep, rootTravel;
        public float delay, duration = .14f;
    }

    public sealed class BlackFlashSpatialGlowProfile : ScriptableObject {
        public BlackFlashPairedPolishProfile baseline;
        public Shader glowShader;
        public BlackFlashSpatialPath[] paths = {
            new BlackFlashSpatialPath { role="주 파열", sweep=new Vector3(12,-28,8), rootTravel=new Vector3(.08f,.01f,-.02f), duration=.13f },
            new BlackFlashSpatialPath { role="교차·후방 파열", sweep=new Vector3(-22,38,-18), rootTravel=new Vector3(-.035f,.025f,.08f), delay=.007f, duration=.16f },
            new BlackFlashSpatialPath { role="짧은 전방 파열", sweep=new Vector3(-38,-18,12), rootTravel=new Vector3(.02f,.035f,-.07f), delay=.003f, duration=.10f },
            new BlackFlashSpatialPath { role="하단 교차 파열", sweep=new Vector3(24,32,-15), rootTravel=new Vector3(.025f,-.05f,.04f), delay=.012f, duration=.13f },
            new BlackFlashSpatialPath { role="뒤늦은 깊이 파열", sweep=new Vector3(-28,-35,16), rootTravel=new Vector3(-.02f,.04f,-.065f), delay=.018f, duration=.16f }
        };
        public AnimationCurve motion = new AnimationCurve(new Keyframe(0,0),new Keyframe(.22f,.72f),new Keyframe(.52f,1),new Keyframe(1,.60f));
        public float motionStrength=1, rootTravelLimit=.14f;
        public float glowRadius=19, glowStrength=1.25f, glowFalloff=2.2f, localGlow=.45f;
        public float glowPulse=.35f, glowPulseDuration=.075f;
        public Color darkBackground=new Color(.055f,.065f,.08f), brightBackground=new Color(.65f,.67f,.70f);
        public void ValidateValues() {
            motionStrength=F(motionStrength,0,1.5f,1);rootTravelLimit=F(rootTravelLimit,0,.3f,.14f);
            glowRadius=F(glowRadius,4,38,19);glowStrength=F(glowStrength,0,3,1.25f);glowFalloff=F(glowFalloff,1.2f,4,2.2f);
            localGlow=F(localGlow,0,.8f,.45f);glowPulse=F(glowPulse,0,1,.35f);glowPulseDuration=F(glowPulseDuration,.02f,.2f,.075f);
            if(paths!=null)foreach(var p in paths)if(p!=null){p.delay=F(p.delay,0,.08f,0);p.duration=F(p.duration,.04f,.3f,.14f);p.rootTravel=Vector3.ClampMagnitude(Safe(p.rootTravel),rootTravelLimit);p.sweep=Vector3.Min(Vector3.one*65,Vector3.Max(Vector3.one*-65,Safe(p.sweep)));}
        }
        static float F(float x,float lo,float hi,float d)=>Mathf.Clamp(float.IsFinite(x)?x:d,lo,hi);
        static Vector3 Safe(Vector3 v)=>new Vector3(float.IsFinite(v.x)?v.x:0,float.IsFinite(v.y)?v.y:0,float.IsFinite(v.z)?v.z:0);
        void OnValidate()=>ValidateValues();
    }

    [CustomEditor(typeof(BlackFlashSpatialGlowProfile)),CanEditMultipleObjects]
    public sealed class BlackFlashSpatialGlowInspector : UnityEditor.Editor {
        public override void OnInspectorGUI() {
            serializedObject.Update();
            EditorGUILayout.HelpBox("V2 D 원본 보존. M=타격 좌표계의 획별 강체 경로 / G=가시 마스크 기반 후광. 실제 전투 연결 없음.",MessageType.Info);
            string[] f={"baseline","glowShader","motion","motionStrength","rootTravelLimit","glowRadius","glowStrength","glowFalloff","localGlow","glowPulse","glowPulseDuration","darkBackground","brightBackground"};
            string[] l={"보존된 V2 D 설정","후광 합성 셰이더","획별 이동 진행 곡선","공간 이동 강도","타격 뿌리 이동 상한 (m)","후광 반경 (480px 기준)","넓은 후광 밝기","후광 거리 감쇠","획별 국소 발광 차이","초기 후광 점화 강도","초기 점화 감쇠 시간 (초)","어두운 검수 배경","밝은 검수 배경"};
            for(int i=0;i<f.Length;i++)EditorGUILayout.PropertyField(serializedObject.FindProperty(f[i]),new GUIContent(l[i]),true);
            var a=serializedObject.FindProperty("paths");a.isExpanded=EditorGUILayout.Foldout(a.isExpanded,"M · 획별 공간 경로 (타격 X / 위 Y / 깊이 Z)",true);
            if(a.isExpanded){EditorGUI.indentLevel++;for(int i=0;i<a.arraySize;i++)EditorGUILayout.PropertyField(a.GetArrayElementAtIndex(i),new GUIContent("파열 "+i),true);EditorGUI.indentLevel--;}
            serializedObject.ApplyModifiedProperties();
        }
    }
    [CustomPropertyDrawer(typeof(BlackFlashSpatialPath))]
    public sealed class BlackFlashSpatialPathDrawer : PropertyDrawer {
        public override float GetPropertyHeight(SerializedProperty p,GUIContent l)=>p.isExpanded?6*(EditorGUIUtility.singleLineHeight+2):EditorGUIUtility.singleLineHeight;
        public override void OnGUI(Rect r,SerializedProperty p,GUIContent l) {
            EditorGUI.BeginProperty(r,l,p);r.height=EditorGUIUtility.singleLineHeight;p.isExpanded=EditorGUI.Foldout(r,p.isExpanded,l,true);
            if(p.isExpanded){EditorGUI.indentLevel++;string[] f={"role","sweep","rootTravel","delay","duration"},n={"파열 역할","뿌리 기준 회전 경로 (도)","뿌리 이동 경로 (m)","이동 시작 시차 (초)","공간 경로 지속시간 (초)"};for(int i=0;i<f.Length;i++){r.y+=r.height+2;EditorGUI.PropertyField(r,p.FindPropertyRelative(f[i]),new GUIContent(n[i]),true);}EditorGUI.indentLevel--;}
            EditorGUI.EndProperty();
        }
    }
}
