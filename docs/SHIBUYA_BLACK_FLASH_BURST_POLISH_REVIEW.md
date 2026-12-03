# PASS 4H — 3D Burst Polish 2차

2026-11-02 / LOCAL UNCOMMITTED / **CODEX VALIDATED: 아래 targeted 기술 범위만** /
**PENDING USER VISUAL REVIEW · 미술적 목표는 부분 달성**.

## 1. Git / Unity 시작 상태

- 브랜치 `feat/shibuya-combat-mvp`, HEAD `4933b37a1e10380042981384bb92a4d356ce8107`.
- 시작 상태: tracked 수정 `unity/unity.slnx` 1개, untracked 32개(기존 정적3D 16개 + Burst 16개), staged 0.
- Unity 6000.3.20f1 / Pipeline 127.0.0.1:7800. Play stopped, compiling false.
- `ShibuyaCombatMVP` clean / rootCount 7. 씬 저장·Play 전환·실제 Windows 화면 조작·강제 포커스 전환 없이 Edit Mode Preview Scene만 사용했다.
- 기존 문서·자산 1,439개 SHA-256과 기존 관련 QA 12,719개 크기/mtime를 먼저 기록했다. 이 보고서는 새로운 로컬 결과이며 원격에 저장된 것으로 표현하지 않는다.

## 2. 기존 영상과 레퍼런스의 구체적 문제

필수 handoff/current task/locked settings/통합 handoff/BLACK_FLASH_VFX와 기존
Art-Directed, Peak Mass 3D, Burst 3D 보고서·코드·FBX·프로필을 읽었다.
기존 Burst의 원속도 영상과 프레임, `흑섬_레이어.png`, 기존 4포즈 atlas 및
2D L2의 실제 렌더를 대조했다. 원본 영상은 이번에도 직접 디코드했다.

- `_local_refs/videos/blackflash_refs/로블_흑섬.mp4`: 1.3~2.3초 Manji 구간 표본. 화면 암전/강조 → 큰 검붉은 파열과 가는 장거리 획 → 연기·분리된 잔류로 바뀐다.
- `_local_refs/videos/blackflash_refs/주팬퍼_흑섬.mp4`: 66.5~67.5초 나나미 구간 표본. 흑백 충격 → 방향성 있는 검붉은 획 → 크게 연결된 질량 약화·분산된 잔류가 관찰된다.
- 표본 접촉시트: 새 QA 루트의 `reference-roblox.png`, `reference-phantom.png`.

이는 30fps 녹화본의 관찰이며 원작 내부 메시·셰이더·시뮬레이션 프레임을
확인한 것이 아니다. 전체 합성 레퍼런스에는 L0/L1/L3/카메라·색 변화가 있으므로
이번 회색 배경 L2-only와 동일 조건 비교라고 주장하지 않는다. 직접 연속 재생으로
사람처럼 지각 검수한 것과도 구분한다. 생성 영상은 사용자 원속도 검수용이다.

기존 Burst 정면 480×480 프레임의 RGB<35 영역을 4방향 연결 성분으로 조사했다.
가장 큰 검은 연결 성분은 약 80ms에 26,846px이며, 230ms에도 23,722px로
약 88%가 남는다. 자기 최대 연결 면적의 절반 이상인 표본은 30~246.7ms,
약 216.7ms 구간이다. 설정상 해체 시작은 160ms지만 화면에서 큰 덩어리가
더 오래 버틴다. 연결 성분은 화면 측정이며 메시의 실제 연결 토폴로지가 아니다.

## 3. BASE의 강점과 한계

실제 imported Peak/Tear 정점 변형, 8부분의 독립 위치·회전, 균열/침식,
정면·측면·상단에서 사라지지 않는 3D 범위는 유지할 가치가 있다.
반면 작은 뾰족점 반복, 측면의 판·칼날 같은 덩어리, 큰 질량의 체류시간과
짧은 비산 획 부족이 단단한 물체 인상을 만든다. 2D 원화는 더 가늘고 긴
비대칭 획과 빈 공간이 많다. 현재 3D는 그 미세한 조형을 충분히 옮기지 못했다.

## 4. T — 본체 시간만 변경

원본 프로필을 메모리에 복제한 뒤 새 QA 프로필의 다음 값만 적용한다.
원본 Data Asset, Shape Key 정점, 분리 이동·회전의 최종 크기, 색·셰이더는 유지한다.

|항목|BASE|T / TF|
|---|---:|---:|
|기준 분출 시간|55ms|38ms|
|Tear 시작|45ms|30ms|
|Breakup 시작|160ms|110ms|
|객체 종료 시각|340ms|340ms|

- 부위별 분출 시간 배율: `1 / .72 / 1.15 / .90 / 1.08 / .82 / .95 / 1.02`.
- 부위별 시작 지연(ms): `0 / 4 / 6 / 1 / 8 / 2 / 7 / 4`.
- 실제 부위별 분출 도달은 약 31.4~49.7ms. 38ms는 전 부위 동시 완성 시각이 아닌 기준값이다.
- 초기 곡선 `(시간,값)`: `(0,0),(.12,.63),(.45,.95),(1,1)`.
- 해체 곡선: `(0,0),(.25,.45),(.55,.90),(1,1)`.
- 전체 root scale, Time.timeScale, 전체 재생 속도를 변경해 만든 후보가 아니다.

12ms 표본의 부위별 Peak 가중치 편차는 27.07%p였다. 40→130ms 실제 정점
변위 RMS는 0.245m. 초기 펼침과 후반 찢김이 같은 정적 메시 확대가 아닌 것을 확인했다.

## 5. F — Black Rupture Fragments 구조와 움직임

새 Blender 원본에 6개의 서로 다른 휘어진 먹물 획을 작성했다. 각 획은 5개의
수작업 제어 단면, 불규칙 폭, 얇은 실제 두께와 닫힌 표면을 갖는다. 무작위 삼각형,
방사형 가지 그래프, 33획 성장 코드를 쓰지 않는다. 형상 길이 .53~.91m이며
획마다 폭·굽음·끝이 다르다. 완벽한 유체나 고급 먹물 조형은 아니다.

방출점은 새 QA의 authored Peak 탐색점에 가장 가까운 **해당 본체 부분의 정점**을
선택하고, 실제 방출 시각의 변형된 표면 위치를 샘플링한다. 화면 실루엣 경계를
실시간으로 검출하거나 균열 토폴로지에서 뽑는 방식은 아니다. 따라서 일부 각도에서
본체에 가리는 한계가 있다. 임의의 주변 공간에서 생성하지는 않는다.

|획|시작(ms)|수명(ms)|비산 거리(m)|주요 방향|
|---|---:|---:|---:|---|
|0|18|100|1.10|우상·앞|
|1|26|80|1.00|좌측·약간 위/뒤|
|2|43|115|1.05|좌하·앞|
|3|58|90|1.10|앞·약간 위|
|4|70|75|.90|뒤·좌상|
|5|83|100|1.00|우하·앞|

본체 표면에서 출현 → 초반 급격한 실제 위치 이동 → Whip Shape Key와 회전으로
휘어짐 → 같은 표면의 국소 clip 침식 → 수명 종료 순서다. 전역 Alpha Fade가 아니다.
이동 곡선은 수명의 15%에 거리의 45%, 50%에 86%를 이동한다.
수명 15%(약 11.25~17.25ms)에서 .405~.495m, 평균 27.39~37.50m/s를 측정했다.
이는 QA 월드 단위 측정이며 최종 전투 밸런스 속도가 아니다.

첫 실험에서는 획이 너무 작게 묻혔다. `run-001`, `capture-001`, 최초 프로필 사본을
보존한 뒤 새 QA 프로필만 보완했다. 개수6은 유지하고 크기1→1.25, 폭1→1.4,
거리 .58~.72→.90~1.10m로 조정했다. 최종 75ms 단독 검은 픽셀은 F991 / TF972.
초기 F435 / TF430보다 늘었지만 합성에서는 여전히 보조적인 존재감이다.

## 6. TF — 결합과 원인 분리

BASE는 원본 재생, T는 본체 시간만, F는 원본 본체 + 획, TF는 T 본체 + 동일 획
프로필이다. 네 경우가 별도 선택 가능하다. BASE/F 본체와 T/TF 본체를 격리하여
12/55/130/240ms에서 픽셀 차이0을 확인했다. BASE/원본도 픽셀 차이0이다.

획의 설정·자산은 F/TF에서 같지만 방출 표면을 실제 해당 시각에 샘플링하므로
T의 변형 속도 변화에 따라 F와 TF의 초기 앵커 위치가 달라진다. 이 상호작용을
감추고 완벽하게 동일한 획 월드 궤적이라고 설명하지 않는다.

## 7. Peak 윤곽 개선 여부

**원본 본체의 톱니를 직접 수정하지 않았다.** Shape Key 정점 대응과 T/F 비교를
지키기 위해 별도 6획으로 길이·곡면·비산 대비를 추가했다. 이로써 일부 외곽은
바뀌지만 큰 질량의 반복 뾰족점은 남는다. 선택적 S 후보는 만들지 않았다.
이 부분은 미완 미술 과제로 남긴다. 전체를 새로 만들거나 Subdivision만 적용해
해결됐다고 주장하지 않는다.

## 8. Blender / FBX / Shader 구현

- Blender 5.2.1 LTS background + `tools/blackflash_rupture_fragments.py`.
- `tools/BlackRuptureFragments.blend` → 새 `BlackRuptureFragments.fbx`.
- 각 40정점 / 76삼각형 / nonmanifold edge0. Unity import 후 UV/normal 분리 포함 총475정점 /456삼각형.
- FBX `Whip` Morph를 실제 import, animation clip 없음, material import None, collider 없음.
- 기존 Burst shader를 참조만 하며 수정하지 않았다. `_Fracture=0`, 국소 `_Erode`를 적용하며 L3/붉은색 강조는 사용하지 않는다.
- Edit Mode 동일 프레임 스키닝 캐시를 피하기 위해 기존 본체8개와 새 획6개를 각각 하나의 소유 Mesh에 `BakeMesh`한다. 프레임마다 GameObject/Material/Mesh를 새로 생성하지 않는다.
- 별도 PreviewRenderUtility의 scene만 렌더한다. 기존 전투·입력·카메라·시간·씬에 연결하지 않는다.

이는 QA 경로의 리소스 정리 검증이다. 본게임 성능, GPU overdraw, 전체 VFX 합성
비용을 프로파일링한 것은 아니다. 최대14개의 개별 Renderer와 CPU Bake가 있으므로
향후 실제 전투 채택 시 합치기/스키닝/동시 발생 비용은 별도 검토해야 한다.

## 9. 새 파일 / 한국어 Inspector / QA 메뉴

새 파일15개(.meta 포함), 기존 파일 수정0개:

- 이 보고서.
- `tools/blackflash_rupture_fragments.py`, `tools/BlackRuptureFragments.blend`.
- `tools/blackflash_burst_polish_evidence.py`.
- `unity/Assets/Shibuya/Editor/BlackFlashBurstPolish3D.meta`.
- 위 폴더의 `BlackFlashBurstPolishProfile.cs`, `BlackFlashBurstPolishPreview.cs`, `BlackFlashBurstPolishValidation.cs`와 각각 `.meta`.
- `BlackRuptureFragments.fbx`와 `.meta`.
- `BlackFlashBurstPolish QA.asset`과 `.meta`.

메뉴: **JJK Game → 시부야 PASS4H → 흑섬 3D Burst Polish 2차**.

1. Play 없이 창을 열어 BASE/T/F/TF를 선택한다.
2. `전체 L2 합성 / 검은 본체만 / 보조 파열 획만`을 번갈아 본다.
3. `처음부터 재생`, 반복, 원속도/0.5배속, 고정 시각을 비교한다.
4. 정면/45도/측면/후면/상단 버튼이나 드래그로 회전한다.
5. `후보별 기준 Peak 고정`은 BASE/F55ms, T/TF38ms다. 동일 시간 비교는 슬라이더로55ms 등 같은 값을 지정한다.
6. `Inspector 설정 선택`에서 T 시각·곡선·부위별 시간 배율/지연, 획 개수/크기/폭, 이동/늘어짐 곡선, 침식 시작, 획별 표면 탐색점/방향/시각/수명/거리/회전을 한국어로 편집한다.
7. 편집 후 `변경한 설정 다시 읽기`. 초기값 복구 버튼은 이 새 QA 설정만 Undo 가능하게 복구한다. 기존 source를 변경하지 않는다.
8. 종료 시 `임시 자원 정리` 또는 창 닫기. 창 정리 시 Dispose한다.

SerializedProperty/GUIContent 기반으로 Undo와 기본 배열·오브젝트 편집을 유지한다.
직접 Windows UI를 조작하지는 않았으며 창과 동일한 Sample/Render/Capture/Dispose
경로를 Pipeline에서 호출했다. GUI 조작성 최종 확인은 사용자에게 남긴다.

## 10. 정면 / 측면 / 상단 비교

최종 캡처 경로:
`unity/Logs/ShibuyaPass4HBurstPolishQA/20261102/capture-002/`.

- `comparisons/view-{front,diagonal,side,rear,top}.png`: 모두 절대시각55ms, 열 BASE/T/F/TF.
- `comparisons/all-absolute-time-sequences.png`: 행 BASE/T/F/TF, 열12/25/55/90/130/180/240/300ms.
- `comparisons/nominal-peak-not-same-time.png`: 후보별 기준 Peak. 동일 시각 자료와 구분한다.
- `TF-body/`, `TF-fragments/`: 같은 시간의 레이어 격리.

정면에서는 T의 초기 확장과 빠른 해체가 가장 명확한 변화다. F는 일부 가늘고
휘어진 획이 외곽에 보이지만 큰 윤곽은 BASE와 비슷하다. 측면에서는 기존 겹친
판·단단한 덩어리 인상이 남는다. 상단에서도 본체는 사라지지 않지만 일부 보조 획은
얇아지거나 가려진다. 실루엣 전체가 원화처럼 바뀐 것으로 평가하지 않는다.

## 11. 원속도 영상 / 측정

위 capture-002의 `videos/`:

- `BASE-front-1x.mp4`, `T-front-1x.mp4`, `F-front-1x.mp4`, `TF-front-1x.mp4`.
- `TF-front-0.5x.mp4`.
- `TF-peak-held-orbit-4s.mp4`: 기준 Peak 고정, 카메라만360도 회전.
- `BASE-T-F-TF-1x.mp4`, `BASE-T-F-TF-1x-four-loops.mp4`: 2×2 원속도 비교.
- `TF-body-1x.mp4`, `TF-fragments-1x.mp4`: 단독 움직임.

Unity 실제 렌더를 설계 시각60Hz 표본으로 저장한 **오프라인** 영상이다.
앞 .12초 대기, 1초60프레임, 4회 반복4초240프레임, 회전4초120프레임/30fps.
0.5배속은 같은60프레임을30fps/2초로 구성했다. 광학 보간이나 실제 게임60fps
성능 녹화가 아니다. 인코딩·디코드 표본과 시간순 이미지를 확인했으며,
원속도 지각 만족도는 사용자가 영상/QA 창에서 판정해야 한다.

|측정|BASE|T|F|TF|
|---|---:|---:|---:|---:|
|최대 연결 성분(px)|26,846|27,274|27,151|27,275|
|자기 최대 연결 면적의 절반 이상인 구간(ms)|30~246.7|13.3~146.7|30~246.7|13.3~146.7|
|위 구간 길이(ms)|216.7|133.3|216.7|133.3|
|마지막 검은 픽셀 관측 표본(ms)|313.3|213.3|313.3|213.3|

측정 해상도16.67ms, RGB<35 /4방향 연결. 극소 픽셀·안티앨리어싱에 의존하는
마지막 표본은 객체 종료 시각이 아니다. 모든 객체의 수명 계약은340ms를 유지한다.
T는 화면상의 후반 질량을 약100ms 일찍 소거하므로 너무 짧다고 느낄 가능성도 있다.
`connectivity-and-bounds.json`에 표본 원값을 남겼다.

## 12. 이전 대비 개선 여부

시간·분출의 차이는 계측됐다. 12ms 검은 면적은 BASE12,372 → T20,026px,
초기 약62% 증가. 큰 연결 덩어리 체류 구간은 약38% 짧아졌다. 새 획은 실제 표면에서
움직이고 휘며 사라진다. 정적인 장식물을 추가한 것과는 다르다.
그러나 F만 추가했을 때 전체 인상 변화는 작다. TF가 최종적으로 더 좋다고
선정하지 않는다. 새 후보는 원인별 비교를 위한 시제품이다.

## 13. 아직 부족한 미술적 문제

- 큰 본체의 각지고 짧은 반복 돌출부는 그대로다. 핵심 잉크 질감 개선이 완료되지 않았다.
- 가는 획은 속도는 빠르지만 본체에 가리거나 너무 짧게 보여, 원속도에서 비산감이 약할 수 있다.
- 새 획 일부도 특정 각도에서는 쐐기·작은 칼날로 읽힐 수 있다. 좁은 곡면과 Whip만으로 먹물 인상이 보장되지는 않는다.
- 전부 검은 L2-only이므로 내부 깊이는 실루엣에 의존한다. 이를 가리기 위한 L3·흰 섬광·화면 반전·카메라 충격은 넣지 않았다.
- T의 빠른 후반 소거가 잔향 부족으로 느껴질 수 있다. 후속 레이어를 구현한 것으로 대체하지 않는다.
- 원화/레퍼런스 수준의 파열 질감과 강한 타격감은 아직 증명하지 못했다.

## 14. 테스트 / 실패 이력

`unity/Logs/ShibuyaPass4HBurstPolishQA/20261102/`:

- `blender-001/blender-export.json`: 새6획/Whip/nonmanifold0/export 근거.
- `run-001/results.json`: 최초6 PASS /0 FAIL /0 SKIP.
- `run-002/results.json`: 시각 수치 보완 후 **단일 실행6 PASS /0 FAIL /0 SKIP**.
- 최신 고유 검사 수는6이다. 두 실행을 합쳐12개 검사로 부풀리지 않는다.
- `capture-001/`과 `initial-experiment-profile.asset.txt`를 보존했다. 최종 자료는 `capture-002/`.

검사: FBX·참조/Whip import, BASE 원본 픽셀 일치와 T/F 분리, 부위별 실제 정점
변형과 빠른 해체, 표면 앵커 오차0·실제 이동·Whip·종료/재생 초기화, 다섯 시점과
레이어 렌더, 반복 생성/정리 후 Preview Scene/Mesh/Material/Root 누수 없음과
기존 source·씬·Time.timeScale 불변. 자동 검사 FAIL은 발생하지 않았다.
작게 묻힌 획은 자동 검사 실패가 아니라 캡처에서 확인한 시각 문제로 별도 기록한다.

기존 Burst7 PASS 등은 기존 기록을 재사용했고 대규모 게임플레이 회귀를 재실행하지
않았다. 이번 기술 PASS가 기존 전체 전투 경계 조건이나 미해결 PASS4A 기록을
해결한 것은 아니다.

컴파일 완료, shader 오류 없음. 최종 Editor ground truth Console 오류0 /경고3,
시작 때와 동일하다. Pipeline 누적 버퍼 error28/warn26은 현재 Editor 오류 수와
다르며 기존 도구 호출 이력이다. 버퍼/Console을 지우지 않았다.

## 15. 기존 자산 보호

`baseline.json` 1,439개 SHA-256 전부 동일. 기존32개 미커밋 자산과 실제 전투 REV1,
2D L2/L3·원화, 정적3D, Burst 원본, 문서, Scene/Prefab/Packages/ProjectSettings,
Gojo, 승인 전투·주력 데이터와 로컬 참조3개를 보존했다.
`old-qa.json`의 기존12,719개는 크기/mtime 전부 동일. QA 전체를 다시 SHA로
해시한 것과는 구분한다. 원본 영상·로그·실패 결과를 삭제/변경하지 않았다.

`unity/unity.slnx` SHA-256 전후:
`738a77e1525b1ae38053bff206c8fd54ccff3500759ae0c9c201512188171b71`.
기존 수정 상태 그대로다. Play stopped, 씬 clean/rootCount7. AutoTick·프레임률·
Play Unfocused·사용자 카메라 설정을 이번 작업에서 변경하지 않았다.

## 16. 최종 Git 상태

브랜치/HEAD 유지. staged0, tracked 수정은 기존 `unity/unity.slnx` 1개.
untracked47개 = 기존32 + 이번15개. 새 QA 원본/영상은 무시되는 `unity/Logs/`에
남고 레퍼런스는 로컬에 그대로 있다. staging/commit/push/merge/reset/clean/restore/
checkout/branch/worktree 생성은 하지 않았다.

## 17. 사용자 검수와 최종 답변

우선 2×2 원속도4회 반복과 TF 단독 원속도를 비교하고, QA 창에서 F 단독 획과
전체 합성을 번갈아 본다. 이후 Peak 고정 회전으로 측면의 단단한 덩어리와 획의
두께를 따로 판단한다. 비교 항목은 분출이 빨라졌는지, 작은 획이 실제로 읽히는지,
너무 빨리 사라지는지, 여전히 톱니/칼날·고체 인상이 큰지다.
최종 후보 선택과 미술적 합격은 USER VERIFIED 대기다.

**“검은 3D 물체가 움직이는 느낌을 넘어 충돌 순간 날카로운 검은 파열이 튀어나오고
찢어지며 흩어지는 느낌을 구현했는가?”**

**부분적으로 구현했다.** 빠른 비대칭 분출, 표면에서 이탈하는 가는 검은 획,
더 빠른 실제 분리·침식은 코드/렌더/측정으로 확인했다. 그러나 본체의 반복적인
각진 조형과 작은 획의 가림이 남아 있어, 강한 먹물 파열로 충분히 읽힌다거나
미술적 성공에 도달했다고 단정할 수 없다. 이번 결과는 비교 가능한 독립 QA
시제품의 기술 검증까지이며 실제 전투 REV1을 교체하지 않는다.
