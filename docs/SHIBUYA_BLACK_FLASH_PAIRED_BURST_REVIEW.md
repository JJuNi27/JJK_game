# PASS 4H V2 — Paired Black-Red Burst Stroke R&D

2026-11-03 KST · LOCAL UNCOMMITTED · 독립 Editor QA.

**기술: CODEX VALIDATED(targeted). 미술: 미완성 / USER VERIFIED 대기.**
최종 단일 실행 `run-003`: **14 PASS / 0 FAIL / 0 SKIP**, 새 Unity 오류·경고 0.
이 결과는 기존 Stroke-first의 11 PASS / 1 FAIL을 대체하지 않는다.
실제 전투 REV1, 기존 B/C/Fractured/2D/원화는 그대로다.

## 1. Git 및 Unity 시작 상태

- 브랜치 `feat/shibuya-combat-mvp`, HEAD `4933b37a1e10380042981384bb92a4d356ce8107`.
- 기존 tracked 수정은 `unity/unity.slnx`뿐이며 기존 untracked R&D도 보호했다.
- Unity 6000.3.20f1 / Pipeline 127.0.0.1:7800 / Play stopped.
- `ShibuyaCombatMVP` clean / rootCount7. 씬 저장·폐기나 강제 포커스 전환 없음.
- AGENTS, handoff/current task/locked settings, 11-02 통합 인수인계,
  BLACK_FLASH_VFX, Fractured/Stroke-first 보고서·코드·Shader·Blender 원본을 확인했다.
- 기존 1,572개 파일의 SHA-256 및 Logs 54,610개 파일의 size/mtime를 새 QA baseline에 기록했다.
  후자의 숫자는 QA만의 개수가 아니라 자동 shader/import worker 로그까지 포함한다.

QA 루트: `unity/Logs/ShibuyaPass4HPairedQA/20261103/`.

## 2. 기존 Stroke-first B의 한계

기존 B는 표면 일부의 authored 부착 발광과 별도 3D 방전2개를 사용한다.
넓은 검정 획의 대부분 외곽이 붉게 둘러싸이지 않고, 후반에는 붉은 선이 내부를 가르거나
독립 wire가 주인공이 된다. 사용자 정정에 따라 이를 새 기본 단위의 정답으로 사용하지 않았다.

기존의 78.7%→33.3% 외곽 점유율은 이번 품질 목표가 아니다.
원본 B는 새 CONTROL 경로에서 원래 `BlackFlashStrokePreview(profile,1)`로 그대로 렌더한다.

## 3. 단일 Paired Stroke 제작 방식

새 Blender 원본과 FBX에 다른 중심선·폭·깊이·twist를 작성했다.
5개 중 첫 입체 파열만 표시하는 PAIR를 먼저 출력했다(`pair-001`, `pair-002`).
첫 출력에서 결합은 작동했지만 찢김이 약해, 새 후보만 끝 갈라짐과 단면 절단을 보완했다.
기존 후보의 geometry/algorithm은 덮어쓰지 않았다.

STEP A에서 확인한 것은 **단일 결합의 기술적 동작**이다. 최종 조형 합격은 아니다.
둥근 뿌리와 뾰족한 끝 때문에 화살촉·불꽃 덩어리처럼 읽히는 문제가 남는다.
CLUSTER는 이러한 결함을 숨기는 완성품이 아니라 독립 수명·중첩 검수용 조합이다.

## 4. 검은 Stroke의 3D 구조

- 굵은2 / 가는3개의 서로 다른 authored 경로. 동일 획의 회전 복제가 아니다.
- 각45단면×16방향+양끝 cap = Blender722정점/1,440삼각형.
- 총3,610정점/7,200삼각형, 각 nonmanifold0. Unity import 후 UV/normal seam으로 총5,502정점.
- 실제 입체 폐곡면과 Basis/Peak/Tear. QA는 `BakeMesh` 결과를 사용한다.
- 정점 색 R은 소거 정보, B는 끝 갈라짐의 횡단 정보다.
- BlendShape, 개별 이동·회전, fragment 단위 찢김·외곽 소거를 분리했다.
- PAIR 55ms 실제 월드 Z폭0.6964m, 55→140ms 정점 RMS 이동0.2958m.

평면 카드를 늘어놓거나 기존 33개 가지 그래프를 재사용한 구조는 아니다.
그러나 기하학적으로 3D라는 사실만으로 칼날·리본 인상을 완전히 배제했다고 주장하지 않는다.

## 5. 붉은 Rim의 구현 방식

**3D 검정 표면 + 화면 공간 가시 경계 합성**을 선택했다. 월드 공간 발광 shell은 아니다.

1. 검은 표면과 도로·캐릭터 대리물을 원래 색으로 렌더한다.
2. 같은 camera, baked vertices, Transform, clip 계산으로 식별 마스크를 렌더한다.
   R=가시 파열 / G=Pair ID / B=정규화 view depth. 대리물은 검정 depth occluder다.
3. 마스크에서 외부 및 새 찢김 구멍의 경계를 추출해 붉은 에너지를 합성한다.
4. 다른 Pair가 뒤에 있는 **실제로 보이는 앞쪽 Pair의 접경**만 약하게 추가한다.
   완전히 가려진 메시 테두리는 생성하지 않는다.

기본값: 외곽2.7px(화면 높이480 기준), 밝기1.35, 불규칙성0.45,
가시 겹침 경계 강도0.4, 검정(.002,.001,.003), 빨강(1,.003,.016).
불규칙성은 폭과 밝기에 작용하고, 외곽을 무작정 끊거나 낮은 점유율로 제한하지 않는다.
알파 합성으로 최대 한 번 기록하므로 Pair 수에 따라 additive가 누적되지 않는다.

한계: 화면상 halo는 물리적 공간 광원이 아니며, foreground occluder 경계로 몇 픽셀 번질 수 있다.
픽셀 폭이므로 월드 거리감·아주 얇은 원거리 형상의 처리와 실제 전투 카메라 도입은 미검증이다.
가시 접경은 깊이차0.1m를 내부 판별 기준으로 사용한다. 이 presentation 임계값은 본게임 채택 시
별도 Data Asset 튜닝 대상으로 검토하며, 이번 독립 QA에서 gameplay 값으로 사용하지 않는다.

## 6. 외곽 추종·변형·소거 검증

- 0~11ms를1ms 간격으로 실제 렌더: 검정·빨강 첫 가시 표본 모두0ms.
- 12/55/130/180ms PAIR에서 불필요한 불투명 내부 빨강0px.
- 위4표본의 가시 경계는 모두2px 이내에 빨강이 있었다. 빨강의 외부 최대 이탈 거리4px.
  이는 결합 확인용 측정이며 외곽 점유율 자체를 미술 품질 점수로 삼지 않는다.
- 130ms의 찢김 ON/OFF 실제 식별 마스크 차이619px.
- 검정 면적55ms6,725px →180ms1,401px. PAIR 종료 후240ms 검정/빨강 모두0.
- 동일 clipping 결과에서 경계를 도출하므로 변형·절단·소거의 새 외곽이 동기화된다.

원본: `run-003/results.json`, `run-003/contour/`.
추가 영상 픽셀 계측: `capture-001/contour-follow-metrics.json`.

## 7. 여러 Pair의 독립 애니메이션

단위ms. 전부 QA 실험값이며 원작에서 측정한 엔진 값이 아니다.

|Pair|등장|Peak|찢김 시작|외곽 소거|종료|
|---|---:|---:|---:|---:|---:|
|0 굵은 우상|0|22|55|85|225|
|1 굵은 반동|7|35|85|120|280|
|2 가는 상단|16|32|50|70|165|
|3 가는 하단|28|54|90|120|255|
|4 깊이 파열|49|71|120|170|330|

Pair 내부 검정/빨강은 공통 수명이며, Pair별 시작·Peak·찢김·소거·종료는 다르다.
새 중심 Mass는 없다. 보조 방전은 기본OFF이며 원본 B의 bolt logic을 별도 소유 인스턴스로만
선택적으로 사용한다. 원본 B 데이터는 수정하지 않는다.

## 8. Pair 간 붉은 중첩 문제

초기 union 외곽만 사용했을 때 겹친 검정들이 너무 합쳐져 보였다.
가시 ID/depth 경계를 추가해 앞쪽 Pair의 구분을 약하게 남겼다.
55ms 가시 접경 강도0→1 변경 시 실제206px가 변했다.
이후 검정 내부에서 **인접한 가시 Pair 경계와 관계없는 빨강은0px**였다.
한 번의 bounded 합성이므로 여러 붉은 shell이 과도하게 더해지는 구조는 아니다.

다만 가시 ID 경계가 충분한 입체감을 보장하지는 않는다. 근접 캡처에서는 접경 일부가
가는 붉은 선으로 읽히며, 군집의 중앙 검정이 여전히 하나로 합쳐져 보이는 각도가 있다.

## 9. CONTROL / PAIR / CLUSTER 비교

같은 크기1, 회색 배경, camera distance8/FOV40, 동일 절대 age를 사용했다.
PAIR는 단일 획의 기술·조형 검수이며 CONTROL 대비 전체 규모의 우열을 비교하지 않는다.
CONTROL과 CLUSTER의55ms 비교는 빨강이 검정 외곽에 붙는 차이가 명확하다.
CONTROL의 독립 wire와 내부 붉은 획은 새 후보의 기본 표현에서는 제외됐다.

하지만 CLUSTER도 두 굵은 획의 뿌리가 합쳐져 중앙 덩어리로 보인다.
정면은 날개/비대칭 별, 상단은 수평 덩어리+가는 팔처럼 읽힐 수 있다.
이번 결과로 CLUSTER를 자동 최종 후보로 선정하지 않는다.

## 10. 원속도 평가 및 자료

`capture-001/videos/`에60fps mp4 17개를 생성하고 실제 압축 영상을 재디코드해 확인했다.
한 사건1초(60프레임, 실제 파열 최대330ms), 반복판4초(240프레임).
0.5배속은 한 사건2초(120프레임)이며 원속도와 별도다.
타임스탬프는0-based frame/60, half는frame/120의 명시적 age다.

주요 파일:

- `PAIR-1x-four-loops.mp4`, `PAIR-0.5x.mp4`, `PAIR-peak-360.mp4`
- `CLUSTER-1x-four-loops.mp4`, `CONTROL-vs-CLUSTER-1x-four-loops.mp4`
- `CLUSTER-peak-360.mp4`, `CLUSTER-animated-orbit-1x.mp4`
- `PAIR-black-1x.mp4`, `PAIR-rim-1x.mp4` 및 CLUSTER 분리 영상
- `CLUSTER-proxy-context-1x.mp4`

정상 속도 인코딩과 전 프레임/인접 표본의 존재는 확인했다.
사람의 연속 시청으로 타격감을 승인한 것은 아니다. 초반빠른 등장→형상 유지→후반 해체는 있으나
형태가 통째로 움직이는 구간과 둥근 잔류 조각 때문에 원작의 짧은 파지직 파열감에 아직 차이가 있다.
오프라인 Edit Mode GPU 영상이며 실제 Play Mode60fps 성능 측정이 아니다.

## 11. 360도 및 재생 중 회전

55ms 고정 Peak, 120프레임×3도=360도.
PAIR 최소 검정3,876px/빨강688px, CLUSTER 최소 검정7,005px/빨강2,209px.
전120프레임에서 두 레이어가 존재했다. 이는 표시 누락 검증이며 미술 합격 판정이 아니다.
정면/45도/측면/후면/상단 비교와 재생 중 회전은 별도 제공한다.

측면에서 평면 한 장으로 사라지지는 않는다. 그러나 순수 검정 무광이라 깊이는 실루엣·parallax에
의존하고, 넓은 한 덩어리나 칼날처럼 보이는 각도는 여전히 남는다.
고정 Peak 회전과 실제 변형 중 회전을 혼동하지 않는다.

## 12. 기존 레퍼런스와의 차이

기존 `ShibuyaBlackFlashLayerAudit/20261102/key-evidence.png`를 다시 직접 확인했다.
로블7.400/7.633/12.733초, 주팬퍼14.533/14.800/15.000초의 검붉은 파열을 참고했다.
원본 영상·V2 인포그래픽·레이어 원화는 변경하거나 Assets로 옮기지 않았다.
이번에는 V2 인포그래픽의 내부 빨간 선처럼 보이는 예시 대신 **사용자 정정의 외곽 결합**을 우선했다.

레퍼런스는 더 길고 날카로운 먹물 획, 짧은 방향 변화, 다양한 폭과 잔류 방전이 읽힌다.
이번 결과는 검정/빨강 관계는 더 직접적이지만 외곽이 네온 선처럼 균일하게 읽히는 구간,
굵은 뿌리, 별/날개형 군집이 남는다. 원작의 렌더링 내부 구조는 여전히 미확인이다.
화면 반전·압력선·흰 섬광·카메라 충격을 추가해 본체 문제를 가리지 않았다.

## 13. 생성 파일 및 QA 메뉴

새 파일21개:

- 본 보고서.
- `tools/blackflash_paired_burst.py`, `tools/BlackFlashPairedBurst.blend`,
  `tools/blackflash_paired_evidence.py`.
- `unity/Assets/Shibuya/Editor/BlackFlashPaired3D.meta`.
- `BlackFlashPaired3D/` 안의 다음8개와 각 `.meta`:
  `BlackFlashPairedProfile.cs`, `BlackFlashPairedPreview.cs`, `BlackFlashPairedWindow.cs`,
  `BlackFlashPairedValidation.cs`, `BlackFlashPairedSurface.shader`,
  `BlackFlashPairedContour.shader`, `BlackFlashPairedBurst.fbx`, `BlackFlash Paired QA.asset`.

메뉴: **JJK Game → 시부야 PASS4H → 흑섬 Paired Burst Stroke R&D**.
Play Mode 진입 불필요. CONTROL/PAIR/CLUSTER, 검정/붉은 외곽/합성/식별 마스크,
원속도/0.5배속/반복/시각 슬라이더/5시점/회전/대리물/자원 정리를 제공한다.
Inspector는 scoped CustomEditor/PropertyDrawer + SerializedProperty로 한국어 표시한다.
Undo, object picker, foldout과 기본 편집을 유지한다.
고정된5개 Pair 각각의 scale(XYZ 폭·길이·깊이), 회전, 이탈 이동, 시작/Peak/찢김/소거/종료,
공통 외곽 폭·밝기·불규칙성·가시 접경 강도·찢김 강도·보조 방전을 조절한다.
외곽 추종 자체는 항상 동일 마스크에서 계산하며, 분리되게 만드는 가짜 지연 수치를 추가하지 않았다.

## 14. 테스트와 실패·경고 이력

|새 실행|결과|해석|
|---|---|---|
|run-001|12 PASS /0 FAIL /0 SKIP|union 외곽. native 수량/오류 검사, 경고 gate는 미포함|
|run-002|13 PASS /0 FAIL /0 SKIP|가시 접경 추가. 경고 gate 미포함|
|run-003|14 PASS /0 FAIL /0 SKIP|최종 단일 실행, 오류·경고 gate와 RT 상태 복원 검사 포함|

12+13+14로 합산하지 않는다. 최신 단일 결과는14개다.
영상 회전 가시성 계측2개는 별도 `orbit-visibility-checks.json`이며14개에 중복 합산하지 않는다.

초기12/13 PASS 뒤 Console 확인에서 `Releasing render texture that is set to be RenderTexture.active!`
경고를 발견했다. 누수 수량은 증가하지 않았지만 활성 RT 상태 복원이 부족했다.
원문 `console-before-rt-fix.json`을 보존하고 Render의 try/finally 복원 및 release 방어를 추가했다.
최종 검사는 외부 sentinel RT 보존·resize·dispose 및 촬영본55ms와 픽셀 동일성까지 확인했다.
최종 native 수량 전후 동일: Mesh1/1, Material149/149, Renderer75/75, RT43/43.
이는 Editor 전체 비영구 객체 수의 상대 비교이며 본 시제품 소유 자산 총수나 GPU 메모리 측정값이 아니다.

컴파일 정상 / 두 새 Shader 오류 없음 / 최종 Console 실제 오류0, 기존 경고3.
마지막 실행 중 새 오류·경고0. 과거 Pipeline 버퍼의 오류는 신규 오류로 해석하지 않았고 지우지 않았다.
Blender 썸네일 홈 경로 쓰기 경고는 있으나 blend/FBX export는 성공했다.

재현: Editor 연결 후 `Prepare()`, `PhaseOne()`, `CaptureEvidence()`, `Run()`을 순서대로 호출한다.
`TargetState`는 로컬 `capture-001`을 픽셀 대조 자료로 사용한다.
모든 실행은 새 번호 폴더에 기록되며 과거 결과를 덮어쓰지 않는다.
기존 `BCDifferOnlyByOptionalDensity`의 정면35ms0px FAIL은 그대로 남는다.
중심 보조가 필요 없다는 근거로 재해석하지 않았다. PASS4A 미해결18건도 별도 유지한다.

리소스/성능 한계: 480화면의 새 owned ARGBHalf RT3개는 약5.27MiB
(PreviewRenderUtility·depth·원본 비교 렌더링 비용 제외). 최대2048에서는96MiB다.
화면당 두 scene pass와 약66개 mask/scene texture fetch/pixel의 후합성이 필요하다.
GPU 타이밍·실제 전투 동시 발생 성능은 측정하지 않았으며 production 최적화가 끝난 구조가 아니다.

## 15. 기존 자산 보호

baseline 1,572개 파일의 SHA-256 전부 동일. 기존 코드/Scene/Prefab/Data/Packages/ProjectSettings/
Gojo/Domain/F aura/USER VERIFIED 문서, 원화·로컬 레퍼런스·미커밋 R&D를 보존했다.
CONTROL과 원본 B를12/55/130/240/340ms 동일 조건에서 비교해 모두0px 차이였다.

기존 Logs 54,610개 중 자동 worker/shadercompiler 로그9개만 Unity import/compile 과정에서 갱신됐다.
나머지54,601개는 size/mtime 동일하며, 기존 QA 원본·실패 XML·영상의 삭제/덮어쓰기는 없다.
QA 전부를 새로 해시 계산한 검증으로 확대하지 않는다.
실제 전투 이벤트/카메라/audio를 수정하거나 Play Mode를 실행하지 않았다.
AutoTick/프레임률/PlayUnfocused 변경도 없다.

## 16. 최종 Git 상태

브랜치·HEAD 유지. 기존 `.slnx` tracked 변경1개 유지, staged0 / untracked172개.
새21개는 전부 독립 QA/제작 원본/보고서다. 기존 untracked와 함께 로컬 보존한다.
`.slnx` SHA-256은 전후 동일:
`738a77e1525b1ae38053bff206c8fd54ccff3500759ae0c9c201512188171b71`.
새 Unity 자산의 meta/GUID 참조와 전체 새 파일 목록은 `audit-final.json`에 기록한다.
staging/commit/push/fetch/merge/reset/clean/restore/새 branch/worktree는 수행하지 않았다.

## 17. USER VERIFIED 필요 항목 및 두 질문의 답

1. 메뉴에서 PAIR → 검정/외곽/합성을 전환하고0/55/130/180/240ms를 비교한다.
2. 측면/상단/자동 회전으로 부피와 외곽 결합을 확인한다.
3. CLUSTER 원속도 반복 후 CONTROL과 비교한다. 분리된 획들의 폭발인지, 별·날개 덩어리인지 판단한다.
4. 가시 접경 강도0~1의 구분과 붉은 외곽의 균일한 네온 인상을 검수한다.
5. 대리물 배경에서 크기·검정 가림·전투 접촉 구도를 판단한다. 실제 전투를 교체하지 않는다.

**Q1. 검은 파열 하나를 붉은 에너지가 감싸는 결합 단위를 제대로 구현했는가?**

기술적으로는 구현했다. 실제3D 형상의 가시 외곽·찢김·소거에 붉은 경계가 결합되며
내부 고정 선이나 별도 wire에 의존하지 않는다. 다만 화면 공간 QA 합성이며,
먹물 같은 조형과 발광의 미술적 완성은 아직 부족하다.

**Q2. 이 결합 단위 여러 개가 독립적으로 폭발하면서 하나의 흑섬으로 읽히는가?**

개별 생명주기·변형·이탈과 군집 합성은 기술적으로 구현했다.
하지만 원속도에서 원작 흑섬처럼 읽힌다는 미술적 합격은 확정하지 않는다.
굵은 뿌리/날개·별형 구도/유사한 외곽 광량/둥근 잔류가 남아 **미술적으로 불완전**하다.
자료를 전달하고 사용자 피드백을 기다린다. 실제 전투 교체나 후속 PASS는 진행하지 않는다.
