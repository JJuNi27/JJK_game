---
name: jjk-wiki-lint
description: JJK_game의 중요한 인계나 Wiki 변경 뒤 링크, 활성 작업 정보, 승인과 로컬 범위를 읽기 전용으로 감사한다.
---

# JJK_game 지식 점검

1. 저장소 루트에서 `python docs/wiki/check_wiki.py`를 실행한다. Python을 쓸 수 없으면 대상 파일과 상대 경로를 수동 검사한다.
2. [Lint 절차](../../../docs/wiki/workflows/session-continuity.md#lint)대로 관련 원본을 확인한다. 최신 Git과 날짜, 임시 PASS와 부분 승인, 기술 검증과 사용자 승인, 실제 전투와 QA, 로컬과 원격, 외부 도입 상태를 각각 대조한다.
3. 오류는 문서 경로·근거·범위와 조치 후보를 남긴다. 기본 실행은 읽기 전용이다. 편집 요청이 있을 때만 안전한 링크나 표현을 수정하고 승인·잠금값·개발 방향의 충돌은 확정하지 않는다.
