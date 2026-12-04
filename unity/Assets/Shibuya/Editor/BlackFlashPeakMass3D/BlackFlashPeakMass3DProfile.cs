using UnityEditor;
using UnityEngine;

namespace JJKGame.Shibuya.EditorTools
{
    public sealed class BlackFlashPeakMass3DProfile : ScriptableObject
    {
        public GameObject model;
        public Shader blackShader;
        [Min(.1f)] public float modelScale = 1;
        public Vector3 modelEuler;
        public Color blackColor = new Color(.002f, .001f, .003f, 1);
        public Color background = new Color(.65f, .68f, .72f, 1);
        [Min(3)] public float cameraDistance = 8;
        [Range(20, 70)] public float fieldOfView = 40;
        [Range(0, .299f)] public float artAge = .06f;
        [Range(0, .7f)] public float legacyAge = .15f;
    }

    [CustomEditor(typeof(BlackFlashPeakMass3DProfile)), CanEditMultipleObjects]
    public sealed class BlackFlashPeakMass3DInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            string[] names = { "model", "blackShader", "modelScale", "modelEuler", "blackColor", "background", "cameraDistance", "fieldOfView", "artAge", "legacyAge" };
            string[] labels = { "Blender 최대 파열 모델", "무광 검정 셰이더", "새 후보 크기", "새 후보 기준 회전", "검은 본체 색상", "검수 배경색", "카메라 거리 (m)", "카메라 시야각", "기존 2D 검수 시각 (초)", "기존 REV1 검수 시각 (초)" };
            EditorGUILayout.HelpBox("정적 조형 QA 전용. 실제 전투와 기존 프로필을 변경하지 않습니다. 미술적 최종 승인은 사용자 검수 대기입니다.", MessageType.Info);
            for (int i = 0; i < names.Length; i++)
                EditorGUILayout.PropertyField(serializedObject.FindProperty(names[i]), new GUIContent(labels[i]), true);
            serializedObject.ApplyModifiedProperties();
        }
    }
}
