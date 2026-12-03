# PASS4H V9 Timing QA

2026-12-03 KST · 독립 검수 후보. 2026-12-04 KST · **사용자 시각 검수 불합격**. 후보 코드와 QA 원본은 LOCAL_ONLY.

## 2026-12-04 사용자 직접 검수

출처는 2026-12-04 Knowledge System V2 체크포인트 요청의 사용자 피드백이다.

> V9 Timing QA를 직접 검수했다.
>
> 결과가 썩 좋지 않았으며 기존 V9 대비 타격감 및 타이밍 개선이 체감되지 않을 정도였다.
>
> 기술 검증은 통과했지만 사용자 시각 검수는 불합격이다.
>
> V9의 검붉은 파열 표현도 다시 아쉬움을 느꼈다.

다음 작업은 Claude Code의 독립 재분석 및 구현이며 신규 `jjk-vfx-craft` Skill을 사용할 예정이다. 아래는 12-03 제작·기술 검증 당시의 비교와 판단이다. [현재 상태](active/CURRENT_TASK.md#현재-상태)

## 사용자 의견과 작업 범위

출처는 이번에 첨부된 PASS4H V9 Timing & Impact Polish 요청의 2절이다.

> 일단 v9 봤을 때 이펙트는 충분히 좋아진거 같아
> 여기서 멈춰도 될 정도로
>
> 다만 이젠 시간 관계 즉 타이밍 같은걸
> 맞추면 좋을거 같아
>
> 지금 흑섬은 터지고 바로 사라지는 느낌이야
> 조금 파지직 하는 잔류가 조금 더 길게
> 남으면 좋을 듯
>
> 그리고 주팬퍼도 그렇고 때릴 때
> 뭔가 묵직함이 있거든?
> 사운드도 사운드인데 그 잠깐 슬로우 걸리는거처럼
> 흑섬이 터질 때 뭔가 묵직한 연출이 있어

12-03의 긍정 평가는 **CLAUDE-V9 외형**에 적용됐다. 제작 당시 전체 타격 연출과 실제 전투 적용, 신규 타이밍 후보의 사용자 승인 여부는 검수 대기였다. 원래 V9 외형과 설정을 그대로 참조하며 기존 광원, 흑백, 파열 정점, 적색 해제와 풍압 시간표는 모든 타이밍 조건에서 같다. 새로운 잔류, 시부야 두 참가자의 자세 유지, 슬로우 복귀, 선택 카메라를 각각 비교했다.

요청의 ‘조금 더 길게’는 정점의 연장이 아니라 캐릭터가 타격 자세를 풀고 나서도 몇 번 검붉게 끊어 켜지는 여운으로 해석했다. ‘묵직함’은 접촉을 알아볼 시간이 생기고, 그 뒤에 피격자의 이동과 공기가 이어서 풀리는 관계로 해석했다. 영상만으로 원작이 엔진 슬로우를 사용하는지는 확인할 수 없다.

## 원본 재관찰과 움직임 명세

원본을 FFmpeg로 네이티브 순서에 맞춰 다시 디코드했다. 30fps 녹화 기준이며, 한 프레임은 약 33ms다. 캐릭터의 머리·손·뒷발과 타격점 주변 획·방울·흰 호를 따로 봤다. 화면의 위치는 카메라 변화와 모델 이동이 섞일 수 있어 월드 이동량으로 환산하지 않았다.

| 표본 | 최초 충격 및 자세 | VFX 변화·해제·여운 |
| --- | --- | --- |
| 팬텀 퍼레이드 유지 단발 표본, F241부터 | F241–242 백색. F243–251의 얼굴·뒷발과 주먹의 방향은 같은 런지 계열에 머문다. 블러와 확대가 있어 전 프레임의 픽셀 동일 자세까지 확인할 수 없다. F260–266에서 머리·뒷발 배치가 달라지며 자세가 풀린다. | F243–247에서 큰 파열과 흰 풍압이 이미 겹친다. 약 400ms의 F253–254에 풍압이 큰 획을 이어받는다. F256–258 우상향 얇은 획, F262 아래로 나가는 흔적, F270–272 바닥 가까이의 검붉은 획과 먹물은 자세가 풀린 뒤에 남는다. F264–268처럼 선이 약한 틈이 있다. [접촉](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/research/yuji-contact.jpg) · [잔류](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/research/yuji-tail.jpg) |
| 팬텀 퍼레이드 유지 연속타 F33 이후 | F33–35 백색 컷. 첫 타격에서 나오는 유지의 실루엣이 F52–54에는 오른쪽으로 이동한다. F55–56의 다음 접촉은 자세와 화면이 다시 달라진다. | F36–42 주획, F43–46 풍압이 이어받음, F48–50 검붉은 꼬리. 첫 타격 일부 파편이 남은 상태로 약 0.73초에 두 번째 파열 정점. [연속](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/research/yuji-chain.jpg) |
| 팬텀 퍼레이드 나나미 F2002와 고죠 F2742 | 나나미의 무기와 뒷다리가 내려찍은 자세를 유지한 뒤 F2027에 크게 풀린다. 고죠는 F2746–2752의 팔·어깨 방향이 큰 획 교체보다 천천히 변하고 F2770 이후 몸이 타격점에서 떨어진다. | 나나미 F2017·F2025에서 국소 획이 별도로 읽힌다. 고죠 F2760, F2764, F2774에 얇은 획이 서로 다른 자리로 나타난다. F2776 이후 먹물·방울과 늦은 소멸을 구분한다. [나나미](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/research/nanami.jpg) · [고죠](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/research/gojo.jpg) |
| 로블록스 Manji Kick 흑섬 F45와 별도 counter F103 | 흑섬은 F45–48 암전·흑백 뒤 F49부터 붉은 화면. 길 가장자리와 인물의 상대 위치가 F55–67에서 크게 달라져 카메라 이동과 피격 이동을 함께 읽어야 한다. counter는 오렌지 충격과 아래로 쏠리는 인체가 별개의 표본이다. | 흑섬 F55–64의 국소 밝은 재점화와 F65–71의 검붉은 재형성이 구분된다. F73–85에는 연기 사이에 굽은 짙은 흔적이 지속된다. 약 1.3초 끝은 컷 전환이라 정확한 자연 소멸 시각은 모른다. counter의 풍압·분진은 후속 충격 구간으로 읽히며 검붉은 여운 비교에서 제외했다. [흑섬 접촉](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/research/manji-contact.jpg) · [잔류](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/research/manji-tail.jpg) · [반격](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/research/counter.jpg) |
| 로블록스 Divergent Fist 피니셔 F369 | 청록 선행기, 흑백, 화면을 넓게 차지하는 밝은 정점의 순서다. 카메라와 공격자 실루엣이 움직여 일반 타격의 정지 시간 기준으로 쓰기 어렵다. | F373–380 흰 심, F382–390 굽은 검붉은 형상의 유지와 교체, F396–402 가는 흔적의 소멸. 활성 방전과 남은 흔적을 합쳐 일반 흑섬 수명으로 쓰지 않는다. [피니셔](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/research/divergent.jpg) |
| 유지 특수기 F1386~1488 · 애니 F430~470 | 유지 특수기는 큰 주먹과 전용 컷인, 긴 백색 편집이 개입한다. 애니에서는 컷인 카메라와 공간 압력 호가 엄격히 연출된 구도다. | 애니 F442까지 두꺼운 흰 심이 두드러지고 F444 이후 꺾임의 일부분을 공유하는 어두운 파열이 남는다. F462–466의 커진 획은 카메라·편집과 함께 바뀐다. [특수기](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/research/yuji-special.jpg) · [애니](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/research/anime.jpg) |

ChatGPT가 지목한 **유지 F243–251의 자세와 VFX의 분리**에 동의한다. **1초까지 검붉은 여운**도 주팬퍼에서 화면 흔적으로 확인했다. 1초 내내 방전이 이어진다는 해석은 F264–268의 틈과 맞지 않는다. 로블록스 사례는 반격 흑섬과 피니셔여서 일반 평타의 수명으로 일반화할 수 없다. 첫 풍압은 파열과 이미 겹쳐 있고 자세 해제 뒤까지 남으므로 85ms까지 기다렸다가 켤 이유가 없었다. 캐릭터 자세 유지, 애니메이션 속도, 반복 녹화 프레임, 카메라 이동은 영상에서 분리된 엔진 신호가 아니다.

## V9 원본의 시간표와 체감 단절

원본 **run-03** 도로·L0 OFF·풍압 단독 프레임을 읽고 983ms 프레임과 채널 최대 차이가 18/255를 넘는 면적을 측정했다. 도로의 카메라 효과 포함, 단색 풍압 단독이라는 조건이 달라 절대 효과 크기의 비교로 쓰지 않는다.

| 적중 이후 | V9 설정 및 GPU 화면 |
| --- | --- |
| 0–55ms | 접촉광과 반전. 반전은 6ms 도달 → 32ms까지 유지 → 55ms 종료. 접촉광은 적색 구간과도 겹친다. |
| 약 46–133ms | 풍압 시작 설정 46ms. 67–133ms 큰 파열과 풍압의 중첩. 적색은 36ms 시작, 62ms 최대. |
| 약 150–300ms | 큰 획이 끊어지고 중형 파열·파편과 흰 풍압이 이어받는다. 적색 유지 190ms, 300ms 종료이며 공기 전진으로 안쪽부터 걷힌다. |
| 약 333–670ms | 풍압 단독에서 333ms에 강한 차이는 0%였다. L0를 끈 합성은 333ms 11.39% → 433ms 1.91% → 533ms 0.77% → 667ms 0.25%다. 후반의 점과 연무에 비해 다시 읽을 수 있는 뚜렷한 덩어리 또는 가는 선의 점화가 적다. |
| 약 800ms 이후 | 같은 차이 기준에서 0%. 설정 수명과 검수 화면에서 알아볼 수 있는 수명이 갈라진다. |

빨리 사라지는 인상에는 **333–433ms의 시각 점유 급감과 후반의 약한 움직임**이 함께 기여한다. 수명 슬라이더만 연장하면 정점과 풍압이 풀린 이후에도 같은 점이 더 오래 남는다. [V9 원본 시간 시트](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/research/original-v9-timeline.jpg) · [측정 CSV](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/research/original-v9-activity.csv)

## 프로젝트 시간 경로와 후보 설계

- 실제 피해 경로는 `ShibuyaFighter`에서 유효 결과를 확정하고, 기존 `ShibuyaCombatDamageResults.Resolved`를 REV1 `ShibuyaBlackFlashPresentation`이 받는다. REV1은 유효 피해·흑섬·장면·고유 결과 키를 확인하고 `Time.unscaledTimeAsDouble`로 효과를 진행한다.
- 기존 `ApplyLocalHitStop`은 공격자와 피격자의 기한에만 `Max(현재 기한, 지금 + 정지)`를 적용한다. 전역 배속과 비참여 캐릭터는 건드리지 않는다. 현 기본 평타 첫 두 타는 0ms, 기존 마무리 공격의 재사용 기준은 65ms다. `ShibuyaBlockVisual`은 맞는 순간의 자세를 기존 참가자 전투 시간에 맞춰 그린다.
- `PresentationBeatClock`은 공급된 시간에서 차례대로 이벤트를 소비하는 기존 도구다. 이번에는 프레임과 순서를 자유롭게 왕복하는 검수이므로 상태를 소비하는 도구 대신 기록된 적중 시각을 조회했다. 실제 전투에 신규 시간 소유권이나 두 번째 적중 요청을 추가하지 않았다. [시간 제어 코드](../unity/Assets/Shibuya/Scripts/ShibuyaFighter.cs) · [REV1](../unity/Assets/Shibuya/Scripts/ShibuyaBlackFlashPresentation.cs) · [BeatClock](../unity/Assets/Scripts/Core/PresentationBeatClock.cs)

동일한 시부야 씬을 Play Mode에서 열어 기존 플레이어·더미의 프로시저럴 공격과 피격 자세를 기록했다. 검수에서만 난수를 주입해 단발과 실제 연속 적중을 재현했다. 기존 평타의 설정과 자세 계산을 그대로 사용해 한 번의 50 피해, 연속 표본의 50·55 피해를 관찰했다. 연속 적중은 약 **388.5ms 간격**이며 각 적중 위치가 다르다. 렌더는 동일한 씬의 블록아웃과 기존 프리팹 메시·재질로 다시 만든 프리뷰 씬에 기록된 자세를 적용한다. 피해·입력·카메라 제어권이 없는 프리뷰다. [Play Mode 채집 XML](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/motion-01/results.xml)

| 시간·조건 | 구현 |
| --- | --- |
| A 기존 V9 | 동일 시부야 무대와 실제 자세 기록에 기존 V9 시간·외형을 적용한다. |
| B 후속 잔류 | 249ms부터 큰 획 사이를 잇던 검붉은 잔류를 여러 깊이에서 짧게 점화한다. 하나의 점화도 방향·두께가 변하고 끝이 깎인다. 84ms 출발 간격은 후반에 길어지고 겹치는 수·크기·존재감이 줄어든다. 적중 위치에 남으며 풍압 방향으로 조금 밀린다. 기본 종료 상한 1.02초, 비교 0.8·1.0·1.2초. 흰 심은 기존과 같이 기본 꺼짐. |
| C 자세 유지 | B에 공격자와 피격자의 **65ms 접촉 자세 유지**를 더한다. VFX·풍압·배경은 실제 시간으로 진행한다. 자세 시간은 짧게 지연됐다가 다음 적중 전에 원래 기록에 부드럽게 붙는다. |
| D 슬로우 복귀 | C의 유지가 끝난 뒤 0.52배속에서 100ms 안에 정상 배속으로 올라간다. 두 타 사이가 짧으면 유지와 복귀 시간을 그 간격에 제한한다. |
| E 카메라 | C에서 기존 V9의 충격 카메라 대신 타격 방향을 따라 짧은 오프셋과 줌을 시험했다. 210ms 이내 합성 좌표는 원위치다. 컷·타깃 이동을 추가하지 않았다. |

정점, 풍압, 적색 해제는 A부터 E까지 같은 실제 시간이다. 연속 비교에서는 두 V9 메시와 후속 잔류가 각각 적중 위치에 남는다. 화면 변환·카메라 충격은 최신 적중 기준으로 한 번만 적용한다. 각각의 연출 시간이 다음 적중 시점과 입력을 바꾸는 호출 경로는 없다.

## 공개 기술 시험 결과

| 자료 | 이번에 확인한 변화 |
| --- | --- |
| Reanimate · MIT | 기존 인접 프레임 분석의 ‘정점→압력→잔류’를 자세·카메라·흑백·풍압·가는 획 각각의 시작·끝·유지 구간으로 다시 썼다. 유지 F243~251을 몸의 박자로 두고, F262와 F270 근처를 후반에 재점화한 별개의 사건으로 해석하게 됐다. 힘을 키우는 새 시간 선택은 풍압을 지연시키는 쪽에서 자세만 잠깐 유지하는 쪽으로 바뀌었다. 가상 스텝·브라우저 자동 캡처·허용 오차 수치는 적용하지 않았다. 기존 FFmpeg와 Unity로 프레임 비교를 했다. [SKILL](https://github.com/NiazMorshed2007/reanimate/blob/main/skills/reanimate/SKILL.md) · [Motion Spec](https://github.com/NiazMorshed2007/reanimate/blob/main/skills/reanimate/references/analysis.md) |
| Scenario Unity VFX · MIT | 실제 게임 구도, 종료 뒤 확인, 동시 발생 사례의 우선순위가 유용했다. 기존 싱글 프리뷰 검사에 실제 연속 적중 및 동시 두 앵커를 더했다. 두 잔류를 하나의 동적 메시로 합치고 기존 가시영역 패스에 넣었다. 범용 수명 가이드나 수치 예산을 이번 QA에 적용할 근거는 확인하지 못했다. 런타임 overdraw·CPU/GPU 비용은 따로 재야 한다. [Scenario Unity VFX](https://github.com/scenario-labs/skills/blob/main/skills/game-engines/unity/scenario-unity-vfx/SKILL.md) |
| Unity Reference VFX · 라이선스 미확인 | 분리 검증, 승인받은 외형을 고정하고 대표 각도와 가림을 확인하는 기준을 활용했다. 이번 범위에 압력 형상을 새로 만들거나 텍스처 금지를 도입할 실익은 없었다. [작업 순서](https://github.com/iplayabcclaw/unity-reference-vfx/blob/main/SKILL.md) · [검증 단계](https://github.com/iplayabcclaw/unity-reference-vfx/blob/main/references/integration-and-validation.md) |
| RNG-VFX · MIT | 인접 프레임에서 같은 획의 변형과 새 점화를 나눴다. 점화 시 고정한 시드와 나이에 따라 움직이는 경로, 출현과 퇴장에 다른 속도 곡선을 사용했다. 작은 후속 방전은 흑섬의 의도에 따라 짧게 끊어 켠다. [Motion quality](https://github.com/MRRengi/rng-vfx/blob/main/skills/rng-vfx/references/motion.md) |

외부 Skill·패키지·모델·MCP의 설치나 소스 코드를 가져오는 작업은 없었다. 남길 만한 방법은 **같은 적중 시각을 기준으로 자세·카메라·풍압·잔류를 각기 재생하면서 비교하는 것**이다. 지속형 술식도 시전 자세와 후속 월드 효과에 서로 다른 종료점을 주고, 연속 사용에서 서로를 덮는지 확인하는 데 쓸 수 있다.

## GPU 화면에서 택한 기본값

**C를 기본 제안으로 두었다.** B에서는 약 0.7–1초 사이에도 맞은 자리에 검붉은 획이 간헐적으로 읽힌다. 0.8초는 마지막 박자가 일찍 닫히고, 1.2초는 두 캐릭터가 이미 정지 자세로 돌아선 뒤에도 국소 방전이 추가로 들어온다. 약 1초는 짧은 틈과 마지막 점화를 둘 다 보여 준다. C에서는 43ms에도 얼굴·팔·피격자의 기울기가 접촉 자세에 남고 VFX는 43ms 진행돼 있다. 110ms 표본의 자세 시각은 C가 약 47ms, D가 약 28ms다. D는 앞으로 밀리는 자세를 길게 보여 주는 대신 160–227ms에도 동작이 풀리는 박자가 늦다. 시부야 블록 캐릭터 표본에서는 C가 접촉을 읽을 시간이 생기면서 두 번째 타격이 덜 늘어지는 장점이 있어 **슬로우와 대체 카메라를 기본값에서 껐다.** [자세·파열 동시 시트](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/run-01/sheets/pose-and-effects.jpg) · [자세 시계만](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/run-01/sheets/pose-clock-only.jpg) · [수명 3안](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/run-01/sheets/residue-duration.jpg)

풍압은 그대로 46ms 전후 정점과 겹쳐 흐르고, C의 자세가 풀리기 시작할 때 화면에 이어진다. 카메라 E는 기존 V9의 잔진동을 방향성 있는 짧은 밀림으로 대체하는 비교용이다. 실제 시부야 플레이어의 잠금 카메라나 시네마틱 상태에는 접근하지 않는다. 원본 레퍼런스와 GPU 비교를 동일 적중 경과 시간에 맞춰 묶었다. [시간축 대조](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/run-01/sheets/reference-timelines.jpg) · [연속 타격 시트](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/run-01/sheets/chain-overlap.jpg)

## 검수 메뉴와 자료

**JJK Game → 시부야 PASS4H → 흑섬 V9 타이밍 비교**. A–E를 전환하고 **실제 연속 흑섬 기록**, **자세만**, **화면 임팩트**를 비교한다. **설정 선택**에서 한국어 Inspector의 잔류 전체 수명·점화 간격·크기·감쇠, 자세 유지, 느린 복귀 속도·시간, 방향 카메라 충격을 조절한다. 설정 에셋 모드가 이 값과 ON/OFF를 읽는다. [설정 에셋](../unity/Assets/Shibuya/Editor/BlackFlashV9Timing/%ED%9D%91%EC%84%AC%20V9%20%ED%83%80%EC%9D%B4%EB%B0%8D%20QA.asset)

| 비교 | 자료 |
| --- | --- |
| V9 vs 기본 제안 | [1배속 무음](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/run-01/videos/v9-vs-timing-1x.mp4) · [1배속 기존 타격음](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/run-01/videos/v9-vs-timing-1x-with-impact.mp4) · [0.25배속](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/run-01/videos/v9-vs-timing-quarter.mp4) |
| 후속 잔류 | [A와 B](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/run-01/videos/residue-only-1x.mp4) · [0.8·1.0·1.2초](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/run-01/videos/residue-lifetimes-half.mp4) |
| 자세, 슬로우, 카메라 | [히트스톱 제안 ON/OFF](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/run-01/videos/hold-on-off-half.mp4) · [슬로우 ON/OFF](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/run-01/videos/slow-on-off-half.mp4) · [자세만](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/run-01/videos/actors-only-hold-slow-half.mp4) · [카메라 비교](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/run-01/videos/camera-compare-half.mp4) |
| 전장 및 연속 | [시부야 사선 구도](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/run-01/videos/shibuya-diagonal-1x.mp4) · [실제 연속 흑섬 자세와 적중 시각](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/run-01/videos/two-black-flashes-1x.mp4) · [연속 유음](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/run-01/videos/two-black-flashes-1x-with-impact.mp4) |

GPU 표본은 720×404에서 1/60초 간격으로 샘플링했다. 영상 아래 빨간 표시는 실제 적중 기준 경과, 파란 점은 사용하는 자세의 시각이다. VFX 시계 값과 머리 위치는 [프레임 CSV](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/run-01/frames/solo/C/clocks.csv)에 있다. 유음 영상은 시부야의 기존 임시 타격음을 Play Mode에서 채집해 두 후보의 공통 적중 시각에 같은 음높이와 볼륨으로 후편집했다. 게임의 공간 음향이나 새 흑섬 사운드를 검증한 결과는 아니다.

## 검증과 한계

- Unity 6000.3.20f1, D3D11, RTX 5060에서 GPU 16 PASS / 0 FAIL. V9 원본과 신규 합성의 기능 OFF 12개 무대 표본은 채널 기준 다른 픽셀 0이었다. 동일 캐릭터·시점에서 A/B의 110ms도 완전히 같았다.
- 550–983ms 사이를 33ms 간격으로 확인한 14개 표본 중 11개에서 신규 잔류가 활성화됐다. 같은 시각 A/B의 변경 면적 최대는 3,120픽셀이었다. 역순 탐색·종료 후 소멸은 동일했고 자원 잔여는 0이었다. 이 픽셀 값은 후반에 변화가 있다는 기술 근거다.
- 두 참가자 자세의 머리 위치는 유지 구간에 고정됐고 GPU 파열은 변했다. 2타 적중 시각을 공유하고 잔류는 동시에 남는다. 신규 프리뷰의 카메라 변환은 원위치로 돌아갔다. 프리뷰가 전역 배속, 실제 씬 카메라와 실제 전투 결과에 쓰는 상태는 검증 범위 안에서 보존됐다. [GPU 결과](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/run-01/results.txt)
- 최초 근접 GPU 시안은 크게 펼쳐지는 V9 정점 일부가 화면 가장자리에서 잘려 읽혔다. 카메라 거리만 8.9m에서 10.3m로 되돌렸다. 정점의 쏠림에 따라 화면 끝을 넘는 긴 획은 남고, 두 참가자 비교에는 같은 카메라를 썼다. [근접 시안](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/quick-01/C/0.100.png)

기존 PASS4H 회귀 21개는 모두 통과했다. 여기에 새 자세 채집까지 포함한 첫 실행은 22 PASS / 1 FAIL이었다. 연속 채집에서 확인한 흑섬 결과가 한 번뿐이었다. 가장 이른 예약 뒤 버퍼가 활성 상태인지 확인하지 않던 채집 입력을 회복 후반으로 옮겼고, 수락된 두 번째 공격이 없을 때만 다시 입력하도록 수정했다. 누락의 정확한 런타임 원인은 확정하지 않았다. 단발·연속 채집 재검사는 2 PASS / 0 FAIL이었다. 검수 영상에는 앞서 성공한 첫 유효 런타임 기록을 사용했다. [첫 회귀 XML](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/regression/results.xml) · [채집 재검사](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/motion-02/results.xml)

출력 영상 12개를 끝까지 디코드했고, 유음 영상 2개의 AAC 스트림을 확인했다. 사용자가 보는 1배속의 체감 무게와 개인의 청취는 직접 확인하지 못했다. GPU 프레임·원본 연속 프레임·음원 타임스탬프를 확인했다. 시부야 블록 모델은 긴 정점에서 팔·몸 일부가 가려진다. 신규 시간 연출을 실제 경기에서 적용한 상태의 다른 캐릭터·입력 타이밍·3인 이상·런타임 비용은 미검증이다. [동영상 검사](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/run-01/video-probe.json)

## 프로젝트 보존

브랜치 `feat/shibuya-combat-mvp`, 로컬 HEAD·원격 추적값·작업 시작 GitHub 직접 조회 값 `d074561fd3c17f1fb250caf0572ebcd54838ea0c`. 새 파일은 `Assets/Shibuya/Editor/BlackFlashV9Timing`과 관련 문서·QA에 있다. V9 원본, 사용자 `.slnx`, 시부야 씬, 잠금 문서, 레퍼런스를 포함한 27개 경로는 GPU 실행 전 보호 스냅샷과 마지막 SHA-256이 같았다. 실제 전투 REV1을 사용하며 기존 시간·피해·확률·Zone과 Gojo/VFXLab을 보존했다. staged 0, commit·push·프로젝트 복제 없음. [보존 대조](../unity/Logs/ShibuyaPass4HV9TimingQA/20261203/protected-check.json)

로컬 QA는 `unity/Logs/ShibuyaPass4HV9TimingQA/20261203/` 아래 약 520MB다. 초기 GPU 시안 약 1.9MB와 채집 실행 두 건 약 3.6MB, 기존 회귀 출력 약 379MB를 포함한다. 이 작업에서 만든 검수 자료는 보존했다.
