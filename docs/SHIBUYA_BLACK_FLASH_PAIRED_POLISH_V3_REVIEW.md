# PASS 4H — Paired Burst Polish V3

2026-11-03 KST · **LOCAL UNCOMMITTED / CODEX VALIDATED(targeted) / USER VERIFIED 대기**.

최신 **단일 실행 `run-003`: 11 PASS / 0 FAIL / 0 SKIP**.
V2 D의 장점을 보존하면서 BASE/A/R/T/ART를 분리한 독립 QA다.
사용자의 V2 크기·비율·겹침 개선에 대한 긍정적 평가를 기준으로 삼았으며,
그 평가를 V2/V3 전체 시각 최종 승인으로 확대하지 않는다.
ART를 최종안으로 자동 선택하거나 실제 전투 REV1을 교체하지 않았다.

QA 루트: `unity/Logs/ShibuyaPass4HPairedV3QA/20261103/`.

## 1. Git / Unity 시작 상태

- 브랜치 `feat/shibuya-combat-mvp`, HEAD `4933b37a1e10380042981384bb92a4d356ce8107`.
- 기존 `.slnx` tracked 수정1개 / staged0 / untracked194개.
- Unity6000.3.20f1, Pipeline127.0.0.1:7800, Play stopped.
- `ShibuyaCombatMVP` clean/rootCount7. 씬 저장·폐기, 창 전면 전환, Computer Use 없음.
- AGENTS, CURRENT_HANDOFF/TASK/locked, 최신 통합 handoff, BLACK_FLASH_VFX,
  Paired/V2 및 관련 R&D·Unity validation/reference 문서와 실제 소스를 확인했다.
- V2의 mesh/shape sampling, Unified Rim의 depth/coverage, Data Asset, QA 및 실패 기록을 읽었다.
- baseline에 기존1,615파일 SHA-256, 기존 Logs58,865파일 size/mtime를 기록했다.
  Logs 수에는 자동 worker/shadercompiler 로그가 포함된다.

## 2. 기존 V2 D 보호

BASE는 기존 `BlackFlashPairedPolishPreview(baseline,3)`를 그대로 사용한다.
0/12/55/90/130/180/240/300ms 합성 출력이 원본 V2 D와 전부0px 차이였다.
V2의 모든 코드/Shader/Profile/Blender/FBX/QA는 수정하지 않았다.

새 wrapper는 V2 renderer를 재사용한다. 배치가 필요한 경우에만 메모리 모델 사본의
Transform을 조절하고, 시간은 메모리 Profile 사본에 적용한다. sharedMesh는 원본과 동일하다.
새 FBX/Blender/Geometry를 만들거나 기존 Shape Key를 덮어쓰지 않았다.
R 보완도 V2가 이미 깊이·가림·Union을 적용한 **외부 rim 범위 안에서만** 작동한다.

## 3. X자·별 모양의 실제 원인

기존55ms 샘플의 첫/둘째 굵은 획 방향은 각각 대략
`(+.811,+.570,-.130)` / `(-.848,-.233,+.476)`이었다.
얇은 두 획도 `(-.467,+.832,-.298)` / `(+.369,-.725,-.581)`처럼 반대 사분면으로 뻗었다.
시작점은 원점 주위 약0.2m 안에 모이고,0/7/16/28/49ms에 시작해55ms에는5개가 겹친다.
따라서 정면에서는 주요 대각선과 그 반대쪽 획이 동시에 읽히기 쉽다.
이는 단순히 개별 형상이 두꺼워서가 아니라 **배치·투영·동시 가시성의 조합**이다.

실제 시작점/끝점/방향/Z폭/유효 시각은 `placement-and-timing-measurements.txt`에 있다.
이 좌표는55ms 샘플 메시의 중심선 단면 평균이며 fragment clip 이전의 geometry 측정이다.
가시 끝점이나 실제 전투 피해 방향으로 확대 해석하지 않는다.

## 4. A — 배치 개선

첫 주파열의 크기·방향은 유지하고1cm 수준의 시작점 차이만 줬다.
두 번째 굵은 획은 뒤집힌 대각 반동 대신 첫 획과 같은 전방 우세를 갖도록 authored 회전을 줬다.
무작위 회전이나 획 수 증가는 없다. 작은 반동·깊이 획을 남겨 단일 평행 리본 군집도 피했다.

|획|방향 편차 Euler XYZ|시작점/깊이 편차 m|균일 배율|
|---|---|---|---:|
|0|(0,0,0)|(.01,-.02,.02)|1.00|
|1|(0,145,-8)|(.035,-.03,.12)|.96|
|2|(8,-9,-6)|(.02,.06,.04)|.78|
|3|(0,-18,-24)|(.08,-.035,.05)|.88|
|4|(-8,10,23)|(.05,.02,-.18)|.94|

145도는 원작 수치가 아닌 고정된 QA authored 방향이다. source geometry와 동적 이동 축을
함께 재배치하며 시간/발광/shape weights는 바꾸지 않는다. 길이/폭 비율은 균일 배율로 보존한다.
두 번째 획의 측정 방향은 `(+.987,-.114,+.115)`로 바뀌었다.

초기 배치(`phase-001`)는 두 왼쪽 획이 나무 가지처럼 몰려 보였다.
최소 배치 보완 후 `phase-002`부터 위 설정을 사용한다. 초기 표본도 보존했다.

진단용 반대방향 angular occupancy(55ms, 중심25px 제외,10도 bin):

|시점|BASE|A|
|---|---:|---:|
|정면|.1779|.1013|
|45도|.0924|0|
|측면|.4417|.2226|
|후면|.4422|.0238|
|상단|.1137|.0593|

이는 반대방향 반복 감소의 계측이지 미술 점수나 가지 형태가 없다는 증명이 아니다.
정면 중심37×37 영역의 검정은721→516px로 줄었다. 중심이 비지는 않았지만
더 한쪽으로 모인 만큼 중심 면적 감소와 일부 각도의 갈퀴/가지 인상은 사용자 검수 대상이다.

## 5. R — 붉은 발광 개선

기존은 기본 HDR 경계가 화면 출력에서 이미 거의 포화돼 있었다.
첫 보완도 픽셀은 바뀌었지만 일부 시각의 밝은 경계 평균이 약255여서 차이가 작았다.
이를 시각 완료로 처리하지 않고 출력의 포화를 완만하게 만들었다.

- 기본 경계는 항상 남기고, 저주파 공간 변조로 구간별 폭·밝기를 달리한다.
- 간격75ms/폭30ms의 국소 펄스를 다른 구간 위상으로 적용한다.
-16ms 전의 같은 카메라/동일 후보와 현재 rim을 비교해 새로 드러난 경계를 강조한다.
- 기본 강도.95 / 밝기 변화.5 / 폭 변화.55 / 펄스1.6 / 새 경계 강조.5가 실험 기본값이다.
- 추가 독립 wire/분기 오브젝트는 만들지 않았다. 기존의 갈라진 끝과 새 절단 경계를 활용한다.
- 검정 내부, 가려진 부분, 기존 rim 밖으로 새로운 빨강을 생성하지 않는다.

기본 경계의 alpha support를 지우거나 점유율을 낮추는 목표를 쓰지 않았다.
폭은 기존 alpha band 안의 응답 변화이며 geometry나 전체 파열 크기를 바꾸지 않는다.
기존 기본 경계 범위가 한계이므로 독립적인 긴 방전으로 과장한 결과도 아니다.

실제 공통 밝은 경계 표본(8bit red):

|시각|BASE 표준편차|R 표준편차|R 5~95 percentile|
|---|---:|---:|---|
|55ms|7.82|16.18|201~251|
|130ms|7.76|17.02|198~252|

차이가 화면 출력에도 남는 것을 확인했다. 일부 구간의 평균 밝기는 BASE보다 낮아졌다.
이것은 국소 위계를 확보한 tradeoff이며 전체가 더 강해졌다고 주장하지 않는다.
원속도에서 살아 있는 주력으로 읽히는지는 사용자 판단이다.

기술 한계: 독립 QA에서 V2의 rim-only 녹색 채널과 알려진 회색 배경/붉은색을 이용해
coverage를 복원한다. 현재 프로필에서 검증했지만 임의의 다른 hue/색공간/미래 Shader까지
일반화한 API가 아니다. 실제 전투 채택 시 raw mask를 직접 제공하는 경로가 더 적절하다.
밝기장은 화면 좌표 기반이며 실제3D 표면에 고정된 에너지 UV라고 설명하지 않는다.

## 6. T — 시간 조절

최초 등장/분출 속도는 그대로다. 주요 굵은 두 획만 Peak 후 찢김·소거를 늦추고,
일부 얇은 획은 더 빨리 해체해 전체 길이를 늘리지 않았다.

|획|유효 Peak ms(BASE/T 동일)|찢김 BASE→T ms|상태 종료 BASE→T ms|
|---|---:|---:|---:|
|0|15|37→59|225→235|
|1|26|67→102|283→273|
|2|27|32→27|171→159|
|3|46|72→82|264→256|
|4|64|102→108|342→336|

소거 시작의 차이는 각각+24/+30/−8/+4/−6ms다.
이 값은 실험 데이터이며 최종 타이밍 승인값이 아니다.

실제 검정 단독 면적:

|시각|BASE|T|
|---|---:|---:|
|90ms|4,650px|4,929px|
|130ms|3,460px|3,820px|
|180ms|1,296px|1,408px|

목표 구간의 밀도는 약6~10% 증가했다. 모든 획의 끝을 같은 양으로 늦추지 않았다.
전체 명목 종료342→336ms,60Hz 동영상의 마지막 가시 표본은 양쪽 모두266.7ms였다.
Peak 전부를 오래 정지시킨 freeze나 전역 Time.timeScale 변경은 없다.

## 7. ART 결합 결과

ART는 A/R/T를 모두 켠다. Mesh/shape sampling/Unified Rim은 V2를 재사용한다.
새로운 중심 Mass, 추가 획, L4/L5/L6로 부족함을 가리지 않았다.
정면의 반대 대각 반복은 줄지만, 더 모인 획끼리 가리면서 일부 각도에서는 작은 갈퀴/가지처럼 읽힌다.
T의 밀도 증가와 A의 투영 중첩이 함께 작용하므로 ART의 면적이 T보다 무조건 크지는 않다.
R도 기본 연속성을 유지하지만 네온/윤곽선이라는 인상을 완전히 없앴다고 판정하지 않는다.

**개별 개선의 기술적 동작을 ART의 미술적 우월함으로 확대하지 않는다.**

## 8. 후보별 원속도 비교

`capture-001/videos/`에 다음17개 영상을 기록했다.

- `BASE-vs-A-1x.mp4`, `BASE-vs-R-1x.mp4`, `BASE-vs-T-1x.mp4`, `BASE-vs-ART-1x.mp4`.
- `BASE-A-R-T-ART-1x.mp4`, `BASE-A-R-T-ART-four-loops.mp4`.
- 각 후보 단독 `*-1x.mp4`, `ART-1x-four-loops.mp4`.
- `R-rim-close-1x.mp4`, `ART-0.5x.mp4`.
- `ART-peak-360.mp4`, `ART-animated-orbit-1x.mp4`, `ART-proxy-context-1x.mp4`.

원속도 한 사건1초/60프레임,4회 반복4초/240프레임,0.5배속2초/120프레임이다.
같은 camera11.5/FOV40/회색 배경/480해상도/충돌 원점/기본 seed로 비교한다.
영상을 실제로 재디코드해 표본을 확인했다. 사람의 연속 실시간 시청 승인과는 구분한다.
오프라인 명시적 age 렌더이며 실제 Play Mode60fps 성능 측정이 아니다.

12/25/55/90/130/180/240/300ms의 정확한 고정 age 이미지도 별도로 있다.
`comparisons/all-absolute-times.png`, `BASE-T-peak-breakup.png`, `all-55ms.png`를 함께 본다.
60Hz 동영상의50/133.3ms 프레임을55/130ms 고정 이미지와 같은 시각으로 혼동하지 않는다.

## 9. ART360 및 회전

55ms 고정,120프레임×3도=360도.
검정 최소2,606px / 빨강 최소1,641px, 전 프레임 표시 소실·화면 잘림 없음.
인접3도 표본 빨강 면적의 최대 상대 변화는 약16.35%였다.
이는 threshold 기반 계측이며 미세 aliasing/가림 전환/주관적 튐이 없다는 보장은 아니다.
재생 중 회전은 별도 영상이다.

측면에서는 깊이 획들의 겹침이 달라져 입체 차이가 보인다. 그러나 일부 각도에는
여전히 가지/갈퀴/꺾인 고체 획의 인상이 남아 최종 시각 검수를 요구한다.

## 10. 도로·캐릭터 구도

기존 대리물 stage와 camera6.5/FOV60을 그대로 사용했다.
최종 `ART-proxy-context-1x.mp4`에서 실제 크기·방향성·몸과의 가림을 비교할 수 있다.
실제 전투 입력/Health/피해 이벤트나 살아 있는 플레이어 두 명을 실행한 장면은 아니다.
대리물은 읽기 전용 QA 구성으로 재사용했다.

## 11. 내부 접합선 및 동기화

R/ART55/130/180ms 불투명 검정 내부의 빨강0px.
첫0~7ms 표본에서 검정과 빨강이 함께 존재했다.
전경 fixture의 빨강 침범0px, 뒤 배경 위 발광182px.
R의 효과 범위는 기존 depth-clipped Union rim 안이므로 내부 접합선을 복원하지 않는다.
R만 켰을 때 월드 정점과 검정 출력은 BASE와 동일했다.

## 12. 기존 소멸감 유지

모든 후보가 동일한 V2 외곽 우선 소거·절단을 사용한다.
T/ART는 시작/끝을 선택적으로 조절하지만 소거 알고리즘을 교체하지 않았다.
분리 후 새 경계의 R 강조도 현재 존재하는 rim 범위만 사용하며 후반에 wire를 별도로 남기지 않는다.
마지막 가시 시각은60Hz 표본상 모든 후보266.7ms였다.
이는 nominal 상태 종료와 다른 **실제 화면 가시성** 측정이다.
지속시간 전체 연장으로 느린 효과를 만든 결과라고 설명하지 않는다.

## 13. 생성 파일 및 QA 메뉴

메뉴: **JJK Game → 시부야 PASS4H → 흑섬 Paired Burst Polish V3**.
Play Mode 진입 없이 BASE/A/R/T/ART, 검정/rim/합성/마스크,
1배/0.5배/반복/고정 age/슬라이더,5시점/수동·자동 회전, 대리물 구도를 제공한다.
창 종료·자원 정리 시 owned preview를 해제한다. 정리 버튼 후에는 재생/다시 읽기 전까지 재생성하지 않는다.

새15파일:

- 본 보고서, `tools/blackflash_paired_v3_evidence.py`.
- `unity/Assets/Shibuya/Editor/BlackFlashPairedV3.meta`.
- 해당 폴더의6개와 각각 `.meta`:
  `BlackFlashPairedV3Profile.cs`, `BlackFlashPairedV3Preview.cs`, `BlackFlashPairedV3Window.cs`,
  `BlackFlashPairedV3Validation.cs`, `BlackFlashPairedV3Energy.shader`, `BlackFlash Paired V3 QA.asset`.

한국어 CustomEditor/PropertyDrawer는 SerializedProperty를 사용해 Undo/object picker/foldout/Vector 편집을 유지한다.
배치5개의 방향/시작점·깊이/균일 배율, 시간5개의 찢김·소거·종료 차이,
연속 경계 강도/밝기·폭 변화/국소 펄스 강도·간격·폭/새 경계 강조를 조절한다.
실제 전투 Combat Profile은 수정하지 않는다.

## 14. 기술 검증 / 실패 기록 / 비용

|실행|결과|설명|
|---|---|---|
|run-001|9 PASS /1 FAIL /0 SKIP|냉간 resize에서 RT35→43을 누수로 분류|
|run-002|10 PASS /0 FAIL /0 SKIP|배치 보완, 공유 풀 예열 후 반복 증가 검사|
|run-003|11 PASS /0 FAIL /0 SKIP|출력 포화 보완 후 밝기 위계 검사 추가|

숫자를 합산하지 않는다. 최신 단일 결과는11개다.
원본 FAIL과 `phase-001/002/003`의 초기 배치·포화 이력을 보존한다.
RT 진단3개 txt에320×320 URP depth/normal/SSAO 등8개 캐시가 확인됐다.
원본 V2의 동일 resize probe에서도 TempBuffer가 생겼고 V3에서 추가 증가는 없었다.
직접 소유한 RT의 해제 실패로 확정하지 않고 공유 pool high-water와 구분했다.

최종 resize 예열35→43 후 반복3회: RT43→43, V3 owned RT0,
Mesh1→1 / Material169→169 / Renderer75→75.
이는 Editor 전체 비영구 객체의 상대 비교이지 프로젝트 native 객체가 모두0이라는 뜻이 아니다.
호출 전 RenderTexture.active, 원본 Profile, scene clean/rootCount, Play stopped, Time.timeScale1도 확인했다.
컴파일/새 Shader 정상, 최종 Console 실제 오류0/기존 경고3, 검사 중 새 오류·경고0.

R/ART는 검정 장면·현재 rim·이전 rim을 얻기 위해 V2 render를 최대3회 호출한다.
일반 합성 기준 scene pass는최대6회이며 추가 owned ARGBHalf RT4개가 필요하다.
480해상도에서 추가약7.03MiB, V2 owned RT3개까지 합하면약12.30MiB다(URP/utility 공유 버퍼 제외).
실제 GPU/FPS/draw-call profiling은 하지 않았다. production에 그대로 넣기 좋은 비용이라고 보장하지 않는다.
현 단계에서는 V2 코드를 수정하지 않고 비교 가능성을 확보하는 보존형 R&D 구조다.

## 15. 기존 자산 보호

기존1,615파일 SHA-256 동일. V2 D/Unified Rim/모든 이전 A~E/REV1,
기존2D·3D·Blender·FBX·Shader·Profile, Gojo/VFX/Domain/USER VERIFIED,
전투 계산·입력·카메라·HUD·Scene/Prefab/Packages/ProjectSettings를 보존했다.
기존 QA 원본은 size/mtime 비교로 보존을 확인한다. QA 전부의 content hash 검사로 확대하지 않는다.
자동 worker/shadercompiler 로그의 갱신 목록은 `audit-final.json`에 별도 기록한다.
기존 실패·영상·원본 레퍼런스를 삭제하거나 덮어쓰지 않았다.
AutoTick/PlayUnfocused/프레임률/Time.timeScale 변경, 기존 전투 실행/교체, 새 패키지 없음.

## 16. 최종 Git 상태

브랜치/HEAD 유지. staged0, tracked 수정은 기존 `unity/unity.slnx`1개뿐이다.
새15개를 포함해 untracked209개를 로컬 보존한다.
`.slnx` SHA-256 전후 동일:
`738a77e1525b1ae38053bff206c8fd54ccff3500759ae0c9c201512188171b71`.
새 meta/GUID 참조와 파일 목록은 `audit-final.json`을 따른다.
staging/commit/push/fetch/merge/reset/clean/restore/branch/worktree 생성 없음.
V2의16 PASS와 그 이전 실패 이력을 이번11 PASS로 대체하거나 소급 해결하지 않는다.

## 17. 사용자 직접 검수 / Q1~Q6

먼저 BASE↔A, BASE↔R, BASE↔T를 원속도로 보고 마지막에 ART를 비교한다.
R 확대는 확대만 하고1배속을 유지했으며,0.5배속·고정 Peak는 별도 검수다.
A의 중심 면적 감소, 측면 가지 인상, R의 평균 밝기 변화, T의 미세한 hold가 더 좋은지 판단한다.
원작 내부 구현이나 사람의 최종 시각 승인을 확인했다고 하지 않는다.

|질문|확인한 사실|미술적 판단 / 보류|
|---|---|---|
|Q1 X/별이 줄었는가?|5시점 모두 반대방향 angular occupancy 감소, 주파열 우세 배치|정면 X 인상은 줄지만 가지·갈퀴 인상과 중심 면적 감소는 남음|
|Q2 살아 있는 붉은 주력인가?|공통 경계 밝기 표준편차 증가, 국소 펄스·폭 변화, 내부 빨강0|더 다양한 강약은 보이나 여전히 outline 기반이며 최종 느낌은 사용자 검수|
|Q3 Peak/해체 리듬 개선?|주요2획 선택적 hold,90~180ms 밀도6~10% 증가, 전체 가시 길이 동일|조절은 미세하며 더 좋은 타격감이라고 자동 판정하지 않음|
|Q4 V2 장점 모두 보존?|BASE는 원본과0px, 원본/공통 소거/비율/동기화/Union 보존|새 후보는 배치·밝기·밀도 tradeoff가 있어 체감 장점 전부를 보장하지 않음|
|Q5 ART가 BASE보다 좋은가?|비교 자료와 결합 후보는 확보|확정하지 않음. 특히 A의 투영 중첩과 일부 가지 인상 때문에 ART 자동 선택 금지|
|Q6 다음 레이어로 넘어갈 상태인가?|기술 기반과 보존·비교 경로는 확보|사용자 선택/시각 검수를 먼저 권장. 다른 레이어로 남은 미술 문제를 숨기지 않음|

**CODEX VALIDATED는 위 targeted 기술 범위에 한정한다. USER VERIFIED는 선언하지 않는다.**
실제 전투 적용과 후속 PASS 없이 여기서 멈추고 사용자 피드백을 기다린다.
