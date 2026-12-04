using UnityEngine;
using UnityEditor;

namespace JJKGame.Shibuya.EditorTools {
    public sealed class BlackFlashPressureWindow : EditorWindow {
        BlackFlashPressureProfile profile;BlackFlashPressurePreview preview;int candidate=3,stage;
        float age=.025f,yaw,pitch=18.435f,speed=1;bool play,loop=true,orbit,reference,enabled=true,palette,released;double last;
        [MenuItem("JJK Game/시부야 PASS4H/흑섬 L4 Pressure Rays R&D")]
        static void Open()=>GetWindow<BlackFlashPressureWindow>("L4 방향성 압력선 비교");
        void OnEnable(){profile=AssetDatabase.LoadAssetAtPath<BlackFlashPressureProfile>(BlackFlashPressurePreview.ProfilePath);last=EditorApplication.timeSinceStartup;EditorApplication.update+=Tick;}
        void OnDisable(){EditorApplication.update-=Tick;preview?.Dispose();preview=null;}
        void Tick(){double now=EditorApplication.timeSinceStartup;float dt=(float)(now-last);last=now;if(play){age+=dt*speed;if(age>.5f){age=loop?0:.5f;if(!loop)play=false;}Repaint();}if(orbit){yaw+=dt*90;Repaint();}}
        void Rebuild(){released=false;preview?.Dispose();preview=profile==null?null:new BlackFlashPressurePreview(profile,candidate);}
        void OnGUI(){EditorGUILayout.HelpBox("L4만 검수하는 독립 QA입니다. 사용자 지정 G(L2/L3)는 읽기 전용 보조 비교이며 최종 흑섬 합성이 아닙니다. BASE/T는 원본 붉은색, D/DT는 밝은 압력색입니다.",MessageType.Info);
            EditorGUI.BeginChangeCheck();profile=(BlackFlashPressureProfile)EditorGUILayout.ObjectField("압력선 QA 설정",profile,typeof(BlackFlashPressureProfile),false);candidate=EditorGUILayout.Popup("비교 후보",candidate,BlackFlashPressurePreview.Names);if(EditorGUI.EndChangeCheck())Rebuild();if(profile==null){if(GUILayout.Button("새 설정 준비")){BlackFlashPressureValidation.Prepare();profile=AssetDatabase.LoadAssetAtPath<BlackFlashPressureProfile>(BlackFlashPressurePreview.ProfilePath);}return;}
            stage=EditorGUILayout.Popup("검수 구도",stage,new[]{"L4 단독","도로·캐릭터 대리물"});reference=EditorGUILayout.Toggle("G(L2/L3) 참고 배경",reference);enabled=EditorGUILayout.Toggle("압력선 사용",enabled);palette=EditorGUILayout.Toggle("색상 통제 비교 (BASE 원본 아님)",palette);orbit=EditorGUILayout.Toggle("자동 360도 회전",orbit);
            EditorGUILayout.BeginHorizontal();if(GUILayout.Button(play?"일시정지":"재생")){released=false;play=!play;last=EditorApplication.timeSinceStartup;}if(GUILayout.Button("처음"))age=0;loop=GUILayout.Toggle(loop,"반복");speed=GUILayout.Toggle(speed==.5f,"0.5배속")?.5f:1;EditorGUILayout.EndHorizontal();age=EditorGUILayout.Slider("시각 (초)",age,0,.5f);
            EditorGUILayout.BeginHorizontal();for(int i=0;i<5;i++)if(GUILayout.Button(new[]{"정면","45도","측면","후면","상단"}[i])){yaw=new[]{0,45,90,180,0}[i];pitch=i==4?78:18.435f;}if(GUILayout.Button("25ms Peak 고정")){age=.025f;play=false;}EditorGUILayout.EndHorizontal();
            EditorGUILayout.BeginHorizontal();if(GUILayout.Button("설정 선택"))Selection.activeObject=profile;if(GUILayout.Button("설정 다시 읽기"))Rebuild();if(GUILayout.Button("임시 자원 정리")){preview?.Dispose();preview=null;released=true;play=orbit=false;}EditorGUILayout.EndHorizontal();if(released){EditorGUILayout.HelpBox("자원을 해제했습니다. 재생 또는 다시 읽기로 재개합니다.",MessageType.Info);return;}
            Rect r=GUILayoutUtility.GetRect(100,100,GUILayout.ExpandWidth(true),GUILayout.ExpandHeight(true));if(Event.current.type==EventType.MouseDrag&&r.Contains(Event.current.mousePosition)){yaw+=Event.current.delta.x*.6f;pitch=Mathf.Clamp(pitch+Event.current.delta.y*.4f,-70,85);Event.current.Use();Repaint();}
            try{if(preview==null)Rebuild();preview.Enabled=enabled;preview.MatchPalette=palette;if(Event.current.type==EventType.Repaint)GUI.DrawTexture(r,preview.Render(r,age,yaw,pitch,stage,reference),ScaleMode.StretchToFill,false);}catch(System.Exception e){play=false;EditorGUILayout.HelpBox(e.ToString(),MessageType.Error);}
        }
    }
}
