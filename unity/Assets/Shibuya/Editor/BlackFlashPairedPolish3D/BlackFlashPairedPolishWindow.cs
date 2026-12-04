using UnityEditor;
using UnityEngine;
namespace JJKGame.Shibuya.EditorTools {
 public sealed class BlackFlashPairedPolishWindow:EditorWindow {
  BlackFlashPairedPolishProfile profile;BlackFlashPairedPolishPreview preview;int candidate=3,layer,stage,scene,isolate;float age=.055f,yaw,pitch=18.435f,speed=1;bool play,loop=true,orbit;double last;
  [MenuItem("JJK Game/시부야 PASS4H/흑섬 Paired Burst Polish V2")]
  static void Open()=>GetWindow<BlackFlashPairedPolishWindow>("검붉은 파열 V2 검수");
  void OnEnable(){profile=AssetDatabase.LoadAssetAtPath<BlackFlashPairedPolishProfile>(BlackFlashPairedPolishPreview.ProfilePath);last=EditorApplication.timeSinceStartup;EditorApplication.update+=Tick;}
  void OnDisable(){EditorApplication.update-=Tick;preview?.Dispose();preview=null;}
  void Tick(){double now=EditorApplication.timeSinceStartup;float dt=(float)(now-last);last=now;if(orbit){yaw+=dt*90;Repaint();}if(play){age+=dt*speed;float end=scene==1?1:.5f;if(age>end){age=loop?0:end;if(!loop)play=false;}Repaint();}}
  void Rebuild(){preview?.Dispose();preview=null;if(profile!=null)preview=new BlackFlashPairedPolishPreview(profile,candidate);}
  void OnGUI(){EditorGUILayout.HelpBox("독립 Edit Mode QA · A는 원본 CLUSTER · D는 형상/외곽/애니메이션 복합 변경입니다. E↔D로 추가 찢김을 비교하세요. 실제 전투 REV1 유지.",MessageType.Info);
   EditorGUI.BeginChangeCheck();profile=(BlackFlashPairedPolishProfile)EditorGUILayout.ObjectField("새 QA 설정",profile,typeof(BlackFlashPairedPolishProfile),false);candidate=EditorGUILayout.Popup("비교 후보",candidate,BlackFlashPairedPolishPreview.Candidates);if(EditorGUI.EndChangeCheck())Rebuild();
   if(profile==null){if(GUILayout.Button("새 QA 설정 준비")){BlackFlashPairedPolishValidation.Prepare();profile=AssetDatabase.LoadAssetAtPath<BlackFlashPairedPolishProfile>(BlackFlashPairedPolishPreview.ProfilePath);}return;}
   layer=EditorGUILayout.Popup("표시 레이어",layer,BlackFlashPairedPolishPreview.Layers);isolate=EditorGUILayout.Popup("표시할 획",isolate,new[]{"전체 CLUSTER","획 0","획 1","획 2","획 3","획 4"});scene=EditorGUILayout.Popup("접합부 검수 장면",scene,BlackFlashPairedPolishPreview.Scenes);stage=EditorGUILayout.Popup("배경",stage,new[]{"동일 회색","도로·캐릭터 대리물"});orbit=EditorGUILayout.Toggle("360도 자동 회전",orbit);
   EditorGUILayout.BeginHorizontal();if(GUILayout.Button(play?"일시정지":"재생")){play=!play;last=EditorApplication.timeSinceStartup;}if(GUILayout.Button("처음"))age=0;loop=GUILayout.Toggle(loop,"반복");speed=GUILayout.Toggle(speed==.5f,"0.5배속")?.5f:1;EditorGUILayout.EndHorizontal();age=EditorGUILayout.Slider("고정 검수 시각 (초)",age,0,scene==1?1:.5f);
   EditorGUILayout.BeginHorizontal();for(int i=0;i<5;i++)if(GUILayout.Button(new[]{"정면","45도","측면","후면","상단"}[i])){yaw=new[]{0,45,90,180,0}[i];pitch=i==4?78:18.435f;}EditorGUILayout.EndHorizontal();EditorGUILayout.BeginHorizontal();if(GUILayout.Button("설정 선택"))Selection.activeObject=profile;if(GUILayout.Button("설정 다시 읽기"))Rebuild();if(GUILayout.Button("임시 자원 정리")){preview?.Dispose();preview=null;play=false;}EditorGUILayout.EndHorizontal();
   Rect rect=GUILayoutUtility.GetRect(100,100,GUILayout.ExpandWidth(true),GUILayout.ExpandHeight(true));if(Event.current.type==EventType.MouseDrag&&rect.Contains(Event.current.mousePosition)){yaw+=Event.current.delta.x*.6f;pitch=Mathf.Clamp(pitch+Event.current.delta.y*.4f,-80,85);Event.current.Use();Repaint();}
   try{if(preview==null)Rebuild();preview.DebugScene=scene;preview.Isolate=isolate-1;if(Event.current.type==EventType.Repaint)GUI.DrawTexture(rect,preview.Render(rect,age,yaw,pitch,layer,stage),ScaleMode.StretchToFill,false);}catch(System.Exception e){play=false;EditorGUILayout.HelpBox(e.ToString(),MessageType.Error);}
  }
 }
}
