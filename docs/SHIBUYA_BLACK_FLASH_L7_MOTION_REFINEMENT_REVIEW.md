# PASS4H 흑섬 L7 Motion Refinement & Composite Preview

2026-11-28 KST · LOCAL_ONLY · CODEX VALIDATED · 사용자 원속도 시각 검수 대기

## 비교 프리뷰

Unity에서 `JJK Game → 시부야 PASS4H → 흑섬 L7 Cohesion & Impact-Core Polish`를 연다. Edit Mode에서 `A–F 비교`를 선택한 뒤 `처음` 및 `재생`을 누른다. 초기값은 1배속이며 `반복`, `0.5배속`, `정면`·`45도`·`측면`, `360도 회전`과 타임 슬라이더로 비교한다. `구도`의 `도로·캐릭터 대리물`을 고르면 전장 크기에서 볼 수 있다. 재생을 멈추고 같은 시각에서 후보를 바꾸면 자세를 직접 대조할 수 있다.

| 선택 | 프리뷰 |
| --- | --- |
| A | 기존 CORE-CONNECT |
| B | 기존 CORE-CONNECT-DYNAMIC |
| C | 신규 MOTION-REFINED |
| D | C + L1 접촉광 |
| E | C + L5 연무 |
| F | C + L1 + L5 러프 합성 |

A/B에서도 L1과 L5를 따로 켤 수 있다. C–F는 동일 L7 메시 인스턴스와 시간표를 공유한다. `L7 단독`이나 `중심부 단독`의 상태에서 비교 후 `전체 합성`으로 G와 P-CT를 다시 켠다. D/E/F의 보조 효과는 `A–F 비교` 또는 해당 토글에서 지정한다. 전경 가림은 `접합·가림 검수 → 전경 벽`, 파열 사이의 관계는 `파열별 ID`로 검토할 수 있다.

`모션·보조 효과 설정 선택`에서 한국어 Inspector를 연다. L7의 점화·전개·외곽 소거·종료 시각, 고정 루트, 독립 루트 이동량, 마디의 시작/변형 위치·반폭·단면 비틀림과 전개/변형/소거 곡선을 편집할 수 있다. L1은 크기·강도·색·시작·유지·페이드 및 크기/밝기 곡선, L5는 발생 위치·범위·크기·색·불투명도·속도·방향·시점·수명을 제공한다. 경로 마디나 파열 목록 구조를 편집한 뒤에는 `설정 다시 읽기`를 누른다. 설정 자산은 `Black Flash Motion Refinement QA.asset`이다.

## L7 모션

A는 중심 연결을 더했고 B는 짧은 점화 시차와 초기 길이 전개를 더한다. 두 후보 모두 동일한 기존 장획 경로를 사용한다. B의 작은 독립 루트 이동량은 90ms 정지 프레임에서 A와 차이가 작고, 움직임은 주로 기존 두 대각선의 크기 차이로 보인다. 이 패스는 CONNECT의 외곽 우선 소거와 공통 Red Rim을 재사용한다. [기존 Cohesion 원본](SHIBUYA_BLACK_FLASH_L7_COHESION_CORE_REVIEW.md)

C는 타격점 좌표에서 다음으로 진행한다.

| 시각 | 움직임 |
| --- | --- |
| 4–38ms | 타격점에 붙은 앞층 획이 안쪽에서 감기고, 22ms에 뒤층의 별도 짧은 획이 켜진다. |
| 38–100ms | 앞층의 우측 주획이 타격점에서 자라며 우측 외곽을 차지한다. 71ms의 중심 재점화가 두 깊이 사이에 겹친다. |
| 100–218ms | 우측 주획이 팁부터 물러나고 119ms에 뒤층 좌상향 주획이 점화한다. 169ms에 낮은 앞층의 짧은 획이 다시 켜진다. |
| 212–274ms | 상부에 짧은 후행 갈고리가 켜진 뒤 소거된다. 연무는 차례로 꺼지며 마지막 입자의 수명은 약 434ms에 끝난다. |

일곱 사건에는 각각 다른 경로와 수명이 있다. 고정 루트는 타격점에 남고, 경로의 중간 마디는 변형 곡선을 따르며, 팁은 경로 길이를 따라 전개하거나 물러난다. 독립 파열의 루트는 점화 이후 자체 곡선으로 이동한다. 각 파열은 끝에 캡이 있는 단일 연결 메시이며, UV 길이 방향 frontier와 검은 가시영역 마스크를 기존 합성에 넘긴다. 시드와 타격 후 초 단위 시간으로 형상을 결정한다. 프레임별 난수 샘플을 사용하지 않는다.

L1은 타격점에 고정된 따뜻한 백색의 비대칭 짧은 섬광이다. 크기 1.65m는 빌보드 전체 폭이고 밝은 부분은 그 안쪽이다. 0ms에 시작하고 25ms 유지 후 35ms 동안 소멸한다. L5는 73ms부터 41ms에 걸쳐 14개 연무를 점화한다. Particle System에 명시적 시각의 입자 위치·크기·회전·수명을 넣고 뷰에 맞춰 빌보드를 베이크한다. 공기층의 느린 퍼짐과 남는 연무가 목적이며 L4의 순간적인 풍압은 기존 P-CT가 담당한다. 두 층 모두 기존 가시영역과 전경 깊이를 읽는다.

## 레퍼런스와 캡처 판단

팬텀 퍼레이드 첫 타격을 F33(최초 시각 임팩트)에 맞췄다. F36–39의 좌상향 주획을 유지되는 표식으로, F41–42의 우측 큰 윤곽을 화면상 주도축 전환으로, F46–47의 각진 중심과 F48–51의 상부 윤곽을 별도 위치의 재점화 후보로 읽었다. 위치가 바뀐 윤곽의 동일 개체 여부, 카메라 기여와 정확한 원본 깊이는 미확인이다. 로블록스의 F49–58에서 큰 획의 후퇴와 남는 연무가 다른 수명으로 보이는 점을 L5에 사용했다. [시간 분석 원본](SHIBUYA_BLACK_FLASH_L7_MOTION_FORENSICS.md)

`rng-vfx` 연구에서 에너지 방향과 큰 실루엣을 먼저 정하고, 연속 변형과 독립 사건을 구분하며, 겹치는 수명을 재생과 연속 프레임으로 대조하는 원칙을 적용했다. C의 전면 주획은 44–87ms에 팁이 2.39m 움직인다. 이어 다른 깊이에서 더 짧은 좌상향 획이 우세해져 B와 시각 리듬이 다르다. 검수 초점은 [33–233ms 정면 시트](../unity/Logs/ShibuyaPass4HMotionRefinedQA/20261128/capture-001/sheets/A-B-C-temporal.png)와 1배속의 중심부 차이다. 이 원칙의 프로젝트 내 시각 효용은 사용자 시청 후 판단한다. [검토한 제작 원칙](references/PHANTOM_PARADE_TECH_RESEARCH.md#vfx-레퍼런스-움직임-분석과-공개-skill)

| 비교 단계 | 레퍼런스와 현재 차이 |
| --- | --- |
| 접촉 | 팬텀 퍼레이드는 F33–35 화면 반전과 넓은 백색 충격이 있다. D/F는 전경 뒤에서 가려지는 국소 접촉광을 0–60ms에 더한다. |
| 응축·주획 | F36–42에서는 중심 겹침이 더 조밀하고 주획이 화면 밖까지 이어진다. C의 주획은 38–100ms 안에서 우측으로 열리며 화면 안에서 크기 변화가 읽힌다. 초반 중심은 G를 합친 상태에서 여전히 짧게 보인다. |
| 교체·깊이 | F46–51은 낙차, 가림, 카메라·캐릭터 움직임과 합쳐진다. C의 119ms 방출과 212ms 상부 파열은 별도 3D 경로와 점화 시각을 쓴다. 정면에서는 B 대비 시간차가 잘 드러나고 깊이 변화는 45도·측면이 더 명확하다. |
| 종료 | 로블록스의 큰 붉은 공간 반응보다 E/F의 연무는 작고 옅게 남는다. 274ms 이후에는 새 L7이 사라진 위치에 낮은 연무 기여만 유지된다. 도로 구도에서는 주변 명암과 가림 때문에 기여가 더 약하게 읽힌다. |

[팬텀 퍼레이드 타격 단계 대조](../unity/Logs/ShibuyaPass4HMotionRefinedQA/20261128/accent-capture-001/sheets/phantom-and-qa-by-phase.png). 원본 30fps와 QA 60fps에서 최초 접촉을 0으로 표시하고 각 단계의 실제 상대 시각을 적었다. 카메라·재생 타이밍이 다른 구간은 단계 대응으로 비교했다. 이번 시각 관찰은 연속 프레임과 인코딩 검증에 근거한다. 원속도 영상을 실시간 시청하거나 오디오를 확인하지 못했다.

## 기술 검증과 증거

Unity 6000.3.20f1, Direct3D 11, RTX 5060. 명시적 시각으로 GPU 렌더한 480×480 프레임을 무음 60fps 클립으로 연결했다. 1배속 비교는 사건 0.7초를 4회 반복한다. 모든 후보에 같은 카메라 거리/FOV, 타격 위치, 기준 G/P-CT, 조명·배경 및 무히트스톱 조건을 적용했다. 도로 구도는 별도 공통 조건이다.

- [전체 변경 영역 6 PASS / 0 FAIL](../unity/Logs/ShibuyaPass4HMotionRefinedQA/20261128/checks-002/results.json). 새 파열의 연결된 닫힌 topology, 1ms 간격 573개 파열 샘플, 고정 루트 최대 변위 0m. 첫 주획은 정면·45도·측면의 점화/유지/소거 12개 표본에서 단일 가시 영역을 유지했다. L7 단독 내부 빨강 0, G와 합친 연결부 body 표본 7,782픽셀 중 내부 빨강 0. 전경 벽이 가린 L7도 검사했다.
- [보조 효과 최종 조정 3 PASS / 0 FAIL](../unity/Logs/ShibuyaPass4HMotionRefinedQA/20261128/accent-checks-001/results.json). C–F의 해당 시점 L7 ID·깊이 버퍼 일치, L1/L5 평가 시각 분리, 전경 가림, 불투명 본체 보존, 시간 재설정 및 재생 반복 픽셀 일치. L1은 8ms에 75→375픽셀, L5는 190ms에 3,797→6,545픽셀을 바꿨다. 수치는 영향 범위이며 미술 평가와 별개다.
- 최종 C/D/E/F를 3각도 × 42프레임으로 픽셀 대조했다. 현재 기본값에서 L1과 L5의 시간이 겹치지 않으므로, F를 시각별 C·D·E와 대조해 합성 불일치 0/126을 확인했다. [토글 연속 프레임 측정](../unity/Logs/ShibuyaPass4HMotionRefinedQA/20261128/accent-capture-001/sequence-toggle-audit.json)
- G/P-CT는 L7과 보조 레이어를 끈 상태의 12개 표본에서 BASE와 픽셀 차이 0. A/B는 이전 캡처 영상용 PNG와 각각 16프레임을 RGB로 대조해 차이 0. [이전 후보 대조](../unity/Logs/ShibuyaPass4HMotionRefinedQA/20261128/capture-001/old-candidate-comparison.json)
- 프로필·Scene 상태 검사는 통과했고 반복 재생 및 Dispose 후 새 L7 메시의 순증가량은 0이었다. 실제 전투는 Editor 연구 코드와 분리되어 있으며 Runtime·Scene·잠금값·Gojo 자산에 대한 작업 전후 해시로 보호를 대조했다. 실제 전투 테스트는 변경 범위에 포함하지 않았다. [파일 보존 검증](../unity/Logs/ShibuyaPass4HMotionRefinedQA/20261128/iteration-001/preservation-check.json)
- 첫 배치는 Package Manager IPC에서 종료됐고, 연결 허용 뒤에는 로그인 토큰이 없어 라이선스 오류가 발생했다. 사용자가 Hub에 로그인한 후 Unity 컴파일과 GPU 실행이 진행됐다. 첫 GPU 결과는 5 PASS / 1 FAIL이었다. Particle System 상태만 갱신한 연무가 배치 프리뷰에서 가시화되지 않아 명시적 카메라 빌보드 베이크로 해결했다. [최초 배치 로그](../unity/Logs/ShibuyaPass4HMotionRefinedQA/20261128/iteration-001/editor-checks.log) · [라이선스 로그](../unity/Logs/ShibuyaPass4HMotionRefinedQA/20261128/iteration-001/editor-checks-retry.log) · [첫 GPU 결과](../unity/Logs/ShibuyaPass4HMotionRefinedQA/20261128/checks-001/results.json)

### 영상과 프레임

- [A/B/C 정면 1배속](../unity/Logs/ShibuyaPass4HMotionRefinedQA/20261128/capture-001/videos/A-B-C-front-1x.mp4) · [45도](../unity/Logs/ShibuyaPass4HMotionRefinedQA/20261128/capture-001/videos/A-B-C-45-1x.mp4) · [측면](../unity/Logs/ShibuyaPass4HMotionRefinedQA/20261128/capture-001/videos/A-B-C-90-1x.mp4)
- [C/D/E/F 정면 1배속](../unity/Logs/ShibuyaPass4HMotionRefinedQA/20261128/accent-capture-001/videos/C-D-E-F-front-1x.mp4) · [45도](../unity/Logs/ShibuyaPass4HMotionRefinedQA/20261128/accent-capture-001/videos/C-D-E-F-45-1x.mp4) · [측면](../unity/Logs/ShibuyaPass4HMotionRefinedQA/20261128/accent-capture-001/videos/C-D-E-F-90-1x.mp4)
- [B/C/F 도로 1배속](../unity/Logs/ShibuyaPass4HMotionRefinedQA/20261128/accent-capture-001/videos/B-C-F-road-1x.mp4) · [정면 0.5배속](../unity/Logs/ShibuyaPass4HMotionRefinedQA/20261128/accent-capture-001/videos/B-C-F-front-half.mp4) · [F 다각도 1배속](../unity/Logs/ShibuyaPass4HMotionRefinedQA/20261128/accent-capture-001/videos/F-three-angles-1x.mp4)
- [접촉광·연무 비교 시트](../unity/Logs/ShibuyaPass4HMotionRefinedQA/20261128/accent-capture-001/sheets/C-D-E-F-accents.png) · [타격 후 파열 경로·루트·팁](../unity/Logs/ShibuyaPass4HMotionRefinedQA/20261128/capture-001/motion-trace.csv)

## 판단 및 Git 체크포인트

사용자는 B→C의 30–150ms에서 먼저 타격점에 에너지가 모이고 나서 뻗는 인상이 생기는지 볼 수 있다. C→D는 첫 섬광, C→E는 파열이 물러난 뒤의 연무, F는 함께 켰을 때의 가독성을 비교한다. L7 전체와 L1/L5는 사용자 시각 판단 대기이며, G/P-CT의 임시 PASS와 CONNECT 중간 끊김의 기존 승인 범위를 따른다. [결정 인덱스](wiki/decisions/index.md)

작업 시작과 종료 기준은 `feat/shibuya-combat-mvp`, HEAD 및 로컬 upstream `d074561fd3c17f1fb250caf0572ebcd54838ea0c`이다. 원격을 직접 새로 조회하지 않았다. 기존 로컬 변경을 보존했고 이 작업은 미스테이지 상태다. 캡처·영상·로그는 `unity/Logs/` 로컬 산출물이다. [현재 작업](active/CURRENT_TASK.md#현재-상태)
