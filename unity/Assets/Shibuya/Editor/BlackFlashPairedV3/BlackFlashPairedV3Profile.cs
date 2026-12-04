using System;
using UnityEngine;
using UnityEditor;
namespace JJKGame.Shibuya.EditorTools {
 [Serializable]public sealed class BlackFlashV3Placement {public Vector3 rotation,offset;public float scale=1;}
 [Serializable]public sealed class BlackFlashV3Timing {public float tearDelay,erosionDelay,endDelay;}
 public sealed class BlackFlashPairedV3Profile:ScriptableObject {
  public BlackFlashPairedPolishProfile baseline;public Shader energyShader;
  public BlackFlashV3Placement[] placements={
   new BlackFlashV3Placement{offset=new Vector3(.01f,-.02f,.02f)},
   new BlackFlashV3Placement{rotation=new Vector3(0,145,-8),offset=new Vector3(.035f,-.03f,.12f),scale=.96f},
   new BlackFlashV3Placement{rotation=new Vector3(8,-9,-6),offset=new Vector3(.02f,.06f,.04f),scale=.78f},
   new BlackFlashV3Placement{rotation=new Vector3(0,-18,-24),offset=new Vector3(.08f,-.035f,.05f),scale=.88f},
   new BlackFlashV3Placement{rotation=new Vector3(-8,10,23),offset=new Vector3(.05f,.02f,-.18f),scale=.94f}
  };
  public BlackFlashV3Timing[] timing={
   new BlackFlashV3Timing{tearDelay=.022f,erosionDelay=.024f,endDelay=.010f},
   new BlackFlashV3Timing{tearDelay=.035f,erosionDelay=.030f,endDelay=-.010f},
   new BlackFlashV3Timing{tearDelay=-.006f,erosionDelay=-.008f,endDelay=-.012f},
   new BlackFlashV3Timing{tearDelay=.010f,erosionDelay=.004f,endDelay=-.008f},
   new BlackFlashV3Timing{tearDelay=.006f,erosionDelay=-.006f,endDelay=-.006f}
  };
  public float baseEnergy=.95f,brightnessVariation=.5f,widthVariation=.55f,pulseStrength=1.6f,pulseInterval=.075f,pulseDuration=.030f,newBoundaryStrength=.50f,boundaryLookback=.016f;
  static float F(float x,float lo,float hi,float d)=>Mathf.Clamp(float.IsFinite(x)?x:d,lo,hi);
  public void ValidateValues(){baseEnergy=F(baseEnergy,.4f,2,.95f);brightnessVariation=F(brightnessVariation,0,.8f,.5f);widthVariation=F(widthVariation,0,.8f,.55f);pulseStrength=F(pulseStrength,0,3,1.6f);pulseInterval=F(pulseInterval,.04f,.15f,.075f);pulseDuration=F(pulseDuration,.015f,.06f,.030f);newBoundaryStrength=F(newBoundaryStrength,0,2,.5f);boundaryLookback=F(boundaryLookback,.006f,.03f,.016f);
   if(placements!=null)foreach(var p in placements){if(p==null)continue;p.scale=F(p.scale,.7f,1.1f,1);p.rotation=Safe(p.rotation,-180,180);p.offset=Safe(p.offset,-.3f,.3f);}
   if(timing!=null)foreach(var t in timing){if(t==null)continue;t.tearDelay=F(t.tearDelay,-.02f,.05f,0);t.erosionDelay=F(t.erosionDelay,-.02f,.05f,0);t.endDelay=F(t.endDelay,-.02f,.025f,0);}}
  static Vector3 Safe(Vector3 v,float lo,float hi)=>new Vector3(F(v.x,lo,hi,0),F(v.y,lo,hi,0),F(v.z,lo,hi,0));
  void OnValidate()=>ValidateValues();
 }
 [CustomEditor(typeof(BlackFlashPairedV3Profile)),CanEditMultipleObjects]public sealed class BlackFlashPairedV3Inspector:UnityEditor.Editor {
  public override void OnInspectorGUI(){serializedObject.Update();EditorGUILayout.HelpBox("V2 D를 보존한 독립 비교층입니다. A=배치 / R=발광 / T=시간 / ART=결합. 실제 전투 REV1은 변경하지 않습니다.",MessageType.Info);
   string[] f={"baseline","energyShader","baseEnergy","brightnessVariation","widthVariation","pulseStrength","pulseInterval","pulseDuration","newBoundaryStrength","boundaryLookback"};
   string[] l={"보존된 V2 D 설정","붉은 에너지 보완 셰이더","기본 붉은 에너지 강도","구간별 밝기 변화","구간별 발광 폭 변화","국소 순간 발광 강도","발광 파동 간격 (초)","짧은 발광 지속 폭 (초)","새로 드러난 경계 강조","경계 변화 비교 간격 (초)"};for(int i=0;i<f.Length;i++)EditorGUILayout.PropertyField(serializedObject.FindProperty(f[i]),new GUIContent(l[i]),true);
   foreach(string field in new[]{"placements","timing"}){var a=serializedObject.FindProperty(field);a.isExpanded=EditorGUILayout.Foldout(a.isExpanded,field=="placements"?"A · 획별 배치":"T · 획별 시간 차이",true);if(a.isExpanded){EditorGUI.indentLevel++;for(int i=0;i<a.arraySize;i++)EditorGUILayout.PropertyField(a.GetArrayElementAtIndex(i),new GUIContent("파열 "+i),true);EditorGUI.indentLevel--;}}serializedObject.ApplyModifiedProperties();}
 }
 [CustomPropertyDrawer(typeof(BlackFlashV3Placement))]public sealed class BlackFlashV3PlacementDrawer:PropertyDrawer {
  public override float GetPropertyHeight(SerializedProperty p,GUIContent l)=>p.isExpanded?4*(EditorGUIUtility.singleLineHeight+2):EditorGUIUtility.singleLineHeight;
  public override void OnGUI(Rect r,SerializedProperty p,GUIContent l){EditorGUI.BeginProperty(r,l,p);r.height=EditorGUIUtility.singleLineHeight;p.isExpanded=EditorGUI.Foldout(r,p.isExpanded,l,true);if(p.isExpanded){EditorGUI.indentLevel++;string[] f={"rotation","offset","scale"},n={"방향 편차 (도)","시작 위치·깊이 편차 (m)","획 전체 크기 배율"};for(int i=0;i<f.Length;i++){r.y+=r.height+2;EditorGUI.PropertyField(r,p.FindPropertyRelative(f[i]),new GUIContent(n[i]),true);}EditorGUI.indentLevel--;}EditorGUI.EndProperty();}
 }
 [CustomPropertyDrawer(typeof(BlackFlashV3Timing))]public sealed class BlackFlashV3TimingDrawer:PropertyDrawer {
  public override float GetPropertyHeight(SerializedProperty p,GUIContent l)=>p.isExpanded?4*(EditorGUIUtility.singleLineHeight+2):EditorGUIUtility.singleLineHeight;
  public override void OnGUI(Rect r,SerializedProperty p,GUIContent l){EditorGUI.BeginProperty(r,l,p);r.height=EditorGUIUtility.singleLineHeight;p.isExpanded=EditorGUI.Foldout(r,p.isExpanded,l,true);if(p.isExpanded){EditorGUI.indentLevel++;string[] f={"tearDelay","erosionDelay","endDelay"},n={"Peak 유지·찢김 지연 (초)","외곽 소거 시작 차이 (초)","획 종료 시각 차이 (초)"};for(int i=0;i<f.Length;i++){r.y+=r.height+2;EditorGUI.PropertyField(r,p.FindPropertyRelative(f[i]),new GUIContent(n[i]),true);}EditorGUI.indentLevel--;}EditorGUI.EndProperty();}
 }
}
