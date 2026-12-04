using UnityEngine;
using UnityEditor;

namespace JJKGame.Shibuya.EditorTools {
    public sealed class BlackFlashPressureVisibilityProfile : ScriptableObject {
        public BlackFlashImpactPressureProfile source;
        public Shader contrastShader;
        public float innerOpacityGain=2.2f,innerBrightness=1.15f,compressionShade=.5f,contrast=1;
        public float edgeOpacity=1,edgePower=1;
        public float soloCameraMargin=1.15f;
        public AnimationCurve peakCurve=new AnimationCurve(new Keyframe(0,0),new Keyframe(.18f,1),new Keyframe(.44f,1),new Keyframe(.64f,.75f),new Keyframe(.84f,.2f),new Keyframe(1,0));
        public Color brightBackground=new Color(.93f,.93f,.93f,1),darkBackground=new Color(.025f,.032f,.045f,1);
        public void ValidateValues(){innerOpacityGain=F(innerOpacityGain,1,3,2.2f);innerBrightness=F(innerBrightness,1,1.5f,1.15f);compressionShade=F(compressionShade,0,1,.5f);contrast=F(contrast,0,1,1);edgeOpacity=F(edgeOpacity,0,1.2f,1);edgePower=F(edgePower,.5f,2,1);soloCameraMargin=F(soloCameraMargin,1,1.5f,1.15f);if(peakCurve==null||peakCurve.length<2)peakCurve=AnimationCurve.EaseInOut(0,1,1,0);}
        static float F(float x,float lo,float hi,float fallback)=>Mathf.Clamp(float.IsFinite(x)?x:fallback,lo,hi);
        void OnValidate()=>ValidateValues();
    }
    [CustomEditor(typeof(BlackFlashPressureVisibilityProfile)),CanEditMultipleObjects]
    public sealed class BlackFlashPressureVisibilityInspector : UnityEditor.Editor {
        public override void OnInspectorGUI(){serializedObject.Update();EditorGUILayout.HelpBox("원본 P·DP-Lite·G는 읽기 전용 참조입니다. 메시/이동/수명106ms를 유지하고 C(내부 대비), T(알파 Peak 곡선)만 비교합니다. 원본 수치는 기존 설정에서, 이번 추가값은 여기서 관리합니다.",MessageType.Info);
            string[] fields={"source","contrastShader","innerOpacityGain","innerBrightness","compressionShade","contrast","edgeOpacity","edgePower","peakCurve","soloCameraMargin","brightBackground","darkBackground"};
            string[] labels={"보존된 풍압 원본","내부 대비 셰이더","내부 불투명도 배율","내부 밝기 배율","회색 압축 결 대비","대비 적용 강도","가장자리 불투명도 배율","부드러운 가장자리 감쇠 지수","Peak 알파 곡선 (정규화 수명)","단독 검수 카메라 여유 배율","밝은 검수 배경","어두운 검수 배경"};
            for(int i=0;i<fields.Length;i++)EditorGUILayout.PropertyField(serializedObject.FindProperty(fields[i]),new GUIContent(labels[i]),true);serializedObject.ApplyModifiedProperties();}
    }
}
