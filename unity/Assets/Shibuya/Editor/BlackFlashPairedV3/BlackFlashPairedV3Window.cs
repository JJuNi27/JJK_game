using UnityEngine;
using UnityEditor;
namespace JJKGame.Shibuya.EditorTools {
 public sealed class BlackFlashPairedV3Window:EditorWindow {
  BlackFlashPairedV3Profile profile;BlackFlashPairedV3Preview preview;int candidate=4,layer,stage;float age=.055f,yaw,pitch=18.435f,speed=1;bool play,loop=true,orbit,released;double last;
  [MenuItem("JJK Game/시부야 PASS4H/흑섬 Paired Burst Polish V3")]
  static void Open()=>GetWindow<BlackFlashPairedV3Window>("검붉은 파열 V3 비교");
  void OnEnable(){profile=AssetDatabase.LoadAssetAtPath<BlackFlashPairedV3Profile>(BlackFlashPairedV3Preview.ProfilePath);last=EditorApplication.timeSinceStartup;EditorApplication.update+=Tick;}
  void OnDisable(){EditorApplication.update-=Tick;preview?.Dispose();preview=null;}
  void Tick(){double now=EditorApplication.timeSinceStartup;float dt=(float)(now-last);last=now;if(orbit){yaw+=dt*90;Repaint();}if(play){age+=dt*speed;if(age>.5f){age=loop?0:.5f;if(!loop)play=false;}Repaint();}}
  void Rebuild(){released=false;preview?.Dispose();preview=null;if(profile!=null)preview=new BlackFlashPairedV3Preview(profile,candidate);}
  void OnGUI(){EditorGUILayout.HelpBox("V2 D 보존 · A=배치 / R=발광 / T=시간 / ART=결합 · 원본 메시와 Unified Rim을 재사용합니다. 실제 전투 교체 없음.",MessageType.Info);
   EditorGUI.BeginChangeCheck();profile=(BlackFlashPairedV3Profile)EditorGUILayout.ObjectField("V3 QA 설정",profile,typeof(BlackFlashPairedV3Profile),false);candidate=EditorGUILayout.Popup("비교 후보",candidate,BlackFlashPairedV3Preview.Names);if(EditorGUI.EndChangeCheck())Rebuild();if(profile==null){if(GUILayout.Button("새 QA 설정 준비")){BlackFlashPairedV3Validation.Prepare();profile=AssetDatabase.LoadAssetAtPath<BlackFlashPairedV3Profile>(BlackFlashPairedV3Preview.ProfilePath);}return;}
   layer=EditorGUILayout.Popup("표시 레이어",layer,new[]{"검정+붉은 외곽","검정만","붉은 외곽만","가시 영역 마스크"});stage=EditorGUILayout.Popup("검수 배경",stage,new[]{"동일 회색","도로·캐릭터 대리물"});orbit=EditorGUILayout.Toggle("자동 360도 회전",orbit);
   EditorGUILayout.BeginHorizontal();if(GUILayout.Button(play?"일시정지":"재생")){released=false;play=!play;last=EditorApplication.timeSinceStartup;}if(GUILayout.Button("처음"))age=0;loop=GUILayout.Toggle(loop,"반복");speed=GUILayout.Toggle(speed==.5f,"0.5배속")?.5f:1;EditorGUILayout.EndHorizontal();age=EditorGUILayout.Slider("고정 시각 (초)",age,0,.5f);
   EditorGUILayout.BeginHorizontal();for(int i=0;i<5;i++)if(GUILayout.Button(new[]{"정면","45도","측면","후면","상단"}[i])){yaw=new[]{0,45,90,180,0}[i];pitch=i==4?78:18.435f;}EditorGUILayout.EndHorizontal();EditorGUILayout.BeginHorizontal();if(GUILayout.Button("설정 선택"))Selection.activeObject=profile;if(GUILayout.Button("설정 다시 읽기"))Rebuild();if(GUILayout.Button("임시 자원 정리")){preview?.Dispose();preview=null;play=false;released=true;}EditorGUILayout.EndHorizontal();
   if(released){EditorGUILayout.HelpBox("임시 자원을 정리했습니다. 재생 또는 설정 다시 읽기로 미리보기를 준비합니다.",MessageType.Info);return;}
   Rect r=GUILayoutUtility.GetRect(100,100,GUILayout.ExpandHeight(true),GUILayout.ExpandWidth(true));if(Event.current.type==EventType.MouseDrag&&r.Contains(Event.current.mousePosition)){yaw+=Event.current.delta.x*.6f;pitch=Mathf.Clamp(pitch+Event.current.delta.y*.4f,-80,85);Event.current.Use();Repaint();}
   try{if(preview==null)Rebuild();if(Event.current.type==EventType.Repaint)GUI.DrawTexture(r,preview.Render(r,age,yaw,pitch,layer,stage),ScaleMode.StretchToFill,false);}catch(System.Exception e){play=false;EditorGUILayout.HelpBox(e.ToString(),MessageType.Error);}
  }
 }
}
