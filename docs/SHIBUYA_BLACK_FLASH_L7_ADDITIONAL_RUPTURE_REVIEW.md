# PASS4H L7(가칭) — Additional Spatial Rupture R&D

2026-11-03 착수 / 2026-11-04 KST 마무리 · **LOCAL UNCOMMITTED / CODEX VALIDATED(targeted 기술) / L7 USER VERIFIED 대기**.

사용자가 임시 PASS로 지칭한 기존 G와 L4를 보존한 독립 Editor QA다. 대화의 명시적 선택에 따라 **BASE = G + P-CT(가시성 개선 풍압만)**. DP-Lite-CT를 기본 비교 기준으로 사용하지 않았다. 실제 전투 REV1을 교체하거나 새 이벤트를 연결하지 않았다.

**판단:** B3가 세트의 수·깊이·후반 잔류 차이로 가장 강한 추가 파열을 보여 준다. B2는 G를 읽기 쉽고 복잡도가 덜하다. 기술적으로는 단순 전체 흔들기가 아닌 실제 국소 절단·꺾임·XYZ 위치 변화가 있다. 다만 원작급 짜릿함·타격감이나 꽃/별 인상 완전 해소를 자동 합격 처리하지 않는다. 정지 프레임에서는 기존 G의 방사형 윤곽이 여전히 남는다.

## 1. 시작 상태와 보호 범위

브랜치 `feat/shibuya-combat-mvp`, HEAD `4933b37a1e10380042981384bb92a4d356ce8107`. 시작 staged0 / tracked modified `unity/unity.slnx`1개 / 개별 untracked271개였다. Unity6000.3.20f1 / Pipeline127.0.0.1:7800 ready, Play stopped, 실행 중 테스트 없음. ShibuyaCombatMVP dirty false/root7/TimeScale1, Console 오류0/기존 경고3.

AGENTS, CURRENT_HANDOFF/TASK, USER_VERIFIED_SETTINGS, BLACK_FLASH_VFX, CAMERA_PRESENTATION, UNITY_VALIDATION, reference README, 최신 Spatial Glow와 L4 Visibility 보고서 및 실제 렌더·Geometry·Shader·Profile을 읽었다. 오래된 handoff와 최신 로컬 WIP를 구분했다. 시작 기존1,675파일 SHA-256, 기존Logs73,727개 size/mtime, 원본ref6개 SHA-256을 새 QA 루트에 기록했다.

G/M/MG, D/T/DT, P/DP/DP-Lite, Visibility 후보, 이전 R&D, REV1, Gojo/Domain/F aura, 전투/피해/Zone/카메라/HUD, Scene/Prefab/Packages/ProjectSettings 및 기존 QA를 수정하지 않았다. Unity를 전면으로 가져오거나 Play Mode를 실행하지 않았고 AutoTick/프레임률/TimeScale/URP/Volume도 바꾸지 않았다.

QA 루트: `unity/Logs/ShibuyaPass4HL7QA/20261103/`.

## 2. 조형과 A/B/C 역할

G가 실제로 샘플링한 **기존 authored 3D 조형의55ms 포즈**를 읽어 일부 획만 별도 Mesh로 복제한다. G의 원본 메시·모델·blendshape를 쓰거나 수정하지 않는다. G의5획 세트를 통째로 여러 번 복사하거나 새로운 중심→끝 성장 가지 생성기로 되돌아가지 않았다.

| 세트 | 원형 획 | 점화~종료 설정 | 고정 위치 X/Y/Z(m) | 회전 X/Y/Z(도) | 길이·폭·깊이 배율 |
|---|---|---|---|---|---|
|A 긴 사선 교차|0,2|45–155ms|(.38,.24,.28)|(26,32,57)|(.78,.60,.80)|
|B 뒤쪽 짧은 단절|1,3|73–165ms|(-.36,-.24,.84)|(-35,-48,-48)|(.52,.57,.66)|
|C 가늘고 늦은 잔류|0|112–207ms|(.36,-.22,-.64)|(18,78,-22)|(.78,.30,.58)|

공유 원형을 사용하지만 획 조합·위치·깊이·방향·폭·시간·점멸 위상이 다르다. C는 A의 긴 원형과 계보를 공유하지만 더 가늘고 깊이 방향으로 돌린1획이다. 무작위 새 형상만으로 디자인을 결정하지 않았다.

처음에는 A/B/C의 시작 위치가 더 중앙에 가까웠다. 비교 후 뿌리가 한곳에 모여 별처럼 보이는 인상을 줄이기 위해 **새 L7의 위치값만 위 표처럼 분리**했다. 보정 전 `phase-001`, `capture-001`, 메모리 위치 비교 `offset-trial-001`을 보존한다. 최종은 `capture-002`. G와 P-CT는 이 과정에서 바꾸지 않았다.

## 3. '파지직'의 실제 동작

세트 전체의 애니메이션 회전이나 카메라 흔들림으로 대신하지 않는다.

- A16ms / B14ms / C12ms 간격의 고정 시드 위상으로 획 구간 포즈를 교체한다.
- 길이 방향 두 절단 위치가 위상에 따라 바뀌고 실제 fragment가 제거된다. 보정 후 A의 절단 폭을0으로 바꾼 대조와 실제 가시 mask가141픽셀 달랐다.
- 절단 뒤 구간은 국소 pivot을 중심으로 꺾이며 구간마다 다른 XYZ 변위를 가진다. 전체 root를 매 프레임 흔들지 않는다.
- B/C는 간헐적인 소등 위상을 갖는다. 뒤쪽 점화→가림→다른 포즈로 재등장하는 구간을 만든다.
- 후반에는 기존 원형의 erosion을 함께 적용해 조각을 해체한다. black silhouette 변화와 red edge는 같은 mask를 사용한다.

A의60.8→61.2ms 위상 경계에서 구간 정점 최대 변화 약0.263m, 월드 성분별 최대 X0.0427 / Y0.0969 / Z0.2413m. 같은 위상60.8→60.9ms에서는 동일 정점 배열을 유지했다. 카메라를 돌려도 Geometry 배열은 바뀌지 않는다. Unity Random의 전역 상태를 사용하지 않는다.

45/73/112ms부터 시차를 두고 시작하지만 서로 겹친다. 60ms에서1세트,78ms에서2세트,125ms에서3세트,180ms에서C만 활성,240ms에는0세트였다. 설정상 활성 종료와 화면상 소멸은 다르다. 60Hz 영상의 BASE 차분은 B1/B2 약50–133.3ms, B3 약50–183.3ms에 나타났다. erosion·소등·가림 때문에 설정 종료까지 매 프레임 보이는 것은 아니다.

## 4. 같은 세트와 다른 세트의 붉은 선 규칙

추가5메시와 G의 현재5메시를 공통 깊이 렌더에 넣는다. 픽셀별 **최전방 세트ID + 깊이**를 저장하고, 추가 세트별 가시 실루엣에서 외곽과 후광을 유도한다.

**같은 세트:** 여러 part가 같은 ID를 공유한다. part 번호 차이나 접합 깊이 차이를 red rim으로 만들지 않는다. 현재 픽셀이 그 세트의 검정이면 그 세트의 외곽을 내부에 더하지 않는다. 빈 절단 공간은 유지하며 실제 Geometry를 영구 합치거나 틈을 검정으로 메우지 않는다.

**다른 세트:** 앞쪽 세트의 붉은 외곽은 뒤쪽 검은 몸체 위에 보일 수 있다. 반대로 뒤쪽 외곽/후광이 앞쪽 검정을 뚫지 않도록 깊이를 비교한다. 모든 세트의 내부 경계를 무조건 없애서 하나의 덩어리로 만드는 방식과 다르다. 새 검정이 앞에 있으면 BASE에 이미 그려진 뒤쪽 G의 붉은 부분도 그 위치에서 가린다.

검증 결과:

- 같은 세트의 맞닿은 검증 형상: 불투명 몸체5,576픽셀 중 내부 red0.
- 실제 A authored 조형: 불투명 몸체1,039픽셀 중 내부 red0.
- A/B 앞뒤를 각각 바꾼 겹침 형상: 앞쪽 검정 위 뒤쪽 red 누출0.
- 앞쪽 외곽이 뒤쪽 몸체에 보이는 픽셀1,592개. 단순히 모든 접합 외곽을 꺼서 위 검사를 통과한 것이 아니다.
- 전경 벽의 뒤에서는 L7 ON/OFF 차이0. 도로·블록 캐릭터 대리물도 깊이 가림에 포함한다.

폭·후광 반경·색·밝기는 G를 기준으로 한 보조 배율이다. black은 불투명 cutout, red는 외곽/후광 합성으로 역할을 나눈다. 이는 카메라 가시 mask와 근접 depth sample을 사용한 화면 공간 외곽이다. 완전한 월드 볼륨 광산란이나 모든 얇은 AA 경계의 수학적 무결성을 주장하지 않는다. 근접 픽셀 경계의 계단·얇은 테두리 질감은 남을 수 있다.

## 5. BASE/B1/B2/B3 비교와 판단

| 후보 | 구성 | 관측 |
|---|---|---|
|BASE|보존된 G+P-CT|원래 기준. L7 없음|
|B1|BASE+A|주 방향과 사선으로 교차하는 추가 윤곽이 먼저 보임|
|B2|BASE+A+B|뒤쪽 짧은 점화/단절이 더해짐. G를 읽기 쉬운 균형 후보|
|B3|BASE+A+B+C|다른 깊이의 가는 후반 파열이 남음. 가장 강한 다방향 변화, 중앙 복잡도도 가장 큼|

최종 원속도 프레임의 BASE 대비 최대 변경 픽셀 B1 4,936 / B2 6,407 / B3 8,331. 이는 합성 기여량이지 타격감 점수가 아니다. 고정125ms 360°에서 각도의 최소 추가 픽셀은 B1 3,456 / B2 5,160 / B3 7,628로 세 후보 모두 특정 각도에서 완전히 사라지지 않았다.

**제 판단:** 요청한 '여러 검붉은 파열 세트가 잠깐 살아 움직이는 느낌'에는 B3가 가장 가깝다. 후반 C가 분명한 차이를 준다. B2는 과밀을 덜 감수하는 대조로 같이 볼 가치가 있다. B3의 모든 시각이 무조건 더 좋은 것은 아니다. 일부 정지 포즈는 기존 G의 방사형 윤곽과 겹쳐 여전히 별/꽃처럼 보일 수 있고, 일부 조각은 각진 파편처럼 읽힌다. 미술적 합격·최종 후보 선정은 사용자 판단이다.

AI는 연속 시간 프레임과 디코딩 이미지/각도/실제 렌더 값을 확인했지만, 사람의 실시간 연속 시청·조작·타격감 검수를 완료했다고 표현하지 않는다. 화면 반전·새 사운드·hit-stop·카메라 충격을 더해 본체를 감추지 않았다.

## 6. 다각도와 별도 넓은 구도

원본 카메라 구도에서 L7을 추가한 차분은12시점×5시각60표본, 정상60Hz 영상, 도로·대리물 영상 모두 경계 잘림0. 다만 원래 BASE의 일부 하이앵글에서 메인 G 자체가 화면 끝에 닿는다. 이것을 L7의 잘림 해결이라고 소급 표현하지 않는다.

기존 구도와 카메라 설정은 그대로 두고 새 QA의 **넓은 검수 구도**를 별도로 제공했다. 거리만1.35배: 단독11.5→15.525m/FOV40, 도로6.5→8.775m/FOV60. 모든 후보에 동일 적용하며 세트 크기·geometry·움직임은 바꾸지 않았다. 새 preview가 소유한 camera source/context 복제본만 수정하고 정리한다. 기존 G/L4 자산·게임 카메라는 수정하지 않는다.

넓은 구도의125ms 고정360°120프레임×4후보에서 **G를 포함한 전체 파열의 경계 잘림0**. 일반 구도와 넓은 구도는 변수가 다르므로 화면상 크기를 직접 비교하지 않는다. 각 구도 안에서 후보를 비교한다.

125ms는 A/B/C 중첩을 보기 위한 시각이다. P-CT는 기존대로106ms에 끝나므로 이 고정 시각에 풍압이 보이지 않는 것이 정상이다. 원속도 영상에서는 초기 풍압의 기존 타이밍을 유지한다.

## 7. QA 메뉴와 한국어 Data Asset

메뉴: **JJK Game → 시부야 PASS4H → 흑섬 L7 추가 파열 R&D**. Play Mode 불필요.

후보4개, L7 ON/OFF, 도로·캐릭터 대리물, 원속도 반복/0.5배속/시간 slider/125ms고정, 정면/45°/측면/후면/상단, 자동360°/드래그 회전, 넓은 구도, 자원 정리를 제공한다. 원속도 영상은1초당1회, 창의 반복은0.4초 루프이며 한 이벤트 안의 시간 속도는 같다.

세트ID 표시: 회색=G, 청록=A, 노랑=B, 보라=C. 별도 검증 모드에서 같은 세트의 맞닿은 형상, A/B 앞뒤 교환, 전경 벽을 확인할 수 있다. 이는 테스트 형상이며 본게임 규칙이 아니다.

`unity/Assets/Shibuya/Editor/BlackFlashL7/BlackFlash L7 QA.asset`에 baseline/기준L4/seed/원형 채취시각/검수 거리배율/깊이 오차 및 A/B/C의 원형 획 선택, 시작·지속, 위치·회전·scale, tick, 구간 변위, 꺾임, 절단, 소등, 외곽·후광 배율을 둔다. CustomEditor/PropertyDrawer의 실제 필드 label은 한국어이며 SerializedProperty로 Undo/기본 편집 기능을 유지한다. 기존 Combat Profile에는 새 값을 넣지 않았다.

## 8. 영상·이미지·기록

최종 `unity/Logs/ShibuyaPass4HL7QA/20261103/capture-002/`.

**일반31 + 넓은구도10 = 41개 영상**. 오프라인 명시적 시간의 Unity Editor GPU 이미지를60fps로 인코딩한 것이며 실제 Play Mode 성능60fps를 측정한 자료가 아니다.

우선 볼 파일:

- `videos/BASE-B1-B2-B3-four-loops.mp4`: 원속도4후보4회 반복.
- `BASE-vs-B1-1x.mp4`, `BASE-vs-B2-1x.mp4`, `BASE-vs-B3-1x.mp4`, `B2-vs-B3-four-loops.mp4`.
- `BASE/B1/B2/B3-125ms-360.mp4`: 각 후보 고정125ms 회전. 실제 파일명은 각각 `BASE-125ms-360.mp4` 등의 형태다.
- `BASE/B1/B2/B3-animated-orbit-1x.mp4`: 각 후보 재생 중 회전.
- `BASE-B1-B2-B3-context-1x.mp4`, `B2-vs-B3-context-1x.mp4`: 원본 구도 도로·대리물.
- `wide-BASE/B1/B2/B3-125ms-360.mp4`: 각 후보 넓은 회전.
- `wide-BASE-B1-B2-B3-context-1x.mp4`, `wide-B2-vs-B3-context-1x.mp4`: 넓은 구도 합성 비교.
- `B1/B2/B3-visible-set-IDs-1x.mp4`, 각0.5배속 영상.

`comparisons/all-times.png`:33/45/55/73/90/112/125/145/165/180/207/240ms. `four-times-four-candidates.png`, `*-five-views.png`, `wide-*-five-views.png`, `visible-set-IDs-117ms.png`, 영상에서 디코딩한 `decoded-*.png`도 제공한다. 시트의 종횡비는 유지했다.

`state-trace.json`은 입력 age별 실제 Alive/phase/절단 위치, `contribution-time.json`은 같은 시각 BASE 대비 화면 기여, `visible-set-pixels.json`은 가시 세트별 영역, `spatial-metrics.json`은 회전 표본, `stage-boundary.json`은 대리물 구도 추가분 경계를 기록한다. 원본/넓은 `videos-manifest.json`, `wide-videos-manifest.json`에 ffprobe 결과를 따로 둔다.

보정 전 `capture-001`, `phase-001`, `offset-trial-001` 및 모든 이전 테스트 기록을 삭제/덮어쓰지 않았다.

## 9. 기술 검사와 Console

**최종 최신 고유15 PASS / 0 FAIL / 0 SKIP는 세 실행의 집계**다. 단일15개 전체 실행이라고 표현하지 않는다.

| 최종 기록 | 단일 결과 | 범위 |
|---|---|---|
|run-003/results.json|10 PASS / 0 FAIL / 0 SKIP|BASE/OFF 정확 일치, 역할·시간, 국소 변형, 실제 절단, 세트 내부 union, 앞뒤 가림, 벽, 각도/잘림, 정리|
|supplement-003/results.json|3 PASS / 0 FAIL / 0 SKIP|실제 authored 세트 내부선, 앞쪽 외곽의 정상 노출, XYZ 변화·종료후 복구|
|wide-check-002/results.json|2 PASS / 0 FAIL / 0 SKIP|카메라 복제본 소유권·geometry 불변, 전체 파열 구도|

초기 run-001/002 각10 PASS, supplement-001/002 각3 PASS, wide-check-001 2 PASS도 보존하지만 최종 수에 중복 합산하지 않는다. 이번 L7에서 기록된 assertion FAIL은0이다. 과거 L4의 잘림 FAIL과 PASS4A18건 등은 별도 이력으로 그대로 유지한다.

JSON은 자체 Editor GPU assertion 원본이고 대응 XML은 원본 JSON을 변환한 JUnit 형식 사본이다. Unity TestRunner 전체 regression이나 사용자 플레이 검수가 아니다. 기존 전투 전체 회귀는 불필요하게 재실행하지 않았다.

컴파일 성공, 새 Shader2개 오류0, Console 오류0 / 기존 CS0108·CS0252 경고3. 누적 경고/로그를 지우지 않았다. 240/300ms에 L7 ON 출력은 BASE와 다시 픽셀 일치한다.

## 10. 리소스와 제한

추가 geometry는5개의 독립 Mesh, 총6,797정점/9,760삼각형이며 A2/B2/C1이다. Candidate에 따라 표시만 달라지고 비교 편의를 위해 처음에 모두 할당한다. part를 매 프레임 새로 만들지 않고 기존 vertex 배열과 Mesh를 갱신한다. 원형 G 자산은 수정하지 않는다.

L7 ON은 기존 BASE에 추가로 공통 식별·깊이 scene render1회, mask copy1회와 fullscreen 세트 합성1회를 수행한다. 합성 셰이더는 최대3세트의12방향 외곽/후광 sample을 검사한다. 실제 GPU ms·Frame Debugger draw call·하드웨어 overdraw는 측정하지 않았다.

소유RT2개:480² ARGBFloat mask + ARGBHalf output, 약5.27MiB. 기존 G/L4 RT·PreviewUtility 임시 버퍼는 별도. 현재는 무거운 옛 QA helper chain을 재사용하며 최적화된 실제 전투 비용이 아니다.

참고 live 증가량(`capture-001/resources.json`, 위치 보정 전 측정이나 topology/자원 수는 동일): BASE 단독 Mesh68/Material49/Renderer203/Camera13, B1~B3 단독도 동일하며 소유RT2개가 추가된다. 대리물 구도는 BASE94/63/281/17, B1~B3 120/77/359/21. 비활성 legacy helper 자원이 포함돼 보이는 렌더 수·draw call과 다르다. 이번 넓은 구도는 별도 소유 context ScriptableObject 복제본1개를 추가해 해제하며 geometry/render pass는 늘리지 않는다.

warm 뒤3회 반복 생성·재생·종료에서 Mesh/Material/Renderer/RT 증가0, L7 소유RT 잔류0. 카메라와 Stage 복제본은 persistent asset이 아님을 검사했고 Dispose에서 정리한다. 장시간 전투·멀티플레이·실제 피격자 이동 추종은 이번 범위에서 검증하지 않았다.

## 11. 신규 파일과 Git 보호 결과

새 경로 `unity/Assets/Shibuya/Editor/BlackFlashL7/`:

- `BlackFlashL7Profile.cs`: Data/한국어 Inspector 및 세트 drawer.
- `BlackFlashL7Preview.cs`: 원형 복제·구간 단절·깊이 합성·임시 자원 정리.
- `BlackFlashL7Window.cs`: 독립 QA 창.
- `BlackFlashL7Validation.cs`: targeted assertion·촬영.
- `BlackFlashL7Mask.shader`, `BlackFlashL7Composite.shader`.
- `BlackFlash L7 QA.asset`.
- 위7개 `.meta`와 폴더 `.meta`.
- `tools/blackflash_l7_evidence.py` 및 이 보고서.

**신규17파일 / 기존 파일 수정0**. 시작1,675파일 해시 변경0, ref6개 변경0. 기존 Logs73,727개 중 기존 QA·영상·XML·실패 이력 변경/삭제0(size/mtime 대조). Unity 자동 갱신 AssetImportWorker2개·shadercompiler7개 로그만 변했다. `preservation-audit.json`과 최종 `preservation-final.json` 참조.

신규 `.meta` 누락/중복GUID0, Data Asset의 Script/기준 Visibility Profile/새 Shader2개 GUID4개 모두 resolve. 원본 모델·오디오·레퍼런스를 복사/import하거나 Git에 추가하지 않았다.

`.slnx` SHA-256 전후 동일:
`738a77e1525b1ae38053bff206c8fd54ccff3500759ae0c9c201512188171b71`.

브랜치/HEAD 불변. staged0, tracked modified는 기존 `.slnx`1개, untracked288개(기존271+신규17). 새 QA 원본/영상은 ignored Logs에 로컬 보존. staging/commit/push/fetch/merge/reset/clean/restore/branch/worktree/패키지 설치 없음. 씬과 데이터 임의 저장·폐기 없음.

## 12. 사용자 검수 순서와 종료 상태

1. 새 QA에서 BASE→B1→B2→B3를 같은 카메라·원속도로 비교한다. 기본 B2는 비교 시작점일 뿐 최종 선정이 아니다.
2. B3와 B2의 원속도 반복을 보고, 더 짜릿한지와 단순히 중앙만 복잡한지를 구분한다.
3. 55/78/125/180ms를 고정하고 세트ID 보기와125ms 회전으로 앞뒤 관계를 확인한다. '넓은 검수 구도'를 켜면 전체 형태가 잘리지 않고 보인다.
4. 도로·대리물에서 손/가슴 주변의 접촉점과 가림을 본다. 검수 형상 모드에서 같은 세트의 접합, A/B 앞뒤 교환도 확인한다.
5. L7 OFF면 기존 G+P-CT만 나온다. 실제 게임 전투에는 새 L7이 나오지 않는 것이 의도다. 창 정리/종료 후 재생도 가능하다.

이번 결과는 **추가 검붉은 파열 세트의 독립 QA 시제품**이다. 기술 검증 완료와 시각적 최종 성공을 구분한다. L7 임시 PASS/USER VERIFIED 승격, 실제 전투 연결, G/L4 교체 및 다른 레이어 구현은 사용자 검수 후 별도 결정한다.
