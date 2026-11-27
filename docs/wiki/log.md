# Wiki 변경 이력

## GitHub 체크포인트 범위

Wiki와 Bootstrap, 작업 현황 안내, 네 가지 세션 Skill, 공개 기술 참고 문서를 저장한다. 문서의 과거 Git 상태와 검수 결과는 당시 관측이다.

### 체크포인트에서 제외한 로컬 원본

아래 흑섬 설계·QA 원본은 링크로 식별할 수 있지만 이 체크포인트에는 포함되지 않는다. GitHub에서 내용을 확인할 수 없으면 사용자가 필요한 발췌를 Context Pack으로 제공한다.

- `docs/design/BLACK_FLASH_LAYER_V3.md`
- `docs/SHIBUYA_BLACK_FLASH_L2_L3_COUPLED_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_PAIRED_POLISH_V2_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_FRACTURED_RUPTURE_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_L4_IMPACT_PRESSURE_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_L4_VISIBILITY_POLISH_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_L4_L6_ROUGH_COMPOSITE_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_L7_ADDITIONAL_RUPTURE_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_L7_MOTION_FORENSICS.md`
- `docs/SHIBUYA_BLACK_FLASH_L7_CRACKLING_REWORK_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_L7_COHESION_CORE_REVIEW.md`

## 2026-11-28 · V1 운영 구조 확립

[Bootstrap](../NEW_CHAT_BOOTSTRAP.md)이 프로젝트 목표·개발 흐름·협업·현재 작업을 읽고 [문서 지도](index.md)로 이동하도록 정리했다. [스키마](schema.md)는 핵심 지식·현재 상태·주제 지식·원본의 대표 위치를 정하고, [CURRENT_TASK](../active/CURRENT_TASK.md#현재-상태)는 교체 가능한 한 구간을 사용한다. [CURRENT_HANDOFF](../CURRENT_HANDOFF.md)의 과거 기록은 보존했다. [세션 절차](workflows/session-continuity.md)는 중요한 변경만 반영하고 수동 Graphify 갱신과 ChatGPT 전용 지식 전달 범위를 안내한다.

이번 요청에서 사용자가 전달한 일반 ChatGPT Medium 평가 결과는 맥락 복원 **25/30**, 실전 협업 응용 **95/100**이었다. 전달된 평가에서 핵심 오답과 중대 실패는 발견되지 않았고 사용자 제작 의도와 실패 경험의 활용을 확인했다. 전체 대화·채점 원본을 재검수하거나 토큰을 측정한 결과는 아니다. Instant·Codex 독립 시험은 보류하고 실제 개발에 활용하기로 했다. 이 변경에서는 새 복원 시험을 반복하지 않는다.

## 2026-11-27 · Knowledge System V1

시부야 공통 전투·흑섬 범위에서 [Wiki와 운영 절차](index.md)를 구축했다. 원본은 기존 설계·보고서·승인·외부 조사 경로에 보존했다. 결정 인덱스는 현재 승인 범위를 안내하고, 후보 계보와 실패는 연구 이력에 둔다. 테스트 시작 시 브랜치는 `feat/shibuya-combat-mvp`, 로컬 HEAD와 upstream 및 GitHub 직접 비교는 `4933b37`에서 일치했다. 기존 추적 수정 2개, 비추적 349개, staged 0개였다. 이 값은 당시 스냅샷이다.

| 분류 | 감사 결과 및 근거 |
| --- | --- |
| CURRENT | 시부야 공통 전투와 PASS4H. 실제 전투 REV1 및 승인된 보호값을 유지한다. [현재 인계](../CURRENT_HANDOFF.md) · [현재 작업](../active/CURRENT_TASK.md) · [잠금](../locked/USER_VERIFIED_SETTINGS.md) |
| HISTORICAL | 8월 인수인계의 master와 옛 경로, 11월 2일 인계의 당시 WIP·dirty 값·인계 절차는 당시 기록이다. [8월 인계](../HANDOFF.md) · [11월 2일 인계](../handoffs/JJK_CHAT_HANDOFF_2026-11-02.md) |
| SUPERSEDED | 활성 시작 지침이 9월 고죠 Purple 작업으로 안내했다. 실제 브랜치에서 확인한 뒤 [현재 Bootstrap](../NEW_CHAT_BOOTSTRAP.md)을 브랜치·SHA 조회형으로 변경했다. [9월 원본](../handoffs/JJK_CHAT_BOOTSTRAP_2026-09-18.md)은 바이트 단위로 보존했다. |
| CONFLICT | 이전 시작 지침의 “현재 브랜치”가 실제 Git과 충돌해 활성 경로를 고쳤다. L4 가시성 폴리시와 L7 Cohesion 보고서의 당시 시각 검수 대기는 이후의 제한된 사용자 판단과 함께 읽는다. 각각 제작 당시 기록을 보존하고 최신 근거로 범위를 좁혔다. [L4 보고서](../SHIBUYA_BLACK_FLASH_L4_VISIBILITY_POLISH_REVIEW.md) · [사용자 결정](decisions/index.md) |
| LOCAL_ONLY | Layer V3, L7 QA 보고서와 시제품, 팬텀 퍼레이드 조사 원본은 시작 당시 로컬 미커밋이었다. 당시 로컬 보고서와 GitHub 체크포인트는 범위가 다르다. [Layer V3](../design/BLACK_FLASH_LAYER_V3.md) · [외부 조사](../references/PHANTOM_PARADE_TECH_RESEARCH.md) |
| UNVERIFIED | L7 전체 시각 승인, 차기 후보 채택, NovaShader 프로젝트 호환성, 독립 새 세션 복원 결과는 미확인이다. [흑섬 현황](vfx/black-flash.md) · [외부 기술](research/external-vfx-technology.md) · [평가](evaluation/questions.md) |

**검증** · 읽기 전용 스크립트로 문서 구조·상대 링크·앵커를 확인했다. 제자리 파일을 훼손하지 않고 UTF-8, 잘못된 링크·앵커·Skill 이름, 과거 브랜치 입력을 검사했다. Skill 네 개의 front matter는 Codex 동봉 검사기에서 통과했다. 이 환경의 Codex CLI `0.171.0-alpha.13.2`에서 App Server가 로컬 상태 접근 거부로 종료되어 실제 목록 노출은 미확인이다. [자연어 대체 호출](workflows/session-continuity.md#호출)을 제공한다. 독립 일반 ChatGPT·Codex 세션 평가는 대기 상태다.

**기본 읽기 비교** · 9월 Bootstrap의 기본 7개 파일 전체는 UTF-8 기준 137,420바이트다. 새 경로에서 AGENTS·인덱스 전체와 CURRENT_HANDOFF/CURRENT_TASK/잠금의 첫 9/9/18줄을 읽는 기본 예시는 5개 파일 14,811바이트다. 줄바꿈을 LF로 정규화했다. Bootstrap 자체는 4,336→1,534바이트다. 질문별 Wiki와 원본 발췌, Git 조회 출력은 별도로 늘어날 수 있다. 실제 세션 토큰과 비용은 측정하지 않았다.
