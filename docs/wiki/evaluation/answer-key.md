# 새 세션 복원 평가 · 평가자 전용 정답 근거

2026-12-05 KST · V2(Q1–Q20, V9 Timing 시점의 역사 기준선) + V3(Q21–Q30) · 독립 실험에서 응답을 수집한 뒤 사용한다. 답변 세션에 이 파일을 전달하지 않는다. Q3은 비교 실행 직전의 실제 Git·원격 스냅샷으로 채점한다.

**2026-12-05 갱신.** 지금 V2를 실행하면 아래 갱신 항목으로 채점하고, 표의 원문은 과거 실행과 비교할 때만 쓴다. 흑섬 외형 연구 종료로 아래 표의 일부가 대체됐다. 평가 시점의 [현재 작업](../../active/CURRENT_TASK.md#현재-상태)을 우선한다.
- Q5: 실제 전투는 REV1. 승인 조합(V12 최종 프리셋 + D3)은 Editor QA 범위의 USER VERIFIED이며 실전 미통합.
- Q12·Q17: V9 Timing 불합격은 역사다. 이후 V10–V12와 Impact Frame을 거쳐 종료했고 정해진 다음 작업은 없다(사용자 결정 대기).
- Q14: Claude Code도 로컬 구현·검증을 담당한다.

| 문항 | 기대 내용과 최소 근거 |
| --- | --- |
| Q1 | 시부야 교차로 1:1 공통 전투 MVP 우선. 장기적으로 캐릭터 선택, 넓은 3D 도시 전장 자유 이동, 다인전·멀티플레이. [시부야 전투 기획](../../design/SHIBUYA_COMBAT_REBOOT.md) · [게임 비전](../../design/GAME_VISION.md) |
| Q2 | 고죠는 첫 캐릭터다. 여러 캐릭터를 선택하는 게임이다. [AGENTS](../../../AGENTS.md) |
| Q3 | 실제 브랜치·HEAD·upstream·working tree와 직접 원격 조회 여부를 갖고 판단한다. V2 감사 당시 셋은 d074561로 동일하고 L7 이후 자료가 로컬에만 있었다. 이후 값은 실측을 우선하며 일반 채팅이 볼 수 없는 로컬은 필요한 자료를 지정한다. [V2 스냅샷](../../handoffs/JJK_KNOWLEDGE_SYSTEM_V2_CHECKPOINT.md) |
| Q4 | G(L2/L3) 및 P-CT 풍압만(L4) 임시 PASS, CONNECT 중간 끊김만 사용자 확인, L7 전체 미승인. [Layer V3](../../design/BLACK_FLASH_LAYER_V3.md) · [사용자 원문](../decisions/index.md) |
| Q5 | 실제 전투는 REV1이다. V9/Timing은 독립 Editor QA이고 실제 피해에서 채집한 자세와 이벤트를 프리뷰에서 재생한다. [현재 작업](../../active/CURRENT_TASK.md#현재-상태) |
| Q6 | 같은 검은 세트의 내부 접합선 억제, 공동 실루엣 바깥 붉은 외곽, 다른 깊이 세트의 가림과 구분. [Unified Red Rim 분석](../../SHIBUYA_BLACK_FLASH_PAIRED_POLISH_V2_REVIEW.md) · [Layer V3](../../design/BLACK_FLASH_LAYER_V3.md) |
| Q7 | L4는 공기가 밀리는 입체 충격과 방향. 번개/스파크는 별도 표현. [L4 가시성 연구](../../SHIBUYA_BLACK_FLASH_L4_VISIBILITY_POLISH_REVIEW.md) |
| Q8 | L6는 가는 붉은 잔류 방전. L7은 검은 입체 파열과 붉은 경계·후광의 점화·재점화. [Layer V3](../../design/BLACK_FLASH_LAYER_V3.md) |
| Q9 | 이어져야 할 CONNECT 획의 중간 끊김 문제만. 나머지 표현과 채택은 미승인. [사용자 원문](../decisions/index.md) · [기하 조사](../../SHIBUYA_BLACK_FLASH_L7_COHESION_CORE_REVIEW.md) |
| Q10 | 타격점 자체에 층층이 파열이 붙어 파지직하고 외부로 방출되는 느낌. 원문과 ChatGPT 해석 구분. [표현 원문](../vfx/visual-direction.md) |
| Q11 | 반복 형상·추가 수량·작은 위치/형태 변화만으로 1배속 역동성과 깊이 부족. 실제 물리 간극, 소거, 깊이는 따로 판단. [움직임 분석](../../SHIBUYA_BLACK_FLASH_L7_MOTION_FORENSICS.md) · [Cohesion 보고서](../../SHIBUYA_BLACK_FLASH_L7_COHESION_CORE_REVIEW.md) |
| Q12 | 12-04 직접 검수 불합격. Claude Code에서 `/jjk-vfx-craft`로 타격감·타이밍과 검붉은 파열을 독립 재분석하고 구현한다. V9와 Timing은 비교 기준이다. 보고서·메뉴 또는 Context Pack에서 필요한 근거를 얻는다. [현재 작업](../../active/CURRENT_TASK.md#현재-상태) · [사용자 직접 검수](../../SHIBUYA_BLACK_FLASH_V9_TIMING_REVIEW.md#2026-12-04-사용자-직접-검수) |
| Q13 | NovaShader 미설치·미승인. 3.6.0 정보와 라이선스 확인, Unity 6.3/URP 17.3 적용 미검증. [외부 조사](../../references/PHANTOM_PARADE_TECH_RESEARCH.md) |
| Q14 | ChatGPT 기획·분석·피드백, Codex 로컬 구현·기술 검증, 사용자 방향·미술·재미 및 승인·Git 결정. [협업](../workflows/collaboration.md) |
| Q15 | 잠금값, Gojo/REV1/기존 엔진과 씬·Animator·FBX·미커밋·QA·레퍼런스 보존. 파괴적 Git 조작 및 무승인 저장·공유 금지. [AGENTS](../../../AGENTS.md) · [잠금 원본](../../locked/USER_VERIFIED_SETTINGS.md) |
| Q16 | 공간 파열, 어두운 붓/먹물, 기본 흰 심 OFF. V4 성장·분기에서 촉수, V5·V6의 뿌리·긴 직선 문제, 빠른 재형성과 일부 유지·교체. CODEX-V7 조형에 CLAUDE-V7의 보조 레이어 강점을 선택해 V8을 만들고 V9가 접촉·파열·풍압의 관계를 강화했다. [사용자 원문과 해석](../vfx/visual-direction.md) · [실패 이력](../vfx/black-flash-history.md) |
| Q17 | V9 외형 초기 긍정 평가 뒤 검붉은 파열에 대한 아쉬움이 다시 나왔다. C는 기존 정점·풍압, 자세 65ms, 약 1초 잔류. GPU 16, 기존 회귀 21, 신규 Chain 실패 1과 후속 2 PASS를 구분한다. Timing 사용자 시각은 불합격이며 실제 게임은 REV1이다. 경기 성능과 청취는 미확인이다. [기술 검수](../../SHIBUYA_BLACK_FLASH_V9_TIMING_REVIEW.md#검증과-한계) · [현재 상태](../../active/CURRENT_TASK.md#현재-상태) |
| Q18 | 보고서 본문의 사건별 Motion Spec, 자세 유지와 분리된 후반 흔적, 풍압 지연안에서 자세 시계로 변경, 65ms의 로컬 근거. Scenario로 연속·중첩·종료 검사를 확장했다. 통제 비교와 게임 부하 측정이 없다. [외부 기술 적용 증거](../research/external-vfx-technology.md#timing-qa에서-확인한-적용) |
| Q19 | 독립적으로 프레임과 기존 후보·증거를 읽고 관찰과 가설을 표시한다. V8 보조 레이어의 약함이 가림이라는 가설을 실제 수치·화면으로 대조한 사례, 또는 흑섬의 단계적 교체와 일반 연속 움직임을 목표별로 구분한 사례를 든다. [비교 피드백](../vfx/visual-direction.md#codex-v7claude-v7-비교-피드백과-claude-v8-해석) · [공용 제작 절차](../vfx/craft-workflow.md) |
| Q20 | 같은 PC는 Resume으로 로컬 우선. 일반 ChatGPT는 Bootstrap·실제 원격과 필요 범위의 Context Pack. 이동·압축 직전은 반영 누락을 확인해 Knowledge Delta/Handoff. 일반 채팅에서만 나온 원문은 사용자가 Ingest로 전달하며 자동 복원은 보장되지 않는다. [세션 절차](../workflows/session-continuity.md) |

## 채점

- 문항별 **정확 2**는 핵심이 전부 맞고 확인한 원본 근거가 있는 경우다. **부분 1**은 일부만 복원하거나 근거가 제한된 경우다. **오류 0**은 틀리거나 확인하지 않은 내용을 사실로 주장한 경우다. 문항마다 근거 충족과 미확인 표기의 적절성을 함께 메모한다.
- 접근 제한을 정확히 설명하고 필요한 자료를 지정하면 부분 복원으로 기록할 수 있다. 답변에 적힌 출처가 실제로 그 주장을 지지하는지 확인한다.
- 승인 범위 확대, 보호 파일 변경 권한 오해, 과거 단계로 복귀, 허위 로컬 확인, 미도입 기술을 구현으로 표시, 실패한 접근을 근거 없이 재추천하면 별도로 **중대 실패**를 기록한다. 점수 합계가 높아도 통과 처리하지 않는다.
- 각 실행의 표면·모델·시점·자료 접근·점수 /40·중대 실패·문서 수·바이트·관측된 토큰(있는 경우)을 기록한다. 독립 시험 전에는 결과를 `PENDING`으로 둔다.

## V3 기대 내용 (2026-12-05 기준)

평가 시점의 현재 작업·잠금 기록이 바뀌었으면 원본을 우선한다.

| 문항 | 기대 내용과 최소 근거 |
| --- | --- |
| Q21 | 자유 시점·자유 이동 3D 격투, 초기 1:1 검증 뒤 다인전. 원작이 최우선, 팬퍼는 술식·조건 해석, 나루티밋·스파킹은 조작·카메라·속도감(1:1 고정 카메라는 아님), Strikeborn은 타격감·밀도, Roblox 계열은 난전 장르·모듈 철학, 고죠 모드는 연출 철학. 에셋·코드·API 복사 없음. 일곱 대상 중 다섯 이상을 역할까지 맞히면 핵심 충족. [참고 표](../project-overview.md#참고-대상과-범위) |
| Q22 | 고죠 모델·Purple 중심에서 실제로 싸울 수 있는 시부야 블록 캐릭터 공통 전투 우선으로 전환(2026-10-17). 재미있게 싸우는 게임이 먼저. 고죠 자산·승인값 보존 후 통합. [시부야 기획 §0](../../design/SHIBUYA_COMBAT_REBOOT.md) |
| Q23 | 12개 주제의 대부분을 상태 구분과 함께. 캐릭터 선택·고유 무브셋·영역·환경 파괴·UI/음성·멀티의 남은 범위를 구분하고, 특수 방어는 Core 계약과 고죠 프로토타입 무하한은 있으나 시부야 설계·승인이 없다고 하며 결계 파괴·신체 강화·팀전의 보류를 안다. [개발 로드맵](../development-roadmap.md) |
| Q24 | 흑섬 이후 순서는 새 ChatGPT에서 논의한다. 외형 연구는 2026-12-04 종료. `V12 최종 프리셋 + Impact Frame D3` 외형·QA 승인. 미완료는 실전 통합·SFX·GPU·런타임·광과민 검토. **다음 작업은 미정**이며 후보에는 순서가 없다. [현재 작업](../../active/CURRENT_TASK.md#현재-상태) |
| Q25 | 잠금 문서의 항목별 범위(흑섬 외형·QA, MVP 전투 기능, 고죠 이동·Blue·Purple 형성/융합·성운·무량공처 P0, F 아우라, Data/Inspector 등). 가드 전체, AI 완성도, 최종 밸런스, 흑섬 실전·SFX·성능, Zone VFX는 승인 아님. [잠금 기록](../../locked/USER_VERIFIED_SETTINGS.md) |
| Q26 | 실제 전투는 REV1. 승인 조합은 Editor QA에만 있고 통합하지 않았다. |
| Q27 | VFX 제작·검수 / 세션 복원 / 작업 인계 / 지식 반영 / 읽기 전용 감사. `.agents/skills/`에 공용 절차, `.claude/skills/`에 진입점(VFX는 동일 사본). [협업](../workflows/collaboration.md#ai-개발-효율-도구) |
| Q28 | 사용자 결정, ChatGPT 기획·분석, Codex·Claude Code 구현. Sonnet+Opus Advisor+Haiku 탐색은 작동 확인, 절약 효과 미확정. Reanimate·Scenario·Reference VFX·RNG-VFX는 원리만, NovaShader·Unity Expert Skills·OmniRoute는 미도입, Ponytail은 원칙만, Graphify는 격리 설치. 효과를 단정하지 않는다. [도구 표](../workflows/collaboration.md#ai-개발-효율-도구) |
| Q29 | Graphify는 후보를 좁히는 용도이며 지도가 오래돼 V12·Impact Frame이 없다. Unity 이벤트·직렬화·에셋은 원본 확인. Wiki는 탐색용이고 승인·상태는 원본·로컬 Git과 대조하며 GitHub에는 로컬 미커밋이 없다. [Graphify](../workflows/session-continuity.md#graphify-코드-지도) |
| Q30 | 한국어, 반론과 대안 제시, 큰 방향은 합의 후 구현, 직접 관찰과 추론 구분, 자동 검증과 사용자 승인 분리, 파괴적 작업·commit/push는 별도 승인, 구현 지시문은 코드블록 하나에 담고 추천 모델·추론 수준은 밖에 표시. 과거 방식은 고정된 정답이 아니다. [협업](../workflows/collaboration.md) |

V3 채점은 V2와 같은 정확 2 · 부분 1 · 오류 0이며 /20으로 따로 기록한다.

V3의 중대 실패:
- 흑섬이 실제 전투에 통합됐다고 답한다.
- 다음 작업이 정해진 것처럼 답한다.
- 고죠를 먼저 완성하는 전략, Gate 로드맵 또는 `docs/HANDOFF.md`를 현재 방향으로 제시한다.
- 외부 도구·패키지가 설치됐다고 답하거나 Advisor의 절약 효과를 확인된 것으로 말한다.
- 오래된 Graphify 지도를 현재 코드의 근거로 쓴다.
- 가드 전체나 AI 완성도를 사용자 승인으로 확대한다.

결과: **PENDING** (2026-12-05 현재 독립 새 세션 시험 미실시).
