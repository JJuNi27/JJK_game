# PASS 4H — L2/L3 Coupled Redesign

2026-11-02 · **LOCAL UNCOMMITTED / CODEX VALIDATED (targeted 기술 범위)**
· **PENDING USER VISUAL REVIEW**. 새 조형의 최종 미술적 합격은 미확정이다.
실제 전투 REV1, 기존 2D/3D/EM/L4L6 후보는 유지한다.

## 1. Git / Unity 시작 상태

- 브랜치 `feat/shibuya-combat-mvp`, HEAD `4933b37a1e10380042981384bb92a4d356ce8107`.
- 시작 tracked 수정은 `unity/unity.slnx` 1개, untracked 82개, staged 0개.
- Unity 6000.3.20f1, 기존 Pipeline `127.0.0.1:7800`, Play stopped.
  일반 sandbox 조회에서는 연결이 보이지 않아 기존 서버를 승인된 CLI 경로로 조회했다.
  재설치·새 Editor 실행·Computer Use·강제 포커스 전환은 하지 않았다.
- 씬 `ShibuyaCombatMVP`는 clean / rootCount 7. 실제 씬·Play Mode를 사용하지 않는
  독립 Preview Scene에서 검증했다.
- AGENTS, CURRENT_HANDOFF, CURRENT_TASK, locked settings, 2026-11-02 handoff,
  BLACK_FLASH_VFX, VFX_DIRECTION, Art-Directed/Burst/Burst Polish/Directional
  Multi-Burst/L4L6 보고서와 관련 Blender·Unity 코드를 확인했다.
  과거 문서의 구현 당시 상태를 최신 로컬 HEAD와 혼동하지 않는다.

## 2. 확인한 원화와 레퍼런스

원본은 `_local_refs/videos/blackflash_refs/`의 `흑섬_레이어.png`,
`로블_흑섬.mp4`, `로블_흑섬_0.25배속.mp4`, `주팬퍼_흑섬.mp4`,
`주팬퍼_흑섬_0.25배속.mp4`다. 기존 원화 4장과 Art QA를 보존했다.

원본 길이는 각각 20.466633 / 9.633300 / 113.733300 / 15.231979초이고
스트림은 모두 30fps다. 기존에 원본에서 디코드한 로블 약1.4~2.4초와 주팬퍼
약.5~2.5초 접촉시트를 다시 보았다. 이번에는 영상 원본을 다시 변환·덮어쓰지 않았다.
근거는 기존 `ShibuyaPass4HL4L6QA/20261102/normal-roblox.png`,
`normal-phantom.png`와 느린 녹화 개요, `reference-inventory.json`이다.
PEAK MASS는 기존 `ShibuyaPass4HBurst3DQA/20261102/run-002/peak/2D-front.png`와
레이어 아트보드로 대조했다.

관찰: 큰 검은 면에서 긴 방향성 획이 나가며, 폭이 급격하게 바뀌고 작은 조각과
붉은 선이 뒤에 남는다. 화면 강조와 검은 본체/방전은 별개의 기여를 한다.
이번 후보는 그중 L2/L3만 대상으로 한다. 원본 게임의 메시/셰이더 구현은 미확인이다.
느린 화면 녹화의 재생 시간은 원 게임 내부 시간으로 환산하지 않았다.

## 3. 기존 L2 문제 분석

EM의 큰 중앙 형상은 각진 돌출부와 반복 삼각 단면이 많아 검은 판·톱니로 읽힌다.
Erosion은 그 형상을 줄이는 데 성공해도 기본 조형 자체를 바꾸지는 못한다.
외곽에 붉은색을 더하는 B에서도 같은 각진 윤곽이 강조된다.
따라서 기존 Primary나 33개 가지/성장 그래프를 새 L2 생성기로 사용하지 않았다.

## 4. 새 L2 조형 설계

새 authored 중심 경로·폭·두께·비틀림을 가진 **넓은 흐름 3개 + 긴 갈라짐 2개 +
분리 파열 2개**다. 좌하단과 우상단 주 흐름, 뒤쪽으로 감기는 짧은 깊이 흐름에
서로 다른 굵기·방향·롤을 주었다. 구체 중심이나 균등 방사형/X자 배치를 쓰지 않는다.
표면 가까운 색 마스크는 외곽/중심과 폭/길이 정보를 기록한다.

새 후보는 기존 대비 매끈하게 이어지는 검은 면과 길게 좁아지는 꼬리를 갖는다.
반면 곡면이 접힌 리본·천으로 보일 가능성이 생겼다. 이를 완전히 해결했다고 하지 않는다.

## 5. Blender 메시 구조 / 재현

- Blender **5.2.1 LTS** background Python으로 새로 제작했다.
- 재현: `tools/blackflash_coupled_rupture.py`.
  `blender.exe --background --python tools/blackflash_coupled_rupture.py -- --qa <새 QA 경로>`.
- 원본 `tools/BlackFlashCoupledRupture.blend` (213,174 bytes).
- Unity `BlackFlashCoupledRupture.fbx` (379,900 bytes).
- 7개 닫힌 loft volume. 각 398 정점 / 792 삼각형, 총 2,786 정점 / 5,544 삼각형.
  Blender manifold 검사에서 각 nonmanifold 0. UV seam 등의 Unity 분할 후 총 3,251 정점.
- 33개 길이 단면 × 12방향 단면 + 양 끝 cap. 정적 카드 교차가 아니다.
- **새 topology용 Basis / Peak / Tear**를 제작했다. 기존 Shape Key는 복사하지 않았다.
  Blender 타임라인은 참고용이고 FBX baked clip이 아니다. Unity에서 Shape Key와
  후속 국소 변형을 age로 재생한다.
- export 기록 `unity/Logs/ShibuyaPass4HCoupledQA/20261102/blender-001/blender-export.json`.
  Blender의 홈 thumbnail 쓰기 권한 경고가 있었지만 blend/FBX 저장은 완료했다.
  외부 환경 설정을 바꾸지 않았다.

## 6. 생성·휘날림·찢김 애니메이션

압축되고 접힌 Basis에서 서로 다른 지연·기간으로 Peak로 급속 분출한다.
기본 peak 기준은 40ms, 찢김 시작 45ms, 전체 수명 320ms다.
일괄 Scale 확대만 하지 않고 Shape Key, 단면별 xyz 휘날림, 비틀림,
파열별 위치 이동을 결합했다. 출현 지연 이전에는 해당 파열의 검정·빨강을 함께 숨긴다.

표본 측정: 주 질량의 정점 RMS 이동은 12→55ms **0.2543m**, 55→130ms **0.1740m**.
90ms에서 휘날림 ON/OFF 차이는 **0.0871m RMS**, 분리 조각의 50→150ms 이동은 **0.8720m**다.
이 값은 메시가 실제 변형·이동한다는 근거다. 강렬하게 느껴지는지에 대한 미술 평가를 대신하지 않는다.

## 7. 기존 소거 규칙의 새 메시 적용

기존 파일을 수정하지 않고 의미가 같은 계산을 새 셰이더와 새 마스크에 적용했다.
넓은 면은 외곽 마스크부터 clip하고 중심은 지연한다. 긴 획은 폭 축소·끝 후퇴·
길이 구간 끊김을 함께 사용한다. 새 topology에는 UV 균열을 추가했다.

- 외곽 소거 시작 75ms / 기간 160ms.
- 중심은 외곽 시작 +105ms부터 75ms에 걸쳐 붕괴.
- 정면 검은 픽셀: 55ms **18,509**, 180ms **8,411**, 300ms **0**.
- 130ms에서 외곽 진행 >0, 중심 진행=0; 240ms 중심 진행 >0을 확인했다.
- 새 본체는 수명 320ms에 종료하며, 독립 방전만 최대 35ms 추가 유지 가능하다.
  픽셀 임계치상 실제 가시 종료는 설정 수명보다 이를 수 있다.

이전 소거의 규칙은 유지되지만 새 곡면의 소거 인상이 이전 EM과 완전히 같다는 뜻은 아니다.
사용자가 좋아한 느낌이 유지됐는지는 원속도 비교로 재검수해야 한다.

## 8. L3 외곽 추종

검정은 불투명 cutout/depth write, 빨강은 별도 additive pass다.
두 Renderer는 **같은 BakeMesh 결과와 Transform**을 공유한다. 공통 HLSL의
`Surface`가 같은 소거·균열 판정을 수행하므로 검정에서 잘린 표면에 빨강만 남는
독립 와이어 구조가 아니다. 검은 면에 additive를 적용하지 않았다.

발광은 authored 외곽 마스크 + 현재 clip 경계 + 새 균열 경계 + 약한 view rim의 조합이다.
폭과 밝기에 빠른 noise 변화를 준다. rim은 전체 윤곽의 유일한 근거가 아니다.
L3 단독 모드는 검정과 같은 clip의 depth-only 면을 먼저 써서 뒤쪽 표면을 가린다.

첫 렌더에서 side/top의 빨강 비중이 컸다. 새 QA 프로필만 외곽 폭 **.12→.065**,
보조 rim **.35→.10**으로 낮췄다. 밝기 **1.4**, HDR 색 **(3.5,.006,.020)**,
불규칙성 **.75**, 넓은 외곽 추종 **1.0**은 유지했다.
`run-001`과 `profile-before.json`을 보존했다. 최종도 일부 구간은 두꺼운 붉은 선/띠로 보인다.

## 9. 첫 가시 프레임 동기화

`run-003`의 검정 단독과 붉은 경계 단독을 같은 카메라·age로 렌더했다.
표본 0 /1 /2 /4 /8 /12 /16 /25 /40ms 모두 검정과 빨강을 검출했다.
첫 표본 0ms는 검정 **219px**, 빨강 **67px**; 12ms는 검정 **10,222px**,
빨강 **1,763px**다. 2D 투영·임계치 기반 픽셀 수이며 색이 겹친 합성 면적과는 다르다.

L3 경계의 전역 시작 지연은 없다. 일부 독립 방전만 지연한다.
0ms에 이미 작은 압축 Basis가 존재하며, 이때부터 두 레이어가 같이 보인다.
모든 카메라·모든 Inspector 값에서 첫 감지 프레임이 같음을 보장한 검사는 아니다.
증거 `run-003/first/`와 `results.json`.

## 10. 제한된 독립 방전

풀 2개, 기본 2개다. 새 메시의 실제 변형된 정점에서 뿌리와 진행 방향을 가져오며
시간에 따라 노드가 다른 위상·속도로 바뀌는 가는 3D 관형 획이다.
시작 16 /29ms, 기본 최대 종료 355ms. 길이 배율1, 휘날림 .16, 깜빡임 .55.
검은 형상을 추종하는 주 L3를 이 선들로 대체하지 않았다.
QA에는 독립 방전만 보는 모드가 있다. 일부 프레임은 가는 연분홍 선처럼 보일 수 있다.

## 11. A/B/C/D 비교

|후보|구성|확인 내용|
|---|---|---|
|A|기존 EM 검정|기존 원본과 지정 8시각의 픽셀 차이 0|
|B|기존 EM + 새 결합 L3|원본 수정 없이 같은 clip 계산 재현; 검정 단독은 A와 동일|
|C|새 L2 검정|톱니가 줄고 큰 곡면·긴 흐름으로 변경. 접힌 천 인상 가능|
|D|새 L2 + 결합 L3 + 제한 방전|C와 검정 단독 동일; 외곽과 내부 찢김에 빨강이 함께 진행|

A↔C는 조형 비교, B↔D는 빨강이 붙은 상태의 조형 비교, C↔D는 L3 기여 비교다.
붉은 경계를 더해도 B의 각진 기본 형상은 그대로이므로 단순 색 추가로 해결되지 않는다.
D를 최종안으로 선택하거나 실제 전투에 연결하지 않았다.

## 12. QA 메뉴 / 생성 파일 / Inspector

Edit Mode → **JJK Game → 시부야 PASS4H → 흑섬 L2-L3 동시 재설계 QA**.

1. A/B/C/D, 검정/경계/독립 방전/합성을 선택한다.
2. 원속도·0.5배속·반복·일시정지·시간 슬라이더로 비교한다.
3. 정면/45도/측면/후면/상단 버튼, 프리뷰 드래그 자유 회전을 사용한다.
4. 회색 배경과 도로·캐릭터 대리물 구도를 전환한다.
5. 설정 선택 후 한국어 Inspector에서 조절하고 **프로필 변경 다시 읽기**로 반영한다.
6. 창 종료 시 소유 임시 자원을 해제한다. Play Mode나 QA 실제 피해는 필요 없다.

새 파일 **23개**(필요 .meta 포함), 기존 파일 수정 0개:

- `tools/blackflash_coupled_rupture.py`, `tools/BlackFlashCoupledRupture.blend`,
  `tools/blackflash_coupled_evidence.py`.
- `unity/Assets/Shibuya/Editor/BlackFlashCoupled3D.meta`.
- 아래 9종과 각각의 `.meta` (모두 `BlackFlashCoupled3D/`):
  `BlackFlashCoupledRupture.fbx`, `BlackFlashCoupledProfile.cs`,
  `BlackFlashCoupledPreview.cs`, `BlackFlashCoupledWindow.cs`,
  `BlackFlashCoupledValidation.cs`, `BlackFlashCoupledSurface.hlsl`,
  `BlackFlashCoupledBlack.shader`, `BlackFlashCoupledRed.shader`,
  `BlackFlashCoupled QA.asset`.
- 본 보고서 `docs/SHIBUYA_BLACK_FLASH_L2_L3_COUPLED_REVIEW.md`.

Profile의 한국어 SerializedProperty Inspector는 전체 크기/단면 폭/긴 획 길이/깊이/
분출 속도와 곡선/휘날림/찢김/외곽·중심 소거/수명, 파열별 분출 방향·각도·지연,
붉은 폭·밝기·불규칙성·넓은 외곽·보조 림, 방전 개수·길이·변화·후행을 제공한다.
직렬화 편집·Undo를 유지하며 기존 Combat Profile과 중복 설정을 만들지 않았다.
실제 마우스로 창·Inspector를 조작한 사용자 검수는 아직 수행되지 않았다.

## 13. 원속도 영상 / 시간순 증거

최종 폴더: `unity/Logs/ShibuyaPass4HCoupledQA/20261102/capture-002/`.
**Unity GPU Preview를 설계된 age로 오프라인 샘플링한 영상**이다.
60fps 파일이지만 실제 플레이 녹화나 Editor 지속 60fps 성능 측정이 아니다.

`videos/`:

- `A-1x.mp4`, `B-1x.mp4`, `C-1x.mp4`, `D-1x.mp4` — 각1초/60프레임.
- `A-B-C-D-1x.mp4` — 960×960 동일 시간 4분할.
- `A-B-C-D-1x-four-loops.mp4` — 원속도4회 반복,4초.
- `D-attached-red-1x.mp4`, `D-discharge-1x.mp4` — 경계와 독립 방전 분리.
- `D-0.5x.mp4` — 2초/120프레임, age를 절반 속도로 샘플링.
- `D-peak-360.mp4` — 55ms 정지 포즈,2초/120프레임 회전.
- `D-proxy-context-1x.mp4` — 도로·캐릭터 대리물 구도.

`comparisons/A-B-C-D-peak.png`, `all-time-sequences.png`,
`C-five-views.png`, `D-five-views.png`, `D-60Hz-motion-sequence.png`가 있다.
지정 12/25/55/90/130/180/240/300ms 이미지와 측면 시간순 표본도 보존했다.
완성 MP4를 다시 디코드한 `decoded-D-1x.png`, `decoded-D-orbit.png`로
인코딩 결과를 확인했다. 검은 최후 tile 하나는 표본11개를 6×2로 배치한 빈 칸이다.

새 본체는 약초기40ms 내에 커지고 이후 곡면/꼬리가 변하다 외곽부터 줄어든다.
검정 이후 빨강이 따로 등장하는 지연은 보이지 않는다. 다만 변형량 수치가 있어도
원속도에서 '격렬한 전기적 파열'로 느껴지는지, 같은 덩어리가 꾸물거리는지의
판정은 사용자가 영상을 직접 보고 결정해야 한다. 연속 재생을 사람처럼 감상했다고 하지 않는다.

## 14. 측면 / 상단 / 360도

55ms,480×480, 동일거리에서 검정 단독/붉은 경계 단독 픽셀 수:

|시점|검정|빨강|
|---|---:|---:|
|정면|18,509|4,303|
|45도|15,681|4,431|
|측면|11,895|5,515|
|후면|21,027|4,614|
|상단78도|13,519|5,959|

특정 측면에서 전체가 사라지는 카드 구조는 아니다. 깊이와 비틀린 면이 관찰된다.
그러나 옆면에서는 길쭉한 꼬리/접힌 리본이 더 강조되고, 상단은 빨강 비율이 커진다.
위 수치는 모든 각도에서 먹물처럼 보인다는 증거가 아니다.
도로 구도는 기존 QA 대리물만 재사용했으며 기존 실제 카메라·Scene은 바꾸지 않았다.

## 15. 남은 미술적 문제

1. 기존 톱니는 줄었으나 넓은 곡면이 **먹물보다 접힌 천/리본**으로 읽힐 수 있다.
2. 긴 꼬리가 부드러운 S 형태/촉수처럼 읽히는 프레임이 남는다.
3. 레퍼런스의 불규칙한 찢긴 외곽·많은 작은 파열 조각 밀도에는 못 미친다.
4. 붉은 경계는 일부 각도에서 굵은 네온 띠처럼 보이며, 독립 방전은 가는 와이어 느낌이 있다.
5. 큰 질량과 꼬리의 동작 차이는 있으나 고속으로 갈라지는 인상이 충분한지 미확정이다.
6. 이번에는 화면 반전·흰 섬광·왜곡·새 L4/L5/L6·사운드·카메라로 부족함을 가리지 않았다.

새 조형이 완전히 해결됐다고 보고하지 않는다. 효과를 계속 추가하는 대신
이 A/B/C/D와 원속도를 사용자에게 전달하고 다음 조형 결정을 기다린다.

## 16. targeted 기술 검증 / 실패 이력 / 리소스

최종 **`run-003/results.json`: 단일 실행 11 PASS /0 FAIL /0 SKIP**.
서로 다른 실행을 33개 고유 성공으로 합산하지 않는다.

검사: 새 FBX/Shape Key/셰이더/설정 참조, 유한 범위 제한, 기존 EM 픽셀 동일,
실제 비강체 변형·분리, 첫 검정/빨강 동기화, 같은 메시·clip 매개변수,
외곽→중심 소거·종료, 폭/밝기/균열 실제 렌더 변화, 표면에 붙은 독립 방전,
5시점/대리물 구도, 반복·초기화·native 자원 정리다.

- `run-001`: 초기 림 설정11 PASS. `run-002`: 림 조정11 PASS.
- `run-003`: 파열별 출현 이전 표시 차단 및 더 엄격한 native 정리 검사11 PASS.
- 최초 CLI eval snippet에 namespace `using`을 넣어 평가기 CS1001/CS0118/CS0210/CS0103이
  발생했다. Unity 소스 컴파일 실패는 아니었다. 원본 `run.cs`를 남기고 완전한 타입명을
  사용하는 별도 `run2.cs`로 실행했다. 기존 로그를 지우지 않았다.
- 3회 생성/샘플/종료 후 비영속 Mesh **1→1**, Material **126→126**,
  Renderer **75→75**. `Coupled owned` 객체 **0→0**. 테스트 시점의 Editor 전역 수다.
- 새 표시 본체는 baked mesh7개, 공유 빨강 renderer7개, 방전 mesh2개다.
  프레임마다 GameObject/Mesh/Material을 새로 만들지 않는다.
  정점 배열/BakeMesh/법선 재계산의 CPU/GC 비용은 남아 있다.
- 도로 대리물 재사용을 위해 기존 Rough Preview를 보조 소유한다.
  그 소유자의 기존 효과는 별도 Preview Scene에 있어 이번 화면에 렌더하지 않지만
  QA 객체·메모리 오버헤드는 있다. 이 구조를 본게임 최적화 완료로 취급하지 않는다.
- 현재 컴파일 정상, 두 새 Shader 오류 없음, targeted 실행 신규 error 로그0.
  Editor 실제 Console 오류0 /기존 경고3. Pipeline 누적 error 약1,940건은 과거 도구/QA
  버퍼이므로 현재 신규 오류로 세거나 삭제하지 않았다. Console clear도 하지 않았다.
- GPU/overdraw/실기기 성능 측정과 장시간 메모리 검사는 미실행이다.
  전체 게임플레이 회귀는 독립 Editor 범위라 재실행하지 않았다.

## 17. 기존 자산 보호

`baseline.json` 기준 기존 **1,491개 파일 SHA-256** 모두 동일, 누락0.
`old-qa.json` 기준 기존 QA **18,401개**의 size/mtime 모두 동일, 누락0.
`preservation-final.json`에 결과를 기록했다.

REV1/2D Art/이전 Burst·Polish·EM·L4L6/Gojo/USER VERIFIED/Scene/Prefab/
Packages/ProjectSettings/기존 문서/레퍼런스/미커밋 WIP를 변경하지 않았다.
원본 아트보드를 잘라 새 자산으로 사용하지 않았다. 피해·확률·Zone·숫자·카메라·
입력·아우라 런타임은 연결하거나 수정하지 않았다.

`.slnx` SHA-256 시작/종료 동일:
`738a77e1525b1ae38053bff206c8fd54ccff3500759ae0c9c201512188171b71`.
씬은 최종에도 clean/root7, Play stopped, Time.timeScale=1이다.
AutoTick·프레임률·Play Unfocused를 변경하지 않았다.

## 18. 최종 Git 상태

- 브랜치/HEAD 유지: `feat/shibuya-combat-mvp` / `4933b37a1e10380042981384bb92a4d356ce8107`.
- staged0. tracked 수정은 기존 `.slnx` 1개뿐이다.
- 기존 untracked82개 보존 + 이번 신규23개 = untracked105개.
- 새 Unity 자산 모두 필요한 `.meta`가 존재한다.
- QA/영상은 기존 ignore 경로에 로컬 보존했다. staging/commit/push/fetch/
  merge/reset/clean/restore/branch/worktree 작업은 하지 않았다.

## 19. 사용자 시각 검수 항목 / 종료 지점

먼저 `A-B-C-D-1x-four-loops.mp4`와 `D-peak-360.mp4`를 비교하고
위 QA 메뉴에서 같은55ms와 원속도로 A↔C, B↔D, C↔D를 확인한다.
검정만 보아도 먹물 파열인지, 천/촉수 인상이 더 강한지 먼저 판단해야 한다.
그다음 첫 순간의 검붉은 동시 폭발, 측면 빨강의 과도함, 소거의 자연스러움을 본다.
실제 전투 통합·REV1 교체·후속 PASS는 시작하지 않고 사용자 판단을 기다린다.

### Q1. 먹물 파열에 가까워졌는가?

반복 톱니/삼각판은 줄었다. **부분 개선**이나 곡면 리본 인상이 남아 최종 달성은 미확정이다.

### Q2. 강하게 휘날리고 번개처럼 갈라지는가?

실제 Shape Key/정점 휘날림/균열/분리가 있다. **기술 동작 확인**이며,
원속도에서 충분히 격렬한지는 사용자 검수 대상이다. 표면이 천처럼 움직이는 한계가 남는다.

### Q3. 첫 가시 프레임부터 함께 출현하는가?

**기본 정면 GPU 표본에서 확인**.0ms 검정219px/빨강67px,
후속1~40ms 표본에서도 같이 존재했다. 전역 L3 지연을 두지 않았다.

### Q4. 변형·찢김·소멸을 실제 추종하는가?

**확인**. 같은 baked surface/Transform/clip과 균열 계산을 공유하고,
폭/밝기/균열 변화가 실제 GPU 결과를 바꾼다. 화면 림만으로 만든 독립 선이 아니다.

### Q5. 원속도에서 하나의 검붉은 폭발로 읽히는가?

동시 시작·같은 변형은 확인했으나 **미술적 판정 보류**다.
원속도 영상으로 사용자가 판단해야 하며, 단순히11 PASS를 근거로 합격시키지 않는다.

### Q6. 좋게 평가한 소멸 연출이 유지되는가?

외곽 우선·긴 획 축소/후퇴/구간 끊김·중심 후행이라는 **규칙은 유지**했다.
새 조형에서 같은 만족감을 주는지는 원속도 재검수 대상이다. 기존 EM 원본도 그대로 남아 있다.
