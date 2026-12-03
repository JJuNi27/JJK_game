# PASS4H Black Flash Full Composite V1

2026-11-29 KST · LOCAL_ONLY · CODEX VALIDATED · 사용자 시각 검수 대기

## 검수 방법

Unity 메뉴 `JJK Game → 시부야 PASS4H → 흑섬 FULL COMPOSITE V1 비교`를 연다. Edit Mode에서 후보를 선택한 뒤 `처음 → 재생`을 누른다. 기본은 도로·캐릭터 대리물, 정면, 1배속이다. 반복, 0.5/0.25배속, 45도·측면, 드래그 회전, 타임 슬라이더를 제공한다.

- `Codex F`, `CLAUDE-V1` 전체, `BLACK FLASH FULL COMPOSITE V1`을 비교한다. `동일 조건 L7 단독`을 켜면 Codex는 C의 L7을 쓰고 세 후보의 다른 레이어를 끈다.
- 신규 후보의 각 L0–L7 토글과 `화면 임팩트 → 기본 / 저강도 / 끔`을 사용한다. 보존 후보는 각자의 원래 합성 구성을 보여준다.
- `설정 선택`에서 [한국어 Profile](../unity/Assets/Shibuya/Editor/BlackFlashFullComposite/Black%20Flash%20Full%20Composite%20V1%20QA.asset)을 편집하고 `설정 다시 읽기`를 누른다. 전체 크기·재생 시간·시드, 레이어별 시작/수명/강도/크기, L7 마디·두께·전개·소거·포즈 유지, 화면 효과, 접촉광·외곽 색, 파편·먼지·연무, 잔류 방전 수·폭·색을 편집할 수 있다.

[도로 전체 1배속](../unity/Logs/ShibuyaPass4HFullCompositeV1QA/20261129/capture-002/videos/road-full-1x.mp4) · [도로 0.25배속](../unity/Logs/ShibuyaPass4HFullCompositeV1QA/20261129/capture-002/videos/road-full-quarter.mp4) · [도로 L0 기본·저강도·끔](../unity/Logs/ShibuyaPass4HFullCompositeV1QA/20261129/capture-002/videos/road-L0-1x.mp4)

| 비교 | 정면 | 45도 | 측면 |
| --- | --- | --- | --- |
| 전체, 1배속 | [영상](../unity/Logs/ShibuyaPass4HFullCompositeV1QA/20261129/capture-002/videos/full-0-1x.mp4) | [영상](../unity/Logs/ShibuyaPass4HFullCompositeV1QA/20261129/capture-002/videos/full-45-1x.mp4) | [영상](../unity/Logs/ShibuyaPass4HFullCompositeV1QA/20261129/capture-002/videos/full-90-1x.mp4) |
| L7 단독, 1배속 | [영상](../unity/Logs/ShibuyaPass4HFullCompositeV1QA/20261129/capture-002/videos/L7-only-0-1x.mp4) | [영상](../unity/Logs/ShibuyaPass4HFullCompositeV1QA/20261129/capture-002/videos/L7-only-45-1x.mp4) | [영상](../unity/Logs/ShibuyaPass4HFullCompositeV1QA/20261129/capture-002/videos/L7-only-90-1x.mp4) |

## 레퍼런스와 위치 선택

30fps 원본과 기존 연속 분석 자료를 재확인했다. 아래 번호는 원본의 0부터 센 프레임이다. 영상에서 보는 윤곽을 기준으로 비교했다. [기존 장면별 분석](design/BLACK_FLASH_VFX.md#3-주팬퍼-영상--캐릭터-비교와-관찰) · [Claude 검토 자료](SHIBUYA_BLACK_FLASH_CLAUDE_V1_REVIEW.md) · [원본 표본](../unity/Logs/ShibuyaPass4HFullCompositeV1QA/20261129/local-source-beats.jpg)

| 관찰 | Full Composite에 적용 |
| --- | --- |
| 이타도리 F33–42. 첫 화면 충격 뒤 굵은 좌상 주획이 유지됐다가 우측의 긴 외곽이 주도한다. F46–51에는 각진 중심과 상부에서 새 윤곽이 드러난다. | 작은 고정근 → 우측 앞층 방출 → 좌측 뒤층 점화로 주도 방향을 넘긴다. 큰 획의 성장과 별개의 점화를 각각 구축했다. |
| 나나미 F2170–2193. 큰 파열의 축과 압력은 무기와 자세를 따라 읽히고, 중심에 날카로운 짧은 표식이 겹친다. | 동일한 X를 시간차로 반복하는 대신 3D 경로의 중심·방향·폭·깊이를 다르게 만들고 P-CT를 자체 비트에 둔다. |
| 고죠 F2410–2433과 F2935–2958. 타격 높이와 축이 달라지고 연속 접촉 구간에 네거티브가 다시 등장한다. | 이 프리뷰는 단일 타격을 표현한다. 첫 시각에 55ms 흑백 충격을 두고 L7 내부 재점화에는 전체 화면 반전을 걸지 않는다. |
| 로블록스 F47–62. 흑백이 지나간 후에도 흰 압력, 큰 검은 획, 흩어지는 검은 파편과 붉은 연무가 서로 다른 수명으로 남는다. | L5의 각진 파편·낮은 먼지·뒤층 연무와 L6의 얇은 전기를 분리해 L7보다 늦게 종료한다. |

윤곽이 잠시 유지되는 장면과 교체되는 장면은 화면에서 구별했다. 가림이나 카메라 움직임이 섞인 구간의 실제 XYZ와 동일 개체 여부는 확인할 수 없다. 접촉을 0으로 놓고 역할이 같은 구간을 비교한 시트에 각자의 실제 상대 시각을 넣었다. [팬텀 퍼레이드 단계 대조](../unity/Logs/ShibuyaPass4HFullCompositeV1QA/20261129/capture-002/sheets/phantom-phase-comparison.png)

Codex C/F의 장점은 이어지는 메시, 타격점에 남는 루트와 규칙적인 외곽 소거다. L7 단독은 도로 구도에서 작고 가늘게 보였다. Claude V1에서 취한 장점은 굵은 몸통과 화면 충격, 큰 포즈의 유지, 타격점 주변에 남는 검은 파편이다. 기존 영상의 정면에서는 굵은 가시 여러 개가 같은 X축을 점유하고, 측면에서는 세로에 몰리는 샘플을 확인했다. 구체 각각의 역할이나 모든 잔류가 길다는 판단은 이 자료로 확정할 수 없다. 사용자가 남긴 두 후보의 피드백은 [표현 의도](wiki/vfx/visual-direction.md#2026-11-29-후보-피드백)에 기록했다.

## 하나의 타격으로 합성한 방식

| 층 | 기본 타이밍과 구현 |
| --- | --- |
| L0 | 0–55ms 흑백 충격, 이어 국소 적색 그레이드·방사 블러·팽창하는 왜곡. 245ms에 화면 효과 종료. 저강도는 35%. 색 보정 뒤 L1을 합성한다. |
| L1 | 4–83ms. 기존 접촉광 빌보드의 비대칭 섬광과 깊이 보호를 재사용했다. G/L7의 불투명 픽셀을 가리지 않으며 밝은 접촉부가 흑백 변환에 묻히는 문제를 합성 순서로 해결했다. |
| L2 | G의 기존 입체 메시와 도로 구도를 샘플링하고, 새 프리뷰에서 검은 본체를 0–280ms로 조절한다. |
| L3 | G의 외곽과 후광을 같은 가시 마스크에서 별도 합성한다. L2가 켜져 있으면 같은 G 형상에 붙으며, L3 단독에서는 자기 시간표의 G 외곽을 확인할 수 있다. 새 L7의 붉은빛은 L7이 소유한다. |
| L4 | 19–289ms. P-CT의 기존 렌더를 자체 시간축에 재배치해 타격 뒤 팽창하도록 했다. 화면에 넣는 L4 색 변화는 가까운 전경과 검은 본체에 의해 차단된다. |
| L5 | 25–665ms. 각진 사면체 파편 24개를 중심에서 시간차로 점화시킨다. 개별 수명·크기·방향으로 방출하고 가라앉힌다. 낮은 먼지와 뒤층 연무는 기존 Particle System 베이크로 각각 운용한다. |
| L6 | 170–470ms. 시간차를 둔 세 경로와 짧은 곁가지. 자체 선 폭·휘도·감쇠를 갖고 기존 깊이를 읽는 얇은 방전이다. |
| L7 | 4–386ms. 중심 겹침, 31ms 우측 앞층 주획과 49ms 뒤쪽 갈고리, 135ms 좌측 뒤층 주획과 158ms 앞층 갈래, 229ms 낮은 후행 방출. 총 여덟 경로에 서로 다른 두께·깊이·점화·소거를 부여했다. |

기존 `PresentationBeatClock`의 명시적 경과 시간과 이벤트 순서를 참고했다. 새 Editor 프리뷰는 같은 타격 후 시간을 각 레이어에 입력하고 그 시각의 상태를 계산한다. 역순 스크럽에서 이전 이벤트의 소비 상태에 의존하지 않는다. L7 중심 경로와 팁 전개·외곽 소거는 연속적으로 계산하고, 큰 획의 유지 구간만 기본 25ms 간격으로 포즈를 유지한다. 수명을 바꿔도 이 간격은 실제 경과 시간으로 유지되며 0이면 연속 모션이다.

Sumzap의 타격·효과 트랙 구분과 프레임 단위 검수에서 시간표와 독립 토글 방식을 참고했다. 전경 왜곡 보호 사례를 참고해 이번 구현에서는 화면 왜곡의 목적지와 샘플 원본 양쪽을 깊이로 검사한다. L5는 기존 Particle System 기반이며, 외부 NovaShader·Flipbook이나 원본 게임 에셋을 도입하지 않았다. `rng-vfx`의 큰 실루엣 우선, 시간차 점화·겹치는 수명, 다각도 연속 캡처를 적용했다. [Sumzap 제작 도구](https://tech.sumzap.co.jp/entry/commitment-to-production-tools-that-have-created-a-variety-of-skill) · [Sumzap 왜곡 사례](https://tech.sumzap.co.jp/entry/technology-regarding-weather-changes-in-jujutsuphanpara-mugenkairo) · [기존 외부 기술 조사](references/PHANTOM_PARADE_TECH_RESEARCH.md)

## GPU 검증과 실패 기록

Unity 6000.3.20f1, Direct3D 11, RTX 5060. 최종 **9 PASS / 0 FAIL**. 새 타이밍·합성만 검증했다. [최종 수치와 검사](../unity/Logs/ShibuyaPass4HFullCompositeV1QA/20261129/checks-004/results.json) · [배치 컴파일과 렌더 로그](../unity/Logs/ShibuyaPass4HFullCompositeV1QA/20261129/editor-run-004.log)

- 레이어 단독과 전체에서 하나를 끈 상태를 각각 GPU 픽셀로 확인했다. 최종 13ms에서 L1 기여 593픽셀, 232ms에서 L6 기여 83픽셀이다. 밝기 및 면적 수치는 시각 합격 기준과 구분한다.
- 1ms 간격의 메시 표본 1,017건. 각 획의 닫힌 edge 및 단일 연결 성분, 고정 루트 변위 0m, 첫 주획 팁 변위 약 2.59m를 확인했다. 3각도 × 5시각에서 L7 본체 표본 38,974픽셀 중 내부 붉은 접합선 기준 초과 0.
- 전경 벽에서 불투명·연무·풍압 뒤침범을 검사했고, 왜곡만 켠 조건에서도 전경 벽 비교 픽셀 차이 0. L0 저강도/끔 구분, 종료 후 화면 복원, 내부 재점화의 흑백 재발동 부재를 검사했다.
- 역순 및 재생 반복 픽셀이 일치했다. 세 번 생성·렌더·정리한 뒤 새 본체 Mesh/RenderTexture/Material 순증가 0. 기존 Codex F·Claude 전체 도로 캡처 각 4프레임과 새 비교 경로의 RGB 차이 0. [배치 결과](../unity/Logs/ShibuyaPass4HFullCompositeV1QA/20261129/checks-004/results.json)
- 1·2차는 각각 7 PASS / 1 FAIL이었다. L1 단독은 보였지만 초기 흑백·본체와 겹친 전체 합성의 L1 차이는 2픽셀뿐이었다. HDR 보존 식의 단독 조정은 효과가 없었다. L1을 화면 처리 뒤에 따로 합성하되 같은 가시 마스크를 쓰고 폭을 확대했다. 3차 8 PASS 이후 연속 프레임에서 고립돼 보였던 주획에 앞·뒤층 보조 획을 보강하고, 연무를 넓히고 방전을 굵게 했다. L7 수명이 바뀌어도 포즈 유지 간격을 초 단위로 지키는 검사까지 포함해 최종 9 PASS를 기록했다. [1차](../unity/Logs/ShibuyaPass4HFullCompositeV1QA/20261129/checks-001/results.json) · [2차](../unity/Logs/ShibuyaPass4HFullCompositeV1QA/20261129/checks-002/results.json) · [3차](../unity/Logs/ShibuyaPass4HFullCompositeV1QA/20261129/checks-003/results.json) · [보강 전 프레임](../unity/Logs/ShibuyaPass4HFullCompositeV1QA/20261129/capture-001/review-strip.jpg)

## 캡처 판단과 남은 사용자 결정

동일 타격 위치·카메라 거리와 FOV·배경·조명·무히트스톱 조건이다. 새 후보는 기존 Codex 시드 417701을 쓴다. Claude의 세 장획 시드 11·23·37은 원본 형태 보존을 위해 그대로 썼다. 각 54프레임의 640×360 GPU 영상을 60fps의 0.9초 클립으로 만들고 3회 반복했다. 단일 화면 임팩트의 시각 평가는 60fps 연속 프레임과 인코딩 검증에 근거한다. 동영상을 실시간으로 보거나 오디오를 듣는 검수, 실제 전투 및 렌더러 성능 검증은 수행하지 않았다.

연속 프레임에서 굵기와 방향 교대가 C보다 읽히며, Claude의 길고 강한 화면 관통과 세로 다발은 줄었다. 공통 RGB 임계로 센 정면 L7 단독의 최대 검정 면적은 Codex C 0.33%, Claude V1 3.67%, Full V1 1.83%였다. Full의 보강 전 값은 1.20%였다. 팬텀 퍼레이드의 화면 점유, 캐릭터 동작과 맞물린 가림, 로블록스의 넓은 공간 압력과 잔여 밀도는 여전히 차이가 있다. 도로 1배속에서 접촉점의 응축이 먼저 읽히는지, 화면을 낮췄을 때도 방출의 힘이 유지되는지, 방전·연무가 너무 약하거나 오래 남는지 사용자가 판단한다. [도로 연속 시트](../unity/Logs/ShibuyaPass4HFullCompositeV1QA/20261129/capture-002/sheets/road-comparison.png) · [다각도 점유 측정](../unity/Logs/ShibuyaPass4HFullCompositeV1QA/20261129/capture-002/silhouette-occupancy.json)

최종 GPU 캡처 486프레임은 PNG 인코딩 포함 약 6.82초, 새 불투명 기하의 최대 제출 정점은 1,216개였다. 이 수치는 배치 캡처 처리량과 샘플의 기하 규모에 해당한다. [렌더 환경](../unity/Logs/ShibuyaPass4HFullCompositeV1QA/20261129/capture-002/environment.txt) · [영상 manifest](../unity/Logs/ShibuyaPass4HFullCompositeV1QA/20261129/capture-002/videos/manifest.json)

## 보호와 Git 상태

독립 Editor 폴더에 새 Profile과 프리뷰·셰이더를 추가했다. 기준 G/P-CT와 기존 Codex A–F·Claude V1 소스·설정·QA, 실제 REV1, 전투 규칙, Gojo/VFXLab 및 잠금 기록을 보존했다. 사용자 요청대로 기존 Editor 종료 후 동일 프로젝트에서 그래픽 장치를 켠 명령어 배치로 검증했고, 프로젝트 사본과 새 Git 브랜치·worktree 없이 작업했다.

`feat/shibuya-combat-mvp`의 HEAD와 로컬 upstream은 `d074561fd3c17f1fb250caf0572ebcd54838ea0c`이며 원격 직접 조회는 이번 작업 범위 밖이다. 스테이지는 비어 있고 구현과 문서·로그는 LOCAL_ONLY다. [파일 보존 검증](../unity/Logs/ShibuyaPass4HFullCompositeV1QA/20261129/preservation-check.json) · [현재 상태](active/CURRENT_TASK.md#현재-상태)
