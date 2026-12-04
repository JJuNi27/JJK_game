using UnityEngine;
using UnityEditor;

namespace JJKGame.Shibuya.EditorTools {
    public sealed class BlackFlashL7Window:EditorWindow {
        BlackFlashL7Profile profile;BlackFlashL7Preview preview;
        int candidate=2,stage,debug,fixture;float age=.125f,yaw,pitch=18.435f,speed=1;bool play,loop=true,orbit,enabled=true,released,wide;double last;
        [MenuItem("JJK Game/시부야 PASS4H/흑섬 L7 추가 파열 R&D")]
        static void Open()=>GetWindow<BlackFlashL7Window>("L7 공간 추가 파열 비교");
        void OnEnable(){profile=AssetDatabase.LoadAssetAtPath<BlackFlashL7Profile>(BlackFlashL7Preview.ProfilePath);EditorApplication.update+=Tick;last=EditorApplication.timeSinceStartup;}
        void OnDisable(){EditorApplication.update-=Tick;preview?.Dispose();preview=null;}
        void Tick(){double now=EditorApplication.timeSinceStartup;float dt=(float)(now-last);last=now;if(play){age+=dt*speed;if(age>.4f){age=loop?0:.4f;if(!loop)play=false;}Repaint();}if(orbit){yaw+=dt*90;Repaint();}}
        void Rebuild(){released=false;preview?.Dispose();preview=profile==null?null:new BlackFlashL7Preview(profile,candidate);}
        void OnGUI(){EditorGUILayout.HelpBox("기준은 보존된 G+P-CT입니다. 추가 세트 A/B/C의 절단·국소 꺾임·깊이 점화를 비교합니다. 실제 전투 REV1과 기존 G/L4는 변경하지 않습니다.",MessageType.Info);
            EditorGUI.BeginChangeCheck();profile=(BlackFlashL7Profile)EditorGUILayout.ObjectField("추가 파열 QA 설정",profile,typeof(BlackFlashL7Profile),false);candidate=EditorGUILayout.Popup("비교 후보",candidate,BlackFlashL7Preview.Names);if(EditorGUI.EndChangeCheck())Rebuild();if(profile==null){if(GUILayout.Button("새 QA 설정 준비")){BlackFlashL7Validation.Prepare();profile=AssetDatabase.LoadAssetAtPath<BlackFlashL7Profile>(BlackFlashL7Preview.ProfilePath);}return;}
            stage=EditorGUILayout.Popup("검수 구도",stage,new[]{"효과만","도로·캐릭터 대리물"});debug=EditorGUILayout.Popup("표시 모드",debug,new[]{"검정·붉은 외곽·후광 합성","최전방 세트 식별 (회색=G / 청록=A / 노랑=B / 보라=C)"});fixture=EditorGUILayout.Popup("가림·접합 검증",fixture,new[]{"실제 파열 후보","같은 세트의 맞닿은 형상","B가 앞 / A가 뒤","A가 앞 / B가 뒤","전경 벽으로 보조 파열 가림"});enabled=EditorGUILayout.Toggle("L7 추가 파열 사용",enabled);orbit=EditorGUILayout.Toggle("자동 360도 회전",orbit);
            EditorGUILayout.BeginHorizontal();if(GUILayout.Button(play?"일시정지":"재생")){released=false;play=!play;last=EditorApplication.timeSinceStartup;}if(GUILayout.Button("처음"))age=0;loop=GUILayout.Toggle(loop,"반복");speed=GUILayout.Toggle(speed==.5f,"0.5배속")?.5f:1;EditorGUILayout.EndHorizontal();age=EditorGUILayout.Slider("시각 (초)",age,0,.4f);
            wide=EditorGUILayout.Toggle("넓은 검수 구도 (원본 카메라 보존)",wide);
            EditorGUILayout.BeginHorizontal();for(int i=0;i<5;i++)if(GUILayout.Button(new[]{"정면","45도","측면","후면","상단"}[i])){yaw=new[]{0,45,90,180,0}[i];pitch=i==4?78:18.435f;}if(GUILayout.Button("125ms 고정")){age=.125f;play=false;}EditorGUILayout.EndHorizontal();
            EditorGUILayout.BeginHorizontal();if(GUILayout.Button("설정 선택"))Selection.activeObject=profile;if(GUILayout.Button("설정 다시 읽기"))Rebuild();if(GUILayout.Button("임시 자원 정리")){preview?.Dispose();preview=null;play=orbit=false;released=true;}EditorGUILayout.EndHorizontal();if(released)return;
            var r=GUILayoutUtility.GetRect(100,100,GUILayout.ExpandWidth(true),GUILayout.ExpandHeight(true));if(Event.current.type==EventType.MouseDrag&&r.Contains(Event.current.mousePosition)){yaw+=Event.current.delta.x*.6f;pitch=Mathf.Clamp(pitch+Event.current.delta.y*.4f,-70,85);Event.current.Use();Repaint();}
            try{if(preview==null)Rebuild();preview.Enabled=enabled;preview.Fixture=fixture;preview.WideFraming=wide;if(Event.current.type==EventType.Repaint)GUI.DrawTexture(r,preview.Render(r,age,yaw,pitch,stage,debug),ScaleMode.StretchToFill,false);}catch(System.Exception e){play=false;EditorGUILayout.HelpBox(e.ToString(),MessageType.Error);}
        }
    }
}
