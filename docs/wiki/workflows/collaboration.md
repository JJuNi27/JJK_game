# 협업과 개발 방식

2026-11-27 KST · CURRENT · 역할과 판단 기준. 아이디어 → ChatGPT 기획·레퍼런스 분석 → 사용자와 설계 합의 → Codex 구현·기술 검증 → ChatGPT 결과 분석 → 사용자 플레이·피드백 → USER VERIFIED → 별도 승인 후 Git 체크포인트 순으로 이어진다.

| 담당 | 역할 |
| --- | --- |
| 사용자 | 개발 방향과 재미·미술 판단, 실제 Play Mode 검수, 수정 피드백, 승인 범위 및 Git 체크포인트 결정 |
| ChatGPT | 기획 토론, 레퍼런스 분석과 표현 의도 정리, 구현 선택지 및 Codex 명세, 결과의 비판적 리뷰와 사용자 검수 지원 |
| Codex | 로컬 Unity·Git·데이터 확인, 합의 범위 구현, 재현 가능한 검증과 증거 생성, 보호 대상 유지 및 성공·실패·미검증 보고 |
| Claude Code | Codex와 같은 로컬 구현·검증 역할(흑섬 후보 연구와 최종안 제작 등). 공통 규칙은 [AGENTS](../../../AGENTS.md), 전용 사항은 [CLAUDE](../../../CLAUDE.md) |

위 역할과 순서는 지금까지의 운영 방식이며 고정된 정답이 아니다. 담당·도구·절차는 새 근거와 사용자 판단에 따라 바꾼다. 과거 제작 방법도 같은 방식으로 다시 검토한다.

한국어로 자연스럽게 대화한다. 전문 용어는 쉬운 뜻과 적용 예시를 함께 설명한다. 사용자 아이디어에 이견이 있으면 이유와 대안을 제시하고, 큰 방향은 합의한다. 직접 관찰과 추론을 구분하며 답변 형식은 작업에 맞춘다. 기존 구현도 새 근거가 있으면 검토한다. [장기 협업 기록](../../handoffs/JJK_CHAT_HANDOFF_2026-11-02.md) · [프로젝트 철학](../project-overview.md) · [세션 연속성](session-continuity.md)

**구현 지시문 형식** (2026-12-05 사용자 확정) — Codex와 Claude에 보낼 구현 지시문은 복사해 붙일 수 있는 코드블록 하나로 제공한다. 추천 모델과 추론 수준은 블록 밖에 적는다. 과거의 구체적인 모델 이름은 [11-02 §5](../../handoffs/JJK_CHAT_HANDOFF_2026-11-02.md#5-codex-지시문모델-추천-규칙-매번-잊지-말-것)의 당시 기록이다.

## Unity 작업과 PC 사용

2026-11-28 사용자 지침. 작업 중 사용자가 PC를 사용할 수 있도록 PowerShell·CLI → Unity Batch Mode → 기존 Editor API·자동화 스크립트 → 기존 QA·렌더링 캡처 도구 → 저장된 로그·이미지·영상 순으로 활용한다. 이 경로로 해결할 수 없을 때 해당 UI 작업을 설명하고, 명시적 사전 승인 후에만 Computer Use로 마우스·키보드를 제어한다.

Unity 실행 시 불필요한 포커스 전환을 피하고, VFX 캡처에는 그래픽 장치를 유지한다. 기존 PASS와 저장된 증거를 재사용하며 필요한 로그 구간과 프레임만 읽는다. 변경한 VFX에 필요한 렌더링과 검증은 수행한다. [프로젝트 지침](../../../AGENTS.md#unity-검증-전에) · [Unity 검증 절차](../../workflows/UNITY_VALIDATION.md)

## 임시 작업 파일과 디스크

2026-11-29 사용자 지침. C 드라이브 용량을 보호하기 위해 AI의 대용량 임시 파일과 임시 Unity 프로젝트를 C 드라이브에 만들지 않는다. Claude는 Git에서 제외되는 `D:\JJK_game\_local_refs\claude\`의 `scratch/`·`analysis/`·`captures/` 중 필요한 폴더만 쓴다. 정식 QA와 문서는 기존 위치에 둔다. Unity 프로젝트 전체 복제는 사전 승인 사항이다. 작업이 끝나면 남은 임시 파일의 경로와 용량을 보고하고, 삭제는 사용자 승인 후에만 한다. 계기는 CLAUDE-V1 작업에서 열린 Editor를 피하려고 만든 약 2.0GB 검증 사본이다. [프로젝트 지침](../../../AGENTS.md#ai-임시-작업-파일) · [CLAUDE-V1 보고서](../../SHIBUYA_BLACK_FLASH_CLAUDE_V1_REVIEW.md#6-기술-검증)

## AI 개발 효율 도구

2026-12-02 KST · 사용자 요청. 목표는 품질을 유지하면서 반복 탐색과 과잉 구현을 줄이는 것이다. 절약률은 측정하지 않았다.

2026-12-05 점검. 구분: **설치** 이 PC에 실행 환경이 있음 · **원리만 적용** 패키지·Skill 없이 방식만 사용 · **미도입** · **시험 후보** · **활용 성공** 실제 작업에서 작동을 확인(효과 크기와 별개). 미설치 판단은 프로젝트·사용자 Skill 폴더, 플러그인 폴더, `unity/Packages/manifest.json` 확인 범위다.

| 항목 | 구분 | 내용 |
| --- | --- | --- |
| 구현 크기 원칙(Ponytail) | 원리만 적용 | [AGENTS](../../../AGENTS.md#구현-크기-원칙). [Ponytail](https://github.com/DietrichGebert/ponytail)(MIT, © 2026 DietrichGebert)의 [Skill](https://github.com/DietrichGebert/ponytail/blob/main/skills/ponytail/SKILL.md)에서 선별. 플러그인·Skill 미설치. 제작자 벤치마크(출력 토큰 55% 수준 등)는 제작자 측정이며 우리 환경의 절감률이 아니다 |
| `CLAUDE.md` | 설정 완료 | `@AGENTS.md`를 불러오고 Claude 전용 사항만 둔다. 새 세션의 `/context`(Memory files)·`/memory`에서 두 파일이 보이는지 확인한다. [공식 메모리 문서](https://code.claude.com/docs/en/memory) |
| `jjk-explorer` | 설치(프로젝트 설정) · 활용 성공 | [.claude/agents/jjk-explorer.md](../../../.claude/agents/jjk-explorer.md). Haiku, `Read·Glob·Grep`만, `omitClaudeMd`. 실제 사용 1회(D2). 절약 효과 미확정. [공식 서브에이전트 문서](https://code.claude.com/docs/en/sub-agents) |
| Opus Advisor | 활용 성공 | 아래 [모델 분담 실험](#모델-분담-실험-2026-12-04). 사용량 절감은 미확정 |
| Graphify | 설치(격리 환경, 프로젝트 연동 없음) · 표본 시험 | 코드 지도가 오래됐다. [상태와 갱신 범위](session-continuity.md#graphify-코드-지도) |
| OmniRoute | 미도입 | 사용자 결정 |
| Reanimate | 원리만 적용 | Timing의 사건별 Motion Spec |
| Scenario Unity VFX | 원리만 적용 · 일부 시험 후보 | 연속·중첩·종료 검사. overdraw·CPU/GPU 측정은 후보 |
| Unity Reference VFX | 원리만 적용 · 일부 시험 후보 | 외형·샘플 고정 검수. 라이선스 미확인, 코드 반입 없음 |
| RNG-VFX | 원리만 적용 | 고정 시드·개별 경로·짧은 점화 |
| NovaShader | 미도입 · 시험 후보 | 미설치·미승인. 일부 원리만 자체 셰이더로 구현 |
| Unity Expert Skills | 미도입 | Scenario 항목에 링크만 있고 별도 검토 기록은 없다 |

외부 VFX 자료의 확인 범위와 한계는 [외부 VFX 기술](../research/external-vfx-technology.md)에 있다. 이들의 시각 품질·제작 시간 기여는 비교 실험이 없어 미검증이다.

**프로젝트 Skill** — `jjk-vfx-craft`, `jjk-session-resume`, `jjk-session-handoff`, `jjk-wiki-ingest`, `jjk-wiki-lint`. Codex는 `.agents/skills/`, Claude는 `.claude/skills/`의 10개 파일이다. 네 개는 Claude 쪽이 공용 절차를 가리키는 진입점이고, `jjk-vfx-craft`는 두 파일의 내용이 같은 사본이라 한쪽만 고치면 어긋난다.

### Advisor 사용 방법

[공식 문서](https://code.claude.com/docs/en/advisor) 기준. 실험 기능이며, 상위 모델이 대화 전체를 보고 중요한 지점에서 조언한다.

- 켜기 `/advisor opus`, 끄기 `/advisor off`, 선택 목록 `/advisor`, 사용량 `/usage`. 모델 변경은 `/model sonnet`.
- `/advisor`로 켠 값은 **사용자 설정**의 `advisorModel`에 저장되어 다음 세션과 다른 프로젝트에도 남는다. 작업이 끝나면 `off`로 끈다. 한 세션만 쓰려면 CLI의 `claude --advisor opus`.
- 구독에서는 조언 토큰이 플랜 한도에 포함된다.
- **서브에이전트도 Advisor를 상속한다.** Advisor를 켠 세션에서 `jjk-explorer`를 부르면 Haiku도 Opus를 호출할 수 있다. 공식 문서에서 서브에이전트별로 끄는 방법은 확인하지 못했다. Advisor를 켠 동안은 탐색을 직접 하거나 호출 횟수를 줄인다.
- 문서에 VS Code 확장과 CLI의 차이는 적혀 있지 않다.

권장: 일반 기능은 Sonnet(필요하면 Opus Advisor), 단순 문서·설정은 Sonnet, 복잡한 설계는 Opus나 고성능 Codex, 흑섬 레퍼런스·아트 디렉션은 Opus 직접.

### 모델 분담 실험 (2026-12-04)

Sonnet 메인 + Opus Advisor + `jjk-explorer`(Haiku) 분담을 흑섬 마무리 작업에서 사용했다.

| 작업 | Advisor | Haiku 탐색 | 기록 |
| --- | --- | --- | --- |
| Impact Frame D2 | 응답 3회 | 1회 | [D2 분담 기록](../../SHIBUYA_IMPACT_FRAME_V1_REVIEW.md#108-모델-분담-기록) |
| Impact Frame D3 | 2회 | 0회 | [D3 §11.9](../../SHIBUYA_IMPACT_FRAME_V1_REVIEW.md#119-모델-분담-2026-12-04-21052125) |

- **작동은 확인했다.** Advisor 제안(극성 반전, 두 톤 순도 지표, 연결 윤곽 기본 끔 등)이 실제 결정에 반영됐다.
- **사용량 절감 효과는 미확정이다.** 비교 기준 실행이 없고 `/usage`를 읽지 못했다. Advisor는 호출마다 긴 대화 전체를 읽었고(D2에서 회당 약 17만 입력 토큰), Haiku 탐색 뒤에도 메인이 원본을 다시 읽었다.

### 효과 기록

별도 벤치마크는 하지 않는다. 실제 작업에서 필요할 때 작업 종류, 모델·추론 수준, 탐색 방식, 수정 횟수, 확인 가능한 사용량, 소요 시간, 검증 결과, 사용자 만족도를 남긴다.
