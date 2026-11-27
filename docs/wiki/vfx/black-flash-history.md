# 흑섬 연구 이력

2026-11-27 KST · HISTORICAL · QA 후보의 계보와 교훈. 아래 QA 원본은 [로컬 전용](../log.md#체크포인트에서-제외한-로컬-원본)이다. 현재 승인과 연출의 경계는 [흑섬 현황](black-flash.md)에 둔다.

| 후보 | 의미 |
| --- | --- |
| BASE | G + P-CT 풍압만 합친 비교군. L7 없음 |
| OLD L7 | 이전 Additional Spatial Rupture의 B3. G의 55ms 형상에서 일부 획을 채취해 추가 세트화 |
| NEW-B | 별도 제작한 3D 파열 획과 재구성·분리·재점화 시간표 |
| NEW-B-DEPTH | NEW-B와 시간표를 공유하고 타격 좌표계에 깊이·깊이 이동을 추가 |
| CURRENT-DEPTH | Cohesion QA에서 보존된 NEW-B-DEPTH를 부르는 이름 |
| CONNECT | CURRENT-DEPTH의 장획 중간 연결을 보정. 새 중심 파열 없이 원본 점화·종료 시점 유지 |
| CORE | CURRENT-DEPTH 장획과 절단·깊이를 유지하며 짧은 중심 파열 추가 |
| CORE-CONNECT | CONNECT 장획 + CORE 중심 파열. 기존 장획 점화·종료 유지 |
| CORE-CONNECT-DYNAMIC | CORE-CONNECT에 점화 시차, 연결 장획의 방출, 독립 획 이동을 추가 |

[추가 파열과 B3](../../SHIBUYA_BLACK_FLASH_L7_ADDITIONAL_RUPTURE_REVIEW.md) · [Crackling Rework](../../SHIBUYA_BLACK_FLASH_L7_CRACKLING_REWORK_REVIEW.md) · [Cohesion 후보 표와 검증](../../SHIBUYA_BLACK_FLASH_L7_COHESION_CORE_REVIEW.md)

## 실패와 교훈

- 수량·배치 증가와 같은 형상의 반복만으로는 원하는 역동성과 깊이가 부족했다. 고정 뿌리와 작은 이동·형태 변화는 1배속에서 읽기 어려웠다. 서로 다른 획의 크기, 유지, 큰 윤곽 교체와 독립 재점화를 확인한다. 영상 속 원본 기술과 실제 XYZ는 미확인이다. [원속도·프레임 분석](../../SHIBUYA_BLACK_FLASH_L7_MOTION_FORENSICS.md)
- NEW-B-DEPTH의 한 획은 두 조각의 서로 다른 Z 변형 때문에 절단 전부터 접합점이 어긋났고 이후 절단 이동이 간격을 키웠다. CONNECT는 같은 Z 함수와 연속 경로를 사용한다. 이어져야 하는 획은 연결하고, 별도 점화는 다른 자리·형태·깊이·시각에서 생기게 한다. [중간 끊김 대조 실험](../../SHIBUYA_BLACK_FLASH_L7_COHESION_CORE_REVIEW.md)
- 기하 연결, 소거 마스크, 화면상 겹침, 실제 메시 교차, 깊이 가림, 붉은 접합선은 각각 검사한다. 중심을 검은 형상으로 채우면 과밀해질 수 있어 CORE는 빈 공간과 서로 다른 역할을 남겼다. 1배속과 실제 크기에서 충분한 밀도인지는 미확정이다. [Cohesion & Impact Core](../../SHIBUYA_BLACK_FLASH_L7_COHESION_CORE_REVIEW.md)
- Cohesion 보고서의 `run-002`는 단일 targeted 19 PASS / 0 FAIL / 0 SKIP로 기록됐다. 해당 로컬 QA의 기술 검증 범위다. 이 Wiki 작업에서 Unity 검사를 재실행하지 않았다. [검증 보고서](../../SHIBUYA_BLACK_FLASH_L7_COHESION_CORE_REVIEW.md)
