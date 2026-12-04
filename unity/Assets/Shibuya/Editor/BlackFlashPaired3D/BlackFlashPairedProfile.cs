using System;
using UnityEngine;
using UnityEditor;
namespace JJKGame.Shibuya.EditorTools {
 [Serializable] public sealed class BlackFlashPairTiming {
  public float start,peak=.025f,tear=.075f,erode=.09f,end=.25f;
  public Vector3 scale=Vector3.one,turn,travel;
 }
 public sealed class BlackFlashPairedProfile:ScriptableObject {
  public GameObject model; public BlackFlashStrokeProfile control; public Shader surfaceShader,contourShader;
  public float size=1,rimWidth=2.7f,rimBrightness=1.35f,rimIrregularity=.45f,overlapRim=.4f,tearStrength=1;
  public Color blackColor=new Color(.002f,.001f,.003f,1),redColor=new Color(1,.003f,.016f,1);
  public bool discharge; public float dischargeStrength=.4f;
  public BlackFlashPairTiming[] pairs={
   new BlackFlashPairTiming{start=0,peak=.022f,tear=.055f,erode=.085f,end=.225f,travel=new Vector3(.38f,.20f,.12f),turn=new Vector3(9,-18,12)},
   new BlackFlashPairTiming{start=.007f,peak=.035f,tear=.085f,erode=.12f,end=.28f,travel=new Vector3(-.22f,-.16f,-.19f),turn=new Vector3(-12,18,-17)},
   new BlackFlashPairTiming{start=.016f,peak=.032f,tear=.050f,erode=.07f,end=.165f,travel=new Vector3(-.24f,.29f,.15f),turn=new Vector3(22,-9,14)},
   new BlackFlashPairTiming{start=.028f,peak=.054f,tear=.09f,erode=.12f,end=.255f,travel=new Vector3(.21f,-.30f,.28f),turn=new Vector3(-18,26,-8)},
   new BlackFlashPairTiming{start=.049f,peak=.071f,tear=.12f,erode=.17f,end=.33f,travel=new Vector3(.16f,.24f,-.39f),turn=new Vector3(16,-25,11)}
  };
  static float F(float x,float lo,float hi,float d)=>Mathf.Clamp(float.IsFinite(x)?x:d,lo,hi);
  public void ValidateValues(){size=F(size,.1f,3,1);rimWidth=F(rimWidth,.5f,7,2.7f);rimBrightness=F(rimBrightness,0,4,1.35f);rimIrregularity=F(rimIrregularity,0,.85f,.45f);overlapRim=F(overlapRim,0,1,.4f);tearStrength=F(tearStrength,0,2,1);dischargeStrength=F(dischargeStrength,0,2,.4f);
   if(pairs!=null)foreach(var p in pairs){if(p==null)continue;p.start=F(p.start,0,.4f,0);p.end=F(p.end,p.start+.07f,.8f,p.start+.25f);p.peak=F(p.peak,p.start+.005f,p.end-.04f,p.start+.025f);p.tear=F(p.tear,p.peak,p.end-.02f,p.peak);p.erode=F(p.erode,p.tear,p.end-.01f,p.tear);p.scale=Safe(p.scale,.1f,3,1);p.turn=Safe(p.turn,-180,180,0);p.travel=Safe(p.travel,-3,3,0);}}
  static Vector3 Safe(Vector3 v,float lo,float hi,float d)=>new Vector3(F(v.x,lo,hi,d),F(v.y,lo,hi,d),F(v.z,lo,hi,d));
  void OnValidate()=>ValidateValues();
 }
 [CustomEditor(typeof(BlackFlashPairedProfile)),CanEditMultipleObjects] public sealed class BlackFlashPairedInspector:UnityEditor.Editor {
  public override void OnInspectorGUI(){serializedObject.Update();EditorGUILayout.HelpBox("독립 QA · 검정의 실제 가시 실루엣에서 붉은 외곽을 계산합니다. 화면 픽셀 기반 외곽은 월드 공간 발광 메시가 아닙니다. 실제 전투 REV1 유지.",MessageType.Info);
   string[] fields={"model","control","surfaceShader","contourShader","size","rimWidth","rimBrightness","rimIrregularity","overlapRim","tearStrength","blackColor","redColor","discharge","dischargeStrength"};
   string[] labels={"새 입체 파열 모델","보존된 B 대조 설정","입체 먹물 표면 셰이더","가시 외곽 발광 셰이더","전체 크기","붉은 외곽 폭 (480화면 기준 픽셀)","붉은 외곽 밝기","외곽 폭·밝기 불규칙성","앞뒤 파열의 가시 경계 강도","찢김 강도","검은 먹물 색","붉은 에너지 색","보조 독립 방전 사용","보조 독립 방전 강도"};
   for(int i=0;i<fields.Length;i++)EditorGUILayout.PropertyField(serializedObject.FindProperty(fields[i]),new GUIContent(labels[i]),true);
   var a=serializedObject.FindProperty("pairs");a.isExpanded=EditorGUILayout.Foldout(a.isExpanded,"결합 파열별 형태·시간",true);if(a.isExpanded){EditorGUI.indentLevel++;for(int k=0;k<a.arraySize;k++)EditorGUILayout.PropertyField(a.GetArrayElementAtIndex(k),new GUIContent("결합 파열 "+k),true);EditorGUI.indentLevel--;}serializedObject.ApplyModifiedProperties();}
 }
 [CustomPropertyDrawer(typeof(BlackFlashPairTiming))] public sealed class BlackFlashPairTimingDrawer:PropertyDrawer {
  public override float GetPropertyHeight(SerializedProperty p,GUIContent l)=>p.isExpanded?9*(EditorGUIUtility.singleLineHeight+2):EditorGUIUtility.singleLineHeight;
  public override void OnGUI(Rect r,SerializedProperty p,GUIContent l){EditorGUI.BeginProperty(r,l,p);r.height=EditorGUIUtility.singleLineHeight;p.isExpanded=EditorGUI.Foldout(r,p.isExpanded,l,true);if(p.isExpanded){EditorGUI.indentLevel++;string[] f={"start","peak","tear","erode","end","scale","turn","travel"};string[] n={"등장 시각 (초)","최대 파열 시각 (초)","찢김 시작 (초)","외곽 소거 시작 (초)","소멸 시각 (초)","폭·길이·깊이 배율 (XYZ)","수명 중 방향 변화 (도)","분출·이탈 거리 (XYZ)"};for(int i=0;i<f.Length;i++){r.y+=r.height+2;EditorGUI.PropertyField(r,p.FindPropertyRelative(f[i]),new GUIContent(n[i]),true);}EditorGUI.indentLevel--;}EditorGUI.EndProperty();}
 }
}
