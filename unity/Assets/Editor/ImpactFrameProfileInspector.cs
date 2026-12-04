using JJKGame.Presentation;
using UnityEditor;
using UnityEngine;

namespace JJKGame.EditorTools
{
    [CustomEditor(typeof(ImpactFrameProfile)), CanEditMultipleObjects]
    sealed class ImpactFrameProfileInspector : Editor
    {
        static readonly (string title, (string field, string label, string tip)[] rows)[] Groups =
        {
            ("기본", new[]
            {
                ("enabled", "임팩트 프레임 사용", "끄면 원래 화면을 그대로 보여 준다."),
                ("style", "표현 방식", "백색 플래시 · 검은 실루엣 · 만화풍 흑백(점무늬 중간톤) · 선·명암 흑백(순흑·순백 두 면) · 선 중심 흑백(공격자 백·피격자 흑)"),
                ("duration", "지속시간 (실제 초)", "VFX 감속·전역 시간 배율과 무관하다. 프레임 간격보다 짧아도 첫 프레임은 반드시 보인다."),
                ("strength", "효과 세기", "1보다 작으면 원래 화면과 섞인다."),
                ("paper", "여백(흰색) 밝기", "낮추면 화면 전체 밝기 변화가 줄어든다."),
            }),
            ("캐릭터 명암", new[]
            {
                ("contrast", "흑백 대비", null),
                ("toneLevels", "명암 단계 (만화풍 전용)", "2: 흑·백 · 3: 흑·망점·백 · 4: 흑·진한 망점·옅은 망점·백"),
                ("roleContrast", "역할 명암 차 (선·명암 전용)", "공격자는 어둡게, 피격자는 밝게 그림자 경계를 민다. 0이면 같음"),
                ("shadowThreshold", "그림자 경계", "높을수록 검은 면이 넓어진다."),
                ("detailKeep", "내부 명암 보존 (재질 색)", "머리카락·옷처럼 재질 밝기 차이를 명암에 반영하는 정도"),
                ("lightYaw", "광원 좌우 각도", "카메라 기준. 0은 카메라 쪽, 음수는 왼쪽"),
                ("lightHeight", "광원 높이 각도", null),
                ("attackerLightYaw", "공격자 광원 좌우 각도 (선·명암 전용)", "±90을 넘기면 역광이라 공격자의 카메라 쪽 면이 어둡게 남아 피격자와 구분된다."),
                ("attackerRimWidth", "공격자 흰 외곽 띠 폭 (540p 기준 px)", "광원 쪽 가장자리 안쪽에 넣는 흰 띠. 선·명암 전용. 0이면 없음"),
                ("rimLight", "외곽 흰 하이라이트", "어두운 옷끼리 겹쳐도 형태가 보이도록 가장자리를 밝힌다."),
            }),
            ("선 중심 흑백 전용", new[]
            {
                ("attackerShadow", "공격자 그림자 경계", "낮을수록 공격자가 흰 선화가 된다."),
                ("victimShadow", "피격자 그림자 경계", "높을수록 피격자가 검은 면이 되고 흰 선이 남는다."),
                ("attackerShadeWidth", "공격자 외곽 그림자 폭 (m)", "광원 반대쪽 외곽 안쪽의 검은 띠. 0이면 없음"),
                ("attackerOutline", "공격자 윤곽 굵기 배율", null),
            }),
            ("컷 직후 연결 윤곽", new[]
            {
                ("linkDuration", "유지 시간 (실제 초)", "컷이 끝난 뒤 접촉점을 향한 캐릭터 윤곽을 비춘다. 0이면 끔"),
                ("linkStrength", "윤곽 세기", null),
                ("linkWidth", "윤곽 폭 (540p 기준 px)", null),
                ("linkColor", "윤곽 색", null),
                ("linkReach", "접촉광 도달 거리 (화면 높이 비율)", null),
            }),
            ("선", new[]
            {
                ("outlineStrength", "윤곽선 강도", "캐릭터끼리 겹친 경계는 흰 틈으로 나눈다."),
                ("outlineWidth", "윤곽선 굵기 (540p 기준 px)", null),
                ("innerLines", "내부 선 강도", "면이 꺾이는 곳과 재질 경계"),
            }),
            ("배경과 접촉점", new[]
            {
                ("simplify", "배경 단순화", "1이면 흰 여백만 남고, 낮추면 배경 윤곽이 옅게 남는다."),
                ("focusLines", "집중선", "0이면 없음"),
                ("contactStrength", "접촉점 강조 세기", "피격자와 여백에만 그리며 공격자의 주먹·발은 가리지 않는다."),
                ("contactSize", "접촉점 강조 크기 (m)", null),
                ("accent", "선택 색상 세기", "접촉점 주변 테와 선만 물들인다. 0이면 완전 흑백"),
                ("accentColor", "선택 색상", null),
            }),
            ("연속 발동 (깜빡임 누적 완화)", new[]
            {
                ("repeatWindow", "연속으로 보는 간격 (초)", "직전 임팩트 프레임 뒤 이 시간 안에 다시 발동하면 아래 배율을 쓴다."),
                ("repeatStrength", "연속 발동 세기 배율", null),
                ("repeatDuration", "연속 발동 지속시간 배율", null),
            }),
            ("기술", new[] { ("shader", "합성 셰이더", "비워 두면 Hidden/JJK/ImpactFrame을 찾는다.") }),
        };

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            foreach (var (title, rows) in Groups)
            {
                EditorGUILayout.LabelField(title, EditorStyles.boldLabel);
                foreach (var (field, label, tip) in rows)
                    EditorGUILayout.PropertyField(serializedObject.FindProperty(field), new GUIContent(label, tip));
                EditorGUILayout.Space();
            }
            EditorGUILayout.HelpBox("표시 전용 설정이다. 판정·피해·입력에는 영향이 없다. 광과민 안전성은 검증되지 않았다.", MessageType.Info);
            serializedObject.ApplyModifiedProperties();
        }
    }
}
