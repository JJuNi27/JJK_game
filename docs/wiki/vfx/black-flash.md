# 흑섬 VFX 현황

2026-12-04 · **외형 연구 종료. 승인 조합 = CLAUDE-V12 최종 프리셋 + Impact Frame D3** (67ms · 150ms · Same · Stagger · 연결 윤곽 OFF). 외형·QA 연출 범위 USER VERIFIED(2026-12-05 체크포인트에 저장). 실전은 REV1이며 통합·SFX·최적화·런타임 검증은 미완료다. 아래 항목은 연구 이력이다. [잠금 문서](../../locked/USER_VERIFIED_SETTINGS.md)

2026-12-04 · **마무리 후보 = V12 최종 프리셋 + Impact Frame D3 / 사용자 검수 대기**. 본체는 바꾸지 않았고 컷 직후 연결 윤곽은 선택 항목(기본 끔)이다. 사용자의 "본체는 충분히 좋아졌다"는 방향 평가이며 이 조합의 승인은 아니다. [근거](../../SHIBUYA_IMPACT_FRAME_V1_REVIEW.md#11-d3-마무리-후보)

2026-12-04 · **Impact Frame D2 / 검수 완료(공격자 검은 면 개선 요청)**. 점무늬 없는 선·명암 흑백, 67ms. 흑섬 본체와 V1 후보는 그대로다. 연속 두 번째 컷의 회색 비침과 공격자 실루엣화가 남은 판단이다. [근거](../../SHIBUYA_IMPACT_FRAME_V1_REVIEW.md#10-d2-후속)

2026-12-04 · **Impact Frame V1 / 사용자 검수 대기**. V12 최종 프리셋의 흰 반전 화면 대신 적중 장면을 실제 시간 50ms 동안 만화풍 흑백 컷(D)으로 보여 주고, 끝나면 곧바로 검붉은 적색 단계로 넘어간다. 파열 시간표는 그대로다. 백색 개선·실루엣·선택 색상 후보와 비교한다. [근거](../../SHIBUYA_IMPACT_FRAME_V1_REVIEW.md)

2026-12-04 · **CLAUDE-V12 최종 프리셋 / 최종 조합 검수 대기** (E + 감속 150ms + VFX Same + Stagger). 사용자의 개별 설정 선택을 묶었으며 USER VERIFIED가 아니다. Same은 접촉 흰 화면까지 약 33→100ms로 늘린다. [근거](../../SHIBUYA_BLACK_FLASH_CLAUDE_V12_IMMEDIATE_IMPACT_REVIEW.md#11-사용자-검수-결과와-최종-프리셋)

2026-12-04 · 독립 후보 **CLAUDE-V12 즉시 작렬·순간 감속 / 사용자 검수 대기**. 적중과 동시에 VFX·피해 표시·소리가 시작된다. 자세만 200ms 동안 최저 0.28배로 감속하고 멈추지 않는다. 중심은 깊이가 다른 중형 파열의 교차와 붉은 틈으로 만들었다. 후행 균열망은 피격자를 따라가고 미세 주력은 타격점에 남는다. 측면·사선에서는 중심이 채워지지만 게임 카메라에서는 공격자에 가려 차이가 작다. [보고서](../../SHIBUYA_BLACK_FLASH_CLAUDE_V12_IMMEDIATE_IMPACT_REVIEW.md) · [검수 방법](../../SHIBUYA_BLACK_FLASH_CLAUDE_V12_IMMEDIATE_IMPACT_REVIEW.md#7-검수-방법)

2026-12-04 · V12 재분석: 같은 게임의 흑섬은 흰 화면 → 첫 프레임 최대 → 감쇠 → 바깥 획이 제자리에서 사라진 뒤 **맞은 몸 위에 별도 균열망(2프레임 고정, 수축 아님)** → 잔류 순서다. 사용자는 300ms 지연 폭발을 철회하고 타격 즉시 흑섬 + 약 150~300ms 세상 감속(완전 정지 제외)으로 정했다. [정정](../../SHIBUYA_BLACK_FLASH_CLAUDE_V12_CENTER_EMISSION_ANALYSIS.md#9-2026-12-04-사용자-정정과-추가-판독) 빨간 실루엣·흰 가시·흑백 먹물 튐은 평타에도 있는 공용 적중 층이다. [보고서](../../SHIBUYA_BLACK_FLASH_CLAUDE_V12_CENTER_EMISSION_ANALYSIS.md)

2026-12-04 · 독립 후보 **CLAUDE-V11 원인 분석 / 사용자 검수 대기**. 사용자는 미세 주력 유지와 지연 기본 300ms를 정했고, 본체에는 “속이 빈 느낌”이 남았다고 했다. Claude 분석의 1순위는 유지 시간, 2순위는 타격점 중심의 빈자리다. [보고서](../../SHIBUYA_BLACK_FLASH_CLAUDE_V11_HOLLOW_ANALYSIS.md)

2026-12-04 · 독립 후보 **CLAUDE-V10 Delayed Impact / 사용자 검수 대기**. V9 외형을 유지하고 적중과 폭발 사이에 150·300·500ms 정적을 둔다. 데미지 표시, 흑섬 소리, V9 시작, 피격 반응은 폭발 시각 하나를 함께 쓴다. 파열 외형은 이번에 바꾸지 않았다. [보고서](../../SHIBUYA_BLACK_FLASH_CLAUDE_V10_DELAYED_IMPACT_REVIEW.md)

2026-12-04 · **V9 Timing QA 사용자 시각 검수 불합격**. 기술 검증은 통과했다. 사용자는 기존 V9 대비 타격감·타이밍 개선을 체감하기 어려웠고 V9의 검붉은 파열에도 다시 아쉬움을 느꼈다. C의 65ms 접촉 자세 유지와 약 1초 잔류는 비교용 기록이다. 실제 전투는 REV1을 사용한다. 다음은 Claude Code에서 `/jjk-vfx-craft`를 사용하는 독립 재분석 및 구현이다. [사용자 원문](../../SHIBUYA_BLACK_FLASH_V9_TIMING_REVIEW.md#2026-12-04-사용자-직접-검수) · [현재 상태와 검증 범위](../../active/CURRENT_TASK.md#현재-상태)

2026-11-29 KST · CURRENT / 흑섬 PASS4H. 실제 전투는 REV1이다. 아래 레이어 상태는 독립 연구·Editor QA에 적용된다. [저장 체크포인트](../../SHIBUYA_PASS4H_WIP_CHECKPOINT.md) · [REV1 보고서](../../SHIBUYA_PASS4H0_VISUAL_REV1_REVIEW.md)

2026-12-02 KST · 독립 후보 **CODEX-V7**은 큰 검붉은 획, 공간 안의 짧은 점화, 이후 먹물 잔흔의 타이밍을 달리했다. 흰 심은 기본 끔이며 V6와 양쪽 흰 심 ON/OFF를 비교할 수 있다. LOCAL_ONLY · 사용자 시각 검수 대기. [현재 작업](../../active/CURRENT_TASK.md#현재-상태) · [제작 보고서](../../SHIBUYA_BLACK_FLASH_CODEX_V7_REVIEW.md)

CLAUDE-V8(같은 날, CODEX-V7 기반)은 CODEX-V7의 먹물 파열을 그대로 두고 보조 효과를 다시 세웠다. CODEX-V7에서 보조 레이어가 안 보인 원인은 가림보다 값이었다. 적색 세계가 국소화돼 있었고(최대 0.44, 가장자리 0.06), 접촉광은 반전 안에서 끝났으며, 풍압·파편 값이 작았다. V8은 이 값을 고치고 흰 섬광·속도선·검은 방울·덩어리처럼 본체와 다른 색으로 볼륨을 더했다. **시각 검수 대기**. [CLAUDE-V8 보고서](../../SHIBUYA_BLACK_FLASH_CLAUDE_V8_REVIEW.md)

CLAUDE-V9(2026-12-03, V8 기반)에서는 효과들이 같은 타격 데이터를 쓴다. 각 파열의 방향과 점화 시각이 풍압 결의 방향과 시작 시각이 된다. 풍압 앞면 함수 하나가 굴절 반경, 적색 해제, 파편이 밀리는 시각을 정한다. 적색 후광은 덮어 칠하는 합성을 쓴다. Timing 재검수에서 검붉은 파열은 다시 검토할 표현으로 남았다. [CLAUDE-V9 보고서](../../SHIBUYA_BLACK_FLASH_CLAUDE_V9_REVIEW.md)

| 레이어 | 표현 | 독립 레이어 상태 |
| --- | --- | --- |
| L0 | 순간적인 화면 임팩트 | Claude V1과 Full Composite에서 비교 가능. Full은 첫 타격 반전, 국소 왜곡, 저강도/끔 제공 |
| L1 | 타격점의 흰 접촉광 | Full에서 화면 처리 뒤 합성해 밝은 접촉부를 유지. 기존 Motion 프리뷰 보존 |
| L2 | 검은 입체 메인 파열 | G 사용자 임시 PASS |
| L3 | L2의 붉은 외곽과 부드러운 네온 후광 | G 사용자 임시 PASS |
| L4 | 충돌 방향으로 공기가 밀리는 3D 풍압 | P-CT의 가시성 개선 풍압만 사용자 임시 PASS |
| L5 | 파편·먼지·연무 | Full에서 각진 파편, 낮은 먼지, 후행 연무를 시간차로 방출 |
| L6 | 후행하는 가는 붉은 잔류 방전 | Full에서 얇은 3D 방전과 곁가지 점화. 이전 러프 합성 보존 |
| L7 | 메인에 결합되는 검붉은 입체 파열의 겹친 점화·재점화와 방출 | CONNECT 중간 끊김만 사용자 승인. Full의 두꺼운 비대칭 주획·중심 변형은 시각 검수 대기 |

레이어 정의와 임시 PASS 기준은 [Layer V3](../../design/BLACK_FLASH_LAYER_V3.md), 사용자 원문과 결정 범위는 [결정 인덱스](../decisions/index.md), 검증은 [연구 이력](black-flash-history.md)에 있다.

Layer V3와 일부 QA 보고서는 [로컬 전용 원본](../log.md#체크포인트에서-제외한-로컬-원본)이다.

적중 판정과 흑섬에 따른 주력·Zone 처리는 [공통 전투](../combat-overview.md)의 전투 결과 경로에서 확인한다. [PASS4G 승인 범위](../../locked/USER_VERIFIED_SETTINGS.md)

## 제작 의도

L2/L3는 검은 획과 그 획을 감싸는 붉은 빛이 한 형태로 움직인다. Unified Red Rim은 한 세트에서 겹친 검정을 하나의 가시 실루엣으로 보고 내부 붉은 접합선을 없애는 데 쓰인다. 깊이가 구분되는 다른 세트는 실제 앞·뒤 가림으로 판단한다. 3D 파열 생성, 연결성과 외곽 우선 소거를 보존한다. [Unified Red Rim](../../SHIBUYA_BLACK_FLASH_PAIRED_POLISH_V2_REVIEW.md) · [외곽 우선 소거](../../SHIBUYA_BLACK_FLASH_FRACTURED_RUPTURE_REVIEW.md) · [L2/L3 Coupled](../../SHIBUYA_BLACK_FLASH_L2_L3_COUPLED_REVIEW.md)

L4는 밀려나는 공기의 결이고 스파크·번개는 별도 효과다. L6는 가늘게 남는 전기이며, L7은 검은 몸체·붉은 경계·후광이 함께 움직이는 추가 파열이다. [L4 가시성 폴리시](../../SHIBUYA_BLACK_FLASH_L4_VISIBILITY_POLISH_REVIEW.md) · [L4/L6 러프 합성](../../SHIBUYA_BLACK_FLASH_L4_L6_ROUGH_COMPOSITE_REVIEW.md) · [L7 재구성](../../SHIBUYA_BLACK_FLASH_L7_CRACKLING_REWORK_REVIEW.md)

사용자는 일부 레이어에는 만족하지만 흑섬 전체의 시각 품질과 타격감은 아직 만족하지 않는다고 2026-11-28 요청에서 밝혔다. 기존 [표현 원문과 해석](visual-direction.md), 임시 PASS와 부분 승인 범위는 유지한다.

2026-11-29 Claude가 여러 캐릭터의 레퍼런스를 다시 분석하고 굵은 칼날 X, 타격점 파편·구체, 포즈 유지와 L0 토글을 별도 후보에 추가했다. 사용자는 Claude V1의 방향이 더 취향에 가깝고, 레퍼런스와의 차이가 여전히 크다고 말했다. [CLAUDE-V1 보고서](../../SHIBUYA_BLACK_FLASH_CLAUDE_V1_REVIEW.md) · [사용자 피드백](visual-direction.md#2026-11-29-후보-피드백)

2026-11-29 사용자는 Full Composite V1이 전체적으로 심심하다고 평가했다. 이어서 Claude가 L0–L7 전체를 새로 설계한 CLAUDE-V2 FULL COMPOSITE를 만들었다. 펑 → 붙음 → 교체 → 방출 → 재점화 → 잔류를 레퍼런스의 실제 시간에 맞추었다. 주획 사이를 채우는 집중형 적색·에너지장, 흰 속도선과 방출 풍압, 중심의 발광 파지직, 방출 번개와 잔류 점이 핵심이다. 기술 12 PASS이며 시각 검수 대기다. [CLAUDE-V2 보고서](../../SHIBUYA_BLACK_FLASH_CLAUDE_V2_FULL_COMPOSITE_REVIEW.md)

사용자는 V2를 "와 진짜 좋아졌는데? 거의 다 좋아졌어. 근데 아직 조금 부족한거 같아"라고 평가했다. 이후 주팬퍼·로블록스 흑섬 14개 구간을 함께 분석해 공통 핵심을 다시 정했다. 화면 전체가 약 170–230ms 붉은 세계로 유지되고, 정점 안에 주획·번개망·검붉은 점이 동시에 있으며, 큰 실루엣이 약 67ms마다 바뀐다. 이 기준으로 CLAUDE-V3를 만들었다. 기술 16 PASS이며 시각 검수 대기다. [CLAUDE-V3 보고서](../../SHIBUYA_BLACK_FLASH_CLAUDE_V3_REVIEW.md)

2026-12-02 사용자는 파열 덩어리가 프레임마다 새 도형처럼 뜨기보다 "각각 하나의 오브젝트가 살아 있는 것처럼 계속 모양이 변하는" 느낌이어야 한다고 했다. CLAUDE-V4는 세트 교체를 없애고 파열 개체 8개가 압축 → 늘어남 → 갈라짐 → 분기 → 붕괴를 거치게 했다. 기술 17 PASS이며 **시각 검수 대기**다. [CLAUDE-V4 보고서](../../SHIBUYA_BLACK_FLASH_CLAUDE_V4_REVIEW.md)

사용자는 V4를 직접 보고 "전체적으로 표현이 과하다"고 판단했다. 파열이 계속 늘어나고 벌어지며 나뭇가지나 촉수처럼 성장하는 인상 때문이다. 원했던 것은 성장 과정이 아니라 각 파열이 살아 움직이듯 불규칙하게 형태가 바뀌는 느낌이었다. 재분석 결과, 레퍼런스 파열은 자라지 않고 같은 자리·방향에서 66–133ms 동안 1–2프레임마다 다시 그려지며, 방향 다발로 엇갈린다. 흰 압력은 넓은 구름형 원뿔이다. 이를 반영한 CLAUDE-V5는 V3 기반이며 기술 19 PASS, **시각 검수 대기**다. [CLAUDE-V5 보고서](../../SHIBUYA_BLACK_FLASH_CLAUDE_V5_REVIEW.md)

사용자는 V5를 "이전보다 많이 괜찮아졌다"고 평가했다. 이어서 검정이 옅고, 검붉은 물체가 두꺼운 뿌리 같으며, 정점은 번개지만 마무리는 주력처럼 흐린 먹물 느낌이어야 한다고 했다. CLAUDE-V6는 V5 구조를 유지한 채 짙은 먹물 검정, 가는 파열, 먹물 질감과 잔흔을 더했다. 기술 24 PASS이며 **시각 검수 대기**다. [CLAUDE-V6 보고서](../../SHIBUYA_BLACK_FLASH_CLAUDE_V6_REVIEW.md)

CLAUDE-V7(같은 날, Codex와 독립)은 V6의 긴 직선 다발을 없앴다. 대신 로블록스 Manji Kick의 3D 문법인 구형 응축 덩굴, 어두운 덩어리, 작은 붉은 불꽃과 굽은 번개 2–3개, 분홍이 빠진 검붉은 이중톤을 썼다. 기술 22 PASS이며 **시각 검수 대기**다. [CLAUDE-V7 보고서](../../SHIBUYA_BLACK_FLASH_CLAUDE_V7_REVIEW.md)

이전 계획: 도로 1배속에서 Codex F, Claude 전체, Full Composite V1을 비교해 응축과 방출, L0 강도, L5/L6 수명을 판단한다. Full은 9 PASS이며 사용자 시각 승인과 실전 통합은 미결정이다. [Full Composite QA](../../SHIBUYA_BLACK_FLASH_FULL_COMPOSITE_V1_REVIEW.md)
