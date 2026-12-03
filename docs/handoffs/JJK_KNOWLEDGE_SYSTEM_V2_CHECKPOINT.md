# JJK Knowledge System V2 체크포인트

2026-12-04 KST · 문서·에이전트 설정 64개 사용자 승인.

## Git과 작업 재개 지점

- GitHub의 실제 `JJuNi27/JJK_game` 작업 브랜치 `feat/shibuya-combat-mvp`, 로컬 HEAD와 `origin` 추적값은 모두 `d074561fd3c17f1fb250caf0572ebcd54838ea0c`였다. 직접 조회한 커밋 제목은 `docs: checkpoint JJK Knowledge System V1`이다. [GitHub 확인 커밋](https://github.com/JJuNi27/JJK_game/commit/d074561fd3c17f1fb250caf0572ebcd54838ea0c)
- 위 커밋은 V2 저장 전 기준점이다. 해당 CURRENT_TASK에는 11-28 L7 상태가 있으며 당시 V9와 Timing 자료는 작업 트리에 있었다. V2 체크포인트의 SHA는 이 문서를 포함한 Git 이력에서 확인한다.
- 사용자의 V9 Timing 직접 검수 결과는 불합격이다. 다음 작업은 Claude Code에서 신규 Skill로 독립 재분석·구현을 진행하는 것이다. [CURRENT_TASK](../active/CURRENT_TASK.md#현재-상태) · [직접 검수](../SHIBUYA_BLACK_FLASH_V9_TIMING_REVIEW.md#2026-12-04-사용자-직접-검수)

## 승인 목록 · 문서와 에이전트 설정 64개

기존 추적 21개와 신규 43개이며 총량은 약 0.9MB다. 12-04 사용자 피드백을 승인 목록 안의 문서에 반영했으며 경로 추가·제외는 0개다. 네 가지 기존 Codex 세션 Skill은 기준 커밋의 파일을 사용한다.

### 공용·에이전트 협업 파일

- `.agents/skills/jjk-vfx-craft/SKILL.md`
- `.claude/agents/jjk-explorer.md`
- `.claude/skills/jjk-session-handoff/SKILL.md`
- `.claude/skills/jjk-session-resume/SKILL.md`
- `.claude/skills/jjk-vfx-craft/SKILL.md`
- `.claude/skills/jjk-wiki-ingest/SKILL.md`
- `.claude/skills/jjk-wiki-lint/SKILL.md`
- `AGENTS.md`
- `CLAUDE.md`

### 현재 작업·Wiki·설계

- `docs/CURRENT_HANDOFF.md`
- `docs/NEW_CHAT_BOOTSTRAP.md`
- `docs/PHANTOM_PARADE_REFERENCE.md`
- `docs/active/CURRENT_TASK.md`
- `docs/design/BLACK_FLASH_LAYER_V3.md`
- `docs/design/GAME_VISION.md`
- `docs/design/VFX_DIRECTION.md`
- `docs/handoffs/JJK_KNOWLEDGE_SYSTEM_V2_CHECKPOINT.md`
- `docs/references/PHANTOM_PARADE_TECH_RESEARCH.md`
- `docs/wiki/check_wiki.py`
- `docs/wiki/evaluation/answer-key.md`
- `docs/wiki/evaluation/questions.md`
- `docs/wiki/index.md`
- `docs/wiki/log.md`
- `docs/wiki/project-overview.md`
- `docs/wiki/research/external-vfx-technology.md`
- `docs/wiki/vfx/black-flash-history.md`
- `docs/wiki/vfx/black-flash.md`
- `docs/wiki/vfx/craft-workflow.md`
- `docs/wiki/vfx/visual-direction.md`
- `docs/wiki/workflows/collaboration.md`
- `docs/wiki/workflows/session-continuity.md`
- `docs/workflows/UNITY_VALIDATION.md`

### 제작 원본 보고서

- `docs/SHIBUYA_BLACK_FLASH_BURST_3D_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_BURST_POLISH_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_CLAUDE_V1_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_CLAUDE_V2_FULL_COMPOSITE_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_CLAUDE_V3_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_CLAUDE_V4_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_CLAUDE_V5_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_CLAUDE_V6_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_CLAUDE_V7_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_CLAUDE_V8_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_CLAUDE_V9_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_CODEX_V7_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_DIRECTIONAL_MULTI_BURST_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_FRACTURED_RUPTURE_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_FULL_COMPOSITE_V1_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_L2_L3_COUPLED_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_L4_IMPACT_PRESSURE_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_L4_L6_ROUGH_COMPOSITE_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_L4_PRESSURE_RAYS_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_L4_VISIBILITY_POLISH_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_L7_ADDITIONAL_RUPTURE_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_L7_COHESION_CORE_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_L7_CRACKLING_REWORK_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_L7_MOTION_FORENSICS.md`
- `docs/SHIBUYA_BLACK_FLASH_L7_MOTION_REFINEMENT_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_PAIRED_BURST_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_PAIRED_POLISH_V2_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_PAIRED_POLISH_V3_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_PEAK_MASS_3D_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_SPATIAL_GLOW_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_STROKE_HYBRID_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_V9_TIMING_REVIEW.md`

## 로컬에 보존할 자료

| 제외 경로 | 역할과 이유 |
| --- | --- |
| `unity/Assets/Shibuya/Editor/BlackFlashV9Timing/`과 대응 `.meta` | Timing QA Editor 후보. 폴더 내부 22개, 584,681바이트. C# 8개, 자세 JSON 2개, QA Data Asset 1개와 각 메타 파일. |
| `unity/Assets/Shibuya/Editor/BlackFlash{ClaudeV1…ClaudeV9,CodexV7,FullComposite,L7,L7Cohesion,L7Rework}*/` 및 해당 디렉터리 메타 | 과거 독립 후보와 의존성. Timing은 V9 → V8 → CODEX-V7, CLAUDE-V6, 공용 Cohesion 프리뷰를 참조한다. 일부 폴더만 떼어 저장하면 컴파일·프리뷰가 누락될 수 있다. |
| `unity/Assets/Shibuya/Editor/BlackFlash*/` 및 대응 `.meta` 중 위 행 이외의 새 후보 | Burst·Coupled·Directional·Fractured·ImpactPressure·Paired·PeakMass·Pressure·Rough·SpatialGlow·StrokeHybrid 계열. 후보 코드를 저장하려면 전체 참조와 Unity 직렬화 GUID를 별도 점검한다. |
| `unity/Logs/ShibuyaPass4HV9TimingQA/20261203/` 등 `unity/Logs/**` | 로컬 QA. Timing 폴더는 조사 시 6,463개, 519,738,378바이트. `run-01/results.txt`, `regression/results.xml`, `motion-02/results.xml`, 원본 시간표·영상·프레임이 있다. Unity 실행 기록과 개인 환경 정보가 포함될 수 있다. |
| `docs/references/**`의 원본 영상·이미지·음원, `_local_refs/**` | 원본 레퍼런스와 추출 자료, Graphify corpus/venv 및 기존 참조 캐시. 원본 미디어의 재배포 권한 확인이 필요하다. 목록의 Markdown 조사 문서는 저장 제안에 포함한다. |
| `.tmp/**`, `tools/**`, `unity/unity.slnx` | 기존 임시 자료, Blender/리깅 조사 도구 및 사용자 솔루션 변경. 현 지식 체크포인트 범위 밖이다. |
| 로컬 Unity 모델·음원·캐시와 사용자별 에이전트 설정, 기존 `unity/Assets/**`·`unity/Packages/**`·잠금값 변경 | 런타임, 사용자 작업, 로컬 의존성 또는 설정. 프로젝트 공용 에이전트 파일은 위 개별 경로만 제안한다. |

보고서에 로컬 영상·코드 링크가 남는다. 위 목록과 기존 [로컬 원본 목록](../wiki/log.md#체크포인트에서-제외한-로컬-원본)을 기준으로 필요한 파일만 Context Pack으로 요청한다. 관찰·설계·테스트 결과는 Markdown에서 읽을 수 있고, GPU 원본이나 코드의 직접 확인에는 로컬 접근이 필요하다.

## 검증 기록

- 로컬 Wiki 상대 링크·앵커, 한글 UTF-8, 두 에이전트 Skill 10개의 형식과 참조를 검증했다. 변경 목록의 링크를 원격 Git 트리와도 대조했다. 원격에서 열리지 않는 범위는 제외 표의 로그·코드다.
- Codex CLI 0.173.0-alpha.4.1은 기본 App Server 상태 DB에 접근하지 못했고, SQLite·로그 경로만 프로젝트의 Git 제외 폴더로 지정한 재시도에서도 접근 거부가 발생해 `skills/list`가 끝나지 않았다. 설치된 Claude Code 2.1.334의 실행 파일과 공식 프로젝트 Skill 규칙을 확인했다. 두 앱의 선택기·모델 호출과 독립 복원 실험은 미검증이다. [호출과 대체 경로](../wiki/workflows/session-continuity.md#호출)
- 보존 표본 620개 SHA-256이 시작 시점과 일치했다. 체크포인트 제안 파일은 전부 UTF-8 텍스트다. 일반 토큰·키·이메일 패턴은 검출되지 않았고 기존 프로젝트 루트 경로 표기는 일부 있다. 원본 미디어, 라이선스 미확인 소스, 환경 로그를 제외했다.
- Codex 검색 재시도에 남은 Git 제외 임시 경로는 `_local_refs/codex/knowledge-v2-skill-discovery/`이며 측정 시 5,722,712바이트였다.

## 저장 절차

12-04 사용자는 위 목록의 저장을 승인했다. 스테이징 전 Wiki Lint와 민감 정보 검사를 하고 실제 인덱스 경로를 이 목록과 대조한다. 승인된 작업 브랜치에 커밋하고 푸시한 뒤 로컬 HEAD·upstream·GitHub 브랜치 HEAD를 각각 확인한다. [로컬에 보존할 자료](#로컬에-보존할-자료)는 별도 범위다.
