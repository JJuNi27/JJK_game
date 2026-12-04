# CURRENT TASK — 흑섬 외형 연구 종료 · 다음 작업 미정

## 현재 상태

2026-12-04 KST · **흑섬 VFX 외형 연구 공식 종료 (CLOSED).** 사용자 최종 검수: D3 선택, 연결 윤곽 OFF 유지, 전체 만족, "여기서 끝내자 이제".
- 승인: `CLAUDE-V12 최종 프리셋 + Impact Frame D3`, 외형·QA 연출 범위 **USER VERIFIED**(2026-12-05 체크포인트에 저장). D3 67ms · 감속 150ms · Same · Stagger · 연결 윤곽 OFF. [값·해시·범위](../locked/USER_VERIFIED_SETTINGS.md)
- **다시 열지 않는 항목:** V12의 길어진 흰 화면, D2의 두 판단(회색 두 번째 컷·공격자 검은 면), D3의 ①~③(D3 선택, 윤곽 OFF, 교복 반전 수용). 아래 이력의 "남은 판단·검수 대기" 문구는 당시 기록이다.
- **미완료 작업(시작 전, 각각 사용자 승인 필요):**
  1. 실제 전투 통합 (현재 REV1)
  2. 흑섬 전용 SFX (현재 임시 합성음)
  3. GPU 시간·메모리 측정과 최적화 (2배 합성)
  4. 런타임 검증 (실전 카메라·애니메이션·알파 클립·연속 발생)
  5. 광과민 안전성 검토 (연속 세기 1.0)
  6. 연결 윤곽 패스의 흑섬 버퍼 형식 의존 분리 (다른 술식에 쓸 때)
- **Git 체크포인트:** 2026-12-05 사용자가 저장·commit·push를 승인했다. 이 문서를 포함한 커밋이며 SHA는 Git 이력에서 확인한다. 아래 이력과 보고서의 LOCAL_ONLY·미커밋 표기는 당시 기록이다. 계속 로컬에만 있는 것은 QA 영상·로그(`unity/Logs/`), `_local_refs/`, `LocalModels`, `.blend` 원본, 과거 비교·조사 도구다. [저장 범위·제외 자료](../handoffs/JJK_BLACK_FLASH_FINAL_CHECKPOINT.md)
- **2026-12-05 Knowledge System 최종 감사:** 문서만 보완했다(게임 코드·에셋 변경과 Unity 실행 없음). 옛 방향 문서의 표시, 참고 대상 표, [개발 로드맵](../wiki/development-roadmap.md), 도구 상태, Graphify 대조, 복원 평가 V3. 사용자가 결과를 수용하고 저장·commit·push를 승인했다(이 문장을 포함한 커밋). **흑섬 이후 개발 순서는 새 ChatGPT에서 논의한다.** [사용자 결정](../wiki/development-roadmap.md#2026-12-05-사용자-결정). 이 감사로 Knowledge System 정비를 마쳤고, 독립 새 세션 복원 시험은 하지 않았다.
- **별도 미해결:** `unity/ProjectSettings/ProjectSettings.asset`의 `organizationId` 값이 공개 저장소에 노출되는 것이 적절한지 검토한다. 이전 커밋부터 추적 중이며 이번에 변경하지 않았다.
- **작업 위치와 이유:** 브랜치 `feat/shibuya-combat-mvp`. 시부야 1:1 공통 전투 MVP에서 흑섬 외형 연구를 마치고 저장·인계했다. 새 개발 작업은 시작하지 않았다.
- **다음 후보(미정, 사용자 선택):** 승인 흑섬의 실제 전투 통합 설계, 전용 SFX, 전투 쪽 과제(AI 개선, 특수 방어·술식 중화 설계, Zone 연출). 새 흑섬 외형 연구는 사용자가 요청할 때만 한다.

## 후보 이력과 비교 기준

아래는 각 날짜 당시의 기록이다. "최신", "검수 대기", "다음 작업" 표기는 위 현재 상태로 대체됐다.

2026-12-04 KST · 직전 작업 **Impact Frame D3 + 흑섬 마무리 후보 / 위 최종 검수에서 승인**. 실제 전투는 REV1이며 통합하지 않았다.
- 사용자 D2 검수: 점무늬 제거는 좋으나 공격자가 검은 면처럼 보여 C보다 덜 깔끔. "C의 깔끔함 + D 계열의 만화풍 임팩트감", 선 위주, 역할 구분, 67ms. 흑섬 본체는 "이미 충분히 좋아졌다", 마무리 단계 희망.
- D3: 공격자 흰 선화 + 검은 피격자(D2와 극성 반대), 연속 세기 1.0. 본체는 바꾸지 않았고 컷 직후 연결 윤곽은 선택 항목(기본 끔). 35 PASS / 0 FAIL, 기존 후보 0px. 이 조합에는 V9 흰 반전이 나오지 않는다.
- 남은 판단: ① D3와 C 중 체감(게임 카메라에서는 C가 더 묵직함) ② 연결 윤곽(선택, 기본 끔)을 켤지 ③ 고죠 교복 흰색 반전 허용 여부. [근거·영상](../SHIBUYA_IMPACT_FRAME_V1_REVIEW.md#11-d3-마무리-후보)

2026-12-04 KST · 직전 작업 **Impact Frame D2 / 사용자 검수 완료(점무늬 제거 긍정, 공격자 검은 면 개선 요청)**. 실제 전투는 REV1이며 통합하지 않았다.
- 사용자 선택: C 선호, D 방향은 좋으나 점무늬가 인위적, 점무늬 없는 선·명암 희망, **67ms**, 고죠 적용도 괜찮음.
- D2: 순흑·순백 두 면, 검은 면 위 흰 선, 공격자 역광 + 흰 외곽 띠, 2배 합성, 67ms. A~E는 0px 그대로. 18 PASS / 0 FAIL.
- 남은 판단: ① 연속 두 번째 컷이 세기 0.8이라 회색으로 비침 ② 공격자가 C에 가까움. [근거·영상](../SHIBUYA_IMPACT_FRAME_V1_REVIEW.md#10-d2-후속)

2026-12-04 KST · 직전 작업 **JJK Impact Frame System V1 / 사용자 검수 완료(C 선호, D 점무늬 개선 요청, 67ms 선택)**. 실제 전투는 REV1이며 통합하지 않았다.
- 사용자 피드백: V12 최종 프리셋의 검붉은 흑섬은 좋지만 흰 화면은 타격 장면이 사라져 붕 뜬다. 주먹·발이 적중한 그 장면이 내부 명암·윤곽이 살아 있는 만화풍 흑백 컷이 되기를 원하고, 캐릭터 공용 시스템을 원한다.
- 구현: 공용 `ImpactFrameProfile`·`ImpactFrameRenderer`·`Hidden/JJK/ImpactFrame`(캐릭터 버퍼 + 전체 화면 합성, URP 렌더러 에셋 불변). 후보 A V12 · B 백색 개선 · C 실루엣 · **D 만화풍** · E 선택 색상, D 17/33/50/67ms. 지속시간은 실제 시간 기준이다.
- 기술 22 PASS / 0 FAIL. 기능 OFF는 V12 최종과 0px. Gojo 스킨드 모델 펀치·킥(검수용 자세)도 확인했다. 게임 카메라 근사에서 캐릭터가 작고 겹친 경계가 약한 점이 남았다. [보고서](../SHIBUYA_IMPACT_FRAME_V1_REVIEW.md)

2026-12-04 KST · 직전 작업 **CLAUDE-V12 최종 프리셋 / LOCAL_ONLY 독립 QA / 최종 조합 사용자 검수 대기 (흰 화면은 Impact Frame V1에서 대체 시험)**. 실제 전투는 REV1이며 통합하지 않았다.
- 사용자 선택(비교 영상 직접 검수): 외형 E, 감속 150ms, VFX Same, 교체 Stagger, 연속 E. "지금 딱 좋은 듯?" 다만 이펙트가 빨라 A~E 차이는 크게 체감되지 않는다고 했다. 개별 설정의 긍정 평가이며 **최종 조합은 미검수, USER VERIFIED 아님**.
- 구성: 별도 에셋 `흑섬 CLAUDE-V12 최종 프리셋.asset`(QA 에셋과 감속 길이·VFX 추종만 다름). V13이나 외형 재설계는 하지 않는다.
- 기술 22 PASS / 0 FAIL. Same으로 접촉 흰 화면이 약 33→100ms, 균열망 소멸 356→428ms. [검증·영상](../SHIBUYA_BLACK_FLASH_CLAUDE_V12_IMMEDIATE_IMPACT_REVIEW.md#11-사용자-검수-결과와-최종-프리셋)
- 다음 판단: 최종 3개 영상 검수, 길어진 흰 화면 유지 여부.

2026-12-04 KST · 직전 작업 **CLAUDE-V12 즉시 작렬·순간 감속·검붉은 주력 응집 / LOCAL_ONLY 독립 QA / 사용자가 비교 검수 완료(위 선택)**. 실제 전투는 REV1이다.
- 근거: Claude V12 정정 분석과 Codex 독립 분석(`_local_refs/codex/blackflash-independent-20261204/MOTION_SPEC.md`). 동의·반박 정리는 [보고서 §2](../SHIBUYA_BLACK_FLASH_CLAUDE_V12_IMMEDIATE_IMPACT_REVIEW.md#2-claude와-codex-분석-비교)에 있다. 감속 근거는 Codex 판독(자세는 멈추지 않고 느리게 풀림)이 더 정확했다. Variation 근거는 Codex 쪽으로 정정했다.
- 구현: 세 시계(실제·자세·VFX). 적중 순간 자세만 최저 0.28배로 감속하고 0이 되지 않는다. 전역 `Time.timeScale`은 쓰지 않는다. 중심은 검은 구 없이 깊이가 다른 중형 파열 6개의 교차와 붉은 틈으로 만들었다. 67ms 실루엣 유지(엇갈림·동시·연속 비교) 중에도 방출·굵기·끝 윤곽은 계속 움직인다. 외곽 독립 재점화를 넣었다. 후행 균열망은 피격자를 따라가는 별도 층이고, V10 미세 주력은 타격점에 남는다.
- 후보: A V9 즉시 · B 감속 200ms만 · C 중심 교차만 · D C+균열망 · **E B+D**. 시간 비교 150/250ms, VFX 절반·같은 배율 감속. 형태 비교 동시·연속.
- 기술 21 PASS / 0 FAIL (`run-01-checks-02`). `run-01`의 2 FAIL은 그림 교체 판정식 결함이었고 수정했다. 적중 +0.5ms에 VFX·모의 피해·소리가 동시에 시작한다. 자세 누적 지연은 150/200/250ms에서 72/99/125ms다. [검증·측정](../SHIBUYA_BLACK_FLASH_CLAUDE_V12_IMMEDIATE_IMPACT_REVIEW.md#6-기술-검증과-측정)
- 남은 위험: 게임 카메라에서는 공격자 몸이 중심 교차를 가려 차이가 작다. 균열망은 게임 카메라 거리에서 작다. 실전 적용 시 판정·화면 불일치 검토가 필요하다. Variation은 보류. [검수 방법](../SHIBUYA_BLACK_FLASH_CLAUDE_V12_IMMEDIATE_IMPACT_REVIEW.md#7-검수-방법)

2026-12-04 KST · 최신 작업 **V12 재분석 + 사용자 정정 반영 / 분석만 / P1~P4 구현 보류(Codex 독립 분석과 비교 후 결정)**. 실제 전투는 REV1이다.
- 사용자 결정(2026-12-04): **300ms 지연 폭발 철회.** 타격과 동시에 흑섬이 발생하고 그 순간 약 150~300ms 동안 세상이 느려지는 연출로 간다. 완전 정적 멈춤과 정점 표시 정지 60ms는 제외한다. 67ms 형태 유지와 이펙트 전체 정지는 구분한다. 미세 주력의 즉시 구조 활용은 나중에 함께 검토한다. [정정·추가 판독](../SHIBUYA_BLACK_FLASH_CLAUDE_V12_CENTER_EMISSION_ANALYSIS.md#9-2026-12-04-사용자-정정과-추가-판독)
- 추가 판독: 폭발 뒤 균열망은 **실제 수축이 아니라** 바깥 획이 제자리에서 사라진 뒤 몸 위에 새로 나타나는 별도 층이다. 레퍼런스는 그림을 2프레임씩 유지하지만 이펙트 전체가 멈추는 구간은 흰 화면 외에 없다. 공격자 자세가 흑섬 중 약 133ms 거의 유지되는 장면은 있으나 카메라 때문에 불확실하다.
- 사용자 새 가설: 중심은 검은 구가 아니라 검붉은 파열이 파지직하게 채운다. 안쪽에서 형성된 뒤 바깥으로 방출된다. 변형은 과하면 정체성이 깨진다.
- Claude 판정: 가설 1은 맞다. 단, 연속 떨림이 아니라 67ms 그림 교체다. 가설 2는 절반만 맞다. 새 영상의 "중심 먼저"는 평타 공용 층이고, 흑섬은 첫 프레임이 최대이며 정점 뒤 맞은 몸 위에 별도 균열망이 남는다. 변형은 제한 세트를 권한다. [보고서](../SHIBUYA_BLACK_FLASH_CLAUDE_V12_CENTER_EMISSION_ANALYSIS.md)
- 다음 후보 제안(전제 수정, 미구현) P1 몸 균열망(별도 층) · P2 살아 있는 중심 · P3 조합 · P4 변형 4종. [제안](../SHIBUYA_BLACK_FLASH_CLAUDE_V12_CENTER_EMISSION_ANALYSIS.md#7-다음-비교-후보-제안-승인-전-미구현)

2026-12-04 KST · 직전 작업 **CLAUDE-V11 "속이 빈 느낌" 원인 분석 / LOCAL_ONLY / 사용자 시각 검수 대기**. 실제 전투는 REV1이다.
- 사용자 결정(V10 검수, **300ms는 V12 뒤 철회**): 미세 주력(F)은 유지, 폭발 지연 기본값은 ~~300ms~~ (500ms는 너무 늦고 150ms도 괜찮음). 정지는 판정이 아닌 연출·표시 차원에서 먼저 검토한다.
- 분석 결론(Claude 해석): 1순위 덩어리가 눈에 남는 시간 부족, 2순위 타격점 중심의 빈자리, 3순위 획 사이 빨강 부족. 작은 조각의 수는 정점에서 주원인이 아니다. [근거](../SHIBUYA_BLACK_FLASH_CLAUDE_V11_HOLLOW_ANALYSIS.md#4-원인-우선순위)
- 후보: A 기준(V9+300ms+미세 주력) · B 중심 채움 · C 정점 표시 정지 · D 작은 조각 줄이기 · E 조합. 기술 21 PASS / 0 FAIL, 보존 변경 0. [검수 순서](../SHIBUYA_BLACK_FLASH_CLAUDE_V11_HOLLOW_ANALYSIS.md#7-검수-순서)
- 다음 판단: B·C·E 중 방향, 획 사이를 빨강으로 채우는 새 합성 버전 여부. [수정 방향](../SHIBUYA_BLACK_FLASH_CLAUDE_V11_HOLLOW_ANALYSIS.md#6-수정-방향-제안)

Unity 메뉴 `JJK Game/시부야 PASS4H/흑섬 CLAUDE-V11 속 채움 원인 비교`.

2026-12-04 KST · 독립 QA 후보 **CLAUDE-V10 Delayed Impact / LOCAL_ONLY / 사용자가 F와 300ms 방향 선택** (CLAUDE-V11의 시간 기준). 실제 전투는 REV1이다. 사용자 아이디어("적중 → 0.5초 스탑 → 데미지와 흑섬 사운드와 흑섬 이펙트 동시에 펑!")를 V9 외형 그대로 시험한다.
- 후보: A V9 즉시 · B Timing QA · C 150ms · D 300ms · **E 500ms(사용자 제안)** · F 500ms + 미세 주력
- Timing QA는 이미 밀려난 피격 자세를 폭발과 겹쳐 65ms 멈췄다. V10은 주먹이 닿은 순간에서 멈춘다.
- 기술 21 PASS / 0 FAIL, 보존 변경 0. 흑섬 소리는 임시 합성음이다. Claude는 직접 들을 수 없어 파형으로만 확인했다. [영상과 검수 순서](../SHIBUYA_BLACK_FLASH_CLAUDE_V10_DELAYED_IMPACT_REVIEW.md#5-비교-영상)
- 다음 판단: 정지 길이, 완전 정적과 미세 주력. 실제 전투 적용과 파열 외형 개선은 별도 승인 작업이다. [전투 영향](../SHIBUYA_BLACK_FLASH_CLAUDE_V10_DELAYED_IMPACT_REVIEW.md#7-실제-전투에-넣을-때) · [파열 제안](../SHIBUYA_BLACK_FLASH_CLAUDE_V10_DELAYED_IMPACT_REVIEW.md#8-검붉은-파열-재분석-이번-외형은-v9-유지)

Unity 메뉴 `JJK Game/시부야 PASS4H/흑섬 CLAUDE-V10 지연 폭발 비교`. 아래 Timing QA 항목은 직전 단계의 기록이다.

2026-12-04 KST · **V9 Timing QA 사용자 시각 검수 불합격 · 후속 독립 재분석은 위 CLAUDE-V10에서 진행**. 사용자는 직접 검수한 결과 기존 V9 대비 타격감과 타이밍 개선을 체감하기 어려웠고, V9의 검붉은 파열 표현에도 다시 아쉬움을 느꼈다고 했다. Timing은 독립 QA 후보이며 실제 전투는 REV1을 사용한다. [사용자 직접 검수](../SHIBUYA_BLACK_FLASH_V9_TIMING_REVIEW.md#2026-12-04-사용자-직접-검수)

- 비교군 C에는 V9 정점·풍압, 공격자·피격자 접촉 자세 유지 65ms, 약 1초까지의 간헐적 후속 방전이 있다. VFX와 풍압은 자체 시계로 진행한다. 당시의 기본 제안이며 다음 독립 후보의 표현과 시간은 재분석한다.
- **CODEX VALIDATED(기술)** · GPU 16 PASS, 기존 회귀 21건 통과. 첫 실행의 신규 연속 자세 채집 실패 1건과 후속 재검사 2건 통과를 보존한다. 약 389ms 간격의 연속 적중 기록을 사용했다. 실제 경기 성능과 청취 평가는 미검증이다. [검증과 한계](../SHIBUYA_BLACK_FLASH_V9_TIMING_REVIEW.md#검증과-한계)
- 다음 작업은 Claude Code에서 `/jjk-vfx-craft`를 활용해 타격감·타이밍과 검붉은 파열을 각각 재분석하고 독립 후보를 구현하는 것이다. 기존 V9와 Timing은 비교 기준으로 사용한다. [공용 제작 절차](../wiki/vfx/craft-workflow.md) · [체크포인트와 로컬 자료](../handoffs/JJK_KNOWLEDGE_SYSTEM_V2_CHECKPOINT.md)

2026-12-03 KST · Timing 검수의 외형 기준 **CLAUDE-V9**. 당시 외형에는 긍정 평가가 있었으며 12-04 재검수에서 검붉은 파열에 대한 아쉬움이 다시 제기됐다. CLAUDE-V8 기반이며 개선 단계 1은 V8과 픽셀 동일하다. [최신 사용자 판단](#현재-상태)
- 큰 획 사이를 중형 파열 조각과 이음 균열로 채움
- 어두운 적색 배경과 덮어 칠하는 적색 띠로 검붉은 몸체 분리
- 파열의 방향·시각에서 나온 풍압, 풍압 앞면이 닿을 때 밀리는 파편

기술 14 PASS / 0 FAIL. 남은 판단: 133ms 방사형 인상, 측면 풍압 갈래, 정점 획 수. Unity 메뉴 `JJK Game/시부야 PASS4H/흑섬 CLAUDE-V9 비교`. [영상·판단·조절](../SHIBUYA_BLACK_FLASH_CLAUDE_V9_REVIEW.md#5-비교-결과)

2026-12-02 KST · 독립 QA 후보 **CLAUDE-V8 / LOCAL_ONLY / 사용자 시각 검수 대기** (CLAUDE-V9의 기반이자 비교 기준). Codex 사용량 한도로 Claude가 담당했으며, 원래 이름은 CODEX-V8이다. 기반은 사용자가 선호한 CODEX-V7 검붉은 먹물 파열이다(개선 단계 1 = CODEX-V7과 픽셀 동일). 여기에 다음을 단계적으로 더했다.
- 화면 전체 검붉은 적색 세계와 반전 뒤까지 남는 흰 접촉광
- 가는 속도선, 부분 풍압 호, 적색 해제 섬광
- 먹물 방울과 중심 먹물 덩어리

효과 단독 점유는 CODEX-V7의 약 2.5배이고, 붉은 화소는 CLAUDE-V7의 약 40%다. 기술 13 PASS / 0 FAIL, 보존 변경 0. 남은 판단: 해제 섬광 크기, 속도선·풍압 호의 만화적 인상, 작은 방울의 붉은 테. [실행·영상·판단](../SHIBUYA_BLACK_FLASH_CLAUDE_V8_REVIEW.md#8-검수-방법과-결과물)

아래 CODEX-V7·CLAUDE-V7은 CLAUDE-V8의 비교 기준이다.

2026-12-02 KST · PASS4H 독립 QA 후보 **CODEX-V7 / LOCAL_ONLY / 사용자 시각 검수 대기**. V6의 큰 직선과 비슷한 개시 실루엣에 대한 사용자 피드백을 바탕으로, 크게 휘는 입체 주획과 타격점 주변의 독립 점화, 선명한 붉은 윤곽과 먹물 잔흔을 제작했다. V7 흰 심은 기본 끔이며 V6·V7의 흰 심 비교가 가능하다. GPU 검증 11 PASS, 기존 PASS4H 회귀 21 PASS. 실제 전투는 REV1을 사용한다. [피드백·실행·검수 자료](../SHIBUYA_BLACK_FLASH_CODEX_V7_REVIEW.md)

같은 날 독립 후보 **CLAUDE-V7 / LOCAL_ONLY / 사용자 시각 검수 대기**도 추가했다. V6의 긴 직선 다발 대신 타격점 3D 구 안의 짧은 지그재그 검붉은 덩굴, 어두운 먹물 덩어리, 굽은 번개 2–3개로 구성을 바꿨다. 흰 심 방전 제거(L7 중심 파지직 발광선이 출처), 분홍이 빠진 어두운 검붉은 이중톤도 적용했다. 기술 22 PASS / 0 FAIL. 남은 판단: 빨강 우세로 인한 붉은 네온 인상, 검은 덩어리감. [실행·영상·판단](../SHIBUYA_BLACK_FLASH_CLAUDE_V7_REVIEW.md#7-검수-방법과-결과물)

아래 CLAUDE-V6는 CODEX-V7·CLAUDE-V7의 비교 기준이다.

2026-12-02 KST · 시부야 1:1 공통 전투 MVP의 PASS4H. 독립 QA 후보 CLAUDE-V6를 V5와 같은 조건의 사용자 원속도 검수에 올렸다.

- 사용자는 V5를 이전보다 많이 괜찮아졌다고 평가했고, 검정이 옅고 파열이 두꺼운 뿌리 같으며 끝은 먹물·주력처럼 흐려야 한다고 했다. V6는 V5 구조를 유지하고 짙은 먹물 검정(몸체 sRGB 29.6→약 10), 가는 파열(평균 폭 47%), 먹물 질감(거친 윤곽·끝 흐트러짐·가장자리부터 깎이는 소멸·0.2초 잔흔)을 더했다. 기술 24 PASS / 0 FAIL, **사용자 시각 검수 대기**. [실행·영상](../SHIBUYA_BLACK_FLASH_CLAUDE_V6_REVIEW.md#6-단계별-비교와-결과물)
- 다음 판단: 정점은 번개, 마무리는 먹물로 읽히는지, 두께 정도, 원거리에서 먹물 질감의 가독성, 정점 흰 심 추가 여부. [남은 차이](../SHIBUYA_BLACK_FLASH_CLAUDE_V6_REVIEW.md#9-남은-차이와-미검증)

아래 V5 항목은 직전 단계이며 비교 기준으로 보존한다.

2026-12-02 KST · 직전 단계. CLAUDE-V5를 V3·V4와 같은 조건의 사용자 원속도 검수에 올렸다.

- 사용자는 V4를 과하다고 판단했다(파열이 나뭇가지·촉수처럼 자람). 재분석 D안 승인에 따라 V5는 V3 기반이다. 방향 다발 3개의 슬롯에서 같은 파열이 67–133ms 유지되며 윤곽이 다시 그려지고, 슬롯마다 엇갈려 교체된다. 흰 압력은 타격 방향의 부드러운 원뿔층과 초승달 띠다. 기술 19 PASS / 0 FAIL, **사용자 시각 검수 대기**. [실행·영상](../SHIBUYA_BLACK_FLASH_CLAUDE_V5_REVIEW.md#검수-방법)
- 다음 판단: 1배속에서 "같은 파열이 불규칙하게 다시 그려짐"으로 읽히는지, 공간 절개 인상, 흰 압력층의 세기, 66ms 첫 포즈의 대칭감. [남은 차이](../SHIBUYA_BLACK_FLASH_CLAUDE_V5_REVIEW.md#남은-차이와-미검증)

아래 V4 항목은 직전 단계이며 사용자는 과하다고 판단했다. 비교 기준으로 보존한다.

2026-12-02 KST · 직전 단계. CLAUDE-V4를 V3·V2·Codex Full V1과 같은 조건의 사용자 원속도 검수에 올렸다.

- 사용자 피드백: 파열이 새 도형처럼 뜨는 대신 같은 개체가 살아 있는 것처럼 변형돼야 한다. V4는 파열 8개가 압축 → 늘어남 → 갈라짐 → 분기 → 붕괴를 같은 골격으로 거친다. 흰 압력은 수축 쐐기·방향 다발·전단 호로 바꿨다. 기술 17 PASS / 0 FAIL, **사용자 시각 검수 대기**. [실행·영상·단계 비교](../SHIBUYA_BLACK_FLASH_CLAUDE_V4_REVIEW.md#검수-방법)
- 다음 판단: 1배속에서 "같은 파열의 변형"으로 읽히는지, 가지가 나뭇가지처럼 보이는지, 300ms 이후 붉음·가림이 과한지, 흰 압력. [남은 한계](../SHIBUYA_BLACK_FLASH_CLAUDE_V4_REVIEW.md#남은-한계)

아래 V3 항목은 직전 단계 상태이며 비교 기준으로 유지한다.

2026-11-29 KST · 직전 단계. CLAUDE-V3를 CLAUDE-V2와 비교하도록 올렸다.

- 사용자는 V2를 "거의 다 좋아졌다, 아직 조금 부족하다"고 평가했다. V3는 다중 레퍼런스 분석의 B안이다: 적색 정점 유지(약 67–250ms), 정점 세트 4개의 67ms 교체, 붉은 번개망·정점 잔류 점, 강화된 방사 블러·방향성 풍압, 비교용 카메라 피드백. 기술 16 PASS / 0 FAIL, 사용자 시각 검수 대기. [실행·영상·단계 비교](../SHIBUYA_BLACK_FLASH_CLAUDE_V3_REVIEW.md#검수-방법)
- 다음 판단: V2 대비 정점의 강렬함, 개선 단계별 효과, 임팩트 프레임 방식(잉크/백지/흑백), 카메라 피드백 유무, 화면 점유와 상대 가독성. [남은 문제](../SHIBUYA_BLACK_FLASH_CLAUDE_V3_REVIEW.md#남은-문제)

아래 V2 항목은 직전 단계 상태이며 비교 기준으로 유지한다.

- CLAUDE-V2는 한 적중을 펑 → 붙음 → 교체 → 방출 → 재점화 → 잔류로 나눈다. 레퍼런스의 실제 시간에 맞춘 L0–L7 독립 합성이다. 기술 12 PASS / 0 FAIL, 사용자 시각 검수 대기. [실행 메뉴·영상·Inspector](../SHIBUYA_BLACK_FLASH_CLAUDE_V2_FULL_COMPOSITE_REVIEW.md#검수-방법)
- 다음 판단: 도로 1배속의 타격감, L0 저강도·끔에서도 남는 힘, 측면 입체감, 레이어별 선호. 실전 통합은 사용자 결정 전까지 하지 않는다. [미해결](../SHIBUYA_BLACK_FLASH_CLAUDE_V2_FULL_COMPOSITE_REVIEW.md#l-미해결과-검증-범위)

아래 Full Composite V1 관련 항목은 직전 단계의 상태이며 비교군으로 유지한다. 실제 전투 REV1 항목은 그대로 유효하다.

- 실제 전투는 REV1을 사용한다. 독립 QA의 레이어별 임시 PASS와 부분 승인 범위는 [흑섬 현황](../wiki/vfx/black-flash.md)과 [결정 기록](../wiki/decisions/index.md)을 따른다.
- 새 후보는 L0–L7을 서로 다른 시간으로 합성한다. 비교 창의 Codex F·Claude V1 전체·Full Composite와 동일 조건 L7 단독을 1배속에서 볼 수 있다. [실행 메뉴·영상·Inspector](../SHIBUYA_BLACK_FLASH_FULL_COMPOSITE_V1_REVIEW.md#검수-방법)
- CODEX VALIDATED 9 PASS. 다음 판단은 도로 구도의 응축→방출, L0 저강도에서의 타격감, 파편·잔류 방전·연무의 수명이다. 기존 Codex A–F와 Claude V1은 연구 비교군으로 보존한다. [검증·실패 기록](../SHIBUYA_BLACK_FLASH_FULL_COMPOSITE_V1_REVIEW.md#gpu-검증과-실패-기록) · [연구 이력](../wiki/vfx/black-flash-history.md)

이후부터는 과거 체크포인트 기록이다. 작업 위치가 바뀌면 위 현재 상태 구간을 교체한다.

## PASS4H WIP 체크포인트 보존 범위 (2026-11-02)

**시각적 최종 승인 아님. 실제 전투는 REV1 유지.** A/B/C, BASE/T/S/TS 및 새 L2/L3는 독립 QA 시제품이며 실제 전투를 대체하지 않았다. 새 L2/L3의 기술 검증은 단일3 PASS/0 FAIL/0 SKIP이고 시각 품질은 USER VERIFIED가 아니다.

저장 범위·전체 파일 목록·제외 자료는 [PASS4H WIP 체크포인트 기록](../SHIBUYA_PASS4H_WIP_CHECKPOINT.md)과 최신 [L2/L3 검증 보고서](../SHIBUYA_BLACK_FLASH_ART_DIRECTED_CORE_REVIEW.md)에서 확인한다. QA 원본/레퍼런스/사용자 `.slnx`는 로컬 보존하며, 기존 잠금값·전투 규칙·Gojo 자산은 변경하지 않는다. 아래 LOCAL UNCOMMITTED·commit 미수행 표기는 각 작업 당시의 이력이다. 다음 단계는 별도 통합 인수인계 문서 정리이며 새 구현을 시작하지 않는다.

## 최신 — Visual R&D 시제품 비교 / 사용자 판단 대기 (2026-11-01)

**LOCAL UNCOMMITTED / 기술 CODEX VALIDATED / USER VERIFIED 대기.** 정식 REV1은 그대로 두고 A(입체 파열면)/B(자체 먹물 flipbook)/C(굽힌 다층+3D 조각)를 Editor QA 도구에서 비교하도록 구현했다. 단순 REV2 승격이나 기본 VFX 교체가 아니다.

`docs/SHIBUYA_BLACK_FLASH_VISUAL_RND.md`에 원본 연속 변화·반례·분석 한계·제작 방식·실패/촬영 이력을 기록했다. 최종 최신 고유5 PASS는5회 케이스별 최신 집계다. 최종 영상 `unity/Logs/ShibuyaBlackFlashVisualRndQA/20261101/evidence-final/`: 원속도/0.5/0.25배속 비교와 정면/측면/45도/회전, 설명 없는 P/Q/R. 영상 직접 시청의 주관적 인상과 독립 심사는 사용자 검수로 남긴다.

Play → **JJK Game/시부야 PASS4H/흑섬 시각 R&D**. 실제 피해·주력·Zone은 발생하지 않는다. A/B/C 중 최종안을 자동 선택하지 않고 피드백을 기다린다. 기존 REV1/프로필/미커밋 작업/`.slnx`/QA는 보호하며 Git staging/commit/push와 후속 PASS는 진행하지 않는다. 아래는 이전 구현 이력이다.

## 최신 — PASS4H.0 VISUAL REV1 / 사용자 시각 재검수 대기 (2026-11-01)

기존 H0를 보존하며 방향성 있는 파열·GPU 가지 성장/교체·독립 잔류를 구현했다. **LOCAL UNCOMMITTED / CODEX VALIDATED(targeted) / USER VERIFIED 대기.** 최신 고유14 PASS/0 FAIL/0 SKIP는 마지막3회 케이스별 최신 집계이며 단일 최종 전체 실행이 아니다. 최초 Geometry FAIL과 수정 전후 캡처를 보존했다. 기존 확률/피해/Zone/전투/카메라/Gojo/F aura/`.slnx`는 그대로다.

상세 `docs/SHIBUYA_PASS4H0_VISUAL_REV1_REVIEW.md`, QA `unity/Logs/ShibuyaPass4H0REV1QA/20261101/evidence-final/`. 같은 시드 PNG·실제 피해 A/B·원속도60/30fps 영상이 있다. 정면 가림과 약한 검은 면, 기하학적 가지/연기 경계는 남아 최종 시각 품질은 사용자 판단이다.

Play → **JJK Game/시부야 PASS4H/흑섬 VFX 미리보기 (무피해)** 또는 기존 PASS4G 검수창의 QA 흑섬 허용 후 실제 적중으로 검수한다. H1 및 추가 자동 polish는 시작하지 않고 피드백을 기다린다. staging/commit/push 없음. 아래는 이전 H0 상태 이력이다.

## 최신 로컬 — CODEX VALIDATED(targeted) / 사용자 시각 검수 대기 (2026-11-01)

**LOCAL UNCOMMITTED / PENDING USER VISUAL REVIEW**. 브랜치/HEAD `feat/shibuya-combat-mvp` / `891064067834bc26f3a1afc6a37b84bb5e1e79c1` 유지. 아래 설계 준비는 이전 기록이며 이번 H0는 별도 사용자 요청으로 구현 승인됐다.

흑섬 Profile/입체 Geometry/Ink+Light Shader/scene-local 피해 observer/한국어 Inspector/무피해 검수 도구를 추가했다. Match 시작부1줄 부착 외 전투/카메라 런타임은 바꾸지 않는다. 실제 Applied BF 결과만 재생하며 피해·확률·주력·Zone은 그대로다. 숫자OFF·마지막 사망 타격에도 독립적이다. 기존 Scene/Prefab/Data/GUID·Gojo/F aura·`.slnx`·QA를 보존한다.

최신 고유11 PASS/0 FAIL/0 SKIP는6회 실행 집계(신규8+기존 선택3), 단일 전체 성공 아님. 초기화/정리 실패 기록을 보존했다. 보고서 `docs/SHIBUYA_PASS4H0_REVIEW.md`, 원본 XML·최신 집계 `unity/Logs/ShibuyaPass4H0QA/20261101/`, 비교 PNG/원속도 카메라 영상 `evidence-final/`. 프레임 지연·음향/IMGUI 미포함·근접 각진 파열면·연기 질감 한계는 보고서에 남긴다.

Play → **JJK Game/시부야 PASS4H/흑섬 VFX 미리보기 (무피해)**. 실제 피해는 **시부야 PASS4G/공격 등급·반격 검수**에서 QA 흑섬 허용 후 공격. 일반 전투 기본 프로필은 Resources의 `Shibuya Black Flash.asset`다. 사용자 시각 검수를 기다린다.

H0에서 멈춘다. USER VERIFIED 승격/staging/commit/push 금지. 화면 반전·카메라 충격·음향 동기화·특별 등급·Zone 표현은 후속 승인 전 시작하지 않는다. 일반 흑섬마다 짧은 화면 반전이라는 최종 합의는 필수로 유지한다.

## 아래는 이전 레퍼런스 분석 단계

## 최신 완료 — 문서/레퍼런스 분석만 (2026-11-01)

**LOCAL DOCUMENTATION / REFERENCE ANALYZED / IMPLEMENTATION NOT STARTED**. `feat/shibuya-combat-mvp` / HEAD `891064067834bc26f3a1afc6a37b84bb5e1e79c1`. PASS4G는 USER VERIFIED MVP 체크포인트에 저장됐다. 이번 단계에서는 영상 디코드·인접 프레임 분석과 문서 정리만 수행했다. Unity 실행/테스트·새 VFX 코드/Shader/Particle·Scene/Prefab/전투 값 변경·staging/commit/push는 하지 않는다. 기존 `.slnx` 변경과 QA 원본을 보존한다.

### 구현 전에 직접 확인할 로컬 레퍼런스

- `_local_refs/videos/blackflash_refs/로블_흑섬.mp4`:20.467초/30fps. Manji 흑섬 약00:00.9~00:02.7, 반복00:06~00:09.3, Divergent Fist finisher00:09.4~00:15.2. counter00:02.9~00:05.7은 주황 충격/반격 리듬의 보조 참고이며 모두 흑섬으로 간주하지 않는다.
- `_local_refs/videos/blackflash_refs/주팬퍼_흑섬.mp4`:113.733초/30fps. 유지00:00~00:51, 나나미01:05.8~01:14, 고죠01:20.5~01:43, 말미 장발 캐릭터01:47~01:53.3. 영상의 메뉴/소개/긴 암전과 실제 impact를 구분한다. 마지막 캐릭터는 외형상 마히토 추론이며 이름 확인 미완료다.

영상 원본은 보존하고 Git/Assets에 넣지 않는다. 현재 로컬 ignore만 적용돼 있으므로 사용 전 `git check-ignore`를 재확인한다. 상세 관찰/인접 시간/근거 시트/설계 제안은 `docs/design/BLACK_FLASH_VFX.md`, 레퍼런스 정책은 `docs/references/README.md`.

### 확정 방향 / 후속 후보

검은 충돌핵과 굵은 붉은 분기의 입체 silhouette, 강한 흰 접촉광, 공간 압력/왜곡, 검은 연기·붉은 잔광을 조합한다. **일반 흑섬마다 짧은 화면 반전**, 특별 흑섬은 더 강한 Presentation만 선택하며 확률·피해를 자동 변경하지 않는다. 연속 발생마다 월드 VFX/유효 이벤트를 보존하고 화면/카메라/정지의 지속 중첩만 제한한다. 시각 결과는 아직 USER VERIFIED가 아니다.

H0 본체 → H1 화면/카메라/기존소리·hit-stop 동기화 → H2 연속/특별/반격 확장 → H3 Zone 시각 피드백을 제안한다. H0부터 정확한 이벤트 중복 방지·연속 발생 수락은 필수다. 권장 이벤트는 Resolved의 Applied+BlackFlash+실제 양수 감소이며 숫자 표시 옵션과 독립한다. 치명적 타격의 선행 StopCombat, Resolved→HitConfirmed 순서, 시네마틱 우선권과 기존 음향 중복을 다뤄야 한다. 시간·규모·URP 화면층·카메라 영향 범위·Zone 외형은 미확정이다.

**다음 행동은 별도 H0 구현 요청 대기**다. 이번 분석을 근거로 자동 구현/테스트를 시작하지 않는다. 보호값과 기존 PASS4A 미해결18건·QA 실패/폰트/Pipeline 이력은 그대로다.

## 아래는 이전 PASS4G 체크포인트 당시 기록

## 최신 상태 — USER VERIFIED / MVP 수준 (2026-10-31)

사용자가 직접 확인한 범위는 **치명타·흑섬 발동, Zone 진입/스택/버프, 패링 후 반격·흑섬 연계, 데미지 숫자 및 누락 수정 후 기본 콤보의 타격별 출력**이다. 세부 확률 통계·모든 분류 예외·극단적 다단/복수 대상·반격 취소/사망/벽·특수 방어/무하한 전체 회귀·장시간 성능·화면 밖/문구 겹침은 사용자 승인으로 확대하지 않는다. 고급 흑섬/Zone VFX와 캐릭터별 모션·최종 밸런스는 미승인이다.

`feat/shibuya-combat-mvp`의 기준 `ce6626ba6148c34e9ea4b98024a47556f9645854` 다음 PASS4G 체크포인트에 필요한 파일만 선택적으로 commit/push한다. SHA는 Git 이력/완료 보고를 따른다. `unity.slnx` 기존 사용자 변경·QA 원본·로컬 모델/오디오/레퍼런스·캐시는 저장 대상에서 제외하고 보존한다. 새 게임플레이/VFX 작업과 Unity 재검증을 시작하지 않는다. 전체 경로 목록 및 저장 점검은 `docs/SHIBUYA_PASS4G_CHECKPOINT.md`.

G0~G2 최신 고유58 PASS(5회 실행 이력, 마지막27 PASS), G3 최신 고유33 PASS(6회 실행 이력, 기존 회귀 단일14 PASS), 누락 수정 최신 고유13 PASS(최신 PASS 출처6회)를 각각 유지한다. 단일104 PASS로 합산하지 않는다. 최초 FAIL·폰트 경고·Pipeline timeout·PASS4A 미해결18건 보존.

다음 후보는 **흑섬 VFX/Zone 시각 피드백**이며 별도 승인 대기다. 향후 **특수 방어·술식 중화 공통 시스템**은 CURRENT_HANDOFF의 기획 메모를 논의한 뒤 별도 PASS로 진행한다. 무하한·영역전연·간이영역·신카게류 발도·천역모/흑승은 이번 구현 대상이 아니며, 확정 적중과 특수 방어 관통을 혼동하지 않는다.

## 아래는 구현 및 자동 검증 당시 기록

## 최신 수정 — 연속 피해 숫자 누락 (2026-10-31)

**LOCAL UNCOMMITTED / CODEX VALIDATED(targeted) / USER VERIFIED 대기**. HEAD `ce6626ba6148c34e9ea4b98024a47556f9645854`. 실제 HP 감소4/표시1 결함을 재현하고, 등급 commit에 콤보 전체 token 대신 accepted action ID를 전달하도록 `ShibuyaFighter.ResolveHits`를 최소 수정했다. 기본4타4/4, 공중5/5, 이동/등급 혼합/OFF/차단/중복/재시작을 확인했다. 확률·피해 기본값·Zone/반격 데이터·표시 수명/크기/32슬롯은 변경하지 않았다.

추가 최신 고유13 PASS는6회 실행 집계이며 아래33개 당시 결과와 합쳐 단일 전체 성공으로 취급하지 않는다. 원본 실패와 QA 기록을 보존했다. `docs/SHIBUYA_PASS4G3_DELIVERY_REVIEW.md` 및 새 `unity/Logs/ShibuyaPass4G3DeliveryQA/20261031-missing-numbers/` 참고. 일반4클릭/W어퍼컷→Space→공중3클릭과 숫자ON/OFF를 직접 재검수한다. 기존 미커밋 작업과 사용자 자산 보존, staging/commit/push/추가 PASS 없음.

## 아래는 최초 PASS4G.3 검증 당시 기록

## 최신 완료 (2026-10-31)

LOCAL UNCOMMITTED / CODEX VALIDATED(targeted) / USER VERIFIED 대기. `feat/shibuya-combat-mvp`, HEAD `ce6626ba6148c34e9ea4b98024a47556f9645854`. 실제 HP 차감 측정→확정 등급의 immutable 결과→로컬 카메라별 재사용 숫자 표시를 연결했다. Health 원래 API/방어/알림 순서와 기존4G 확률·Zone·반격·주력200·아우라 외형은 유지했다. 숫자 OFF는 표시만 즉시 비우며 전투·타격음/VFX를 끄지 않는다.

최신 고유33 PASS/0 FAIL/0 SKIP는6회 실행 집계(신규19+관련 회귀14)이며 단일 전체33개 실행이 아니다. 초기 렌더 폰트 결함·QA 패링 복귀 입력·Destroy 관측 실패를 보존하고 수정했다. 최종 컴파일 정상/Editor Console error0·font warning2, Play stopped/씬 clean/AutoTick true16ms/PlayUnfocused. 이전4G QA164개·미커밋 작업·`.slnx`·Data/Meta/Scene/Prefab/Gojo/VFX/잠금 문서 불변. Git tracked dirty34/untracked47/staged0. 기존4A 미해결18건과4G.0~4G.2 검수 대기는 그대로다.

직접 확인: Play → `JJK Game/시부야 PASS4G/공격 등급·반격 검수` → 현재 플레이어 연결 → 일반/치명타/명시적 QA 흑섬 허용과 추첨 선택 → LMB → 숫자 OFF/재ON. 이 버튼은 다음 한 타 예약이 아니라 이후 타격 RNG 교체다. 한글 Inspector 설정은 `Assets/Shibuya/Resources/Shibuya Damage Numbers.asset`. 보고서 `docs/SHIBUYA_PASS4G3_REVIEW.md`의 최종 PNG/원속도 영상을 참고한다. 사용자 직접 시각 승인을 기다리며 staging/commit/push/추가 PASS를 진행하지 않는다.

## 아래는 이전 PASS4G.0~4G.2 구현 당시 기록

## 최신 작업 (2026-10-31)

`feat/shibuya-combat-mvp`, 시작 HEAD `ce6626ba6148c34e9ea4b98024a47556f9645854`. 공격 분류→시부야 주력200/동일 아우라→치명타·흑섬·Zone→패링 반격을 순서대로 구현·targeted 검증한다. LOCAL UNCOMMITTED, staging/commit/push 금지. 기존4F.1 승인·QA·`.slnx`와 USER VERIFIED 자산을 보존한다.

기본 치명25%/1.5배, 흑섬2.5배, 능력 기본OFF. 흑섬 보상10/스택1/Zone12초는 Applied 후1회만 확정한다. 일반15%/Zone20% 최종 상한, 반격만 확정 치명/조건부 흑섬50%. Zone은 피해+10%·실제 소비-15%·실제 F 회복+20%, 버프 중첩 없음. 스택은 새 대전에서0이다.

패링 상대 경직0.5초·밀려남1.2m·성공자 자세0.1초.0.5초 내 fresh LMB로만 전용 반격을 선택한다. 대상 예약은 독립 수명으로 긴 준비를 수용하고 다른 대상 자동 타격/순간이동을 하지 않는다. 특수 방어·벽·시네마틱·죽음/종료·입력 캡처 상실은 취소·복구한다.

완료 상태: **CODEX VALIDATED(targeted) / USER VERIFIED 대기**. 초기 게이트는 G0 최신 고유11 PASS(2회 실행, 최초 데이터 검사1 FAIL 보존), G1 단일24 PASS, G2 초기 단일12 PASS. 최종 `final-targeted`는 단일27 PASS/0 FAIL/0 SKIP. 전체 최신 고유58 PASS는5회 실행 집계이며 단일 전체 성공으로 합산하지 않는다. 기존 기본 피해 검사는 일반 등급 RNG로 독립시키고 실게임 치명타25%는 유지했다. 컴파일 정상/Editor Console error0·font warning1, 수정한 테스트 컴파일 오류1건은 세션에 보존했다. PASS4A 과거18 FAIL 미해결 기록도 유지한다.

검수 메뉴: `JJK Game/시부야 PASS4G/공격 등급·반격 검수`; 실제 패링 공격 연습은 `JJK Game/시부야 PASS4D/가드 피격 검수 도구`. QA 창은 런타임 프로필 사본만 바꾸고 닫으면 복원한다. 기본 흑섬OFF와 승인된 F 아우라/카메라/전투값을 임의 재튜닝하지 않는다. 이번 기술 검증 완료 후 사용자 Play Mode 피드백을 기다리며 추가 PASS를 시작하지 않는다.

## 아래는 이전 PASS4F.1 체크포인트 당시 기록

## PASS4F.1 체크포인트 — USER VERIFIED / MVP 임시 수용 (2026-10-31)

브랜치 `feat/shibuya-combat-mvp`. 이전 공격형 AI 체크포인트는 `9568855d806c29ad66375ac470a6d69c3482205c`다. 이번 문서가 포함된 새 방어형 AI 체크포인트의 SHA는 현재 브랜치 Git 이력에서 확인한다. 이번 작업은 관련 파일의 선택적 commit/push와 문서 정리만 수행하며 게임플레이·AI·밸런스는 수정하지 않는다.

사용자는 직접 플레이한 뒤 움직임이 다소 어색하지만 AI는 추후 개선하기로 하고 **현재 MVP 수준을 임시 수용**했다. USER VERIFIED 범위는 **AI 모드 선택·기본 동작, 공격형/방어형 AI의 현재 기본 구조, 현재 구현을 보존하고 다음 작업으로 넘어가는 결정**이다. 자연스러운 이동, 공격·방어 전환의 완성도, 대전 난이도·재미, 패링 성공률/반응 정확도 최종 밸런스, 종합 모드 공격 적극성, 캐릭터별 성향, 장시간 안정성과 전체 경계 조건은 최종 승인하지 않았다. 자동 검증 세부 행동을 사용자 직접 승인으로 확대하지 않는다.

**검수 UX:** AI는 기본 OFF이며 모드 선택과 ON/OFF는 별도다. Play → `JJK Game/시부야 PASS4F/모드`에서 선택 → 기존 `공격형 훈련 AI ON·OFF`로 실제 활성화한다. 이름과 무관하게 선택한 모드로 동작한다. `훈련 AI 현재 상태·설정`에서 실제 ON/Running과 선택 모드를 구분해 확인한다. 초기 “AI가 움직이지 않는다” 보고를 모드 선택만으로 자동 활성화된 것으로 해석하지 않으며, 확인되지 않은 고장 원인을 단정하지 않는다. 상태 창을 닫으면 연결 AI OFF, 새 Play/재시작도 기본 OFF다.

기존 검증을 재사용했다. PASS4F.1 **최신 고유39 PASS/0 FAIL/0 SKIP는6회 실행 집계**(신규23+선택 회귀16)이며 단일 전체 실행 성공이 아니다. 최초 실패·버퍼 만료 진단·QA 입력 시점 수정·증거 미완료6건의 별도 재검증을 원본 XML/trace/영상과 함께 유지한다. 마지막 구현 검증 기록은 컴파일 정상/Editor Console error0·폰트warning1이다. 이는 이번 Git 작업에서 새로 실행한 Unity 검사 결과가 아니다.

PASS4F.0의 최신 고유34 PASS(7회 실행), 이전 도구/QA 오류1928건(CLI 명령 호환19+탐색 콜백 반복1909), PASS4F.1 QA 코루틴 CS0161 수정 이력1건을 구분해 보존한다. PASS4A 과거 미해결18건은 해결로 소급하지 않는다. 기존 QA565개를 포함한 로컬 원본과 실패 기록은 삭제·변경하지 않는다. `.slnx` 자동 순서 변경은 staging 없이 로컬에 보존하고 QA/미디어/캐시/로컬 모델·오디오·레퍼런스는 커밋에서 제외한다.

### 후속 AI 개선 목록 — 이번에는 구현하지 않음

1. 접근·거리 조절의 자연스러움
2. 공격과 방어 사이 행동 전환
3. 종합 모드의 과도한 수동성
4. 패링·가드·회피 반응 타이밍
5. 반복적이고 기계적인 행동 패턴
6. 캐릭터별 전투 성향과 난이도
7. 장애물 회피 및 고급 이동
8. 공격 예고 가독성과 실제 전투 밸런스

위 목록은 후속 과제이며 신규 구현 승인이 아니다. 기존 공격형 AI와 고죠/VFX·승인 아우라·카메라·전투 Data Asset·사용자 조절값을 보존한다. 저장 후 추가 기능은 시작하지 않는다. 상세 구현·실행별 결과는 `docs/SHIBUYA_PASS4F1_REVIEW.md`를 따른다. 아래 LOCAL UNCOMMITTED/USER VERIFIED 대기 표기는 이전 구현 당시 기록이다.

## 최신 로컬 — PASS4F.1 방어형 훈련 AI / 사용자 검수 대기

2026-10-30. `feat/shibuya-combat-mvp`, 로컬·원격 체크포인트 HEAD `9568855d806c29ad66375ac470a6d69c3482205c`. PASS4F.0은 사용자 승인 범위를 문서화해20개 파일로 일반 commit/push했고 실제 원격 HEAD 일치를 확인했다. 현재 PASS4F.1은 **LOCAL UNCOMMITTED / CODEX VALIDATED(targeted) / USER VERIFIED 대기**이며 staging·commit·push하지 않았다.

공격형/가드 연습/회피 연습/패링 연습/종합 모드를 제공한다. 현재 실제 공격 관측→0.16~0.30초 반응→가능 행동의 가중치 선택→기존 SetGuardHeld/TryGroundDash 실행이다. 미래 입력/예약이나 플레이어 마우스·키를 읽지 않는다. 진행 중 정상 콤보와 기존 상태 소유권이 우선한다. 공격형의 기존 경로·수치는 보존했다. 새 방어 설정은 별도 한국어 Defense Profile이며 기존 AI Profile이 참조한다.

최신 고유 **39 PASS/0 FAIL/0 SKIP(신규23+선택 회귀16), 6회 실행 집계**다. 단일39개 전체 실행 성공이 아니다. QA 공격자의 첫 예약 경계에서 발생한 후속 입력 만료를 계측하고 QA 입력만 허용 창 중간으로 옮겼다. 원래 게임플레이 값·기대값은 유지했다. 실패 뒤 PASS였으나 증거가 없던6건은 본문 완료 기록을 붙여 별도6 PASS를 확인했으며 원본 XML을 보존한다. PASS4A 과거 미해결18건은 해결로 변경하지 않는다.

현재 컴파일 정상/Editor Console error0·warning1(font). 이번 Pipeline 세션 error1은 수정한 테스트 코루틴 CS0161이며, 이전4F.0 도구/QA1928건(CLI19+탐색1909)과 구분한다. 재컴파일 중 Pipeline 연결 실패1회는 검사가 미시작임을 확인하고 연결 복구 뒤1회 시작했다. Play stopped/씬 clean/fps -1/Time.timeScale1/AutoTick true16ms/PlayUnfocused, 런타임 AI0 및 Shibuya Mesh·Material0/0이다.

메뉴: Play → `JJK Game/시부야 PASS4F/모드`에서 모드 선택 → 기존 `공격형 훈련 AI ON·OFF`로 ON. 모드 선택만으로 자동 ON하지 않는다. `훈련 AI 현재 상태·설정`에서 모드·마지막 선택·실제 결과·카운터를 확인한다. 가드 체력은 HUD에 표시하지 않는다. 새 Play/재시작은 기존처럼 AI OFF다.

짧은 기본 공격에는 반응이 늦어 맞을 수 있고 패링 모드도 성공을 보장하지 않는다. 종합 모드는 계속 압박받으면 수동적이며, 영상에서도1패링/5반응 실패를 보였다. 무입력 구간에는 기존 공격이 가능함을 별도 검사했다. 자동 난이도 튜닝이나 강제 반격을 추가하지 않는다. 최종 손맛·난이도는 사용자 직접 검수 대상이다.

보고서 `docs/SHIBUYA_PASS4F1_REVIEW.md`, 원본 `unity/Logs/ShibuyaPass4F1QA/20261030-defense-ai/`, 원속도7개 `media/`. 기존4F.0 QA565개·.slnx 바이트·Gojo/VFX·아우라·카메라·전투값·Scene/Prefab/Packages/ProjectSettings/기존 GUID를 보존했다. 아래는 이전 승인/개발 시점의 기록이다.

## PASS4F.0 사용자 승인 체크포인트 — 2026-10-30

브랜치 `feat/shibuya-combat-mvp`, 이전 기준 `0cbaed7ea07a254a252e09e36d3072a7913da678`. 이번 문서를 포함하는 체크포인트 SHA는 Git 이력에서 확인한다.

사용자가 공격형 AI의 **플레이어 접근, 방향 정렬, 기존 Fighter의 1~4타 공격, 공격 후 휴식·재접근, 기본 조작감**을 직접 플레이하고 승인했다. 이 범위는 USER VERIFIED다. 장애물 우회, 장시간 안정성, 전체 경계 조건, 최종 난이도는 승인 범위가 아니다.

기본 OFF, 10m 탐색, 2.3→1.55m 접근, 20도 정렬, 반응0.20초, 묶음1~4타 가중치25/35/25/15, 휴식0.9~1.5초다. 기존 Fighter가 이동·회전·충돌·피해를 소유한다. OFF는 AI 소유 후속 예약만 철회하고 현재 타격·피격은 강제로 취소하지 않는다. 새 Play/재시작은 수동 더미다.

자동 검증은 **최신 고유34 PASS/0 FAIL/0 SKIP(신규18+선택 회귀16), 7회 실행 집계**다. 단일 전체34개 실행이 아니다. 최초 버퍼 만료 경계 결함과 재검증, 촬영 중 실제 사망에 따른 준비 실패, QA 탐색 오류를 원본 XML/trace/영상/로그와 함께 보존했다. PASS4A 과거 미해결18건은 그대로다.

이전 Pipeline 누적 오류1928건은 CLI 명령 호환19건(`script recompile`2, `script recompile_status`17)과 테스트 discovery 콜백 예외 반복1909건이다. 게임플레이/컴파일 오류가 아니며, 미시작 탐색은 성공 검사 수에 넣지 않았다. 마지막 Editor Console error0/warning1(font), Play stopped/씬 clean/fps -1/Time.timeScale1/AutoTick true16ms/PlayUnfocused/런타임 Shibuya Mesh·Material0/0 기록을 재사용했다. 미확인 장시간 안정성을 해결 완료로 확대하지 않는다.

보고서 `docs/SHIBUYA_PASS4F0_REVIEW.md`, 로컬 원본 `unity/Logs/ShibuyaPass4F0QA/20261030-training-ai/`. Play 메뉴는 `JJK Game/시부야 PASS4F/공격형 훈련 AI ON·OFF`, 상태 창은 같은 경로의 `훈련 AI 현재 상태·설정`이다. 상태 창을 닫으면 연결 AI OFF다.

기존 Gojo/VFX·아우라·카메라·전투값·Scene/Prefab/Packages/ProjectSettings와 사용자 `.slnx` 변경을 보존한다. `.slnx`, QA 원본, 미디어와 로컬 자산은 이번 커밋에서 제외한다. PASS4F.1 방어형 AI는 이 체크포인트 push 확인 후 별도 LOCAL UNCOMMITTED로 구현하며 사용자 승인은 아직 없다. 아래는 이전 시점의 기록이다.

2026-10-30. `feat/shibuya-combat-mvp`. 이전 기준 `bd5acdcb22c35002317a438a2b0fd28986b53607`; 이 문서가 포함된 새 체크포인트는 Git 이력에서 확인한다. 사용자 승인에 따라 PASS4D.2+4E 코드/데이터/meta/테스트/보고서만 선택적으로 저장한다.

USER VERIFIED는 잡기의 입력·조작감/성공·실패 기본 동작/전투 연계와 긴급 탈출의 기본 방향 기상·입력·조작이다. 잡기15 HP/1.4m는 공통 MVP 초기값이다. 캐릭터별 잡기 모션·후속 피해/던지기·카메라/시네마틱 정책 및 기상 최종 애니메이션/VFX는 후속 설계다. 자동 검사 경계까지 사용자 수동 검증으로 확대하지 않는다.

기존 결과를 확인해 재사용했다: Grab 최신 고유41 PASS(4회 실행), Recovery 최신 고유37 PASS(7회 실행). 단일 전체 회귀 성공으로 합산하지 않는다. 원본 실패·플랫폼 수정·초기 쿨타임0 원인 미확정·이후 계측 통과와 PASS4A 미해결18건을 보존한다. 이번 저장 작업에서는 Unity 실행/전체 재검증/게임플레이 수치 변경을 하지 않는다.

자동 생성 `.slnx` 프로젝트 순서 변경은 저장 대상에서 제외해 로컬에 보존한다. QA 원본과 대용량 미디어/모델/오디오/레퍼런스/캐시는 커밋하지 않는다. 기존 F 아우라·카메라·고죠 자산, 대시·패링 승인과 가드 체력 비공개 정책을 유지한다.

**다음 작업 후보: 훈련 AI 설계.** 행동 규칙을 사용자와 합의하고 별도 PASS로 승인받은 뒤 구현한다. 체크포인트 저장 후 신규 기능은 시작하지 않는다. 아래는 이전 PASS 작성 당시 기록이다.

## 이전 PASS4E 구현·검증 기록

2026-10-30. `feat/shibuya-combat-mvp`, HEAD `bd5acdcb22c35002317a438a2b0fd28986b53607`. PASS4D.2와4E 모두 LOCAL UNCOMMITTED, staging·commit·push 없음.

PASS4E CODEX VALIDATED(targeted) / USER VERIFIED 대기. 기존 실제 다운·착지/minimum0.45/natural0.85/getup0.22를 재사용한다. 새 방향+Space만2.5m/0.30초 회피 기상, 지면0.04~0.18초 무적, 종료·중단 후 쿨타임1.0초. 카메라 수평 방향을 시작 시 고정하고 기존 Fighter motor에서 이동한다. 조기 입력/홀드는 버퍼링하지 않고 점프·추격과 분리한다. 이미 시작한 유한 수평 동작은 중력과 함께 끝나며 공중에서 새로 시작하지 못한다.

최신 고유37 PASS/0 FAIL/0 SKIP(신규20+선택 회귀17)는7회 실행 집계다. 원본 실패·계측·API 응답 시간 초과를 보존했다. 플랫폼 가장자리 중단을 보완했으며 임의 중간 높이 가정 대신 실제 중력/컨트롤러 이동 한도를 검증했다. 초기 쿨타임0 관측은 정확한 원인 미확정으로 남기고 이후 계측 통과와 구분한다. PASS4A18건은 해결로 소급하지 않는다.

현재 Console0/0, 과거 Pipeline error4는 별도. Play stopped/씬 clean/fps -1/Time.timeScale1/AutoTick true16ms/PlayUnfocused/runtime Mesh·Material0/0. 기존 미커밋 잡기/승인 기능/QA 보존, unity.slnx 자동 줄 순서 변경은 임의 복구하지 않았다.

사용자는 PASS4D.2 **구조·조작감**을 승인했다. 잡기 최종 연출/피해 구성/밀려남/모션과 PASS4E 시각·조작감은 새로 승인된 것이 아니다. `docs/SHIBUYA_PASS4E_REVIEW.md`, `unity/Logs/ShibuyaPass4EQA/20261030-quick-recovery/` 참조. 직접 Play 후 `JJK Game/시부야 PASS4E/긴급 탈출 검수 도구`에서 검수한다. 사용자 피드백을 기다리며 추가 구현/Git 저장은 시작하지 않는다.

## 이전 PASS4D.2 기록 (작성 당시 상태)

2026-10-30. `feat/shibuya-combat-mvp`, 실제 HEAD `bd5acdcb22c35002317a438a2b0fd28986b53607`.
LOCAL UNCOMMITTED / CODEX VALIDATED(targeted) / USER VERIFIED 대기. 이번 사용자 요청으로 공통 잡기를 구현했으며 Git staging·commit·push는 하지 않았다.

유효 가드+새 LMB로만 잡기, 동시 버튼 우선, 패링 성공 후 RMB 유지 LMB 기본 반격 보존. 짧은 몸 전방 판정→접촉→피해1회→기존 motor 밀려남/경직→성공·실패 회복. 가드·패링만 우회하고 대시 무적/특수 방어를 존중한다. 기존 카메라·전투·아우라·잠금 데이터·씬·GUID 보존.

최신 고유41 PASS/0 FAIL/0 SKIP는 신규23+선택 회귀18의 4회 실행 집계다. 최초 캡처 기록 실패1건과 테스트 컴파일 오류2건은 수정됐고 원본을 보존했다. 전체41개 단일 성공 실행으로 표현하지 않는다. 최종 Console 현재 error0/warning1, 버퍼 과거 error2. Play stopped/씬 clean/fps -1/Time.timeScale1/AutoTick true16ms/PlayUnfocused, runtime Mesh/Material0/0. PASS4A 과거18건은 별도 미해결 이력이다.

`docs/SHIBUYA_PASS4D2_REVIEW.md`, `unity/Logs/ShibuyaPass4D2QA/20261030-grab/` 참조. 직접 Play 후 `JJK Game/시부야 PASS4D/잡기 검수 도구`에서 상황을 준비하고 Game View에서 직접 RMB 홀드+LMB로 검수한다. 손 접촉·모션/최종 VFX 품질은 USER VERIFIED 아님. 사용자 피드백을 기다리며 추가 기능/반전술식/Git 저장은 시작하지 않는다.

## 이전 체크포인트 및 PASS4D.1 기록 (작성 당시 상태)

2026-10-30. `feat/shibuya-combat-mvp`, 이전 기준 `1202e940176daec9fbb0b8027702f600b2f677d4`.
이번 체크포인트는 대시·가드·패링 관련 코드/데이터/meta/테스트/문서를 함께 보존한다. 새 HEAD는 Git 이력에서 확인한다. QA 영상·원본 로그/캐시·로컬 모델·오디오·레퍼런스는 로컬에 보존하며 커밋하지 않는다.

사용자가 직접 승인한 범위: **PASS4C.2 방향 대시·조작감**, **PASS4D.1 패링 구조·조작감 USER VERIFIED**. 가드 원통은 MVP 임시 수용이며 최종 VFX 승인이 아니다. 패링 최종 VFX·캐릭터별 모션은 후속 작업이다. 기존 가드 전체/자동 경계 검사를 사용자 검증으로 확대하지 않는다.
가드 체력 비공개/시각 위험 표현 정책 유지. 최신4D.1 고유30 PASS는 기존 복수 실행 결과를 재사용했다. 체크포인트 작업에서 Unity 테스트를 재실행하지 않았다. 원본 실패 기록과 PASS4A 미해결18건 유지.

**현재 추가 구현 없음. 잡기는 다음 PASS에서 별도 요청 후 시작한다.** 반전술식/회복 보너스/신체 강화/최종 캐릭터 연출도 자동으로 착수하지 않는다. 아래는4D.1 구현 당시 기록이다.

2026-10-30 KST. LOCAL UNCOMMITTED / CODEX VALIDATED(targeted) / USER VERIFIED 대기.
새 우클릭0.12초/재시도0.50초/전방120도, 패링 우선→일반 가드. 성공은 HP·가드·주력 소모 없이 공격자0.35초 경직/1.2m 밀려남과 현재·예약 공격 취소. 방어자는 가드를 끝내고0.10초 뒤 수동 후속 행동을 선택한다. 홀드 자동 재패링/재가드/자동 반격 없음. Core Health는 변경하지 않았다.

최신 고유30 PASS/0 FAIL/0 SKIP는 신규12+기존 가드13+선택한 기존 회귀5의 복수 실행 결과. 단일 전체 실행이 아니다. 최초 거리 측정 실패(XML 보존)는 준비 전진0.52m를 분리해 실제 반동1.20000017m로 확인했다. 현재 C#/Shader 오류 없음, Console 현재 error0/warning1(font), Play stopped/씬 clean/fps -1/Time.timeScale1/패링 리소스0. 기존 PASS4A18건을 해결로 소급하지 않는다.

`docs/SHIBUYA_PASS4D1_REVIEW.md`, `unity/Logs/ShibuyaPass4D1QA/20261030-parry/`. 기존 메뉴 `JJK Game/시부야 PASS4D/가드 피격 검수 도구`의 반복 패링 연습을 켜면 Game View 예고 후 실제 더미가 공격한다. 창 닫기/중단/전투 종료 시 예약을 정리한다. 가드 잔량 HUD는 없다. 원속도 성공/이른 가드/늦은 피격 영상을 남겼다.

PASS4C.2 방향·속도 USER VERIFIED 유지. PASS4D.0 전체를 USER VERIFIED로 확대하지 않고 원통 외형의 임시 MVP 수용만 기록한다. 주력 아우라/카메라/대시·피해·HP/기존 작업/QA 보존. 잡기/반전술식/회복 보너스/신체 강화 및 Git staging/commit/push는 하지 않는다. 사용자 직접 검수 대기.

## 이전 PASS4D.0 기록 (아래 상태는 작성 당시)

2026-10-30 KST. LOCAL UNCOMMITTED / CODEX VALIDATED(targeted) / USER VERIFIED 대기.
우클릭 홀드·몸 전방120도·체력100·종료 후1.2초 대기/20/s 회복·파괴0.8초·기본4타 가드 피해16/16/18/35. 가드 중 걷기40%, 공격/점프/대시/F 차단. 중단/실패 후 계속 누르는 입력은 자동 재가드하지 않는다. 별도 곡면 방어막의 안정/중간/위험 균열/파괴로 위험을 표현하며 게임 HUD 잔량 UI는 없다.

최신 고유33 PASS/0 FAIL/0 SKIP는 기존 대시20 + 가드13의 복수 실행 결과다. 단일 전체 성공으로 합산하지 않는다. 원본 실패 기록, 입력 Up 관측 동기화 근거, 수정한 프로필 제거 시 자세 NullReference를 보존했다. 전체 과거 전투 회귀/PASS4A18건은 재검증 완료로 선언하지 않는다.
현재 C#/Shader 오류 없음, Console 현재 error0/warning1, Pipeline 과거 error6 원인은 보고서 참조. Play stopped/씬 clean/fps -1/Time.timeScale1. Mesh/Material 정리 확인. Computer Use/포커스/AutoTick 변경 없음.

보고서 `docs/SHIBUYA_PASS4D_REVIEW.md`, QA·원속도 자료 `unity/Logs/ShibuyaPass4DQA/20261030-guard/`. 메뉴 `JJK Game/시부야 PASS4D/가드 피격 검수 도구` → 실제 더미 전/측/후방·파괴 공격을2초 뒤 실행한다. 사용자는 Game View로 돌아가 RMB로 검수한다. 가드 내부 수치는 Fighter 개발용 Inspector/QA 로그에서만 확인한다.

PASS4C.2 방향·속도는 사용자 직접 승인. 기존 대시5.25/3.60/3.30m、쿨타임0.45s、무적0.04~0.14s、카메라/락온/아우라/공중전/시네마틱/HP/피해·기존 미커밋 작업 보존. 패링·잡기·반전술식·신체 강화·후속 기능은 구현하지 않는다. staging/commit/push 등 Git 변경 작업 없이 직접 Play 검수를 기다린다.

## 이전 PASS4C.2 작업 이력 (아래 검수 대기 표시는 작성 당시)

2026-10-30 KST. 브랜치 `feat/shibuya-combat-mvp`.
보호 기준 HEAD `1202e940176daec9fbb0b8027702f600b2f677d4` (기존 PASS4B.4a USER VERIFIED).
현재 **LOCAL UNCOMMITTED / CODEX VALIDATED(targeted) / USER VERIFIED 대기**.

## 구현 범위

- 방향+C의 지상 스텝. C만 누름/홀드/쿨타임 중 예약 반복 없음.
- 전방5.25m/0.22s, 측면3.60m/0.18s, 후방3.30m/0.20s. PASS4C.1에서 거리만1.5배 적용했다.
- 앞 성분 대각선은 전방(무적 없음), 후방 대각선은 후방 회피. 정규화하여 추가 이동 거리 없음.
- 측면/후방 일반 체술 회피는 시작 후0.04~0.14s 유지. 종료/중단 후 공통0.45s 쿨타임.
- 위 값은 새 `Shibuya Ground Dash.asset`의 한글 Inspector에서 조절하는 **실험값**이다.
- 락온·비락온 모두 시작 시 카메라의 수평 forward/right 기준. 타깃 위치는 이동 벡터에 사용하지 않으며 대시 중 카메라/대상 변화에도 경로 재추적 없음.
- 몸 바라보기는 별도: 비락온은 시작 몸 방향, 락온은 시작 타깃 방향 유지. 락온 선택/공격 보정/카메라 코드는 변경하지 않았다.
- 기존 ShibuyaFighter만 CharacterController 이동을 처리한다. 피해 guard는 Applied 피드백 앞에서 일반 체술만 차단한다.
- 공격/피격/다운/공중/추격/히트스톱/시네마틱/사망/종료 상태 금지.
- F 홀드 중 C 금지. 대시 중 새 F는 대시를 종료해 기존 충전을 우선한다.
- 주력 소모/공중 대시/대시 공격/공격 캔슬/고급 애니메이션/신규 주력 VFX 없음.

## 검증

PASS4C.2 최신: 단일 targeted20 PASS/0 FAIL/0 SKIP. 8방향 락온/비락온 일치, 고피치85/90도·후방 카메라, 근거리/원거리 대상 이동·실제 카메라 조작 중 경로 고정, 대시 후 락온 공격, 기존 대시 회귀. PASS4C.1 에셋 수치/Curve byte 동일. 최종 Play stopped/씬 clean/fps -1/Time.timeScale1, Console 현재 error0/warning1(font), 이전 timeout1건은 버퍼 보존. 보고서 `docs/SHIBUYA_PASS4C2_REVIEW.md`, QA·원속도5영상 `unity/Logs/ShibuyaPass4C2QA/20261030-camera-basis/`. 새 방향 USER VERIFIED 대기. 아래는 이전4C.1/4C 결과이며 합산하지 않는다.

PASS4C.1: `targeted/results.xml` 단일16 PASS/0 FAIL/0 SKIP, 별도 `far-framing/results.xml` 1 PASS. 실측 W5.25/A3.60/D3.60/S3.30000019m. 정상 종료/F 중단 쿨타임0.45s. 기존 런타임·방향·카메라 코드 SHA-256 동일. 최종 Play stopped/씬 clean/fps -1/Time.timeScale1, 현재 Console error0/warning0(이전 timeout1건·누적 font 경고는 Pipeline 버퍼 보존). 보고서: `docs/SHIBUYA_PASS4C1_REVIEW.md`. QA·원속도 영상: `unity/Logs/ShibuyaPass4C1QA/20261030-tuning/`. 아래20케이스는 이전 PASS4C 결과로 새 실행과 합산하지 않는다.

최초11개10 PASS/1 FAIL(테스트의 세션 반환형 검사 오류), 후속9 PASS, 리소스1 PASS, 공중/촬영2 PASS.
중복을 제외한 **최신 고유20 PASS / 0 FAIL / 0 SKIP**, 미디어 검사 포함. 단일 전체 회귀 실행이 아니다. 실패 XML과 기존 촬영은 삭제하지 않았다.
기본4타/Space 추격/공중 체술/락온 공격/시네마틱 복귀/F 충전의 관련 기존 검사만 재사용·targeted 검증했다.
과거 PASS4A 회귀18건의 전체 원인 해소를 선언하지 않는다.

상세: `docs/SHIBUYA_PASS4C_REVIEW.md`.
QA: `unity/Logs/ShibuyaPass4CQA/20261029-ground-dash/`.
최종 원속도 영상: `media-framed/front-free-W.mp4`, `diagonal-free-A.mp4`, `locked-D.mp4`, `runtime-camera-W.mp4`.
첫3개는 기술 촬영, 마지막은 실제 OrbitCamera 사용. 화면 캡처 표본의 한계와 타임스탬프를 기록했다.

## 보호 / 다음 단계

기존 승인 전투값, Gojo/VFX/애니메이션, 혼령 아우라·색·100→1.0/150→1.5/200→2.0 곡선, 주력/HUD 코드, 기존 Scene/Prefab/Packages/ProjectSettings/GUID를 보존한다.
신체 강화 패시브는 사용자 결정으로 계속 보류한다. 자동 테스트로 C 기능을 USER VERIFIED 처리하지 않는다.
이번에는 staging/commit/push/reset/clean/merge/worktree를 실행하지 않는다.

사용자가 기존 ShibuyaCombatMVP를 직접 Play하여 짧은 스텝의 거리/속도/회피 타이밍/카메라 체감/입력 우선순위를 확인할 때까지 추가 기능 구현 없이 대기한다.
