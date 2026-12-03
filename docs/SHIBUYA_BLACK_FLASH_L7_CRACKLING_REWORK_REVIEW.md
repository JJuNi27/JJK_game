# PASS4H L7 — Crackling Rupture Motion Rework

2026-11-04 KST · **LOCAL UNCOMMITTED / CODEX VALIDATED(targeted 기술) / PENDING USER VISUAL REVIEW**

기존 G(L2/L3)와 P-CT(L4)는 사용자 **임시 PASS** 기준으로 보존했다. OLD L7은 미승인 대조군이다. 새 L7을 임시 PASS/USER VERIFIED로 승격하거나 실제 전투 REV1에 연결하지 않았다.

## 1. 시작 상태와 범위

브랜치 `feat/shibuya-combat-mvp`, HEAD `4933b37a1e10380042981384bb92a4d356ce8107`. 시작 staged0 / tracked modified는 기존 `unity/unity.slnx`1개 / 개별 untracked289개였다. Unity6000.3.20f1, Play stopped, ShibuyaCombatMVP dirty false/root7, TimeScale1, 실행 중 테스트 없음. Console 오류0/기존 경고3.

AGENTS, CURRENT_HANDOFF/TASK, USER_VERIFIED_SETTINGS, SHIBUYA_COMBAT_REBOOT, BLACK_FLASH_VFX, reference README, UNITY_VALIDATION, 최신 L7/Forensics/Spatial Glow/L4 Visibility 보고서와 실제 Profile/Preview/Mask/Unified Rim/Geometry를 확인했다. 원본 네 영상의 재분석을 처음부터 반복하지 않고 직전 프레임·중복 분석을 재사용했다.

새 경로 `Assets/Shibuya/Editor/BlackFlashL7Rework/`와 새 문서/도구만 추가했다. 기존 G/P-CT/OLD L7/Paired Stroke/Unified Rim/REV1/전투/피해/치명타/Zone/숫자/카메라/Gojo/F aura/Scene/Prefab/Packages/ProjectSettings/기존 문서는 수정하지 않았다. Play Mode, Game View/Windows 포커스 전환, AutoTick/프레임률 변경, 패키지 설치, Git 저장 명령 없음.

## 2. 레이어 V3 및 재사용한 분석

새 설계 [BLACK_FLASH_LAYER_V3.md](design/BLACK_FLASH_LAYER_V3.md)에 L0 화면 임팩트/L1 접촉광/L2 메인 검정/L3 메인 외곽·후광/L4 풍압/L5 파편·연무/L6 가는 잔류/L7 추가 검붉은 재점화의 역할을 분리했다. V2 원본은 보존한다. 이번 구현은 L7만이다.

L7도 검은 파열 + Sharp Rim + Soft Glow 세트다. L6의 빨간 잔류 전기만 추가하는 방식이 아니다. 레퍼런스의 큰 축 유지·급격한 윤곽 전환은 관측 사실, 새 획의 실제 엔진 생성 방식/정확한 XYZ는 미확인이다. 이를 우리 authored 포즈·분리 조각·깊이 경로로 구현하는 것은 **제작 가설**로 기록했다.

직전 분석에서 확인한 OLD의55ms 채취 원형/고정 뿌리/작은 구간 변위, 55/90ms의B1=B2=B3, 내부 선 검사의 범위 부족을 새 비교 기준으로 사용했다. OLD를 수정하지 않았다.

## 3. 새 조형과 움직임

### 제작 방식

메인 메시를 복사하지 않고 **최초/재구성 마디 위치·폭·비틀림을 authored 데이터로 정의한 입체 획**을 새로 생성한다. 무작위 가지 생성이나 기존33획, G의55ms 포즈를 새 본체로 사용하지 않는다. 외부 원화/FBX/Blender/텍스처를 복사·수정·import하지 않았다.

각 획은6면 단면의 닫힌3D 조각2개다. 절단 전 맞닿은 두 조각이 같은 set-ID를 공유하고, 절단 후 끝쪽 조각이 데이터의 이동량만큼 벌어진다. 단순 shader 구멍이나 전체 Transform 흔들림만으로 절단을 대신하지 않았다. 주된 시간 변화는 authored 마디 재구성, 독립된 획 점화, 실제 조각 분리이며 작은 고정 시드 폭 변화는 보조다.

정확한 점화 순간에 두께가0이 되지 않도록 초기 단면에도 유한한 두께를 유지한다. 투명도를 줄이는 것만으로 형상 변화라고 보고하지 않는다. 후반에만 짧은 tip 소거를 쓴다.

### 시간표 — 단위 ms

|획|점화|초기 전개|유지 종료|재구성 완료|절단|수명 종료|
|---|---:|---:|---:|---:|---:|---:|
|A 좌상 사선|28|8|71|93|85|153|
|A 하우 유지 획|52|8|99|122|132|187|
|B 좌하 재점화|98|8|143|165|168|229|
|C 우상 가는 잔파열|163|8|202|222|226|277|
|C 짧은 후행 획|191|8|217|234|239|269|

조각 분리 시간24ms, 끝부분 소거 시간24ms. 한꺼번에 전체 포즈를 바꾸지 않는다. 예를 들어105ms에는 A가 남아 있는 동안 B가 점화되고,180ms에는 A 좌상이 사라진 뒤 B와 C가 겹친다. 새로운 접촉광·풍압·카메라 충격을 매번 다시 발사하지 않는다. 기존 MAIN/P-CT 시간표는 그대로다.

NEW-B 단독 검은 면적은480² GPU mask 기준55ms 1669px →105ms3301px →180ms1728px →240ms710px. 인접 대표 포즈 간 가시 영역 차이3350/4337/2336px. 새 획의 점화와 끝점/마디 변화가 포함되므로 단순 fade의 증거만이 아니다. 차이가 크다는 사실을 미술 합격으로 해석하지 않는다.

## 4. NEW-B와 NEW-B-DEPTH

두 후보는 **동일한 마디·점화·유지·절단·재점화 시간표**를 쓴다. DEPTH만 추가 깊이 배치·곡선 이동·길이에 따른 깊이 휨을 적용한다. 카메라 방향으로 파열을 뒤집지 않고 타격 좌표계로 계산한다.

|획|추가 깊이 기준(m)|추가 깊이 이동(m)|
|---|---:|---:|
|A 좌상|−0.70|−0.90|
|A 하우|+0.65|+0.60|
|B 좌하|+0.85|−1.65|
|C 우상|−0.80|+1.25|
|C 짧은 후행|+0.55|+0.80|

깊이 강도1/곡선EaseInOut. 위 값은 새 QA 실험값이며 USER VERIFIED 설정이 아니다. NEW-B의 작은 authored Z와 조각 분리 Z는 유지된다. DEPTH는 그 위에 의도된 앞뒤 경로를 더한다.

- 130ms의 대응 정점 비교: **XY 차이0**, 동일 Alive/시간표, Z 차이 최대1.7698m.
- 60Hz trace의 활성 조각 뿌리 Z 범위: NEW-B 약−0.08~+0.12m, DEPTH 약−1.848~+1.398m. 실제 샘플의 타격 좌표계 값이며 카메라 화면 이동을 월드 이동으로 역산한 값이 아니다.
- 같은 나이/카메라에서 카메라만 돌려도 새 정점 배열은 동일했다.
- DEPTH는 앞뒤 가림과 측면 분리가 더 읽히지만 정면 변화의 주된 개선은 포즈/점화 시간표다. DEPTH를 무조건 모든 각도에서 훨씬 더 좋은 최종안이라고 평가하지 않는다.

## 5. 외곽·후광과 끼임

### 새 합성 규칙

G의 현재 가시 메시와 새 L7을 공통 mask에 넣고 최전방 set-ID/depth를 기록한다. 새 획 전부는 한 세트ID다. 다음 합성은 공유 마스크를 사용하며 새 획 수만큼 G/MG fullscreen 엔진을 반복하지 않는다.

- 같은 세트의 보이는 검정 안에는 자체 rim/glow를 추가하지 않는다.
- G와 새 L7의 비슷한 깊이 교차부는 내부 선을 억제한다.
- 기본 **0.45m 이상** 앞뒤 차이가 나는 경우 앞쪽의 Sharp Rim은 뒤 검은 몸체 위에서도 독립적으로 읽힐 수 있다. 양쪽 앞뒤 순서를 모두 처리한다.
- 새 Soft Glow는 보이는 검은 몸체 내부에 칠하지 않는다. 전경 가림도 깊이로 차단한다.
- 기존 G의 합성 RGB와 소스 shader는 보존한다. 새 합성의 검정으로 가리는 부분, 충분히 분리된 G의 앞 외곽을 복구하는 부분은 **새 QA 합성 정책**이다. 모든 볼륨 광산란이나 AA 경계의 완전성을 주장하지 않는다.

### 검사 결과

|검사|결과|
|---|---|
|새 L7 단독 실제 authored 세트 + 같은ID 검수 형상,55/130/180ms|엄격한 불투명 내부 red0|
|후방 rim → 앞쪽 검정,0/±30°|red 누출0|
|충분히 분리된 앞 L7 rim → 뒤 G 검정|420px 허용, 자체 앞 검정 내부0|
|앞 G rim → 뒤 L7 검정|622px 허용, 자체 앞 검정 내부0|
|비슷한 깊이 교차/중앙 과밀 fixture|내부 red0|
|Soft Glow 전경 침범,실제/각종 fixture|검은 몸체 내부 red0|
|큰 전경 벽|새 레이어 ON/OFF 차이0|

세트 내부 검사는 MAIN을 끈 독립 시험이다. 서로 다른 세트의 정상 앞 외곽까지 오류로 세지 않도록 별도로 검사한다. 이전 시험보다 기준을 느슨하게 바꾼 것이 아니라, 혼합 상태50개 시각/각도에 대한 검사를 추가했다.

**실제 후보 혼합 검사:** NEW-B/DEPTH ×55/105/130/180/240ms ×정면/45/측면/후면/상단 =50표본. 엄격한 몸체162,013픽셀에서 red2720px 검출. **모두 충분히 분리된 앞쪽 외곽으로 분류, 설명되지 않은 red0**. 후광의 무조건적인 침범을 정상 처리하지 않았다. 근거 `composite-audit-003/rows.csv`, `totals.txt`. 이것을 ‘모든 내부 붉은 픽셀0’이나 ‘원속도에서 끼임이 완전히 사라졌다’로 표현하지 않는다.

### 실제 메시 교차와 화면상 겹침의 분리

CPU 비공면 삼각형 교차의 양성/음성 대조 후, 두 후보×5시각의 새 조각과 G 원본 삼각형을 조사했다.

- NEW-B:130ms A 뿌리↔G획2,180ms C 뿌리↔G획0에서 **원본 삼각형 교차2건**.
- DEPTH: 같은 표본에서 교차 검출0.
- 서로 다른 새 L7 획끼리는 이 표본에서 원본 삼각형 교차0.
- 이는 shader clipping/가림·공면 접촉·완전 포함을 모두 판정하는 CSG 검사가 아니다. NEW-B의2건이 실제 최종 픽셀에서 보이는 교차인지까지 확정하지 않았다. DEPTH의0건도 전 시간/모든 설정의 무교차 증명이 아니다.

중앙 뿌리는 하나가 아닌 다른 위치에 분산했다. 다만 합성 시 일부 방향이 여전히 중앙을 향하고, 포즈에 따라 대각선/X 인상이 남는다. 과밀의 미술적 문제까지 shader 수치0으로 해결됐다고 하지 않는다.

## 6. 비교 자료 — 최종 capture-002

최종 루트 [capture-002](../unity/Logs/ShibuyaPass4HL7ReworkQA/20261104/capture-002/). `capture-001`, 두 phase, 초기 소스 사본 및 실패 기록도 보존했다.

**42개 영상** 모두 명시적 나이의 Editor GPU 이미지를60fps로 인코딩한 무음 자료다. 실제 Play Mode 성능60fps나 실전 입력 녹화가 아니다. 원속도는 애니메이션 시간 배율1이다. 영상은1초마다 이벤트1회, QA 창은0.4초 루프라 휴지 간격이 다르다. 포즈 자체의 재생 속도는 같다.

우선 볼 자료:

1. [BASE/OLD/NEW-B/DEPTH 원속도4회](../unity/Logs/ShibuyaPass4HL7ReworkQA/20261104/capture-002/videos/four-candidates-four-loops.mp4)
2. [OLD vs NEW-B 원속도4회](../unity/Logs/ShibuyaPass4HL7ReworkQA/20261104/capture-002/videos/OLD-L7-vs-NEW-B-four-loops.mp4)
3. [NEW-B vs DEPTH 원속도4회](../unity/Logs/ShibuyaPass4HL7ReworkQA/20261104/capture-002/videos/NEW-B-vs-NEW-B-DEPTH-four-loops.mp4)
4. [BASE vs DEPTH 원속도4회](../unity/Logs/ShibuyaPass4HL7ReworkQA/20261104/capture-002/videos/BASE-vs-NEW-B-DEPTH-four-loops.mp4)
5. [DEPTH 원속도4회](../unity/Logs/ShibuyaPass4HL7ReworkQA/20261104/capture-002/videos/NEW-B-DEPTH-four-loops.mp4)
6. [NEW-B 단독 원속도](../unity/Logs/ShibuyaPass4HL7ReworkQA/20261104/capture-002/videos/NEW-B-solo-1x.mp4), [DEPTH 단독0.5배속](../unity/Logs/ShibuyaPass4HL7ReworkQA/20261104/capture-002/videos/NEW-B-DEPTH-solo-half.mp4)
7. [DEPTH 측면 합성 원속도](../unity/Logs/ShibuyaPass4HL7ReworkQA/20261104/capture-002/videos/NEW-B-DEPTH-side-composite-1x.mp4)
8. [130ms 고정360°](../unity/Logs/ShibuyaPass4HL7ReworkQA/20261104/capture-002/videos/NEW-B-DEPTH-130ms-360.mp4), [재생 중 회전](../unity/Logs/ShibuyaPass4HL7ReworkQA/20261104/capture-002/videos/NEW-B-DEPTH-animated-orbit-1x.mp4)
9. [도로·대리물 비교](../unity/Logs/ShibuyaPass4HL7ReworkQA/20261104/capture-002/videos/four-candidates-context-1x.mp4), [넓은 도로 비교](../unity/Logs/ShibuyaPass4HL7ReworkQA/20261104/capture-002/videos/four-candidates-wide-context-1x.mp4)
10. [획별ID 원속도](../unity/Logs/ShibuyaPass4HL7ReworkQA/20261104/capture-002/videos/NEW-B-DEPTH-track-IDs-1x.mp4), Sharp/Glow/Depth 각각의 원속도 영상.

이미지:

- [12/25/55/90/130/180/240/300ms 공통 비교](../unity/Logs/ShibuyaPass4HL7ReworkQA/20261104/capture-002/comparisons/all-candidates-time-sheet.png). 별도 poses에28/85/98/163/191ms 점화·절단 경계도 있다.
- [NEW-B 단독 연속 프레임](../unity/Logs/ShibuyaPass4HL7ReworkQA/20261104/capture-002/comparisons/NEW-B-solo-continuous.png), [DEPTH 단독 연속 프레임](../unity/Logs/ShibuyaPass4HL7ReworkQA/20261104/capture-002/comparisons/NEW-B-DEPTH-solo-continuous.png).
- [5시점 비교](../unity/Logs/ShibuyaPass4HL7ReworkQA/20261104/capture-002/comparisons/NEW-B-DEPTH-five-views.png), `layers`의 검정/Sharp/Glow/ID/Depth 분리, [접합·가림 확대](../unity/Logs/ShibuyaPass4HL7ReworkQA/20261104/capture-002/comparisons/join-depth-fixtures.png).
- `trace-C2/C3.json`: 조각별 활성/Root/Tip/나이. inactive 조각의 남은 좌표를 계속 움직임으로 세지 않는다. `screen-silhouette-metrics.json`, `depth-variant-screen-difference.json`, `contribution-bounds.json`, `videos-manifest-final.json`.

비교는 같은 시드417701/480²/타격점0/노출·색/카메라로 맞췄다. 기본 검수 여백1.35는 새 소유 카메라에만 적용했다. 효과만15.525m/FOV40, 도로8.775m/FOV60. 별도 넓은 도로는 여백1.55/10.075m/FOV60이며 프로필 기본값을 바꾸지 않았다. 서로 다른 여백 사이의 화면 크기를 직접 후보 차이로 비교하지 않는다.

130ms 고정 회전120시점에서 새 기여가 사라지는 시점/경계 잘림0. 기본 도로 구도는100/116.7ms에 긴 끝이 경계에 닿는다. **이 원본은 보존했고**, 넓은 도로 구도에서는 경계 잘림0을 확인했다. 기본 도로도 완전히 무잘림이라고 표현하지 않는다.

## 7. 기술 검증과 실패 이력

QA 루트 `unity/Logs/ShibuyaPass4HL7ReworkQA/20261104/`.

|최종 근거|PASS|FAIL|SKIP|의미|
|---|---:|---:|---:|---|
|run-003|18|0|0|단일 targeted 실행. 참조/Shader/BASE/OFF/OLD 보존, 점화·분리·깊이 차이·형상/접합/가림·레이어·정리·씬 보호|
|mesh-audit-003|2|0|0|삼각형 검사 양성/음성 대조 및 실제 원본 형상 측정 완료. **교차가 전부0이라는 PASS 아님**|
|composite-audit-003|2|0|0|실제 혼합50표본의 red 정책 대조 + 새 획 사이 형상 측정. CSV 원본 보존|

세 실행을 묶으면 최신 고유22개지만 **단일 전체 회귀22 PASS가 아니다**. 기존 전투 대규모 회귀를 다시 실행하지 않았고 PASS4A 과거 미해결18건을 해결로 변경하지 않았다.

이력:

- run-001:16 PASS/1 FAIL/0 SKIP. 8개 시점 중2개 잘림. 여백1.15→1.35로 새 검수 카메라만 보완했다. 원본과 같은 기대값으로 재검사했다.
- run-002:18 PASS/0 FAIL/0 SKIP. G가 앞에 있을 때의 독립 외곽 복구와 해당 검사를 추가했다.
- 이후 정확한 점화 순간의 유한 두께를 보완하고 점화5시각을 닫힌/유한/퇴화면 검사에 추가. 최종 run-003 통과. 이전17/18 결과를 삭제/덮어쓰지 않았다.
- 첫 ephemeral composite audit은 scalar 결과만 직렬화되고 상세 List가 누락됐다. 원본은 보존하고, 명시적CSV 기록을 추가해002/003에 모든50관측을 저장했다. 기대값을 변경한 수정이 아니다.
- 초기 조사 도구 호출의 Python 구문 오류1회, eval의 잘못된 namespace using1회, job_start가 eval을 거부한1회는 실행 도구 이력이다. 프로젝트 컴파일 실패나 gameplay FAIL로 합산하지 않는다.
- 초기 mesh-audit의 미사용 `projectedOverlapPixels=0` 필드는 측정값이 아니었다. 최신 코드/003 결과에서 제거했으며 과거 JSON은 보존한다.

컴파일 정상/새 Shader 오류0/Console 오류0. 경고3개는 기존 PASS4F0/F1의CS0252/CS0108이다. `final-editor-check.json`에서 카메라 변경 정점 불변, 카메라 데이터 복제본 소유, 새 소유 객체 잔류0, 모든 새 public 설정의 한국어 label 확인. Scene dirty false/root7/TimeScale1, Play stopped. AutoTick/프레임률/Play Unfocused는 변경하지 않았다.

## 8. 리소스와 성능 한계

- 새 조각 Mesh10개, 활성 최대6개. 캐시가 채워진 총512정점/984삼각형. 새 획 Renderer10개가 mask Material1개를 공유한다.
- 새 소유 Material3개(mask/전경깊이/composite), RT2개(ARGBFloat mask + ARGBHalf output).480² 논리 color buffer 크기는약5.27MiB. PreviewRenderUtility의 내부color/depth와 기존G/L4 자원은 별도다. 실제 드라이버 메모리 측정값이 아니다.
- 추가 경로는 공유 mask 렌더1회와 복사/합성 blit2회다. G의 mask mirror5개와 활성 새 조각, 필요한 도로/대리물 깊이가 포함된다. 실제 draw call/GPU ms는 측정하지 않았다.
- 새로운 획이 늘어도 fullscreen 합성은 획마다 반복하지 않는다. 이번에는 NEW-C를 추가하지 않았다.
- warm 후3회 생성/재생/종료에서 Mesh/Material/Renderer/RT 증가 각각0. 최종 새 소유 객체 잔류0. 매 프레임 새 GameObject/Material/Mesh를 생성하지 않는다. 정점 업로드/법선 재계산과 기존 QA helper 비용은 남는다.
- 영상60fps는 실시간 성능 주장이 아니다. 게임/멀티플레이·장시간 스트레스·실제 대전 카메라 전체는 이번 검증이 아니다.

## 9. 신규 파일과 데이터

`unity/Assets/Shibuya/Editor/BlackFlashL7Rework/`:

- `BlackFlashCrackleProfile.cs`: authored 마디/시간표/깊이/외곽·후광/검수 여백, 한국어 CustomEditor.
- `BlackFlashCrackleGeometry.cs`: 별도 authored 폐곡면 조각과 분리·재구성.
- `BlackFlashCracklePreview.cs`: G/P-CT/OLD 호출, 공유 mask·합성, 소유 자원 정리.
- `BlackFlashCrackleMask.shader`, `BlackFlashCrackleComposite.shader`.
- `BlackFlashCrackleWindow.cs`: 독립 메뉴/재생/레이어/획/시점/가림 검수.
- `BlackFlashCrackleValidation.cs`, `BlackFlashCrackleMeshAudit.cs`.
- `BlackFlash Crackle QA.asset`와 위9자산의 `.meta`, 폴더 `.meta`.

도구4개: `tools/blackflash_crackle_evidence.py`, `blackflash_crackle_composite_audit.cs`, `blackflash_crackle_supplement.cs`, `blackflash_crackle_wide_context.cs`. 후3개는 Pipeline run_script로 실행하는 캡처/감사 도구이며 runtime Assets가 아니다. 신규 문서2개: V3 설계와 이 보고서. **총 신규25파일, 기존 파일 직접 수정0**.

Inspector 조절: 획별 사용/역할, 최초·재구성 마디/반폭/비틀림, 점화/전개/유지/재구성/절단/종료, 절단 마디/조각 이동/실제 두께, 깊이 기준·이동/강도·곡선, 외곽 폭·밝기, 후광 반경·강도, 분리 깊이 기준, 검수 거리 여백, 시드. SerializedProperty를 사용하며 기본 배열/Undo/object picker 편집을 유지한다.

복원/재현: Unity static `BlackFlashCrackleValidation.Prepare/Run/Evidence(candidate,"새 capture 이름")`; 추가 캡처는 tools의C# entry와 capture 이름 인자, 합성 감사는 `CrackleCompositeAudit.Main`; 영상은 `python tools/blackflash_crackle_evidence.py --capture <새 촬영 경로>`. 같은 경로의 기존 결과를 덮어쓰지 않도록 CreateNew/ffmpeg -n을 사용한다.

## 10. 사용자 검수 및 Q1~Q10

메뉴 **JJK Game → 시부야 PASS4H → 흑섬 L7 Crackling Motion Rework**. Play Mode 불필요. 처음 NEW-B-DEPTH/130ms 고정이다.

1. BASE→OLD→NEW-B→DEPTH를 원속도 반복으로 비교한다. 영상4회 비교와 같이 본다.
2. L7 단독과 점화 상태/획별ID에서55/98/130/163/180/240ms를 본다. 개별 파열1~5 checkbox로 역할을 분리할 수 있다.
3. 검정/Sharp/Glow/깊이 각각 보고,130ms 고정 회전과 고정 카메라 원속도를 구분한다. 정면/측면/상단을 확인한다.
4. 실제 파열과 검수 fixture1~6을 구분해 접합부를 확대한다. 독립된 앞 외곽이 보이는 정상 사례와 뒤 rim이 관통하는 오류를 구분한다.
5. 도로 구도에서 몸의 접촉점/주축을 확인한다. 전체 끝까지 보려면 새 프로필의 검수 여백을1.55로 조절하거나 제공된 넓은 도로 영상을 본다. 이 값은 원본 G/L4 또는 게임 카메라 값이 아니다.
6. 종료 전 임시 자원 정리 또는 창 닫기. 실제 게임에서 새 L7이 나오지 않는 것이 의도다.

|질문|이번 판단|
|---|---|
|Q1 주요 실루엣 변화?|**확인.** 좌상 유지/분리 → 좌하 점화 → 우상 잔파열로 구성과 가시 영역이 바뀐다. 단순 fade만이 아니다.|
|Q2 다른 위치 점화?|**확인.** 고정 카메라의98/163/191ms 새 획과 trace의 다른Root로 확인. 원작 엔진과 같은 방식이라는 뜻은 아님.|
|Q3 원속도에서도 읽히나?|60Hz 연속 프레임과1x 출력에서도 큰 등장·소거 순서가 구분된다.0.5배속에서만 생긴 변화가 아니다. 다만 ‘짜릿함’의 인간 실시간 최종 평가는 사용자 대기.|
|Q4 DEPTH가 더 공간적인가?|측면/도로 및 차폐에서 더 강한 분리. 정면은 차이가 상대적으로 작다. 대응 정점 Z와 화면 차이는 측정됐지만 지각적 우월함을 수치로 단정하지 않음.|
|Q5 메인이 여전히 중심인가?|중앙 G의 움직임/크기/시간은 보존. 그러나55~130ms의 새 좌상 긴 획은 눈길을 많이 끌어 주도권을 나눌 수 있다. 실제 주종 균형은 검수 필요.|
|Q6 접합선/가림 해결?|선택한 same-set/near-depth/전후/후광 및 실제50표본 정책 검사 통과. 충분히 분리된 앞 rim은 의도적으로 남으므로 내부 red 전부0이라고 하지 않음. 모든 각도·설정의 완전 해결은 미검증.|
|Q7 기존 끼임이 원속도에서 사라졌나?|기술 원인 일부를 억제했고 DEPTH 표본의 원본 형상 교차0. **미술적 완전 소멸은 아직 확인하지 못함.** NEW-B의 원본 교차2건, 특정 각도의 접합 인상도 사용자와 분리 확인해야 함.|
|Q8 NEW-C 필요?|**이번에는 추가하지 않음.** 이미 포즈 교체/재점화 차이가 충분히 드러난다. 더 얹으면 중앙 복잡도와 주종 문제가 늘 수 있어 현재B/DEPTH 검수가 먼저다.|
|Q9 레퍼런스에 가까워졌나?|시간 구성은 작은 반복 떨림에서 유지·절단·다른 영역 점화로 이동해 목표에 더 가까워졌다. 하지만 새 획은 여전히 깨끗한 각진 조형/외곽으로 보이며 원본의 복잡한 찢김·불연속 밀도와 동일 수준은 아님.|
|Q10 임시 PASS 검수 대상으로 추천?|**비교 검수 대상으로 추천.** DEPTH를 먼저 보되 자동 선정/임시 PASS 선언은 하지 않는다.|

남은 시각 한계: 일부 정지 포즈의 대각선/X 인상, 각진 조각·또렷한 네온 경계 인상, 절단면의 단단함, 정면 깊이 변화의 제한, 메인보다 긴 새 획의 시선 분산. 이 문제를 다음 세트를 무조건 추가해서 해결했다고 하지 않는다.

## 11. 보호 및 종료 상태

시작1693개 기존 tracked/untracked 파일과 원본 레퍼런스6개의 SHA-256, 기존Logs79,893개 size/mtime 기준을 별도 기록했다. **기존1693파일 변경/삭제0, 레퍼런스 변경0, 기존QA 원본 변경/삭제0**. Unity가 자동 갱신한 AssetImportWorker2개와 shadercompiler7개 로그만 달랐고 기존Logs 삭제는0이다. 최종 `preservation-final.json`, `meta-reference-audit.json`, `new-files.txt`, `final-console.json`을 확인한다. 새 자산의meta 누락/중복GUID0, 프로필의script/기준/OLD/shader 참조5개 모두 resolve. 문서 링크 누락0.

HEAD/브랜치 불변, staging/commit/push/fetch/merge/reset/clean/restore/branch/worktree 작업 없음. 기존 `.slnx` SHA 기준 `738a77e1525b1ae38053bff206c8fd54ccff3500759ae0c9c201512188171b71` 보존. 최종 staged0, tracked modified는 기존 `.slnx`1개, 개별 untracked314개(기존289+신규25). 촬영/실패/이전 분석/로컬 레퍼런스는 Git에 추가하지 않고 로컬 보존한다.

**독립 L7 재설계 R&D까지 완료. 기술 CODEX VALIDATED / 미술 USER VERIFIED 대기.** 기존 G/L4/전투 REV1 교체, L0~L6 추가 구현, NEW-C 강행 및 Git 저장 없이 멈춘다.
