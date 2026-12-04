using System;
using UnityEditor;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    public sealed class BlackFlashFracturedWindow:EditorWindow
    {
        BlackFlashFracturedProfile profile;BlackFlashFracturedPreview preview;
        int candidate=3,layer,stage;bool orbit;float age=.055f,yaw,pitch=18.435f,speed=1;bool playing,loop=true;double last;
        [MenuItem("JJK Game/시부야 PASS4H/흑섬 L2-L3 Fractured Rupture Polish QA")]
        static void Open()=>GetWindow<BlackFlashFracturedWindow>("흑섬 파열 Polish QA");
        void OnEnable(){profile=AssetDatabase.LoadAssetAtPath<BlackFlashFracturedProfile>(BlackFlashFracturedPreview.ProfilePath);last=EditorApplication.timeSinceStartup;EditorApplication.update+=Tick;}
        void OnDisable(){EditorApplication.update-=Tick;preview?.Dispose();preview=null;}
        void Tick(){double now=EditorApplication.timeSinceStartup;if(orbit){yaw+=(float)(now-last)*90;Repaint();}if(playing){age+=(float)(now-last)*speed;float end=preview==null?.4f:preview.End+profile.arcTail+.05f;if(age>end){if(loop)age=0;else{age=end;playing=false;}}Repaint();}last=now;}
        void Rebuild(){preview?.Dispose();preview=null;if(profile!=null)preview=new BlackFlashFracturedPreview(profile,candidate);}
        void OnGUI(){
            EditorGUILayout.HelpBox("독립 Edit Mode QA · 실제 전투 REV1 유지 · 미술적 승인 대기. 도로 구도는 피해 판정 없는 캐릭터 대리물입니다.",MessageType.Info);
            EditorGUI.BeginChangeCheck();profile=(BlackFlashFracturedProfile)EditorGUILayout.ObjectField("결합 QA 설정",profile,typeof(BlackFlashFracturedProfile),false);candidate=EditorGUILayout.Popup("비교 후보",candidate,BlackFlashFracturedPreview.Candidates);if(EditorGUI.EndChangeCheck())Rebuild();
            if(profile==null){if(GUILayout.Button("새 QA 프로필 준비")){BlackFlashFracturedValidation.Prepare();profile=AssetDatabase.LoadAssetAtPath<BlackFlashFracturedProfile>(BlackFlashFracturedPreview.ProfilePath);Rebuild();}return;}
            layer=EditorGUILayout.Popup("표시 레이어",layer,BlackFlashFracturedPreview.Layers);stage=EditorGUILayout.Popup("검수 배경",stage,new[]{"동일 회색 배경","도로·캐릭터 대리물"});
            EditorGUILayout.BeginHorizontal();if(GUILayout.Button(playing?"일시정지":"재생")){if(!playing&&age>=.37f)age=0;playing=!playing;last=EditorApplication.timeSinceStartup;}if(GUILayout.Button("처음"))age=0;loop=GUILayout.Toggle(loop,"반복");speed=GUILayout.Toggle(speed==.5f,"0.5배속")?.5f:1;EditorGUILayout.EndHorizontal();
            orbit=EditorGUILayout.Toggle("360도 자동 회전",orbit);age=EditorGUILayout.Slider("검수 시각 (초)",age,0,.45f);EditorGUILayout.BeginHorizontal();float[] y={0,45,90,180,0};float[] p={18.435f,18.435f,18.435f,18.435f,78};string[] names={"정면","45도","측면","후면","상단"};for(int i=0;i<5;i++)if(GUILayout.Button(names[i])){yaw=y[i];pitch=p[i];}EditorGUILayout.EndHorizontal();
            EditorGUILayout.BeginHorizontal();if(GUILayout.Button("프로필 변경 다시 읽기"))Rebuild();if(GUILayout.Button("설정 선택"))Selection.activeObject=profile;EditorGUILayout.EndHorizontal();
            Rect rect=GUILayoutUtility.GetRect(100,100,GUILayout.ExpandWidth(true),GUILayout.ExpandHeight(true));if(Event.current.type==EventType.MouseDrag&&rect.Contains(Event.current.mousePosition)){yaw+=Event.current.delta.x*.6f;pitch=Mathf.Clamp(pitch+Event.current.delta.y*.4f,-80,85);Event.current.Use();Repaint();}
            try{if(preview==null)Rebuild();if(preview!=null&&Event.current.type==EventType.Repaint)GUI.DrawTexture(rect,preview.Render(rect,age,yaw,pitch,layer,stage),ScaleMode.StretchToFill,false);}catch(Exception e){playing=false;EditorGUILayout.HelpBox(e.Message,MessageType.Error);}
        }
    }
}
