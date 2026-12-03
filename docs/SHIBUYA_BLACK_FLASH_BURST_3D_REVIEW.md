# PASS 4H — 3D L2 파열 버스트 애니메이션 R&D

2026-11-02 / LOCAL UNCOMMITTED / **CODEX VALIDATED(targeted 기술 범위)** /
**PENDING USER VISUAL REVIEW**.

## 1. 현재 Git·Unity 상태와 중단 지점

- 브랜치 `feat/shibuya-combat-mvp`, HEAD `4933b37a1e10380042981384bb92a4d356ce8107` 유지.
- 재개 시 새 Burst 구현은 없었고 지시문을 읽은 단계였다. 이전 정적 후보 신규16개와 기존 `unity/unity.slnx` 수정1개를 먼저 보존했다.
- Unity 6000.3.20f1 / Pipeline 127.0.0.1:7800. 시작·종료 모두 Play stopped, compiling false.
- 기존 `ShibuyaCombatMVP`는 clean, rootCount7 유지. 씬을 저장·교체하지 않았다.
- 신규 QA는 Edit Mode Preview Scene에서 실행한다. Editor focus, Play 전환, Computer Use, 패키지 설치를 하지 않았다.

## 2. 참고 자료와 원본 시간 흐름

AGENTS, CURRENT_HANDOFF, CURRENT_TASK, USER_VERIFIED_SETTINGS, 통합 handoff,
BLACK_FLASH_VFX, Art-Directed Core/Temporal Assessment/Temporal Shape R&D 및
직전 Peak Mass 3D 보고서·소스·기존 원화를 확인했다. 과거 문서의 당시
LOCAL UNCOMMITTED 기록과 현재 Git 상태를 혼동하지 않는다.

`_local_refs/videos/blackflash_refs/로블_흑섬.mp4`의 Manji 구간을 다시 디코드해
시간순 표본으로 확인했다. 사람이 연속 원속도 시청한 것과 동등한 지각 검수라고
주장하지 않는다. 기존 인접 프레임 기록과 대조한 녹화 PTS 흐름은 다음과 같다.

| 녹화 시각 | 관찰 |
|---|---|
|1.500~1.533초|검정 우세·붉은 접촉점|
|1.567~1.600초|고대비 백색/흑백 화면과 검은 파열 실루엣|
|1.633~1.800초|붉은 장면 강조, 큰 검은 형상과 방전 전개|
|1.833초 이후|전장 색 복귀, 본체 약화와 연기·분절 방전 잔류|
|약2.1초 이후|크게 연결된 검은 형상보다 작은 잔류가 주로 남음|

이는 30fps 녹화본의 화면 관찰이다. 원작 내부 메시 구성, 정확한 시뮬레이션
프레임·조작 복귀 시간·원본 이펙트 수명을 확정하지 않는다. 사용자 지시문의
9.57초/0.25배속/f94~168 캡처는 이번에 별도 파일로 확인하지 않았으며, 그 프레임
번호를 로컬20.467초 영상이나 게임 내부 시간으로 환산하지 않았다.

화면 반전은 검은 실루엣의 순간 대비와 규모를 강하게 강조한다. 붉은 색조 복귀와
카메라 변화도 본체의 확장 인상에 영향을 주므로 전부 메시 성장으로 해석하지 않는다.
이번 QA에는 화면 반전·카메라 충격·음향을 넣지 않았다.

## 3. 정적 후보와 다른 제작 방향

기존 정적 `.blend`/Python/FBX를 수정하거나 새 후보의 Peak로 재사용하지 않았다.
새 원본은 비대칭 먹물 외곽을 가진 다섯 주요 부분과 세 작은 분리 부분으로 구성한다.
각 부분의 앞뒤 면은 비평행으로 휘고 두께·깊이가 다르며, 모든 부분에 Birth 기반
형상과 `Peak`/`Tear` Shape Key가 있다. 원화 카드를 여러 장 세운 구조가 아니다.

생성 알고리즘은 원화 픽셀 추출/돌출, 무작위 방사형 가지, 구체 코어 또는 기존
33획 그래프를 사용하지 않는다. 외곽은 직접 작성한 불규칙 윤곽으로 설계했다.
다만 일부 뾰족한 외곽이 반복되어 톱니·가시처럼 읽히는 미술적 위험은 남는다.

## 4. Blender·FBX·Unity 애니메이션 전달

- Blender 5.2.1 LTS, `tools/blackflash_rupture_burst_3d.py`로 재현.
- `tools/BlackFlashBurst3D.blend`에 원본 메시·Shape Key와 참조용 가중치 키프레임을 저장.
- 별도 `BlackFlashBurst3D.fbx`에 Basis/Peak/Tear 변형 데이터를 export.
- `use_mesh_modifiers=False`로 Shape Key를 보존했다. FBX baked AnimationClip은 사용하지 않는다.
- Unity는 `importBlendShapes=true`, `importAnimation=false`, `weldVertices=false`, material import None, collider 없음으로 새 FBX만 import한다.
- Unity 프로필의 곡선이 변형 가중치와 조각 이동·침식을 제어한다. Blender 타임라인이나 FBX AnimationClip을 그대로 재생한다고 설명하지 않는다.
- 8개 변형 부분 / 1,931정점 / 3,780삼각형. 각 부분의 Peak/Tear 데이터가 실제로 들어온 것을 확인했다.
- Blender에서 nonmanifold edge0. export 성공. 기본 브러시 재질의 상대경로 경고와 사용자 썸네일 저장 실패는 있었지만 .blend/FBX는 저장됐으며 외부 경로 설정을 바꾸지 않았다.

**Edit Mode 출력 보완:** 같은 Editor frame 안에서 여러 시각을 연속 렌더하면 GPU
skin 결과가 이전 표본을 재사용하는 문제가 있었다. 따라서 QA에서는 실제 imported
SkinnedMeshRenderer의 Morph를 `BakeMesh`하여 부분당 한 개의 재사용 Mesh에 반영한다.
이후 MeshRenderer가 정확한 시각의 표면을 렌더한다. 메시 객체8개는 생성 때 한 번
할당하고 계속 갱신하며 Dispose한다. 세 개의 정적 메시를 교체하는 우회가 아니다.
본게임 GPU 스키닝이나 성능까지 검증한 것으로 확대하지 않는다.

## 5. Birth / Peak / Breakup 구조

| 시각·단계 | 실제 처리 |
|---|---|
|0~55ms Birth|부분별 비등방 압축·접힘 상태에서 imported Peak 변형으로 빠르게 벌어짐. root scale은 항상1|
|45ms부터 Tear|Peak 도달과 일부 겹쳐 Tear 변형·내부 균열이 진행. 큰 형상을 오래 고정하는 hold를 두지 않음|
|160~340ms Breakup|각 부분의 pivot이 실제로 이동·회전하고 표면이 국소 침식으로 끊김|
|340ms 이후|객체 비활성화·가중치/이동 초기화. 이전 자세 누적 없이 재생 가능|

0.34초는 QA의 출발값이며 원본에서 정확히 추출한 고정 수명이 아니다.
Birth/tear/breakup 곡선과 시작·Peak·찢김·해체·종료 시각은 독립적으로 조절한다.
전체 Alpha Fade는 사용하지 않는다. 부분 소거는 안정적인 원본 UV를 따라 움직이며
같은 표면의 일부를 clip한다. 조각도 실제 좌표로 분리된다.

부분들은 처음부터 독립된 메시이며 초기에는 겹쳐 연결된 덩어리처럼 보인다.
Shape Key가 실시간으로 토폴로지를 절단하는 것은 아니다. 연결성 붕괴는 겹침 해제,
부분 이동과 균열·침식을 조합한 표현이다. L5 먼지/연기 시스템은 구현하지 않았다.

## 6. 신규 파일·설정

다음16개 비무시 신규 파일을 추가했다. 기존 미커밋16개는 변경하지 않았다.

- `tools/blackflash_rupture_burst_3d.py`
- `tools/BlackFlashBurst3D.blend`
- `unity/Assets/Shibuya/Editor/BlackFlashBurst3D.meta`
- `unity/Assets/Shibuya/Editor/BlackFlashBurst3D/BlackFlashBurst3D.fbx` + `.meta`
- `unity/Assets/Shibuya/Editor/BlackFlashBurst3D/BlackFlashBurst3D.shader` + `.meta`
- `unity/Assets/Shibuya/Editor/BlackFlashBurst3D/BlackFlashBurst3DProfile.cs` + `.meta`
- `unity/Assets/Shibuya/Editor/BlackFlashBurst3D/BlackFlashBurst3DPreview.cs` + `.meta`
- `unity/Assets/Shibuya/Editor/BlackFlashBurst3D/BlackFlashBurst3DValidation.cs` + `.meta`
- `unity/Assets/Shibuya/Editor/BlackFlashBurst3D/BlackFlashBurst3D QA.asset` + `.meta`
- 이 보고서.

프로필은 한국어 SerializedProperty Inspector를 제공한다. 모델/Shader, 단계별 시각과
곡선, 균열 폭·침식 빈도, 검정/기술용 붉은색/배경, 카메라 거리·FOV, 반복 간격,
조각별 분리 이동·회전·탄생 지연을 편집할 수 있다. 기존 Data Asset과 값은 수정하지 않는다.

## 7. QA 메뉴·직접 검수

**JJK Game → 시부야 PASS4H → 흑섬 3D 파열 애니메이션 R&D**.

1. Play 없이 메뉴를 연다. 비교 대상을 새 3D 파열로 선택한다.
2. `처음부터 재생`, 반복 ON/OFF와 속도1.0/0.5를 비교한다.
3. 정지 버튼 또는 시각 슬라이더로 Birth .012 / Peak .055 / Tear .13 / Breakup .24를 확인한다.
4. `Peak 고정 (공간성 검수)` 후 정면/45도/측면/후면/상단 또는 드래그·자동 회전으로 관찰한다.
5. 움직임 검수는 카메라 회전을 끄고 진행한다. 두 검사를 혼동하지 않는다.
6. 기존 2D L2 / 이전 정적3D / REV1도 같은 창에서 선택 가능하다. 이전 정적 후보만 항상 정적이다.
7. `기술용 붉은 경계`는 새 후보에서만 작동하며 기본OFF. 최종 L3가 아니다.
8. 프로필 편집 후 `설정 다시 읽기`, 종료 시 `임시 자원 정리` 또는 창 닫기를 사용한다.

실제 Windows UI/마우스 검수는 하지 않았다. 해당 창이 사용하는 렌더·시간 샘플링
경로를 Pipeline으로 실행해 검증했다. 최종 조작·시각 만족도는 사용자에게 남긴다.

## 8. 공간성·비교 이미지

최종 자료: `unity/Logs/ShibuyaPass4HBurst3DQA/20261102/run-002/`.

`comparisons/{front,diagonal,side,rear,top}_2D-static-animated-REV1.png`
열 순서는 **기존2D / 이전 정적3D / 새 파열의 Peak / REV1**이다.
카메라8m·FOV40·배경·원점은 동일하다. 새 Peak .055초, 2D .06초, REV1 .15초로 각
검수 포즈를 선택했으며 정확한 동일 화면 면적 실험은 아니다. REV1은 기존 전체
레이어이며 nominal4m 정규화 QA이므로 새 L2-only와 구성도 다르다.

480×480 / RGB<35인 새 Peak 검은 픽셀: 정면28,675 / 45도33,623 /
측면27,448 / 후면29,758 / 상단28,159. 다섯 방향에서 사라지지 않았다는 기술 근거이며
입체감·미술 품질의 점수는 아니다. 측면/상단에서 부분들이 겹쳐 판처럼 읽힐 가능성은 남는다.

## 9. 시간순 이미지·영상

- `comparisons/birth-peak-tear-breakup-sequence.png`: .012/.025/.055/.09/.13/.18/.24/.30초 순서.
- `videos/animated-front-1x-four-loops.mp4`: 고정 정면 원속도4회 반복.
- `videos/animated-{front,side,top}-1x.mp4`: 고정 카메라에서 새 애니메이션.
- `videos/animated-{front,side,top}-0.5x.mp4`: 같은 애니메이션의 느린 재생.
- `videos/peak-held-orbit-4s.mp4`: 애니메이션 Peak 고정, 카메라만360도 회전.
- `technical-edge.png`, `erosion-off.png`, `erosion-on.png`: 기술 표현 격리.

움직임 영상은 실제 Unity GPU가 각60Hz 시각 표본을 렌더한480×480 자료이며 앞에
.12초 대기를 둔다. 0.5배속은 표본 유지 시간을 늘렸고 광학 보간을 사용하지 않는다.
이는 설계한 시간에 맞춘 오프라인 영상이며 실제 게임60fps 성능 녹화가 아니다.
Peak 회전은120개 정지 렌더를30fps/4초로 구성했다. 정적 조형 회전과 실제 변형을
서로 다른 영상으로 명확히 나눴다. 원본 소리·화면 반전·카메라 흔들림은 없다.

시간순 출력에서는 작은 압축 형상이 넓어지고, .09~.13초부터 중심에 틈과 서로
다른 방향의 휨이 생긴다. .18~.24초에는 갈라진 부분이 이동하고 .30초에는 소수
잔류만 남는다. 느린 재생에서는 이 과정과 각진 면·구멍의 변화가 더 잘 드러난다.
원속도에서 충분히 충격적인지, 물체가 아니라 파열로 느껴지는지는 USER VERIFIED 대기다.

## 10. 개선점·남는 미술 문제

기술적으로는 이전 정적 후보의 scale/fade 재생과 다르다. 새로운 형상에 실제 Morph,
부분 이동·회전·국소 소거가 있으며 모델 교체 없이 연속적으로 진행한다. 이전의
큰 X자 날개 포즈를 그대로 가져오지 않았고, 내부 연결성이 짧은 시간에 무너진다.

그러나 외곽이 원화보다 거칠고 톱니처럼 반복되는 부분이 있으며, 일부 큰 부분은
칼날·판 조각·구부러진 뿔로 해석될 수 있다. Birth도 벌어짐이 주요 동작이므로
그 자체가 충분한 폭발감을 준다고 자동 판정하지 않는다. 원화의 섬세한 먹물 꼬리,
불규칙한 미세 윤곽과 L3의 완성형 미술 표현은 부족하다. 기존 원화보다 전반적으로
좋아졌다는 결론이나 최종 시각 합격은 내리지 않는다.

붉은 기술 표현은 변형된 표면의 시선각 경계와 동일 침식·균열 경계를 강조한다.
다른 위치에 붉은 판을 띄우지 않지만, 사용자 목표의 넓고 불규칙한 최종 L3를
완성했다거나 모든 외곽을 정확히 추출했다고 설명하지 않는다.

## 11. 실제 수치·검증 이력

| 실행 | 결과 | 해석 |
|---|---|---|
|compile-001|CS0102|새 검증 코드의 Metric 타입/메서드 이름 충돌. 타입만 MetricData로 수정|
|run-001|단일6 PASS/0 FAIL|CPU 변형·import·정리 등은 통과. 이후 동일 프레임 GPU skin 갱신 문제를 발견했으므로 최종 시각 자료로 사용하지 않음|
|**run-002**|**단일7 PASS / 0 FAIL / 0 SKIP**|추가 GPU Birth/Peak/Tear 변화 검사를 포함해 실제 화면 출력과 정리 검증|

기존 첫 결과를 실패 없었던 최종 성공으로 포장하지 않는다. 원본 JSON/영상 캡처와
수정 전 코드 사본을 보존했다. 같은 사례를 합산한13 PASS로 표현하지 않는다.

최종 수치:

- Birth .006→Peak .055초 실제 베이크 정점 RMS 이동 **0.7157m**.
- Peak→Tear .13초 실제 정점 RMS 이동 **0.2150m**.
- 하나의 uniform scale+translation으로 맞춘 뒤에도 잔차 RMS **0.3752m**. 단순 root scale로 같은 변화가 되지 않는다.
- GPU 검정 면적 .006→.055초 **5,540→28,689px** (침식OFF), Peak→Tear에서 **12,117px** 변화.
- .26초 분리 pivot 이동 최대 **0.3903m**. 이는 해당 표본의 값이며 전체 구간의 최대값이라고 확대하지 않는다.
- 같은 .24초/형상에서 침식OFF **31,282px**, ON **23,964px**. 알파 전체 fade 대신 부분 표면 제거 확인.
- 재생 초기화 후 Peak 정점 RMS 차이 **0m**.
- 5회 생성·재생·비교·정리 후 소유 sampled Mesh/Material/root0, Preview Scene·전체 native Mesh 수 기준 복귀.
- 원래 씬 clean/root7, Time.timeScale1 유지.

최종 컴파일 실패false, 새 Shader 오류0. Console ground truth 오류0/경고3은 기존
PASS4F 테스트 경고다. 누적 버퍼 오류28/경고17/로그5는 과거 도구·검증 오류와 이번
compile-001 등을 포함하며 `console-history.json`에 보존했다. Console을 지우지 않았다.
기존 전투 전체 회귀나 PASS4A 과거 미해결18건을 해결한 것으로 처리하지 않는다.

## 12. 기존 파일·QA 보호와 최종 Git

시작 시 기존 tracked/untracked/레퍼런스 **1,423개 SHA-256 불변**, 기존 관련 QA
**12,023개 크기·mtime 불변**. 이는 QA 영상 전체의 새 SHA 검사라는 뜻은 아니다.
기존 정적 후보16개, REV1, 2D 원화·L2/L3, Gojo/Domain/F 아우라, 전투 계산·Zone,
Scene/Prefab/Packages/ProjectSettings와 사용자 `.slnx`를 변경하지 않았다.

`.slnx` SHA-256: `738a77e1525b1ae38053bff206c8fd54ccff3500759ae0c9c201512188171b71`.

최종 staged0 / 기존 tracked modified1 / untracked32개(기존16+이번16).
HEAD·브랜치 동일. commit/push/reset/restore/clean/merge/rebase/worktree/branch 생성 없음.

## 13. 질문에 대한 답과 종료

**실제 생성·변형·찢김·분리·소거가 진행되는 3D 파열 애니메이션을 구현했다.**
다만 이는 정점·조각·국소 표면 소거가 실제로 변한다는 기술적 답이다. 원속도에서
검은 물체가 아니라 원작의 주력 파열로 읽히는지, 날개/가시/판 인상이 충분히
줄었는지, 스냅감과 형태 연속성이 적절한지는 아직 사용자 미술 검수가 필요하다.
시각적 완성이나 USER VERIFIED를 선언하지 않는다. 자료 제공 후 추가 구현·본게임
교체·후속 PASS·Git 저장 없이 멈춘다.
