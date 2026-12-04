# JJK_game Wiki

시부야 공통 전투 MVP의 문서 지도. 흑섬 VFX 외형 연구는 2026-12-04 종료했다(실전 통합 전).

## 세션 복원

- 일반 ChatGPT는 [Bootstrap](../NEW_CHAT_BOOTSTRAP.md)으로 목표·개발 흐름·협업·현재 작업을 읽은 뒤 이 지도를 이용한다.
- 같은 PC의 Codex·Claude Code는 로컬 Git과 [AGENTS](../../AGENTS.md)를 확인하고 [현재 상태](../active/CURRENT_TASK.md#현재-상태)로 이동한다. 승인·체크포인트는 관련 구간이 필요할 때 연다. [잠금 기록](../locked/USER_VERIFIED_SETTINGS.md) · [체크포인트와 이전 인수인계](../CURRENT_HANDOFF.md)

## 주제

| 페이지 | 역할 |
| --- | --- |
| [프로젝트 방향](project-overview.md) · [공통 전투](combat-overview.md) | 현재 MVP, 장기 목표, 참고 대상, 데이터와 전투 이벤트의 소유권 |
| [개발 로드맵](development-roadmap.md) | 장기 계획 12개 주제의 승인·남음·보류·미확정과 원본 ID |
| [흑섬 현황](vfx/black-flash.md) · [흑섬 연구 이력](vfx/black-flash-history.md) · [비주얼 방향](vfx/visual-direction.md) | REV1, 보호된 R&D, 실패와 후보 계보, 표현 의도 |
| [전투 VFX 제작 절차](vfx/craft-workflow.md) | 공용 Skill의 Motion Spec, 기술 선택, GPU 비교 |
| [결정 인덱스](decisions/index.md) · [외부 VFX 기술](research/external-vfx-technology.md) | 승인 범위의 원본과 NovaShader 등 외부 연구의 도입 상태 |
| [협업](workflows/collaboration.md) · [세션 연속성](workflows/session-continuity.md) | 역할, Resume, Handoff, Ingest, Lint, Context Pack과 호출 예시 |
| [지식 규칙](schema.md) · [변경 이력](log.md) | 상태·출처·갱신 기준과 주요 변경 |

흑섬 승인 자산의 Git 저장 범위와 복원 조건은 [흑섬 최종 체크포인트](../handoffs/JJK_BLACK_FLASH_FINAL_CHECKPOINT.md)에 있다.

각 주제에서 필요한 원본 구간만 확인한다. 로컬 미커밋 자료와 `unity/Logs/`, `_local_refs/`는 사용자가 필요한 부분을 [Context Pack](workflows/session-continuity.md#읽기-전용-context-pack)으로 제공할 수 있다. [새 세션 평가 절차](evaluation/questions.md)는 시험할 때 사용한다.

일부 흑섬 설계·QA 원본 링크는 로컬 전용이다. 원격에서 근거가 더 필요하면 [이전 체크포인트의 로컬 원본 목록](log.md#체크포인트에서-제외한-로컬-원본) 또는 [Knowledge System V2 체크포인트 제안](../handoffs/JJK_KNOWLEDGE_SYSTEM_V2_CHECKPOINT.md)의 해당 경로를 요청한다.
