using UnityEngine;
using UnityEditor;
namespace JJKGame.Shibuya.EditorTools {
    public sealed class BlackFlashCohesionWindow:EditorWindow {
        BlackFlashCohesionProfile profile;BlackFlashCohesionPreview preview;
        BlackFlashMotionProfile motion;
        static readonly string[] ComparisonNames={"A · CORE-CONNECT","B · CORE-CONNECT-DYNAMIC","C · MOTION-REFINED","D · C + L1","E · C + L5","F · C + L1 + L5"};
        int candidate=BlackFlashCohesionPreview.MotionCandidate,stage,layer,fixture;
        float age,yaw,pitch=18.435f,speed=1;
        bool play,orbit,loop=true,main=true,pressure=true,core=true,connected=true,independent=true,outgoing=true,status,released,contact,haze;
        double last;
        float Duration=>motion==null?.4f:motion.Duration;
        int Comparison=>candidate==4&&!contact&&!haze?0:candidate==5&&!contact&&!haze?1:
            candidate==BlackFlashCohesionPreview.MotionCandidate?2+(contact?1:0)+(haze?2:0):-1;
        [MenuItem("JJK Game/시부야 PASS4H/흑섬 L7 Cohesion & Impact-Core Polish")]
        public static void Open()=>GetWindow<BlackFlashCohesionWindow>("L7 연결·중심 응집 QA");
        void OnEnable(){profile=AssetDatabase.LoadAssetAtPath<BlackFlashCohesionProfile>(BlackFlashCohesionPreview.ProfilePath);motion=BlackFlashMotionProfile.Load();EditorApplication.update+=Tick;last=EditorApplication.timeSinceStartup;}
        void OnDisable(){EditorApplication.update-=Tick;preview?.Dispose();preview=null;}
        void Tick(){double now=EditorApplication.timeSinceStartup;float dt=(float)(now-last);last=now;if(play){age+=dt*speed;float duration=Duration;if(age>=duration){age=loop?Mathf.Repeat(age,duration):duration;if(!loop)play=false;}Repaint();}if(orbit){yaw+=dt*90;Repaint();}}
        void Build(){preview?.Dispose();preview=profile==null||(candidate==BlackFlashCohesionPreview.MotionCandidate&&motion==null)?null:new BlackFlashCohesionPreview(profile,candidate,motion);released=false;}
        void ApplyComparison(int choice)
        {
            int previous=candidate;
            candidate=choice<2?choice+4:BlackFlashCohesionPreview.MotionCandidate;
            contact=choice==3||choice==5;
            haze=choice==4||choice==5;
            if(previous!=candidate||released)Build();
        }
        void OnGUI(){EditorGUILayout.HelpBox("PASS4H 독립 QA · A/B는 기존 후보, C–F는 동일한 L7에 접촉광·연무를 비교합니다.",MessageType.Info);
            EditorGUI.BeginChangeCheck();
            profile=(BlackFlashCohesionProfile)EditorGUILayout.ObjectField("연결·중심부 QA 설정",profile,typeof(BlackFlashCohesionProfile),false);
            motion=(BlackFlashMotionProfile)EditorGUILayout.ObjectField("모션·접촉광·연무 설정",motion,typeof(BlackFlashMotionProfile),false);
            candidate=EditorGUILayout.Popup("비교 후보",candidate,BlackFlashCohesionPreview.Names);
            if(EditorGUI.EndChangeCheck())Build();
            if(profile==null){if(GUILayout.Button("새 QA 설정 준비")){BlackFlashCohesionValidation.Prepare();profile=AssetDatabase.LoadAssetAtPath<BlackFlashCohesionProfile>(BlackFlashCohesionPreview.ProfilePath);}return;}
            if(motion!=null)
            {
                int choice=EditorGUILayout.Popup("A–F 비교",Comparison,ComparisonNames);
                if(choice>=0&&choice!=Comparison)ApplyComparison(choice);
            }
            else if(GUILayout.Button("모션 QA 설정 불러오기"))
            {
                motion=BlackFlashMotionProfile.Prepare();
                Build();
            }
            if(candidate==BlackFlashCohesionPreview.MotionCandidate&&motion==null)return;
            EditorGUILayout.BeginHorizontal();main=GUILayout.Toggle(main,"메인 G");pressure=GUILayout.Toggle(pressure,"풍압 P-CT");core=GUILayout.Toggle(core,"중심부");outgoing=GUILayout.Toggle(outgoing,"외곽 장획");connected=GUILayout.Toggle(connected,"연결형");independent=GUILayout.Toggle(independent,"독립 재점화");EditorGUILayout.EndHorizontal();
            using(new EditorGUI.DisabledScope(motion==null||candidate<2))
            {
                EditorGUILayout.BeginHorizontal();
                contact=GUILayout.Toggle(contact,"L1 접촉광");
                haze=GUILayout.Toggle(haze,"L5 연무");
                if(GUILayout.Button("모션·보조 효과 설정 선택"))Selection.activeObject=motion;
                EditorGUILayout.EndHorizontal();
            }
            EditorGUILayout.BeginHorizontal();if(GUILayout.Button("L7 단독")){main=pressure=contact=haze=false;core=connected=independent=outgoing=true;}if(GUILayout.Button("중심부 단독")){main=pressure=contact=haze=outgoing=false;core=connected=independent=true;}if(GUILayout.Button("전체 합성"))main=pressure=core=connected=independent=outgoing=true;stage=EditorGUILayout.Popup("구도",stage,new[]{"효과만","도로·캐릭터 대리물"});EditorGUILayout.EndHorizontal();
            layer=EditorGUILayout.Popup("표시 레이어",layer,new[]{"전체 합성","검정 단독","Sharp Rim 단독","Soft Glow 단독","최전방 세트 ID","깊이","파열별 ID"});fixture=EditorGUILayout.Popup("접합·가림 검수",fixture,new[]{"실제 후보","같은 세트 겹침","G 전방 / L7 후방","L7 전방 / G 후방","가까운 깊이 교차","중앙 과밀 대조","전경 벽"});
            EditorGUILayout.BeginHorizontal();if(GUILayout.Button(play?"일시정지":"재생")){released=false;play=!play;if(play&&age>=Duration)age=0;last=EditorApplication.timeSinceStartup;}if(GUILayout.Button("처음"))age=0;loop=GUILayout.Toggle(loop,"반복");speed=GUILayout.Toggle(speed==.5f,"0.5배속")?.5f:1;orbit=GUILayout.Toggle(orbit,"360도 회전");EditorGUILayout.EndHorizontal();age=EditorGUILayout.Slider("타격 후 시각 (초)",age,0,Duration);
            EditorGUILayout.BeginHorizontal();for(int i=0;i<5;i++)if(GUILayout.Button(new[]{"정면","45도","측면","후면","상단"}[i])){yaw=new[]{0,45,90,180,0}[i];pitch=i==4?78:18.435f;}if(GUILayout.Button("90ms 고정")){age=.09f;play=false;}EditorGUILayout.EndHorizontal();
            EditorGUILayout.BeginHorizontal();if(GUILayout.Button("기존 설정 선택"))Selection.activeObject=profile;if(GUILayout.Button("설정 다시 읽기"))Build();if(GUILayout.Button("임시 자원 정리")){preview?.Dispose();preview=null;play=orbit=false;released=true;}status=GUILayout.Toggle(status,"연결 상태 보기");EditorGUILayout.EndHorizontal();if(released)return;if(preview==null)Build();preview.Main=main;preview.Pressure=pressure;preview.Core=core;preview.Connected=connected;preview.Independent=independent;preview.Outgoing=outgoing;preview.Fixture=fixture;preview.ContactLight=contact;preview.Haze=haze;if(status)EditorGUILayout.LabelField(preview.Status(age),GUILayout.Height(145));
            var r=GUILayoutUtility.GetRect(100,100,GUILayout.ExpandWidth(true),GUILayout.ExpandHeight(true));if(Event.current.type==EventType.MouseDrag&&r.Contains(Event.current.mousePosition)){yaw+=Event.current.delta.x*.6f;pitch=Mathf.Clamp(pitch+Event.current.delta.y*.4f,-70,85);Event.current.Use();Repaint();}try{if(Event.current.type==EventType.Repaint)GUI.DrawTexture(r,preview.Render(r,age,yaw,pitch,stage,layer),ScaleMode.StretchToFill,false);}catch(System.Exception e){play=orbit=false;EditorGUILayout.HelpBox(e.ToString(),MessageType.Error);}
        }
    }
}
