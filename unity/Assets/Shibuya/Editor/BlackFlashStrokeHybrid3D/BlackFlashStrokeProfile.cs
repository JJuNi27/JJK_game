using System;
using UnityEditor;
using UnityEngine;
namespace JJKGame.Shibuya.EditorTools
{
 [Serializable]public sealed class BlackFlashStrokeTiming{
  public float start,peak,tear,outer,core,end,attached=1;
  public Vector3 travel,turn;
 }
 [Serializable]public sealed class BlackFlashStrokeBolt{
  public float start,grow=.018f,end=.24f,width=.035f,motion=.13f;
  public Vector3 travel;public Vector3[] points;
 }
 public sealed class BlackFlashStrokeProfile:ScriptableObject{
  public GameObject model;public BlackFlashFracturedProfile control;public Shader blackShader,redShader;
  public float size=1,broadWidth=1,thinLength=1,motion=1,dissolveSpeed=1;
  public bool centerEnabled=true;public float centerSize=1,centerEnd=.09f;
  public float attachedStrength=1.5f,independentStrength=1.5f,edgeWidth=.10f,roughness=.08f;
  public Color blackColor=new Color(.002f,.001f,.003f,1);
  [ColorUsage(true,true)]public Color redColor=new Color(3.5f,.008f,.016f,1);
  public BlackFlashStrokeTiming[] strokes={
   T(0,.022f,.060f,.070f,.120f,.190f,new Vector3(.5f,.3f,.1f),1),
   T(.006f,.043f,.080f,.100f,.160f,.250f,new Vector3(-.4f,-.2f,.2f),.85f),
   T(.014f,.028f,.035f,.055f,.090f,.130f,new Vector3(-.3f,.4f,-.2f),0),
   T(.026f,.052f,.070f,.110f,.170f,.230f,new Vector3(.2f,-.4f,.3f),.65f),
   T(.054f,.076f,.100f,.150f,.230f,.310f,new Vector3(.2f,.3f,-.45f),0)
  };
  public BlackFlashStrokeBolt[] bolts={
   new BlackFlashStrokeBolt{start=0,grow=.018f,end=.22f,width=.035f,travel=new Vector3(.18f,.1f,.06f),points=new[]{new Vector3(-.02f,.02f,-.1f),new Vector3(-.55f,.33f,-.22f),new Vector3(-.83f,.19f,-.34f),new Vector3(-1.24f,.58f,-.5f),new Vector3(-1.75f,.66f,-.35f)}},
   new BlackFlashStrokeBolt{start=.105f,grow=.022f,end=.37f,width=.04f,travel=new Vector3(.25f,.18f,.2f),points=new[]{new Vector3(.02f,-.03f,.08f),new Vector3(.46f,.18f,.30f),new Vector3(.57f,.47f,.40f),new Vector3(.96f,.41f,.67f),new Vector3(1.51f,.95f,.85f)}}
  };
  static BlackFlashStrokeTiming T(float s,float p,float t,float o,float c,float e,Vector3 v,float glow)=>new BlackFlashStrokeTiming{start=s,peak=p,tear=t,outer=o,core=c,end=e,travel=v,attached=glow};
  static float F(float x,float a,float b,float d)=>Mathf.Clamp(float.IsFinite(x)?x:d,a,b);
  public void ValidateValues(){size=F(size,.1f,3,1);broadWidth=F(broadWidth,.3f,2,1);thinLength=F(thinLength,.3f,2,1);motion=F(motion,0,2,1);dissolveSpeed=F(dissolveSpeed,.3f,3,1);centerSize=F(centerSize,.1f,2,1);centerEnd=F(centerEnd,.025f,.15f,.09f);attachedStrength=F(attachedStrength,0,5,1.5f);independentStrength=F(independentStrength,0,5,1.5f);edgeWidth=F(edgeWidth,.01f,.3f,.10f);roughness=F(roughness,0,.3f,.08f);
   if(strokes!=null)foreach(var s in strokes){if(s==null)continue;s.start=F(s.start,0,.3f,0);s.end=F(s.end,s.start+.04f,.7f,s.start+.2f);s.peak=F(s.peak,s.start+.005f,s.end-.02f,s.start+.02f);s.tear=F(s.tear,s.peak,s.end-.015f,s.peak);s.outer=F(s.outer,s.peak,s.end-.01f,s.peak);s.core=F(s.core,s.outer+.005f,s.end-.003f,s.outer+.02f);s.attached=F(s.attached,0,2,1);s.travel=Safe(s.travel);s.turn=Safe(s.turn);}
   if(bolts!=null)foreach(var b in bolts){if(b==null)continue;b.start=F(b.start,0,.4f,0);b.end=F(b.end,b.start+.04f,.8f,b.start+.2f);b.grow=F(b.grow,.005f,b.end-b.start,.018f);b.width=F(b.width,.005f,.12f,.035f);b.motion=F(b.motion,0,.4f,.13f);b.travel=Safe(b.travel);if(b.points!=null)for(int i=0;i<b.points.Length;i++)b.points[i]=Safe(b.points[i]);}
  }
  static Vector3 Safe(Vector3 v)=>new Vector3(F(v.x,-5,5,0),F(v.y,-5,5,0),F(v.z,-5,5,0));
  void OnValidate()=>ValidateValues();
 }
 [CustomEditor(typeof(BlackFlashStrokeProfile)),CanEditMultipleObjects]public sealed class BlackFlashStrokeInspector:UnityEditor.Editor{
  public override void OnInspectorGUI(){serializedObject.Update();EditorGUILayout.HelpBox("독립 V2 QA · A는 기존 Fractured D · B/C는 중심 보조 이외에 동일합니다. 실제 전투 REV1은 유지합니다.",MessageType.Info);
   string[] f={"model","control","blackShader","redShader","size","broadWidth","thinLength","motion","dissolveSpeed","centerEnabled","centerSize","centerEnd","attachedStrength","independentStrength","edgeWidth","roughness","blackColor","redColor","strokes","bolts"};
   string[] l={"새 파열 모델","보호된 Fractured 대조 설정","검정 셰이더","붉은 에너지 셰이더","전체 크기","굵은 획 폭 배율","가는 획 길이 배율","개별 이동 속도 배율","소거 속도 배율","C 중심 보조 사용","중심 보조 크기","중심 보조 수명 (초)","부착 발광 강도","독립 방전 강도","부착 발광 폭","먹물 외곽 불규칙성","검은 주력 색","붉은 주력 색","검은 획별 시간·이동","독립 붉은 방전"};for(int i=0;i<f.Length;i++){var property=serializedObject.FindProperty(f[i]);if(f[i]=="strokes"||f[i]=="bolts"){property.isExpanded=EditorGUILayout.Foldout(property.isExpanded,l[i],true);if(property.isExpanded){EditorGUI.indentLevel++;for(int k=0;k<property.arraySize;k++)EditorGUILayout.PropertyField(property.GetArrayElementAtIndex(k),new GUIContent((f[i]=="strokes"?"검은 획 ":"독립 방전 ")+k),true);EditorGUI.indentLevel--;}}else EditorGUILayout.PropertyField(property,new GUIContent(l[i]),true);}serializedObject.ApplyModifiedProperties();}
 }
 [CustomPropertyDrawer(typeof(BlackFlashStrokeTiming))]public sealed class BlackFlashStrokeTimingDrawer:PropertyDrawer{
  public override float GetPropertyHeight(SerializedProperty p,GUIContent label)=>p.isExpanded?10*(EditorGUIUtility.singleLineHeight+2):EditorGUIUtility.singleLineHeight;
  public override void OnGUI(Rect r,SerializedProperty p,GUIContent label){EditorGUI.BeginProperty(r,label,p);r.height=EditorGUIUtility.singleLineHeight;p.isExpanded=EditorGUI.Foldout(r,p.isExpanded,label,true);if(p.isExpanded){string[] f={"start","peak","tear","outer","core","end","travel","turn","attached"};string[] l={"시작 (초)","최대 파열 (초)","형태 전환 시작 (초)","외곽 소거 시작 (초)","중심 소거 시작 (초)","획 종료 (초)","실제 분출·이탈 이동","방향 변화 (도)","부착 발광 배율"};EditorGUI.indentLevel++;for(int i=0;i<f.Length;i++){r.y+=r.height+2;EditorGUI.PropertyField(r,p.FindPropertyRelative(f[i]),new GUIContent(l[i]),true);}EditorGUI.indentLevel--;}EditorGUI.EndProperty();}
 }
 [CustomPropertyDrawer(typeof(BlackFlashStrokeBolt))]public sealed class BlackFlashStrokeBoltDrawer:PropertyDrawer{
  public override float GetPropertyHeight(SerializedProperty p,GUIContent l){var points=p.FindPropertyRelative("points");return p.isExpanded?(8+(points.isExpanded?points.arraySize+1:0))*(EditorGUIUtility.singleLineHeight+2):EditorGUIUtility.singleLineHeight;}
  public override void OnGUI(Rect r,SerializedProperty p,GUIContent label){EditorGUI.BeginProperty(r,label,p);r.height=EditorGUIUtility.singleLineHeight;p.isExpanded=EditorGUI.Foldout(r,p.isExpanded,label,true);if(p.isExpanded){string[] f={"start","grow","end","width","motion","travel"};string[] l={"점화 시작 (초)","빠르게 뻗는 기간 (초)","독립 종료 (초)","방전 굵기","경로 변화 강도","독립 이탈 이동"};EditorGUI.indentLevel++;for(int i=0;i<f.Length;i++){r.y+=r.height+2;EditorGUI.PropertyField(r,p.FindPropertyRelative(f[i]),new GUIContent(l[i]),true);}var a=p.FindPropertyRelative("points");r.y+=r.height+2;a.isExpanded=EditorGUI.Foldout(r,a.isExpanded,"직접 작성한 3D 경로",true);if(a.isExpanded){r.y+=r.height+2;a.arraySize=Mathf.Clamp(EditorGUI.IntField(r,"경로 점 개수",a.arraySize),2,12);for(int i=0;i<a.arraySize;i++){r.y+=r.height+2;EditorGUI.PropertyField(r,a.GetArrayElementAtIndex(i),new GUIContent("경로 점 "+i),true);}}EditorGUI.indentLevel--;}EditorGUI.EndProperty();}
 }
}
