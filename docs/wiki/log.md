# Wiki 변경 이력

## 2026-12-05 · Knowledge System 최종 누락 감사

문서만 변경. 사용자가 확인한 최신 방향(고죠는 첫 캐릭터, 시부야 공통 전투 우선, 초기 1:1 뒤 다인전 확장)에 맞춰 게임 비전의 고죠 우선 문장을 SUPERSEDED로 표시했다. README·옛 인계·옛 로드맵·11-02 인계·시부야 기획에 당시 기록 안내를 달았다. 원문은 지우지 않았다. 참고 대상 표, [개발 로드맵](development-roadmap.md), 도구 도입 상태, Graphify 미수록 범위(90개 + 범위 밖 3개), 평가 V3를 추가했다.

CONFLICT: 11-02 장부 `COMBAT-02`의 가드 승인 표현과 잠금 기록(가드 전체 수동 승인 아님)이 다르다. 잠금 기록을 따랐고 프로젝트 방향의 '방어 승인' 표현을 고쳤다. 후방 대시 무적 재검토 의견과 잠금값의 차이는 열린 상태다. UNVERIFIED: 술식 선언·장인 입력 목표의 유지 여부, 흑섬 이후 작업 순서, 독립 새 세션 복원 결과.

같은 날 사용자가 결과를 수용하고 원칙을 정했다(흑섬 이후 순서는 새 ChatGPT에서 논의, 장인 입력은 재논의 아이디어, 후방 대시 잠금값 유지, 가드 승인 범위 구분, 구현 지시문 형식, `organizationId` 별도 검토, Graphify 필요 시 갱신). 역사 문서 5개에 안내문을 더했고 저장·commit·push를 승인했다. [사용자 결정](development-roadmap.md#2026-12-05-사용자-결정)

## 2026-12-05 · 흑섬 체크포인트 점검과 새 세션 준비

저장 manifest와 체크포인트 문서를 추가했다. Bootstrap, 프로젝트 방향(전환 이유·흐름), 협업(모델 분담 결과), 선호 요약, 결정 인덱스, 평가 정답 갱신 표시, CURRENT_TASK의 현재 구간 정리, 잠금 문서의 줄바꿈 해시를 반영했다. 승인 값과 범위는 바꾸지 않았다. 같은 날 사용자가 저장·commit·push를 승인해 FBX 생성 스크립트 9개를 목록에 더했고, `organizationId` 검토를 별도 미해결로 남겼다. [체크포인트](../handoffs/JJK_BLACK_FLASH_FINAL_CHECKPOINT.md)

## 2026-12-04 · 흑섬 VFX 외형 연구 종료

사용자 최종 검수(D3 선택, 연결 윤곽 OFF, 만족)를 잠금 문서에 기록하고 외형 연구를 닫았다. 공용 제작 지식에 핵심 원리와 실패 경험을 정리했다. 실전 통합 등은 미완료로 분리했다. [잠금 문서](../locked/USER_VERIFIED_SETTINGS.md)

## 2026-12-04 · Impact Frame D3와 흑섬 마무리 후보

LOCAL_ONLY. D2 검수 원문, 극성 반전 구성과 설정값, 연결 윤곽 선택 항목(기본 끔), 실패 3건, Claude의 시각 판단과 남은 사용자 판단을 기록했다. [D3 절](../SHIBUYA_IMPACT_FRAME_V1_REVIEW.md#11-d3-마무리-후보)

## 2026-12-04 · Impact Frame D2와 모델 분담 첫 실전

LOCAL_ONLY. 사용자 검수 원문(C 선호, D 점무늬 개선, 67ms), D2 구현·검증, 실패 6건, 남은 판단 2건을 기록했다. Sonnet 메인 + Opus Advisor + jjk-explorer(Haiku) 분담을 처음 실제로 사용했다. [D2 절](../SHIBUYA_IMPACT_FRAME_V1_REVIEW.md#10-d2-후속)

## 2026-12-04 · JJK Impact Frame System V1

LOCAL_ONLY. 흰 화면 피드백 원문, 레퍼런스 흰 신호 판독, 공용 임팩트 프레임 설계와 기술 선택(Full Screen Pass·Render Graph 대신 CommandBuffer 캐릭터 버퍼), 후보 A~E, 기술 22 PASS, 실패 6건과 한계를 기록했다. [보고서](../SHIBUYA_IMPACT_FRAME_V1_REVIEW.md)

## 2026-12-04 · V12 사용자 비교 검수와 최종 프리셋

LOCAL_ONLY. 사용자 선택·만족 원문, 승인 범위(개별 설정 긍정 / 최종 조합 미검수), 최종 프리셋 구성, Same에 따른 시간 변화, 기술 22 PASS를 기록했다. [보고서](../SHIBUYA_BLACK_FLASH_CLAUDE_V12_IMMEDIATE_IMPACT_REVIEW.md#11-사용자-검수-결과와-최종-프리셋)

## 2026-12-04 · CLAUDE-V12 즉시 작렬·순간 감속 후보

LOCAL_ONLY. 사용자 구현 지시, Claude·Codex 분석 비교(감속 근거와 Variation 근거는 Codex 쪽으로 정정), 세 시계 구조, 중심 교차 파열, 후행 균열망, 후보 A~E와 시간·형태 비교, 기술 21 PASS, 중심 점유 측정, 실패 3건을 기록했다. 사용자 시각 검수 대기. [보고서](../SHIBUYA_BLACK_FLASH_CLAUDE_V12_IMMEDIATE_IMPACT_REVIEW.md)

## 2026-12-04 · V12 사용자 정정 반영

300ms 지연 폭발 철회, 타격 즉시 흑섬 + 약 150~300ms 세상 감속, 완전 정지·표시 정지 60ms 제외를 기록했다. 균열망 "수축" 판정을 별도 층으로 정정하고, 67ms 형태 유지와 전체 정지를 구분했다. P1~P4는 Codex 비교 전까지 보류. [정정](../SHIBUYA_BLACK_FLASH_CLAUDE_V12_CENTER_EMISSION_ANALYSIS.md#9-2026-12-04-사용자-정정과-추가-판독)

## 2026-12-04 · V12 중심 응집·방출 순서 재분석

LOCAL_ONLY, 분석만 했다. 사용자 가설 3개의 판정, 새 레퍼런스 흑섬 3회의 단계별 프레임, 평타 공용 층과의 분리, 원인 재순위, 제한 변형 권장, 다음 후보 P1~P4를 기록했다. [보고서](../SHIBUYA_BLACK_FLASH_CLAUDE_V12_CENTER_EMISSION_ANALYSIS.md)

## 2026-12-04 · CLAUDE-V11 속 빈 느낌 원인 분석

LOCAL_ONLY. 사용자 결정(미세 주력 유지, 지연 300ms), 레퍼런스와 V9의 면적·중심·유지 시간 측정, 원인 우선순위, 후보 A~E, 실패 5건을 기록했다. 기술 21 PASS / 0 FAIL, 사용자 시각 검수 대기. [보고서](../SHIBUYA_BLACK_FLASH_CLAUDE_V11_HOLLOW_ANALYSIS.md) · [현재 작업](../active/CURRENT_TASK.md#현재-상태)

## 2026-12-04 · CLAUDE-V10 Delayed Impact

LOCAL_ONLY. 사용자의 지연 폭발 아이디어 원문, Timing QA가 체감되지 않은 원인, 레퍼런스의 적중·폭발 간격, 후보 A~F, 패링·전투 영향, 파열 재분석을 기록했다. 기술 21 PASS / 0 FAIL, 사용자 시각·청취 검수 대기. [보고서](../SHIBUYA_BLACK_FLASH_CLAUDE_V10_DELAYED_IMPACT_REVIEW.md) · [현재 작업](../active/CURRENT_TASK.md#현재-상태)

## 2026-12-04 · V9 Timing 직접 검수와 후속 방향

기술 검증 통과와 사용자 시각 검수 불합격을 기록했다. 기존 V9 대비 타격감·타이밍 개선을 체감하기 어려웠고 V9의 검붉은 파열 표현도 다시 아쉬웠다는 사용자 피드백을 보존했다. 다음은 Claude Code가 `jjk-vfx-craft`를 활용하는 독립 재분석과 구현이다. 사용자가 문서·에이전트 설정 64개 체크포인트를 승인했다. [직접 검수 원문](../SHIBUYA_BLACK_FLASH_V9_TIMING_REVIEW.md#2026-12-04-사용자-직접-검수) · [현재 작업](../active/CURRENT_TASK.md#현재-상태) · [저장 범위](../handoffs/JJK_KNOWLEDGE_SYSTEM_V2_CHECKPOINT.md)

## 2026-12-03 · Knowledge System V2

LOCAL_ONLY. [CURRENT_TASK](../active/CURRENT_TASK.md#현재-상태)에서 V9 외형에 대한 사용자 평가, Timing 기술 검증과 미승인 범위, 역사적 후보를 구분했다. 흰 심 표본의 기존 해석 차이와 Chain 재검사 이력을 함께 기록했다. [제작 Wiki](vfx/craft-workflow.md)를 두 `jjk-vfx-craft` 진입점과 연결하고, Claude Code에 공용 세션 절차 네 개의 진입점을 마련했다.

[출처와 Timing 활용 감사](research/external-vfx-technology.md#timing-qa에서-확인한-적용), [Graphify 해시 대조](workflows/session-continuity.md#graphify-코드-지도), [GitHub 체크포인트 제안](../handoffs/JJK_KNOWLEDGE_SYSTEM_V2_CHECKPOINT.md), [V2 복원 평가](evaluation/questions.md)를 남겼다. 독립 새 채팅 복원 점수, 토큰 절감, 제작 효용은 미검증이다.

## 2026-12-03 · V9 외형 피드백과 Timing QA

당시 V9 외형에 대한 긍정 평가, 원본 레퍼런스별 자세·풍압·잔류 시간, 실제 시부야 자세를 이용한 독립 검수, 외부 Motion Spec 시험을 기록했다. 당시 Timing 사용자 시각 검수는 대기 상태였다. [작업 기록](../SHIBUYA_BLACK_FLASH_V9_TIMING_REVIEW.md) · [현재 작업](../active/CURRENT_TASK.md#현재-상태)

## GitHub V1 체크포인트 범위

Wiki와 Bootstrap, 작업 현황 안내, 네 가지 세션 Skill, 공개 기술 참고 문서를 저장한다. 문서의 과거 Git 상태와 검수 결과는 당시 관측이다.

## 2026-12-03 · CLAUDE-V9 타격 일체감·파열 밀도

LOCAL_ONLY. 다음을 기록했다.
- ChatGPT의 V8 평가(가설)와 Claude의 동의·반박
- 주팬퍼·로블록스·애니 연속 프레임의 파열과 풍압 관계
- 파열 밀도, 색 분리, 이어진 풍압 설계와 실패 8건

기술 14 PASS / 0 FAIL, 시각 검수 대기. [보고서](../SHIBUYA_BLACK_FLASH_CLAUDE_V9_REVIEW.md) · [현재 작업](../active/CURRENT_TASK.md#현재-상태)

## 2026-12-02 · CLAUDE-V8 먹물 파열 + 전체 타격 합성

LOCAL_ONLY. Codex 사용량 한도로 Claude가 담당했다(원래 이름 CODEX-V8). 다음을 기록했다.
- 사용자의 CODEX-V7·CLAUDE-V7 비교 피드백
- CODEX-V7 보조 효과가 약했던 실제 값
- 가져온 요소와 제외한 요소
- 적색 세계·접촉광·속도선·풍압 호·해제 섬광·먹물 방울·덩어리 설계
- 9건의 실패와 수정

기술 13 PASS / 0 FAIL, 보존 변경 0, 시각 검수 대기. [보고서](../SHIBUYA_BLACK_FLASH_CLAUDE_V8_REVIEW.md) · [현재 작업](../active/CURRENT_TASK.md#현재-상태)

## 2026-12-02 · CLAUDE-V7 구형 응축 파지직

LOCAL_ONLY. V6 피드백에 대한 Claude의 독립 분석과 구현(CODEX-V7과 별개)이다. 흰 방전 출처, 색감의 원인, 직선 정체성의 한계, 구형 응축·먹물 덩어리·검붉은 이중톤을 기록했다. 기술 22 PASS / 0 FAIL, 시각 검수 대기. [보고서](../SHIBUYA_BLACK_FLASH_CLAUDE_V7_REVIEW.md) · [현재 작업](../active/CURRENT_TASK.md#현재-상태)

## 2026-12-02 · CODEX-V7 입체 파열 재구성

LOCAL_ONLY. CLAUDE-V6 사용자 피드백 원문, Manji Kick·Divergent Fist·팬텀 퍼레이드·애니메이션의 연속 프레임, 흰 심 발생 경로와 독립 비교, 입체 파열·잔흔 제작 및 사용자 검수 대기 상태를 기록했다. GPU 검증 11 PASS, PASS4H 회귀 21 PASS. [보고서](../SHIBUYA_BLACK_FLASH_CODEX_V7_REVIEW.md) · [현재 작업](../active/CURRENT_TASK.md#현재-상태)

## 2026-12-02 · CLAUDE-V6 먹물 검정·가는 파열·먹물 질감

LOCAL_ONLY. V5 사용자 피드백(옅은 검정, 두꺼운 뿌리, 정점 번개·마무리 먹물)과 새 애니메이션 레퍼런스에 따라 V6를 추가했다. 주력 질감 메모와 외부 기술 적용 범위도 기록했다. 기술 24 PASS / 0 FAIL, 시각 검수 대기. [보고서](../SHIBUYA_BLACK_FLASH_CLAUDE_V6_REVIEW.md) · [현재 작업](../active/CURRENT_TASK.md#현재-상태)

## 2026-12-02 · CLAUDE-V5 공간 절개 다발과 다시 그리기

LOCAL_ONLY. V4에 대한 사용자 피드백(과함, 성장형)과 레퍼런스 재분석(D안 승인)에 따라 V3 기반 V5를 추가했다. 기존 판단 정정도 기록했다. 기술 19 PASS / 0 FAIL, 시각 검수 대기. [보고서](../SHIBUYA_BLACK_FLASH_CLAUDE_V5_REVIEW.md) · [현재 작업](../active/CURRENT_TASK.md#현재-상태)

## 2026-12-02 · CLAUDE-V4 파열 시간축 변형

LOCAL_ONLY. 사용자 피드백(파열 개체가 살아 있는 것처럼 변형)에 따라 V4를 독립 후보로 추가했다. 기술 17 PASS / 0 FAIL, 시각 검수 대기. [보고서](../SHIBUYA_BLACK_FLASH_CLAUDE_V4_REVIEW.md) · [현재 작업](../active/CURRENT_TASK.md#현재-상태)

## 2026-12-02 · AI 개발 효율 V1

LOCAL_ONLY. 구현 크기 원칙(Ponytail 선별), `CLAUDE.md`의 `@AGENTS.md` 연동, 읽기 전용 Haiku 서브에이전트 `jjk-explorer`, Advisor 선택 사용 안내, Graphify 공동 사용과 오래됨 상태 기록. 게임 코드·QA·흑섬 상태는 바꾸지 않았다. [도구와 상태](workflows/collaboration.md#ai-개발-효율-도구)

## 2026-11-29 · CLAUDE-V3 정점 강도 개선

LOCAL_ONLY. V2에 대한 사용자 긍정 피드백과 다중 레퍼런스 분석(B안 승인)에 따라 V3를 독립 후보로 추가했다. 적색 정점 유지, 정점 세트 연속 교체, 번개망·정점 잔류 점, 방사 블러·방향성 풍압, 카메라 피드백 비교, 단계별 캡처. 기술 16 PASS / 0 FAIL, 시각 검수 대기. [보고서](../SHIBUYA_BLACK_FLASH_CLAUDE_V3_REVIEW.md) · [현재 작업](../active/CURRENT_TASK.md#현재-상태)

## 2026-11-29 · CLAUDE-V2 Full Composite

LOCAL_ONLY. Full Composite V1에 대한 "전체적으로 심심하다"는 사용자 피드백 뒤, Claude가 L0–L7 전체를 새로 설계했다. 같은 조건에서 A(CLAUDE-V1)·B(Codex Full V1)·C(V2)를 비교할 수 있다. 기술 12 PASS / 0 FAIL, 시각 검수 대기. [보고서](../SHIBUYA_BLACK_FLASH_CLAUDE_V2_FULL_COMPOSITE_REVIEW.md) · [현재 작업](../active/CURRENT_TASK.md#현재-상태)

## 2026-11-29 · Full Composite V1

LOCAL_ONLY. Codex의 연속 모션과 Claude의 굵은 실루엣·화면 충격을 바탕으로 독립 L0–L7 합성을 추가했다. 사용자 방향 피드백을 기록했고, 새 후보는 기술 9 PASS 및 시각 검수 대기다. [비교 QA](../SHIBUYA_BLACK_FLASH_FULL_COMPOSITE_V1_REVIEW.md) · [표현 의도](vfx/visual-direction.md#2026-11-29-후보-피드백) · [현재 작업](../active/CURRENT_TASK.md#현재-상태)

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
- `docs/SHIBUYA_BLACK_FLASH_CLAUDE_V1_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_CLAUDE_V2_FULL_COMPOSITE_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_CLAUDE_V3_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_CLAUDE_V4_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_CLAUDE_V5_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_CLAUDE_V6_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_CLAUDE_V7_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_CLAUDE_V8_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_CLAUDE_V9_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_CLAUDE_V10_DELAYED_IMPACT_REVIEW.md`
- `docs/SHIBUYA_BLACK_FLASH_CLAUDE_V11_HOLLOW_ANALYSIS.md`
- `docs/SHIBUYA_BLACK_FLASH_CLAUDE_V12_CENTER_EMISSION_ANALYSIS.md`

## 2026-11-29 · AI 임시 작업 파일 원칙

사용자 지침으로 대용량 임시 파일과 임시 Unity 프로젝트의 C 드라이브 생성 금지, Claude 임시 경로 `D:\JJK_game\_local_refs\claude\`(Git 제외), 프로젝트 전체 복제의 사전 승인, 완료 후 경로·용량 보고, 승인 없는 삭제 금지를 공통 원칙으로 정했다. [협업 방식](workflows/collaboration.md#임시-작업-파일과-디스크) · [AGENTS](../../AGENTS.md#ai-임시-작업-파일)

## 2026-11-29 · 흑섬 CLAUDE-V1 독립 후보

- LOCAL_ONLY. Claude가 팬텀 퍼레이드의 이타도리·나나미·고죠·마히토와 로블록스 흑섬 8개 구간을 연속 프레임으로 다시 분석했다. 기존 C/F와 비교할 독립 L7 후보 CLAUDE-V1과 분리 L0 토글을 새 Editor 폴더·메뉴로 추가했다. 기술 11 PASS / 0 FAIL, 사용자 시각 검수 대기. 기존 A–F·G·P-CT·REV1·잠금값은 해시 대조로 불변이다. [보고서](../SHIBUYA_BLACK_FLASH_CLAUDE_V1_REVIEW.md) · [흑섬 현황](vfx/black-flash.md) · [연구 이력](vfx/black-flash-history.md#실패와-교훈)
- 사용자 Editor가 같은 프로젝트를 열고 있으면 스크래치 사본에서 배치 컴파일·렌더한 뒤 검증된 파일만 새 폴더로 옮겼다. [Unity 검증 절차](../workflows/UNITY_VALIDATION.md#editor가-열려-있을-때)

## 2026-11-28 · PASS4H L7 모션·합성 프리뷰 및 Unity 협업 원칙

- LOCAL_ONLY. MOTION-REFINED 및 L1 접촉광·L5 연무 프리뷰를 추가했다. 변경 영역 6 PASS, 보조 효과 최종 조정 3 PASS. 사용자 시각 검수 대기. [QA 원본](../SHIBUYA_BLACK_FLASH_L7_MOTION_REFINEMENT_REVIEW.md) · [현재 작업](../active/CURRENT_TASK.md#현재-상태)
- 사용자 지침에 따라 Unity 작업의 명령어 우선순위와 Computer Use의 명시적 사전 승인 요건을 기록했다. [협업 방식](workflows/collaboration.md#unity-작업과-pc-사용) · [AGENTS](../../AGENTS.md#unity-검증-전에)

## 2026-11-28 · VFX 움직임 레퍼런스 분석

[기술 조사 원본](../references/PHANTOM_PARADE_TECH_RESEARCH.md#vfx-레퍼런스-움직임-분석과-공개-skill)에 공개 Skill 출처와 동일 흑섬 구간의 프레임 대조를 추가했다. [VFX 방향](../design/VFX_DIRECTION.md#움직임-레퍼런스-분석-후보)에 표식이 유지되는 움직임과 다른 윤곽의 출현을 구분하는 선택적 작업 원칙을 연결했다. 이번 지식 갱신과 원본 영상·QA는 로컬 범위다. 원속도 직접 감상, Unity 구현 검증과 시각 승인 변경은 없었다.

## 2026-11-28 · 팬텀 퍼레이드 기술 적용성 재검토

[게임 비전](../design/GAME_VISION.md)에 사용자가 강조한 술식·전투 참고 우선순위와 신규 제안 결정 원칙을 반영했다. [흑섬 현황](vfx/black-flash.md)에 전체 품질에 대한 사용자 피드백과 후속 비교 경로를 추가했다. [기술 원본](../references/PHANTOM_PARADE_TECH_RESEARCH.md#2026-11-28-적용성-재검토)은 NovaShader 태그 소스, 현재 Unity 코드, 로컬 QA 캡처를 대조한다. [캐릭터 조사](../PHANTOM_PARADE_REFERENCE.md)의 새 게임플레이 아이디어는 `PROPOSAL`이다. 런타임 도입, 새 Unity 검증, 승인값 변경은 수행하지 않았다. 이 기록과 이번 분석은 로컬 문서 변경이다.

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
