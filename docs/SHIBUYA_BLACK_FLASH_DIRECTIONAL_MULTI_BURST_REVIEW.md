# PASS 4H — 3D Black Flash Polish 3차

2026-11-02 / **LOCAL UNCOMMITTED / CODEX VALIDATED(targeted 기술 범위)** /
**PENDING USER VISUAL REVIEW**. 실제 전투 REV1 교체·L3/L6 최종 제작 아님.

## 1. Git / Unity 시작 상태

- `feat/shibuya-combat-mvp`, HEAD `4933b37a1e10380042981384bb92a4d356ce8107` 유지.
- 시작: 기존 `unity/unity.slnx` tracked 수정1, untracked47, staged0. 이전 정적3D/Burst/BASE·T·F·TF를 포함한다.
- Unity6000.3.20f1 / Pipeline127.0.0.1:7800, Play stopped. `ShibuyaCombatMVP` clean/rootCount7.
- AGENTS, CURRENT_HANDOFF, CURRENT_TASK, locked settings, 2026-11-02 handoff, BLACK_FLASH_VFX, Art-Directed/Peak Mass/Burst/Burst Polish 보고서와 기존 Blender·FBX·Shader·Profile·Preview·검증 코드를 확인했다. 오래된 문서의 당시 LOCAL 상태를 현재 Git 상태와 혼동하지 않는다.
- 기존1,456개 파일 SHA-256과 관련 기존 QA13,846개 크기/mtime를 기록했다. 기준 파일은 새 QA의 `baseline.json`, `old-qa.json`이다.
- Edit Mode 전용 Preview Scene으로 실행했다. 실제 씬 저장·Play 전환·Computer Use·포커스 강제 전환·패키지 설치·Git 동기화를 하지 않았다.

## 2. 실제 확인한 원본 레퍼런스

`_local_refs/videos/blackflash_refs/`에서 요청한5개 파일을 모두 확인했다.

|파일|실제 길이 / 영상 fps|이번 확인|
|---|---|---|
|로블_흑섬.mp4|20.466633초 /30|Manji 약1.4~2.4초 시간순 디코드|
|로블_흑섬_0.25배속.mp4|9.633300초 /30|전구간 개요20표본, 충격과 후행 선분 분리|
|주팬퍼_흑섬.mp4|113.733300초 /30|유지 약.5~2.5초, 나나미66.5~67.7초 및 기존 분석 기록 대조|
|주팬퍼_흑섬_0.25배속.mp4|15.231979초 /30|전구간 개요20표본, 여러 타격의 전개/잔류 구분|
|흑섬_레이어.png|정적 이미지|이전 분석과 함께 L2 /L3 /L6 역할 대조|

느린 영상은 플레이어 UI가 포함된 화면 녹화이며 원속도 파일 전체를 단순히4배 늘린
파일이 아니다. 로블 느린 영상의 후반에는 비슷한 화면이 오래 유지되는 부분이 있어
그 길이를 원 게임 VFX 수명으로 쓰지 않았다. 주팬퍼 느린 영상의 여러 충격도 하나의
폭발이 오래 지속된 것으로 합치지 않았다. 녹화 PTS/프레임 번호를 게임 내부 시간으로
환산하지 않는다. 원본 코드·메시·레이어 구성은 미확인이다.

새 QA의 `slow-reference-index.json`, `slow-overview-0.png`(로블),
`slow-overview-1.png`(주팬퍼), `normal-roblox.png`, `normal-phantom-yuji.png`,
`normal-phantom-nanami.png`에 분석 표본이 있다. 초기 개요 출력 이름 분기 문제로
ffmpeg가 같은 이름 덮어쓰기를 거부한 이력이 있다. 최초 파일은 남겨 두고 인덱스별
새 이름으로 다시 추출했다. 원본 영상은 변경하지 않았다.

## 3. 검은 본체와 번개형 잔상 분석

관찰된 흐름은 큰 고대비 파열, 작고 빠른 획, 큰 면적 약화 후 남는 가는 검붉은
선/연기다. 로블 느린 녹화에서는 대략3.8~5.5초에 강한 충격·검붉은 전개,
이후 가는 선과 연기의 잔류가 보인다. 주팬퍼 느린 녹화는 대략3.8~11.4초에 여러
타격의 충격과 후행 선이 교차한다. 개요 표본 간격은 각각 약.482/.762초로,
정밀한 발생 시각 측정값이 아닌 구간 안내다.

큰 검은 면이 약해지는 것과 긴 검붉은 선이 끊기는 것은 시각적 역할이 다르다.
별도 L6일 가능성이 있으나 영상만으로 같은 메시/별도 메시를 확정할 수 없다.
이번 L2는 짧은 검은 획의 후행 소거까지만 시험하고 붉은 발광·후행 먼지·전용 L6는
추가하지 않았다. 레퍼런스 전체 합성의 화면 반전·카메라·색 변화와 L2-only 회색
배경 자료를 동등 조건이라고 표현하지 않는다. 사람의 연속 원속도 지각 검수도
자동 프레임 분석과 구분하며 최종 승인은 사용자에게 남긴다.

## 4. 기존 TF 소거 문제의 원인

확인한 원본 `BlackFlashBurst3D.shader`는 안정된 rest UV에3D noise를 적용해
`noise+.08-_Erode*1.18`을 clip한다. 외곽·중심 우선순위가 없다. 동시에
`uv.x ≈ .43 + .065*sin(uv.y*24+seed)`의 중앙 band를 `_Fracture`로 clip한다.
T에서는 Tear30ms, breakup110ms라 90~180ms에 이 두 경로가 겹친다.

**새 CONTROL 주본체 단독 ablation:**

|시각|Shader 제거 OFF 시 바뀐 px|Tear 변형 OFF 시 바뀐 px|분리 이동 OFF 시 바뀐 px|
|---|---:|---:|---:|
|90ms|3,084|14,667|0|
|130ms|5,302|17,552|8,057|
|180ms|22,827|12,483|12,703|

Shader OFF는 `_Erode/_Fracture`만0, Tear OFF는 실제 imported Peak/Tear 가중치에서
Tear만 제거, 이동 OFF는 본체 pivot의 위치·회전만 초기값으로 돌린 독립 진단이다.
원본 파일을 바꾸지 않는다. 이 수치는 서로 겹치는 픽셀 변화이므로 기여율로 합산하지 않는다.

- A: Tear Shape Key 자체가 실제 정점을 바꿔 틈/겹침을 만든다. 단순 Shader 현상이 아니다.
- B: Shader도 내부를 제거한다. 130ms에 Shader만 꺼도5,302px가 돌아온다.
- C: 90ms에는 아직 분리 이동 영향0,130/180ms에는 실제 이동도 결과를 바꾼다.
- D: 카메라/부분 간 가림에 따라 보이는 틈은 달라진다. 원본은 ZWrite·ZTest·back cull의 opaque clip 방식이며 투명 Alpha sorting 오류는 발견하지 않았다. 가림의 독립 정량 기여까지 분해하지는 않았다.

따라서 모든 구멍을 없애거나 Shader만으로 해결했다고 하지 않는다. 진단 이미지
`run-006/diagnosis/`와 최종 `comparisons/diagnosis-{0.090,0.130,0.180}.png`를 확인한다.

## 5. E — 방향성 소거 구현

원본 `.blend`를 **읽고 새 이름으로 저장**한 사본에 정점 색 마스크만 추가했다.
원본 정점/Shape Key/분리 운동을 재작성하지 않았다. 새 mask FBX를 기존 Shader로
렌더할 때25/90/130/180ms 원본과 픽셀 차이0으로 형상 보존을 확인했다.

- R: 각 authored patch의 Peak 기준 평면 외곽선까지 거리 / .19m를0~1로 제한. Secondary는 .13m 기준.
- G: 해당 patch의 가장 두꺼운 내부 대비 폭 위치. 외곽1, 내부0.
- B: 접촉 원점에서의 거리 범위를 해당 patch 내0~1 경로로 정규화.
- E1은 R의 외곽/내부를 다른 시계로 진행한다. noise는 소거 front만 불규칙하게 하며 기본 흐름과 독립 설정이다.
- E2는 G로 폭을 줄이고 B 또는 sparks의 길이 UV로 끝 후퇴·구간별 clip을 적용한다.

이는 카메라 화면 외곽 거리나 완전한3D medial-axis 두께가 아니다. 휘어진 patch의
authoring 평면에서 얻은 근사 마스크이며, 실제 변형 정점에 붙어 이동한다.
모든 시점의 가림/실루엣을 이 마스크 하나로 해결했다고 주장하지 않는다.
Unity에서 마스크 값은 약1/255 단계로 관측된다.

## 6. 외곽 / 중심 / 긴 획의 소멸 차이

새 QA 기본값은 다음과 같다. 최종 미술 승인값은 아니다.

|역할|기본 시각/설정|
|---|---|
|E1 외곽 시작/기간|65ms /125ms|
|E1 중심 시작/기간|외곽 시작+115ms =180ms /65ms|
|E2 본체 긴 획 시작/기간|75ms /195ms,270ms에 완전 소거|
|E2 대상 본체 부분|1(긴 주획),5/6/7(작은 분리 부분)|
|끝 후퇴 /폭 감소 /구간 끊김|.65 /.90 /.90|
|보조 noise 강도|.08|
|spark 수명/이동 거리 배율|1 /1, 기존 TF 데이터 보존|
|실험 전체 종료|340ms|

E1은 외곽을 먼저 clip으로 후퇴시키고 내부는 늦게 무너뜨린다. root의 균일 축소나
전체 Alpha Fade가 아니다. E2는 경로의 구간마다 다른 고정 위상으로 끊고,
폭·끝 후퇴를 겹친다. 모든 획이 같은 속도로 뿌리까지 후퇴하는 방식은 아니다.
마지막에는 설정한 기간에 확실히 없어지도록 progress1을 전부 clip한다.

90/130/180ms에서 **소거 전 debug에서 초록으로 보이는 내부 마스크 픽셀** 중
E에서 검게 남은 비율은 모두100%. CONTROL의 같은 위치는83.8/72.2/28.8%다.
E의 debug 외곽 빨강 픽셀 중 남은 비율은40.3/25.6/17.8%다. 이는 보이는 마스크
영역의 Shader 소거 검사이며, 전체3D 내부가 항상 보이거나 의도된 기하 틈까지
없어졌다는 뜻이 아니다.

긴 주획1개만 격리하면90→180→240ms 검은 면적이4,628→1,615→141px,
설정 종료270ms에는0px다. 실제 남은 구간이 줄고 끊긴다. 다만180ms에는 가는
번개선보다 굵은 짧은 조각으로도 읽혀 미술적 품질은 아직 한계가 있다.

## 7. M — Secondary 구조

새로 작성한 별도3D 형상2개이며 Primary의 복제가 아니다. 서로 다른 굽음/깊이,
닫힌 두께, Basis/Peak/Tear를 가진다. Primary source는 손대지 않는다.
첫 후보는 작은 X/별 같은 인상이 있어 새 Secondary만 넓은 곡선 구간과 일부
날카로운 찢김을 가진 비대칭 윤곽으로 보완했다. 초기 Blender/FBX와 캡처를 보존했다.
그럼에도 특정 시점의 날개·굽은 조각 인상까지 완전히 제거했다고 하지 않는다.

최종 Secondary: Blender1,858정점 /3,708삼각형 /nonmanifold edge0.
Unity import1,886정점(978+908) /3,708삼각형. 각 Mesh의 실제 Shape Key를 사용한다.
시작+1ms→Peak 정점 RMS는 약.43/.35m이고, core 시점까지 실제 pivot 이동은
약.27/.23m다. 두 offset의 깊이 차이는1.13m다.

## 8. Primary / Secondary / Sparks 시간 관계

|레이어|시작|기준 Peak|찢김|외곽 소거|중심 소거|종료|
|---|---:|---:|---:|---:|---:|---:|
|Primary|0ms부터 부위별 지연|38ms 기준, 부위별31.4~49.7ms|30ms|E만65ms|E만180ms|340ms 객체 종료|
|Secondary0|22ms|49ms|48ms|68ms|105ms|160ms|
|Secondary1|37ms|63ms|67ms|85ms|126ms|185ms|
|기존 Tear Sparks6개|18~83ms|각 획의 기존 늘어짐 곡선|Whip 변형|E는 독립 폭/구간 소거|중심 시계 미사용|각 수명75~115ms|

Secondary offset은(-.30,.15,.55),(.28,-.20,-.58)m, 이동은(-.35,.20,.35),
(.36,-.12,-.25)m, 크기 .95/1.05다. 동일 곡선으로 전부 확대하지 않으며,
두 Secondary도 독립 시각과 서로 다른 실제 형태를 쓴다.
60Hz 표본에서22/37ms 시작은 처음 보이는 프레임이 약30/46.7ms 부근으로 구분된다.
정확한 사용자 지각상 여러 폭발로 느껴지는지는 원속도 검수 대상이다.

## 9. EM 결합 결과

- CONTROL: 보호된 TF 그대로. 지정8시각에서 픽셀 차이0.
- E: Primary/sparks 소거만 변경, Secondary 없음.
- M: Primary/sparks는 TF 출력 유지, Secondary2개만 추가. Primary 단독 CONTROL/M 일치.
- EM: E의 소거 + M의 Secondary. Primary 단독 E/EM 일치.

최대 검은 화면 면적은 CONTROL28,865 /E28,858 /M29,411 /EM29,775px.
M은 약1.9%, EM은 약3.2% 증가이며 과도한 전체 크기 확대로만 비교한 후보가 아니다.
다만 작은 면적 증가만으로 다층 폭발감이나 더 나은 품질이 증명되지는 않는다.
정면에서는 Secondary가 본체에 가려져 M/CONTROL의 차이가 작을 수 있다.
레이어 단독과 깊이 회전을 함께 봐야 한다. EM을 자동 최종 선정하지 않는다.

## 10. Blender / FBX / Shader 구현

- Blender5.2.1 LTS background → 새 `.blend`2개 → 새 FBX2개.
- `tools/blackflash_directional_multi.py`는 기존 Blender와 authored outline을 읽기만 한다. 기존 Python을 실행/import하여 원본 export를 덮는 방식이 아니다.
- 새 Primary는 같은 geometry/Shape Keys + R/G/B 마스크. 새 Secondary는 별도 authored curved volumes다.
- FBX importBlendShapes ON, importAnimation OFF, weld OFF, material import None, collider 없음.
- 새 `BlackFlashDirectional.shader`는 opaque clip으로 E1/E2를 나눈다. L3 발광·화면 반전·카메라·오디오 없음.
- M의 Primary/sparks는 원래 Shader 그대로, Secondary도 기존 noise clip 알고리즘에 독립 시각을 사용한다.
- 기존 TF preview를 원본 변경 없이 합성한다. QA 전용 재사용 BakeMesh8+6+2개, 최대16개 output Renderer, 소유 Material3개. 프레임마다 새 GameObject/Material/Mesh를 만들지 않는다.

Blender 썸네일 저장은 사용자 홈의 `.thumbnails` 접근 오류가 있었지만 새 `.blend`/
FBX는 정상 저장됐다. 외부 경로 권한·설정을 바꿔 우회하지 않았다.
본체/획/Secondary 총 약4,292정점 /7,944삼각형이며 CPU Bake/정점색 복사와 Preview
부담이 있다. 실제 게임 FPS/GPU overdraw/동시 다수 흑섬 성능을 검증한 것은 아니다.

## 11. 생성 파일 / QA 메뉴 / 한국어 설정

새 파일20개(.meta 포함). 기존 source/문서/데이터 변경0개.

- 이 보고서.
- `tools/blackflash_directional_multi.py`, `tools/blackflash_directional_evidence.py`.
- `tools/BlackFlashDirectionalPrimary.blend`, `tools/BlackFlashSecondaryRuptures.blend`.
- `unity/Assets/Shibuya/Editor/BlackFlashDirectional3D.meta`.
- 해당 폴더의 `BlackFlashDirectionalProfile.cs`, `BlackFlashDirectionalPreview.cs`, `BlackFlashDirectionalValidation.cs`와 각 `.meta`.
- `BlackFlashDirectional.shader`와 `.meta`.
- `BlackFlashDirectionalPrimary.fbx`, `BlackFlashSecondaryRuptures.fbx`와 각 `.meta`.
- `BlackFlashDirectional QA.asset`와 `.meta`.

메뉴: **JJK Game → 시부야 PASS4H → 흑섬 Directional Multi-Burst R&D**.

Play 없이 CONTROL/E/M/EM, 전체/Primary/Secondary/Sparks, 원속도/0.5배속,
반복·시각 슬라이더·고정·자유 회전·정면/45도/측면/후면/상단을 선택한다.
`기준 Peak 고정`은38ms이며 증거 회전 영상은 Secondary도 펼쳐진55ms로 따로 표시했다.

`설정 선택`에서 새 Data Asset을 한국어 SerializedProperty Inspector로 조절한다.
외곽 시작/기간·중심 지연/기간·전체 종료·곡선·noise, 끝 후퇴·폭 감소·구간 끊김,
긴 본체 획 시작/기간/부분 번호, sparks 수명/이동 배율, Secondary별 시작·Peak·
찢김·외곽·중심·종료·위치·이동·회전·크기를 편집한다. Undo와 기본 배열/object
picker를 유지한다. 편집 후 `설정 다시 읽기`, 종료 시 `임시 자원 정리` 또는 창 닫기.

마스크 debug는 E/EM에만 적용된다. 빨강=외곽, 초록=늦게 남는 내부,
파랑 계열=긴 획 경로다. 소거되기 전 표면 우선순위를 보여주므로 현재 살아 있는
픽셀 수를 그대로 나타내는 모드는 아니다. GUI 직접 클릭 검수는 하지 않았으며
같은 Sample/Render/Capture/Dispose 경로를 Pipeline에서 검증했다.

## 12. 동일 시각 캡처 결과

최종 자료:
`unity/Logs/ShibuyaPass4HDirectionalQA/20261102/capture-004/`.

- `comparisons/all-absolute-time-sequences.png`: 행 CONTROL/E/M/EM, 열12/25/55/90/130/180/240/300ms.
- `comparisons/diagnosis-{0.090,0.130,0.180}.png`: 원본 full /Shader OFF /Tear OFF /분리 OFF.
- `comparisons/priority-mask-sequence.png`: 외곽·내부·긴 획 경로.
- `comparisons/long-stroke-sequence.png`:90/180/240ms 긴 주획 단독.
- `late/`:180~270ms 소거 후반. `EM-layer-1/2/3/`는 Primary/Secondary/Sparks 격리.

E는90~180ms 중앙 Shader 구멍을 줄이지만 유지되는 검은 중앙 질량이 더
단단한 덩어리처럼 보이는 부작용도 있다. 의도된 기하 틈은 남아 있다.
긴 획은 가늘고 끊기는 부분도 있으나 일부 굵은 짧은 잔재가 보인다.
Secondary의 곡선 보완은 새 조형에만 적용했으며 기존 Primary 톱니가 개선됐다고
하지 않는다. 캡처 원값 `black-area-samples.json`도 보존한다.

## 13. 원속도 비교 결과 / 영상 경로

최종 `capture-004/videos/`:

- `CONTROL-front-1x.mp4`, `E-front-1x.mp4`, `M-front-1x.mp4`, `EM-front-1x.mp4`.
- `CONTROL-E-M-EM-1x-four-loops.mp4` 및1회 재생본.
- `EM-front-0.5x.mp4`.
- `EM-Primary-1x.mp4`, `EM-Secondary-1x.mp4`, `EM-Sparks-1x.mp4`.
- `EM-primary-cropped-1x.mp4`: 소거 비교용2배 crop, 전체 크기 영상과 구분.
- `E-long-stroke-1x.mp4`, `E-long-stroke-cropped-1x.mp4`.
- `EM-55ms-held-orbit-4s.mp4`.

Unity 실제 GPU preview 렌더를 설계 시간60Hz로 표본화한 **오프라인** 영상이다.
앞 .12초 대기 /1초60프레임,4회 반복4초240프레임,0.5배속은 같은60프레임을
30fps/2초로 구성. 회전은55ms 고정120프레임/30fps/4초다. 실제 게임60fps 성능
녹화나 사람의 원속도 지각 검수라고 표현하지 않는다. 자동 인코딩/디코드 표본과
이미지는 확인했으며 사용자 영상 검수가 필요하다.

마지막 검은 표본은 CONTROL/M 약213.3ms, E/EM 약263.3ms다(표본 간격16.67ms).
E의 후행 긴 획 때문에 늘었으며340ms 객체 종료와는 다르다. 후기 잔재가 너무
길거나 본체가 더 오래 버틴다고 느낄 가능성도 있어 최종 시간을 자동 확정하지 않는다.

## 14. 다각도 검수

`comparisons/view-{front,diagonal,side,rear,top}.png`는 모두55ms다.
동일 age의 카메라 회전과 고정 카메라의 실제 애니메이션을 따로 제공했다.
모든 후보가5시점에서 렌더됐다. 단, 측면에서 기존 단단한 판/겹친 덩어리가
남으며 E는 초기 내부 균열까지 제거해 더 묵직하게 읽힐 수 있다.
Secondary도 일부 각도에서 가리거나 얇게 보인다. 전체3D 범위는 유지됐지만
모든 각도의 미술적 가독성이 해결된 것은 아니다.

## 15. 기술 테스트 / 실패 기록 / Console

새 QA 루트: `unity/Logs/ShibuyaPass4HDirectionalQA/20261102/`.

|실행|assertion 결과|해석|
|---|---|---|
|run-001|0 PASS /1 FAIL|가는 shard에도 높은 core가 있어야 한다는 새 QA 가정 오류, 후속7개 미실행|
|run-002|7 PASS /1 FAIL|마스크 재내보내기 비교에서 새 경로가 noise seed까지 바꾼 것을 발견|
|run-003|8 PASS /0 FAIL|seed 정렬 후 assertion 통과. 이후 Console 오류 발견 전 기록|
|run-004|9 PASS /0 FAIL|기존 긴 주획 E2 검사 추가. Console 무오류 증거로 사용하지 않음|
|run-005|9 PASS /0 FAIL|긴 획의270ms 종료·새 Secondary 보완. Console 무오류 증거로 사용하지 않음|
|**run-006**|**단일9 PASS /0 FAIL /0 SKIP**|**오류 로그 감시 포함, 새 Unity 오류0**|

최신 고유 검사 수는9다. 여러 실행을 합산하지 않는다. 기존 대규모 전투 회귀나
과거 PASS4A 미해결 기록을 이번 PASS로 해결됐다고 하지 않는다.

중요한 후속 발견: Unity `Mesh.colors`는 정점 수가 맞지 않아도 C# 예외를 던지지
않고 Error log만 낸다. 방출 전0정점인 재사용 spark mesh에 색 배열을 넣어 초기
QA/촬영에서 반복 오류가 생겼다. 호출 stack은 새 Preview.Sample이었다.
정점 수가 채워진 mesh에만 색을 할당하도록 수정하고, 모든 검사와 캡처에
`Application.logMessageReceived` 감시를 추가했다. 최초 assertion PASS들을
Console까지 정상인 검증으로 취급하지 않는다.

`console-errors-before-fix.json`과 초기 결과/캡처를 보존했다. 관측 당시 Editor
ground truth 오류733개, 도구 버퍼 오류1,981개였으며 같은 수가 아니다.
최종 `run-006/results.json`의 consoleErrors0,
`capture-004/capture-console.json`의 consoleErrors0. 최종 Editor 오류0/경고3,
컴파일 정상/Shader 오류 없음. Pipeline 버퍼에는 이전 실패/반복 오류 이력이 남아
세션 전체 오류0이라고 주장하지 않는다. `clear_console`을 호출하지 않았다.

기타 보완: 첫 mask 검사에서 가는 분리 조각은 core가 없고 일찍 사라져야 함을
실측(max R 약.31~.46)으로 확인했다. 모델 전체 core와 부위별 유효 gradient를
검사하도록 수정했다. 원본 기대값/승인 데이터는 변경하지 않았다.
긴 획의 progress1에 남은 구간이340ms까지 버티는 새 Shader 버그는270ms 종료
clip과 회귀 assertion으로 수정했다. 처음 X자처럼 보인 Secondary도 새 자산만
곡선 보완했다. 초기 Blender/FBX 사본과 capture-001~003은 그대로 남아 있다.

최종9검사: import/masks, CONTROL/형상 동일성, 원본 구멍 ablation, E1 내부·외곽
실제 GPU 유지/제거, 긴 주획 소멸, Secondary 독립 morph/이동/깊이, 단일 spark
폭/끊김·초기화, 후보 분리/5시점, 반복 Dispose/씬/원본 불변이다.
Capture 및 검증은 Editor-only이며 사용자 Play Mode 승인과 구분한다.

## 16. 이전 QA / USER VERIFIED 보호

기준1,456개 SHA-256 동일. 실제 REV1,2D L2/L3/원화, 정적3D, Burst와
BASE/T/F/TF, 관련 문서, tracked 전투/Gojo/VFX/Domain/주력/잠금값,
Scene/Prefab/Packages/ProjectSettings 및 레퍼런스5개를 보존했다.
이전 관련 QA13,846개 크기/mtime 동일. 모든 QA 원본을 SHA로 재해시한 것으로
표현하지 않는다. 기존 로컬 모델/오디오를 읽거나 재저장하는 작업도 하지 않았다.

`unity/unity.slnx` 전후 SHA-256:
`738a77e1525b1ae38053bff206c8fd54ccff3500759ae0c9c201512188171b71`.
기존 수정 상태 유지. AutoTick·frame rate·Play Unfocused·카메라 기본값을 변경하지
않았다. 기존 열린 씬은 저장/교체하지 않았다. 임시 Preview Scene, 소유 Mesh/
Material/Root는 Dispose하며 반복 검사에서 누수 없음. 사용자 기존 preview까지
전역 삭제하는 정리는 하지 않았다.

## 17. 최종 Git 상태

동일 브랜치/HEAD. staged0. tracked 수정은 기존 `.slnx`1개만.
untracked67개 = 기존47 + 이번20개. 새 QA/영상은 무시되는 `unity/Logs/` 아래,
레퍼런스는 `_local_refs/`에 그대로다. 신규 Unity asset7개와 각 meta,
폴더 meta를 포함한다. commit/push/staging/merge/reset/clean/restore/checkout/
branch/worktree 생성 없음. 원격 최신 상태를 fetch한 것으로 표현하지 않는다.

## 18. 남은 미술적 문제

- Primary 톱니·굵은 칼날·단단한 면은 그대로다. 새 레이어로 덮인 것과 본체 조형 개선을 구분한다.
- E가 내부 구멍을 줄이는 대신180~220ms의 큰 중앙 질량을 더 고체처럼 보이게 할 수 있다. 검은 구체를 추가한 것은 아니지만 시각적 잔재가 덩어리로 읽힐 수 있다.
- 긴 획이 줄고 끊기지만 모든 구간이 섬세한 번개 잔상으로 읽히지는 않는다. 굵은 짧은 잔재가 남는다.
- 새 Secondary는 Primary 복제/X자 대칭을 피하도록 수정했으나 일부 각도에서 휘어진 날개·파편처럼 읽힐 가능성이 있다.
- M의 시간차가 독립 타격으로 오인되지 않고 한 사건의 다층 파열로 느껴지는지는 자동 검사로 승인할 수 없다. 정면에서 가려져 차이가 미미할 수도 있다.
- 마스크는 authored patch 근사다. 복잡한 캐릭터별 실제3D 형태에는 추가 authoring이 필요하다.

E/M/EM으로도 고체 조형물 인상이 크면 다음 단계는 Primary의 실제3D 조형 구조
재설계가 필요하다. 이번 요청을 그 대규모 재제작으로 확장하지 않았다.
붉은 발광·흰 섬광·화면 반전으로 현재 L2 한계를 감추지 않았다.

## 19. 사용자 직접 확인과 Q1~Q4

먼저 네 후보 원속도4회 비교 → EM 단독/0.5배속 → Primary/Secondary/Sparks
단독 → 긴 획 확대 →55ms 고정 회전 순서로 본다. 이후 QA 창에서90/130/180ms를
고정해 중앙 구멍 감소가 실제로 더 자연스러운지, 아니면 덩어리 인상이 강해졌는지
판단한다. EM 자동 선정은 하지 않으며 최종 시간·크기·품질은 USER VERIFIED 대기다.

**Q1. 내부와 외곽 동시 소거를 개선했는가?**
코드/GPU 기준 개선했다. E1은 외곽·중심의 다른 시계와 마스크로 실제 제거 순서를
바꾼다. 기존 변형·분리에서 생긴 의도된 틈은 유지된다. 중앙 질량이 너무 오래
남는 부작용과 화면상 자연스러움은 사용자 검수가 필요하다.

**Q2. 긴 획의 번개 잔상형 소멸을 만들었는가?**
경로별 끊김, 폭 감소, 끝 후퇴, 남은 선분의 확정 종료를 구현·촬영했다.
기술적으로 동작하지만 굵은 조각 인상이 남아 레퍼런스 수준의 잔상 미술 품질은
달성했다고 하지 않는다. 최종 L3/L6도 아니다.

**Q3. 여러 층이 빠르게 터지는 인상이 생겼는가?**
서로 다른 형태/깊이/시각/이동을 가진2개 추가 파열은 실제로 존재한다.
레이어 단독에서는 차이가 명확하나 합성 정면에서는 가림과 기존 주본체 때문에
차이가 작을 수 있다. 하나의 강한 다층 타격으로 느껴지는지는 미확정이다.

**Q4. 기본 메시에는 무엇이 남았는가?**
반복 톱니, 굵은 칼날·판 같은 측면, 원화보다 부족한 미세 먹물 실루엣과 일부
잔재의 고체 인상이다. 본체 조형이 해결됐다고 보고하지 않는다.

이번 단계는 독립 QA와 targeted 기술 검증까지 완료했다. 실제 전투 REV1과 기존
시제품은 유지하며, 추가 PASS/구현/Git 작업 없이 사용자 시각 검수를 기다린다.
