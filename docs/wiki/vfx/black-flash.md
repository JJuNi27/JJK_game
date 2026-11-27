# 흑섬 VFX 현황

2026-11-27 KST · CURRENT / 흑섬 PASS4H. 실제 전투는 REV1이다. L2/L3/L4/L7의 아래 상태는 독립 연구·Editor QA에 적용된다. [저장 체크포인트](../../SHIBUYA_PASS4H_WIP_CHECKPOINT.md) · [REV1 보고서](../../SHIBUYA_PASS4H0_VISUAL_REV1_REVIEW.md)

| 레이어 | 표현 | 독립 레이어 상태 |
| --- | --- | --- |
| L0 | 순간적인 화면 임팩트 | V3 새 구현 없음 |
| L1 | 타격점의 흰 접촉광 | V3 새 구현 없음 |
| L2 | 검은 입체 메인 파열 | G 사용자 임시 PASS |
| L3 | L2의 붉은 외곽과 부드러운 네온 후광 | G 사용자 임시 PASS |
| L4 | 충돌 방향으로 공기가 밀리는 3D 풍압 | P-CT의 가시성 개선 풍압만 사용자 임시 PASS |
| L5 | 파편·먼지·연무 | V3 새 구현 없음 |
| L6 | 후행하는 가는 붉은 잔류 방전 | V3 새 구현 없음. 이전 L4/L6 러프 합성 연구는 별도 보존 |
| L7 | 메인에 결합되는 검붉은 입체 파열의 겹친 점화·재점화와 방출 | CONNECT 중간 끊김만 사용자 승인. L7 전체 미승인, 후보는 로컬 QA |

레이어 정의와 임시 PASS 기준은 [Layer V3](../../design/BLACK_FLASH_LAYER_V3.md), 사용자 원문과 결정 범위는 [결정 인덱스](../decisions/index.md), 검증은 [연구 이력](black-flash-history.md)에 있다.

Layer V3와 일부 QA 보고서는 [로컬 전용 원본](../log.md#체크포인트에서-제외한-로컬-원본)이다.

적중 판정과 흑섬에 따른 주력·Zone 처리는 [공통 전투](../combat-overview.md)의 전투 결과 경로에서 확인한다. [PASS4G 승인 범위](../../locked/USER_VERIFIED_SETTINGS.md)

## 제작 의도

L2/L3는 검은 획과 그 획을 감싸는 붉은 빛이 한 형태로 움직인다. Unified Red Rim은 한 세트에서 겹친 검정을 하나의 가시 실루엣으로 보고 내부 붉은 접합선을 없애는 데 쓰인다. 깊이가 구분되는 다른 세트는 실제 앞·뒤 가림으로 판단한다. 3D 파열 생성, 연결성과 외곽 우선 소거를 보존한다. [Unified Red Rim](../../SHIBUYA_BLACK_FLASH_PAIRED_POLISH_V2_REVIEW.md) · [외곽 우선 소거](../../SHIBUYA_BLACK_FLASH_FRACTURED_RUPTURE_REVIEW.md) · [L2/L3 Coupled](../../SHIBUYA_BLACK_FLASH_L2_L3_COUPLED_REVIEW.md)

L4는 밀려나는 공기의 결이고 스파크·번개는 별도 효과다. L6는 가늘게 남는 전기이며, L7은 검은 몸체·붉은 경계·후광이 함께 움직이는 추가 파열이다. [L4 가시성 폴리시](../../SHIBUYA_BLACK_FLASH_L4_VISIBILITY_POLISH_REVIEW.md) · [L4/L6 러프 합성](../../SHIBUYA_BLACK_FLASH_L4_L6_ROUGH_COMPOSITE_REVIEW.md) · [L7 재구성](../../SHIBUYA_BLACK_FLASH_L7_CRACKLING_REWORK_REVIEW.md)

사용자 표현은 [원문과 해석](visual-direction.md)에 보존한다. 다음 후보는 중심의 다층 점화, 다른 깊이의 독립 재점화, 중심에서의 방출 관계, 원속도에서 읽히는 큰 실루엣 변화다. L1/L5/L6 합성으로 밀도를 보완하는 방향도 검토 가설이다. 후보의 채택과 실제 전투 통합은 미결정이다. [Cohesion & Impact Core](../../SHIBUYA_BLACK_FLASH_L7_COHESION_CORE_REVIEW.md) · [외부 VFX 기술](../research/external-vfx-technology.md)
