using System;
using UnityEngine;
using UnityEditor;

namespace JJKGame.Shibuya.EditorTools {
    [Serializable] public sealed class AirPressurePatch {
        public float angle, span=90, length=1, radius=1, opacity=1, phase=1;
    }
    public sealed class BlackFlashImpactPressureProfile : ScriptableObject {
        public BlackFlashPressureProfile raysPreset;
        public Shader surfaceShader, compositeShader;
        public Vector3 direction=Vector3.right;
        public float start=.003f, expansion=.026f, hold=.012f, fade=.065f;
        public float length=2.15f, radius=.70f, travel=.65f;
        [ColorUsage(true,true)] public Color color=new Color(.96f,1,1.05f,1);
        public float opacity=.48f, irregularity=.65f, flowSpeed=6;
        public AnimationCurve opacityCurve=new AnimationCurve(new Keyframe(0,0),new Keyframe(.18f,1),new Keyframe(.35f,.85f),new Keyframe(.65f,.4f),new Keyframe(1,0));
        public AirPressurePatch[] patches={
            new AirPressurePatch{angle=-85,span=80,length=1,radius=1,opacity=1,phase=1},
            new AirPressurePatch{angle=55,span=60,length=.87f,radius=.85f,opacity=.7f,phase=2.7f},
            new AirPressurePatch{angle=190,span=70,length=.73f,radius=.92f,opacity=.55f,phase=5.1f}
        };
        public int dpCount=3,liteCount=2;
        public float dpBrightness=.6f,dpWidth=1,liteBrightness=.28f,liteWidth=.65f;
        public float End=>start+expansion+hold+fade;
        public void ValidateValues(){start=F(start,0,.08f,.003f);expansion=F(expansion,.008f,.08f,.026f);hold=F(hold,0,.05f,.012f);fade=F(fade,.015f,.12f,.065f);length=F(length,.3f,3,1.8f);radius=F(radius,.12f,1.2f,.7f);travel=F(travel,0,1.2f,.65f);opacity=F(opacity,0,.8f,.48f);irregularity=F(irregularity,0,1,.65f);flowSpeed=F(flowSpeed,0,15,6);if(!float.IsFinite(direction.sqrMagnitude)||direction.sqrMagnitude<.001f)direction=Vector3.right;
            dpCount=Mathf.Clamp(dpCount,0,5);liteCount=Mathf.Clamp(liteCount,0,5);dpBrightness=F(dpBrightness,0,1,.6f);dpWidth=F(dpWidth,.1f,1,1);liteBrightness=F(liteBrightness,0,1,.28f);liteWidth=F(liteWidth,.1f,1,.65f);
            if(patches!=null)foreach(var p in patches)if(p!=null){p.angle=F(p.angle,-360,360,0);p.span=F(p.span,25,140,90);p.length=F(p.length,.4f,1.1f,1);p.radius=F(p.radius,.4f,1.1f,1);p.opacity=F(p.opacity,0,1,1);p.phase=F(p.phase,0,100,1);}
            if(opacityCurve==null||opacityCurve.length<2)opacityCurve=AnimationCurve.EaseInOut(0,1,1,0);
            color=new Color(F(color.r,0,2,.96f),F(color.g,0,2,1),F(color.b,0,2,1.05f),F(color.a,0,1,1));
        }
        static float F(float v,float lo,float hi,float d)=>Mathf.Clamp(float.IsFinite(v)?v:d,lo,hi);
        void OnValidate()=>ValidateValues();
    }
    [CustomEditor(typeof(BlackFlashImpactPressureProfile)),CanEditMultipleObjects]
    public sealed class BlackFlashImpactPressureInspector : UnityEditor.Editor {
        public override void OnInspectorGUI(){serializedObject.Update();EditorGUILayout.HelpBox("새 공기 압력 전면만 조절합니다. 기존 D와 G는 참조용이며 원본 설정을 쓰지 않습니다. L1 접촉광·최종 전투 합성이 아닙니다.",MessageType.Info);
            string[] f={"raysPreset","surfaceShader","compositeShader","direction","start","expansion","hold","fade","length","radius","travel","color","opacity","opacityCurve","irregularity","flowSpeed","dpCount","dpBrightness","dpWidth","liteCount","liteBrightness","liteWidth"};
            string[] l={"보존된 D·G 참고 설정","공기 전면 셰이더","보조 비교 합성 셰이더","타격 좌표계 압력 방향","풍압 시작 (초)","압축에서 전면 확장까지 (초)","최대 전면 유지 (초)","전면 해체 (초)","풍압 흐름 길이 (m)","풍압 외곽 반경 (m)","추가 전파 거리 (m)","공기 흐름 색","최대 불투명도","불투명도 진행 곡선","가장자리 불규칙성","가장자리 흐름 속도","DP · 보조선 개수","DP · 보조선 밝기 배율","DP · 보조선 폭 배율","DP-Lite · 보조선 개수","DP-Lite · 보조선 밝기 배율","DP-Lite · 보조선 폭 배율"};
            for(int i=0;i<f.Length;i++)EditorGUILayout.PropertyField(serializedObject.FindProperty(f[i]),new GUIContent(l[i]),true);
            var a=serializedObject.FindProperty("patches");a.isExpanded=EditorGUILayout.Foldout(a.isExpanded,"비대칭 압력 전면의 부분 곡면",true);if(a.isExpanded){EditorGUI.indentLevel++;for(int i=0;i<a.arraySize;i++)EditorGUILayout.PropertyField(a.GetArrayElementAtIndex(i),new GUIContent("전면 조각 "+i),true);EditorGUI.indentLevel--;}serializedObject.ApplyModifiedProperties();}
    }
    [CustomPropertyDrawer(typeof(AirPressurePatch))]public sealed class AirPressurePatchDrawer : PropertyDrawer {
        public override float GetPropertyHeight(SerializedProperty p,GUIContent l)=>p.isExpanded?7*(EditorGUIUtility.singleLineHeight+2):EditorGUIUtility.singleLineHeight;
        public override void OnGUI(Rect r,SerializedProperty p,GUIContent l){EditorGUI.BeginProperty(r,l,p);r.height=EditorGUIUtility.singleLineHeight;p.isExpanded=EditorGUI.Foldout(r,p.isExpanded,l,true);if(p.isExpanded){EditorGUI.indentLevel++;string[] f={"angle","span","length","radius","opacity","phase"},n={"타격 축 둘레 위치 (도)","부분 전면 각도 폭 (도)","길이 배율","반경 배율","불투명도 배율","고정 흐름 위상"};for(int i=0;i<f.Length;i++){r.y+=r.height+2;EditorGUI.PropertyField(r,p.FindPropertyRelative(f[i]),new GUIContent(n[i]),true);}EditorGUI.indentLevel--;}EditorGUI.EndProperty();}
    }
}
