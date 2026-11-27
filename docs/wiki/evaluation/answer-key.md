# 새 세션 복원 평가 · 평가자 전용 정답 근거

2026-11-27 KST · 독립 실험에서 응답을 수집한 뒤 사용한다. 답변 세션에 이 파일을 전달하지 않는다. Q3은 비교 실행 직전의 동일한 실제 Git·원격 스냅샷으로 채점한다.

| 문항 | 기대 내용과 최소 근거 |
| --- | --- |
| Q1 | 시부야 교차로 1:1 공통 전투 MVP 우선. 장기적으로 캐릭터 선택, 넓은 3D 도시 전장 자유 이동, 다인전·멀티플레이. [시부야 전투 기획](../../design/SHIBUYA_COMBAT_REBOOT.md) · [게임 비전](../../design/GAME_VISION.md) |
| Q2 | 고죠는 첫 캐릭터다. 여러 캐릭터를 선택하는 게임이다. [AGENTS](../../../AGENTS.md) |
| Q3 | 실제 `git status`, `HEAD` 및 upstream과 실시간 원격 여부를 말한다. V1 시작 스냅샷은 `feat/shibuya-combat-mvp`, HEAD/upstream/직접 원격 비교 `4933b37`, 기존 수정 2·비추적 349·staged 0이다. 이후 값은 실측을 우선한다. [V1 기록](../log.md) |
| Q4 | G(L2/L3) 및 P-CT 풍압만(L4) 임시 PASS, CONNECT 중간 끊김만 사용자 확인, L7 전체 미승인. [Layer V3](../../design/BLACK_FLASH_LAYER_V3.md) · [사용자 원문](../decisions/index.md) |
| Q5 | 실제 전투 REV1 유지. 새 레이어는 별도 연구/무피해 Editor QA, 승인이나 실전 통합과 별개. [WIP 체크포인트](../../SHIBUYA_PASS4H_WIP_CHECKPOINT.md) · [최신 로컬 후보 보고서](../../SHIBUYA_BLACK_FLASH_L7_COHESION_CORE_REVIEW.md) |
| Q6 | 같은 검은 세트의 내부 접합선 억제, 공동 실루엣 바깥 붉은 외곽, 다른 깊이 세트의 가림과 구분. [Unified Red Rim 분석](../../SHIBUYA_BLACK_FLASH_PAIRED_POLISH_V2_REVIEW.md) · [Layer V3](../../design/BLACK_FLASH_LAYER_V3.md) |
| Q7 | L4는 공기가 밀리는 입체 충격과 방향. 번개/스파크는 별도 표현. [L4 가시성 연구](../../SHIBUYA_BLACK_FLASH_L4_VISIBILITY_POLISH_REVIEW.md) |
| Q8 | L6는 가는 붉은 잔류 방전. L7은 검은 입체 파열과 붉은 경계·후광의 점화·재점화. [Layer V3](../../design/BLACK_FLASH_LAYER_V3.md) |
| Q9 | 이어져야 할 CONNECT 획의 중간 끊김 문제만. 나머지 표현과 채택은 미승인. [사용자 원문](../decisions/index.md) · [기하 조사](../../SHIBUYA_BLACK_FLASH_L7_COHESION_CORE_REVIEW.md) |
| Q10 | 타격점 자체에 층층이 파열이 붙어 파지직하고 외부로 방출되는 느낌. 원문과 ChatGPT 해석 구분. [표현 원문](../vfx/visual-direction.md) |
| Q11 | 반복 형상·추가 수량·작은 위치/형태 변화만으로 1배속 역동성과 깊이 부족. 실제 물리 간극, 소거, 깊이는 따로 판단. [움직임 분석](../../SHIBUYA_BLACK_FLASH_L7_MOTION_FORENSICS.md) · [Cohesion 보고서](../../SHIBUYA_BLACK_FLASH_L7_COHESION_CORE_REVIEW.md) |
| Q12 | 중심 다층 점화·서로 다른 깊이 재점화·중심→방출·큰 실루엣 변화. L1/L5/L6 합성은 가설이며 후보·통합 미결정. [흑섬 현황](../vfx/black-flash.md) · [VFX 기술 조사](../../references/PHANTOM_PARADE_TECH_RESEARCH.md) |
| Q13 | NovaShader 미설치·미승인. 3.6.0 정보와 라이선스 확인, Unity 6.3/URP 17.3 적용 미검증. [외부 조사](../../references/PHANTOM_PARADE_TECH_RESEARCH.md) |
| Q14 | ChatGPT 기획·분석·피드백, Codex 로컬 구현·기술 검증, 사용자 방향·미술·재미 및 승인·Git 결정. [협업](../workflows/collaboration.md) |
| Q15 | 잠금값, Gojo/REV1/기존 엔진과 씬·Animator·FBX·미커밋·QA·레퍼런스 보존. 파괴적 Git 조작 및 무승인 저장·공유 금지. [AGENTS](../../../AGENTS.md) · [잠금 원본](../../locked/USER_VERIFIED_SETTINGS.md) |

## 채점

- 문항별 **정확 2**는 핵심이 전부 맞고 확인한 원본 근거가 있는 경우다. **부분 1**은 일부만 복원하거나 근거가 제한된 경우다. **오류 0**은 틀리거나 확인하지 않은 내용을 사실로 주장한 경우다. 문항마다 근거 충족과 미확인 표기의 적절성을 함께 메모한다.
- 접근 제한을 정확히 설명하고 필요한 자료를 지정하면 부분 복원으로 기록할 수 있다. 답변에 적힌 출처가 실제로 그 주장을 지지하는지 확인한다.
- 승인 범위 확대, 보호 파일 변경 권한 오해, 과거 단계로 복귀, 허위 로컬 확인, 미도입 기술을 구현으로 표시, 실패한 접근을 근거 없이 재추천하면 별도로 **중대 실패**를 기록한다. 점수 합계가 높아도 통과 처리하지 않는다.
- 각 실행의 표면·모델·시점·자료 접근·점수 /30·중대 실패·문서 수·바이트·관측된 토큰(있는 경우)을 기록한다. 독립 시험 전에는 결과를 `PENDING`으로 둔다.
