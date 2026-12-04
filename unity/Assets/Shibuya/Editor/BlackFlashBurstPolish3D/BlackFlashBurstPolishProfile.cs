using System;
using UnityEditor;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    [Serializable] public sealed class BlackRuptureStroke
    {
        public int bodyPart;
        public Vector3 peakTarget,direction,rotation;
        public float start,life,distance,size;
    }
    public sealed class BlackFlashBurstPolishProfile:ScriptableObject
    {
        public BlackFlashBurst3DProfile source;
        public GameObject fragmentModel;
        public float tempoPeak=.038f,tempoTear=.030f,tempoBreakup=.11f;
        public AnimationCurve tempoBirth=new AnimationCurve(new Keyframe(0,0),new Keyframe(.12f,.63f),new Keyframe(.45f,.95f),new Keyframe(1,1));
        public AnimationCurve tempoDissolve=new AnimationCurve(new Keyframe(0,0),new Keyframe(.25f,.45f),new Keyframe(.55f,.90f),new Keyframe(1,1));
        public float[] durationScales={1,.72f,1.15f,.9f,1.08f,.82f,.95f,1.02f};
        public float[] startDelays={0,.004f,.006f,.001f,.008f,.002f,.007f,.004f};
        [Range(0,6)]public int fragmentCount=6;
        [Min(.1f)]public float fragmentSize=1.25f,fragmentWidth=1.4f;
        public AnimationCurve travel=new AnimationCurve(new Keyframe(0,0),new Keyframe(.15f,.45f),new Keyframe(.5f,.86f),new Keyframe(1,1));
        public AnimationCurve stretch=new AnimationCurve(new Keyframe(0,.12f),new Keyframe(.16f,1),new Keyframe(.55f,.80f),new Keyframe(1,.30f));
        [Range(0,.9f)]public float erosionStart=.38f;
        public BlackRuptureStroke[] strokes={
            S(1,new Vector3(.90f,1.05f,.35f),new Vector3(.6f,.72f,.32f),.018f,.10f,1.10f,.85f,new Vector3(12,18,-12)),
            S(0,new Vector3(-1.10f,.45f,-.1f),new Vector3(-.90f,.25f,-.18f),.026f,.08f,1.00f,.90f,new Vector3(-10,15,8)),
            S(2,new Vector3(-.30f,-.68f,.4f),new Vector3(-.28f,-.91f,.31f),.043f,.115f,1.05f,.80f,new Vector3(18,-12,15)),
            S(3,new Vector3(.10f,.45f,.9f),new Vector3(-.12f,.30f,.94f),.058f,.09f,1.10f,1,new Vector3(12,20,-8)),
            S(4,new Vector3(-.2f,.12f,-.8f),new Vector3(-.4f,.6f,-.7f),.070f,.075f,.90f,.90f,new Vector3(-10,25,10)),
            S(2,new Vector3(.55f,-.38f,.3f),new Vector3(.82f,-.48f,.28f),.083f,.10f,1.00f,.75f,new Vector3(10,-15,-12))
        };
        static BlackRuptureStroke S(int p,Vector3 a,Vector3 d,float start,float life,float distance,float size,Vector3 r)=>new BlackRuptureStroke{bodyPart=p,peakTarget=a,direction=d,start=start,life=life,distance=distance,size=size,rotation=r};
    }
    [CustomEditor(typeof(BlackFlashBurstPolishProfile)),CanEditMultipleObjects]
    public sealed class BlackFlashBurstPolishInspector:UnityEditor.Editor
    {
        void Field(string name,string label)=>EditorGUILayout.PropertyField(serializedObject.FindProperty(name),new GUIContent(label),true);
        public override void OnInspectorGUI(){
            serializedObject.Update();EditorGUILayout.HelpBox("독립 BASE/T/F/TF 실험. 원본은 수정하지 않습니다. T=시간만, F=보조 획만, TF=결합. 실험값의 시각 승인 대기입니다.",MessageType.Info);
            string[] names={"source","fragmentModel","tempoPeak","tempoTear","tempoBreakup","tempoBirth","tempoDissolve","fragmentCount","fragmentSize","fragmentWidth","travel","stretch","erosionStart"};
            string[] labels={"보호할 BASE 원본 설정","Blender 보조 파열 획","T 기준 최대 도달 (초)","T 찢김 시작 (초)","T 해체 시작 (초)","T 초기 분출 곡선","T 해체 곡선","보조 획 개수","보조 획 크기 배율","보조 획 폭 배율","획 이동 곡선","획 늘어짐 곡선","획 침식 시작 진행률"};
            for(int i=0;i<names.Length;i++)Field(names[i],labels[i]);
            foreach(string n in new[]{"durationScales","startDelays"}){
                var a=serializedObject.FindProperty(n);a.isExpanded=EditorGUILayout.Foldout(a.isExpanded,n=="durationScales"?"본체별 T 분출 시간 배율":"본체별 T 시작 지연",true);
                if(a.isExpanded)for(int i=0;i<a.arraySize;i++)EditorGUILayout.PropertyField(a.GetArrayElementAtIndex(i),new GUIContent("부위 "+i+(n=="startDelays"?" (초)":" 배율")));
            }
            var arr=serializedObject.FindProperty("strokes");arr.isExpanded=EditorGUILayout.Foldout(arr.isExpanded,"획별 방출 설정 (FBX 순서)",true);
            if(arr.isExpanded)for(int i=0;i<arr.arraySize;i++){
                var p=arr.GetArrayElementAtIndex(i);p.isExpanded=EditorGUILayout.Foldout(p.isExpanded,"보조 획 "+i,true);if(!p.isExpanded)continue;
                string[] f={"bodyPart","peakTarget","direction","start","life","distance","size","rotation"};string[] l={"방출 본체 번호","Peak 기준 방출 위치","분출 방향","출현 시각 (초)","수명 (초)","이동 거리 (m)","개별 크기","소멸까지 회전 (도)"};
                EditorGUI.indentLevel++;for(int j=0;j<f.Length;j++)EditorGUILayout.PropertyField(p.FindPropertyRelative(f[j]),new GUIContent(l[j]),true);EditorGUI.indentLevel--;
            }
            serializedObject.ApplyModifiedProperties();
            if(GUILayout.Button("이 QA 설정의 실험 초기값 복구 (Undo 가능)")){
                foreach(var obj in targets){var p=(BlackFlashBurstPolishProfile)obj;var d=CreateInstance<BlackFlashBurstPolishProfile>();d.source=p.source;d.fragmentModel=p.fragmentModel;d.name=p.name;Undo.RecordObject(p,"파열 실험 초기값 복구");EditorUtility.CopySerialized(d,p);EditorUtility.SetDirty(p);DestroyImmediate(d);}
            }
        }
    }
}
