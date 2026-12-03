# PASS 4H — L2/L3 Fractured Rupture Polish

2026-11-02 · **LOCAL UNCOMMITTED / CODEX VALIDATED (targeted 기술 범위)**
· **PENDING USER VISUAL REVIEW**. 실제 전투 REV1 유지. 미술적 최종 합격 아님.

## 1. Git / Unity 시작 상태

- `feat/shibuya-combat-mvp`, HEAD `4933b37a1e10380042981384bb92a4d356ce8107`.
- 기존 tracked 수정 `unity/unity.slnx` 1개 / untracked105개 / staged0.
- Unity6000.3.20f1 / 기존 Pipeline127.0.0.1:7800, Play stopped.
  `ShibuyaCombatMVP` clean / rootCount7을 확인한 뒤 작업했다.
- AGENTS, CURRENT_HANDOFF, CURRENT_TASK, USER_VERIFIED_SETTINGS, 통합 handoff,
  BLACK_FLASH_VFX, VFX_DIRECTION, Directional Multi-Burst/L4L6/Coupled 보고서와
  실제 로컬 모델·프로필·Shader·QA 코드를 확인했다.
- 새 QA의 `baseline.json`에 기존1,514개 파일 SHA-256,
  `old-qa.json`에 이전 QA19,965개 size/mtime를 기록했다.
- Computer Use, 새 Editor 실행, Play 전환, 강제 포커스 전환, Git 동기화는 하지 않았다.

## 2. 기존 시제품의 문제 / 참고한 자료

이전 Coupled D는 긴 Catmull-Rom S자 중심선, 매끈한 타원 단면과 롤 변화가 결합되어
폭발보다는 접힌 천·리본으로 읽혔다. 전체 authored 경계와 view rim이 함께 빛나
검정 질량에 붉은 외곽선을 씌운 느낌도 강했다. 시간만 바꾸거나 noise만 추가하는
방향으로 해결하지 않았다.

이전 `capture-002`의 A/B/C/D peak, D 원속도 디코드 시트, 360도 디코드 시트와
`_local_refs/videos/blackflash_refs/흑섬_레이어.png`를 실제로 보았다.
원본 로블·주팬퍼 원속도 및0.25배속 영상은 이전에 디코드한 접촉시트·분석 기록을
재사용했다. 원본을 이번에 새로 연속 재생했다고 하지 않는다. 원작의 내부 제작 기술은 미확인이다.

한편 '중심이 비어 있다'는 인상을 모든 각도의 실제 구멍으로 단정하지 않았다.
55ms 정면에서 이전 검정의 중앙60×60px는 이미99.64% 검정이었다.
루프형 표면과 강조된 붉은 경계가 주는 인상, 실제 검정 면적을 구분해야 한다.

## 3. Anti-Ribbon 조형 변경

새 모델을 별도 Blender Python으로 제작했다. 이전 모델을 덮거나 Shape Key를 이식하지 않았다.

|계층|수|역할|
|---|---:|---|
|Core Mass|3|접촉 중심에 겹치는 짧고 넓은 질량, 앞뒤 깊이 확보|
|Primary Rupture|3|짧고 굵은 주방향 파열, 큰 폭 차이와 꺾임|
|Secondary Fractures|4|가늘고 긴 획, 급격한 폭 감소·부분 단절|
|Separated Ruptures|4|본체에서 떨어진 작은 검정 파열, 각기 다른 이탈 방향|

중심선은 긴 S자 보간 대신 authored 선형 구간과 불균등한 폭/두께를 사용했다.
단면 롤을 줄이고 서로 다른 위치의 비주기적 패임을 넣었다. 구체·가시공·균등 X자
가지 그래프·기존33개 연결 획을 사용하지 않았다. 전체 크기를 키워 해결하지 않았다.

Blender5.2.1 LTS / 새 Basis·Peak·Tear / 14개 닫힌 volume이다.
각494정점·984삼각형, 원본 총6,916정점·13,776삼각형, nonmanifold0.
Unity import 후 UV 등의 분할을 포함해8,066정점이다.
이전 Coupled의3,251정점보다 비용이 증가했다.

재현: `tools/blackflash_fractured_rupture.py`를 Blender background에서 실행하고
`-- --qa <새 경로>`를 지정한다. 새 `.blend`와 FBX를 출력한다.
Blender의 기본 thumbnail 저장 권한 경고는 있었으나 blend/FBX export는 완료됐다.
외부 Blender 설정은 변경하지 않았다.

## 4. Anti-Outline L3 변경

L2와 같은 실제 baked Mesh·Transform·clip 함수를 공유하는 구조는 유지했다.
대신 발광 영역을 선택하는 별도 UV 마스크를 넣었다. rim은 기본0이다.

- 선택 외곽 점유 설정 **.34**, Inspector 허용범위 **.05~.65**.100% 점유는 허용하지 않는다.
- 경계와 실제 패임 일부에서 점화, 내부 균열에서 별도 발광.
- 경계 폭 **.055**, 불규칙성 **.75**, 점유 변동 **.8**.
- 밝기 **1.4**, HDR 색 **(3.5,.006,.020)**. 색을 약하게 만드는 대신 점유를 줄였다.
- 균열 발광 **1.6**, 붉은 소거 속도 **1.1**로 부분적인 조기 끊김을 준다.
- 실제 가는 획의 변형 정점에 붙는 방전2개 + 분리 조각 가까이의 미세 방전2개.
  부착 방전은 표면 정점이 뿌리이고, 미세 방전에는 명시적인 짧은 이탈 이동이 있다.
  두 종류 모두 기본 end320ms+최대35ms의 유한 후행을 갖는다.

정면55ms의 화면상 검정 경계 중 빨강이 검출된 비율은 이전 **78.74% → 새33.29%**다.
검정 경계2px와 인접 빨강1px, 고정 색 임계치로 측정한 값이다.
Profile의.34가 모든 시점에서 정확히34%를 보장한다는 뜻은 아니다.
같은 표본에서 부착 빨강이 검정 cut surface 밖에 남은 픽셀은0이었다.
독립 미세 방전과 잔광은 이 부착 표면 검사에서 분리했다.

## 5. 침식 / 컷아웃

L2 자체의 새 조형 외에 초기 패임·희소 내부 구멍·찢김 seam·외곽 소거를 적용했다.
중심의 구멍 발생률은 외곽보다 낮춰 질량을 남긴다. 소거와 새 구멍의 경계는
L3도 같은 함수에서 계산하므로 제거된 검정 표면에 붉은 테두리만 남기지 않는다.
L3는 그 살아 있는 경계 중 일부만 발광하고 자체 fade가 먼저 진행될 수 있다.

55ms 검정에서 컷아웃ON/OFF는 **1,405px** 차이였다. 컷아웃을 끈 새 조형과
이전 검정 조형 사이에도 **12,287px** 차이가 있었다.
즉 동일 리본에 noise만 얹은 결과가 아니다. `run-002/controls/`에 대조 이미지를 남겼다.
다만 고주파 패임은 낮은 해상도·움직임에서 픽셀 잡음처럼 보일 수 있다.

## 6. 애니메이션 변화 / 유지한 소거

- 기준 peak **30ms**, 파열별 출현 지연 **0~19.5ms** 및 서로 다른 분출 기간.
- 찢김 시작 **40ms**. 기존의 부드러운 장거리 물결·큰 롤 대신 짧은 구간별 움직임을 사용한다.
- 조각은 개별 방향으로 실제 이동한다. 예: 분리 조각50→150ms **.6680m**.
- 정점 RMS:12→55ms **.0512m**,55→130ms **.0930m**,
  90ms 미세 움직임ON/OFF **.0294m**. 실제 정점 운동이 있지만 이전보다 RMS는 작다.
  더 격렬한 폭발감이 수치로 입증됐다고 표현하지 않는다.
- 외곽 시작 **75ms** /소거 기간 **160ms** /중심 지연 **105ms** /
  중심 붕괴 기간 **75ms** /전체 수명 **320ms** 유지.
- 긴 획의 폭 축소·끝 후퇴·구간 끊김, 중심 후행은 유지했다.
  정면 검정55ms **14,681px** →180ms **8,444px** →300ms **0px**.

첫 표본0ms에서 검정136px/부착 빨강6px가 같이 검출됐다.
0/1/2/4/8/12ms, 정면/45도/측면/후면/상단5시점에서 첫 가시 표본이 일치했다.
초기6px 발광을 충분히 강한 첫 인상으로 느끼는지는 별도 사용자 검수 대상이다.

## 7. QA 메뉴 / 사용법 / Inspector

**Edit Mode → JJK Game → 시부야 PASS4H → 흑섬 L2-L3 Fractured Rupture Polish QA**

1. A/B/C/D와 검정·선택 경계·별도 방전·합성을 선택한다.
2. 원속도/0.5배속, 반복, 일시정지, 시간 슬라이더를 사용한다.
3. 정면/45도/측면/후면/상단 버튼, 드래그 회전 또는 **360도 자동 회전**을 사용한다.
4. 회색 배경과 도로·캐릭터 대리물 구도를 전환한다.
5. 설정 선택 → 한국어 Inspector 편집 → **프로필 변경 다시 읽기**로 반영한다.
6. 창을 닫으면 임시 자원을 해제한다. 실제 피해·Play Mode·기존 씬 저장은 필요 없다.

새 Profile은 중심 크기, 주요 파열/분리 조각 개수, 길이·폭 대비, 내부 빈 공간,
말단 찢김, 기존 타이밍/소거·방향, 선택 점유율, 균열 밝기, 방전 종류별 개수,
폭·밝기·변동·소거를 제공한다. SerializedProperty 편집·Undo를 사용한다.
실제 마우스로 창/Inspector를 조작한 검수는 사용자가 수행해야 한다.

## 8. A/B/C/D 비교 / 원본 보존

|후보|구성|
|---|---|
|A|기존 EM 검정|
|B|기존 EM + 이전 Coupled의 L3|
|C|새 Anti-Ribbon 검정|
|D|새 검정 + 선택적 L3 + 제한된 미세 방전|

A/B는 기존 Coupled Preview를 읽기 전용으로 사용한다. 같은 시각의 전체 합성과
검정 단독 출력이 원본과 픽셀 차이0이다. 기존 B의 전체 outline 성향은 비교용으로
의도적으로 남는다. 새 Shader로 B를 덮어쓰지 않았다.
이전 Coupled D와 새 D의 추가 비교 영상도 제공한다.
선택사항 E(L4/L6 결합)는 이번에 구현하지 않았다.

## 9. 원속도 평가 / 영상

최종 경로: `unity/Logs/ShibuyaPass4HFracturedQA/20261102/capture-001/`.
**Unity GPU Preview를 설계 age로 오프라인 샘플링**했다. 영상은60fps지만
실제 게임플레이 녹화·Editor 지속60fps 측정·사람과 같은 연속 시청 완료를 뜻하지 않는다.

`videos/` 주요 파일:

- `A-B-C-D-1x-four-loops.mp4`:960×960,4초,240프레임.
- `previous-D-vs-fractured-D-1x-four-loops.mp4`:960×480,4초,240프레임.
- `A-1x.mp4`~`D-1x.mp4`:각480×480,1초,60프레임.
- `D-attached-red-1x.mp4`, `D-discharge-1x.mp4`:레이어 단독.
- `D-0.5x.mp4`:2초,120프레임.
- `D-peak-360.mp4`, `old-coupled-D-360.mp4`:55ms 고정 포즈,2초,120프레임.
- `D-proxy-context-1x.mp4`:도로 대리물 구도,1초,60프레임.

원본 PNG, `videos-manifest.json`, `pixel-time-metrics.json`을 보존했다.
완성 MP4도 다시 디코드해 `decoded-D-1x.png`, `decoded-D-orbit.png`로 확인했다.
지정12/25/55/90/130/180/240/300ms와 이전 D 대조 이미지는
`comparisons/previous-vs-fractured-time-sequences.png`, `all-time-sequences.png`에 있다.

시간순 영상 표본에서는 짧게 등장한 중심 주위의 조각·획이 이탈하고,
부드럽게 말리는 띠보다 끊기고 깨지는 윤곽으로 변한다.
그러나 peak 이후의 중심 모양이 비교적 안정되어 '격렬한 파열'보다
'검정 덩어리의 소거'로 보일 여지는 남는다. 원속도 감각은 사용자 판단이다.

## 10. 360도 평가 / 중심 면적

카드처럼 측면에서 사라지는 현상은 지정5시점에서 없었다.
긴 접힌 면은 줄었고, 깊이가 다른 중심·짧은 파열·분리 조각이 보인다.
다만 특정 측면에서는 중심이 각진 고체 덩어리처럼 보일 수 있다.

같은55ms/카메라의 중앙100×100px 검정 비율:

|시점|이전 Coupled 검정|새 검정|
|---|---:|---:|
|정면|82.33%|84.21%|
|45도|75.70%|78.30%|
|측면|62.47%|71.10%|
|후면|92.47%|79.05%|
|상단|65.91%|65.44%|

중심을 별도 질량으로 설계했지만 투영 면적의 개선은 소폭이며 전 방향 개선은 아니다.
전체 정면 검정 면적은 이전18,509px보다 새14,681px가 작다.
**'중심 질량을 모든 각도에서 크게 강화했다'고 보고하지 않는다.**
근거 `center-occupancy.json`, `central-five-views.json`.

## 11. 도로·캐릭터 구도 평가

기존 Rough QA의 도로·캐릭터 대리물만 읽기 전용으로 재사용했다.
실제 Health/Fighter/Collider/입력/카메라 제어는 붙이지 않았다.
파열이 두 대리물의 접촉 근처에 보이지만 실제 전투 판정에서의 부착 정확도를
증명한 것은 아니다. 검정 중심이 캐릭터 상체 일부를 가릴 수 있다.
실제 전장 조명·F 아우라·HUD·다중 흑섬·카메라 움직임과의 합성은 미검증이다.

## 12. 기존보다 나아진 점

- 긴 S자 띠와 연속 롤을 줄이고 짧은 질량/파열/분리를 분리했다.
- 조형과 shader 양쪽에서 윤곽이 깨진다. 동일 리본의 noise 변형에 머물지 않았다.
- 빨강의 화면 경계 점유가 줄고, 검정 질량이 주인공으로 남는다.
- L2/L3 동기화·실제 변형 추종·외곽 우선 소거를 유지했다.
- A/B와 이전 D까지 손상 없이 직접 비교할 수 있다.

이 항목은 관찰·기술 변화 설명이며 USER VERIFIED 승격이 아니다.

## 13. 남은 문제 / 권장 판단

1. 중심이 일부 각도에서 둥근 혹이나 각진 검정 조각으로 보일 수 있다.
2. 가는 말단의 픽셀 침식이 깨진 에너지보다 지저분한 점선으로 보일 위험이 있다.
3. 붉은 외곽은 줄었으나 내부 선 일부는 여전히 단순한 wire처럼 보일 수 있다.
4. 측면·후면에서 짧은 판/뾰족한 조각 인상이 완전히 없어졌다고 하지 않는다.
5. 원속도에서 중심 운동이 충분히 역동적인지는 미확정이다.
6. 새로운14개 volume으로 CPU BakeMesh·정점/법선 갱신·렌더 비용이 늘었다.

추천은 **L4/L5/L6로 바로 가려는 대신, 이번 L2/L3 단독 자료를 먼저 사용자에게 검수받는 것**이다.
리본과 전체 outline은 줄었지만 중심 질량의 단단함·말단 잡음이 거슬린다면
다음 합성 전에 L2/L3 조형을 한 번 더 다듬는 편이 낫다. 이번에는 추가 수정하지 않는다.

## 14. 기술 검증 / 실패·수정 이력

최종 `run-002/results.json`: **단일 실행16 PASS /0 FAIL /0 SKIP**.
첫 `run-001`은 기존 결합 QA를 새 메시/역할에 맞춘11개 검사11 PASS다.
이 둘을27개 고유 성공으로 합산하지 않는다. 원본 기록은 모두 남아 있다.

검증 범위: FBX/새 Shape Key/마스크/Shader, 한글 편집용 직렬화 속성,
유한 범위 검증, 기존 EM·A/B의 픽셀 동일, 실제 정점 운동·조각 분리,
첫 검정/빨강 동시 가시성, 동일 변형/clip, 외곽→중심 소거, 폭/밝기/균열 효과,
표면 부착 방전,5시점, 선택 점유율·cut surface 포함, 실제 컷아웃/새 조형,
파열 개수 조절, 초기화·반복·native 정리다.

- 3회 생성/샘플/종료 뒤 비영속 Mesh **1→1**, Material **128→128**,
  Renderer **75→75**, `Fractured owned` 자원 **0→0**.
- 매 프레임 GameObject/Mesh/Material을 새로 만들지 않지만 정점 배열·BakeMesh·
  법선 갱신의 CPU/GC 비용은 남는다. 보조 도로 Preview의 소유 자원도 있다.
- GPU/overdraw/실기기·장시간 스트레스 검사는 미실행이다.
- 마지막 capture 추가 후 재컴파일 완료. 렌더 알고리즘은16 PASS 실행과 동일하다.
- 현재 실제 Console 오류0 /기존 경고3, compile failed=false, 새 Shader 오류 없음.
  Pipeline 누적 도구/QA 오류 약1,928건과 경고 이력은 현재 신규 오류와 구분한다.
  Console을 지우지 않았다. 관련 JSON을 새 QA에 저장했다.
- 보조 소스 작성 중 Python 기본cp949로 Shader를 읽어 UnicodeDecodeError1회가 있었다.
  기존 파일은 변경되지 않았고 새 소스만 UTF-8로 마무리했다. 한글 레이블43개와
  속성43개를 대조한 뒤 컴파일했다. 이 도구 작성 오류를 Unity 런타임 FAIL로 세지 않는다.
- 전체 전투 회귀는 독립 Edit Mode 변경이라 재실행하지 않았다.
  과거 PASS4A 실패18건을 해결 처리하지 않는다.

## 15. 기존 자산 보호 / 생성 파일

새 파일은 **23개**(.meta 포함), 기존 파일 수정0개다.

- `tools/blackflash_fractured_rupture.py`
- `tools/BlackFlashFracturedRupture.blend`
- `tools/blackflash_fractured_evidence.py`
- `unity/Assets/Shibuya/Editor/BlackFlashFractured3D.meta`
- 아래9개와 각 `.meta` (모두 위 `BlackFlashFractured3D/`):
  `BlackFlashFracturedRupture.fbx`, `BlackFlashFracturedProfile.cs`,
  `BlackFlashFracturedPreview.cs`, `BlackFlashFracturedWindow.cs`,
  `BlackFlashFracturedValidation.cs`, `BlackFlashFracturedSurface.hlsl`,
  `BlackFlashFracturedBlack.shader`, `BlackFlashFracturedRed.shader`,
  `BlackFlashFractured QA.asset`.
- 본 보고서 `docs/SHIBUYA_BLACK_FLASH_FRACTURED_RUPTURE_REVIEW.md`.

최종 보호 검사의 파일별 결과는 새 QA의 `audit-final.json`을 확인한다.
REV1/2D 원화/기존 Burst·Polish·Coupled·L4L6/Gojo/잠금값/전투/Scene/Prefab/
Packages/ProjectSettings/기존 문서/QA/레퍼런스는 변경하지 않는다.
`.slnx`의 보존 기준 SHA-256:
`738a77e1525b1ae38053bff206c8fd54ccff3500759ae0c9c201512188171b71`.

## 16. 최종 Git / Editor 상태

브랜치/HEAD 유지. staged0, tracked 수정은 기존 `.slnx`1개뿐이다.
기존 untracked105개 +이번 신규23개 =128개. QA 원본은 ignore 경로에 로컬 보존한다.
staging/commit/push/fetch/merge/reset/clean/restore/branch/worktree 작업은 하지 않았다.
Play stopped /씬 clean/root7. AutoTick·프레임률·Play Unfocused를 바꾸지 않았다.

## 17. USER VERIFIED 필요 항목 / 질문 답변

먼저 `previous-D-vs-fractured-D-1x-four-loops.mp4`로 이전과 새 후보를 비교하고
A/B/C/D 원속도, D360도, 도로 구도 순으로 본다. 정지 프레임의 디테일보다
원속도의 검정 질량·파열·선택 방전이 하나의 사건으로 읽히는지 판단해야 한다.

|질문|현재 판단|
|---|---|
|Q1 리본/촉수 인상이 줄었는가?|시간순·다각도 표본에서 긴 접힌 띠는 줄었다. 일부 가는 획의 유기적 인상은 남는다.|
|Q2 중심 먹물 질량이 강화됐는가?|구조상 별도 중심3개를 뒀다. 정면 중앙 점유는 소폭 개선, 후면은 감소하여 전 방향 강화는 아니다.|
|Q3 말단이 날카롭고 부서진 에너지인가?|급격한 폭 변화·단절·이탈이 있다. 픽셀 잡음/파편 인상 여부는 검수 필요.|
|Q4 선택적 방전인가?|기술적 점유와 실제 영상에서 전체 outline이 줄었다. 정면 경계78.74%→33.29%.|
|Q5 하나의 검붉은 폭발인가?|동시 등장·변형 추종은 확인. 원속도 미술적 합격은 보류.|
|Q6 좋은 소멸 감각이 유지됐는가?|외곽 우선·긴 획 축소/후퇴/끊김·중심 후행 규칙 유지. 새 조형의 느낌은 사용자 재검수.|
|Q7 360도에서 판/리본/outline을 벗어났는가?|전면적인 리본/outline은 줄고 깊이는 유지. 일부 측면의 덩어리/조각 인상은 남는다.|

**리본성:** 줄었다는 관찰이 있으나 최종 승인 아님.
**아웃라인성:** 선택 마스크와 rim 기본OFF로 감소했다.
**중심 질량:** 구조상 보강, 화면상 개선은 제한적·각도 의존적이다.
**분리 스파크:** 개별 이동·소거가 생겼다. 먼지/조각처럼 보이는지 검수 필요.
**다음 합성 가능 여부:** 기술 연결은 가능하지만 이번에는 합성 진행을 보류한다.
**추가 조형 필요 여부:** 중심의 고체감·말단 잡음이 거슬리면 L2/L3를 먼저 더 다듬는 것을 권장한다.

이 단계에서 멈춘다. 실제 전투 REV1 교체·후속 PASS·자동 최종안 선정은 하지 않는다.
