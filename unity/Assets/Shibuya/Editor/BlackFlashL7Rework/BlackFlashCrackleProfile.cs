using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace JJKGame.Shibuya.EditorTools {
    [Serializable] public sealed class CrackleKnot {
        public Vector3 initial, reformed;
        [Min(.001f)] public float width=.12f;
        public float roll;
    }
    [Serializable] public sealed class CrackleTrack {
        public string role;
        public bool enabled=true;
        public float start, rise=.008f, holdUntil, reformUntil, cutAt, end;
        public int cutIndex=2;
        public Vector3 breakTravel;
        public float thickness=.055f, depthLane, depthTravel;
        public CrackleKnot[] knots;
    }
    public sealed class BlackFlashCrackleProfile:ScriptableObject {
        public BlackFlashPressureVisibilityProfile baseline;
        public BlackFlashL7Profile oldL7;
        public Shader maskShader, compositeShader;
        public int seed=417701;
        [Range(0,2)] public float depthStrength=1;
        public AnimationCurve depthMotion=AnimationCurve.EaseInOut(0,0,1,1);
        [Min(.01f)] public float breakDuration=.024f;
        [Min(.001f)] public float fadeDuration=.024f;
        [Min(0)] public float separatedRimDistance=.45f;
        [Range(.1f,2)] public float rimWidthScale=.9f, rimBrightnessScale=1;
        [Range(.1f,2)] public float glowRadiusScale=.85f, glowStrengthScale=.85f;
        [Range(1,2)] public float inspectionMargin=1.35f;
        public CrackleTrack[] tracks;
        static CrackleKnot K(float x,float y,float z,float w,float dx,float dy,float dz,float roll=0)=>new CrackleKnot{initial=new Vector3(x,y,z),reformed=new Vector3(x+dx,y+dy,z+dz),width=w,roll=roll};
        public void SetAuthoredDefaults() {
            tracks=new[]{
                new CrackleTrack {role="A · 좌상 사선 점화 / 끝부분 절단",start=.028f,holdUntil=.071f,reformUntil=.093f,cutAt=.085f,end=.153f,cutIndex=3,breakTravel=new Vector3(-.32f,.25f,.06f),depthLane=-.70f,depthTravel=-.9f,knots=new[]{
                    K(-.54f,.53f,.06f,.035f,0,0,0),K(-.95f,.82f,.02f,.15f,.08f,.12f,.02f),K(-1.38f,1.03f,.08f,.075f,-.18f,.30f,.08f),K(-1.82f,1.58f,.02f,.23f,-.12f,.35f,-.08f),K(-2.15f,1.67f,.16f,.08f,-.36f,.03f,.06f),K(-2.55f,2.34f,.12f,.11f,-.46f,-.13f,.04f),K(-3.25f,2.76f,.02f,.002f,-.55f,-.38f,.08f)}},
                new CrackleTrack {role="A · 하우 유지 획 / 다른 시각 절단",start=.052f,holdUntil=.099f,reformUntil=.122f,cutAt=.132f,end=.187f,cutIndex=2,thickness=.045f,breakTravel=new Vector3(.22f,-.26f,-.04f),depthLane=.65f,depthTravel=.6f,knots=new[]{
                    K(.54f,-.60f,.10f,.025f,0,0,0),K(1.13f,-1.03f,.08f,.17f,.04f,-.10f,.04f),K(1.48f,-1.03f,.12f,.045f,.22f,.16f,-.02f),K(2.05f,-1.56f,.03f,.12f,.34f,.24f,.03f),K(2.42f,-1.43f,.05f,.045f,.42f,.42f,.04f),K(3.03f,-1.95f,.13f,.002f,.51f,.59f,-.03f)}},
                new CrackleTrack {role="B · 좌하 재점화 / 큰 방향 전환",start=.098f,holdUntil=.143f,reformUntil=.165f,cutAt=.168f,end=.229f,cutIndex=3,breakTravel=new Vector3(-.28f,-.17f,.05f),depthLane=.85f,depthTravel=-1.65f,knots=new[]{
                    K(-.75f,-.55f,-.08f,.025f,0,0,0),K(-1.30f,-.76f,-.03f,.20f,-.05f,-.03f,.02f),K(-1.60f,-1.21f,-.12f,.07f,-.13f,.21f,.05f),K(-2.17f,-1.22f,-.08f,.24f,-.20f,.38f,.02f),K(-2.53f,-1.64f,.03f,.065f,-.42f,.34f,-.04f),K(-3.45f,-1.76f,-.07f,.002f,-.50f,.81f,.02f)}},
                new CrackleTrack {role="C · 우상 가는 잔파열",start=.163f,holdUntil=.202f,reformUntil=.222f,cutAt=.226f,end=.277f,cutIndex=2,thickness=.032f,breakTravel=new Vector3(.27f,.17f,-.05f),depthLane=-.8f,depthTravel=1.25f,knots=new[]{
                    K(.87f,.36f,.03f,.016f,0,0,0),K(1.37f,.72f,.06f,.07f,.10f,-.08f,.04f),K(1.72f,.68f,-.04f,.028f,.16f,-.19f,.02f),K(2.18f,1.18f,.05f,.095f,.30f,-.20f,.04f),K(2.60f,1.23f,.08f,.035f,.41f,-.26f,-.04f),K(3.59f,2.16f,.02f,.001f,.47f,-.58f,.02f)}},
                new CrackleTrack {role="C · 짧은 후행 획",start=.191f,holdUntil=.217f,reformUntil=.234f,cutAt=.239f,end=.269f,cutIndex=1,thickness=.025f,breakTravel=new Vector3(-.16f,-.25f,.06f),depthLane=.55f,depthTravel=.8f,knots=new[]{
                    K(.19f,-.93f,.05f,.018f,0,0,0),K(-.06f,-1.42f,.03f,.08f,-.13f,.04f,.02f),K(.05f,-1.73f,-.05f,.023f,-.23f,.10f,.05f),K(-.44f,-2.51f,.03f,.001f,-.34f,.31f,-.03f)}}
            };
        }
        public void ValidateValues() {
            depthStrength=Mathf.Clamp(F(depthStrength,1),0,2);breakDuration=Mathf.Clamp(F(breakDuration,.024f),.003f,.2f);fadeDuration=Mathf.Clamp(F(fadeDuration,.024f),.004f,.1f);separatedRimDistance=Mathf.Clamp(F(separatedRimDistance,.45f),.02f,2);inspectionMargin=Mathf.Clamp(F(inspectionMargin,1.15f),1,2);
            if(depthMotion==null||depthMotion.length<2)depthMotion=AnimationCurve.EaseInOut(0,0,1,1);
            if(tracks==null)return;foreach(var t in tracks){if(t==null||t.knots==null||t.knots.Length<3)continue;t.start=Mathf.Clamp(F(t.start,0),0,.3f);t.rise=Mathf.Clamp(F(t.rise,.008f),.002f,.03f);t.holdUntil=Mathf.Max(t.start+t.rise,t.holdUntil);t.reformUntil=Mathf.Max(t.holdUntil+.002f,t.reformUntil);t.cutAt=Mathf.Max(t.start+t.rise,t.cutAt);t.end=Mathf.Max(Mathf.Max(t.reformUntil,t.cutAt)+.005f,t.end);t.cutIndex=Mathf.Clamp(t.cutIndex,1,t.knots.Length-2);t.thickness=Mathf.Clamp(F(t.thickness,.05f),.005f,.25f);foreach(var k in t.knots)k.width=Mathf.Clamp(F(k.width,.05f),.001f,1);}
        }
        static float F(float x,float fallback)=>float.IsFinite(x)?x:fallback;
        void OnValidate()=>ValidateValues();
    }
    [CustomEditor(typeof(BlackFlashCrackleProfile)),CanEditMultipleObjects]
    public sealed class BlackFlashCrackleInspector:UnityEditor.Editor {
        static readonly Dictionary<string,string> Labels=new Dictionary<string,string>{
            {"baseline","보존 G + P-CT 설정"},{"oldL7","보존 OLD L7 설정"},{"maskShader","가시영역·깊이 셰이더"},{"compositeShader","외곽·후광 합성 셰이더"},{"seed","재현 시드"},{"depthStrength","깊이 이동 강도"},{"depthMotion","깊이 이동 곡선"},{"breakDuration","절단 조각 분리 시간"},{"fadeDuration","끝부분 소거 시간"},{"separatedRimDistance","독립 외곽 허용 깊이 차이 (m)"},{"rimWidthScale","선명한 붉은 외곽 폭 배율"},{"rimBrightnessScale","붉은 외곽 밝기 배율"},{"glowRadiusScale","부드러운 후광 반경 배율"},{"glowStrengthScale","부드러운 후광 강도 배율"},{"inspectionMargin","검수 거리 여백 배율"},{"tracks","파열별 포즈·시간표"},{"role","역할"},{"enabled","표시 사용"},{"start","점화 시각"},{"rise","점화 전개 시간"},{"holdUntil","주요 포즈 유지 종료"},{"reformUntil","재구성 완료 시각"},{"cutAt","절단 시각"},{"end","소거 종료 시각"},{"cutIndex","절단 마디 번호"},{"breakTravel","분리 조각 이동 (m)"},{"thickness","실제 입체 두께 (m)"},{"depthLane","깊이 기준 배치 (m)"},{"depthTravel","깊이 이동량 (m)"},{"knots","설계한 파열 마디"},{"initial","최초 포즈 위치 (m)"},{"reformed","재구성 포즈 위치 (m)"},{"width","검은 획 반폭 (m)"},{"roll","입체 단면 비틀림 (도)"}};
        public static void Draw(SerializedProperty p){string label=Labels.TryGetValue(p.name,out var s)?s:p.name=="Array"?"목록":p.name.StartsWith("data[")?"항목 "+p.name.Substring(5).TrimEnd(']'):p.displayName;
            if(p.isArray&&p.propertyType!=SerializedPropertyType.String){p.isExpanded=EditorGUILayout.Foldout(p.isExpanded,label,true);if(p.isExpanded){EditorGUI.indentLevel++;p.arraySize=Mathf.Max(0,EditorGUILayout.IntField("항목 수",p.arraySize));for(int i=0;i<p.arraySize;i++)Draw(p.GetArrayElementAtIndex(i));EditorGUI.indentLevel--;}return;}
            if(p.propertyType==SerializedPropertyType.Generic){p.isExpanded=EditorGUILayout.Foldout(p.isExpanded,label,true);if(p.isExpanded){EditorGUI.indentLevel++;var child=p.Copy();var end=p.GetEndProperty();bool enter=true;while(child.NextVisible(enter)&&!SerializedProperty.EqualContents(child,end)){Draw(child);enter=false;}EditorGUI.indentLevel--;}return;}
            EditorGUILayout.PropertyField(p,new GUIContent(label),true);
        }
        public override void OnInspectorGUI(){serializedObject.Update();var p=serializedObject.GetIterator();bool enter=true;while(p.NextVisible(enter)){enter=false;if(p.name=="m_Script")continue;Draw(p);}serializedObject.ApplyModifiedProperties();EditorGUILayout.HelpBox("독립 QA 전용입니다. 기존 G/L4/OLD L7과 실제 전투를 변경하지 않습니다. 시간은 타격 기준 초 단위입니다.",MessageType.Info);}
    }
}
