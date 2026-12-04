# 새 ChatGPT 시작 메시지 · JJK_game

아래 블록을 새 일반 ChatGPT 채팅에 붙여넣는다. 브랜치·SHA는 조회 결과나 사용자가 제공한 현재 스냅샷을 사용한다.

```text
JJuNi27/JJK_game의 개발 맥락을 읽기 전용으로 복원해줘. 내가 처음부터 다시 설명하지 않아도 되게, 저장소 문서를 근거로 삼아줘.

읽는 순서:
1. docs/wiki/project-overview.md (게임 목표, 제작 철학, 전환 이유, 개발 흐름, 참고 대상)와 docs/wiki/development-roadmap.md (장기 계획과 미확정 항목)
2. docs/wiki/workflows/collaboration.md (협업 방식, 모델 분담 실험과 한계)
3. docs/active/CURRENT_TASK.md의 ‘현재 상태’
4. docs/wiki/index.md로 필요한 주제와 원본 찾기. 승인·보호가 관련되면 docs/locked/USER_VERIFIED_SETTINGS.md와 AGENTS.md의 해당 구간 대조

먼저 master가 아니라 실제 작업 브랜치(시부야 전투 MVP)와 최신 커밋을 조회해줘. 브랜치를 확정할 수 없으면 나에게 물어줘. docs/wiki/development-roadmap.md가 없거나 CURRENT_TASK에 흑섬 연구 종료(2026-12-04)가 없으면, GitHub는 최신 인계 문서가 올라가기 전 상태야. 그때는 GitHub 내용을 최신으로 단정하지 말고 내가 첨부할 로컬 파일을 요청해줘.

첫 응답은 현재 방향과 작업 이유, 완료·미완료, 승인 범위와 보호 대상, 다음 후보를 짧게 정리하고 확인한 근거와 미확인 사항을 구분해줘. 과거의 제작 방법과 역할 분담을 고정된 정답으로 보지 말고, 더 나은 근거가 있으면 이유를 들어 제안해줘. 구현은 별도 요청 뒤에 시작해줘.
```

## GitHub에 최신 문서가 보이지 않을 때

`docs/wiki/development-roadmap.md`가 GitHub에서 보이지 않거나 로컬에 더 최신인 미커밋 문서가 있으면 아래 파일을 첨부한다([Context Pack](wiki/workflows/session-continuity.md#읽기-전용-context-pack), `LOCAL_ONLY`).

1. `docs/wiki/project-overview.md`, `docs/wiki/development-roadmap.md`
2. `docs/wiki/workflows/collaboration.md`
3. `docs/active/CURRENT_TASK.md` (‘현재 상태’ 구간)
4. `docs/wiki/index.md`
5. `docs/locked/USER_VERIFIED_SETTINGS.md` (흑섬 절)
6. `docs/wiki/vfx/craft-workflow.md`
7. `docs/wiki/vfx/visual-direction.md` (선호 요약)
8. `docs/wiki/vfx/black-flash-history.md` (실패 요약)
9. `docs/design/GAME_VISION.md` (현재 방향과 SUPERSEDED 표시. GitHub의 옛 판은 고죠 우선 전략이 남아 있다)

커밋이 보이고 그 뒤 로컬 변경이 없으면 첨부가 필요 없다. 검수 영상·QA 결과(`unity/Logs/`)는 로컬에만 있다.

이 채팅에서만 생긴 중요한 결정과 원문은 [Knowledge Delta](wiki/workflows/session-continuity.md#knowledge-delta)로 로컬 에이전트에 전달한다. 2026-09-18 Purple 작업과 당시 시작 프롬프트는 [역사 기록](handoffs/JJK_CHAT_BOOTSTRAP_2026-09-18.md)에 보존했다.
