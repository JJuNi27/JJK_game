# PASS 4H — Paired Burst Polish V2

2026-11-03 KST · **LOCAL UNCOMMITTED / CODEX VALIDATED(targeted) / USER VERIFIED 대기**.

최신 **단일 실행 `run-005`: 16 PASS / 0 FAIL / 0 SKIP**.
이는 기술 검증이다. 미술적 최종 합격, 실제 전투 교체, 실제 Play Mode 성능 검증을 뜻하지 않는다.
기존 Paired/Stroke-first/Fractured와 모든 실패 기록은 그대로다.

QA 루트: `unity/Logs/ShibuyaPass4HPairedPolishQA/20261103/`.

## 1. Git / Unity 시작 상태

- `feat/shibuya-combat-mvp`, HEAD `4933b37a1e10380042981384bb92a4d356ce8107`.
- 기존 tracked 수정 `.slnx`1개, staged0, 기존 untracked172개.
- Unity6000.3.20f1 / Pipeline127.0.0.1:7800 / Play stopped.
- `ShibuyaCombatMVP` clean/rootCount7. 씬 저장·폐기, Editor 실행·전면 전환, Computer Use 없음.
- AGENTS, handoff/current task/locked settings, 11-02 통합 handoff, BLACK_FLASH_VFX,
  VFX_DIRECTION, Stroke-first/Paired 보고서와 실제 소스·Blender·Shader를 확인했다.
- 지정한 이전4개 영상을 직접 디코드했다. 원속도 반복240프레임, Peak 회전120,
  대리물 구도60프레임을 확인하고 표본을 `previous-video-decoded/`에 남겼다.
  사람의 실시간 연속 시청으로 검수한 것은 아니다.
- `baseline.json`: 기존1,593파일 SHA-256. `old-logs.json`: 기존 Logs55,899파일 size/mtime.
  Logs 목록에는 자동 worker/shadercompiler 로그도 포함된다.

## 2. 기존 Paired Burst 문제의 실제 원인

기존도 먼저 실제3D 형상을 depth/clip으로 렌더해 합쳐진 가시 마스크를 만든다.
개별 테두리를 각각 additive로 더한 다음 검정을 덮는 구조가 아니다.
그러나 `BlackFlashPairedContour.shader`의 `visibleJoin × _Overlap` 항이 서로 다른 Pair ID와
깊이차를 이용해 **이미 합쳐진 검정 내부의 가시 접경선을 다시 추가**했다.
이전 QA의 `overlapRim=.4`가 이 선을 유지했다. 카메라 회전으로 ID/depth 접경도 달라진다.

이번 통합 외곽에는 이 항을 넣지 않는다. 접합부 위치는 디버그 레이어에서만 표시한다.
원본 셰이더와 원본 프로필을 수정하지 않고, B와 A에서 구형 방식을 비교용으로 유지했다.

형상은 넓은 타원형 단면의 뿌리와 짧은 중심선 때문에 불꽃 덩어리/화살촉으로 읽혔다.
기존 Peak→Tear가 비교적 작은 변형이고 일부 단면 절단만 있어, 긴 방향성 파열이 약했다.

## 3. Shape 개선 방법

새 Blender5.2.1 소스/FBX를 별도 작성했다. 기존 메시를 축 방향으로 늘리는 방식으로 끝내지 않았다.
서로 다른5개 authored 중심선과 폭·깊이·twist·좁아지는 구간을 새로 정의했다.
넓은2개와 가는3개라는 수량은 유지하고 조각/가지 수를 늘려 해결하지 않았다.
짧고 굵은 반동 획도 남겨 모든 획이 같은 길이의 리본이 되는 것을 피했다.

- Blender: 각61단면×16방향+cap, 978정점/1,952삼각형, nonmanifold0.
- 총4,890정점/9,760삼각형. Unity import 후6,998정점(정상적인 seam 분리 포함).
- Blender Basis/Peak/Tear/ViolentTear. Unity blendshape는 Basis를 제외한3개다.
- B/E는 새 형상과 기존 시간/샘플 알고리즘, D는 별도 ViolentTear와 강화된 시간·이동을 사용한다.
- Inspector의 길이/폭/뿌리/깊이 배율은 authored 기본 형상 위의 추가 튜닝이다.

## 4. 길이/폭과 뿌리 구조 변경

동일한22ms의 첫 획에서 UV 단면 중심선 길이와 최대3D 단면 직경을 같은 방법으로 측정했다.
이는 화면 bbox 비율이나 원작의 물리 단위 측정값이 아니다.

|측정|기존|새 형상|
|---|---:|---:|
|중심선 길이|2.6339m|3.5896m|
|최대 단면 직경|0.8996m|0.5222m|
|길이/직경|2.9279|6.8737|
|새 월드 Z폭|—|0.7963m|

길이는 약36.3% 증가, 직경은 약42.0% 감소, 길이/폭 비율은 약2.35배다.
새 첫 획의 authored 최대 반폭은0.23m이며 뿌리 근처0.16m, 중간0.055m처럼 급격한 폭 변화를 둔다.
기존의 큰 둥근 뿌리를 줄이고 말단까지 동일한 폭이 유지되지 않게 했다.
단면 수도45→61로 바뀌어 기존 메시의 단순 Transform 변경이 아니다.

## 5. Unified Red Rim 구현 원리

`BlackFlashPairedUnion.shader`가 최종 가시 마스크의 **합집합 바깥**에서 발광을 계산한다.
형상을 영구 병합하거나 검정 마스크를 blur/close해서 틈을 메우지 않는다.
각 획은 계속 별도 메시·Transform·수명·변형을 가진다.
검정이 합쳐져 보이면 내부 ID 접경의 빨강은 없고, 분리돼 새 빈 공간이 생기면 경계도 새로 생긴다.
원본의 붉은 폭/밝기2.7px/1.35 및 기본 불규칙성0.45를 출발값으로 유지했다.
외곽 점유율을 강제로 낮추거나 전체 빨강을 약하게 만들어 접합부 문제를 숨기지 않았다.

새 설정은 폭 불규칙성과 밝기 불규칙성을 분리했다. 단일 bounded 합성이므로 Pair 수에 비례하는
additive 누적은 없다. 디버그 ID 경계는 최종 발광에 더하지 않는다.

## 6. 접합부 내부 경계 제거 결과

- 최종55ms: B(구형 rim)의 불투명 검정 내부 빨강37px.
- 같은 조건 C/D/E의 내부 빨강0px.130ms도0px.
- 실제 접촉/같은 깊이 겹침/다른 깊이 투영 겹침/분리의4종 fixture를4시점에서 검사했다.
  통합 후보는 불투명 검정 내부 빨강0이고 필요한 외부 발광은 유지됐다.
- 개별 Pair 표시에서도 검정/빨강이 남았고, 접촉→겹침→분리 표본에서도 외곽이 갱신됐다.

검증용 상자는 목표 VFX 조형이 아니다. 정확한 접촉/깊이 조건을 알 수 있는 별도 fixture다.
실제 파열2개의 이동 디버그도 함께 제공한다.

## 7. 깊이 및 가림 처리

다른 깊이의 획도 **현재 카메라에서 검정 영역이 연결돼 보이면** 내부 테두리를 제거한다.
이는 세계 공간에서 접촉했다고 판정하거나 두 물체를 붙이는 기능이 아니다.
분리된 마스크의 경계는 독립적으로 남는다. 빈 틈을 메우는 morphology는 사용하지 않는다.

캐릭터/도로 대리물의 가림은 별도 depth 비교로 존중한다. 최종 마스크는 ARGBHalf로:

- Pair R=coverage, G=ID, B=깊이×coverage, A=0.
- 가림 물체 R=0, G=-coverage, B=0, A=깊이×coverage.
- 배경 clear RGBA=(0,0,0,0).

필터링 이후 Pair 깊이와 가림 물체 깊이를 각각 coverage로 복원한다.
앞쪽 물체만 발광을 차단하고 뒤쪽 배경은 차단하지 않는다.
최종 검사: 전경 침범0px / 뒤쪽 배경 위 발광180px / 실제 대리물 구도의 rim4,252px.
검정 본체는 원래 scene depth로 가려지고, 발광이 캐릭터를 덮는 문제도 검사했다.

아주 얇은 subpixel 형상, 극단적인 원근/근접, 복잡한 투명 오브젝트 전부는 검증하지 않았다.
실제 전투 카메라용 Renderer Feature로 통합한 시스템도 아니다.

## 8. Aggressive Tearing 구현

D는 별도 ViolentTear key에서 단면 구간마다 다른 방향·깊이로 이탈하고 더 얇아진다.
단면 연결부는 shader의 횡단 절단으로 끊어 탄성 막처럼 길게 이어지는 bridge를 숨긴다.
새로 열린 절단·찢김·구간 소거 외곽도 같은 프레임에 통합 rim을 받는다.

실험 기본값:

- 초기 분출1.45배 / 추가 확장1.12배.
- 찢김 시작18ms 앞당김(각 획 Peak 이전으로는 가지 않음).
- 분리 강도1 / 외곽 소거1.25배 / 획별 추가 종료 시차3ms.
- 첫 획 Peak 약15.17ms / 찢김 시작37ms / 상태 수명225ms.
- 마지막 획 상태 종료342ms. 실제 보이는 잔상은60Hz 표본상 약267ms까지였다.

E↔D130ms: 실제 월드 정점 RMS 차이0.7828m, 검정 이미지3,921px 변화.
여기에는 새 key뿐 아니라 빠른 분출/추가 확장/이탈/소거/시차의 **강화 패키지 전체**가 포함된다.
모든 차이를 하나의 찢김 수치 효과로 설명하지 않는다.
전역 Time.timeScale이나 외부 카메라·오디오를 변경하지 않는다.

## 9. A / B / C / D / E 원인 분리

|후보|형상|외곽|애니메이션|
|---|---|---|---|
|A|기존 CLUSTER|기존|기존|
|B|새 thin/long|기존|기존 시간/샘플 알고리즘|
|C|기존 CLUSTER|Unified|기존|
|D|새 thin/long|Unified|강화 패키지|
|E|새 thin/long|Unified|기존 시간/샘플 알고리즘|

A는 원래 `BlackFlashPairedPreview(...,2)`를 사용한다.
새 QA의 공통 카메라 조건에서 원본 renderer와0/12/55/130/240/340ms가 모두0px 차이였다.
C와 A의 검정 단독은12/55/130/240ms 모두0px 차이: 형상·애니메이션 보존.
B/E의 월드 정점·검정 단독도 동일했다. E↔D가 추가 애니메이션 패키지 비교다.

모든 새 비교는 camera distance11.5/FOV40, 크기1, 같은 회색 배경/출력480/시각/결정적 seed다.
기존8m 구도는 새 말단을 잘라, 새 QA의 A~E에만 공통 넓은 구도를 적용했다.
원본 프로필 참조 경로6개를 **메모리 복사한 후** 거리를 바꿨고 기존 자산은 그대로다.
따라서 이전8m 영상과 이번11.5m 영상을 직접 놓고 화면 크기만 비교하면 안 된다.
개별 후보의 화면 점유율을 동일하게 정규화하지 않았다. 그것은 조형 변경 효과도 지울 수 있기 때문이다.

## 10. QA 메뉴 / 생성 파일 / Inspector

메뉴: **JJK Game → 시부야 PASS4H → 흑섬 Paired Burst Polish V2**.
Play Mode가 필요 없는 독립 EditorWindow다.

A~E, 검정/rim/합성/ID 마스크/접합부 위치, 개별5획/전체,1배/0.5배,
반복/고정 시각/슬라이더,5시점/드래그 회전/자동 회전, 도로·캐릭터 대리물,
실제 파열 접촉 이동 및6종 정확한 조건 fixture, 자원 정리를 제공한다.

새 파일22개:

- 본 보고서.
- `tools/blackflash_paired_polish.py`, `BlackFlashPairedPolish.blend`,
  `blackflash_paired_polish_evidence.py`, `blackflash_paired_polish_join_evidence.py`.
- `unity/Assets/Shibuya/Editor/BlackFlashPairedPolish3D.meta`.
- 해당 폴더의8개와 각 `.meta`:
  `BlackFlashPairedPolishProfile.cs`, `BlackFlashPairedPolishPreview.cs`,
  `BlackFlashPairedPolishWindow.cs`, `BlackFlashPairedPolishValidation.cs`,
  `BlackFlashPairedPolishSurface.shader`, `BlackFlashPairedUnion.shader`,
  `BlackFlashPairedPolish.fbx`, `BlackFlash Paired Polish QA.asset`.

실제 Inspector는 scoped CustomEditor + SerializedProperty + 한국어 GUIContent다.
Undo/object picker/기본 field 편집을 유지한다. 길이/폭/뿌리/깊이/말단,
rim 폭·밝기·각각의 불규칙성·내부 경계 제거·마스크 허용 오차,
분출/확장/찢김/분리/소거/종료 시차와 공통 QA 거리 등을 조절할 수 있다.
길이/폭 배율은 읽기 전용 파생 표시라 별도 상충하는 저장값이 없다.

16방향 sampling, 깊이 정규화20, division/깊이 비교 epsilon은 mechanics로 코드에 남는다.
D의 이탈·회전1.65 배율 등 일부 presentation 내부 계수는 본게임 채택 시 Data ownership 재검토 대상이다.
이번에 gameplay/캐릭터/밸런스 수치를 새로 하드코딩한 것은 아니다.

## 11. 원속도 비교 결과 / 영상 경로

주요 증거: `capture-002/videos/`의21개 mp4.

- `A-B-C-D-1x-four-loops.mp4`: 같은 조건4후보,4초/240프레임.
- `B-1x-four-loops.mp4`, `C-1x-four-loops.mp4`, `D-1x-four-loops.mp4`.
- `D-0.5x.mp4`:2초/120프레임.
- `E-vs-D-extra-tearing-1x.mp4`: 강화 패키지 효과 분리.
- `D-black-1x.mp4`, `D-rim-1x.mp4`.
- `D-peak-360.mp4`, `D-animated-orbit-1x.mp4`.

원속도 한 사건1초/60프레임이고 실제 파열/소거는 그 앞부분이다.
명시적 age=frame/60, half=frame/120으로 렌더하고 실제 압축 영상을 재디코드했다.
단순히 재생속도만 표시하고 실제 시간축을 바꾼 자료가 아니다.
그러나 오프라인 GPU 표본이며 실제 Play Mode60fps/사람의 연속 시청 검수를 뜻하지 않는다.

관찰: B/E는 뭉툭한 뿌리보다 길고 가는 획의 점유가 늘었다.
D는 약100ms부터 더 큰 절단·분리가 보이고 약200ms에는 짧은 조각만 남는다.
일부 긴 꺾인 구간은 여전히 고체 획/가지처럼 읽히고 붉은 rim도 네온 같은 구간이 있다.
미술적으로 완성됐다고 평가하지 않는다.

## 12. Peak360 및 재생 중 회전

55ms 고정120프레임×3도=360도.
전 프레임에서 검정3,034~5,044px, 빨강2,224~3,811px. 화면 경계 잘림0프레임.
인접3도 표본의 빨강 면적 최대 변화 약9.14%였다.
이는 갑작스러운 표시 누락이 없다는 계측이며 미세 aliasing/주관적 흔들림이 없다는 보장은 아니다.
정면/45도/측면/후면/상단도 각각 제공했다.

재생 중 회전은 별도 영상이다. 고정 Peak 회전이 애니메이션 품질을 대신하지 않는다.
측면에서 사라지는 카드 구조는 아니지만, 각도에 따라 여전히 가지/십자/긴 날개처럼 읽힐 수 있다.

## 13. 접합부 확대 검증

`join-001/videos/A-vs-C-same-shape-join-four-loops.mp4`는 같은 구형 형상·동일55ms 고정 포즈,
같은 상대 이동을 사용해 rim 방식만 비교한다. 확대는 crop/nearest resize이며 시간은1배다.
`join-001/A-C-same-shape-fixtures.png`에서 접촉·동일깊이·깊이다른겹침·분리 조건을 비교할 수 있다.
깊이가 다른 투영 겹침에서 A의 내부 빨간 세로 접경이 C에서는 사라지고 외부만 이어진다.

`capture-002`의 A↔D 접합부 영상은 형상도 달라지는 참고 영상이다.
이를 rim만 바꾼1변수 실험으로 제시하지 않는다.
앞쪽 가림의 최종 증거는 이후 깊이 보완을 적용한 `context-002/foreground.png`다.
`join-001`의 앞쪽 가림 이미지는 이전 보완 단계의 이력으로 구분한다.

## 14. 도로·캐릭터 구도 — 최종 자료

**최종 영상은 `context-002/videos/D-proxy-context-final-1x.mp4`**다.
`context-002/context-depth-fix-before-after.png`에 배경에서 rim이 사라지던 문제와 수정 후를 남겼다.
stage camera distance6.5/FOV60은 기존 대리물 구도를 그대로 사용한다.
검정은 몸/벽을 가리지 않는 것이 아니라 해당 위치의 depth 관계에 따라 앞에 있을 때 보인다.
red도 앞쪽 캐릭터를 관통하지 않도록 했고 뒤쪽 건물 위에는 정상 표시된다.

`capture-002/videos/D-proxy-context-1x.mp4`와 그 원본은 **깊이 보완 전 실패 이력**이다.
`context-001`도 전경 가장자리30px 침범이 남았던 중간 결과다. 최종본으로 선택하지 않는다.
앞쪽 차단/뒤쪽 유지 fixture 둘 다 확인했으며, 실제 Health/입력/전투 이벤트는 사용하지 않는다.

## 15. 성능 / 리소스 실제 측정과 한계

- 최종 반복 생성/재생/정리3회 전후 native Mesh1→1, Material163→163,
  Renderer75→75, RenderTexture53→53. Editor 전체 비영구 객체의 상대 수량이다.
- 호출 전 RenderTexture.active 보존, 종료 후 씬 dirty/root 상태와Time.timeScale1을 검사했다.
- 효과의 가시 MeshRenderer5개, source SkinnedRenderer5개는 sampling용으로 꺼둔다.
  rim은 별도 파열 MeshRenderer를 증식시키지 않고 후합성한다.
- 새 모델9,760삼각형, 기존7,200보다 약35.6% 증가. imported 정점6,998개다.
- owned ARGBHalf480 RT3개 약5.27MiB(Preview utility/depth/대조 경로 제외),2048은96MiB다.
- 효과/가림 scene pass2회와복사·합성 blit3회가 있다.
  실제 draw call/GPU시간/Play Mode FPS는 측정하지 않았다. 위 pass 구조를 실측 draw call로 부르지 않는다.
- 화면 공간 비용은 해상도 제곱에 비례한다. 현재16방향 샘플과 depth 복원/합성이 필요하다.
-240/480/960에서 rim1,016/3,761/14,816px, 레이어 소실 없음.
  이는 품질·두께 scaling 확인용이며 overdraw/GPU 예산 검증을 대체하지 않는다.

## 16. 실패 / 수정 / 실행 이력

|실행|결과|범위 및 보완|
|---|---|---|
|run-001|14 PASS /0 FAIL /0 SKIP|초기 구도. 프레임 경계 검사 전|
|run-002|14 PASS /1 FAIL /0 SKIP|추가 프레임 검사에서90ms1px 경계 침범|
|run-003|15 PASS /0 FAIL /0 SKIP|공통11.5 구도로 해결. 배경 depth 범위는 아직 미검사|
|run-004|15 PASS /1 FAIL /0 SKIP|뒤 배경 복구 후 전경30px 침범|
|run-005|16 PASS /0 FAIL /0 SKIP|분리된 premultiplied depth로 전경0/배경 유지|

이 숫자를 합산하지 않는다. 최신 단일 결과는16개다.
촬영 중 발견된 배경 rim 누락은 기존15개 검사에서 놓친 실제 QA 렌더러 결함이다.
자동 PASS였다는 이유로 정상이라고 처리하지 않았다.
처음에는 가림 물체 여부만 사용해 뒤 배경도 차단했고, 단순 depth 비교는 필터링 경계에서 혼합됐다.
마스크에 두 깊이/coverage를 분리해 해결했다. 기존 기대값0px는 완화하지 않았다.

프레임 실패 JSON·잘린 `shape-001`/`capture-001`, 깊이 실패 영상/이미지/JSON은 모두 보존했다.
일반 회색 구도의 C/D/E55/130ms는 깊이 보완 전후0px 차이를 검사해 `capture-002` 자료를 재사용했다.
기존 Paired14 PASS, Stroke-first11 PASS/1 FAIL, C 중심35ms0px FAIL 및 PASS4A18건도 그대로다.

최종 컴파일/두 새 Shader 정상, 새 오류·경고0. Console 실제 오류0/기존 경고3.
Pipeline의 누적·보존 버퍼 오류를 새 오류로 간주하거나 지우지 않았다.
Blender 홈 썸네일 쓰기 경고는 있으나 blend/FBX export는 성공했다.

## 17. 기존 자산 보호

baseline1,593파일 SHA-256 전부 동일: REV1, 기존 Paired,2D/모든3D R&D,
기존 Blender/FBX/Shader/Profile, 원화·레퍼런스, Scene/Prefab/Packages/ProjectSettings,
USER VERIFIED/Gojo/VFX/Domain/전투 계산·HUD·주력 아우라·카메라를 보존했다.
새 런타임 전투 이벤트, 패키지, 실제 전투 VFX 교체는 없다.

이전 QA 원본·실패·영상은 수정/삭제하지 않았다. 자동 import/shadercompiler worker 로그의 갱신은
`audit-final.json`에 따로 열거하며 QA 증거 수정과 구분한다.
Play Mode/전체 전투 회귀/Editor focus 변경/AutoTick·프레임률·PlayUnfocused 변경 없음.
원본 비교 그림은 이번 요청에 독립 파일로 첨부되지 않아 문서의 의미 설명을 따랐다.
기존 reference audit의 실제 원본 표본(로블7.400/7.633/12.733초, 주팬퍼14.533/14.800/15초)은
다시 확인했다. 원작의 내부 구현을 확인했다고 주장하지 않는다.

## 18. 최종 Git 상태

브랜치·HEAD 유지, staged0. 기존 tracked `.slnx` 변경1개를 그대로 보존한다.
이번 새22파일 외 기존 untracked도 유지해 총194개다. 최종 파일 목록/개수/GUID 검사는 `audit-final.json`을 따른다.
`.slnx` SHA-256 전후 동일:
`738a77e1525b1ae38053bff206c8fd54ccff3500759ae0c9c201512188171b71`.
git diff --check 정상. staging/commit/push/fetch/merge/reset/clean/restore/branch/worktree 생성 없음.

## 19. 사용자 직접 확인 및 Q1~Q7

메뉴에서 A/B/C/D를 원속도로 비교하고, E↔D로 애니메이션 패키지를 구분한다.
`접합부 검수 장면`의 실제 파열 이동, 깊이다른겹침, 앞쪽 가림, 뒤쪽 배경을 각각 확인한다.
정면/측면/상단과 자동 회전에서 길고 얇은 먹물인지, 가지/칼날/리본으로 읽히는지 판단한다.
일반 전투 REV1과는 분리돼 있으므로 Play Mode 실제 흑섬이 자동 교체된 것으로 기대하지 않는다.

|질문|기술적 확인|미술적 평가 / 한계|
|---|---|---|
|Q1 더 길고 얇고 날카로운가?|길이/폭2.93→6.87, 뿌리·단면·말단 새 작성|짧은 덩어리는 줄었으나 일부 꺾인 긴 획은 가지/칼날 인상이 남음|
|Q2 붙은 획 내부 빨강 제거?|통합 후보 내부0px, 외부 rim 유지|스티커 접경은 줄었지만 전체 조형의 원작 정체성은 별도 검수|
|Q3 분리 시 외곽 갱신?|실제 이동·소거 후 현재 마스크에서 매번 재계산, 분리 Pair 발광 유지|subpixel 틈/극단적 근접의 모든 aliasing은 미검증|
|Q4 더 과감한 찢김/분출인가?|E/D130ms 정점RMS0.783m, 검정3,921px 변화|정상 속도의 폭발적 느낌은 사용자 판단; 단단한 조각처럼 보이는 구간 남음|
|Q5 360도 3D/실루엣 유지?|Z폭0.796m,120시점 검정·빨강 소실/잘림0|일부 시점에서 가지/십자형 인상, 미세한 pixel 변화는 남음|
|Q6 레퍼런스에 가까워졌는가?|긴 검정 획·외곽 결합·비동기 절단이라는 특징은 더 직접적|원본의 유기적인 먹물/짧은 파지직 변화와 동일한 수준이라고 확정 못 함|
|Q7 L4/L5/L6 추가 기반으로 충분한가?|분리된 조형/수명/통합 외곽의 기술 기반은 확보|Pair 자체의 미술 검수를 먼저 권장. 다른 레이어로 남은 형상 문제를 덮지 않음|

**시각적 USER VERIFIED는 선언하지 않는다. D를 자동 최종 후보로 선정하지 않는다.**
요청한 시제품·비교 자료·targeted 기술 검증에서 멈추며, 실제 전투 교체와 후속 PASS는 시작하지 않는다.
