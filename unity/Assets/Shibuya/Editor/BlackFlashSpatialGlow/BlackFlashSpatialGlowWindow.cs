using UnityEngine;
using UnityEditor;

namespace JJKGame.Shibuya.EditorTools {
    public sealed class BlackFlashSpatialGlowWindow : EditorWindow {
        BlackFlashSpatialGlowProfile profile;BlackFlashSpatialGlowPreview preview;
        int candidate=3,layer,stage,background;float age=.055f,yaw,pitch=18.435f,speed=1;
        bool play,loop=true,orbit,debug,glow=true,released;double last;
        [MenuItem("JJK Game/시부야 PASS4H/흑섬 Spatial Burst & Soft Glow R&D")]
        static void Open()=>GetWindow<BlackFlashSpatialGlowWindow>("공간 파열·붉은 후광");
        void OnEnable(){profile=AssetDatabase.LoadAssetAtPath<BlackFlashSpatialGlowProfile>(BlackFlashSpatialGlowPreview.ProfilePath);last=EditorApplication.timeSinceStartup;EditorApplication.update+=Tick;}
        void OnDisable(){EditorApplication.update-=Tick;preview?.Dispose();preview=null;}
        void Tick(){double now=EditorApplication.timeSinceStartup;float dt=(float)(now-last);last=now;if(play){age+=dt*speed;if(age>.5f){age=loop?0:.5f;if(!loop)play=false;}Repaint();}if(orbit){yaw+=dt*90;Repaint();}}
        void Rebuild(){released=false;preview?.Dispose();preview=profile==null?null:new BlackFlashSpatialGlowPreview(profile,candidate);}
        void OnGUI(){
            EditorGUILayout.HelpBox("독립 QA · BASE=원본 V2 D / M=공간 이동 / G=넓은 후광 / MG=결합. 실제 전투·기존 V3는 변경하지 않습니다.",MessageType.Info);
            EditorGUI.BeginChangeCheck();profile=(BlackFlashSpatialGlowProfile)EditorGUILayout.ObjectField("공간 파열 QA 설정",profile,typeof(BlackFlashSpatialGlowProfile),false);candidate=EditorGUILayout.Popup("비교 후보",candidate,BlackFlashSpatialGlowPreview.Names);if(EditorGUI.EndChangeCheck())Rebuild();
            if(profile==null){if(GUILayout.Button("새 QA 설정 준비")){BlackFlashSpatialGlowValidation.Prepare();profile=AssetDatabase.LoadAssetAtPath<BlackFlashSpatialGlowProfile>(BlackFlashSpatialGlowPreview.ProfilePath);}return;}
            layer=EditorGUILayout.Popup("표시 레이어",layer,new[]{"전체 합성","검정만","선명한 붉은 테두리만","부드러운 후광만","가시 영역·깊이 마스크"});stage=EditorGUILayout.Popup("검수 구도",stage,new[]{"파열 단독","도로·캐릭터 대리물"});background=EditorGUILayout.Popup("단독 검수 배경",background,new[]{"원본 회색","어두운 배경","밝은 배경"});
            EditorGUILayout.BeginHorizontal();glow=GUILayout.Toggle(glow,"후광 사용");orbit=GUILayout.Toggle(orbit,"360도 자동 회전");debug=GUILayout.Toggle(debug,"깊이·경로 디버그");EditorGUILayout.EndHorizontal();
            EditorGUILayout.BeginHorizontal();if(GUILayout.Button(play?"일시정지":"원속도 재생")){released=false;play=!play;last=EditorApplication.timeSinceStartup;}if(GUILayout.Button("처음"))age=0;loop=GUILayout.Toggle(loop,"반복");speed=GUILayout.Toggle(speed==.5f,"0.5배속")?.5f:1;EditorGUILayout.EndHorizontal();
            age=EditorGUILayout.Slider("고정 시각 (초)",age,0,.5f);
            EditorGUILayout.BeginHorizontal();for(int i=0;i<5;i++)if(GUILayout.Button(new[]{"정면","45도","측면","후면","상단"}[i])){yaw=new[]{0,45,90,180,0}[i];pitch=i==4?78:18.435f;}if(GUILayout.Button("Peak 고정")){age=.055f;play=false;}EditorGUILayout.EndHorizontal();
            EditorGUILayout.BeginHorizontal();if(GUILayout.Button("설정 선택"))Selection.activeObject=profile;if(GUILayout.Button("설정 다시 읽기"))Rebuild();if(GUILayout.Button("임시 자원 정리")){preview?.Dispose();preview=null;play=false;released=true;}EditorGUILayout.EndHorizontal();
            if(released){EditorGUILayout.HelpBox("자원 해제 완료. 재생 또는 설정 다시 읽기로 재개합니다.",MessageType.Info);return;}
            Rect r=GUILayoutUtility.GetRect(100,100,GUILayout.ExpandHeight(true),GUILayout.ExpandWidth(true));
            if(Event.current.type==EventType.MouseDrag&&r.Contains(Event.current.mousePosition)){yaw+=Event.current.delta.x*.6f;pitch=Mathf.Clamp(pitch+Event.current.delta.y*.4f,-80,85);Event.current.Use();Repaint();}
            try{if(preview==null)Rebuild();preview.GlowEnabled=glow;preview.Background=background;if(Event.current.type==EventType.Repaint){GUI.DrawTexture(r,preview.Render(r,age,yaw,pitch,layer,stage),ScaleMode.StretchToFill,false);if(debug)DrawDebug(r);}}
            catch(System.Exception e){play=false;EditorGUILayout.HelpBox(e.ToString(),MessageType.Error);}
        }
        void DrawDebug(Rect r){
            // Screen overlay is deliberately separate from every final evidence capture.
            var cam=preview.Camera;var trails=new Vector3[5,9];var valid=new bool[5,9];
            for(int f=0;f<9;f++){preview.Sample(Mathf.Max(0,age-.06f+f*.0075f));for(int i=0;i<5;i++){trails[i,f]=preview.Tips[i];valid[i,f]=preview.Strokes[i].gameObject.activeSelf;}}
            preview.Sample(age);Handles.BeginGUI();
            for(int i=0;i<5;i++)if(preview.Strokes[i].gameObject.activeSelf){var a=cam.WorldToViewportPoint(preview.Roots[i]);var b=cam.WorldToViewportPoint(preview.Tips[i]);var c=new Color[]{Color.yellow,Color.cyan,Color.green,Color.magenta,Color.white}[i];Handles.color=c;
                Vector2 p=new Vector2(r.x+a.x*r.width,r.y+(1-a.y)*r.height),q=new Vector2(r.x+b.x*r.width,r.y+(1-b.y)*r.height);Handles.DrawLine(p,q);GUI.Label(new Rect(q.x,q.y,190,22),"획 "+i+" / 깊이 "+b.z.ToString("F2")+"m");
                for(int f=1;f<9;f++){var u=cam.WorldToViewportPoint(trails[i,f-1]);var v=cam.WorldToViewportPoint(trails[i,f]);if(valid[i,f-1]&&valid[i,f]&&u.z>0&&v.z>0)Handles.DrawLine(new Vector2(r.x+u.x*r.width,r.y+(1-u.y)*r.height),new Vector2(r.x+v.x*r.width,r.y+(1-v.y)*r.height));}
            }
            Handles.color=Color.white;Handles.EndGUI();GUI.Label(new Rect(r.x+8,r.y+8,260,22),"시각 "+(age*1000).ToString("F1")+"ms · 점=뿌리 / 선=현재 끝 방향");
        }
    }
}
