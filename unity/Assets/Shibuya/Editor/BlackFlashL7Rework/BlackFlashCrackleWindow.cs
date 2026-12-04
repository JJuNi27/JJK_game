using UnityEngine;
using UnityEditor;

namespace JJKGame.Shibuya.EditorTools {
    public sealed class BlackFlashCrackleWindow:EditorWindow {
        BlackFlashCrackleProfile profile;BlackFlashCracklePreview preview;
        int candidate=3,stage,layer,fixture;float age=.130f,yaw,pitch=18.435f,speed=1;bool play,orbit,loop=true,main=true,pressure=true,l7=true,released,events;double last;
        [MenuItem("JJK Game/시부야 PASS4H/흑섬 L7 Crackling Motion Rework")]
        public static void Open()=>GetWindow<BlackFlashCrackleWindow>("L7 파지직 재구성 QA");
        void OnEnable(){profile=AssetDatabase.LoadAssetAtPath<BlackFlashCrackleProfile>(BlackFlashCracklePreview.ProfilePath);EditorApplication.update+=Tick;last=EditorApplication.timeSinceStartup;}
        void OnDisable(){EditorApplication.update-=Tick;preview?.Dispose();preview=null;}
        void Tick(){double now=EditorApplication.timeSinceStartup;float dt=(float)(now-last);last=now;if(play){age+=dt*speed;if(age>.4f){age=loop?0:.4f;if(!loop)play=false;}Repaint();}if(orbit){yaw+=dt*90;Repaint();}}
        void Build(){preview?.Dispose();preview=profile==null?null:new BlackFlashCracklePreview(profile,candidate);released=false;}
        void OnGUI(){EditorGUILayout.HelpBox("독립 Editor QA / 실제 전투 REV1·보존 G/P-CT/OLD L7 불변. NEW-B와 DEPTH는 같은 포즈·시간표입니다. 검정·외곽·후광 단독 모드는 새 L7을 분리해 보여줍니다.",MessageType.Info);
            EditorGUI.BeginChangeCheck();profile=(BlackFlashCrackleProfile)EditorGUILayout.ObjectField("재구성 QA 설정",profile,typeof(BlackFlashCrackleProfile),false);candidate=EditorGUILayout.Popup("비교 후보",candidate,BlackFlashCracklePreview.Names);if(EditorGUI.EndChangeCheck())Build();
            if(profile==null){if(GUILayout.Button("독립 QA 프로필 준비")){BlackFlashCrackleValidation.Prepare();profile=AssetDatabase.LoadAssetAtPath<BlackFlashCrackleProfile>(BlackFlashCracklePreview.ProfilePath);}return;}
            EditorGUILayout.BeginHorizontal();main=GUILayout.Toggle(main,"메인 G");pressure=GUILayout.Toggle(pressure,"풍압 P-CT");l7=GUILayout.Toggle(l7,"추가 L7");if(GUILayout.Button("L7 단독")){main=pressure=false;l7=true;}if(GUILayout.Button("전체 합성"))main=pressure=l7=true;EditorGUILayout.EndHorizontal();
            stage=EditorGUILayout.Popup("검수 구도",stage,new[]{"효과만","도로·캐릭터 대리물"});layer=EditorGUILayout.Popup("표시 레이어",layer,new[]{"전체 합성","새 L7 검정 단독","새 L7 Sharp Rim 단독","새 L7 Soft Glow 단독","최전방 세트 ID","깊이","점화 획별 ID"});
            fixture=EditorGUILayout.Popup("접합·가림 검수 형상",fixture,new[]{"실제 파열","같은 세트 내부 겹침","G 전방 / L7 후방","L7 전방 / G 후방","비슷한 깊이 교차","중앙 과밀 대조","전경 벽"});
            EditorGUILayout.BeginHorizontal();if(GUILayout.Button(play?"일시정지":"재생")){released=false;play=!play;last=EditorApplication.timeSinceStartup;}if(GUILayout.Button("처음"))age=0;loop=GUILayout.Toggle(loop,"반복");speed=GUILayout.Toggle(speed==.5f,"0.5배속")?.5f:1;orbit=GUILayout.Toggle(orbit,"360도 회전");EditorGUILayout.EndHorizontal();
            age=EditorGUILayout.Slider("타격 후 시각 (초)",age,0,.4f);EditorGUILayout.BeginHorizontal();for(int i=0;i<5;i++)if(GUILayout.Button(new[]{"정면","45도","측면","후면","상단"}[i])){yaw=new[]{0,45,90,180,0}[i];pitch=i==4?78:18.435f;}if(GUILayout.Button("130ms 고정")){age=.13f;play=false;}EditorGUILayout.EndHorizontal();
            EditorGUILayout.BeginHorizontal();if(GUILayout.Button("설정 선택"))Selection.activeObject=profile;if(GUILayout.Button("설정 다시 읽기"))Build();if(GUILayout.Button("임시 자원 정리")){preview?.Dispose();preview=null;play=orbit=false;released=true;}events=GUILayout.Toggle(events,"점화·절단 상태");EditorGUILayout.EndHorizontal();if(released)return;
            if(preview==null)Build();preview.Main=main;preview.Pressure=pressure;preview.L7=l7;preview.Fixture=fixture;
            if(candidate>=2){EditorGUILayout.BeginHorizontal();for(int i=0;i<preview.Settings.tracks.Length;i++){var t=preview.Settings.tracks[i];t.enabled=GUILayout.Toggle(t.enabled,"파열 "+(i+1));}EditorGUILayout.EndHorizontal();}
            if(events)EditorGUILayout.LabelField(preview.EventText(age),GUILayout.Height(88));
            var rect=GUILayoutUtility.GetRect(100,100,GUILayout.ExpandWidth(true),GUILayout.ExpandHeight(true));if(Event.current.type==EventType.MouseDrag&&rect.Contains(Event.current.mousePosition)){yaw+=Event.current.delta.x*.6f;pitch=Mathf.Clamp(pitch+Event.current.delta.y*.4f,-70,85);Event.current.Use();Repaint();}
            try{if(Event.current.type==EventType.Repaint)GUI.DrawTexture(rect,preview.Render(rect,age,yaw,pitch,stage,layer),ScaleMode.StretchToFill,false);}catch(System.Exception e){play=orbit=false;EditorGUILayout.HelpBox(e.ToString(),MessageType.Error);}
        }
    }
}
