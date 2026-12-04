using UnityEngine;
using UnityEditor;
namespace JJKGame.Shibuya.EditorTools {
 public sealed class BlackFlashPairedPolishProfile:ScriptableObject {
  public BlackFlashPairedProfile source;public GameObject model;public Shader surfaceShader,unionShader;
  public float cameraDistance=11.5f,length=1,width=1,rootThickness=1,depth=1,tipSplit=1;
  public float rimWidth=2.7f,rimBrightness=1.35f,widthIrregularity=.45f,brightnessIrregularity=.45f,unionTolerance;
  public bool unified=true;
  public float birthSpeed=1.45f,expansion=1.12f,tearAdvance=.018f,separation=1,erosionSpeed=1.25f,endStagger=.003f;
  static float F(float v,float lo,float hi,float d)=>Mathf.Clamp(float.IsFinite(v)?v:d,lo,hi);
  public void ValidateValues(){cameraDistance=F(cameraDistance,8,16,11.5f);length=F(length,.5f,1.7f,1);width=F(width,.3f,1.6f,1);rootThickness=F(rootThickness,.3f,1.4f,1);depth=F(depth,.4f,2,1);tipSplit=F(tipSplit,0,2,1);rimWidth=F(rimWidth,.5f,7,2.7f);rimBrightness=F(rimBrightness,0,4,1.35f);widthIrregularity=F(widthIrregularity,0,.85f,.45f);brightnessIrregularity=F(brightnessIrregularity,0,.85f,.45f);unionTolerance=F(unionTolerance,0,.08f,0);birthSpeed=F(birthSpeed,.5f,3,1.45f);expansion=F(expansion,1,1.5f,1.12f);tearAdvance=F(tearAdvance,0,.04f,.018f);separation=F(separation,0,1.5f,1);erosionSpeed=F(erosionSpeed,.5f,2,1.25f);endStagger=F(endStagger,0,.02f,.003f);}
  void OnValidate()=>ValidateValues();
 }
 [CustomEditor(typeof(BlackFlashPairedPolishProfile)),CanEditMultipleObjects] public sealed class BlackFlashPairedPolishInspector:UnityEditor.Editor {
  public override void OnInspectorGUI(){serializedObject.Update();EditorGUILayout.HelpBox("A는 기존 CLUSTER 그대로 · B는 새 형상 · C는 외곽 통합 · E는 형상+통합 · D는 여기에 과감한 찢김을 추가합니다. 실제 전투와 분리된 QA입니다.",MessageType.Info);
   string[] fields={"source","model","surfaceShader","unionShader","cameraDistance","length","width","rootThickness","depth","tipSplit","rimWidth","rimBrightness","widthIrregularity","brightnessIrregularity","unified","unionTolerance","birthSpeed","expansion","tearAdvance","separation","erosionSpeed","endStagger"};
   string[] labels={"보존된 Paired 대조 설정","얇고 긴 새 입체 모델","공유 입체·찢김 셰이더","통합 외곽 셰이더","공통 QA 카메라 거리 (A~E)","파열 길이 배율 (B·D·E)","파열 폭 배율 (B·D·E)","뿌리 두께 배율","깊이 분포 배율","말단 갈라짐 강도","붉은 외곽 폭 (480화면 기준 픽셀)","붉은 발광 강도","외곽 폭 불규칙성","외곽 밝기 불규칙성","접합부 내부 경계 제거 (C·D·E)","가시 마스크 합성 허용 오차","초기 분출 속도 배율 (D)","추가 파열 확장량 (D)","찢김 시작 앞당김 (초, D)","조각 분리·뒤틀림 강도 (D)","외곽 소거 속도 배율 (D)","획별 추가 종료 시차 (초, D)"};
   for(int i=0;i<fields.Length;i++)EditorGUILayout.PropertyField(serializedObject.FindProperty(fields[i]),new GUIContent(labels[i]),true);
   var a=serializedObject.FindProperty("length");var b=serializedObject.FindProperty("width");if(!a.hasMultipleDifferentValues&&!b.hasMultipleDifferentValues)EditorGUILayout.LabelField("기본 조형 대비 길이/폭 배율",(a.floatValue/Mathf.Max(.01f,b.floatValue)).ToString("F2"));
   serializedObject.ApplyModifiedProperties();
  }
 }
}
