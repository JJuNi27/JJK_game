# PASS 4H — Black Flash V2 / Stroke-first Hybrid Burst R&D

2026-11-02 · **LOCAL UNCOMMITTED / 독립 QA 시제품**.
**단일 targeted 실행11 PASS /1 FAIL /0 SKIP. 전체 CODEX VALIDATED 완료 선언은 보류한다.**
실제 전투 REV1 유지 / USER VERIFIED 아님 / 시각 목표는 미달·미확정 항목이 남는다.

## 1. Git / Unity 시작 상태

- `feat/shibuya-combat-mvp`, HEAD `4933b37a1e10380042981384bb92a4d356ce8107`.
- 기존 tracked `.slnx` 수정1 /untracked128 /staged0.
- Unity6000.3.20f1, 기존 Pipeline127.0.0.1:7800. Play stopped,
  `ShibuyaCombatMVP` clean/rootCount7을 확인했다.
- AGENTS, CURRENT_HANDOFF, CURRENT_TASK, locked settings, 통합 handoff,
  BLACK_FLASH_VFX/VFX_DIRECTION, Fractured 보고서와 실제 로컬 코드를 확인했다.
- 새 QA의 baseline에 기존1,538개 파일 해시, 이전 QA21,242개 size/mtime를 기록했다.
  기존 WIP·씬·임시 값의 임의 저장/폐기, 새 Editor 실행·Computer Use·강제 포커스 전환은 없다.

## 2. 사용한 레퍼런스와 분석 근거

`ShibuyaBlackFlashLayerAudit/20261102/`의 실제247개 표본과 프레임/PTS 기록,
핵심6장 비교를 다시 읽었다. 로블7.3~8.0초, 주팬퍼14.5~15.0초 및 다른 충돌 사례에서
굵은 면/가는 획, 서로 다른 지속시간, 부착/독립 붉은 에너지의 공존을 참고했다.
원 게임의 내부 메시·Shader·정확한 게임 시뮬레이션 시간은 여전히 미확인이다.

새 V2 이미지가 실제로 존재했다:
`_local_refs/videos/blackflash_refs/흑섬 레이어 구성도 V2 인포그래픽.png`.
직접 확인했으며 원본 `흑섬_레이어.png`와 함께 그대로 보존했다.
이미지의 예시 약0.30초를 확정 타이밍으로 사용하지 않았다.

V2 해석은 L0 Impact Frame /L1 Contact Flare /L2 Black Rupture Cluster /
L3 Red Discharge Network /L4 Pressure·Speed Accents /L5 Debris·Black Smoke /
L6 Aftermath Phase다. 이번 구현은 L2/L3와 선택적 중심 보조만 대상으로 한다.
정식 아트보드 교체나 전역 문서 갱신을 하지 않았다.

## 3. 기존 Fractured D의 한계

기존은 이미14개 메시였지만 중심·주파열의 공통 소거 시각과 표면 종속 발광 때문에
합성에서 한 덩어리처럼 읽혔다. 리본은 줄었으나 각진 질량·미세한 붉은 잡음·가는 wire가 남았다.
이번에는 기존 원본을 수정하지 않고 A로 그대로 재사용했다.

## 4. 새로운 Stroke-first 설계

B는 별도의 중심 본체가 없다.5개 독립 검정 획과2개 독립 붉은 방전으로 구성된다.
C는 B와 같은 메시·데이터·시드·위치·시간을 사용하며 짧은 중심 보조만 추가한다.
공통 충돌 age를 사용하지만 각 획의 시작·Peak·찢김·소거·종료는 독립적이다.

다만 **구현 구조를 바꾸었다는 사실이 화면에서도 획 군집으로 읽힘을 보장하지 않았다.**
현재 B의 넓은2개 획이 중심에서 겹쳐, 정면 Peak에서 여전히 큰 덩어리처럼 보인다.

## 5. 검은 파열 획 / Blender

새 Blender5.2.1 Python 원본과 FBX를 만들었다. 기존 조형을 덮어쓰지 않았다.

|부분|역할|
|---|---|
|Stroke00|우상 방향의 넓은 검정 획|
|Stroke01|좌하 방향의 넓은 검정 획|
|Stroke02|상좌 방향의 가는 파열|
|Stroke03|아래·앞쪽 깊이로 나가는 가는 파열|
|Stroke04|뒤쪽 깊이로 나가는 후행 파열|
|Stroke05|C에만 적용하는 짧은 중심 밀도|

서로 다른 authored 중심선·폭·깊이·패임을 갖는다. 같은 뿌리의 가지 그래프,
구체+가시, 동일폭 S자 리본을 생성하지 않는다.37단면×12방향+양끝 cap,
각446정점/888삼각형, 총2,676정점/5,328삼각형, Blender nonmanifold0.
Unity import 후 총3,635정점이다. 새로운 Basis/Peak/Tear를 제작했다.

`tools/blackflash_stroke_hybrid.py`와 `BlackFlashStrokeHybrid.blend`가 재현 원본이다.
Blender 참고 타임라인과 Unity 데이터 재생은 별개이며 FBX baked clip을 사용하지 않는다.
기본 thumbnail 저장 권한 경고가 있었지만 blend/FBX export는 완료했다.

Phase1의 검정 단독5시점·후반 표본을 `shape-001/`에 먼저 저장하고 확인했다.
측면에서 전체가 사라지는 카드 구조는 아니었지만 각진 넓은 면과 가는 팔 형태가 남았다.

## 6. 붉은 방전 구성

부착 발광은 Stroke00/01/03에 각각1/.85/.65 배율로 적용한다.
동일 baked surface/Transform/소거 계산을 공유하고 authored vertex alpha의 넓은 구간을 사용한다.
전체 rim 또는 높은 주파수의 작은 점유 noise로 외곽 전체를 채우지 않는다.
기본 부착 강도1.5, 폭.10이다.

독립 방전2개는 접촉 근처에서 시작하는 별도3D 경로다. 검정 표면의 정점을 따라가는
부착 경로와 달리 각자의 데이터·이탈 이동·점화/종료를 갖는다.
검은 심과 붉은 발광은 같은 동적 관형 mesh를 공유한다.
기본 강도1.5, 폭.035/.040m이며 곧은 선단에서 양끝이 가늘어진다.

그러나 실제 결과는 **단순히 꺾인 붉은 선/wire로 읽히는 문제가 남는다.**
연결 관계와 수명은 독립적이지만 자연스러운 전기적 파열의 미술 품질은 아직 달성하지 못했다.

## 7. 획별 독립 시간 / 움직임

아래는 원작 측정값이 아닌 새 QA의 실험 데이터다. 단위ms.

|검정 획|시작|Peak|형태 전환 시작|외곽 소거|중심 소거|종료|
|---|---:|---:|---:|---:|---:|---:|
|00 넓은 획|0|22|60|70|120|190|
|01 넓은 획|6|43|80|100|160|250|
|02 가는 획|14|28|35|55|90|130|
|03 가는 획|26|52|70|110|170|230|
|04 후행 획|54|76|100|150|230|310|

각각 다른 이동 벡터와 Peak→Tear 변형, 짧은 구간 변화, 폭 감소·끝 후퇴·구간 끊김을 갖는다.
Stroke00의60→140ms 실제 월드 정점 RMS 이동은.2685m다.
동일한 전체 Transform 확대·공통 종료로 만든 결과가 아니다.

독립 빨강0:시작0ms /선단 분출18ms /종료220ms.
독립 빨강1:시작105ms /선단 분출22ms /종료370ms.
모든 검정이 끝난340ms에도 독립 빨강113px가 검출됐고400ms에는 모두 종료했다.
별도의 최종 L6 자산을 추가하지 않고 기존 방전이 잔류 단계를 담당한다.

## 8. B/C 중심 보조 차이와 실패 원인

중심 보조는 C에서만 켜지고 기본 수명90ms, 크기1이다. 나머지5개 검정 획의
월드 정점·독립 붉은 경로는 B/C가 동일했다. C 중심OFF의 합성 출력도 B와 픽셀 차이0이었다.

첫 검사 `BCDifferOnlyByOptionalDensity`의 마지막 조건인
**정면35ms에서 중심 추가의 화면 기여 >0**은 실패했다. 실제 차이는0px였다.
이 FAIL을 없애기 위해 중심을 키우거나 획을 옮기지 않았다.

추가 분리 진단 결과:

- C 중심은 단독 모드에서 실제 렌더된다. 단순 참조 누락/생성 실패는 아니다.
- 5시점×6시각=30개 표본에서 B/C 합성 차이는0~186px.
- 정면4ms62px /정면35ms0px /정면55ms2px /정면80ms68px.
- 측면4ms186px /측면35ms61px /측면55ms41px.
- 원인은 주로 넓은 검정 획들의 가림·중첩이다. 모든 시각에서 완전히 같은 결과는 아니지만
  기본값에서는 중심 보조의 추가 이득이 매우 작다.

`center-diagnostic-001/results.json`과 단독 이미지30장을 보존했다.
이 진단은 측정이며 별도의30 PASS로 합산하지 않는다.
결론은 **현재 B/C 구성에서 C가 더 묵직해졌다는 근거를 확보하지 못했다**는 것이다.

## 9. 기존 코드 / 기술 재사용

- A는 기존 `BlackFlashFracturedPreview(...,3)`의 렌더링 로직을 그대로 사용한다.
  지정8시각의 전체 합성 픽셀 차이0.
- 기존 PreviewRenderUtility·정확한 age·카메라/배경·캡처·자원 정리 패턴을 재사용했다.
- 새6개 모델에는 새 Shape Key를 쓰고 기존 ShapeIndex 조회와 BakeMesh 패턴을 재사용했다.
- 외곽/중심 소거와 긴 획의 폭/끝/구간 소거 규칙을 새 마스크에 적용했다.
- 검정·부착 발광은 같은 clip 함수를 공유한다. 독립 빨강은 별도 수명을 사용한다.
- 실제 Match/Resolved 이벤트나 전투/카메라/입력 런타임에 연결하지 않았다.
- 새 패키지/VFX Graph 설치 없음. 기존 Fractured/Coupled/REV1 코드는 수정하지 않았다.

## 10. 생성 파일

새 파일23개(.meta 포함), 기존 파일 수정0개다.

- `tools/blackflash_stroke_hybrid.py`
- `tools/BlackFlashStrokeHybrid.blend`
- `tools/blackflash_stroke_hybrid_evidence.py`
- `unity/Assets/Shibuya/Editor/BlackFlashStrokeHybrid3D.meta`
- 아래9개와 각각 `.meta` (모두 `BlackFlashStrokeHybrid3D/`):
  `BlackFlashStrokeHybrid.fbx`, `BlackFlashStrokeProfile.cs`, `BlackFlashStrokePreview.cs`,
  `BlackFlashStrokeWindow.cs`, `BlackFlashStrokeValidation.cs`, `BlackFlashStrokeSurface.hlsl`,
  `BlackFlashStrokeBlack.shader`, `BlackFlashStrokeRed.shader`, `BlackFlash Stroke Hybrid QA.asset`.
- 본 보고서 `docs/SHIBUYA_BLACK_FLASH_STROKE_HYBRID_REVIEW.md`.

## 11. QA 메뉴 / 한국어 Inspector

**Edit Mode → JJK Game → 시부야 PASS4H → 흑섬 Stroke-first Hybrid R&D**.

A/B/C 선택, 검정·부착 발광·독립 빨강·합성, 획별 색상 디버그,
C 중심 단독 진단, C 중심ON/OFF,1x/.5x, 반복·시각 고정·슬라이더,
5시점·드래그·360도 자동 회전, 도로·캐릭터 대리물 구도를 제공한다.
재생과 자동 회전을 동시에 켜면 움직이는 획의 회전을 볼 수 있다.

Data Asset에서 전체 크기, 굵은 폭/가는 길이, 이동/소거 배율, 중심 크기·수명,
부착/독립 강도, 경계 폭·거칠기·색, 획별 시작/Peak/찢김/외곽·중심 소거/끝/이동/회전,
방전별 시작/성장/종료/폭/움직임/경로를 한국어로 편집한다.
SerializedProperty/Undo/접기·펼치기를 사용한다. 모델 대응 검정5슬롯·방전2슬롯은 고정이며
독립 방전의 경로 점 수는2~12개로 편집 가능하다.
설정 변경 후 **프로필 변경 다시 읽기**로 프리뷰 인스턴스에 반영한다.
실제 마우스 기반 창·Inspector 검수는 사용자가 수행해야 한다.

## 12. A/B/C 원속도 비교

최종 폴더 `unity/Logs/ShibuyaPass4HStrokeHybridQA/20261102/capture-001/`.
Unity GPU Edit Mode Preview를 설계 시각으로 오프라인 샘플링했다.
60fps 파일이지만 실제 Play Mode 녹화·지속60fps 성능 측정은 아니다.

필수 영상은 `videos/`에 있다:

- `A-B-C-1x-four-loops.mp4` — 1440×480,4초240프레임.
- `B-1x-four-loops.mp4`, `C-1x-four-loops.mp4` — 원속도4회 반복.
- `B-0.5x.mp4`, `C-0.5x.mp4` — 각2초120프레임.
- `B-peak-360.mp4`, `C-peak-360.mp4` — 기준60ms 고정,2초120프레임.
- `B-animated-orbit-1x.mp4`, `C-animated-orbit-1x.mp4` — 재생 중 카메라 회전.
- `B-proxy-context-1x.mp4`, `C-proxy-context-1x.mp4`.
- `B-individual-stroke-debug-1x.mp4`, `B-attached-red-1x.mp4`, `B-independent-discharge-1x.mp4`.

`comparisons/A-B-C-absolute-time-sequences.png`, `A-B-C-55ms.png`, B/C 5시점 이미지,
원본 PNG와 `videos-manifest.json`, `pixel-time-metrics.json`도 보존했다.
완성 MP4를 다시 디코드한 `decoded-B-1x.png`, `decoded-B-orbit.png`를 확인했다.
영상 제목의 Peak60ms는 검수 기준 포즈이며 모든 획이 동시에 최대가 되는 시각은 아니다.

66.7ms 기준 유색 외곽 bbox: A320×269px /B318×272px /C318×272px.
카메라·해상도·기본 방향·크기를 유지해 확대만으로 차이를 만들지 않았다.
원속도 표본에서 각 획이 서로 다른 시각에 없어지고 후행 방전이 남는 것은 확인됐다.
하지만 **B가 A보다 강한 파열감이라는 미술적 결론은 확보하지 못했다.**
현재도 넓은 두 획의 겹침이 하나의 검정 덩어리/날개처럼 보이는 문제가 남는다.

## 13. B/C 다각도 비교

지정5시점에서 검정·부착 빨강이 사라지지 않았고 실제 앞뒤 깊이를 갖는다.
그러나 측면에서는 넓은 획이 뾰족한 날개/조각으로 읽힐 수 있고,
60ms 고정 회전에서 B/C 차이는 작다. 자유 카메라의 미술적 성공을 선언하지 않는다.
C가 별도 큰 중심 물체로 돌아가지는 않았지만, 그 이유 중 하나가 보조 요소의 약한 가시성이다.

## 14. 도로·캐릭터 구도

기존 QA 대리물만 읽기 전용으로 사용했다. 실제 Fighter/Health/Collider·피해·HUD는 없다.
두 인물의 접촉 근처에 재생되지만 실제 타격 이벤트에서 위치 정확성을 검증한 것은 아니다.
큰 검정 획이 상체를 가릴 수 있고, 붉은 독립 선이 도로 배경에서 분리되어 보인다.
이 분리는 독립 에너지의 단서이기도 하지만 현재는 wire처럼 읽히는 한계가 더 크다.

## 15. 기존 소멸감 유지 여부

외곽 우선·중심 후행·긴 획 폭 축소/끝 후퇴/구간 끊김 규칙은 유지했다.
55ms 검정 단독14,848px →260ms73px,340ms에는 검정0과 별도 빨강113px를 확인했다.
다만 소수의 큰 획이 순서대로 없어져 조각이 단순히 지워지는 느낌이 남을 수 있다.
사용자가 좋아한 이전 소멸의 만족감과 같다는 주장은 하지 않는다.

## 16. 기술 검증 / FAIL 보존 / Console

`run-001/results.json` 단일 실행: **11 PASS /1 FAIL /0 SKIP**.
FAIL은 `BCDifferOnlyByOptionalDensity` 마지막 조건(정면35ms C 추가 기여>0)이다.
기대값>0px /실제0px. 가림 계측 이후에도 원본 FAIL을 PASS로 바꾸지 않았다.
중심 ON/OFF의 데이터/정점 동일성 조건은 그 실패 지점 이전에 통과했다.

PASS 범위: 새 FBX/Shape Key/마스크/Shader/직렬화 참조, 독립 수명·정점 운동,
A 원본 픽셀 동일, 부착 mesh/clip 동일, 검정·부착 빨강 동시 출현,
독립 방전의 실제 경로 변화·잔류·종료, 외곽 우선 소거,5시점/대리물,
설정 범위·레이어 독립성, 초기화·자원 정리·씬 보호.

첫 정면 표본0ms는 검정188px/부착 빨강10px. 이후1~12ms 표본에서도 함께 검출됐다.
3회 생성/샘플/종료 후 비영속 Mesh1→1 /Material135→135 /Renderer75→75.
검사 시점의 Editor 전역 수이며 장시간 누수·GPU/overdraw 성능 검사는 아니다.
배열/BakeMesh/법선 갱신의 CPU·GC 비용과 보조 도로 Preview 자원은 남는다.

최종 Inspector/진단 UI 추가 후 재컴파일했다. 정상 합성 알고리즘은 위 실행과 동일하다.
신규 검사에서 Unity Error 로그0. 최종 Console/컴파일/씬 상태는 QA의 final JSON에 기록한다.
Console을 지우거나 과거 PASS4A 실패18건을 해결 처리하지 않았다.
전체 게임플레이 회귀·실제 전투 테스트는 독립 QA 범위라 재실행하지 않았다.

구현을 계속 덧붙여 가시성 FAIL이나 wire 문제를 가리지 않고 현 상태로 보존한다.
전체 시각 성공/전체 CODEX VALIDATED 완료로 보고하지 않는다.

## 17. 기존 자산 보호

새 QA의 `audit-final.json`에서 기존1,538개 파일 SHA-256과 이전 QA21,242개 size/mtime를
확인한다. 기존 원본 이미지·영상·V2 인포그래픽·모든 미커밋 파일도 포함한다.
REV1/2D/정적3D/Burst/Directional/Multi-Burst/L4L6/Coupled/Fractured/Gojo/
전투 계산/Scene/Prefab/Packages/ProjectSettings/잠금 문서는 변경하지 않았다.
`.slnx` 시작·종료 보호 기준 해시:
`738a77e1525b1ae38053bff206c8fd54ccff3500759ae0c9c201512188171b71`.
AutoTick·프레임률·Play Unfocused를 변경하지 않았다.

## 18. 최종 Git 상태

브랜치/HEAD 유지. staged0 /tracked 수정은 기존 `.slnx`1개.
기존 untracked128 +신규23 =151개. QA 영상·원본·결과는 ignore 경로에 로컬 보존한다.
staging/commit/push/fetch/merge/reset/clean/restore/branch/worktree 작업은 하지 않았다.

## 19. USER VERIFIED 필요 사항 / 질문 답변

현재 시제품을 기술적 독립 시간 설계와 비교 자료로 보존한다.
원속도 폭발감, 획의 먹물 미술 품질, 붉은 에너지의 전기성, 다각도 가독성,
중심 보조의 필요성, 소멸 만족감은 사용자 직접 검수 대상이다.

**새 획 군집이 Fractured D보다 레퍼런스에 가까운가?**
독립 타이밍·후행 방전이라는 구조는 분석 결과에 더 가깝다.
실제 조형/움직임의 시각적 우수성은 확보하지 못했다. 여전히 덩어리와 wire가 읽힌다.

**별도 검은 중심 본체 없이 폭발감을 만들 수 있는가?**
B만으로 검정 중심과 화면 점유는 충분히 생겼다. 이것이 충분한 타격감인지는 미확정이다.
획의 중첩이 다시 단일 물체처럼 보일 수 있다는 반례도 얻었다.

**중심 밀도 보강이 도움이 되는가?**
현재 기본값에서는 가림 때문에 추가 기여가 작다. 정면35ms에서는0px였고,
다각도30표본에서 최대186px다. C의 무게감 개선을 주장하지 않는다.

**빨강이 단순 outline을 벗어났는가?**
일부는 독립적인 경로·수명·늦은 점화를 갖지만,
시각적으로는 아직 각진 붉은 wire와 선명한 경계선 인상이 남는다. 목표 완전 달성은 아니다.

**다음에는 B/C 중 무엇을 발전시키는가?**
현 자료만으로는 추가 중심의 이득이 입증되지 않아 B를 조형 검토의 출발점으로 권한다.
이는 B의 최종 승인이나 다음 구현 착수 지시가 아니다. 사용자 판단 전 추가 합성·레이어·PASS는 시작하지 않는다.
