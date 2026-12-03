# PASS4H L4 — Impact Pressure Visibility Polish

2026-11-03 · **LOCAL UNCOMMITTED / CODEX VALIDATED(targeted 기술) / USER VERIFIED 대기**.

사용자가 마음에 들어 한 기존 3D 풍압을 보존하고 내부 대비(C)와 Peak 알파 곡선(T)만 분리 비교했다. 새 독립 QA이며 원본 P/DP/DP-Lite/D/T/DT/G/M/MG·실제 전투 REV1을 교체하지 않았다. 사용자 피드백의 '형상과 방향에 만족'을 L4 임시 PASS나 최종 시각 승인으로 확대하지 않는다.

## 1. 시작 Git / Unity

- 브랜치 `feat/shibuya-combat-mvp`, HEAD `4933b37a1e10380042981384bb92a4d356ce8107`.
- 시작 staged0 / tracked modified `unity/unity.slnx`1개 / 개별 untracked256개. 기존 PASS4H 로컬 작업이다.
- Unity6000.3.20f1 / Pipeline127.0.0.1:7800 ready, Play stopped, 진행 중 테스트 없음. ShibuyaCombatMVP dirty false / root7 / TimeScale1.
- 시작 Console 오류0 / 기존 경고3. AGENTS, CURRENT_HANDOFF/TASK, locked settings, SHIBUYA_COMBAT_REBOOT, BLACK_FLASH_VFX, 이전 Impact Pressure 및 Spatial Glow 보고서와 실제 Shader/Profile/Preview를 확인했다. reference README와 Unity validation workflow도 따랐다.
- 기존 파일1,660개 SHA-256, 기존 Logs65,441개 size/mtime, 원본 ref6개 SHA-256을 새 QA 루트에 기록했다. 미커밋 자료를 원격 체크포인트에 들어간 것으로 취급하지 않았다.
- QA 루트: `unity/Logs/ShibuyaPass4HL4VisibilityQA/20261103/`. 화면 직접 조작·강제 포커스·Play Mode 전환 없이 MCP/파일 검사를 사용했다. AutoTick/프레임률/Play Unfocused/URP/Volume 설정 변경 없음.

## 2. 원본이 희미했던 원인

기존 Shader의 최종 alpha는 `0.48 × 시간곡선 × 조각별opacity × 경계감쇠 × 길이감쇠 × (약한wake + 좁은front) × 해체 × 각도`의 곱이다. 낮은 내부 밀도에 여러 감쇠가 겹친다. 여기에 기본 흰색 계열이 밝은 배경과 가까워지고, G 합성에서는 검은 본체를 완전히 보호하고 붉은 영역도 우선하므로 풍압이 묻힌다.

원본의 확장은3–29ms, 형태 유지29–41ms, 해체41–106ms다. 최대 alpha곡선은21.54ms 부근을 지나 바로 감소한다. 60Hz 영상에서 보이는 전체 프레임은5개이지만 그 모두가 강한 Peak는 아니다. 메시 부족이나 본체 위치 오류로 단정하지 않았다.

원본 Premultiplied alpha blend, depth test, 양면 표시, 흰색·회색 방향을 유지했다. 새 emission/bloom·L1 섬광·카메라 흔들림으로 가시성을 대신하지 않았다.

## 3. P-C — 내부 대비만

새 `BlackFlashPressureVisibility.shader`는 기존 풍압 Shader의 형상·noise·flow·soft edge 계산을 유지한 뒤, 내부에만 선택적 보정을 더한다.

| 추가 데이터 | 현재 실험값 | 역할 |
|---|---:|---|
| 내부 불투명도 배율 |2.20|UV 내부의 압축 결을 강조, 전체 alpha 일괄 증가와 구분|
| 내부 밝기 배율 |1.15|내부 흐름에만 밝기 차이|
| 회색 압축 결 대비 |0.50|wake 일부에 회색 명도 편차, 별도 검은 외곽 아님|
| 대비 적용 강도 |1.00|내부 보정 강도|
| 가장자리 불투명도 배율 |1.00|원본 유지|
| 부드러운 가장자리 감쇠 지수 |1.00|원본 유지|

내부 마스크는 UV 가장자리와 시작·끝에서 감쇠한다. 원래의 Soft Falloff를 지우지 않는다. fragment alpha 상한0.65는 고체화를 억제하는 셰이더 보호값이다. 이번 C에서 원본 Profile의 opacity0.48·색·타이밍은 그대로다. P-C는 원본 alpha곡선을 쓴다.

투명 배경의33ms 검사: alpha>250/255인 불투명 픽셀0, 낮은 alpha(2–70/255) 경계6,340픽셀, 최대 alpha 약0.651(RGBA8 양자화). 이는 해당 표본의 기술 지표이며 모든 각도에서 판처럼 보이지 않는다는 미술적 증명은 아니다.

## 4. P-T — Peak 곡선만

원본 메시·Shader·색·opacity0.48·전파·해체·전체 수명106ms를 그대로 사용한다. 원본 ScriptableObject는 수정하지 않고 preview 복제본의 alpha곡선만 바꾼다.

새 정규화 curve 키: `(0,0), (.18,1), (.44,1), (.64,.75), (.84,.20), (1,0)`.

- 최대 alpha 유지 약21.54–48.32ms. 등장 및 확장 속도는 유지한다.
- 50ms의 전역 alpha 계수는 원본0.34585 → T0.47774. 실제 fragment alpha는 이후 경계·결·해체 등이 다시 곱해진다.
- geometry의 해체는 원본처럼41ms에 시작한다. 알파가 유지되는 동안에도 형상은 원래대로 전파·가늘어지므로 정지 포즈를 오래 붙잡는 방식이 아니다.
- 종료106ms 불변. 전체 playback을 늦추거나 수명을 연장하지 않았다.

기본 회색에서 BASE peak의65%를 공통 임계값으로 삼은 시간 표본:

| 표본률 | 시작 위상0 / ¼ / ½ / ¾프레임의 강한 표본 수 BASE → T |
|---|---|
|30Hz|1→1 / 1→1 / 2→2 / 1→2|
|60Hz|3→3 / 2→3 / 2→3 / 2→2|
|120Hz|5→6 / 4→5 / 4→5 / 4→5|

모든 위상에서 프레임 수가 늘지는 않는다. 해당 위상별 적분 노출은 모두 증가했고 짧은 연출 전체가 사라진 표본 조합은 없었다. 30Hz의 정상 속도에서 시간 차이는 더 작게 보일 수 있다.

## 5. P-CT 결합

P-C의 내부 대비와 P-T의 alpha곡선을 결합한다. 별도의 새 조형이나 이동을 만들지 않았다. 고정60Hz 회색 표본에서 가장 큰 명도차 합계는 모두33.33ms에 나타났다. 120Hz에서는 BASE/C25ms, T/CT33.33ms가 최대 표본이었다. 이는 표본 내 최대값이며 연속 시간상의 수학적 최대 시각을 확정한 것이 아니다.

최종 동일 카메라9.2m/FOV40, 480², 회색,33.33ms:

| 후보 | 배경과 차이>2/255인 픽셀 | 신호 내부 평균 명도차 | 화면 외곽 bbox |
|---|---:|---:|---|
|P-BASE|7,134|10.87|146×97px|
|P-C|7,273|18.89|146×97px|
|P-T|7,283|11.94|146×97px|
|P-CT|7,418|20.26|146×97px|
|DP-Lite-CT|7,714|21.17|178×150px|

명도차는 저장된RGB8에 Rec.709 가중치를 적용한 화면 지표이며 물리 luminance/HDR 밝기 측정이 아니다. C/CT가 픽셀을 크게 넓혀 새 판을 만드는 것보다 내부 차이를 높인 결과가 관측됐다. 수치 증가만으로 시각 합격을 판정하지 않는다.

## 6. DP-Lite-CT

풍압 P-CT는 그대로다. 기존 DP-Lite의 보조선2개 / 밝기×0.28 / 폭×0.65 / 원본 노출시간을 재사용한다. 보조선만 남겨 원본 DP-Lite와 같은8m 카메라로 비교했을 때12/33/55/90ms 픽셀 차이0.

속도선을 끄면 P-CT와 같은 시각의 출력이 정확히 일치한다. 시각 관측상 P-CT는 풍압만 보기 쉬우며, DP-Lite-CT는 방향과 속도 단서를 조금 더 준다. CT가 강해져 상대적으로 속도선의 지배감이 줄었지만, 일부 각도에서 긴 선이 먼저 보일 가능성은 남는다. 둘 중 하나를 자동 최종안으로 선택하지 않는다.

## 7. 배경별 가시성

기본 회색, 밝은 `(0.93,0.93,0.93)`, 어두운 `(0.025,0.032,0.045)` 배경을 같은 카메라·시각으로 비교했다. 값은 QA용 Data Asset에 있으며 환경광·Volume은 변경하지 않았다.

33ms의 RGB 절대차 총합 C/BASE 비율: 회색1.774배 / 어두움1.302배 / 밝음2.102배. 회색은 내부 결이 뚜렷해지고, 밝음에서도 원본보다 구분되지만 **흰색 계열이라 여전히 대비가 낮다**. 어두움에서는 밝은 전면이 가장 두드러진다. 낮은 알파 경계는 유지됐지만 눈부심·연기/부채 인상은 사용자 판단이 필요하다.

단독 영상뿐 아니라 G+각 후보의 회색/밝음/어두움 영상도 제공한다. 도로·캐릭터 구도는 실제 전투가 아니라 기존 불투명 대리물 stage다.

## 8. G 보조 합성

읽기 전용 기준은 **G = V2 D 움직임 + Sharp Rim + Soft Glow**. G 원본과 M/MG는 수정하지 않았다. 기존 G의 검은 mask·붉은 우선계수0.9를 그대로 사용한다. 새 풍압을 G의 검은 면 위로 덮는 방식으로 밝히지 않았다.

관측상 G+P-CT와 G+DP-Lite-CT에서는 기존보다 타격점 오른쪽으로 밀려나는 밝은 결이 쉽게 보인다. 특히50–67ms에서 원본 P보다 남는 내부 신호가 강하다. 다만 이것이 '더 짜릿한 타격감'으로 충분한지는 원속도 사용자 검수 사항이다. 소리/화면반전/카메라/새 hit-stop을 추가하지 않았다.

## 9. 최종 영상·이미지

최종: `unity/Logs/ShibuyaPass4HL4VisibilityQA/20261103/capture-002/`.

**62개 영상**, 원본 PNG, metadata, 디코딩 비교 이미지가 있다. 촬영은 Play Mode 녹화가 아니라 명시적 시각을 Unity GPU로 렌더한 오프라인 표본이다. 원속도 표기는 `age=f/FPS`로 인코딩한 시간이며 실시간 GPU60fps 성능 주장이 아니다.

우선 검수 자료:

- `videos/BASE-C-T-CT-four-loops.mp4` — BASE/C/T/CT 원속도4회.
- `BASE-vs-P-C-1x.mp4`, `BASE-vs-P-T-1x.mp4`, `BASE-vs-CT-bg0-1x.mp4`, `CT-vs-LiteCT-1x.mp4`.
- `BASE-vs-CT-bg1-1x.mp4`(어두움), `BASE-vs-CT-bg2-1x.mp4`(밝음).
- `G-only-vs-G-plus-P-BASE-1x.mp4`, `G-only-vs-G-plus-P-CT-1x.mp4`, `G-only-vs-G-plus-DP-Lite-CT-1x.mp4`, `G-CT-vs-LiteCT-1x.mp4`.
- `P-CT-peak-360.mp4`, `DP-Lite-CT-peak-360.mp4` — 실제60Hz peak 근처33ms 고정.
- `P-CT-animated-orbit-1x.mp4`, `DP-Lite-CT-animated-orbit-1x.mp4` — 두 후보 모두 재생 중 회전.
- `G-plus-P-CT-context-1x.mp4`, `G-plus-DP-Lite-CT-context-1x.mp4` — 도로·캐릭터 접촉점.
- 별도 `*-0.5x.mp4`, BASE/CT/Lite의30fps·120fps 시간 표본.

`comparisons/bg*-time-sequence.png`:8/16/25/33/50/67/83/100/130ms. `bg*-all-33ms.png`, `G-bg*-50ms.png`, `*-five-views.png`, `decoded-*.png`. 비교 시트는 원래 종횡비를 유지했다. 연속 프레임·영상 디코딩·metadata를 확인했으며 사람처럼 실시간 시청하며 조작감을 승인했다고 표현하지 않는다.

변수: 단독9.2m/FOV40, G11.5m/FOV40, 도로6.5m/FOV60. 같은 비교 안에서는 해상도·카메라·background·타격점·시각·고정 noise 위상을 맞췄다. 구도 간 픽셀 크기를 단순 비교하지 않는다.

## 10. 다각도·잘림·깊이

정면/측면/45°/후면/78° 하이앵글, peak360°와 animated orbit을 확인했다. peak360°120프레임의 최소 신호는 P-CT1,496픽셀 / DP-Lite-CT1,612픽셀, 잘림0/완전 소실0. 12개 시점×3활성시각 검사도 표시·경계 정상.

**발견·보완 이력:** 최초8m 단독 QA의 어두운 배경에서 꼬리가 드러나67/83ms 오른쪽이 잘렸다. `frame-check-001`은 **0 PASS / 1 FAIL**,75표본 중10개/81경계픽셀이다. 최초 `capture-001` 영상·이미지·JSON을 그대로 보존했다. 더 잘 보이게 한 결과 기존 P에서도 드러난 QA framing 부족이며 메시나 전파를 줄여 숨기지 않았다.

새 QA에만 단독 카메라 여유 배율1.15를 추가했다:8→9.2m. 모든 후보·배경에서 동일 적용. 기존 QA/원본 데이터/실제 카메라는 그대로다. 원본 P 및 Lite의 픽셀 비교 테스트는 새 preview의 여유 배율을1로 놓고 기존8m와 맞춰 여전히 차이0을 요구한다. 최종 `run-002`의 동일75표본은 잘림0, `capture-002`의5후보×3배경×60프레임=900표본도0이다. 기준 임계값2/255를 완화하지 않았다.

전경 벽으로 가리면 풍압 신호0픽셀, 후경 벽에서는12,006픽셀이다. G OFF와 G+원본P의 대리물 구도도 기존 출력과 정확히 일치한다. G/L4 사이 합성은 검은 mask를 우선하는 기존 비교 방식이며 L2와L4의 픽셀별 상호3D depth 통합을 새로 완성한 것은 아니다. 캐릭터/벽과L4의 depth test는 실제 사용한다.

## 11. 검붉은 주력 가림

실제 G 검은 mask를 써서 비교했다. 어두운 배경을 검은 파열로 잘못 세지 않는다. 3배경×5후보×60시간 표본에서 검은 본체 변경 최대0픽셀.

RGB 임계값으로 정의한 기존 붉은 픽셀의 분류 상실 최대 비율은 BASE/T 약0.603%, C/CT/Lite 약0.958%. 강조한 공기 결 때문에 후광 주변 일부 색이 옅어지는 변화는 남는다. 이 수치를 '후광이 전부 그대로'라는 뜻으로 표현하지 않는다. 본체의 주인공성·붉은 선의 선명도는 사용자 검수로 남긴다. OFF 출력 및 종료 후 복구는 원본과 픽셀 일치한다.

## 12. 형상·움직임 보존 근거

기존 공개 `AirPressureFront` 생성/샘플 알고리즘을 그대로 호출한다. 새 알고리즘으로 다시 조형하지 않았다. 모든5후보의8/16/25/33/50/67/83/100ms 정점 배열·삼각형 배열이 원본과 완전히 일치하며 총 수명도 동일하다. 원본의 곡면3개, 길이2.15m/반경0.70m/전파0.65m, fragment flow 시각이 보존됐다.

P-BASE는 원래 카메라 조건에서 원본P와6시각의 픽셀이 일치한다. G+P-BASE도 단독/대리물 구도에서 원본과 일치한다. 새 Contrast shader를 neutral strength0으로 놓으면 원본 shader와3시각의 픽셀 차이0. T는 원본shader를 사용한다. 따라서 더 큰 메시나 전체 속도 변경을 가시성 개선과 혼동하지 않는다.

## 13. 비용과 한계

- P 메시1개/1,275정점/2,304삼각형/Renderer1개는 그대로. 새pass/texture sample/굴절/blur/전역 Volume을 추가하지 않았다. 기존2noise 계산 뒤 내부 마스크·alpha·색 계산이 늘어난 셰이더 ALU 보정이다.
- 전체 단독 QA sampler의 live 증가량은 Mesh6 / Material6 / Renderer13 / Camera2로 이전과 같다. G+대리물 전체 chain은 Mesh89 / Material60 / Renderer268 / Camera16 증가로 이전과 같다. 비활성 옛 비교 도우미 자원을 포함한 수치이며 실제 draw 수가 아니다.
- 새 합성 소유RT5개(480² ARGBHalf) 약8.79MiB. 기존 G RT와 PreviewUtility의 버퍼는 별도. pooled RT 증가량은 solo1~2/context13~14로 warm 상태에 따라 다르다. 리소스 원본 `resources.json`.
- warm 후 생성/종료3회: Mesh/Material/Renderer/RT 모두 delta0, 소유RT잔류0. 종료→재생의 동일시각 픽셀 일치. 매 프레임 새GameObject/Material 생성 없음.
- CPU/GPU ms·Frame Debugger draw call·hardware overdraw·실제30/60/120Hz 디스플레이 성능은 측정하지 않았다. 기존 다중 preview chain은 여전히 무거운 Editor 도구다.
- 원본의 열린 부채/부분 원뿔 인상은 geometry를 보존했으므로 남아 있다. 밝은 배경의 낮은 대비와 어두운 배경에서의 밝은 전면도 미술적 검수 필요. 숫자나 alpha 상한만으로 불투명 판 인상·눈부심이 없다고 단정하지 않는다.

## 14. 테스트 / 컴파일 / 실패 이력

**최종 최신 고유16 PASS / 0 FAIL / 0 SKIP는 두 실행의 집계**다. 단일16개 전체 실행으로 표현하지 않는다.

| 기록 | 결과 | 의미 |
|---|---|---|
|run-001|단일13 PASS|초기8m. 밝은/어두운 배경 가시성 확인, 모든 배경의 잘림을 커버하지 못함|
|supplement-001|별도2 PASS|원본G합성·대리물/neutral shader|
|frame-check-001|**0 PASS / 1 FAIL**|어두운배경 잘림, 원본 보존|
|run-002|**단일14 PASS / 0 FAIL / 0 SKIP**|최종9.2m, 동일잘림기준 포함|
|supplement-002|**별도2 PASS / 0 FAIL / 0 SKIP**|최종 원본G합성·대리물/neutral shader|

최종14검사: ShaderDataAndKoreanSettings, PBaseMatchesOriginalPixels, AllCandidatesReuseExactGeometryAndLifetime, ContrastOnlyKeepsOriginalTiming, TimingOnlyKeepsOriginalShaderAndMotion, CTIsIndependentCombination, OriginalLiteRaysAreUnchanged, SelectiveSoftTransparency, ContrastAcrossThreeBackgrounds, PeakExposureAndSamplingPhases, GOffBlackCoreAndLateRecovery, ViewsBoundsAndForegroundDepth, RepeatCleanupAndProtectedState, AllBackgroundFrameBounds.

보완2검사: OriginalGCompositionAndProxyStage, NeutralContrastShaderMatchesOriginal.

각 디렉터리 `results.json`은 자체 Editor GPU assertion 원본, `results.xml`은 원본 JSON을 Python에서 변환한 JUnit 형식 사본이다. Unity TestRunner 전체 회귀를 재실행하지 않았다. 과거 L4 실패 및 PASS4A18건도 해결 처리하지 않았다.

컴파일 성공, 새 Shader 오류0, Console 오류0 / 기존 CS0108·CS0252 경고3. 경고는 재컴파일할 때 buffer에 반복됐으며 지우지 않았다. 최초 실패는 검사 assertion 기록이며 Unity Console를 거짓 성공으로 정리하지 않았다.

## 15. 신규 파일 / 한국어 Inspector / 메뉴

메뉴: **JJK Game → 시부야 PASS4H → 흑섬 L4 Impact Pressure Visibility Polish**. Play Mode 불필요. 기존 L4 메뉴는 유지한다.

5후보, G ON/OFF, 단독/도로·캐릭터, 기본회색/밝음/어두움, 전면/보조선 개별 ON/OFF, 원속도/0.5배속 반복, slider/33ms고정, 정면/측면/45°/상단/후면, 드래그/자동360°, 정리/다시읽기를 제공한다. 기본 선택은 비교 편의상 P-CT이며 최종 승인이나 게임 기본값 선정이 아니다.

Data Asset은 `unity/Assets/Shibuya/Editor/BlackFlashPressureVisibility/BlackFlash Pressure Visibility QA.asset`. 원본 참조·대비shader·내부opacity/밝기/회색결/대비강도·경계opacity/감쇠·Peakcurve·QA카메라여유·배경색을 한국어 CustomEditor/SerializedProperty로 조절한다. Undo/기본 object picker/curve 편집을 유지한다. 원본geometry·기간은 참조하며 중복 필드로 저장하지 않는다. 설정 변경 후 창의 '설정 다시 읽기'로 preview 복제본에 반영한다.

이번 신규 **15파일**, 기존 파일 수정0:

- 위 폴더의 `BlackFlashPressureVisibilityProfile.cs`, `BlackFlashPressureVisibilityPreview.cs`, `BlackFlashPressureVisibilityWindow.cs`, `BlackFlashPressureVisibilityValidation.cs`, `BlackFlashPressureVisibility.shader`, `BlackFlash Pressure Visibility QA.asset`.
- 이6자산의 `.meta`6개와 폴더 `.meta`1개.
- `tools/blackflash_pressure_visibility_evidence.py`.
- 이 보고서 `docs/SHIBUYA_BLACK_FLASH_L4_VISIBILITY_POLISH_REVIEW.md`.

## 16. 보호 감사 / 최종 Git

작업 전1,660파일 해시 변경0, ref6개 변경0. 기존 P/DP/Lite/D/T/DT/G/M/MG/REV1/Gojo/Domain/전투/아우라/Scene/Prefab/Packages/ProjectSettings/locked 문서·기존 미커밋 코드 모두 보존했다. 신규meta 누락/중복GUID0, DataAsset Script/원본P/shader GUID3개 모두 resolve.

기존 Logs65,441개 중 기존 QA·XML·실패·영상 변경/삭제0. Unity가 자동 갱신한 AssetImportWorker2개·shadercompiler5개 로그만 size/mtime이 변했다. 모든 Logs가 byte불변이었다고 하지 않는다. `preservation-audit.json`에 예외7개를 기록했다.

`.slnx` SHA-256 전후 동일:
`738a77e1525b1ae38053bff206c8fd54ccff3500759ae0c9c201512188171b71`.

브랜치/HEAD 불변, staged0, tracked modified `.slnx`1개, untracked271개(기존256+신규15). QA는 ignored Logs에 로컬 보존. `git diff --check` 오류0. Unity stopped / 씬clean root7 / TimeScale1 유지. staging/commit/push/fetch/merge/reset/clean/restore/branch/worktree/패키지설치 없음.

## 17. 사용자 검수와 Q1–Q7

우선 P-BASE↔P-C를 원속도로 보고 내부 대비만 판단한 뒤, P-T와 P-CT에서 시간 차이를 본다. 이어 P-CT↔DP-Lite-CT, G OFF/ON, 밝은/어두운 배경, 도로 구도,360°를 확인한다. 풍압이 더 잘 보이되 검붉은 주력이 여전히 주인공인지, 밝은 전면이 흰 종이나 지속형 바람처럼 보이지 않는지가 핵심이다. 임시 자원 정리 후 다시읽기/재생도 가능하다.

| 질문 | 확인된 사실 / 관측 / 남은 판단 |
|---|---|
|Q1 더 명확한가?|동일화면의 내부 명도차와 50–67ms 신호가 증가했다. 실제 프레임에서도 원본보다 밝은 결이 쉽게 구분된다. 밝은 배경의 대비 한계는 남는다.|
|Q2 부드러움 유지?|원본shape·flow·softedge를 재사용했고 낮은alpha경계가 남는다. 기존 부채/막 인상도 유지될 수 있어 사용자 판단이 필요하다.|
|Q3 불투명 판 아닌가?|검사 표본에서 불투명픽셀0. 시각 관측에서는 완전히 채운 흰 판보다 결·빈 공간이 남는다. 고체처럼 느끼는지의 미술적 판정은 자동화하지 않았다.|
|Q4 Peak로 강해졌나?|수명은106ms 그대로, 일부표본위상의 강한프레임이 증가하고 적분노출은 모두 증가했다. 타격감 향상은 사용자 원속도 검수 사항이다.|
|Q5 CT와Lite중 자연스러운가?|P-CT는 풍압을 독립적으로 읽기 쉽고 Lite는 약한 속도 단서를 준다. 둘 다 검수 추천. 자동 최종안 없음.|
|Q6 G타격감에 확실히 기여?|G옆 밝은 압력 결이 전보다 잘 보이며 검은 본체는 변경0. '확실히 더 강력하다'는 주관적 결론은 아직 보류한다.|
|Q7 임시PASS에 올릴 수 있나?|**사용자 임시PASS 검수에 올릴 자료와 기술 상태는 준비됐다.** USER VERIFIED 없이 임시PASS를 선언하지 않는다.|

이번 작업은 가시성 폴리시 독립 QA에서 종료한다. 실제 전투 REV1 교체·다른 레이어 구현·후속 PASS·Git 저장은 진행하지 않는다.
