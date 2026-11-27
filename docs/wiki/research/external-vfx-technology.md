# 외부 VFX 기술

2026-11-27 KST · 공개 자료 조사 요약. 조사 문서가 참조하는 일부 흑섬 QA 근거는 [로컬 전용](../log.md#체크포인트에서-제외한-로컬-원본)이다. [팬텀 퍼레이드 기술 조사 원본](../../references/PHANTOM_PARADE_TECH_RESEARCH.md)

- NovaShader `3.6.0`은 MIT인 URP Particle System 재질 후보다. 프로젝트의 Unity `6000.3.20f1` / URP `17.3.0` 호환성·성능은 미검증이다. 로컬 패키지 등록과 도입 승인은 없으며 기존 커스텀 셰이더를 보존한다. [릴리스](https://github.com/CyberAgentGameEntertainment/NovaShader/releases)
- 영역 배경 합성, Timeline 조건별 연출, Particle System과 자체 텍스처 제작, 전경 깊이 마스크와 Distortion 감쇠는 설계 참고다. 공통 술식 연출 도구나 별도 보조 레이어의 적용은 후보 단계다. 피해·판정은 기존 전투 엔진이 소유한다. [공통 전투](../combat-overview.md)
- Kenney 소재와 Unity 무료 Flipbook은 CC0 공개 소재 후보다. 실제 선택 시 개별 배포본과 호환성을 확인한다. CyberAgent RenderGraph 학습 자료의 재사용 라이선스는 미확인이다. 출처·샘플·예제 라이선스·검증 계획은 조사 원본에 있다.
