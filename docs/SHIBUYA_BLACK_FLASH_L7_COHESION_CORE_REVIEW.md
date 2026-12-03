# PASS4H L7 — Cohesion & Impact-Core Polish

2026-11-04 KST · **LOCAL UNCOMMITTED · CODEX VALIDATED(targeted) · USER VERIFIED 대기**

독립 Editor QA에 여섯 후보를 추가했다. 기존 G, P-CT, OLD L7, NEW-B, NEW-B-DEPTH, 실제 전투 REV1은 수정하지 않았다. 이번 결과는 실제 전투 교체나 L7 미술 합격 선언이 아니다.

## 1. 시작 상태와 자료

- 브랜치 `feat/shibuya-combat-mvp`, HEAD `4933b37a1e10380042981384bb92a4d356ce8107`. 원격 조회/동기화 없이 로컬을 기준으로 작업했다.
- staged 0, 기존 tracked 수정은 `unity/unity.slnx`. 기존 개별 파일 1,718개의 SHA-256, 기존 로그 84,854개의 크기/수정시각, 레퍼런스 6개의 SHA-256을 새 QA 폴더에 기록했다.
- Unity 6000.3.20f1, Play 중지, `ShibuyaCombatMVP` dirty=false/root=7, Time.timeScale=1. Editor 포커스 요청/Play 전환/Scene 저장/AutoTick·프레임률 변경 없음.
- AGENTS, CURRENT_HANDOFF, CURRENT_TASK, USER_VERIFIED_SETTINGS, SHIBUYA_COMBAT_REBOOT, BLACK_FLASH_LAYER_V3, L7 Motion Forensics/Crackling Rework 및 G/L4 관련 보고서, UNITY_VALIDATION을 확인했다. 원격 handoff의 옛 상태와 로컬 후속 시제품을 구별했다.
- 레퍼런스는 `_local_refs/videos/blackflash_refs/`. 이번에는 기존 forensic 원본 프레임/추적표를 재사용했다. 주팬퍼 F36–42(1.20–1.40초)의 큰 획+짧은 중심 획, F46–51의 다른 위치 윤곽, 로블 F49–58(1.633–1.933초)의 큰 획→연기/잔류 전환을 참고했다. 영상의 레이어 수·정확한 XYZ·동일 개체 여부는 확정하지 않았다.

모든 새 QA 경로의 공통 루트는 `unity/Logs/ShibuyaPass4HL7CohesionQA/20261104/`다. 이 문서의 QA 링크는 로컬 ignored 산출물이며 GitHub에 저장된 영상으로 해석하지 않는다.

## 2. 중간 끊김의 실제 원인

기존 [BlackFlashCrackleGeometry.cs](../unity/Assets/Shibuya/Editor/BlackFlashL7Rework/BlackFlashCrackleGeometry.cs)의 `CrackleFragment.Sample`은 동일 획을 두 닫힌 조각으로 만든다. part 1에 `breakTravel * split`을 적용하는 의도된 절단 외에도, DEPTH 후보는 두 조각에 각각 `+.22*sin(u*pi)`와 `-.25*sin(u*pi)`의 **다른 Z 변형**을 적용한다. 절단 전에도 접합점 깊이가 달라진다.

`gap-probe-001/measurements.csv`는 같은 획만 남기고 카메라를 고정한 대조다. probe의 candidate 2/3은 **이전 QA의 NEW-B/NEW-B-DEPTH 번호**이며 새 여섯 후보 번호와 다르다.

|원본·획·시각|정상 접합 거리|절단 이동만 제거|소거 마스크만 억제|판단|
|---|---:|---:|---:|---|
|NEW-B, long 0, 55ms|0m|0m|0m|절단 전 연결|
|NEW-B, long 0, 130ms|0.410487m|0m|0.410487m|이전 보고의 약0.41m 실제 분리 재현|
|NEW-B-DEPTH, long 0, 55ms|약0.470000m|약0.470000m|약0.470000m|fade=0·절단 전부터 Z 접합 불연속|
|NEW-B-DEPTH, long 0, 130ms|약0.577062m|약0.470000m|약0.577062m|깊이 불연속+절단 이동이 합쳐짐|

**이번 사례의 확인된 원인은 실제 조각 위치 불연속이다.** 전경 가림이나 서로 다른 독립 획의 우연한 정렬 없이도 단독 렌더에서 재현된다. 모든 화면상 빈틈이 이 원인이라는 뜻은 아니다.

기존 G의 과거 내부 소거 문제 재발로 단정하지 않았다. `dissolve-probe-001`에서 원본 long 0의 깊이/절단 이동을 배제하고 130–149ms를 1ms 간격으로 비교했다. 검사한 20시점에서 소거 마스크만으로 한 획이 여러 연결 영역으로 나뉘는 반례는 찾지 못했다. 원본 L7 마스크의 hash 소거가 수학적으로 엄격한 단조 frontier라는 증명도 아니다. G의 기존 셰이더는 변경하지 않았다.

## 3. 여섯 후보와 변경 격리

|후보|새 연결 처리|새 중심 파열|추가 시간 연출|
|---|---|---|---|
|BASE|없음|없음|보존 G+P-CT|
|CURRENT-DEPTH|없음|없음|보존 NEW-B-DEPTH|
|CONNECT|있음|없음|원본 점화/종료 시간 유지|
|CORE|없음|있음|원본 장획·절단·깊이 유지|
|CORE-CONNECT|있음|있음|원본 장획 점화/종료 시간 유지|
|CORE-CONNECT-DYNAMIC|있음|있음|점화 시차·연결 방출·독립 획의 소규모 이동|

`CorePreservesAllOriginalLongGeometry`는 CORE의 장획 정점이 원본과 일치하는지 확인했다. CORE에서 중심부를 끄면 CURRENT-DEPTH와 **정확 차분 0픽셀**이다. BASE/CURRENT 대조도 동일 카메라 여백에서 원본 렌더와 정확히 일치했다.

새 QA의 카메라 여백은 1.55로 통일했다. 원본 자산의 1.35 값은 변경하지 않았다. 옛 영상과 비교할 때 화면상 크기가 다를 수 있으므로 이번 여섯 후보끼리 같은 조건으로 비교한다.

### 연결형 / 독립형 규칙

- 장획 0/1은 중심의 연결근을 가진 **Connected** 역할, 장획 2/3/4는 별도 루트·시각의 **Independent** 역할이다. 중심 파열도 부모 장획이 있는 2개와 독립 2개로 나뉜다.
- 역할은 파열 간 관계다. CONNECT 계열에서는 **독립적으로 점화된 획도 그 획 자체의 중간은 이어진다**. 새 위치 점화를 잘린 조각 이동으로 대신하지 않는다.
- 새 소유 메시에서 기존 `breakTravel`을 되돌리고, 두 조각에 같은 연속 Z 함수를 적용한다. 원래 knots의 비대칭 경로·깊이 lane/travel은 재사용한다. 따라서 CONNECT는 실제 절단 이후의 조각 위치도 바뀐다. “전체 원본 정점 불변”이라고 표현하지 않는다.
- 새 연결형 소거는 UV 길이축의 `1-fade-u` frontier다. 끝에서 루트 쪽으로 후퇴하며 중간에 hash 구멍을 뚫지 않는다. CORE의 원본 장획에는 이 새 마스크를 적용하지 않는다.
- 연결근 끝은 매 시점 부모 장획의 루트에 맞춘다. 연결근은 길이 성장시키지 않고, 부모 종료 전 먼저 소거되지 않도록 한다. 나머지 독립 중심 획은 자체 시간표를 가진다.

## 4. CORE — 덩어리 대신 짧은 루트와 교차 획

새로 설계한 4개의 짧은 꺾인 경로다. 기존 메인 형상을 축소 복제하거나 구체/입자 수 증가로 중심을 채우지 않았다.

|중심 ID|역할|점화/종료, 기본값|깊이·관계|
|---|---|---|---|
|0|타격점→좌상 방출 연결근|12/155ms|가까운 쪽, 장획0에 연결|
|1|짧은 뒤층 교차|19/120ms|Z 약0.62–0.94m, 독립|
|2|타격점→하우 방출 연결근|35/190ms|반대 깊이의 장획1에 연결|
|3|후행 중심 재점화|104/220ms|Z 약−0.60–−0.25m, 독립|

초기 전개 8ms, 중심 폭 약0.024–0.070m(가늘어지는 끝0.002m), 두께0.045m. 가로·세로 중심 반경0.85m, 폭/깊이 배율1.0, 동시 중심 파열 상한4다. 연결 endpoint는 부모 위치를 우선한다. coreRadius는 XYZ 구 반경이 아니며 부모 연결점을 제한하는 값도 아니다.

단독 중심부 90ms 캡처의 검은 픽셀은244개, 검사 ROI 점유는 약5.96%였다. 이는 지정 카메라/ROI의 기술 수치이며 미술 밀도 목표나 합격 기준이 아니다. 빈 공간을 유지하고 연결근이 추가됐다는 것은 확인했지만, 실제 크기에서 충분히 응축되어 느껴지는지는 사용자 검수 대상이다.

## 5. DYNAMIC의 시간 구조와 관찰

- 장획 점화 기본값은 28/52/98/163/191ms. DYNAMIC에서 20/52/106/155/191ms로 바꾼다. 해당 장획의 다른 시간값도 같은 offset으로 이동하여 수명 자체는 유지한다.
- 중심부 점화는 12/23/43/116ms. 모두 한 번에 켜진 뒤 한 번에 날아가는 구조가 아니다.
- 연결 장획은 루트를 유지하며 중심선을 초기 길이42%→100%로38ms 동안 확장한다. 획의 단면 폭/두께를 같이 거대하게 늘리지 않는다.
- 독립 장획은 원래의 다른 루트와 재점화를 유지하고 최대 이동 조절값0.28m를 사용한 작은 XY 이동을 더한다. 카메라 방향 돌진이나 추가 Z 전체 확대는 넣지 않았다.

연속 캡처에서는 12–43ms 중심/연결근 점화, 약20–90ms 장획 방출, 106–191ms 다른 방향의 점화가 겹친다. 90ms 정지 영상만 보면 CORE-CONNECT와 DYNAMIC은 비슷하다. 초기 33/67ms의 장획 길이와 100–133ms의 교체 시점이 더 유용한 비교 구간이다.

**검수 우선 후보는 CORE-CONNECT-DYNAMIC, 안정적인 대조는 CORE-CONNECT**다. 초기 길이 변화와 후행 점화 시간차를 함께 검토할 수 있기 때문이다. 다만 8ms 수준의 일부 시차는60Hz 한 프레임보다 짧다. 정면 고정 시 레퍼런스만큼 큰 실루엣 교체/전기적 날뜀이 느껴진다고 확정하지 않는다. 현재도 일부 포즈는 X/꺾인 리본처럼 읽힐 여지가 있다. DYNAMIC 자동 최종 채택은 하지 않는다.

## 6. Unified Rim / 가림 / 실제 교차

동일 L7 세트는 하나의 가장 가까운 가시영역·깊이 마스크를 공유한다. G는 별도 ID다. 새 composite에서 **G에 붙는 중심 연결근**은 명시적으로 표시하여 겹친 검정을 공통 외곽으로 다룬다. 첫 확대 캡처에서 깊이상 허용된 전방 붉은 선도 중심부에서는 접합선처럼 보였기 때문에 이 구분을 추가했다. 원본 G/Unified Rim/기존 L7 composite는 수정하지 않았다.

독립 세트의 정당한 앞쪽 sharp rim은 기존 깊이 차이 기준을 유지한다. 가까운 깊이의 검정 접촉은 외곽을 공유한다. 후방 rim과 soft glow는 전경 검정/전경 가림물을 덮지 않는다. soft glow를 검은 본체 위로 합성해 밀도를 위장하지 않았다.

`audit-001`은 새4후보×6시점×5시점방향=120개 실제 GPU 표본이다.

|측정|결과|의미·한계|
|---|---:|---|
|opaque body 표본 합계|275,702픽셀|전체120표본 누적이며 한 프레임 크기 아님|
|검정 마스크 위 붉은 픽셀|5,062|전부 분리된 전방 세트의 허용 sharp rim으로 분류|
|정책으로 설명되지 않은 붉은 픽셀|0|해당 표본/해상도/깊이 정책 범위|
|붙는 연결근 body / 내부 붉은 픽셀|9,425 / 0|새 공통 외곽 처리 확인|
|원본 메시 pair 교차 검출 기록|30건|연결근 관련 분류25, 기타5. 전부0이라는 주장이 아님|

원본 비동일평면 삼각형 교차 검사에서 CORE/C-C/DYNAMIC 각각9/9/12건의 mesh-pair 표본이 검출됐다. 기타5건 중3건은 뒤층 core1과 G4, DYNAMIC의2건은 core0과 후행 core3의 교차다. 나머지는 연결 endpoint/연결근 관련이다. 같은 pair의 다른 시각은 별도 기록이며 고유 삼각형30개라는 의미가 아니다.

이 감사는 **shader로 소거된 부분을 제외하지 않은 원본 메시** 검사다. coplanar 접촉·완전 포함·한 pair의 모든 교차 위치는 검증하지 않는다. 렌더에서 설명되지 않은 붉은 선0과 실제 공간 교차 존재는 동시에 성립한다. 에너지 획 교차를 강체 충돌처럼 모두 제거하지 않았지만, 이것이 원속도에서 자연스러운지는 사용자 확인이 필요하다.

별도 fixture는 같은 세트 겹침, G전방/L7후방, 반대 순서, 가까운 깊이, 중심 과밀, 전경 벽을 다룬다. 기존0픽셀 검사가 모든 장면을 증명했다고 확대하지 않는다.

## 7. 비교 자료

캡처 루트: [`capture-001`](../unity/Logs/ShibuyaPass4HL7CohesionQA/20261104/capture-001/). 53개의 MP4와 프레임/PNG/trace를 보존했다. `videos-manifest.json`에 해상도·길이·60fps·프레임 수·크기가 있다.

**명시적 시각의 Editor GPU 프레임을60fps로 연결한 오프라인 원속도 영상**이다. 실제 Play Mode 녹화, 실시간 GPU 성능60fps, 오디오 타격감 검증이 아니다. `.5x`만 별도 저속이며 다른1x 영상은 동작 속도를 늦추지 않았다. 반복 영상은 사건 후 대기까지 포함한1초 클립4회, QA창 반복 간격은0.4초다.

먼저 볼 자료:

- [여섯 후보 원속도4회](../unity/Logs/ShibuyaPass4HL7CohesionQA/20261104/capture-001/videos/six-candidates-four-loops.mp4)
- [CURRENT→CONNECT 원속도4회](../unity/Logs/ShibuyaPass4HL7CohesionQA/20261104/capture-001/videos/CURRENT-DEPTH-vs-CONNECT-four-loops.mp4)
- [CURRENT→CORE 원속도4회](../unity/Logs/ShibuyaPass4HL7CohesionQA/20261104/capture-001/videos/CURRENT-DEPTH-vs-CORE-four-loops.mp4)
- [CONNECT→CORE-CONNECT 원속도4회](../unity/Logs/ShibuyaPass4HL7CohesionQA/20261104/capture-001/videos/CONNECT-vs-CORE-CONNECT-four-loops.mp4)
- [CORE-CONNECT↔DYNAMIC 원속도4회](../unity/Logs/ShibuyaPass4HL7CohesionQA/20261104/capture-001/videos/CORE-CONNECT-vs-CORE-CONNECT-DYNAMIC-four-loops.mp4)
- [DYNAMIC 원속도4회](../unity/Logs/ShibuyaPass4HL7CohesionQA/20261104/capture-001/videos/CORE-CONNECT-DYNAMIC-four-loops.mp4) / [0.5배속](../unity/Logs/ShibuyaPass4HL7CohesionQA/20261104/capture-001/videos/CORE-CONNECT-DYNAMIC-half.mp4)
- [끊김 전후 단일 획](../unity/Logs/ShibuyaPass4HL7CohesionQA/20261104/capture-001/comparisons/gap-before-after.png) / [같은 획 원속도](../unity/Logs/ShibuyaPass4HL7CohesionQA/20261104/capture-001/videos/CURRENT-vs-CONNECT-single-stroke-1x.mp4)
- [중심부 확대 비교](../unity/Logs/ShibuyaPass4HL7CohesionQA/20261104/capture-001/comparisons/center-crops.png) / [중심부만](../unity/Logs/ShibuyaPass4HL7CohesionQA/20261104/capture-001/comparisons/core-only-poses.png)
- [도로·캐릭터6후보](../unity/Logs/ShibuyaPass4HL7CohesionQA/20261104/capture-001/videos/six-candidates-road-1x.mp4) / [도로DYNAMIC](../unity/Logs/ShibuyaPass4HL7CohesionQA/20261104/capture-001/videos/CORE-CONNECT-DYNAMIC-context-1x.mp4)
- [정면·45도·측면·후면·상단](../unity/Logs/ShibuyaPass4HL7CohesionQA/20261104/capture-001/comparisons/CORE-CONNECT-DYNAMIC-five-views.png)
- [90ms정지360도](../unity/Logs/ShibuyaPass4HL7CohesionQA/20261104/capture-001/videos/CORE-CONNECT-DYNAMIC-90ms-360.mp4) / [사건 재생 중 회전](../unity/Logs/ShibuyaPass4HL7CohesionQA/20261104/capture-001/videos/CORE-CONNECT-DYNAMIC-animated-orbit-1x.mp4)
- [측면](../unity/Logs/ShibuyaPass4HL7CohesionQA/20261104/capture-001/videos/CORE-CONNECT-DYNAMIC-side-1x.mp4) / [45도](../unity/Logs/ShibuyaPass4HL7CohesionQA/20261104/capture-001/videos/CORE-CONNECT-DYNAMIC-angle45-1x.mp4) / [상단](../unity/Logs/ShibuyaPass4HL7CohesionQA/20261104/capture-001/videos/CORE-CONNECT-DYNAMIC-top-1x.mp4)
- [중심부OFF↔ON](../unity/Logs/ShibuyaPass4HL7CohesionQA/20261104/capture-001/videos/DYNAMIC-core-OFF-vs-ON-1x.mp4), 같은 폴더의 `core-only` / `connected-only` / `independent-only` / `sharp` / `glow` / `solo-IDs` 영상
- [가림 fixture color/ID](../unity/Logs/ShibuyaPass4HL7CohesionQA/20261104/capture-001/comparisons/join-depth-fixtures.png), `layers/`의 검정/Sharp/Glow/ID/깊이 정지 PNG

### 관찰 범위

부호화 MP4를 다시 디코딩해 초반 연속 프레임을 확인했다(`comparisons/*-decoded.png`). 정면 확대에서는90ms의 끊긴 붉은 접합이 CONNECT에서 사라지고130ms의 큰 물리적 분리가 이어진다. CORE는 타격점 위/아래에 짧은 루트와 후행 점화가 보태진다. DYNAMIC 초기 장획은 짧게 출발해 펼쳐지며, 후반 독립 획은 별도 위치에서 남는다.

90ms360도120표본에서 새 레이어는 BASE 대비 최소3,796개 변경 픽셀을 유지했고 프레임 테두리에 닿는 차분은0이었다. 이는 정지 조형의 다각도 표시 확인이다. **정면 원속도에서 깊이감이 충분하다는 평가와 다르다.** 측면/상단에서 다른 투영과 가림은 보이지만 짧은 사건을 정면으로 볼 때 XYZ 인식은 아직 제한될 수 있다.

도로 구도는 실제 Scene이 아닌 기존 QA 도로·블록 대리물이다. 중심부 일부는 캐릭터에 가리며 장획은 캐릭터 좌상/우하를 크게 가로지른다. 문서 그림만으로 실전 시야/카메라 거리 전체를 승인하지 않는다.

## 8. 기술 검증과 이력

|실행|PASS / FAIL / SKIP|범위|
|---|---|---|
|`run-001/results.json`|18 / 0 / 0|첫 독립 GPU/형상 targeted|
|`phase-001` 시각 조사|자동 수 합산 없음|중심 연결근의 전방 붉은 선을 접합선처럼 읽을 수 있어 새 composite 보완|
|`run-002/results.json`|19 / 0 / 0|최신 단일 targeted. 연결근 공통 외곽 검사 추가|
|`audit-001/results.json`|2 / 0 / 0|별도120표본 픽셀 정책 및 원본 메시 교차 계측 수행. 무교차 합격 아님|

**19+2를 단일21개 전체 실행 성공으로 합산하지 않는다.** 이전 L7의18+2+2도 별도 이력이다. 이번 새 실행에 자동 FAIL은 없었고, 캡처에서 발견한 시각적 내부선 보완 전후는 `phase-001`, `source-phase-001`, `phase-002`에 보존했다. 예전 실패/XML/QA를 삭제하거나 새 PASS로 덮지 않았다.

최신19검사는 원본 exact 대조, CORE 장획 불변, 요인 격리, CORE-OFF 픽셀 일치, 연결 거리/루트 연결, 외곽 우선 단일 연결영역, 동시 중심 상한, 중심 기여·빈공간, dynamic root, 동일 세트/붙는 연결근 접합, 양방향 깊이/유사 깊이, soft glow, 카메라 불변·유한 정점, 각도·벽, 반복·정리, 보호 데이터·Scene을 다룬다. 상세 이름/수치는 원본 JSON에 있다.

- 최대 연결 접합 거리 약`2.67e-7m`, core→parent 약`2.46e-7m`.
- 단일 연결 획 fade0.15/0.35/0.60의 가시 연결영역 각1개(8픽셀 미만 조각은 제외한 화면 연결영역 검사). 전체 시간/모든 시점의 위상 증명은 아니다.
- 동시 중심 제한을2로 바꾼 disposable clone에서 최대2개 확인. 저장값4 유지.
- warm-up 뒤 생성/재생/정리3회: Mesh/Material/Renderer/RT 순증가 각각0. 무한 시간 누수 부재 증명은 아니다.
- 마지막 UI 상태 표시만 시간표/역할 명시로 정리했다. 그 뒤 컴파일 정상, 역할표시 smoke 정상. 렌더링 변경이 없어19검사/전체 촬영을 반복하지 않았다.
- 마지막 C# compile 정상, 두 신규 Shader 오류 없음. Editor Console 실제 오류0/경고3. 기존 PASS4F CS0252/CS0108 경고이며 Pipeline 누적 warn counter와 구별한다.
- Play=false, scene dirty=false/root7, TimeScale1, targetFrameRate−1/vsync0. Play/게임플레이 회귀를 실행한 것으로 표현하지 않는다. 기존 PASS4A 미해결18건도 그대로다.

### 리소스와 성능 한계

새 후보 전용18개 메시(장획10조각+core8조각), 합계792정점/1,512삼각형, 검사시점 최대 활성12renderer다. G 미러5개, fixture3개와 보존 source preview의 보조 렌더 자원은 이 숫자에 포함하지 않는다.

새 전용 material4개(원본 mask, 연결 mask, 전경 가림, 합성), RT2개(ARGBFloat/ARGBHalf). 480² 논리 color buffer 약5.27MiB, 부가 preview/source/깊이 버퍼 제외. core마다 fullscreen pass를 따로 만들지 않고 공유 마스크와 합성을 사용한다. BASE/current는 보존 경로를 반환하며 CONNECT는 새 장획, CORE/C-C는 중심 조각, DYNAMIC은 같은 개수의 정점 갱신을 추가한다. QA helper가 중첩된 구조이므로 이 숫자를 게임 최종 draw-call 예산으로 쓰면 안 된다.

**GPU ms·정확한 draw call·overdraw·실시간 FPS는 측정하지 않았다.** 정점/법선 재생성 및 배열 읽기는 Editor R&D 비용이 있고 게임 연결 시 별도 최적화가 필요하다. 오프라인60fps 출력은 성능 근거가 아니다.

## 9. QA 메뉴 / Inspector / 파일

**JJK Game → 시부야 PASS4H → 흑섬 L7 Cohesion & Impact-Core Polish**. Play Mode 없이 사용한다. 에이전트는 이 창을 자동으로 열거나 전면 활성화하지 않았다.

1. CURRENT-DEPTH→CONNECT를 같은90/130ms에서 비교. 메인G/P-CT를 끄면 긴 획 접합이 잘 보인다.
2. CURRENT→CORE, CONNECT→CORE-CONNECT를 원속도로 비교. 중심부 ON/OFF 및 중심부 단독 버튼으로 기여를 분리한다.
3. CORE-CONNECT↔DYNAMIC을1x 반복 후0.5x로 확인. 새로 뻗는 장획과 독립 재점화가 잘린 조각처럼 보이지 않는지 판단한다.
4. 정면/45도/측면/후면/상단,90ms고정360도, 사건 재생 중 회전을 각각 본다.
5. 검정/Sharp/Glow/세트ID/깊이/파열ID와 가림 fixture 확인. 연결 상태 텍스트는 시간표 정보이며 실제 가시성은 ID/깊이를 본다.
6. 도로·캐릭터 대리물 구도에서 중심 과밀·캐릭터 가림 확인. 창 닫기 또는 임시 자원 정리로 종료한다.

Data Asset: `unity/Assets/Shibuya/Editor/BlackFlashL7Cohesion/BlackFlash Cohesion QA.asset`. 한국어 scoped CustomEditor로 원본 참조, 장획 역할, core enable/parent/knots/점화·포즈·소멸/두께, 동시상한/반경/폭/깊이, 방출 시간·초기 길이, 종합 점화 시차/독립 이동, 검수 여백을 편집한다. 기존 Crackle knot drawer를 재사용한다. 원본 장획 튜닝은 참조하며 값의 불필요한 복사 필드를 늘리지 않았다. 설정 변경 후 QA창의 **설정 다시 읽기**로 새 clone을 만든다.

새 파일 총23개(기존 파일 수정0):

- `docs/SHIBUYA_BLACK_FLASH_L7_COHESION_CORE_REVIEW.md` (이 문서)
- `tools/blackflash_cohesion_gap_probe.cs`
- `tools/blackflash_cohesion_dissolve_probe.cs`
- `tools/blackflash_cohesion_audit.cs`
- `tools/blackflash_cohesion_supplement.cs`
- `tools/blackflash_cohesion_evidence.py`
- `unity/Assets/Shibuya/Editor/BlackFlashL7Cohesion.meta`
- 같은 폴더 안 `BlackFlashCohesionProfile.cs`, `BlackFlashCohesionGeometry.cs`, `BlackFlashCohesionPreview.cs`, `BlackFlashCohesionWindow.cs`, `BlackFlashCohesionValidation.cs`와 각각의 `.meta` (10개)
- 같은 폴더 안 `BlackFlashCohesionMask.shader`, `BlackFlashCohesionComposite.shader`와 각각의 `.meta` (4개)
- 같은 폴더 안 `BlackFlash Cohesion QA.asset` 및 `.meta` (2개)

폴더/meta 쌍과 asset의 script/current/mask/composite GUID 참조가 기존 자산 하나씩에 유일하게 해석됨을 확인했다. 원본 GUID 변경 없음.

## 10. 보호·Git 최종 상태

기존1,718개 파일 SHA-256 변동/누락0, 레퍼런스6개 변동0. G/L4/이전L7/REV1/전투/Gojo/F aura/Scene/Prefab/ProjectSettings/Packages/이전 문서/미커밋 파일이 이 범위에 포함된다. 기존 QA84,854개 누락0, 기존 QA 산출물 메타데이터 변화0. Unity가 자체 갱신한7개 import/shader worker 로그만 크기/시각 변화가 있었다. 기존 로그의 전후 해시 비교를 했다고 주장하지 않는다.

`.slnx` SHA-256 전후 동일:
`738a77e1525b1ae38053bff206c8fd54ccff3500759ae0c9c201512188171b71`.

HEAD/브랜치 유지, staged0. 기존 tracked modified1(`unity/unity.slnx`) 유지, 개별 untracked337개(이번23개 포함). 전체 경로는 `preservation-final.json`과 Git 조회로 확인한다. 새 영상/trace/PNG는 ignored Logs에만 있다. Git add/commit/push/fetch/merge/reset/clean/restore/branch/worktree 작업 없음.

## 11. Q1–Q10 / 미술 판단

|질문|답변|
|---|---|
|Q1 왜 중간이 끊겼나?|확인한 long0은 실제 절단 이동0.410m 외에 DEPTH 두 조각의 서로 다른 Z warp로 절단 전부터0.470m 불일치가 있었다. 둘이 합쳐130ms0.577m. 단독 GPU/endpoint 대조 근거가 있다.|
|Q2 과거 내부 우선 소거 재발인가?|그렇게 확인되지 않았다. 이번 조각 위치 문제가 주원인이다. 원본 마스크20시점 대조에서 단독 내부 구멍 반례를 못 찾았고 G 소거는 손대지 않았다.|
|Q3 연결이 자연스러운가?|기술적 접합과 단독 비교는 개선됐다. 접합부 각진 폭 변화·소거 끝 모양의 자연스러움은 최종 미술 검수 대상이다.|
|Q4 독립 점화가 잘린 조각처럼 보이지 않나?|별도 root/시간표/포즈로 구성했다. 단독 비교에서 새 위치의 획이 보이지만 짧은 전체 사건에서 의미가 충분히 분리되는지는 사용자가 확인해야 한다.|
|Q5 중심이 단순히 더 검어졌나?|별도 core-only 경로·빈공간·두 연결근과 두 독립 점화를 확인했다. 단순 solid mass는 아니다. 실제 크기의 다층 응축 인상이 충분한지는 미확정이다.|
|Q6 원속도 방출감이 있는가?|초기42%→100% 전개가 연속 프레임에서 보인다. 원속도 영상 제공.38ms라 빠르며 타격감의 충분함은 자동 판정하지 않는다.|
|Q7 방향성과3D는 유지됐나?|원본 knots/lane/depthTravel을 재사용하고 시점 변화에 geometry 불변·다각도 표시를 확인했다. 조각별 잘못된 Z차는 의도적으로 제거했다. 정면 원속도 깊이감은 회전 검증과 별개다.|
|Q8 Rim/가림이 정상인가?|최신19검사와 별도120표본 감사에서 정책 위반0. 실제 메시 pair 교차30표본은 남았다. 전 조건·원속도 시각 끼임0이라는 보장은 아니다.|
|Q9 어떤 후보가 가장 가까운가?|우선 DYNAMIC과 CORE-CONNECT의 비교를 권한다. DYNAMIC은 중심→장획 전개가 분리되어 레퍼런스의 포즈 교체 방향을 더 실험한다. 다만 아직 레퍼런스와 같은 압축된 중심/실루엣 교체 품질에 도달했다고 단정하지 않는다.|
|Q10 임시 PASS 검수에 올릴 만한가?|연결/밀도/시간 효과를 분리해 판단할 자료와 QA가 있어 사용자 비교 검수에 올릴 수 있다. L7 임시 PASS·USER VERIFIED는 아직 아니다.|

남은 한계는 일부 X자/정돈된 꺾임 인상, 정면에서 약한 깊이 단서, 중심부가 실제 게임 크기에서 충분히 응축되어 읽히는지, 실제 에너지 교차의 자연스러움, 셰이더 소거 끝의 잘린 단면 인상이다. 강한 화면 반전·카메라·크기 확대로 이 문제를 가리지 않았다. 이번 독립 L7 결과 전달 후 멈춘다. 실제 전투 교체·다음 레이어·Git 저장은 하지 않는다.
