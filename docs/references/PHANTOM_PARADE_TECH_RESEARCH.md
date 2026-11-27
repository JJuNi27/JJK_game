# 주술회전 팬텀 퍼레이드 공개 기술 참고

2026-11-27 KST · 공개 자료 확인 및 로컬 문서 등록. 시부야 1:1 공통 전투 MVP의 조작감, 공격·피격·방어 규칙, 충돌 안정성, 데이터 확장성 검증이 우선이다.

## 프로젝트 기준점

| 구분 | 확인 결과 |
| --- | --- |
| REMOTE | 첨부 조사의 `JJuNi27/JJK_game` `feat/shibuya-combat-mvp` HEAD `4933b37`을 GitHub 비교에서 재확인. 비교 결과 `identical`, 앞섬 0 / 뒤처짐 0. |
| LOCAL | 같은 브랜치에서 HEAD와 `origin/feat/shibuya-combat-mvp` 모두 `4933b37a1e10380042981384bb92a4d356ce8107`. Unity `6000.3.20f1`, URP `17.3.0`, Timeline `1.8.12`. 로컬 `ProjectVersion.txt`, `manifest.json`, `packages-lock.json` 확인. 패키지 매니페스트와 잠금 파일에 NovaShader 항목 없음. |
| 로컬 작업 트리 | 시작 시 추적 수정 1개(`unity/unity.slnx`), 비추적 348개(개별 경로 기준), 스테이징 0개. 로컬 흑섬 설계·QA 보고서, Editor 시제품, `tools/`, `.tmp/`가 원격 체크포인트와 별도로 존재한다. |

확인한 상위 문서는 [AGENTS.md](../../AGENTS.md), [CURRENT_HANDOFF](../CURRENT_HANDOFF.md), [CURRENT_TASK](../active/CURRENT_TASK.md), [USER_VERIFIED_SETTINGS](../locked/USER_VERIFIED_SETTINGS.md), [시부야 전투 기획](../design/SHIBUYA_COMBAT_REBOOT.md), [흑섬 VFX 설계](../design/BLACK_FLASH_VFX.md), [레퍼런스 인덱스](README.md)다. 상위 문서의 PASS4H 체크포인트 이후 로컬 레이어 상태는 [Layer V3](../design/BLACK_FLASH_LAYER_V3.md)와 아래 QA 보고서를 함께 참조한다.

| 보호 대상 | 적용 범위와 근거 |
| --- | --- |
| L2/L3 G | 사용자 임시 PASS. Unified Red Rim, 3D 파열 생성과 연결성, 외곽 우선 소거를 보존한다. [L2/L3 Coupled](../SHIBUYA_BLACK_FLASH_L2_L3_COUPLED_REVIEW.md) · [Unified Red Rim](../SHIBUYA_BLACK_FLASH_PAIRED_POLISH_V2_REVIEW.md) · [외곽 우선 소거](../SHIBUYA_BLACK_FLASH_FRACTURED_RUPTURE_REVIEW.md) |
| L4 P-CT | 사용자 임시 PASS는 가시성 개선 풍압만 적용된다. 가시성 폴리시 보고서는 당시 검수 범위를 기록하고, 이후 Layer V3와 L7 보고서는 `G + P-CT`를 보호 기준으로 명시한다. [L4 풍압](../SHIBUYA_BLACK_FLASH_L4_IMPACT_PRESSURE_REVIEW.md) · [L4 가시성 폴리시](../SHIBUYA_BLACK_FLASH_L4_VISIBILITY_POLISH_REVIEW.md) · [L4/L6 초기 합성](../SHIBUYA_BLACK_FLASH_L4_L6_ROUGH_COMPOSITE_REVIEW.md) |
| L7 | 이번 요청에서 사용자 확인 범위를 `CONNECT`의 **중간 끊김**으로 명시했다. 이 항목만 USER VERIFIED이며 L7 전체의 시각 검수는 대기 상태다. OLD L7, NEW-B, NEW-B-DEPTH 및 CONNECT/CORE 계열 연구 후보와 원본 QA를 보존한다. [추가 파열](../SHIBUYA_BLACK_FLASH_L7_ADDITIONAL_RUPTURE_REVIEW.md) · [움직임 분석](../SHIBUYA_BLACK_FLASH_L7_MOTION_FORENSICS.md) · [Crackling Rework](../SHIBUYA_BLACK_FLASH_L7_CRACKLING_REWORK_REVIEW.md) · [Cohesion & Impact Core](../SHIBUYA_BLACK_FLASH_L7_COHESION_CORE_REVIEW.md) |

실제 전투 흑섬은 REV1을 유지한다. 기존 전투 엔진, Gojo와 승인 VFX, 로컬 미커밋 작업 및 QA 기록을 보존한다.

## NovaShader · 신규 범용 VFX 재질 도입 후보

**REFERENCE VERIFIED / COMPATIBILITY UNTESTED / ADOPTION NOT APPROVED**

- Unity 2022.3 LTS 이상, URP, Shader Model 3.5를 요구하는 Particle System용 다기능 셰이더다. 배포 라이선스는 MIT이며 저작권·라이선스 고지를 유지해야 한다. [공식 저장소 및 요구사항](https://github.com/CyberAgentGameEntertainment/NovaShader#requirements) · [라이선스](https://github.com/CyberAgentGameEntertainment/NovaShader/blob/main/LICENSE.md)
- 확인된 최신 정식 릴리스 표기는 `v3.6.0`이다. Git 태그는 `3.6.0`, 릴리스 페이지의 커밋 표기는 `3988c45`다. `3.5.1`에는 Unity `6000.3` 컴파일 오류 수정 기록이 있다. [릴리스 목록](https://github.com/CyberAgentGameEntertainment/NovaShader/releases) · [3.5.1 릴리스 노트](https://github.com/CyberAgentGameEntertainment/NovaShader/releases/tag/3.5.1)
- `3.6.0` 태그의 샘플 프로젝트 설정은 Unity `2022.3.58f1` / URP `14.0.11`이다. 조사 시점의 `main` 프로젝트 설정은 Unity `6000.3.13f1`이다. JJK_game의 Unity `6000.3.20f1` / URP `17.3.0` 조합에서 컴파일·렌더링·성능은 미검증이다. [태그의 Unity 설정](https://github.com/CyberAgentGameEntertainment/NovaShader/blob/3.6.0/ProjectSettings/ProjectVersion.txt) · [태그 패키지 매니페스트](https://github.com/CyberAgentGameEntertainment/NovaShader/blob/3.6.0/Packages/manifest.json) · [main의 Unity 설정](https://github.com/CyberAgentGameEntertainment/NovaShader/blob/main/ProjectSettings/ProjectVersion.txt)
- Emission, Flow Map, Distortion, Dissolve, Flipbook, Soft Particles, Vertex Deformation을 새 범용 재질의 독립 검토 대상으로 둔다. 기존 L2/L3 파열 형상과 Unified Red Rim, 연결성, 외곽 우선 소거는 기존 구현이 맡는다. [기능 문서](https://github.com/CyberAgentGameEntertainment/NovaShader#usage) · [샘플](https://github.com/CyberAgentGameEntertainment/NovaShader/tree/main/Assets/Samples) · [데모](https://github.com/CyberAgentGameEntertainment/NovaShader/tree/main/Assets/Demo)

## 팬텀 퍼레이드 제작 기술 · 설계 참고

### A. 영역전개

영역별 배경 Scene을 전투 시작 시 미리 로드한다. 플레이어 측 배경 전환은 컷인에서 화면이 가려진 프레임에 수행한다. 컷인이 없는 적의 영역은 월드 공간 구체 기반 마스크로 기존 배경과 영역 배경을 합성한다. 마스크와 합성은 Render Feature에서 처리한다. [Sumzap 영역전개 기술 글](https://tech.sumzap.co.jp/entry/domain-expansion-in-jujutsuphanpara)

JJK_game에서는 자유 카메라에서 일관된 시각 범위, 내부·외부 배경 처리, 영역별 독립 환경 설정에 참고한다. 실시간 결계 충돌과 영역 판정은 게임플레이 규칙으로 설계한다. Gameplay Capture Radius, Visual Barrier Radius, Domain Interior Space의 독립성을 유지하며 개방형 영역도 고려한다. [프로젝트 영역전개 구조](../architecture/DOMAIN_SYSTEM.md)

### B. 스킬 제작 도구

Unity Timeline을 커스터마이징해 이동·애니메이션·히트 알림과 VFX·SFX·영상·후처리 Track을 제작한다. 프레임 단위 Preview와 상황별 검수 도구를 제공하고, 범용 이펙트를 재사용하면서 기술별 예외를 설정한다. 브레이크와 흑섬이 함께 발생하면 같은 Timeline에서 흑섬 Track을 조건에 따라 활성화한다. [Sumzap 스킬 제작 도구](https://tech.sumzap.co.jp/entry/commitment-to-production-tools-that-have-created-a-variety-of-skill)

향후 공통 술식 연출 편집기의 한국어 Inspector, Timeline 미리보기, 캐릭터별 Data Asset, 실제 전투 이벤트 기반 연출 분기에 참고한다. 피해·판정은 기존 전투 엔진이 소유하고, Timeline은 확정된 결과를 받아 연출을 재생한다. [흑섬 연출과 전투 결과의 연결](../design/BLACK_FLASH_VFX.md)

### C. 그래픽과 VFX 제작

Sumzap 개발진 인터뷰는 주력·타격 스파크·충격파에 Unity Particle System을 사용하고, 직접 제작한 텍스처와 여러 효과를 합성했다고 설명한다. 일부 연기에 EmberGen을 사용했다. 전투 캐릭터는 Spine 기반 2D, 스토리 캐릭터는 Live2D, 전투 배경은 3D다. [CGWORLD 제작진 인터뷰](https://cgworld.jp/article/202406-cgw310-jujutsu.html)

흑섬 L5의 파편·연무와 L6의 가는 잔류에 우선 참고한다. L7 중심 밀도는 메시 수를 늘리는 방법 외에도 기존 파열과 보조 레이어를 다른 시점·깊이에서 겹쳐 개선할 수 있다는 구현 가설이 있다. 원본 흑섬의 개별 레이어 제작법은 공개 자료만으로 확인되지 않았다. [프로젝트 레이어 설계](../design/BLACK_FLASH_LAYER_V3.md)

### D. 공간 왜곡

몽환회루의 배경에 NovaShader Distortion을 일부 도입했다. 전경의 탑 자체를 깊이 테스트로 가려도 주변에서 왜곡된 UV가 탑의 픽셀을 가져올 수 있었다. 제작진은 ZBuffer로 탑 마스크를 생성하고 블러를 적용한 뒤 전경 주변의 왜곡 강도를 줄였다. [Sumzap 몽환회루 날씨·공간 왜곡 기술 글](https://tech.sumzap.co.jp/entry/technology-regarding-weather-changes-in-jujutsuphanpara-mugenkairo)

향후 무하한·충격파에서 전경 실루엣 주변의 픽셀 침범을 검사하는 데 참고한다. 공개된 적용 사례는 탑 배경이며 팬텀 퍼레이드의 무하한 구현 방식은 미확인이다.

### E. 그래픽 렌더링

스토리 연출에 URP Render Feature를 활용해 렌더러를 필요한 단위로 캡처·가공하고 전후 레이어를 합성한다. 선택적 후처리, 배경 블러와 조명, 애니메이션풍 색조를 구성하는 사례가 공개됐다. 흑섬 화면 효과, 술식 카메라, 영역 시네마틱 및 전장 그래픽의 설계에 참고한다. [Sumzap 스토리 그래픽 시스템](https://tech.sumzap.co.jp/entry/graphic-system-that-supports-story-production)

### F. 마스터 데이터

스프레드시트로 입력한 데이터를 추출·검증하고 Git 작업 브랜치에 기록한 뒤 환경별로 배포하는 구조다. 현재 Data Asset을 전투 데이터의 기준으로 유지하며, 캐릭터·술식 수가 늘어난 뒤 데이터 입력·검증·배포 흐름을 장기 검토한다. [Sumzap 마스터 데이터 기반](https://tech.sumzap.co.jp/entry/master-data-infrastructure-for-stress-free-enjoyment)

## 추가 공개 소재와 렌더링 예제

| 분류 | 확인 결과와 용도 | 출처 |
| --- | --- | --- |
| 도입 후보 | Kenney Particle Pack · CC0 · 연무, 파편, 보조 파티클 소재 | [Kenney Particle Pack](https://kenney.nl/assets/particle-pack) |
| 도입 후보 | Unity VFX 이미지 시퀀스·Flipbook · 배포 글에 CC0 명시 · 연기, 불, 충격의 보조 소재 | [Unity VFX Flipbook](https://unity.com/blog/engine-platform/free-vfx-image-sequences-flipbooks) |
| 도입 후보 | Kenney Impact Sounds · CC0 · 범용 타격음 비교 | [Kenney Impact Sounds](https://kenney.nl/assets/impact-sounds) |
| 도입 후보 | Kenney Sci-fi Sounds · CC0 · 왜곡·잔류음 비교 | [Kenney Sci-fi Sounds](https://kenney.nl/assets/sci-fi-sounds) |
| 학습 참고 | CyberAgent의 Unity 6 RenderGraph 튜토리얼 · 저장소에서 명시적인 재사용 라이선스 미확인 | [RenderGraphTutorial](https://github.com/CyberAgentGameEntertainment/RenderGraphTutorial) |
| 학습 참고 | Unity 6 RenderGraph에서 개별 Renderer를 지정하는 외곽선 예제 · 루트 라이선스 Apache-2.0 · 기존 Unified Red Rim 보존 | [Unity 외곽선 예제](https://github.com/Unity-Technologies/Per-Object_Outline_RenderGraph_RendererFeature_Example) · [예제 라이선스](https://github.com/Unity-Technologies/Per-Object_Outline_RenderGraph_RendererFeature_Example/blob/main/License.md) |

실제 사용 전 선택한 배포본의 개별 파일·동봉 고지와 프로젝트 호환성을 확인한다. 이번 조사 범위는 공개 문서 열람과 링크 등록이며 소재 다운로드·설치·반입은 미수행이다.

## 서드파티 도구와 캐릭터 DB · 참고 전용

- `sainz1407/Jujutsu-Kaisen-Phantom-Parade`는 README상 Unity 파일 복호화 도구다. 공개 저장소의 MIT는 도구 코드에 적용되며 게임 원본 에셋의 사용 권한은 별개다. 최신 게임 버전 호환성과 실제 추출 범위는 미확인이다. 복호화·추출은 미수행이다. [도구 저장소](https://github.com/sainz1407/Jujutsu-Kaisen-Phantom-Parade)
- 캐릭터 DB는 술식 구성과 전투 정체성에 참고한다. JJKppDB와 JJK Ranking은 페이지를 확인했다. Vercel DB는 한국어 쿼리와 루트 모두 이번 조회에서 열리지 않아 링크만 기록했다. DB 열람과 원본 이미지·음성·에셋 사용 권한은 별개다. 명칭과 캐릭터 조사 기준은 기존 워크플로를 따른다. [JJKppDB](https://www.jjkppdb.com/) · [JJK Ranking](https://jjkranking.fr/) · [Vercel 한국어 DB](https://phantom-parade-database.vercel.app/?lang=ko) · [프로젝트 캐릭터 조사 워크플로](../PHANTOM_PARADE_REFERENCE.md)

## NovaShader 향후 검증 계획 · 미실행

별도 사용 검증 승인을 받은 경우 다음 순서로 진행한다.

1. 동일 Unity `6000.3.20f1` / URP `17.3.0`의 독립 테스트 환경을 준비한다.
2. 검증 대상 패키지 버전과 정확한 커밋을 고정한다.
3. 컴파일 및 Shader 오류를 확인한다.
4. 기본 발광·투명도·Flow Map·Dissolve를 검증한다.
5. Flipbook과 Particle System의 연동을 검사한다.
6. Unity 6 RenderGraph 경로의 Distortion을 검증한다.
7. 깊이 가림과 전경 픽셀 침범을 검사한다.
8. 여러 각도와 동시 VFX 재생을 검사한다.
9. GPU 시간·메모리·렌더링 비용을 실측한다.
10. 기존 구현과 제작 편의성 및 시각 품질을 비교한다.
11. 사용자 Play Mode 확인으로 시각 범위를 `USER VERIFIED`로 기록한 뒤 도입 여부를 결정한다.
