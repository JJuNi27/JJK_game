# PASS4H L4 — Impact Air Pressure Redesign R&D

2026-11-03 · LOCAL UNCOMMITTED · **CODEX VALIDATED — targeted 기술 검사만** · USER VERIFIED 대기.

새 독립 Editor QA의 D/P/DP/DP-Lite 비교다. 실제 전투 REV1과 기존 D/BASE/T/DT, G/M/MG를 교체하지 않았다. 이번 결과를 풍압의 미술적 최종 성공으로 판정하지 않는다. P는 가는 선보다 넓은 흐름으로 구분되지만, G 합성에서는 짧고 약한 변화이며 일부 각도에서 접힌 부채/원뿔형 잔상으로 읽힐 수 있다. **P와 DP-Lite를 먼저 사용자 검수할 것을 추천하며 자동 최종 선정하지 않는다.**

## 1. 시작 Git / Unity 상태

- `feat/shibuya-combat-mvp`, HEAD `4933b37a1e10380042981384bb92a4d356ce8107`. 원격 조회·Git 변경 명령 미실행.
- 시작 tracked modified: `unity/unity.slnx` 1개, staged 0, 개별 untracked 239개. 이전 미커밋 PASS4H 작업이다.
- Unity 6000.3.20f1, Pipeline `127.0.0.1:7800`, ready, 컴파일 중 아님, Play Mode stopped. `ShibuyaCombatMVP` 저장 상태, root 7.
- 시작 Console 오류 0 / 기존 경고 3. AutoTick·프레임률·Play Unfocused·전역 timeScale 설정을 변경하지 않았다. 화면·마우스 직접 조작이나 강제 포커스 전환 없음.
- 기존 1,643개 파일 SHA-256, 기존 Logs 63,791개 size/mtime, 원본 레퍼런스 6개 SHA-256을 작업 전에 기록했다. 기록은 새 QA 루트의 `baseline.json`, `old-logs.json`, `references.json`, `start.json`.
- AGENTS, CURRENT_HANDOFF/TASK, 잠금 설정, 전투 설계·흑섬 설계·Unity 검증 workflow·reference README와 이전 Spatial Glow/L4 보고서 및 실제 소스를 확인했다. 오래된 handoff의 구현 상태를 최신 로컬 후보 상태와 혼동하지 않았다.

## 2. 레퍼런스에서 확인한 흰 충격 표현

로컬 원본 `_local_refs/videos/blackflash_refs/`의 영상 4개 및 `흑섬_레이어.png`를 참고했다. 원본은 이동·수정·Assets import하지 않았다. 이전 작업에서 원본을 디코딩한 아래 contact sheet를 이번에 다시 실제로 확인했고 동일 원본 해시를 재확인했다.

- `unity/Logs/ShibuyaPass4HL4PressureQA/20261103/reference-read/normal-phantom.png`: 원본 PTS 0.900–1.633초. 1.233–1.500초에 검붉은 파열 뒤로 넓은 흰 방향성 흐림과 세로로 휘어진 밝은 호가 겹친다. 얇은 흰 선 몇 개만 있는 장면이 아니다.
- 같은 경로 `normal-roblox.png`: 원본 PTS 1.400–2.133초. Manji Kick 구간의 1.667–1.867초에 타격 주변의 흰 곡선·분리된 호·잔상과 붉은 파열/검은 연기가 겹친다. 완전한 흰 구체를 지속시키는 형태와 다르다.
- `slow-phantom.png`: 0.25배속 파일 PTS 4.443초 큰 파열, 8.586·10.657초 흰 곡선과 넓은 방향성 흐림. `slow-roblox.png`: PTS 1.590초 접촉광, 4.171초 반전, 5.462초 이후 연기와 흰 호를 서로 구별해서 보았다.
- 정적 레이어 그림의 L4는 붉은 스파크 예시다. 이번 사용자의 최신 요구인 **흰색·회색 공기 압력**을 우선한다.

**관찰과 가설의 경계:** 중심에 붙은 번쩍임은 L1 후보, 바깥으로 퍼진 호/방향성 흐림은 L4 참고다. 흰 배경의 반전 프레임 전체를 풍압이라고 세지 않았다. 실제 원본의 렌더 레이어, 메시 방식, 정확한 내부 지속시간은 확인하지 못했다. 특히 슬로모션 파일 PTS를 게임 내부 ms로 환산해 확정하지 않는다.

## 3. 기존 D가 스파크처럼 보인 이유

기존 D는 5개의 좁고 밝은 입체 속도선이다. 큰 공간을 덮는 낮은 밀도의 공기층보다 가느다란 고휘도 선이 먼저 보이고, 각각의 끝점이 독립적으로 읽힌다. 33ms의 동일 480² 단독 카메라에서 D 신호는 약 1,225픽셀, 새 P는 약 9,562픽셀이다. 배경 차이의 최대 채널 변화가 2/255를 넘는 픽셀을 세었으며 회색 배경 자체를 풍압으로 세지 않았다.

D 원본을 수정해서 굵게 만들지 않았다. 새 QA의 D는 이전 D와 8/12/25/55/90ms의 출력 픽셀이 정확히 일치한다.

## 4. 새 압력 전면의 구조

`BlackFlashImpactPressurePreview.cs`의 `AirPressureFront`에 **공격 축을 따라 벌어지는 비대칭 부분 곡면 3개**를 한 동적 메시로 만들었다. 타격점/방향 좌표계를 받아 월드 공간에 배치하며, 카메라 방향으로 메시를 돌리는 billboard가 아니다.

- 길이 2.15m, 외곽 반경 0.70m, 전파 거리 0.65m의 출발값. 부분 전면의 축 둘레 위치 −85°/55°/190°, 폭 80°/60°/70°. 완전한 구나 닫힌 돔이 아니다.
- 앞뒤를 모두 좁히던 최초 시도는 둥근 기포처럼 보여 `phase-001`과 원래 프로필을 보존한 뒤 수정했다. 최종은 하류 방향으로 열리는 곡면으로, 밝은 전면과 길게 늘어진 낮은 불투명도 꼬리가 움직인다.
- 셰이더는 UV 방향으로 늘어진 노이즈, 불규칙한 경계, 좁은 전면, 낮은 농도의 내부 흐름을 조합한다. 전파 후 폭·불투명도가 줄고 노이즈로 해체된다.
- HDR 색 `(0.96, 1.00, 1.05, 1.00)`, 최대 불투명도 0.48, 불규칙성 0.65, 흐름 속도 6. Premultiplied alpha, depth test, 양면 표시, depth write 없음. 빛 반사·금속성·검은 본체 additive 변형 없음.
- 굴절, Screen-Space Distortion, 새 RendererFeature, Global Volume 변경은 하지 않았다. 실제 압력 물리나 주변 물체 밀림을 구현한 것도 아니다.

## 5. 후보 차이

| 후보 | 새 전면 P | 기존 D 보조선 |
|---|---|---|
| D | 없음 | 기존 5개 그대로 |
| P | 동일 P | 없음 |
| DP | 동일 P | 앞의 3개, 밝기 ×0.60, 폭 ×1.00 |
| DP-Lite | 동일 P | 앞의 2개, 밝기 ×0.28, 폭 ×0.65 |

DP/Lite의 변경은 복제된 QA 메모리 설정에만 적용한다. 저장된 D의 Data Asset은 쓰지 않는다. P는 세 후보에서 같은 데이터·같은 픽셀 결과로 재사용되며 비교용으로 각자 다른 압력 본체를 만들지 않았다.

## 6. 이동·확장·해체 시간

현재 새 Data Asset의 **실험값**:

| 구간 | 시각 |
|---|---|
| 시작 | 3ms |
| 초기 압축에서 확장 | 3–29ms |
| 최대 형태 유지 | 29–41ms |
| 해체 | 41–106ms |
| 종료 | 106ms |

확장은 ease-out이고 불투명도 곡선은 별도다. 불투명도가 먼저 최대에 근접한 뒤 형상이 확장된다. 메시 bounds 중심 X는 12ms `0.999m` → 33ms `1.490m` → 75ms `1.767m`로 전파됐다. 33ms의 메시 bounds 크기 약 `2.093 × 1.358 × 1.175m`이며 실제 보이는 알파 실루엣 크기와 다르다.

60Hz PNG/영상의 신호는 16.67/33.33/50/66.67/83.33ms의 5개 프레임에 나타나고 100ms에는 2/255 기준 아래다. 106ms의 활성 종료까지 항상 눈에 보인다는 뜻은 아니다. 원속도에서 짧으며 0.5배속 별도 영상은 시간 분석 보조용이다. DT의 짧은 설정을 복사하지 않았다.

## 7. 3D 깊이와 각도

정면·45°·측면·후면·78° 하이앵글 PNG, 33ms 고정 360° 120프레임, 애니메이션과 카메라가 함께 움직이는 120프레임 영상을 만들었다. 고정 360°의 최소 신호 2,019픽셀, 전체 120프레임에서 완전 소실/화면 경계 잘림 0.

측면에서 곡면의 앞뒤 폭이 달라지고, 후면에서 진행 방향이 반대로 보이므로 정면 카드 한 장과 다르다. 다만 축방향으로 바라보면 열린 곡면이 접힌 부채·부분 깔때기처럼 읽힐 가능성이 있다. **깊이가 있다는 기술 사실을 자연스러운 풍압이라는 미술적 성공과 같게 보지 않는다.**

## 8. G 단독과 합성 비교

사용자 지정 **G = V2 D 움직임 + Soft Glow**만 읽기 전용으로 사용한다. G의 Geometry/Sharp Rim/Soft Glow/Profile 원본은 수정하지 않았다. M/MG도 보존한다.

G와 새 L4의 카메라/타격점/시각을 맞추고, 압력 alpha 합성과 속도선 additive 합성을 나누었다. 기존 G의 검은 실루엣 mask에는 L4를 넣지 않고, 붉은 에너지 영역에는 기존 우선계수 0.9를 적용한다. 전경 대리물은 depth를 쓰면서 alpha 0을 유지하는 matte로 압력층을 가린다. 효과가 종료됐는데 불투명한 검은 영역이 남는 현상을 검사했다.

- L4 둘 다 OFF: G 원본과 25/180ms, 단독/도로 구도 모두 픽셀 차이 0.
- L4 ON: 33ms G+DP에서 4,556픽셀 변화, 불투명 검은 본체 변경 0.
- 60개 시간 프레임 전체: 검은 저휘도 픽셀 변경은 네 후보 모두 최대 0. 붉은색 분류를 잃은 최대 픽셀은 D 55 / P 34 / DP 45 / Lite 34. 이 수치는 정의된 RGB 임계값의 결과이며 후광 전체가 완벽히 동일하거나 가독성이 보장됐다는 뜻은 아니다.
- 프레임을 실제로 보면 G+P/Lite의 변화는 국소적이고 미묘하다. 검붉은 본체를 과하게 덮지 않지만, 더 강한 타격으로 느껴지는지는 별도 사용자 판단이다.

**합성 제한:** 보조 비교는 G의 검은 본체를 우선하는 화면 mask 합성이다. L2와 L4 사이의 실제 픽셀별 상호 depth 정렬을 완성한 최종 전투 통합이 아니다. 캐릭터·도로와 L4 사이의 가림은 실제 depth test를 사용한다. 두 사실을 구분한다.

## 9. 원속도 평가와 증거

`unity/Logs/ShibuyaPass4HImpactPressureQA/20261103/capture-001/`에 원본 PNG와 인코딩 영상 **31개**, manifest와 영상에서 다시 디코딩한 비교 시트를 보존했다. 모든 원속도 영상은 명시적 시간의 Unity GPU 이미지 60개/초를 인코딩했다. 실시간 Play Mode 60fps를 측정한 영상이 아니다. 연속 프레임·디코딩 이미지·메타데이터를 확인했으며 사람의 실시간 연속 시청/타격감 검수를 완료했다고 하지 않는다.

우선 볼 자료:

- `videos/D-P-DP-DPLite-four-loops.mp4`: 4후보 동시, 1초당 한 번, 4회 반복.
- `videos/D-vs-P-1x.mp4`, `P-vs-DP-1x.mp4`, `DP-vs-DP-Lite-1x.mp4`.
- `videos/G-only-vs-G-plus-{D,P,DP,DP-Lite}-1x.mp4`: G OFF/ON 동일 조건.
- `videos/DP-four-loops.mp4`, `DP-side-1x.mp4`, `DP-peak-360.mp4`, `DP-animated-orbit-1x.mp4`.
- `videos/G-plus-DP-context-1x.mp4`, `G-plus-DP-Lite-context-1x.mp4`, `G-DP-vs-DPLite-context-1x.mp4`.
- `videos/P-context-L4-only-1x.mp4`, `DP-context-L4-only-1x.mp4`, `DP-Lite-context-L4-only-1x.mp4`: G 없이 대리 캐릭터의 접촉점에서 풍압만 확인.
- `comparisons/all-times.png`: 8/12/25/33/55/75/90/130/180ms. `P-initial-vs-open-front.png`: 최초 기포형과 수정형. `*-five-views.png`, `G-comparison-33ms.png`, `decoded-*.png`.

촬영 변수: 단독 거리8m/FOV40, G 비교11.5m/FOV40, 도로·캐릭터6.5m/FOV60. 서로 다른 구도의 화면 크기를 직접 배율 비교하지 않는다. 동일 구도 내의 각 후보는 같은 카메라·색·시각이다. 압력 방향은 공통 타격 축 +X, 무작위 재시드 없음.

**관찰:** D보다 P의 넓은 흐름이 읽힌다. DP의 밝은 보조선은 여전히 스파크 인상을 남긴다. Lite는 그 인상이 줄고 P의 곡면을 더 쉽게 비교할 수 있다. **미확정:** G와 합쳐 정상 속도에서 '훨씬 강한 타격'으로 느껴질 정도인지는 아직 미술적 합격을 추천하기에 부족하다. 단순히 신호 면적이 늘었다는 이유로 임팩트 성공이라고 하지 않는다.

## 10. 잘림과 전경 가림

- 16개 yaw/일부 하이앵글 × 활성 시각 6개 = 96개 표본에서 경계 잘림 0, 최대 전면의 모든 각도에서 신호 존재.
- 60Hz 단독 네 후보 ×60프레임에서 경계 잘림 0. 고정360°120프레임도 0.
- 전면 불투명 벽을 두면 P 신호 0픽셀, 뒤쪽 벽에서는 11,961픽셀. 가림이 뒤집히거나 벽을 무시하지 않는다.
- G+대리물 비교에서 활성 전면과 복구 후 alpha matte, OFF 원본 일치를 검사했다. 실제 게임의 모든 맵·카메라 거리·동적 캐릭터 조합을 검증한 것은 아니다.

## 11. 리소스와 비용

- 신규 P: 메시 1개, 1,275정점, 2,304삼각형, Renderer 1개, 압력 Material 1개. 곡면 3개는 하나의 메시다. 매 Sample에서 기존 배열/메시를 갱신하며 매 프레임 GameObject/Material을 만들지 않는다.
- 독립 비교 도구는 옛 D sampler를 읽기 전용으로 보유하고 메시를 빌린 Renderer를 별도로 만든다. 따라서 P만 보여도 전체 도구의 live 증가량은 **Mesh6 / Material6 / Renderer13 / Camera2**다. 모두 P의 실제 draw 수라는 뜻이 아니다. 비활성 D 비교 자원도 포함된다.
- G+도로 비교의 기존 QA 체인까지 포함하면 live 증가량 **Mesh89 / Material60 / Renderer268 / Camera16**. 기존 시제품 도우미들이 가진 비활성 자원도 포함되는 무거운 Editor 비교 도구다. 이를 경량 전투 배치 비용으로 제시하지 않는다. `capture-001/resources.json`에 후보별 before/solo/context 원본 수치를 기록했다.
- 신규 합성 전용 ARGBHalf RT 5개 ×480² = 약8.79MiB. 기존 G의6개 약10.55MiB와 PreviewRenderUtility/기타 체인 RT·임시 읽기back은 별도다. 측정 RT 증가량은 풀 warming 영향으로 solo +1~2 / context +13~14이며, 소유 RT5개와 혼동하지 않는다.
- 단독은 한 번의 Preview scene render. DP 보조 합성은 G 색·mask를 각각 요청한 다음 L4 압력/선을 따로 렌더한다. G 내부 렌더에 더해 2 scene render와 5개의 Blit(복사 포함)이 생긴다. P나 D만이면 사용하지 않는 층의 render는 하지 않는다. 이는 코드 경로 수이며 Frame Debugger 실측 draw call이 아니다. G 내부 mask/blur 비용도 추가로 존재한다.
- warm 후 동일 QA3회 생성/촬영/종료: Mesh `1→1`, Material `114→114`, Renderer `75→75`, RT `43→43`, 소유 RT 잔류0. 누적 증가 미관측. 전역 자원 숫자는 다른 도구/캐시가 포함된 해당 실행의 값이다.
- 여러 반투명 곡면의 중첩 overdraw와 G 분리 합성 비용이 있다. GPU ms, hardware overdraw heatmap, 실제 draw call, 장시간 전투 성능은 측정하지 않았다. 굴절/새 전역 패스는 추가하지 않았다.

## 12. QA 메뉴 / Data Asset / 변경 파일

**Play Mode 없이** `JJK Game → 시부야 PASS4H → 흑섬 L4 Impact Pressure R&D`.

기본 P 단독으로 시작한다. 후보, G 참고 ON/OFF, 도로·캐릭터 대리물, 풍압 전면/보조선 개별 ON/OFF, 1x/0.5x 반복, 시각 slider, 33ms 고정, 정면/측면/45°/상단/후면, 드래그 회전/자동360°, 자원 정리/다시 읽기를 제공한다. 기존 L4 메뉴는 그대로다. 설정 선택 후 Inspector에서 한국어 label로 편집한다. SerializedProperty/PropertyDrawer 기반이며 Undo/기본 필드 편집을 유지한다. 설정 다시 읽기로 preview 복제본에 반영한다.

새 경로 `unity/Assets/Shibuya/Editor/BlackFlashImpactPressure/`:

1. `BlackFlashImpactPressureProfile.cs` — 새 Data/한국어 Inspector/부분 전면 drawer.
2. `BlackFlashImpactPressurePreview.cs` — 전면 geometry, D 읽기 전용 sampler, 독립 preview/G 보조 합성/정리.
3. `BlackFlashImpactPressureWindow.cs` — 독립 검수 창.
4. `BlackFlashImpactPressureValidation.cs` — targeted assertions/촬영, 고유 실행 폴더.
5. `BlackFlashAirPressure.shader` — 공기 전면.
6. `BlackFlashImpactPressureComposite.shader` — G 참고 합성.
7. `BlackFlash Impact Pressure QA.asset` — 실험 설정.

위 7개 자산의 `.meta` 7개와 폴더 `.meta` 1개, `tools/blackflash_impact_pressure_evidence.py`, 이 보고서를 합해 **신규17파일**. 기존 파일 수정0. QA PNG/영상/JSON/XML은 ignored `unity/Logs/...`에 별도 보존한다.

한국어 설정: 방향/시작/확장/유지/해체/길이/반경/전파 거리/공기색/불투명도·곡선/불규칙성/흐름/부분곡면 위치·폭·길이·반경·위상/DP·Lite의 보조선 개수·밝기·폭. 기존 D나 G의 같은 값을 중복 저장해 덮어쓰지 않고 원본 참조와 메모리 배율을 구별한다.

## 13. Targeted 기술 결과

최종 **`run-002` 단일12 PASS / 0 FAIL / 0 SKIP**. 최초 기포형 `run-001`도12 PASS지만 최종 결과에 합산하지 않는다. 최초 시각 문제가 기술 검사에 걸리지 않았다는 점을 그대로 기록한다. 신규 기술 FAIL은 없었으며 과거 L4 최초 잘림 FAIL·PASS4A 과거18건을 해결 처리하지 않았다.

| 검사 | 최종 |
|---|---|
| ShaderReferencesAndKoreanData | PASS |
| DExactOriginalPixels | PASS |
| PIsCurvedFinite3DSurface | PASS |
| PressureFrontPropagatesAndDissipates | PASS |
| CameraIndependentImpactFrame | PASS |
| PressureIdenticalAcrossPDPAndLite | PASS |
| BroaderPressureSignalThanRays | PASS |
| GOffOnAndLateMatteAlpha | PASS |
| BlackCorePreservedAndContributionVisible | PASS |
| ForegroundOcclusion | PASS |
| ActiveLifeViewsAndFrameBounds | PASS |
| RepeatAndResourceCleanup | PASS |

자체 Editor GPU assertion이며 Unity TestRunner 전체 regression이 아니다. `run-001/results.json`, `run-002/results.json` 원본과 대응 `results.xml` mirror를 보존했다. XML은 Python으로 원본 JSON을 변환한 것이다. 컴파일 성공, 신규 두 Shader 오류 없음. Console 오류0 / 기존 CS0108·CS0252 경고3 유지. 기존 경고는 재컴파일 때 buffer에 반복 기록됐고 삭제하지 않았다.

## 14. 보호·Git 최종 상태

- 시작1,643개 기존 tracked/untracked 파일 해시 변경0, 원본 레퍼런스6개 해시 변경0. 신규 GUID 중복/누락0, Data Asset의 Script/D/shader GUID4개 모두 실제 파일로 resolve.
- 기존 Logs63,791개 중 기존 QA 결과·XML·영상은 변경/삭제0. Unity가 자동 기록한 AssetImportWorker2개·shadercompiler7개 로그의 size/mtime만 진행했다. `preservation-audit.json`에 예외9개를 명시하며 모든 Logs가 byte 불변이라고 표현하지 않는다.
- `.slnx` SHA-256 전후 동일: `738a77e1525b1ae38053bff206c8fd54ccff3500759ae0c9c201512188171b71`.
- HEAD/브랜치 불변. staged0, tracked modified `.slnx`1개만, 기존 untracked239개와 신규17개=256개. `git diff --check` 오류0. 새 QA는 Git ignored 경로, 영상/원본 ref를 staging하지 않았다.
- 기존 전투 REV1, D/BASE/T/DT, G/M/MG, L6, 플레이어 입력/피해/카메라/Gojo/Domain/F aura/Scene/Prefab/Packages/ProjectSettings/locked settings를 수정하지 않았다. 종료 Play stopped, 씬 dirty false/root7, TimeScale1.
- staging/commit/push/fetch/merge/reset/clean/restore/브랜치/worktree/패키지 설치 없음.

## 15. 사용자 검수 및 남은 한계

1. 새 메뉴에서 **P / L4 단독 / G OFF / 1x 반복**으로 시작한다. '압력이 밀려나는 흐름'인지 '반투명 부채나 바람 마법'인지 먼저 판단한다.
2. D→P→DP→Lite를 같은 시각/구도로 비교한다. DP가 선만 더 복잡하게 보이면 그대로 불합격으로 판단한다.
3. G ON, 특히 G 단독과 G+P/Lite의 원속도 영상을 비교한다. 밝기만 늘고 타격의 압력감이 늘지 않았다면 그 한계가 남은 것이다.
4. 도로·캐릭터, 측면/상단/후면, 33ms 고정360°와 재생 중 회전을 확인한다. 끝이 접히거나 일정한 리본/원뿔처럼 보이는지 본다.
5. 자원 정리→재생/다시 읽기, 창 종료를 확인한다. 실제 전투에서 이 새 L4가 나오지 않는 것이 현재 의도다.

압력선보다 넓은 공기층으로의 구조 변경과 기술 검증은 완료했다. **강한 타격감의 미술적 합격은 보류**한다. P는 중심 접촉광을 대체하지 않으며 L1을 새로 구현하지 않았다. 현재 소리/카메라/새로운 hit-stop 없이 본체만 비교하므로 전체 합성의 최종 타격감도 확정하지 않는다. 후속 레이어/실제 전투 통합은 시작하지 않는다.

## 요청한 Q1–Q7

- **Q1 가는 스파크 해소:** P에서 기존 선은0개이고 넓은 흐름 신호가 D의 약7.8배다(33ms 동일조건). DP는 여전히 밝은 선이 먼저 읽히며 완전 해소가 아니다. Lite가 이를 줄인다.
- **Q2 공기가 밀리는가:** 방향으로 전파·확장·빠른 해체가 실제 존재하고 둥근 기포형은 수정했다. 다만 열린 부채/원뿔 인상과 약한 충격감은 남아 사용자 판단이 필요하다.
- **Q3 타격점/방향 연결:** 타격 좌표계를 실제 geometry에 적용하고 카메라 변경은 geometry를 바꾸지 않는다. 대리물 구도에서 접촉점 바깥으로 이동한다. 움직이는 실제 전투 이벤트에는 연결하지 않았다.
- **Q4 G가 더 강하고 빠른가:** 추가 흐름은 관측됐고 검은 본체는 보존됐다. 정상 속도에서 '훨씬 강력하다'고 확정할 근거는 부족하다. 합성 변화가 미묘하다는 한계를 남긴다.
- **Q5 무엇이 적합한가:** 구조 확인은 P, 보조 속도감까지 고려한 우선 사용자 검수 후보는 DP-Lite. DP를 자동 정답으로 선택하지 않는다.
- **Q6 L1과 구별되는가:** 이 구현은 중심을 번쩍이기보다 바깥으로 이동하는 낮은 불투명도 전면이다. 새 L1·화면 반전·카메라 충격을 추가하지 않았다. 최종 L1 동시합성은 미검증이다.
- **Q7 임시 PASS 추천인가:** **비교 가능한 R&D 시제품으로 검수 추천, 시각 합격 추천은 보류**. P/Lite를 사용자가 실제 원속도로 보고 판단해야 한다. 기술 CODEX VALIDATED를 USER VERIFIED로 승격하지 않는다.
