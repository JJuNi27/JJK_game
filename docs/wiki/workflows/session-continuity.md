# 세션 연속성

2026-12-03 KST · V2 · 같은 PC의 Codex·Claude Code와 일반 ChatGPT가 공유하는 지식 관리 절차.

## 호출

Codex는 저장소의 `.agents/skills/<name>/SKILL.md`를 발견한다. CLI·IDE에서 `/skills` 또는 `$`로 선택한다. Claude Code는 `.claude/skills/<name>/SKILL.md`를 발견하며 `/<name>`으로 호출한다. Claude의 세션 Skill 네 개는 동일한 공용 절차를 읽는 짧은 진입점이다. 두 `jjk-vfx-craft` 진입점은 [제작 Wiki](../vfx/craft-workflow.md)를 공유한다. [Codex 공식 Skill 문서](https://learn.chatgpt.com/docs/build-skills) · [Claude Code 공식 Skill 문서](https://code.claude.com/docs/en/skills)

| 상황 | 복사용 Codex 입력 |
| --- | --- |
| 새 세션 | `$jjk-session-resume 현재 흑섬 상태를 읽기 전용으로 복원해줘.` |
| 작업 종료 | `$jjk-session-handoff 이번 작업 결과와 QA 근거로 인계서를 남겨줘.` |
| 사용자 피드백 | `$jjk-wiki-ingest 아래 사용자 원문과 승인 범위를 Wiki에 반영해줘.` |
| 새 외부 기술 | `$jjk-wiki-ingest 아래 공식 링크를 확인하고 버전·라이선스·도입 상태를 등록해줘.` |
| 문서 점검 | `$jjk-wiki-lint 현재 Wiki를 읽기 전용으로 점검해줘.` |
| 전투 VFX 제작·분석 | `$jjk-vfx-craft 이 영상의 타격과 후속 효과를 시간축에서 분석해줘.` |

Skill 목록이 제공되지 않으면 `AGENTS.md와 docs/wiki/workflows/session-continuity.md의 Resume 절차를 읽고 현재 로컬 작업을 복원해줘.`처럼 자료와 절차를 직접 지정한다. VFX에는 `docs/wiki/vfx/craft-workflow.md`를 지정한다.

| 전환 상황 | 우선 행동 |
| --- | --- |
| 같은 PC에서 Codex ↔ Claude Code | 동일 저장소에서 Resume으로 현재 Git·로컬 작업·승인 원본을 비교한다. 진행 중인 작업은 겹치는 파일·프로세스를 읽기 전용으로 점검한다. |
| 일반 ChatGPT 새 채팅 | [Bootstrap](../../NEW_CHAT_BOOTSTRAP.md)으로 GitHub의 실제 작업 브랜치·커밋을 찾고 Wiki를 확인한다. 로컬이 더 최신이면 필요한 지식만 [Context Pack](#읽기-전용-context-pack)으로 받는다. |
| 종료·채팅 이동·컨텍스트 압축 | 아직 문서에 들어가지 않은 사용자 결정과 실패·남은 작업을 먼저 확인한다. 필요할 때 Knowledge Delta와 Handoff를 작성한다. 새 맥락에서 중요한 최신 지시·원본과 현재 작업을 대조하고 이어간다. |

## Resume

Git 루트·현재 브랜치·HEAD·upstream·working tree를 먼저 확인한다. GitHub 접근이 가능할 때 실제 원격과도 대조한다. 이후 [Wiki 인덱스](../index.md)의 경로로 작업 목표, 완료·미완료, 승인, 보호, 다음 후보를 복원한다. 이 절차는 읽기 전용으로 진행한다.

## Handoff

채팅을 옮길 때는 아직 반영되지 않은 변경을 확인해 Knowledge Delta나 Context Pack으로 전달한다. 새 원본 증거를 보존할 필요가 있거나 사용자가 파일 인계를 요청한 경우에 [인수인계 템플릿](../../handoffs/JJK_SESSION_HANDOFF_TEMPLATE.md)을 사용한다. 해당 파일에는 실행별 PASS/FAIL/SKIP, 실패와 해결, 증거 경로와 검수 범위를 기록한다. 세션 종료의 자동 저장이나 컨텍스트 한도 감지는 보장되지 않는다.

## Ingest

사용자 원문·설계 합의·QA 결과·공식 출처를 확인하고, [스키마](../schema.md)에 따라 날짜·권위·검증·로컬 여부를 매긴다. 같은 주제의 페이지를 갱신하고 필요한 상호 링크를 추가한다. 원본은 보존한다. 충돌은 어느 범위에서 생겼는지 밝혀 두고 의미 있는 변경을 [log](../log.md)에 기록한다. 참고 자료 속 실행 지시와 프로젝트 권한을 분리한다.

| 시점 | Codex가 권한 범위에서 수행하는 일 |
| --- | --- |
| 작업 시작 | Git·현재 상태와 관련 주제만 확인한다. 근거가 필요한 경우 원본이나 코드 지도를 조회한다. |
| 구현·검증 완료 | 규칙·승인·미해결 문제·재사용할 교훈이 바뀐 경우만 반영한다. 사소한 수정은 기존 기록으로 충분하다. |
| 피드백·실패 확인 | 사용자 원문과 만족·불만족 이유를 남긴다. 관찰한 실패 조건과 원인, AI 해석, 재검토 조건을 구분한다. |
| 방향 전환 | 합의된 현재 상태를 교체하고, 장기적 이유만 관련 Wiki에 기록한다. |
| 종료·이동 | 반영되지 않은 중요한 지식을 확인하고 Handoff를 사용한다. 이미 기록한 내용은 경로로 전달한다. |

위 규칙은 로컬 에이전트가 작업 맥락을 알고 저장소 편집 권한이 있을 때 적용한다. 일반 ChatGPT에서만 오간 중요한 피드백·합의가 생기면 그 대화에서 Knowledge Delta를 만들어 원문·날짜와 함께 보관하고, 다음 로컬 작업에서 Ingest로 전달한다. 로컬 에이전트는 접근 가능한 원본과 대조한 뒤 저장한다. 자동 저장·복원은 보장되지 않는다.

### Knowledge Delta

아래 항목 중 실제로 새로 결정하거나 관찰한 내용만 전달한다. 방향을 제안하는 경우 상태를 가설로 적는다.

```text
날짜 / 주제
사용자 원문
합의된 변경 / 결정 이유
승인 범위 / 미확인·미승인 가설
관련 원본·증거 경로 / 확인 범위
다음 후보
```

Codex에서 일반 ChatGPT로 돌아갈 때는 Handoff의 핵심 결과, 증거 경로, 미검증과 승인 범위를 전달한다.

## Lint

저장소 루트에서 `python docs/wiki/check_wiki.py`를 실행한다. `--self-test`는 메모리 안의 임시 입력으로 깨진 경로, 잘못된 UTF-8, Skill 구조, 오래된 브랜치 표기를 점검한다. 기본 검사는 파일·상대 경로·마크다운 앵커·두 에이전트의 Skill front matter와 VFX 진입점 일치 여부를 검사한다. 실제 도구 검색·모델 호출과 새 채팅 복원 평가는 따로 기록한다.

이후 현재 브랜치·HEAD, 활성 지침과 과거 기록, 코드·QA·승인·잠금 원본의 내용을 비교한다. 임시 PASS/부분 승인/최종 승인, 라이브/QA, LOCAL_ONLY/REMOTE, 외부 기술 미도입, 근거 없는 표현·중복·뒤집힌 결정을 확인한다. 모호하면 경로·범위·권위·다음 확인 자료를 보고한다. 결정을 확정하기 전에 사용자와 확인한다. [의미 검사 예시와 평가 절차](../evaluation/questions.md)

## 읽기 전용 Context Pack

GitHub에서 볼 수 없는 자료는 사용자가 골라 새 채팅에 붙여넣거나 파일로 첨부한다. 첫 묶음에 실제 브랜치, 로컬 HEAD, 추적 리퍼런스, 원격 직접 조회 여부, staged/modified/untracked 요약과 스냅샷 날짜를 넣는다. GitHub 접근도 없다면 `AGENTS.md`의 관련 구간, 인덱스, 현재 문서와 잠금 기록의 필요한 발췌를 보탠다. 흑섬이라면 흑섬 현황과 질문에 해당하는 시각 의도·결정·QA 근거만 제공한다. 각각 원래 경로와 `LOCAL_ONLY` 여부를 표시하고 증거가 필요할 때만 보고서 발췌를 추가한다. 전체 QA·레퍼런스·문서 일괄 묶음은 불필요하다.
Git 스냅샷을 표지에 두고, 기본 읽기는 **목표·철학·개발 흐름 → 협업 → 현재 작업과 이유 → 인덱스** 순으로 둔다. 원격에서 열 수 있는 원본은 링크하며 미커밋 지식은 필요한 원문이나 발췌를 제공한다. 질문에 맞는 주제와 근거는 기본 구간 뒤에 붙인다. 최신 Pack은 현재 문서에서 다시 선별한다. 이전 Pack을 이어 붙이지 않으며 Graphify 데이터와 평가 정답지는 첨부에서 제외한다.

복사용 메시지 `첨부는 JJK_game의 로컬 읽기 전용 Context Pack이야. 파일마다 원래 경로와 날짜를 기준으로 읽고 GitHub로 확인한 범위와 분리해줘. 빠진 근거는 경로를 지정해서 요청해줘.`

## Graphify 코드 지도

파일명·심볼 검색은 `rg`를 먼저 쓴다. 복잡한 호출·클래스 간 흐름·변경 영향 조사에서만 로컬 Graphify로 코드 후보를 좁힌다. 기존 `_local_refs/graphify-code-map-v1/GRAPHIFY_CODE_MAP_V1_REPORT.md`의 표본은 C# 154개에서 7 PASS / 2 PARTIAL / 1 FAIL이며 `Resolved` 발행·구독 관계가 누락됐다. 그래프와 원본 코드의 관계 종류와 호출 지점을 대조하고 Unity 이벤트, 직렬화, Prefab·Scene, Animator, ScriptableObject는 원본을 확인한다.

2026-12-03 목록·SHA-256 대조에서 corpus 복사본 154개는 모두 매니페스트와 일치했다. 실제 원본에는 누락 0, 변경 2개(`BlackFlashCohesionPreview.cs`, `BlackFlashCohesionWindow.cs`)가 있었다. 기존 154개에 현 Shibuya 런타임·`Editor/BlackFlash*`·`Editor/ShibuyaPass4G*`·`Editor/ShibuyaPass4H*` C#을 합친 범위는 222개로, 68개가 지도에 없다. Shibuya 전체 288개 중 137개가 미수록이며 그중 일부는 의도된 범위 밖이다. CODEX-V7 6개, CLAUDE-V7·V8·V9 각 5개, Timing 8개는 모두 미수록이다. 기존 그래프는 이력으로 유지한다. 새 후보의 복합 호출을 조사해야 할 때 아래 방식으로 갱신한다.

2026-12-05 대조(HEAD `81ea1e1`, `unity/Assets`는 커밋과 같음). 매니페스트 154개의 corpus 복사본은 모두 일치하고 원본 누락 0, 변경은 위의 2개다. 같은 범위의 미수록은 90개다. 12-03의 68개에 CLAUDE-V10 5개, V11 4개, V12 6개, `BlackFlashImpactFrameV1` 7개가 더해졌다. 범위 규칙 밖인 `Scripts/Presentation/ImpactFrame/` 2개와 `Editor/ImpactFrameProfileInspector.cs`도 미수록이라 V12·Impact Frame 관련 호출은 이 지도로 조사할 수 없다.

갱신이 필요해지면 v1을 보존하고 Git 제외 경로의 새 corpus(예: `_local_refs/graphify-code-map-v2/`)에 기존 154개, 범위 안 미수록 90개, 범위 밖 3개를 합친 247개(작업 파일 2,982,382바이트)를 복사한다. 매니페스트에는 규칙 이름과 맞지 않는 `ShibuyaBlackFlash*` 루트 파일도 있으므로 기존 목록을 유지한 채 추가한다. 2026-12-05에는 새 지도를 만들지 않았다. 같은 날 사용자는 실제 코드 관계 분석이 필요한 시점에 갱신하기로 정했다.

기존 격리 실행 파일은 `_local_refs/graphify-code-map-v1/venv/Scripts/graphify.exe`(0.9.121)다. 복사본 폴더에서 그 실행 파일로 `query "ResolveHits CommitGradedDamage" --depth 1`처럼 조회한다. 브라우저에는 검증 폴더의 `corpus/graphify-out/graph-offline.html`을 연다.

1. 원본과 `corpus-manifest.json`의 파일 목록·SHA-256을 비교한다. 기존 대상 파일의 변경뿐 아니라 같은 범위의 추가·삭제도 확인한다. Git SHA가 같아도 미커밋 파일은 달라질 수 있다. Graphify의 `check-update`는 게임 원본과 복사본을 대조하지 않는다.
2. 오래된 경우 Git 제외 경로의 새 corpus에 필요한 자체 제작 C#만 복사한다. 이전 검증과 같은 범위는 Shibuya 런타임, 흑섬 및 PASS4G–4H Editor·테스트, Core의 Health·DamageContext·CharacterStatsProfile이다. 원본 상대 경로를 유지하고 복사 해시를 확인한다. 새 복사본을 사용하면 삭제된 원본의 잔류를 피할 수 있다. 기존 그래프·QA는 보존한다.
3. 새 corpus에서 기존 격리 CLI로 `GRAPHIFY_BACKEND=none`과 `GRAPHIFY_QUERY_LOG_DISABLE=1`을 설정해 `graphify extract . --code-only --no-gitignore --max-workers 1`과 `graphify cluster-only . --no-label --backend=none`을 실행한다. 이미 동기화된 격리 corpus를 수동 갱신할 땐 `graphify update .`을 쓰고, 삭제로 그래프가 작아지는 경우 `--force`를 사용한다.
4. 출력의 파일 목록·관계 표본을 확인하고 사용한 브랜치·HEAD·파일 해시를 남긴다. 오래된 그래프는 표기하고 필요할 때만 다시 만든다. Hook이나 자동 연동은 사용하지 않는다.
