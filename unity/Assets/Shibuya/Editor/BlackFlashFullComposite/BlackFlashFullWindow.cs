using System;
using UnityEditor;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    public sealed class BlackFlashFullWindow : EditorWindow
    {
        static readonly string[] Candidates={"Codex F · 기존 합성","CLAUDE-V1 · 기존 전체 합성","BLACK FLASH FULL COMPOSITE V1"};
        static readonly string[] LayerNames={"L0 화면","L1 접촉광","L2 검은 본체","L3 외곽·후광","L4 풍압","L5 파편·먼지·연무","L6 잔류 방전","L7 추가 파열"};
        static readonly string[] Shots={"효과 단독 배경","도로·캐릭터 대리물"};
        static readonly string[] Views={"정면","45도","측면"};
        static readonly string[] Speeds={"1배속","0.5배속","0.25배속"};
        static readonly float[] Rates={1,.5f,.25f};
        static readonly string[] Impacts={"기본","저강도","끔"};
        BlackFlashFullProfile profile;
        BlackFlashFullPreview full;
        BlackFlashClaudePreview older;
        FullFlashLayers layers=FullFlashLayers.All;
        int index=2,shot=1,speed,impact;
        float age,yaw,pitch=18.435f;
        double last;
        bool playing,loop=true,solo;

        [MenuItem("JJK Game/시부야 PASS4H/흑섬 FULL COMPOSITE V1 비교")]
        static void Open() => GetWindow<BlackFlashFullWindow>("흑섬 전체 합성 V1");

        void OnEnable()
        {
            profile=BlackFlashFullProfile.Load();
            last=EditorApplication.timeSinceStartup;
            EditorApplication.update+=Tick;
        }
        void OnDisable()
        {
            EditorApplication.update-=Tick;
            Release();
        }
        void Release() { full?.Dispose(); older?.Dispose(); full=null; older=null; }

        void Build()
        {
            Release();
            var baseline=AssetDatabase.LoadAssetAtPath<BlackFlashCohesionProfile>(BlackFlashCohesionPreview.ProfilePath);
            if (index==2) full=new BlackFlashFullPreview(baseline,profile);
            else older=new BlackFlashClaudePreview(baseline,BlackFlashMotionProfile.Load(),BlackFlashClaudeProfile.Load(),index==1);
        }

        void Tick()
        {
            double now=EditorApplication.timeSinceStartup;
            float dt=(float)(now-last);
            last=now;
            if (!playing||profile==null) return;
            age+=dt*Rates[speed];
            float duration=profile.Duration;
            if(age>=duration)
            {
                age=loop?Mathf.Repeat(age,duration):duration;
                if(!loop) playing=false;
            }
            Repaint();
        }

        void OnGUI()
        {
            EditorGUI.BeginChangeCheck();
            profile=(BlackFlashFullProfile)EditorGUILayout.ObjectField("전체 합성 설정",profile,typeof(BlackFlashFullProfile),false);
            index=EditorGUILayout.Popup("비교 후보",index,Candidates);
            if (EditorGUI.EndChangeCheck()) Release();
            if (profile==null)
            {
                if (GUILayout.Button("전체 합성 설정 준비")) profile=BlackFlashFullProfile.Prepare();
                return;
            }

            using (new EditorGUILayout.HorizontalScope())
            {
                if(GUILayout.Button(playing?"일시정지":"재생")) { if(age>=profile.Duration) age=0; playing=!playing; last=EditorApplication.timeSinceStartup; }
                if(GUILayout.Button("처음")) age=0;
                loop=GUILayout.Toggle(loop,"반복");
                speed=EditorGUILayout.Popup(speed,Speeds);
                shot=EditorGUILayout.Popup(shot,Shots);
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                solo=GUILayout.Toggle(solo,"동일 조건 L7 단독");
                if (GUILayout.Button("설정 선택")) Selection.activeObject=profile;
                if (GUILayout.Button("설정 다시 읽기")) Release();
                for (int i=0;i<Views.Length;i++)
                    if (GUILayout.Button(Views[i])) { yaw=i*45; pitch=18.435f; }
            }
            if(index==2&&!solo)
            {
                impact=EditorGUILayout.Popup("화면 임팩트",impact,Impacts);
                for(int row=0;row<2;row++)
                {
                    using var line=new EditorGUILayout.HorizontalScope();
                    for(int i=row*4;i<row*4+4;i++)
                    {
                        var flag=(FullFlashLayers)(1<<i);
                        if (GUILayout.Toggle((layers&flag)!=0,LayerNames[i])) layers|=flag;
                        else layers&=~flag;
                    }
                }
            }
            age=EditorGUILayout.Slider("타격 후 시각 (초)",age,0,profile.Duration);
            var rect=GUILayoutUtility.GetRect(32,120,GUILayout.ExpandWidth(true),GUILayout.ExpandHeight(true));
            if(Event.current.type==EventType.MouseDrag&&rect.Contains(Event.current.mousePosition))
            {
                yaw+=Event.current.delta.x*.6f;
                pitch=Mathf.Clamp(pitch+Event.current.delta.y*.4f,-75,80);
                Event.current.Use();
                Repaint();
            }
            if(Event.current.type!=EventType.Repaint) return;
            try
            {
                if(full==null&&older==null) Build();
                Texture texture;
                if(full!=null)
                {
                    full.Layers=solo?FullFlashLayers.L7:layers;
                    full.ScreenGain=impact==0?1:impact==1?.35f:0;
                    texture=full.Render(rect,age,yaw,pitch,shot);
                }
                else
                {
                    older.Main=older.Pressure=older.ContactLight=older.Haze=!solo;
                    older.ScreenImpact=index==1&&!solo;
                    texture=older.Render(rect,age,yaw,pitch,shot);
                }
                GUI.DrawTexture(rect,texture,ScaleMode.StretchToFill,false);
            }
            catch(Exception error)
            {
                playing=false;
                GUI.Label(rect,error.Message);
            }
        }
    }
}
