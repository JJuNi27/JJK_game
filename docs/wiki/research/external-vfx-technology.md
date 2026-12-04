# 외부 VFX 기술

도입 상태를 한눈에 보려면 [AI 개발 효율 도구 표](../workflows/collaboration.md#ai-개발-효율-도구)를 본다(2026-12-05 점검). 아래는 근거와 한계다.

## 2026-12-03 공개 소스 감사

아래 링크는 조회한 시점의 리비전이다. README와 제작 지침을 정적으로 대조했다. 프로젝트는 Unity `6000.3.20f1`과 URP `17.3.0`을 사용한다. 해당 작업에서 외부 Skill·패키지·예제의 설치, 실행, 코드 반입은 없었다.

| 자료와 확인 범위 | JJK 적용 상태 |
| --- | --- |
| **Reanimate · MIT** · README, Skill, 분석 지침과 Motion Spec 예시. [고정 리비전](https://github.com/NiazMorshed2007/reanimate/tree/3f7a55a2986a84ca2173e86ee9127eefe31d046d) · [분석 원본](https://github.com/NiazMorshed2007/reanimate/blob/3f7a55a2986a84ca2173e86ee9127eefe31d046d/skills/reanimate/references/analysis.md) | **이미 적용** · 적중 기준 PTS와 요소별 시작·길이·유지·재점화. **신규 공용화** · 개체 식별 근거, 화면 경로, 속도 변화, 카메라·자세·효과 시계의 관계를 필요한 경우 한 표로 기록. **중복·환경 차이** · FFmpeg/Unity GPU 비교를 유지하며 브라우저·Bun·Playwright 절차는 적용 대상에서 제외. |
| **Scenario Unity VFX · MIT** · README, Skill, P1–P4·P14–P19 절차, critique와 Shuriken C# 예시. 원본 Unity Expert Skills의 공통 Unity 절차와 중복된다. [고정 리비전](https://github.com/scenario-labs/skills/tree/90a863e445c8db41c580fd489842c4e905474efe/skills/game-engines/unity/scenario-unity-vfx) · [제작 예시](https://github.com/scenario-labs/skills/blob/90a863e445c8db41c580fd489842c4e905474efe/skills/game-engines/unity/scenario-unity-vfx/scripts/AgentKit/Vfx/VfxShuriken.cs) · [Unity Expert Skills](https://github.com/edemaistre/unity-expert-skills) | **이미 적용·일부 중복** · 계층·수명·게임 카메라 단계별 비교는 기존 QA에도 있었고 Timing에서 종료 및 겹치는 실제 연속 타격을 확인했다. **시험 후보** · 누적 투명 레이어의 overdraw와 다중 이펙트가 발생할 때 목표 플랫폼 CPU/GPU 비용을 측정. **향후 검토** · 절차 메시+Shuriken, Custom Data, 플립북/셰이더 예제는 적합한 효과가 생길 때 검토. macOS·Metal 수치와 VFX Graph 절차는 현 프로젝트 측정값이나 의존성이 아니다. |
| **Unity Reference VFX · 라이선스 미확인** · README, Skill, 접속·검증, 접힌 공기·압력·균열·화염 참고와 화염 C#/URP 예제. [고정 리비전](https://github.com/iplayabcclaw/unity-reference-vfx/tree/437fb5b8c5b4bf57d1eebb14405fbc7f8160a410) · [절차 화염 예시](https://github.com/iplayabcclaw/unity-reference-vfx/tree/437fb5b8c5b4bf57d1eebb14405fbc7f8160a410/assets/procedural-flame) | **이미 적용·중복** · 좋게 평가된 외형과 대표 좌표·시점을 고정. **시험 후보** · 참격의 두께·실루엣, 접혀 흐르는 3D 공기와 압력 앞면. **향후 검토** · 지면 균열의 기하와 절차 화염의 볼륨·투명 비용. **충돌** · 자체 텍스처·Flipbook까지 금지하는 조항은 JJK 제작 기술 선택과 맞지 않는다. 구현 시 원리를 독립적으로 검증한다. |
| **RNG-VFX · MIT** · README, Skill 및 motion 참고. [고정 리비전](https://github.com/MRRengi/rng-vfx/tree/e7a1e5b072b527a9f266ccacbefc57474db8359c) · [Motion quality](https://github.com/MRRengi/rng-vfx/blob/e7a1e5b072b527a9f266ccacbefc57474db8359c/skills/rng-vfx/references/motion.md) | **이미 적용·중복** · 큰 실루엣, 개체별 움직임, 스타일별 기술 선택, 단계별 시각 판독과 시드 재현. Timing은 잔류마다 고정 시드, 별도 수명과 시차를 사용했다. **충돌 사례** · 큰 3D 형상의 부드러운 연속 변화는 일부 흑섬 표본의 의도적 짧은 유지·교체와 맞지 않아 표현별로 선택한다. |
| **NovaShader 3.6.0 · MIT** · 기존 태그 소스, README와 제품 기능 감사 재사용. [고정 리비전](https://github.com/CyberAgentGameEntertainment/NovaShader/tree/3988c45389b0d317dd225e4e6d796818c3e53828) · [기능별 소스 대조](../../references/PHANTOM_PARADE_TECH_RESEARCH.md#novashader-360-기능별-정적-대조) | **이미 적용·중복** · 자체 Dissolve·Emissive Edge·전경 깊이 보호 Distortion·Soft Particles·Vertex Deformation에 해당하는 원리는 기존 후보에서 사용했다. **시험 후보** · 향후 보조 재질에서 Flow Map·Flipbook·Emission을 비교하고 재질이나 카메라별 왜곡을 따로 시험. **향후 검토** · 패키지와 URP 호환성·성능, 실제 통합 가치는 미검증. |

## Timing QA에서 확인한 적용

보고서의 ‘원본 재관찰’과 ‘후보 설계’가 프로젝트용 Motion Spec이다. 카메라·자세·흑백·풍압·가는 획의 시간 관계를 적었으며 별도의 `spec.md` 산출물은 없다. F243–251의 비슷한 자세 위 큰 획 교체와 F262·F270 부근의 분리된 가는 흔적을 기록했다. 이전의 정점→압력→잔류 설명보다 구체적이다. 기록상 초기 풍압 지연안을 버리고 자세 시계만 붙잡는 비교로 바뀌었다. 65ms는 기존 시부야 마무리 타격과 후보 비교에서 고른 값이다. 잔류 수명은 0.8/1.0/1.2초 GPU 비교에서 판단했다. [Motion Spec](../../SHIBUYA_BLACK_FLASH_V9_TIMING_REVIEW.md#원본-재관찰과-움직임-명세) · [선택 근거](../../SHIBUYA_BLACK_FLASH_V9_TIMING_REVIEW.md#gpu-화면에서-택한-기본값)

Scenario 검수 원칙을 약 389ms 연속 적중, 잔류 두 앵커 겹침과 종료 검증에 사용했다. 기존에도 대표 카메라·단계 검사와 독립 GPU 캡처가 있었다. Unity Reference VFX의 적용은 V9 외형과 샘플 고정, RNG-VFX의 적용은 잔류 C#의 고정 시드·나이에 따른 개별 경로와 짧은 점화다. 원본 영상, QA 로그, 코드는 로컬 근거다. 외부 방식 유무를 두고 한 독립 비교와 경기 부하·실청취가 없어 제작 시간·시각 품질 기여는 미검증이다. [외부 기술 시험과 한계](../../SHIBUYA_BLACK_FLASH_V9_TIMING_REVIEW.md#공개-기술-시험-결과) · [로컬 근거 경로](../../handoffs/JJK_KNOWLEDGE_SYSTEM_V2_CHECKPOINT.md#로컬에-보존할-자료)

## Impact Frame V1에서 확인한 적용

2026-12-04 · Unity 6000.3.20f1 / URP 17.3.0. Full Screen Pass와 Render Graph 패스는 둘 다 URP 렌더러에 Renderer Feature를 추가해야 하므로, 공용 렌더러 에셋을 바꾸지 않는 독립 QA에서는 `CommandBuffer` + `Graphics.ExecuteCommandBuffer`로 선택 렌더러만 별도 버퍼에 그렸다. 실측 주의점: `SetViewProjectionMatrices`에는 보정 전 투영 행렬을 넘긴다(GPU 보정 행렬을 넘기면 깊이 비교가 뒤집힌다). 그리기별 역할 값은 `SetGlobalFloat` 대신 `MaterialPropertyBlock`으로 넘긴다. `SkinnedMeshRenderer.BakeMesh(mesh, true)` 결과는 렌더러 축척을 뺀 로컬 공간이라 `localToWorldMatrix`로 그린다. [UnityURP-AnimeStyleCelShader](https://github.com/hatfullr/UnityURP-AnimeStyleCelShader)의 깊이·법선·색 윤곽 원리는 참고만 했다(URP 13 시기, Unmaintained). [보고서](../../SHIBUYA_IMPACT_FRAME_V1_REVIEW.md#8-실패와-수정)

## 이전 연구와 자체 구현

2026-11-27 KST · 공개 자료 조사 요약. 조사 문서가 참조하는 일부 흑섬 QA 근거는 [로컬 전용](../log.md#체크포인트에서-제외한-로컬-원본)이다. [팬텀 퍼레이드 기술 조사 원본](../../references/PHANTOM_PARADE_TECH_RESEARCH.md)

- NovaShader `3.6.0`은 MIT인 URP Particle System 재질 후보다. 프로젝트의 Unity `6000.3.20f1` / URP `17.3.0` 호환성·성능은 미검증이다. 로컬 패키지 등록과 도입 승인은 없으며 기존 커스텀 셰이더를 보존한다. [릴리스](https://github.com/CyberAgentGameEntertainment/NovaShader/releases)
- 영역 배경 합성, Timeline 조건별 연출, Particle System과 자체 텍스처 제작, 전경 깊이 마스크와 Distortion 감쇠는 설계 참고다. 공통 술식 연출 도구나 별도 보조 레이어의 적용은 후보 단계다. 피해·판정은 기존 전투 엔진이 소유한다. [공통 전투](../combat-overview.md)
- Kenney 소재와 Unity 무료 Flipbook은 CC0 공개 소재 후보다. 실제 선택 시 개별 배포본과 호환성을 확인한다. CyberAgent RenderGraph 학습 자료의 재사용 라이선스는 미확인이다. 출처·샘플·예제 라이선스·검증 계획은 조사 원본에 있다.

2026-11-28 태그 소스 대조에서 확인한 우선순위는 **보조 재질만 비교 → 필요한 경우 독립 왜곡 검증**이다. 지금 단계의 흑섬 비교에는 NovaShader가 필요하지 않다. 왜곡 Feature의 Preview 카메라 제외, Post Processing 조건, RenderGraph 오프셋 패스의 깊이 연결 차이는 왜곡 도입 전 확인한다. [기능별 정적 대조](../../references/PHANTOM_PARADE_TECH_RESEARCH.md#novashader-360-기능별-정적-대조) · [기존 시스템 적용성](../../references/PHANTOM_PARADE_TECH_RESEARCH.md#기존-시스템과-공개-기술의-적용성)

2026-11-28 `rng-vfx`와 보조 공개 자료의 원칙을 기존 흑섬 연속 프레임과 대조했다. 표식 이동과 주획 교체를 구별하는 분석을 후보로 두며, 외부 Skill 설치·Unity 구현 비교는 미수행이다. [공개 출처·라이선스·구간 비교](../../references/PHANTOM_PARADE_TECH_RESEARCH.md#vfx-레퍼런스-움직임-분석과-공개-skill)

이후 같은 날 Unity의 MOTION-REFINED 후보에 주도축의 교대, 연속 경로와 독립 점화, 겹치는 수명 원칙을 적용해 기존 후보와 비교했다. 시각 효용은 사용자 검수 대기다. 공개 원칙을 작업에 참고했고 외부 Skill이나 NovaShader 도입 상태는 유지된다. [구현 및 단계 대조](../../SHIBUYA_BLACK_FLASH_L7_MOTION_REFINEMENT_REVIEW.md#레퍼런스와-캡처-판단)

2026-12-02 CLAUDE-V6는 NovaShader README(MIT)의 Dissolve(Transition Progress·Edge Sharpness), Emission Edge, Flow Map 대상을 확인했다. 패키지 없이 Dissolve·Edge 원리를 검은 몸체 마스크의 노이즈 절단으로 직접 구현했다. CGWORLD 인터뷰의 공개 철학은 「呪いは液体的な表現を目指し」다. 흑섬·색·두께·소멸은 기사에 언급되지 않았다. [V6 적용 범위](../../SHIBUYA_BLACK_FLASH_CLAUDE_V6_REVIEW.md#4-주팬퍼-공개-기술에서-쓴-원리)

2026-12-02 CODEX-V7은 직접 추출한 연속 프레임으로 동일 굴곡의 유지·소멸과 타 위치의 새 점화를 추적했다. Sumzap의 Timeline·레이어 분리 원칙을 짧은 개별 점화, 깊이가 있는 검은 몸체 마스크, 분리된 발광·잔흔 합성에 적용했다. Unity 6000.3.20f1에서 기존 URP 셰이더를 사용했다. 외부 패키지 도입 상태나 원작 구현 확인 범위는 이전 기록과 같다. [관찰과 적용](../../SHIBUYA_BLACK_FLASH_CODEX_V7_REVIEW.md)

2026-11-29 CLAUDE-V2는 패키지 없이 같은 개념을 직접 구현했다. 바깥 우선 소거와 마디 끊김(Dissolve), 연무 소프트 파티클과 절차적 노이즈, 포즈마다 외곽이 일그러지는 잔류 점(Vertex Deformation), 검은 본체·발광선·연무의 분리 렌더 후 깊이 합성(Sumzap 레이어 합성)이다. rng-vfx의 "3D에서는 큰 실루엣을 부드럽게"는 레퍼런스의 2프레임 포즈 유지와 충돌해 큰 실루엣의 유지·교체에는 적용하지 않았다. [적용과 반론](../../SHIBUYA_BLACK_FLASH_CLAUDE_V2_FULL_COMPOSITE_REVIEW.md#d-팬텀-퍼레이드-공개-기술에서-쓴-원리)

2026-11-29 Full Composite V1은 Sumzap 자료의 레이어 타이밍과 왜곡의 전경 보호 원칙을 독립 프리뷰에 적용했다. 왜곡의 목적지와 샘플 원본을 함께 깊이 검사하고, 먼지·연무는 기존 Particle System을 쓴다. 외부 패키지·게임 자산·Flipbook을 가져오지 않았다. [구현 방식과 검증](../../SHIBUYA_BLACK_FLASH_FULL_COMPOSITE_V1_REVIEW.md)
