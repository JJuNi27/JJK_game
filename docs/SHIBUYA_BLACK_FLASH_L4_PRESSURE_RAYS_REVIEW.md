# PASS4H L4 — Directional Pressure Rays R&D

2026-11-03 KST · **LOCAL UNCOMMITTED / CODEX VALIDATED(targeted) / USER VERIFIED 대기**.

최신 targeted **단일 `run-002`: 14 PASS / 0 FAIL / 0 SKIP**.
최초13 PASS 뒤 별도 잘림 검사에서 발견한1 FAIL을 보존하고 새 D/DT만 보완했다.
여러 실행을 더해28개 또는 전체 전투 회귀 성공으로 표현하지 않는다.

L2/L3는 사용자 요청의 **임시 PASS**이며 전체 흑섬 최종 승인이 아니다.
이번 추가 질문에 사용자가 **G: V2 D 움직임 + Soft Glow**를 보조 배경으로 지정했다.
MG나 V3 ART를 대신 선택하지 않았다. G의 원본 코드/프로필은 읽기 전용으로 유지했다.
실제 전투 REV1, 다른 레이어 본격 구현, 전투 계산에는 연결하지 않는다.

QA: `unity/Logs/ShibuyaPass4HL4PressureQA/20261103/`.
최종 영상: 위 경로의 `capture-002/videos/`.

## 1. Git / Unity 시작 상태

- `feat/shibuya-combat-mvp`, HEAD `4933b37a1e10380042981384bb92a4d356ce8107`.
- staged0 / tracked 기존 `.slnx` 수정1개 / untracked224개.
- Unity6000.3.20f1 / Pipeline127.0.0.1:7800 ready / Play stopped.
- ShibuyaCombatMVP clean / rootCount7. 기존 Inspector 값·미저장 씬을 저장/폐기하지 않았다.
- AGENTS, handoff/task/locked, SHIBUYA_COMBAT_REBOOT, BLACK_FLASH_VFX,
  VFX_DIRECTION, reference README, UNITY_VALIDATION, L4/L6 러프 및 Spatial Glow 보고서와 실제 소스를 확인했다.

시작 시 기존 파일1,628개 SHA-256, 기존 Logs61,318개 크기·mtime, 원본 레퍼런스6개 SHA-256을 기록했다.
원격 기록과 로컬 미커밋 결과를 혼동하지 않는다. Git fetch도 하지 않았다.

## 2. 기존 러프 L4 분석

기존 `BlackFlashRoughCompositePreview(...,1)`의 L4-only 출력이 BASE다.
기존9 PASS는 별도 러프 구현 당시 단일 결과이며 이번14 PASS에 합산하지 않는다.
러프의 기존 한계는 도로 구도의 기여가 작고 L6의 와이어 인상이 남았다는 것이었다.
이번에는 L6를 표시하거나 수정하지 않는다.

실제 L4는 `SpatialStroke`의33단면×6면 관형 동적 Mesh다. 선1개당200정점/396삼각형,
기본3개·풀5개, 카메라를 향하는 카드가 아니다.
head 성장, tail 후퇴, 바깥 분출, 양끝 taper, 폭·발광 감소와 구간 clip이 이미 있다.

|선|기존 방향(정규화 전)|시작/종료 ms|길이 m / 반두께 m|분출 m|
|---|---|---|---|---:|
|0|(.8,.57,.18)|8 /80|3.15 /.028|.55|
|1|(-.8,-.38,.27)|15 /95|2.55 /.021|.42|
|2|(.45,.2,-.85)|25 /105|1.95 /.018|.32|

3개 모두 anchor가 원점이고 points가 일직선이다.
저장 색은 HDR `(2.4,.035,.012,1)`의 빨강이며 회색 배경에서는 연분홍 가는 광선으로 읽힌다.
따라서 흰 압력 표현과 달랐던 원인을 geometry 부재로 오인하지 않았다.

## 3. 실제 레퍼런스 관찰

`_local_refs/videos/blackflash_refs/`의 두 원속도/두0.25배속 영상과 `흑섬_레이어.png`를 확인했다.
영상 원본·이미지는 Assets로 옮기거나 Git에 추가하지 않았다.
원속도 PTS와 느린 녹화의 PTS를 게임 내부 시간으로 혼동하지 않는다.

- 주팬퍼 원속도 .9~1.63초 재확인: 타격 뒤 흑백 강조와 큰 검붉은 획,
  흰 타원/곡선 및 방향성 흐림이 함께 보인다. 균등한 흰 직선 몇 개만으로 구성되지는 않는다.
  접촉 중심의 흰 광량(L1 후보), 주변의 선·곡선 압력(L4 후보), 작은 검은 점(L5 후보)을 구분한다.
- 로블 원속도1.4~2.13초 재확인: 타격점 주변의 흰 곡선/압력과 가는 선이 전후 공간에 보인다.
  검붉은 본체와 화면 변화가 매우 강하므로 모든 밝은 부분을 L4라고 확정할 수 없다.
- 두 느린 영상의 개요도 다시 디코드했다. 정지·탐색·배속 UI와 실제 타격을 구분한다.
- 과거 레이어 이미지에는 붉은 L4 예시도 있다. 이것을 원속도 영상의 밝은 압력 표현이나
  이번 사용자 요구보다 우선하지 않는다. 이미지를 잘라 런타임 텍스처로 쓰지 않았다.

선이 중심과 가깝게 출현하지만 모든 시작점·길이·방향이 같지는 않으며,
강한 주방향과 곡선·짧은 보조선이 함께 읽힌다. 실제 asset/Shader/Particle 구현은 미확인이다.
L2/L3와 정확히 몇 ms 차이로 생성되는지, 물리적인 원근 변화량은 영상만으로 확정하지 않았다.
재확인 자료는 `reference-read/normal-{phantom,roblox}.png`와 느린 개요 시트에 있다.

## 4. 현재 러프와의 차이 / 재사용 결정

러프는 실제3D·성장·분출·소거가 있어 재사용할 가치가 충분했다.
차이는 원점에 모인3직선, 붉은 팔레트, 약한 역할 대비와 기본105ms 수명이다.
새 geometry 엔진이나 패키지를 만들지 않고 기존 `SpatialStroke`를 그대로 호출한다.
새 Preview/설정/창/보조 합성은 별도 폴더에 둔다.

아직 새 L4도 가는 속도선의 인상이 강하며, 레퍼런스의 넓고 휘감기는 압력 전체를 구현한 것은 아니다.
L1의 흰 덩어리나 다른 레이어를 추가해 이를 감추지 않았다.

## 5. BASE / D / T / DT

|후보|형태·역할|색|시간|
|---|---|---|---|
|BASE|기존3직선 그대로|기존 빨강|기존8~105ms|
|D|5개 역할·다른 anchor/깊이·완만한 굴곡|밝은 중립 압력색|기존 선별 시간|
|T|BASE와 같은3선·경로·폭·밝기·색|기존 빨강|시작×.4 / 수명×.62 / grow×.55|
|DT|D와 같은 공간·형태·색|밝은 중립 압력색|T 시간 배율|

T는 같은 정규화 수명에서 mesh 버텍스 위치가 BASE와 같았다.
DT도 같은 정규화 수명에서 D와 같다. 시간과 기본 형태를 분리했다.

D는 배치뿐 아니라 역할 수3→5와 팔레트도 바뀐다. 이를 순수한 방향 변수 하나의 효과라고 주장하지 않는다.
이를 확인할 `BASE-vs-D-palette-controlled-1x.mp4`를 별도로 제공한다.
여기의 중립색 BASE는 색 통제용이며 원본 BASE라고 표시하지 않는다.

새 D의 최종 설계값:

|역할|anchor m|방향(정규화 전)|길이 m / 반두께 m|분출 m|밝기|
|---|---|---|---|---:|---:|
|주 압력|(.08,.06,-.04)|(1,.18,.22)|2.65 /.026|.15|1.30|
|사선 전방|(.05,-.05,.08)|(.72,-.4,-.56)|2.20 /.020|.40|1.00|
|짧은 반동|(-.15,.04,.10)|(-.7,.45,.55)|1.50 /.013|.55|.60|
|뒤쪽 공간|(.03,.12,-.10)|(.45,.5,.78)|1.80 /.014|.70|.65|
|하단 스침|(-.07,-.08,-.04)|(.36,-.75,.55)|1.20 /.011|.45|.45|

고정 seed401304, 길이 편차5%, 두께 편차7%, 방향 편차3도다.
System.Random을 생성 시에만 사용하며 매 프레임/카메라 회전으로 다시 추첨하지 않는다.
기본 seed에서 실제 길이는2.533/2.307/1.574/1.734/1.252m,
반두께는.02505/.02018/.01298/.01338/.01144m였다.
색은 HDR `(1.65,1.8,1.92,.65)`이며 새 Inspector는 HDR 편집을 지원한다.

곡선 기본값은 작은 편측 굴곡이다. 같은 설정의 직선/완만한 곡선/작은 찢김 경로를
`shape-modes-25ms.png`에서 비교할 수 있다. L2를 흰색으로 바꾼 메시가 아니다.

## 6. 후보별 장단점

- BASE: 정확한 원본 비교가 가능하다. 하지만 압력보다는 붉은 광선에 가깝다.
- D: 긴 주방향과 짧은 깊이·반동이 구별되고 흰 신호가 조금 더 오래 보인다.
  여전히 가는 와이어/스파크로 읽힐 수 있다.
- T: 기존 형상을 더 빨리 스치게 한다. 색·방향 문제는 해결하지 않는다.
- DT: 짧은 충돌 강조에는 적합한 후보지만 너무 짧아 사용자가 놓칠 위험이 있다.
  자동 최종 선택하지 않는다.

현재 캡처 기준 추천 검수 순서는 **D → DT → 색 통제 비교**다.
D가 더 오래 보여 역할을 판단하기 쉽다. 이것은 사용자 미술 승인이나 최종 후보 선정이 아니다.

## 7. 방향성과 속도

타격 로컬 +X를 주 진행 축으로 두고 `SetImpactFrame(point,direction,up)`을 제공한다.
카메라 회전은 월드 경로에 영향을 주지 않는다. 모든 ray를 카메라로 돌리는 Billboard는 없다.

기준 경로 길이로 가중한 평균 방향의 +X 정렬 성분은 BASE 약.709, D 약.907이었다.
이는 배치의 방향 편향 지표이며 실제 압력/힘이나 미술 점수가 아니다.
모든 선의 길이·폭·start가 같지 않고 anchor도 서로 다르다.

|선|BASE/D start/grow/end ms|T/DT start/grow/end ms|
|---|---|---|
|0|8 /16 /80|3.2 /8.8 /47.84|
|1|15 /20 /95|6 /11 /55.60|
|2|25 /14 /105|10 /7.7 /59.60|
|3(D만)|18 /18 /85|7.2 /9.9 /48.74|
|4(D만)|30 /17 /102|12 /9.35 /56.64|

grow는 경로에 대한 head 진행 기간이며 경로 전체 분출과 별도다.
단순 길이÷grow를 실제 tip의 일정 월드 속도라고 혼동하지 않는다.
head/tail·폭/밝기 소거 알고리즘은 기존 것이다.

60Hz 최종 PNG에서 배경 대비2/255 초과 신호의 마지막 표본:
BASE/D83.3ms, T50ms, DT33.3ms.
DT는16.7/33.3ms 두 표본에서 읽혔다. 객체 종료59.6ms와 가시 픽셀 종료는 다르다.
짧고 빠른 차이는 있지만 '공간이 크게 밀려나는 느낌'은 아직 미술적 검수 대상이다.

## 8. 지정된 G와의 보조 비교

사용자가 이번 질문에서 **G: V2 D 움직임 + Soft Glow**를 지정했다.
`BlackFlashSpatialGlowPreview(reference,2)`를 새 QA 인스턴스로 호출한다.
M/MG/V3 ART로 바꾸거나 reference Profile을 수정하지 않는다.
L4 OFF의12/25/55ms 합성은 G 단독과0픽셀 차이다.

G의 가시 union 마스크를 받아 L4가 검정 내부를 칠하지 않게 하고,
붉은 경계의 색 우세가 큰 곳에서는 L4 가산을90%까지 줄인다.
0~1초60표본에서 원래 검정 픽셀 변화는 최대0이었다.
16.7ms에는 L4가603px를 바꿨고, 원래 red-class5,637px 중33px가 그 분류를 벗어났다.
33.3ms에는268px를 바꿨고,7,933px 중10px가 red-class를 벗어났다.
흰 압력선과 겹치면 일부 빨강이 옅어질 수 있다는 뜻이다. 빨강이 전혀 변하지 않는다고 주장하지 않는다.

이 보조 비교는 **검정 실루엣 우선의 보수적 합성**이다.
L4가 실제로 L2보다 앞에 있더라도 검정 위에는 그리지 않는다.
완전한 L2/L4 깊이 정렬·최종 전투 합성이라고 표현하지 않는다.
독립 L4와 stage의 가림은 실제ZTest이며, 이 미술 우선 합성과 구분한다.

## 9. 카메라별 공간감

ray는 실제 관형 Mesh이며 방향·굴곡·폭을 월드 공간에 가진다.
초기 Peak24시점과 최종25ms 고정120프레임360도에서 신호가 소실되지 않았다.
최소 신호599px, orbit 경계 잘림0프레임이었다.
인접3도 표본의 신호 면적 최대 변화는 약8.40%다. 이를 무깜빡임 증명으로 쓰지 않는다.
가느다란 선이 시선과 평행할 때 짧아지고 저해상도에서 subpixel alias가 남을 수 있다.

고정 시각의 회전과 애니메이션 중 회전 영상을 별도로 제공한다.
`DT-animated-orbit-1x.mp4`는2초360도 동안0.5초마다 원속도 이벤트를 반복한다.
카메라와 age가 함께 바뀌는 영상만으로 깊이를 판정하지 않는다.

## 10. 캐릭터 / 타격점 가독성

독립 Preview Scene의 도로·건물·횡단보도·블록 대리물을 재사용했다.
실제 Scene/Prefab/Health/Fighter/Collider/입력/AI를 만들거나 수정하지 않았다.
앞쪽 불투명 벽 안에서는 ON/OFF 차이0px, 뒤쪽 벽에서는1,162px로 압력선이 보였다.
도로·캐릭터 대리물도 깊이 차단을 하지만 모든 실제 캐릭터 경계 조건을 검증한 것은 아니다.

현재는 얇고 짧아서 화면을 덮는 흰 중심 덩어리가 생기지 않았다.
하지만 단독 stage에서 작은 흰 스파크/광선처럼 보일 가능성이 남고,
G와 함께 봤을 때 기여가 미세할 수 있다. 강한 최종 타격감을 달성했다고 하지 않는다.

카메라 조건:
- L4 단독 네 후보: 기존 러프8m/FOV40, 기본 pitch18.435도.
- G 보조 비교 양쪽: 기존 G11.5m/FOV40. L4 카메라를 실제 reference 카메라에 맞춘다.
- 도로 대리물:6.5m/FOV60/pitch16도.

각 비교 쌍은 동일 조건이지만 L4 단독과 G 배경 비교를 같은 거리라고 표현하지 않는다.
전투 OrbitCamera의 실제 자유회전·락온·충돌 처리를 변경하지 않았다.

## 11. 원속도 영상

`capture-002/videos/`의25개 MP4를 ffprobe와 디코드 표본으로 확인했다.
주요 파일:

- `BASE-D-T-DT-1x.mp4`, `BASE-D-T-DT-four-loops.mp4`.
- `BASE-vs-D-1x.mp4`, `BASE-vs-T-1x.mp4`, `BASE-vs-DT-1x.mp4`.
- `DT-four-loops.mp4`, `DT-0.5x.mp4`.
- `DT-peak-360.mp4`, `DT-animated-orbit-1x.mp4`.
- `DT-context-L4-only-1x.mp4`.
- `G-only-vs-G-plus-DT-1x.mp4`, 같은 비교의 `four-loops`.
- `G-plus-BASE-vs-DT-context-1x.mp4`.
- `BASE-vs-D-palette-controlled-1x.mp4`.

기타 단독 영상과 파일 목록은 `videos-manifest.json`에 있다.
원속도는 age를1/60초씩 진행시킨 오프라인 GPU 출력이다.
1회1초60프레임 /4회4초240프레임 /0.5배속2초120프레임.
고정Peak360도2초120프레임이다. 실제 Play Mode60fps/GPU 성능·오디오 포함 영상은 아니다.
프레임 분석과 사람의 실시간 연속 지각 검수는 구분한다.

## 12. 시간순 이미지

`capture-002/comparisons/all-times.png`:
3/8/12/25/40/55/90/130/180/240/300ms의 BASE/D/T/DT를 비교한다.
처음부터 완성형으로 보이는 한 장을 확대·축소하는 방식이 아니라 실제 grow/tail/소거를 샘플했다.
130ms 이후의 빈 L4 프레임은 정상 종료이며 실패가 아니다.

`all-25ms.png`, 후보별 `*-five-views.png`, `shape-modes-25ms.png`,
실제 MP4의 종횡비를 유지한 `decoded-*.png`도 있다.
배경이 밝다는 이유로 그것을 흰 압력선으로 세지 않고 **ON−OFF 배경 차이**로 픽셀을 측정했다.

## 13. 성능 / 리소스

직접 제작한 L4 풀은5 Mesh /5 Renderer /1,000정점 /1,980삼각형이다.
BASE/T는 최대3 Renderer, D/DT는 최대5 Renderer가 활성화된다.
L4 재질은1개 공유하며 원본 공간 획 Shader를 재사용한다. ParticleSystem/Billboard는 없다.
별도 matte 재질1·보조 비교 compositor재질1과 평상시 비활성 검증 벽이 있다.

L4 단독은1 scene 렌더이며 직접 소유한 합성RT가 없다(PreviewUtility 내부 버퍼 제외).
G 보조 비교는 공개 QA API로 color와 mask를 별도 요청한다:
- G의 scene 렌더4회 + L4 scene 렌더1회 =5회.
- G 자체 fullscreen5회 + 복사3회 + 새 합성1회 = fullscreen9회.
- 새 adapter의 ARGBHalf RT4개는480px에서약7.03MiB.
- 기존 G의 직접 소유RT6개 약10.55MiB까지 합하면약17.58MiB.

URP 내부 depth/SSAO, PreviewUtility 버퍼, ReadPixels 임시RT는 제외한 구조상의 수치다.
실제 GPU 시간·Draw Call·대전 FPS는 측정하지 않았다.
활성 L4 ray당1 Mesh 제출이 기본 구조이지만 URP 내부 제출까지 계측한 수치로 혼동하지 않는다.
보조 합성은 보존 우선 QA adapter라 비용이 높다. 최종 전투용 최적화 완료가 아니다.
도로 helper는 내부에 비활성 구형 L2/L6 QA 객체도 소유한다. 렌더하거나 새로 제작한 다른 레이어가 아니며,
최종 통합 시 stage 전용 경로로 정리할 여지가 있다. 이번에는 기존 helper를 수정하지 않았다.

240/480 resize 예열 뒤3회 재생·정리에서 Mesh/Material/Renderer/RT 수가 동일했다.
SpatialStroke Mesh와 재질은 초기화 시 만들어 재사용한다. 기존 CPU 배열/geometry 갱신이 있으므로 GC0을 주장하지 않는다.
소유한 Pressure RT가 해제되고 RenderTexture.active, 원본 Profile, scene clean/rootCount, Time.timeScale1도 유지됐다.

## 14. QA 메뉴 / Inspector

**JJK Game → 시부야 PASS4H → 흑섬 L4 Pressure Rays R&D**.
Play Mode 없이 BASE/D/T/DT, L4 단독, G 참고 배경, 도로 대리물,
원속도/.5x/반복/시간 슬라이더/고정 시각/5시점/Peak360도/재생 중 회전,
L4 ON/OFF, 색 통제 비교, 자원 정리·다시 읽기를 제공한다.
자원 정리 후 자동으로 재생성하지 않고 재생/다시 읽기로 재개한다.

새 Data Asset의 한글 CustomEditor/SerializedProperty/Drawer에서 다음을 조절한다:
seed, 개수, HDR색·투명도, 길이·두께·방향 편차, T 시작/수명/grow 배율,
직선/곡선/작은 찢김 모드, 획별 역할·anchor·방향·길이·반두께·밝기·분출·굴곡,
읽기 전용 참고 Profile/후보와 검붉은 외곽 우선 강도.
Undo/객체 선택/배열 foldout/Vector/Color 편집을 유지한다.
기존 Combat Profile이나 러프 원본을 새 기본값으로 초기화하지 않는다.

## 15. 검사 결과 / 최초 실패

|실행|결과|의미|
|---|---|---|
|run-001|단일13 PASS /0 FAIL /0 SKIP|초기 설정의 Peak 등 기술 검사|
|bounds-001|0 PASS /1 FAIL /0 SKIP|수명×회전 추가 검사에서 잘림 발견|
|run-002|**단일14 PASS /0 FAIL /0 SKIP**|새 설정 보완 뒤 기존13개+잘림 검사|

첫13개는 렌더·참조·BASE동등·정규화형태·방향·seed·타격좌표계·수명·Peak가시성·
가림·G동등·검정보존·형태변형·자원검사다. Peak에서 보인다고 활성 수명 전체가 안전한 것은 아니었다.
이를 숨기지 않고 추가한 Bounds는16yaw×8age×2후보=256표본을 검사했다.
초기에는64표본에서 경계130px가 검출됐다. 검사 기준은 유지했다.

새 D/DT 역할0의 명목 길이3.2→2.65m, 분출.95→.15m,
역할1의 길이2.45→2.20m, 분출.8→.4m만 줄였다. BASE/T/G와 폭·색·시간 규칙은 변경하지 않았다.
최종 같은256표본은 잘림0이었다. 최종 전체60Hz 영상과 Peak120회전 프레임도 잘림0이다.

`bounds-001/results.json/xml`, `clip-initial-profile.json`, `phase-001/`, `capture-001/`을 보존했다.
최종은 `run-002/`, `capture-002/`, `profile-after-bounds.json`, `runtime-0~3.json`이다.
초기 `profile-final.json`은 이름과 달리 capture-001 당시 스냅샷이며 최신 기본값으로 혼동하지 않는다.
기록을 덮거나 실패 기대값을 완화하지 않았다.

JSON은 직접 Editor GPU/assertion QA의 원본이고 XML은 그것을 옮긴 JUnit 형식 사본이다.
Unity TestRunner의 전체 전투 회귀를 실행했다고 하지 않는다.
마지막 변경은 HDR Color Inspector attribute 보완뿐이며 렌더 로직 변경 없이 컴파일을 확인했다.

최종 컴파일/Shader 정상, Console 실제 오류0·기존 F0/F1 컴파일 경고3.
도구 버퍼의 누적WARN34와 현재 Console3은 구분한다. Console/실패 기록을 지우지 않았다.
기존 PASS4A18건이나 다른 R&D 실패를 이번 결과로 해결 처리하지 않는다.

## 16. 보호 자산 / 새 파일

기존1,628파일과 원본 레퍼런스6개의 SHA-256 동일.
기존 Logs61,318개에서 삭제0, 자동 shadercompiler 로그3개만 갱신됐다.
QA는 크기·mtime 비교이며 QA 원본 전체 해시 확인으로 확대하지 않는다.
기존 실제 REV1, Paired/Union/Soft Glow, V2/V3 전 후보, 모든 이전 L4/L6 및 실패,
Gojo/VFX/Domain/전투·확률·피해·HUD, Scene/Prefab/Packages/ProjectSettings/잠금 문서를 보존했다.

새15파일:
- `unity/Assets/Shibuya/Editor/BlackFlashPressureRays.meta`.
- 해당 폴더 `BlackFlashPressureProfile.cs`, `BlackFlashPressurePreview.cs`,
  `BlackFlashPressureWindow.cs`, `BlackFlashPressureValidation.cs` 및4개 `.meta`.
- 해당 폴더 `BlackFlashPressureComposite.shader`와 `.meta`.
- 해당 폴더 `BlackFlash Pressure Rays QA.asset`와 `.meta`.
- `tools/blackflash_pressure_evidence.py`와 이 보고서.

기존 L4 sampler/Shader나 G 소스 파일을 수정하지 않았다.
Play Mode/포커스 강제 전환/AutoTick·PlayUnfocused·프레임률·Time.timeScale 변경/패키지 설치는 없다.
소유 Preview 객체만 정리하고 사용자의 기존 창/리소스를 전역 삭제하지 않았다.

## 17. 최종 Git 상태

동일 branch/HEAD 유지. staged0 / tracked 수정은 기존 `.slnx`1개뿐.
신규15개를 포함한 untracked239개를 보존한다.
`.slnx` SHA-256 전후 동일:
`738a77e1525b1ae38053bff206c8fd54ccff3500759ae0c9c201512188171b71`.
새 meta/GUID 참조 누락·중복 없음, `git diff --check` 정상. 상세는 `audit-final.json`.
staging/commit/push/fetch/merge/reset/clean/restore/checkout/branch/worktree 생성 없음.

## 18. 사용자 임시 PASS 검수 / Q1~Q6

먼저 D/DT를 L4 단독 원속도로 비교하고 색 통제 비교를 본다.
그다음 G 참고 배경과 L4 ON/OFF를 비교한다. 정지 Peak나0.5배속만으로 승인하지 않는다.
처음에는 D의 더 긴 가시 구간이 압력을 전달하는지, DT는 너무 짧지 않은지 확인하는 것을 권한다.

|질문|확인된 사실|관찰 / 미확정|
|---|---|---|
|Q1 타격 방향을 더 잘 전달하는가?|경로의 길이가중 +X 정렬이.709→.907, 역할·anchor·전후 깊이 차이|주방향은 더 구분된다. 실제 플레이 지각은 사용자 검수 필요|
|Q2 공간이 밀려나는가?|3D 경로·head 성장·tail 후퇴·분출과 가림이 존재, 균등 방사 배치 아님|가는 속도선 인상은 남는다. 넓은 압력파/공간 변형을 달성했다고 하지 않음|
|Q3 원속도에서 읽히는가?|D는60Hz5표본, DT는2표본에서 신호 검출|D가 판단하기 쉽다. DT는 놓칠 수 있고 실제 저프레임 가독성은 미검증|
|Q4 L2/L3를 보조하는가?|G OFF동등0px, 원래 검정 변경0, 일부 빨강만 흰 선과 겹침|짧은 속도 단서는 추가되지만 최종 타격감 개선은 미확정|
|Q5 가장 유망한 후보?|D와 DT의 방향/형태는 같고 시간만 다름|현재는 D부터 검수 권장. DT 자동 채택하지 않음|
|Q6 임시 PASS 검수에 올릴 만한가?|독립 QA·원속도·다각도·실패 보존·보호 확인 완료|비교 검수에는 올릴 수 있다. 미술 합격은 사용자가 결정하며 아직 선언하지 않음|

현재 레이어 상태는 사용자 기획에 따라 L0/L1/L5 미완성, L2/L3(G) 사용자 임시 PASS,
L4 기술 검증/사용자 검수 대기, L6 러프/미승인이다. 전체 흑섬 최종 PASS가 아니다.
이번에는 실제 전투 교체나 다른 레이어 구현 없이 멈춘다.
