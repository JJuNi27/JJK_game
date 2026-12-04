using System;
using UnityEditor;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    [Serializable]
    public sealed class BlackFlashBurstPiece
    {
        public Vector3 separation;
        public Vector3 rotation;
        [Range(0, .03f)] public float birthDelay;
    }

    public sealed class BlackFlashBurst3DProfile : ScriptableObject
    {
        public GameObject model;
        public Shader shader;
        public float startTime = 0, peakTime = .055f, tearStart = .045f, breakupStart = .16f, endTime = .34f;
        public AnimationCurve birth = new AnimationCurve(new Keyframe(0, 0), new Keyframe(.22f, .57f), new Keyframe(.65f, .94f), new Keyframe(1, 1));
        public AnimationCurve tear = AnimationCurve.EaseInOut(0, 0, 1, 1);
        public AnimationCurve breakup = new AnimationCurve(new Keyframe(0, 0), new Keyframe(.35f, .15f), new Keyframe(.7f, .65f), new Keyframe(1, 1));
        [Range(0, 1)] public float crackWidth = .075f;
        [Min(1)] public float erosionFrequency = 15;
        public Color blackColor = new Color(.002f, .001f, .003f, 1);
        [ColorUsage(false, true)] public Color testRed = new Color(3, .01f, .005f, 1);
        public Color background = new Color(.65f, .68f, .72f, 1);
        [Min(3)] public float cameraDistance = 8;
        [Range(20,70)] public float fieldOfView = 40;
        [Min(.01f)] public float loopGap = .28f;
        public BlackFlashBurstPiece[] pieces = {
            Piece(new Vector3(-.35f,.07f,-.30f),new Vector3(5,-10,-12)),
            Piece(new Vector3(.50f,.44f,.35f),new Vector3(-15,10,5)),
            Piece(new Vector3(.15f,-.55f,.26f),new Vector3(20,-10,15)),
            Piece(new Vector3(.24f,.12f,.65f),new Vector3(-12,22,-4)),
            Piece(new Vector3(-.12f,.18f,-.70f),new Vector3(18,-25,10)),
            Piece(new Vector3(-.60f,.45f,.30f),new Vector3(40,25,-50),.004f),
            Piece(new Vector3(.65f,-.12f,-.30f),new Vector3(-30,65,15),.008f),
            Piece(new Vector3(-.40f,-.65f,.35f),new Vector3(35,-45,20),.006f)
        };
        static BlackFlashBurstPiece Piece(Vector3 p, Vector3 r, float delay = 0) => new BlackFlashBurstPiece { separation = p, rotation = r, birthDelay = delay };
    }

    [CustomEditor(typeof(BlackFlashBurst3DProfile)), CanEditMultipleObjects]
    public sealed class BlackFlashBurst3DInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            string[] names = { "model", "shader", "startTime", "peakTime", "tearStart", "breakupStart", "endTime", "birth", "tear", "breakup", "crackWidth", "erosionFrequency", "blackColor", "testRed", "background", "cameraDistance", "fieldOfView", "loopGap" };
            string[] labels = { "Blender 파열 변형 모델", "국소 침식 셰이더", "최초 파열 시작 (초)", "최대 파열 도달 (초)", "형태 찢김 시작 (초)", "본체 해체 시작 (초)", "검은 본체 소멸 (초)", "탄생·벌어짐 곡선", "찢김 곡선", "분리·침식 곡선", "내부 균열 최대 폭", "침식 무늬 빈도", "검은 본체 색상", "기술 검증용 붉은색", "검수 배경색", "카메라 거리 (m)", "카메라 시야각", "반복 사이 대기 (초)" };
            EditorGUILayout.HelpBox("QA 전용. Blender Peak/Tear 변형 + 실제 조각 이동 + 국소 소거를 재생합니다. 붉은 표현은 최종 L3가 아닙니다. 찢김 시작은 최대 파열 도달보다 빨라도 됩니다.", MessageType.Info);
            for (int i=0;i<names.Length;i++) EditorGUILayout.PropertyField(serializedObject.FindProperty(names[i]), new GUIContent(labels[i]), true);
            var array = serializedObject.FindProperty("pieces");
            array.isExpanded = EditorGUILayout.Foldout(array.isExpanded, "조각별 분리 설정 (FBX 이름 순서)", true);
            if (array.isExpanded)
            {
                EditorGUILayout.PropertyField(array.FindPropertyRelative("Array.size"), new GUIContent("조각 수"));
                for (int i=0;i<array.arraySize;i++)
                {
                    var p=array.GetArrayElementAtIndex(i);
                    p.isExpanded=EditorGUILayout.Foldout(p.isExpanded, "조각 "+i, true);
                    if(!p.isExpanded)continue;
                    EditorGUI.indentLevel++;
                    EditorGUILayout.PropertyField(p.FindPropertyRelative("separation"),new GUIContent("분리 이동 (로컬 m)"));
                    EditorGUILayout.PropertyField(p.FindPropertyRelative("rotation"),new GUIContent("분리 회전 (도)"));
                    EditorGUILayout.PropertyField(p.FindPropertyRelative("birthDelay"),new GUIContent("탄생 지연 (초)"));
                    EditorGUI.indentLevel--;
                }
            }
            serializedObject.ApplyModifiedProperties();
        }
    }
}
