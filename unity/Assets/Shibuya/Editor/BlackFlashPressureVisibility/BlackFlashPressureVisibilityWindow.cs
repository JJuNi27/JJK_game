using UnityEngine;
using UnityEditor;

namespace JJKGame.Shibuya.EditorTools {
    public sealed class BlackFlashPressureVisibilityWindow : EditorWindow {
        BlackFlashPressureVisibilityProfile profile;BlackFlashPressureVisibilityPreview preview;int candidate=3,stage,background;
        float age=.033f,yaw,pitch=18.435f,speed=1;bool play,loop=true,orbit,withG,pressure=true,rays=true,released;double last;
        [MenuItem("JJK Game/시부야 PASS4H/흑섬 L4 Impact Pressure Visibility Polish")]
        static void Open()=>GetWindow<BlackFlashPressureVisibilityWindow>("L4 풍압 가시성 비교");
        void OnEnable(){profile=AssetDatabase.LoadAssetAtPath<BlackFlashPressureVisibilityProfile>(BlackFlashPressureVisibilityPreview.ProfilePath);last=EditorApplication.timeSinceStartup;EditorApplication.update+=Tick;}
        void OnDisable(){EditorApplication.update-=Tick;preview?.Dispose();preview=null;}
        void Tick(){double now=EditorApplication.timeSinceStartup;float dt=(float)(now-last);last=now;if(play){age+=dt*speed;if(age>.5f){age=loop?0:.5f;if(!loop)play=false;}Repaint();}if(orbit){yaw+=dt*90;Repaint();}}
        void Rebuild(){released=false;preview?.Dispose();preview=profile==null?null:new BlackFlashPressureVisibilityPreview(profile,candidate);}
        void OnGUI(){EditorGUILayout.HelpBox("원본 형상·106ms 수명은 그대로, 내부 대비(C)와 Peak 알파 곡선(T)만 비교합니다. 기존 P·DP-Lite·G와 실제 전투는 수정하지 않습니다.",MessageType.Info);
            EditorGUI.BeginChangeCheck();profile=(BlackFlashPressureVisibilityProfile)EditorGUILayout.ObjectField("충격 풍압 QA 설정",profile,typeof(BlackFlashPressureVisibilityProfile),false);candidate=EditorGUILayout.Popup("비교 후보",candidate,BlackFlashPressureVisibilityPreview.Names);if(EditorGUI.EndChangeCheck())Rebuild();if(profile==null){if(GUILayout.Button("새 풍압 설정 준비")){BlackFlashPressureVisibilityValidation.Prepare();profile=AssetDatabase.LoadAssetAtPath<BlackFlashPressureVisibilityProfile>(BlackFlashPressureVisibilityPreview.ProfilePath);}return;}
            stage=EditorGUILayout.Popup("검수 구도",stage,new[]{"L4 단독","도로·캐릭터 대리물"});background=EditorGUILayout.Popup("검수 배경",background,new[]{"기본 회색","어두운 배경","밝은 배경"});withG=EditorGUILayout.Toggle("G 참고 배경",withG);pressure=EditorGUILayout.Toggle("풍압 전면 사용",pressure);rays=EditorGUILayout.Toggle("보조 속도선 사용",rays);orbit=EditorGUILayout.Toggle("자동 360도 회전",orbit);
            EditorGUILayout.BeginHorizontal();if(GUILayout.Button(play?"일시정지":"재생")){released=false;play=!play;last=EditorApplication.timeSinceStartup;}if(GUILayout.Button("처음"))age=0;loop=GUILayout.Toggle(loop,"반복");speed=GUILayout.Toggle(speed==.5f,"0.5배속")?.5f:1;EditorGUILayout.EndHorizontal();age=EditorGUILayout.Slider("시각 (초)",age,0,.5f);
            EditorGUILayout.BeginHorizontal();for(int i=0;i<5;i++)if(GUILayout.Button(new[]{"정면","측면","45도","상단","후면"}[i])){yaw=new[]{0,90,45,0,180}[i];pitch=i==3?78:18.435f;}if(GUILayout.Button("33ms 전면 고정")){age=.033f;play=false;}EditorGUILayout.EndHorizontal();
            EditorGUILayout.BeginHorizontal();if(GUILayout.Button("설정 선택"))Selection.activeObject=profile;if(GUILayout.Button("설정 다시 읽기"))Rebuild();if(GUILayout.Button("임시 자원 정리")){preview?.Dispose();preview=null;released=true;play=orbit=false;}EditorGUILayout.EndHorizontal();if(released){EditorGUILayout.HelpBox("임시 자원 해제 완료. 재생 또는 다시 읽기로 재개합니다.",MessageType.Info);return;}
            Rect r=GUILayoutUtility.GetRect(100,100,GUILayout.ExpandWidth(true),GUILayout.ExpandHeight(true));if(Event.current.type==EventType.MouseDrag&&r.Contains(Event.current.mousePosition)){yaw+=Event.current.delta.x*.6f;pitch=Mathf.Clamp(pitch+Event.current.delta.y*.4f,-70,85);Event.current.Use();Repaint();}
            try{if(preview==null)Rebuild();preview.Background=background;preview.PressureEnabled=pressure;preview.RaysEnabled=rays;if(Event.current.type==EventType.Repaint)GUI.DrawTexture(r,preview.Render(r,age,yaw,pitch,stage,withG),ScaleMode.StretchToFill,false);}catch(System.Exception e){play=false;EditorGUILayout.HelpBox(e.ToString(),MessageType.Error);}
        }
    }
}
