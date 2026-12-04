using UnityEditor;
using UnityEngine;
namespace JJKGame.Shibuya.EditorTools {
 public sealed class BlackFlashPairedWindow:EditorWindow {
  BlackFlashPairedProfile profile;BlackFlashPairedPreview preview;int candidate=1,layer,stage;float age=.055f,yaw,pitch=18.435f,speed=1;bool play,loop=true,orbit,discharge;double last;
  [MenuItem("JJK Game/시부야 PASS4H/흑섬 Paired Burst Stroke R&D")]
  static void Open()=>GetWindow<BlackFlashPairedWindow>("검붉은 결합 파열 QA");
  void OnEnable(){profile=AssetDatabase.LoadAssetAtPath<BlackFlashPairedProfile>(BlackFlashPairedPreview.ProfilePath);last=EditorApplication.timeSinceStartup;EditorApplication.update+=Tick;}
  void OnDisable(){EditorApplication.update-=Tick;preview?.Dispose();preview=null;}
  void Tick(){double now=EditorApplication.timeSinceStartup;float dt=(float)(now-last);last=now;if(orbit){yaw+=90*dt;Repaint();}if(play){age+=dt*speed;if(age>.5f){age=loop?0:.5f;if(!loop)play=false;}Repaint();}}
  void Rebuild(){preview?.Dispose();preview=null;if(profile!=null)preview=new BlackFlashPairedPreview(profile,candidate);}
  void OnGUI(){EditorGUILayout.HelpBox("독립 Edit Mode 시제품 · 실제 전투 REV1 유지 · CONTROL은 원본 B · 화면 외곽 합성은 QA 전용이며 전투 카메라를 변경하지 않습니다.",MessageType.Info);
   EditorGUI.BeginChangeCheck();profile=(BlackFlashPairedProfile)EditorGUILayout.ObjectField("독립 QA 설정",profile,typeof(BlackFlashPairedProfile),false);candidate=EditorGUILayout.Popup("비교 후보",candidate,BlackFlashPairedPreview.Candidates);if(EditorGUI.EndChangeCheck())Rebuild();
   if(profile==null){if(GUILayout.Button("새 QA 설정 준비")){BlackFlashPairedValidation.Prepare();profile=AssetDatabase.LoadAssetAtPath<BlackFlashPairedProfile>(BlackFlashPairedPreview.ProfilePath);}return;}
   layer=EditorGUILayout.Popup("표시 레이어",layer,BlackFlashPairedPreview.Layers);stage=EditorGUILayout.Popup("검수 배경",stage,new[]{"같은 회색 배경","도로·캐릭터 대리물"});discharge=EditorGUILayout.Toggle("보조 독립 방전 (새 후보만)",discharge);orbit=EditorGUILayout.Toggle("360도 자동 회전",orbit);
   EditorGUILayout.BeginHorizontal();if(GUILayout.Button(play?"일시정지":"재생")){if(age>=.5f)age=0;play=!play;last=EditorApplication.timeSinceStartup;}if(GUILayout.Button("처음"))age=0;loop=GUILayout.Toggle(loop,"반복");speed=GUILayout.Toggle(speed==.5f,"0.5배속")?.5f:1;EditorGUILayout.EndHorizontal();age=EditorGUILayout.Slider("고정 검수 시각 (초)",age,0,.5f);
   EditorGUILayout.BeginHorizontal();string[] names={"정면","45도","측면","후면","상단"};for(int i=0;i<5;i++)if(GUILayout.Button(names[i])){yaw=new[]{0,45,90,180,0}[i];pitch=i==4?78:18.435f;}EditorGUILayout.EndHorizontal();EditorGUILayout.BeginHorizontal();if(GUILayout.Button("설정 선택"))Selection.activeObject=profile;if(GUILayout.Button("프로필 다시 읽기"))Rebuild();if(GUILayout.Button("임시 자원 정리")){preview?.Dispose();preview=null;play=false;}EditorGUILayout.EndHorizontal();
   var r=GUILayoutUtility.GetRect(100,100,GUILayout.ExpandHeight(true),GUILayout.ExpandWidth(true));if(Event.current.type==EventType.MouseDrag&&r.Contains(Event.current.mousePosition)){yaw+=Event.current.delta.x*.6f;pitch=Mathf.Clamp(pitch+Event.current.delta.y*.4f,-80,85);Event.current.Use();Repaint();}
   try{if(preview==null)Rebuild();preview.Discharge=discharge;if(Event.current.type==EventType.Repaint)GUI.DrawTexture(r,preview.Render(r,age,yaw,pitch,layer,stage),ScaleMode.StretchToFill,false);}catch(System.Exception e){play=false;EditorGUILayout.HelpBox(e.ToString(),MessageType.Error);}
  }
 }
}
