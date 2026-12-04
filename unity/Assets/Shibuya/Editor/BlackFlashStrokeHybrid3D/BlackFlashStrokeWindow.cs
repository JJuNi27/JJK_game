using UnityEditor;
using UnityEngine;
namespace JJKGame.Shibuya.EditorTools{
 public sealed class BlackFlashStrokeWindow:EditorWindow{
  BlackFlashStrokeProfile profile;BlackFlashStrokePreview preview;int candidate=1,layer,stage;float age=.06f,yaw,pitch=18.435f,speed=1;bool play,loop=true,orbit,center=true;double last;
  [MenuItem("JJK Game/시부야 PASS4H/흑섬 Stroke-first Hybrid R&D")]
  static void Open()=>GetWindow<BlackFlashStrokeWindow>("흑섬 V2 획 군집 QA");
  void OnEnable(){profile=AssetDatabase.LoadAssetAtPath<BlackFlashStrokeProfile>(BlackFlashStrokePreview.ProfilePath);last=EditorApplication.timeSinceStartup;EditorApplication.update+=Tick;}
  void OnDisable(){EditorApplication.update-=Tick;preview?.Dispose();preview=null;}
  void Tick(){double now=EditorApplication.timeSinceStartup;float dt=(float)(now-last);last=now;if(orbit){yaw+=dt*90;Repaint();}if(play){age+=dt*speed;if(age>.5f){if(loop)age=0;else{age=.5f;play=false;}}Repaint();}}
  void Rebuild(){preview?.Dispose();preview=null;if(profile!=null)preview=new BlackFlashStrokePreview(profile,candidate);}
  void OnGUI(){EditorGUILayout.HelpBox("독립 Edit Mode R&D · A는 원본 Fractured D · B/C의 차이는 짧은 중심 보조뿐입니다. 실제 피해·전투 REV1은 변경하지 않습니다.",MessageType.Info);
   EditorGUI.BeginChangeCheck();profile=(BlackFlashStrokeProfile)EditorGUILayout.ObjectField("독립 QA 설정",profile,typeof(BlackFlashStrokeProfile),false);candidate=EditorGUILayout.Popup("비교 후보",candidate,BlackFlashStrokePreview.Candidates);if(EditorGUI.EndChangeCheck())Rebuild();
   if(profile==null){if(GUILayout.Button("새 QA 설정 준비")){BlackFlashStrokeValidation.Prepare();profile=AssetDatabase.LoadAssetAtPath<BlackFlashStrokeProfile>(BlackFlashStrokePreview.ProfilePath);Rebuild();}return;}
   layer=EditorGUILayout.Popup("표시 레이어",layer,BlackFlashStrokePreview.Layers);if(candidate==0&&layer>3)layer=0;stage=EditorGUILayout.Popup("검수 배경",stage,new[]{"같은 회색 배경","도로·캐릭터 대리물"});center=EditorGUILayout.Toggle("C 중심 보조 (B에는 적용 안 됨)",center);orbit=EditorGUILayout.Toggle("360도 자동 회전",orbit);
   EditorGUILayout.BeginHorizontal();if(GUILayout.Button(play?"일시정지":"재생")){if(age>=.5f)age=0;play=!play;last=EditorApplication.timeSinceStartup;}if(GUILayout.Button("처음"))age=0;loop=GUILayout.Toggle(loop,"반복");speed=GUILayout.Toggle(speed==.5f,"0.5배속")?.5f:1;EditorGUILayout.EndHorizontal();age=EditorGUILayout.Slider("검수 시각 (초)",age,0,.5f);
   EditorGUILayout.BeginHorizontal();string[] names={"정면","45도","측면","후면","상단"};float[] y={0,45,90,180,0};for(int i=0;i<5;i++)if(GUILayout.Button(names[i])){yaw=y[i];pitch=i==4?78:18.435f;}EditorGUILayout.EndHorizontal();EditorGUILayout.BeginHorizontal();if(GUILayout.Button("설정 선택"))Selection.activeObject=profile;if(GUILayout.Button("프로필 변경 다시 읽기"))Rebuild();EditorGUILayout.EndHorizontal();
   Rect rect=GUILayoutUtility.GetRect(100,100,GUILayout.ExpandHeight(true),GUILayout.ExpandWidth(true));if(Event.current.type==EventType.MouseDrag&&rect.Contains(Event.current.mousePosition)){yaw+=Event.current.delta.x*.6f;pitch=Mathf.Clamp(pitch+Event.current.delta.y*.4f,-80,85);Event.current.Use();Repaint();}
   try{if(preview==null)Rebuild();preview.CenterEnabled=center;if(Event.current.type==EventType.Repaint)GUI.DrawTexture(rect,preview.Render(rect,age,yaw,pitch,layer,stage),ScaleMode.StretchToFill,false);}catch(System.Exception e){play=false;EditorGUILayout.HelpBox(e.Message,MessageType.Error);}
  }
 }
}
