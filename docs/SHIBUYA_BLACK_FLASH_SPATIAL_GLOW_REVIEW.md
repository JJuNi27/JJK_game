# PASS 4H — Spatial Burst & Soft Glow R&D

2026-11-03 KST · **LOCAL UNCOMMITTED / CODEX VALIDATED(targeted) / USER VERIFIED 대기**.

기존 V2 D를 BASE로 유지한 독립 Editor QA다. M=공간 움직임, G=부드러운 붉은 후광,
MG=결합이다. V3 ART를 기준으로 승격하지 않았다. 실제 전투는 REV1이며 교체하지 않는다.

**최신 고유 17 PASS / 0 FAIL / 0 SKIP는 서로 다른 3개 실행의 집계**다.
단일 전체 17 PASS 실행이라고 표현하지 않는다.

- `run-001/results.json`: 단일 13 PASS / 0 FAIL / 0 SKIP.
- `supplement-001/results.json`: 별도 3 PASS / 0 FAIL / 0 SKIP.
- `occlusion-check-001/results.json`: 별도 1 PASS / 0 FAIL / 0 SKIP.
- 같은 폴더의 XML은 JSON을 보존한 채 추가한 JUnit 형식 사본이다. Unity TestRunner 전체 회귀 실행이 아니다.

QA 루트: `unity/Logs/ShibuyaPass4HSpatialGlowQA/20261103/`.

## 1. Git / Unity 시작 상태

브랜치 `feat/shibuya-combat-mvp`, HEAD `4933b37a1e10380042981384bb92a4d356ce8107`.
staged 0, tracked 수정은 기존 `unity/unity.slnx` 1개, untracked 209개였다.
Unity 6000.3.20f1 / Pipeline 127.0.0.1:7800 ready / Play stopped.
ShibuyaCombatMVP clean / rootCount 7. 씬을 저장하거나 폐기하지 않았다.

AGENTS, CURRENT_HANDOFF, CURRENT_TASK, USER_VERIFIED_SETTINGS, 11-02 통합 handoff,
BLACK_FLASH_VFX, VFX_DIRECTION, V2/V3 보고서, reference README, UNITY_VALIDATION 및
실제 sampler/union/surface/profile/preview/validation 코드를 확인했다.
문서의 과거 상태보다 현재 로컬 파일을 우선했다.

`baseline.json`에 현재 Git 추적/비추적 파일 중 존재하는 1,613파일의 SHA-256,
`old-logs.json`에 기존 Logs 59,968파일의 크기·mtime,
`references.json`에 원본 레퍼런스 6파일의 SHA-256을 기록했다.
이전 작업의 1,615파일 집계와 현재 감사의 입력 집합을 같은 것으로 취급하지 않는다.

## 2. V2 D / V3 문제와 보존 방식

V3에서 확인한 실제 깊이와 시간 조정은 있었지만, 기본 획 조형이 유지되는 동안
실루엣이 가지 형태로 보이고 R이 기존 경계 안에서만 변화하는 한계가 있었다.
X 교차 자체를 없애는 목표로 바꾸지 않았다.

BASE는 `BlackFlashPairedPolishPreview(baseline, 3)`의 기존 경로를 그대로 호출한다.
0/12/25/55/90/130/180/240/300ms 비교에서 원본 V2 D와 0픽셀 차이였다.
기존 V2, V3, Blender/FBX/Shape Key/Shader/Data Asset은 수정하지 않았다.

새 Preview는 V2의 `Sample(age)`가 만든 Mesh와 MaterialPropertyBlock을 빌려
독립 PreviewRenderUtility에서 그린다. 샘플링·찢김·소거 계산은 복제하지 않았다.
G의 검정/Sharp 출력도 BASE와 25/55/130ms 모두 0픽셀 차이였다.
디버그 UI 보완 뒤 최종 촬영 32포즈와 최초 phase-001의 32포즈도 0픽셀 차이였다.

## 3. 레퍼런스에서 확인한 공간 표현

원본은 `_local_refs/videos/blackflash_refs/`에 그대로 둔다.

- `주팬퍼_흑섬.mp4`: 113.733초 / 30fps. 이번에는 1.20~1.70초 인접 프레임을 재확인했다.
  긴 대각 교차 뒤 다른 실루엣·가는 잔류·검은 점과 붉은 빛이 남는다.
  굵기·원근 크기·가림과 붉은 확산의 대비가 읽힌다. 연속 공격 구간을 단일 타격의 수명으로 간주하지 않는다.
- `로블_흑섬.mp4`: 20.467초 / 30fps. 1.50~2.23초의 검정/흰 강조 이후 검붉은 파열,
  흰 압력, 검은 연기와 잔류를 재확인했다. Manji/finisher와 일반 흑섬의 게임플레이를 동일시하지 않는다.
- 두 `0.25배속.mp4`도 실제 디코드한 개요 시트를 확인했다. 녹화 PTS를 원 게임 내부 시간으로 환산·확정하지 않는다.
- `흑섬_레이어.png`도 확인했다. 과거의 Main Black Mass 문구보다 최신 사용자의
  '여러 찢긴 파열 획' 방향을 우선한다. 인포그래픽을 잘라 게임 텍스처로 사용하지 않았다.

재확인 자료는 `reference-read/`에 있다. 원작의 내부 메시·셰이더·카메라 구현은 미확인이다.
프레임 디코드·이미지 분석과 인간의 실시간 연속 시청/청취 검수는 구분한다.

## 4. M — 획별 역할과 실제 이동 경로

5개 기존 Stroke를 유지한다. 새 Geometry나 획 수 증가는 없다.
각 획의 뿌리를 기준으로 강체 회전을 추가하고 작은 뿌리 이동만 허용했다.
원본 sampled mesh의 버텍스 간 거리와 생성·찢김·소거 시각은 유지된다.

|ID|역할|회전 경로 XYZ (도)|뿌리 이동 XYZ (m)|시차 / 경로 시간 (초)|
|---|---|---|---|---|
|0|주 파열|(12,-28,8)|(.08,.01,-.02)|0 / .13|
|1|교차·후방 파열|(-22,38,-18)|(-.035,.025,.08)|.007 / .16|
|2|짧은 전방 파열|(-38,-18,12)|(.02,.035,-.07)|.003 / .10|
|3|하단 교차 파열|(24,32,-15)|(.025,-.05,.04)|.012 / .13|
|4|뒤늦은 깊이 파열|(-28,-35,16)|(-.02,.04,-.065)|.018 / .16|

좌표계는 기본 X=타격 진행 축 / Y=위 / Z=깊이이며 기본 카메라는 -Z 쪽이다.
`SetImpactFrame(point, attackDirection, up)`으로 타격 좌표계를 설정할 수 있다.
카메라를 돌려도 월드 경로는 변하지 않는다. 실제 전투 이벤트에는 연결하지 않았다.

이동 강도 1, 뿌리 이동 상한 .14m.
정규화 경로 Curve는 (0,0)/(.22,.72)/(.52,1)/(1,.60)이며 빠르게 벌어진 뒤 일부 반동을 준다.
획마다 birth 이후 시차를 적용한다. 전체 효과 Scale이나 카메라 빌보드는 사용하지 않는다.
향후 사용자가 Curve를 바꾸면 반동/유지 비율도 변경할 수 있다.

## 5. 실제 깊이 / 가림 / 투영 크기

고정 카메라의 실제 가시 마스크와 획 하나만 그린 마스크를 같은 시각에 비교했다.
visibleFraction은 '다른 획과 함께 있을 때 보이는 불투명 픽셀 / 단독 불투명 픽셀'이다.
본래 소거·기울기·두께 변화와 가림을 구분하기 위한 지표이며 미술 점수는 아니다.

|M 뒤쪽 획 1번|50ms|100ms|175ms|
|---|---:|---:|---:|
|가시 비율|67.26%|82.12%|100.00%|

가려졌다가 드러나는 현상이 실제 픽셀로 확인됐다. 단독 표본이 충분히 남은 조건에서 검사했다.
동일 시각 BASE의 50ms 가시 비율은 약99.9%였다.

55ms에서 BASE 대비 M의 끝점 Z 변화 범위는 -1.298~+1.572m였다.
이 값은 메시가 길어졌다는 뜻이 아니라, 같은 길이의 획을 뿌리 주위로 회전시킨 끝점 차이다.
50ms 카메라 tip depth는 BASE 약10.05~12.75m, M 약9.18~13.37m로 전후 차이가 벌어졌다.

50ms의 투영 너비×높이 예:
- 주 파열: BASE180×109 → M136×146px.
- 교차 파열: BASE111×28 → M74×46px.
- 전방 파열: BASE78×113 → M77×49px.

투영 차이에는 원근뿐 아니라 획 회전의 영향도 있다. 이를 순수한 원근 확대량이라고 표현하지 않는다.
`analysis-001/spatial.json`에 0~200ms를 120Hz로 샘플한 위치·끝점·깊이·가시 비율·크기가 있다.

관찰상 BASE보다 움직임과 교차 변화는 커졌지만, 일부 각도에는 가지/창 같은 인상이 남는다.
정면55ms 검정 면적은 BASE5,007 → M4,225px로 약15.6% 감소했다.
실제 길이·폭은 유지해도 투영 면적은 달라지므로 M이 항상 더 묵직하다고 단정하지 않는다.

## 6. G — Sharp Rim + Soft Glow

기존 Sharp Union Shader를 그대로 사용한다. V3 R의 색상 역산 방식을 재사용하지 않는다.
기존 surface shader가 출력한 가시 union/Pair ID/깊이 마스크를 직접 사용한다.

1. 기존 scene + visibility 렌더.
2. 기존 Sharp Rim 합성.
3. 가시 검정 union에서 13탭 수평 Gaussian 확산.
4. 13탭 수직 확산. 강도와 가장 가까운 유효 source depth는 별도로 전달.
5. 검정 내부와 더 앞쪽 occluder를 제외하고 원래 Sharp 결과에 붉은 후광을 더함.

일반 Bloom에 의존하지 않으며 URP Asset/Global Volume은 수정하지 않았다.
원본 sharp를 흐리지 않고 외부에 새로운 support를 만든다.
획별 ID와 age에 따른 에너지 차이로 일부 구간의 후광이 더 강해진다.
획마다 후광을 여러 번 가산하는 대신 최종 가시 union에서 한 번 합성해 중첩을 제한한다.

기본 Data Asset:
- 후광 반경19px(480px 기준, 해상도 비례).
- 후광 밝기1.25 / 거리 감쇠2.2 / 획별 국소 차이.45.
- 초기 점화 강도.35 / 감쇠 시간.075초.
- 소스가 없으면 후광도 즉시 사라진다. 별도 잔류 수명이나 과거 프레임 누적은 없다.

55ms에서 Sharp가 없던 위치의 새 후광은22,493px였다(후광 red>12/255 기준).
정면55ms 검정은 BASE와 G가 똑같이5,007px이고, 붉은 표시 면적은3,761→9,620px였다.
이는 soft halo의 확장이지 파열 geometry 확대가 아니다. 수치상 픽셀 증가는 미술적 합격 기준이 아니다.

## 7. 내부 접합부 / 깊이 처리

25/55/130/180ms의 G/MG 모두 불투명 검정 내부의 붉은 접합선0px / 후광0px였다.
G의 Sharp 단독 출력은 원본과 동일했다. Glow OFF의 합성도 BASE와0px 차이였다.

새 후광을 대상으로 한 전경 fixture 검사:
- 앞쪽 물체 내부의 후광:0px.
- 뒤쪽 배경에서 허용된 후광:1,216px.

Gaussian은 screen-space 확산이다. source depth를 평균하지 않고 유효 source의 최솟값을 전달해
뒤쪽 효과가 앞쪽 물체 안에 합성되는 것을 막는다.
여러 깊이의 광원이 한 blur 영역에 섞인 상황의 정확한 광전달/체적 가림을 푸는 방식은 아니다.
모든 실제 캐릭터·아주 좁은 틈·극단적 근접 카메라의 안전성을 검증했다고 확대하지 않는다.
QA fixture와 도로 대리물 캡처 범위의 확인이다.

## 8. MG 결합 결과

MG 검정 출력은 M과25/55/90/130ms 모두0px 차이였다. G가 M의 위치·형상·소거를 바꾸지 않는다.
Sharp와 Soft는 매번 같은 현재 가시 마스크에서 만들어져 움직임·찢김을 따라간다.

G의 시각적 차이는 V3 R보다 명확하게 보인다. M의 깊이 변화와 MG 후광도 영상 프레임에서 구분된다.
그러나 MG가 무조건 더 좋은 흑섬이라고 판정하지 않는다.
특히 M의 일부 측면/후면은 여전히 가지 형태이며, MG 도로 구도에서는 세로 획이
캐릭터 상체·하체를 크게 덮는 순간이 있다. 깊이 움직임을 더 키워 문제를 가리지 않는다.

## 9. 후보별 원속도 비교

`capture-001/videos/`에29개 MP4를 생성했다. 모두 ffprobe와 실제 디코드로 확인했다.
원본 PNG/JSON/phase/기존 영상은 덮어쓰지 않았다.

주요 파일:
- `BASE-M-G-MG-1x.mp4`, `BASE-M-G-MG-four-loops.mp4`.
- `BASE-vs-M-1x.mp4`, `BASE-vs-G-1x.mp4`, `BASE-vs-MG-1x.mp4`.
- `M-vs-MG-1x.mp4`, `G-vs-MG-1x.mp4`.
- `M-four-loops.mp4`, `G-four-loops.mp4`, `MG-four-loops.mp4`.
- `MG-0.5x.mp4`.
- `BASE-vs-M-side-1x.mp4`.
- `Sharp-vs-Sharp-and-Glow-close-1x.mp4`(동일 M geometry, Glow OFF/ON, 확대만 하고 속도는1x).
- `MG-soft-glow-only-1x.mp4`.
- `M-depth-motion-debug-1x.mp4`(계측 데이터가 있는 최초200ms의 ID/끝점 경로/깊이/가시율).

원속도는 effect age를1/60초씩 증가시킨 오프라인 Unity GPU 샘플이다.
단일 이벤트 영상1초/60프레임, 반복 영상4초/240프레임,0.5배속2초/120프레임이다.
이는 실제 Play Mode GPU60fps 유지나 오디오 포함 실플레이 녹화가 아니다.
실제 카메라·배경·해상도·시드/타격점은 후보 간 동일하게 유지했다.

`comparisons/all-times.png`는12/25/55/90/130/180/240/300ms의4후보 비교다.
`all-55ms.png`, 후보별 `*-five-views.png`, 디코드된 영상 시트도 제공한다.
최초 디코드 시트는 가로로 붙인 영상을 정사각 칸에 맞춰 압축한 한계가 있어,
이를 삭제하지 않고 종횡비를 유지한 `decoded-aspect-*.png`를 추가했다. 형태 판단에는 후자를 사용한다.

## 10. 카메라 회전 결과

- `M-animated-orbit-1x.mp4`, `MG-animated-orbit-1x.mp4`: 2초 동안360도 회전하며,
  각0.5초 구간에 원속도 파열을 반복한다. age와 카메라가 모두 변하는 검사다.
- `MG-peak-360.mp4`: age55ms를 고정하고3도씩120프레임 회전한다.
- 고정 측면 원속도 영상도 별도 제공해 움직임을 카메라 회전과 구분한다.

Peak 회전의 최소 검정3,572px / 빨강6,230px, 경계 잘림0프레임.
인접3도 샘플의 면적 최대 변화는 검정약4.57%, 빨강약6.95%였다.
효과 소실은 없었으나 이 지표만으로 완전 무깜빡임이나 시각 승인을 주장하지 않는다.
원속도4후보의 전체60프레임에서도 검정/빨강 판정 영역의 화면 경계 잘림은0프레임이었다.

## 11. 도로·캐릭터 구도

`BASE-vs-MG-context-1x.mp4`, 각 단독 context 영상에 기존 QA 도로·블록 대리물을 사용했다.
기존 ShibuyaCombatMVP Scene/Prefab을 수정하거나 실제 전투를 실행한 자료가 아니다.
카메라 거리6.5/FOV60의 기존 대리물 구도와 단독11.5/FOV40 구도를 구분한다.
캐릭터와 가림 관계가 생기고 후광은 더 잘 읽히지만, M의 세로 방향 획은 사람을 크게 가릴 수 있다.
이는 사용자 직접 검수할 가독성 위험으로 남긴다.

## 12. 소멸감 / 검붉은 동시성

기존 birth/Peak/tear/erosion/end 데이터와 sample 알고리즘은 그대로다.
강체 경로는 획별 변형 뒤에 적용하며 획의 기본 길이·폭을 늘리지 않는다.
초기0/1/7ms 샘플에서 검정과 Sharp가 함께 보였다.
0.38초에는 후광을 포함한 가시 효과가 없다.
60Hz 전체 영상의 마지막 가시 표본은4후보 모두266.7ms였다.
같은 시간에 끝나도 투영과 가림 때문에 눈에 보이는 세부 조각은 달라질 수 있다.
굵은 파열→가는 잔류 구조 전면 재제작은 이번에 하지 않았다.

## 13. 새 파일 / QA 메뉴 / 한국어 Inspector

메뉴: **JJK Game → 시부야 PASS4H → 흑섬 Spatial Burst & Soft Glow R&D**.
Play Mode가 필요 없다. 창을 열어도 실제 전투 기본 VFX는 바뀌지 않는다.

BASE/M/G/MG, 전체/검정/Sharp/Soft/가시 마스크, 후광ON/OFF,
1x/.5x/반복/age 고정·슬라이더,5시점/드래그 회전/Peak고정360도,
도로 대리물/밝은·어두운 배경, ID·깊이·최근 경로 디버그를 제공한다.
자원 정리 버튼은 해제 상태를 유지하고 재생/다시 읽기로 재개한다. 창 종료도 자원을 해제한다.

새15파일(아래6개 Unity 파일의 `.meta`6개 및 폴더`.meta`1개 포함):

|파일|역할|
|---|---|
|`unity/Assets/Shibuya/Editor/BlackFlashSpatialGlow/BlackFlashSpatialGlowProfile.cs`|새 QA 데이터와 한국어 CustomEditor/Drawer|
|같은 폴더 `BlackFlashSpatialGlowPreview.cs`|기존 샘플러 재사용, 타격 좌표계 경로·마스크·후광 합성|
|같은 폴더 `BlackFlashSpatialGlow.shader`|수평/수직 확산·깊이 제한 합성|
|같은 폴더 `BlackFlashSpatialGlowWindow.cs`|독립 비교 UI·경로 디버그·해제|
|같은 폴더 `BlackFlashSpatialGlowValidation.cs`|targeted QA·계측·촬영|
|같은 폴더 `BlackFlash Spatial Glow QA.asset`|V2 원본 참조와 새 조절값|
|`tools/blackflash_spatial_glow_evidence.py`|영상/비교/계측/디버그/XML 사본 제작|
|이 보고서|기술·시각·보존 결과와 한계|

Inspector는 SerializedProperty 기반으로 Undo/객체 선택/Curve/색상/foldout을 유지한다.
5개 경로는 기존5획과 일대일이며 역할·회전·뿌리 이동·시차·지속시간을 한글로 표시한다.
이동Curve/강도/뿌리 상한/후광 반경·밝기·감쇠·국소 차이·점화/배경 색을 조절할 수 있다.
기존 Combat Profile이나 V2의 잠금값을 중복 설정으로 덮지 않는다.

## 14. 렌더 비용 / 리소스

코드상 렌더 구조(URP 내부 추가 패스는 제외):

|후보|scene 렌더|fullscreen 합성|직접 사용 RT|480px ARGBHalf RT 메모리|
|---|---:|---:|---:|---:|
|BASE|2|1|V2 3개|약5.27MiB|
|M|2|2(Sharp+후광OFF 복사)|새4개|약7.03MiB|
|G/MG|2|4(Sharp+가로Blur+세로Blur+합성)|새6개|약10.55MiB|

후광 Shader는3 Pass, 기존 surface/union Shader는 그대로다.
Blur는 화면 픽셀당 가로13+세로13탭이며 최종 합성이 별도다.
V3 R처럼 현재/이전 rim을 얻기 위해 scene을6번 다시 그리지 않는다.
그러나 이 구조 비교로 실제 GPU가 더 빠르다고 단정하지 않는다.
실제 Draw Call/GPU 시간/FPS는 측정하지 않았다. 활성 Stroke5개의 원본 geometry를2회 그리는 것이
기본 제출 구조지만 URP 내부 제출까지 포함한 실제 draw-call 계수와 혼동하지 않는다.

QA adapter가 샘플러와 자신의 PreviewRenderUtility를 함께 소유하므로 CPU/native 객체 비용도 있다.
전투용 최종 구현이나 최적화 완료라고 보장하지 않는다.
ReadPixels용 임시RT와 URP depth/normal/SSAO 공유 풀은 위 메모리에서 제외했다.

240/480/720 해상도의 G 후광 정규화 면적은 .11649/.11588/.11562로 약0.76% 범위였다.
반경을 출력 높이에 비례시켜 해상도별 폭이 과도하게 달라지는 문제를 제한했다.
예열 뒤3회 재생·정리: Mesh1→1, Material101→101, Renderer75→75, RT52→52.
Spatial owned RT는 모두 해제됐다. 객체 생성은 초기화/크기변경에서 하고 매 프레임 새 Material/Mesh를 만들지 않는다.
다만 기존 sampler의 CPU BakeMesh/배열 작업은 재사용하므로 매 프레임 GC0을 주장하지 않는다.

## 15. 기술 검사 / 실패 이력

13개 단일 실행:
참조·Shader·한글 직렬화 / BASE 픽셀 동등 / G 검정·Sharp 불변 /
독립 월드 경로 / 강체 치수·수명 보존 / 타격 좌표계·카메라 독립 /
외곽 밖 후광 / 검정 내부·접합부 / 전경·배경 / 동시 생성·종료 /
다각도·고정age 회전 / 해상도·배경 / 반복·리소스.

별도3개는 M=MG 검정 출력, Glow OFF 원본 복귀, 해상도별 정규화 면적이다.
별도1개는 실제 뒤쪽 획의 가림→재노출이다. 총17개 고유 검사다.
이번 범위에서 기능 검사 FAIL은 없었다. 기존 V3 냉간RT FAIL·모든 이전 실패 기록은 그대로 남아 있다.
보존 감사 도구의 첫 UTF-8 파일 읽기에서 OS 기본 cp949 디코드 오류가 나서,
UTF-8을 명시해 재실행했다. 파일 쓰기 이전의 도구 오류이며 Unity 검사 FAIL에 합산하지 않는다.

최종 C#/새 Shader 컴파일 정상, Console 실제 오류0 / 기존 컴파일 경고3.
기존 F0/F1 테스트의 CS0108/CS0252가 recompile 때 재출력됐다. 새 VFX 경고가 아니다.
초기 Input Manager 경고와 버퍼 누적13 WARN은 최종 Console3 WARN과 구분한다.
Console을 지우거나 기존 경고를 수정하지 않았다.

## 16. 기존 자산 / 로컬 자료 보호

기존1,613파일 SHA-256 동일. 원본 레퍼런스6파일 SHA-256 동일.
기존QA59,968파일 중 삭제0이며 자동 shadercompiler 로그1개만 갱신됐다.
QA 원본 전체의 content hash를 검사했다고 확대하지 않고, QA는 크기/mtime 비교임을 명시한다.
상세 경로는 `audit-final.json`을 따른다.

실제 REV1, V2 D, V3 전 후보와 과거 R&D, Gojo/VFX/Domain, PASS4G,
Scene/Prefab/Packages/ProjectSettings, USER VERIFIED 문서는 수정하지 않았다.
AutoTick/PlayUnfocused/프레임률/Time.timeScale 변경, Play Mode 진입, 포커스 강제 전환,
패키지 설치, 실제 전투 이벤트 연결이 없다. 다른 레이어/카메라/오디오 구현도 하지 않았다.

## 17. 최종 Git 상태

브랜치/HEAD 유지. staged0 / 기존 tracked 수정 `.slnx`1개.
신규15개를 포함해 untracked224개를 보존한다. QA/영상/원본 레퍼런스는 ignored 로컬 자료다.
`.slnx` SHA-256은 시작과 끝이 동일하다:
`738a77e1525b1ae38053bff206c8fd54ccff3500759ae0c9c201512188171b71`.
새 meta/GUID 누락·미해결 참조·중복 없음. `git diff --check` 정상.
staging/commit/push/fetch/merge/reset/clean/restore/branch/worktree 생성 없음.

## 18. 사용자 검수 / Q1~Q7

먼저 BASE↔M(정면·측면·고정 카메라), BASE↔G를 본 다음 MG를 비교한다.
0.5배속/고정 Peak 회전만으로 원속도 타격감을 승인하지 않는다.
검수 메뉴에서 후광을 껐다 켜고, 도로 구도에서 캐릭터 가림과 붉은 면적이 적절한지 확인한다.
M의 반동이 공간 파열로 읽히는지 아니면 획을 접었다 펴는 인상인지도 직접 판단해야 한다.

|질문|기술적으로 확인된 사실|시각 관찰 / 미확인|
|---|---|---|
|Q1 공간을 찢고 지나가는가?|획별3D 강체 경로·깊이 차이와 회전 독립 확인|BASE보다 변화는 크다. 일부 가지/창 인상은 남아 최종 감각은 미확정|
|Q2 원속도 가림·크기 변화가 읽히는가?|뒤쪽 획 가시율67→82→100%, 고정 카메라 투영 차이 확인|영상 프레임에서 교차·분리가 보인다. 정상 속도에서의 직관성은 사용자 검수 필요|
|Q3 Sharp+Soft가 되는가?|Sharp 원본0px 차이, 기존 경계 밖 후광 확인|V3 R보다 후광 차이가 분명하다. 레퍼런스와 같은 최종 표현이라고 단정하지 않음|
|Q4 검정·접합선·전경 문제는 없는가?|검정 내부0px, 접합선0px, 전경 fixture0px|모든 실제 캐릭터·근접·혼합 깊이를 검증한 것은 아님. 체적 광전달도 아님|
|Q5 MG가 더 짜릿한가?|움직임과 후광이 각각 분리돼 작동하고 함께 추종|강조는 커졌지만 캐릭터를 크게 가리는 순간이 있어 최종 타격감은 미확정|
|Q6 결합이 단독보다 좋은가?|동일 M에 후광만 ON/OFF 비교 가능|G의 차이가 가장 명확하다. M의 일부 투영은 손익이 있어 MG 자동 선택하지 않음|
|Q7 다음 단계로 가능한가?|비교 가능한 기술 기반·증거·보존 확인|먼저 사용자 M/G 선택을 권장. 승인 후에 굵은→가는 잔류와 최소 임팩트 합성 범위를 합의|

**CODEX VALIDATED는 위 targeted 기술 범위에 한정한다. 시각 품질은 USER VERIFIED 대기다.**
실제 REV1 교체·새 레이어 구현·Git 저장 없이 여기서 멈춘다.
