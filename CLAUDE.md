@AGENTS.md

<!-- 공통 규칙은 AGENTS.md에만 적는다. 이 파일에는 Claude Code 전용 사항만 둔다. -->

## Claude Code 전용
- 프로젝트 Skill은 `.claude/skills/`에서 `/jjk-vfx-craft`, `/jjk-session-resume`, `/jjk-session-handoff`, `/jjk-wiki-ingest`, `/jjk-wiki-lint`로 호출한다. 절차와 코드 지도(Graphify)는 [세션 연속성](docs/wiki/workflows/session-continuity.md)을 따른다.
- 여러 파일에 걸친 탐색, 긴 로그에서 필요한 줄 추출, 흩어진 QA 근거 확인은 `jjk-explorer` 서브에이전트(Haiku, 읽기 전용)에 맡길 수 있다. 파일 하나 확인이나 짧은 `rg`로 끝나면 직접 한다. 핵심 구현, 레퍼런스 분석, VFX 아트 디렉션, 설계·품질 판단은 메인 모델이 한다. 위임 결과는 중요한 결론이면 원본으로 다시 확인한다.
- Advisor는 기본으로 켜지 않는다. 사용자가 직접 `/advisor`로 켠 경우에만 쓴다. [사용 방법](docs/wiki/workflows/collaboration.md#ai-개발-효율-도구)
