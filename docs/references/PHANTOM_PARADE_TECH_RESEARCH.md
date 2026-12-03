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

## 2026-11-28 적용성 재검토

기준 브랜치는 `feat/shibuya-combat-mvp`다. 조사 시작 시 로컬 HEAD·upstream·GitHub가 `d074561fd3c17f1fb250caf0572ebcd54838ea0c`에서 일치했다. 공개 기술 글의 사례, NovaShader 태그 소스, 게임 데이터의 제3자 기록, 로컬 보고서·코드·기존 캡처, 후속 가설을 근거별로 구분한다. 실제 전투는 REV1을 사용한다. Layer V3와 L7 Cohesion은 별도 로컬 연구이며 일부 원본은 원격 체크포인트에서 조회할 수 없다. [활성 작업](../active/CURRENT_TASK.md) · [로컬 원본 목록](../wiki/log.md#체크포인트에서-제외한-로컬-원본)

### NovaShader 3.6.0 기능별 정적 대조

공식 최신 릴리스 `3.6.0`의 소스 커밋은 `3988c45389b0d317dd225e4e6d796818c3e53828`이다. MIT 패키지 `jp.co.cyberagent.nova`는 매니페스트에 Unity 2022.3 이상을 표기하며 URP 버전을 고정하지 않는다. 태그 샘플은 Unity `2022.3.58f1` / URP `14.0.11`이고 우리 조합은 `6000.3.20f1` / `17.3.0`이다. 3.5.1의 Unity 6000.3 컴파일 수정, 3.6.0의 인스턴싱·변형 조합 및 림 투명도 수정은 관련 호환성 이력이다. 태그의 데모·샘플 설정과 소스를 열람했다. 프로젝트에서 컴파일하거나 렌더링 비용을 측정한 결과는 없다. [공식 릴리스](https://github.com/CyberAgentGameEntertainment/NovaShader/releases/tag/3.6.0) · [패키지](https://github.com/CyberAgentGameEntertainment/NovaShader/blob/3.6.0/Assets/Nova/package.json) · [태그 샘플](https://github.com/CyberAgentGameEntertainment/NovaShader/tree/3.6.0/Assets/Samples) · [태그 데모](https://github.com/CyberAgentGameEntertainment/NovaShader/tree/3.6.0/Assets/Demo)

| 기능 | 소스 동작과 Inspector 입력·조절값 | 우리 프로젝트에서 얻을 수 있는 것과 변경 범위·비용 |
| --- | --- | --- |
| Flow Map | 부호가 있는 흐름 텍스처로 Base·Tint·Emission·Alpha 사용 UV를 움직인다. 맵의 스케일·오프셋, 방향·회전, 강도와 커스텀 좌표를 조절한다. | 독립 연무나 오라 보조층의 표면 흐름에 유리하다. 기존 오라·잉크 노이즈와 용도가 일부 겹친다. 새 보조 재질·흐름 맵만 후보로 둔다. UV 샘플과 투명 오버드로가 늘며 파열의 실제 연결·깊이·방향은 그대로다. |
| Vertex Deformation | 정점에서 텍스처 채널을 읽어 기준값을 빼고, 강도와 커스텀 값을 적용해 기존 정점을 오브젝트 공간 법선 방향으로 민다. | 충분히 세분된 보조 메시의 굴곡에 사용할 수 있다. 기존 절차 메시의 가지·루트·관통·접합 정책과 별개다. 보조 메시·맵·재질 및 정점 밀도·바운드 검사가 필요하며 정점 텍스처 읽기와 LOD 비용이 생긴다. |
| Emission | 전체/맵/알파 마스크와 매핑 모드, HDR 색·램프·강도, 커스텀 좌표로 발광을 구성한다. | L1 접촉광·L6 잔불에 활용 가능하나 REV1에 가산광과 시간 제어가 이미 있다. 먼저 기존 재질을 사용한다. 새 재질을 시험할 때는 블룸, 노출, 흰색 포화와 겹침을 비교한다. |
| Dissolve / Alpha Transition | 마스크 채널, 진행값, 경계 폭·페이드 및 선택적 두 번째 소스를 사용한다. 키워드로 픽셀 클립을 쓸 수 있다. | L5 연무·L6 잔류의 퇴장에는 적합하다. G의 외곽 우선 소거는 기존 메시 좌표·마스크 정책을 유지한다. 보조 마스크와 수명 연동이 필요하며 투명 정렬, overdraw, clip 경계가 바뀐다. |
| Flipbook / Blending | 2D 단일 맵, `Texture2DArray`의 단계별 프레임, `Texture3D`의 프레임 방향 보간 모드를 쓴다. 진행도, 프레임 수, 행 수·랜덤 행 입력을 설정한다. | L5 독립 연기·먼지 입자에 유용하다. 회전/크기와 함께 다른 시드의 반복을 분산한다. 독립 텍스처·임포트 설정·프레임 검수가 필요하며 3D 텍스처 메모리/압축과 보간 잔상이 부담이다. |
| Soft Particles / Depth Fade | Soft Particles는 장면 깊이와 입자 eye depth 차이로 교차 알파를 누른다. Depth Fade는 입자 자체의 eye distance와 near/far·width로 계산한다. | 지면·캐릭터 근처 연무의 딱딱한 경계, 카메라 접근 시 투명도 전환에 유용하다. PC·Mobile RPAsset의 Depth Texture 설정이 다르다. 카메라별 깊이 생성/복사 비용과 접촉감 과소화를 검수한다. 깊이 페이드는 메시 틈을 메우지 않는다. |
| Particle Trail | Unity Particle System이 Trail 메시를 생성하고 Nova가 Trail 재질·정점 스트림을 소비한다. 재질과 스트림 설정을 함께 맞추며 너비·수명·최소 정점 간격·색은 Trails 모듈에서 조절한다. | L6 얇은 잔류와 이동성 방전에 조건부로 유용하다. 이미 있는 독립 메시 방전과 겹치므로 보조 입자 하나로 비교한다. 빠른 방향 전환에서 폴리라인·과밀·투명 트레일 정점 수를 확인한다. |
| Custom Vertex Streams / Custom Data | `TEXCOORD` 또는 procedural 인스턴스 버퍼로 `Custom1/2`의 두 `float4`를 받아 재질의 선택된 성분을 사용한다. 곡선·채널과 강도/진행값 매핑을 조절한다. | 한 보조 이미터 안에서 파티클마다 점화·페이드·색 시차를 줄 수 있다. 기존 REV1의 MPB `_Age`/`_Life`와 L7 이벤트 시간·깊이는 현재의 소유 범위를 유지한다. 스트림 레이아웃과 Trail 설정이 다르면 값이 엉키며 사용 스트림과 데이터 대역폭이 증가한다. |
| Distortion | RG 또는 노멀 맵과 Flow Map을 읽어 UV 오프셋 버퍼를 만든다. 스칼라/XY 강도와 알파·깊이 감쇠를 거쳐 장면 색을 UV+오프셋으로 다시 샘플한다. | 국소 충격파나 전경 뒤의 아지랑이 후보. 기존 Blue·Purple의 화면 재샘플링과 일부 중복된다. 독립 재질 비교에 더해 전경 탑 사례처럼 오프셋이 가림 픽셀을 당기는지 양쪽 경계에서 확인한다. 씬 컬러와 전체화면 합성 비용을 측정해야 한다. |
| Renderer Feature / RenderGraph | `ScreenSpaceDistortion`이 오프셋 캡처와 합성을 큐에 넣는다. 후처리 카메라 조건 및 Scene View 토글이 있고 Preview/Reflection은 제외한다. RenderGraph는 `activeColorTexture`와 오프셋을 읽고 카메라 컬러를 갱신한다. 확인한 캡처 패스에는 기존 호환 패스의 명시적 카메라 깊이 첨부가 없다. | 승인된 고죠 셰이더와 시부야 카메라 소유권을 보존한다. URP Renderer 설정이 필요한 통합이므로 카메라 스택·가림·깊이·RT 포맷·모바일·RenderGraph 경로를 독립 검증한다. 몽환회루의 전경 마스크+블러는 공개된 Nova 패스에서 확인되지 않는다. |
| GPU Instancing·변형 비용 | Mesh Particle System의 procedural 경로가 인스턴스 행렬·색·커스텀 값을 읽는다. 문서상 기본 대상은 SM 3.5, Mesh Particle System instancing은 SM 4.5다. 재질 키워드 조합, GPU Instancing과 스트림, 텍스처 모드를 관리한다. | 많은 동일 보조 메시 파티클을 다룰 때 비교 가치가 있다. 기존 풀링·MPB·커스텀 메시를 교체할 이유는 확인되지 않았다. 인스턴싱은 투명 픽셀 오버드로를 줄이지 않으므로 함수별 GPU 시간·드로·빌드 변형 수를 측정한다. |

소스 근거. [Unlit 코어 및 UV·정점 변형](https://github.com/CyberAgentGameEntertainment/NovaShader/blob/3.6.0/Assets/Nova/Runtime/Core/Shaders/ParticlesUberUnlit.hlsl) · [발광·Dissolve](https://github.com/CyberAgentGameEntertainment/NovaShader/blob/3.6.0/Assets/Nova/Runtime/Core/Shaders/ParticlesUber.hlsl) · [깊이·커스텀 스트림](https://github.com/CyberAgentGameEntertainment/NovaShader/blob/3.6.0/Assets/Nova/Runtime/Core/Shaders/Particles.hlsl) · [인스턴싱](https://github.com/CyberAgentGameEntertainment/NovaShader/blob/3.6.0/Assets/Nova/Runtime/Core/Shaders/ParticlesInstancing.hlsl) · [왜곡 입력](https://github.com/CyberAgentGameEntertainment/NovaShader/blob/3.6.0/Assets/Nova/Runtime/Core/Shaders/ParticlesDistortionForward.hlsl) · [Render Feature](https://github.com/CyberAgentGameEntertainment/NovaShader/blob/3.6.0/Assets/Nova/Runtime/Core/Scripts/ScreenSpaceDistortion.cs) · [RenderGraph 캡처](https://github.com/CyberAgentGameEntertainment/NovaShader/blob/3.6.0/Assets/Nova/Runtime/Core/Scripts/DistortedUvBufferPass_RenderGraph.cs) · [RenderGraph 합성](https://github.com/CyberAgentGameEntertainment/NovaShader/blob/3.6.0/Assets/Nova/Runtime/Core/Scripts/ApplyDistortionPass_RenderGraph.cs) · [호환 캡처](https://github.com/CyberAgentGameEntertainment/NovaShader/blob/3.6.0/Assets/Nova/Runtime/Core/Scripts/DistortedUvBufferPass.cs) · [정점 스트림·지원 문서](https://github.com/CyberAgentGameEntertainment/NovaShader/blob/3.6.0/README.md)

### 기존 시스템과 공개 기술의 적용성

| 판정 | 실제 구현과 공개 기술의 차이 | 적용 범위 |
| --- | --- | --- |
| A · 충분 | `ShibuyaBlackFlashPresentation`이 적용된 피해·흑섬 등급·유효 위치를 검사하고 씬과 중복을 필터링한다. `ShibuyaBlackFlashVisual`·`Geometry`와 Ink·Light HLSL이 풀링한 메시, 발광과 수명 표현을 맡는다. | REV1은 유지한다. L7 형상과 G/CONNECT 접합 정책은 독립 연구의 기존 구조를 이용한다. [실전 설계](../design/BLACK_FLASH_VFX.md) · [레이어 설계](../design/BLACK_FLASH_LAYER_V3.md) |
| B · 부분 개선 | `ShibuyaHitFeedback`의 `HitConfirmed`/`PlayOneShot`과 별도 흑섬 `Resolved` 흐름이 있다. `PresentationBeatClock`과 `UnlimitedVoidPrototypeVisual`의 beat를 재사용할 수 있다. 시부야 술식 카메라의 획득·반납 경계도 이미 있다. | 접촉음·파열음·잔류음의 상대 시점과 볼륨을 한 cue 묶음으로 검수한다. 동일 적중에서 두 이벤트가 같은 음을 내지 않게 한다. 음성은 별도 버스와 취소/우선순위를 사용하되 필요한 기술에서 먼저 확인한다. [오디오](../architecture/AUDIO_PRESENTATION.md) · [카메라](../architecture/CAMERA_PRESENTATION.md) |
| C · 공개 기술 재사용 | `CursedEnergyAuraVisual`은 붙는 메시와 작은 Particle System을 이미 조합한다. Sumzap이 공개한 범용 입자·레이어 제작은 도입 비용이 낮다. | 기존 Particle System에 L5 전용 연무/파편과 개별 수명·오브젝트 공간/월드 공간 움직임을 먼저 비교한다. 필요하면 CC0 Flipbook을 검토한다. 주력의 Flow Map은 독립 보조층에 작은 비용으로 시험할 수 있다. [CGWORLD](https://cgworld.jp/article/202406-cgw310-jujutsu.html) · [Unity CC0 Flipbook](https://unity.com/blog/engine-platform/free-vfx-image-sequences-flipbooks) |
| D · 별도 실험 | 기존 Blue/Purple가 씬 색/깊이 기반 왜곡을 이미 사용한다. `DomainPresentationSession`은 별도 내부 공간 수명 관리가 있다. Sumzap의 전경 마스크와 영역 배경 합성은 적용 대상이 다르다. | 독립 충격파에서 전경 마스크 유무를 비교하고, 개방형/불완전 영역에서는 바닥·공간 마스크와 경계 연출을 별도 시험한다. 영역별 배경과 메모리 요구가 늘 때 선로딩·반납을 검토한다. 포획/시각 결계/내부 공간은 독립 유지한다. [왜곡 사례](https://tech.sumzap.co.jp/entry/technology-regarding-weather-changes-in-jujutsuphanpara-mugenkairo) · [영역 사례](https://tech.sumzap.co.jp/entry/domain-expansion-in-jujutsuphanpara) · [프로젝트 영역 구조](../architecture/DOMAIN_SYSTEM.md) |
| E · 현 단계 도입 위험 | 팬텀 퍼레이드의 Hit Notification은 피해 타이밍도 담당한다. 우리 전투에는 실시간 판정과 취소, 카메라 복귀, 캐릭터·기술 데이터의 독립 소유권이 있다. | 기존 Gojo 재질, 전투 판정, 전장 공통 Renderer나 도구 전체를 바꾸는 도입은 보류한다. 제작 효율이 병목일 때만 작은 미리보기와 재사용 모듈을 추가한다. 시트 관리도 대량 콘텐츠가 필요할 때 Data Asset 검증부터 비교한다. [Sumzap 제작 도구](https://tech.sumzap.co.jp/entry/commitment-to-production-tools-that-have-created-a-variety-of-skill) · [데이터 구조](../architecture/COMBAT_DATA_DRIVEN.md) |

술식 제작은 먼저 기존 Presentation의 공통 cue를 기술별 Data Asset으로 조절하고, 발동 준비·VFX·SFX·Animation·Camera 오프셋을 하나의 로컬 시간 기준에 맞춘다. 적중·가드·흑섬은 권한 있는 결과와 상관 ID로 분기한다. 빗나감은 공격 종료/결과로 판단하고, 결과 콜백 부재만으로 결정하지 않는다. 취소는 후속 cue·카메라 lease·루프 음을 해제한다. Timeline `1.8.12`는 이미 의존성에 있다. 여러 기술에서 cue 열람이 반복 병목이 된 후에만 동결 입력, 고정 시드, 프레임 스크럽과 1배속을 제공하는 독립 프리뷰를 검토한다. Track을 사용하면 준비/적중/종료 cue와 결과별 활성 조건을 표시하고 피해·판정 권한은 엔진에 둔다. 자주 편집하는 시간·거리·강도·볼륨·분기값의 Inspector는 한국어 표시를 따른다. [Sumzap 제작 도구](https://tech.sumzap.co.jp/entry/commitment-to-production-tools-that-have-created-a-variety-of-skill) · [데이터 구조](../architecture/COMBAT_DATA_DRIVEN.md)

### 흑섬 문제별 원인

L2/L3 G의 3D 파열·Unified Red Rim·외곽 우선 소거는 임시 PASS를 유지한다. L4 P-CT의 임시 PASS는 풍압 표현에 한정된다. L7 CONNECT의 중간 끊김 개선만 사용자 승인 범위다. L7 전체와 실제 전투 통합은 미결정이다. [사용자 결정](../wiki/decisions/index.md) · [레이어 설계](../design/BLACK_FLASH_LAYER_V3.md)

로컬 Cohesion 보고서와 기존 `unity/Logs/ShibuyaPass4HL7CohesionQA/20261104/capture-001/comparisons/`의 `gap-before-after.png`, `center-crops.png`, `core-only-poses.png`를 대조했다. 55ms에서 투영 겹침이 틈을 가릴 수 있고 90ms에는 CURRENT 내부의 붉은 선이 두드러지며 130ms에는 가로 가지의 끊김 차이가 보인다. 중심 후보들은 점화가 달라도 일부 프레임에서 유사한 대각선 교차로 수렴한다. `20261104/run-002/results.json`의 19 통과는 기존 자동 검사의 결과다. 이번에는 기존 1배속 관찰 기록과 정지 비교를 사용했다. 새 재생·캡처·시각 판정은 수행하지 않았다. [Cohesion QA](../SHIBUYA_BLACK_FLASH_L7_COHESION_CORE_REVIEW.md) · [움직임 분석](../SHIBUYA_BLACK_FLASH_L7_MOTION_FORENSICS.md)

| 문제 | 기존 관찰·원인 분류 | 기술이 해결할 수 있는 범위 |
| --- | --- | --- |
| 1. 입체 파열 연결 | **형상·시간**. 예전 NEW-B-DEPTH 계측에서 55ms에 약 0.47m 틈이 있었고 130ms에서 split 영향까지 약 0.58m였다. 55ms 화면상 겹침으로는 입체 연결을 확인하기 어렵다. | 기존 경로의 루트/연결, 이탈 시점, 분절 간격 문제다. CONNECT가 중간 틈을 줄였다. Flow Map은 UV 보완에 한정하고, 법선 정점 변형만으로 분리된 토폴로지를 연결할 수 없다. |
| 2. 붉은 내부 접합선 | **셰이더·합성**. 독립 파편 림이 붙은 덩어리 안에 그려지거나 다른 깊이의 림이 비치는 경우가 있다. 가까운 독립 가드의 림이 실제로 드러나는 경우도 있다. | G의 공유 외곽과 L7의 연결 상태·깊이 정책을 유지한다. 기존 attached-core 검사 0/9,425는 해당 fixture 결과다. 전경 마스크는 픽셀 왜곡을 보완할 수 있으며 Unified Red Rim의 대체에는 깊이와 결합 정책이 필요하다. |
| 3. 중심부 응축감 | **형상·합성**. Core-only는 짧은 분절로 밀도를 보탰지만 합성 컷의 여러 굵은 축과 빈 공간은 남는다. 90ms 특정 ROI의 244px/5.96%는 비교 기록이다. | L7 짧은 뿌리와 지각상 접촉점의 정렬을 우선하며 L1의 짧은 광으로 접점을 강조할 수 있다. Emission은 대비를 조절하고 중심 덩어리의 3D 구조는 자체 메시가 맡는다. |
| 4. 방출 방향·시간차 | **형상·타이밍**. 가지 방향군과 성장 프로파일이 비슷하면 큐 시점이 달라도 한 번에 펼쳐지는 것처럼 읽힌다. | 기존 가지 축·순서·방향 분리와 속도 곡선을 조절한다. Custom Data는 보조 입자의 상대 시차를 더할 수 있다. |
| 5. 독립 점화·재점화 | **타이밍·깊이**. DYNAMIC의 기존 기록은 12/23/43/116ms 시작과 성장을 보여 준다. 카메라 방향에 따라 여러 깊이가 한 평면처럼 겹친다. | 독립 루트·가림·진행 순서는 자체 이벤트/메시에서 유지한다. Flipbook·Custom Data는 깊이가 나뉜 개별 보조층의 표면 점화에 적합하다. |
| 6. 1배속 움직임 | **시간·시점**. 프레임에서 확인한 변화가 1배속에서도 읽히는지는 별개다. 초기 수 프레임과 명도 변화가 체감에 크게 관여한다. | 기존 진행 폭·주요 움직임의 시간차를 원속도로 비교한다. `PresentationBeatClock`의 cue와 소리는 동작을 강조할 수 있다. 프레임 지표는 진단에 쓴다. |
| 7. 반복·작은 위치 변화 | **형상·시점**. B3의 비슷한 형태는 작은 위치 이동이 투영에서 약해지면 반복으로 읽힌다. | 길이·방향군·하위 가지·성장·시드가 만드는 실루엣을 먼저 비교한다. Flow Map과 Vertex Deformation은 보조층의 표면 흐름과 작은 굴곡에 쓸 수 있다. |
| 8. 중첩·과도한 X | **형상·레이어 합성**. 여러 굵은 축이 같은 중심 영역에 투영된다. 화면의 X만으로 실제 교차나 잘못된 림 가림을 단정할 수 없다. | 정면/45도/측면에서 축과 깊이를 각각 조정한다. 독립 보조층은 중심을 피하도록 밀도·수명을 제한한다. 후처리나 발광 추가만으로 축 혼잡을 해소하기 어렵다. |
| 9. 후행·소멸 | **셰이더·타이밍·합성**. 승인된 G 소거는 기존 형상 순서가 있다. 기존 CONNECT 비교에는 138–145ms 무렵 팁 퇴장이 보이며, 합성 컷 전체의 자연스러운 꼬리는 미검증이다. | G의 소거는 보존한다. L5 연무의 Soft Particles/Dissolve와 L6 별도 잔류의 Trail·수명으로 퇴장 순서를 보완할 수 있다. |
| 10. 타격감·연출 밀도 | **합성·카메라·화면·음향**. 일부 레이어의 만족과 전체 타격감 평가가 다르다는 사용자 피드백이 있다. 접촉·방출·후행의 위계를 먼저 시험한다. | L1 접점, L5 환경 반응, L6 여운과 타격/파열/잔류음이 기여할 수 있다. VFX 차이를 본 뒤 같은 영상에서 소리를 별도 비교한다. 카메라·화면 효과는 기존 카메라 복귀와 조작 가독성을 확인한 다음 검토한다. |

수치와 원인 비교의 로컬 근거. [이전 L7 분절 비교](../SHIBUYA_BLACK_FLASH_L7_ADDITIONAL_RUPTURE_REVIEW.md) · [Forensics](../SHIBUYA_BLACK_FLASH_L7_MOTION_FORENSICS.md) · [Cohesion](../SHIBUYA_BLACK_FLASH_L7_COHESION_CORE_REVIEW.md) · [L4/L6 합성](../SHIBUYA_BLACK_FLASH_L4_L6_ROUGH_COMPOSITE_REVIEW.md)

### 흑섬 후속 비교 가설

| 접근 | 비교 목적과 변수 | 작업 범위·순서 |
| --- | --- | --- |
| **A · L7 단독** | 기존 `CORE-CONNECT`와 `CORE-CONNECT-DYNAMIC`을 비교한다. 접합 보존 여부와 깊이별 점화·움직임이 1배속에서 읽히는지 본다. | 첫 단계. 기존 Cohesion 프리뷰와 캡처 프리셋으로 재생한다. 정지 캡처에서 분간하기 어려운 시간차부터 판단한다. |
| **B · L7 + L1** | A에서 사용자가 고른 동일 L7에 짧은 L1 접촉광만 추가한다. 응축점·첫 프레임의 타격 인지가 좋아지고 검은 코어를 유지하는지 비교한다. | 기존 발광/접촉 개념을 쓰는 프리뷰 변형 1개. 크기·피크·지속 조절 범위를 최소화한다. |
| **C · L7 + L5** | A와 같은 L7에 독립 연무를 붙여 깊이와 무게를 비교한다. 후속 한 쌍에서 파편만 추가해 이득과 화면 혼잡을 구분한다. | 작은 보조 Particle System의 프리뷰 변형. 입자 수·수명·방향·크기만 최소 범위로 조절한다. B와 별도로 비교한다. |
| D · L7 + L6 | 얇은 잔류 방전을 따로 더하면 피크 이후 이해가 쉬워지는지 본다. | 꼬리 부족이 남을 때. 피크를 가리는 긴 방전이나 새 X에 유의한다. |
| E · 필요한 레이어 합성 | A–D에서 효과가 확인된 층을 겹쳐 대비·깊이·가독성을 확인한다. | 개별 기여를 본 뒤 시행한다. 임시 PASS인 G와 P-CT를 기준에 포함하고 구성 전체의 시각 판단을 사용자에게 요청한다. |
| F · Nova 보조 합성 | 기존 보조 입자가 부족할 때 동일한 L5 또는 L6 입자 하나를 골라 Flow/Flipbook/Soft Particles 중 하나로 비교한다. | 동일 Unity/URP 격리 실험과 GPU·깊이 검증이 필요하다. 위 세 권고 후보는 NovaShader 없이 기존 도구로 진행할 수 있다. |

**비교 조건**. 후보별 같은 G·P-CT 구성, 입력/피격 위치, 재생 속도, 배경, 시드, FOV, 렌더 세팅과 기존 히트스톱을 사용한다. 정면·45도·측면을 먼저 보고 필요하면 높은 카메라와 배경 명암을 추가한다. 원속도로 한 번씩 본 뒤 반복하고 33/67/100–133ms 및 퇴장 프레임을 보조 자료로 캡처한다. 기존 Cohesion 프리뷰·다각도 캡처·ROI/갭/가림 검사를 재사용할 수 있다. 처음에는 음소거로 접촉·방출·퇴장과 축 가독성을 선택하고, 같은 결과에 소리를 붙여 타격음·파열음·잔류음의 간격과 볼륨을 별도로 고른다. 자동 수치는 결함 검출에 사용한다. 합격·채택·전투 통합은 사용자 결정이다. [Cohesion QA](../SHIBUYA_BLACK_FLASH_L7_COHESION_CORE_REVIEW.md) · [현재 사용자 승인](../wiki/decisions/index.md)

### 후속 기술 우선순위와 제안

1. **VFX**. A/B/C 비교와 작은 보조 재질을 우선한다. 왜곡은 전경 보호가 실제로 필요한 충격파를 고른 뒤, 선택적 후처리는 화면·캐릭터·배경을 분리할 때 성능과 시야가 개선되는 경우에 한해 검토한다. 카메라 변화량과 자동 복귀는 별도로 확인한다. [스토리 렌더링](https://tech.sumzap.co.jp/entry/graphic-system-that-supports-story-production) · [카메라 구조](../architecture/CAMERA_PRESENTATION.md)
2. **SFX 및 Voice**. 타격/파열/여운을 cue로 나누고 작은 음량/시점 비교를 한다. Voice는 늦은 발동, 중단, 덕킹·동시 재생 우선순위가 문제 되는 기술에서 일반 SFX와 별도로 확인한다. [프로젝트 오디오](../architecture/AUDIO_PRESENTATION.md)
3. **Timeline**. 신기술 2–3개에서 cue·갈림길의 검수가 반복될 때만 공통 프레임 미리보기를 설계한다. 기존 Presentation·Beat·카메라 소유권을 먼저 쓴다. [Sumzap 제작 도구](https://tech.sumzap.co.jp/entry/commitment-to-production-tools-that-have-created-a-variety-of-skill)
4. **영역전개**. 고유 배경이 늘어날 때 공간 선로딩과 카메라별 마스크를 실험한다. 개방형의 외부 가시성, 불완전 영역의 지형 경계, 겹치는 영역의 시각적 전환을 우선 검토한다. 영역 덮어쓰기/충돌의 승패와 규칙은 Gameplay에 속하며 연출은 확정 결과를 따른다. [프로젝트 영역 구조](../architecture/DOMAIN_SYSTEM.md) · [Sumzap 영역 사례](https://tech.sumzap.co.jp/entry/domain-expansion-in-jujutsuphanpara)
5. **주력**. 오라 동작을 상태별 데이터로 표현하고, 새로운 독립 미세 입자에서만 흐름·색·세기를 비교한다. 기존 부착 메시와 승인된 기준을 사용한다. [VFX 방향](../design/VFX_DIRECTION.md)
6. **캐릭터 데이터·게임 규칙**. 수치는 Data Asset과 한국어 Inspector를 우선한다. 콘텐츠 수가 늘 때 일괄 검증·오류 보고와 시트 입출력의 비용을 비교한다. 게임플레이 제안은 나나미의 약점 후속 선택과 메구미의 식신 추격 자원 선택을 별도로 정리했다. [Sumzap 데이터 도구](https://tech.sumzap.co.jp/entry/master-data-infrastructure-for-stress-free-enjoyment) · [게임플레이 제안](../PHANTOM_PARADE_REFERENCE.md)

## VFX 레퍼런스 움직임 분석과 공개 Skill

2026-11-28 KST · **LOCAL_ONLY / 분석 연구**. 사용자는 개별 정지 형태가 맞아도 원속도에서 경로, 속도·방향 전환, 생성과 소멸, 타격 리듬이 약한 문제를 지적했다. 실전 REV1, G(L2/L3)와 P-CT 풍압(L4)의 임시 PASS, L7 CONNECT의 중간 끊김 개선 승인 범위를 기준으로 삼았다. [비주얼 의도](../wiki/vfx/visual-direction.md) · [승인 근거](../wiki/decisions/index.md)

### 출처와 채택 범위

| 자료 | 확인한 내용과 라이선스 |
| --- | --- |
| `rng-vfx` | 2026-11-28 `main`의 MIT 문서. 사용자 영상에서 접촉·초기·중간·종료를 읽고, 에너지가 움직이는 방향과 재질 반응을 정한 뒤 큰 실루엣부터 만듦. 모션 문서는 속도 곡선·겹치는 수명·안정된 시드와 시간·연속 프레임 검수를, anime/elements는 흑백 임팩트·불규칙한 재방전·잔류를 다룸. Unity 안내에서 메시·셰이더/일반 입자/GPU 입자의 역할과 카메라·수동 시각 샘플링을 확인. [Skill](https://github.com/MRRengi/rng-vfx/blob/main/skills/rng-vfx/SKILL.md) · [Motion](https://github.com/MRRengi/rng-vfx/blob/main/skills/rng-vfx/references/motion.md) · [Craft](https://github.com/MRRengi/rng-vfx/blob/main/skills/rng-vfx/references/craft.md) · [Anime](https://github.com/MRRengi/rng-vfx/blob/main/skills/rng-vfx/references/styles/anime.md) · [Elements](https://github.com/MRRengi/rng-vfx/blob/main/skills/rng-vfx/references/elements.md) · [Unity](https://github.com/MRRengi/rng-vfx/blob/main/skills/rng-vfx/references/engines/unity.md) · [MIT](https://github.com/MRRengi/rng-vfx/blob/main/LICENSE) |
| Effekseer 가이드 | 타임스탬프가 있는 짧은 구간에서 접촉·본체·보조·퇴장을 짝지어 비교한다. 카메라 이동에는 관심 영역과 수동 기준점을 쓰고 서로 다른 화면 배율을 명시한다. Godot 비교 명령은 참고 범위 밖이다. [레퍼런스 지침](https://github.com/kanaworksai-hue/effekseer-vfx-skill/blob/main/skills/effekseer-vfx/references/reference.md) · [MIT](https://github.com/kanaworksai-hue/effekseer-vfx-skill/blob/main/LICENSE) |
| Tracing Video to Animated SVG | 화면상 동일한 표식만 시간별로 재서 변위·주기를 확인하고 같은 시각·실제 표시 크기에서 검수하는 발상을 참고했다. SVG 추적·리그는 2D 저작 경로다. [제작 예](https://github.com/ahnafnafee/tracing-video-to-animated-svg) · [MIT](https://github.com/ahnafnafee/tracing-video-to-animated-svg/blob/main/LICENSE) |
| ALIGN-video | 짧은 움직임 초안으로 타이밍을 먼저 보고, 의미가 바뀌는 사건을 중심으로 비교한다. 연속 재생·청취 근거와 프레임 검토를 명시하는 원칙만 참고했다. [Codex 지침](https://github.com/wanshuiyin/ALIGN-Agentic-Loop-Image-GeneratioN/blob/main/skills_codex/align-video-codex/SKILL.md) · [저장소 원본 MIT](https://github.com/wanshuiyin/ALIGN-Agentic-Loop-Image-GeneratioN/blob/main/LICENSE) |
| Unity Video Playtest | 후속 타격·전환 별로 원본 재생 또는 조밀한 타임스탬프 프레임으로 문제를 찾는다. 프로젝트의 기존 캡처로 충분하다. 확인한 공개 루트·README에는 명시적 재사용 라이선스가 보이지 않았다. [저장소와 검수 경로](https://github.com/enoch3712/unity-video-playtest) |

`rng-vfx` 작성자는 동일한 요구와 WebGL/three.js 하네스에 새 에이전트를 각각 사용해 Skill 유무를 비교하고, 게임 시점과 근접 시점의 클립을 구분 없이 평가하는 절차를 공개했다. Anime 초반 두 차례에서는 기본 방식이 우세했다. 3차는 Skill 쪽 효과가 나았지만 움직임이 떨렸고, 4차와 6차는 동률, 7차는 실행별 편차가 있었다. 방패의 다른 적중에서 투사체가 멎는 결함을 처음에는 놓쳤고, 초기 화염은 정지 실루엣 반복 때문에 기본 방식에 크게 밀렸다. 이후 이벤트마다 확인하고 부드러운 매질은 작은 단단한 파편과 다르게 처리하도록 수정했다. 라운드마다 Skill과 과제가 바뀌었으며 작성자의 소규모 정성 평가다. Codex와 이 Unity 프로젝트에서 기대할 수 있는 향상 폭은 측정되지 않았다. [평가 원문](https://github.com/MRRengi/rng-vfx/blob/main/evals/README.md) · [하네스](https://github.com/MRRengi/rng-vfx/blob/main/evals/harness.md)

| 분류 | 프로젝트에 적용할 판단 |
| --- | --- |
| **A · 기존 수행** | 접촉→본체→환경/잔류, 연속 프레임·PTS·가림 확인, 재생 속도와 다각도 비교, 동일 개체 추정의 신뢰도, 사용자 시각 판정은 기존 지침과 L7 보고서에 있다. [VFX 방향](../design/VFX_DIRECTION.md) · [기존 포렌식](../SHIBUYA_BLACK_FLASH_L7_MOTION_FORENSICS.md) |
| **B · 더 구체화** | 타격점 기준으로 본체와 보조를 나누고 각자의 이동·성장·유지·퇴장 시점을 한 줄로 연결한다. 접촉 전후뿐 아니라 주획 교체·재점화 전후의 연속 프레임도 본다. 자잘한 광을 붙이기 전에 게임 카메라에서 큰 형태와 움직임의 대비를 본다. |
| **C · 새로 활용** | 같은 표식이라는 근거가 있는 구간만 변위 벡터와 프레임 간 거리를 계산한다. 형태 대응이 끊기는 곳은 경로를 종료하고 별도 점화·가림·형상 교체 가능성을 남긴다. 패턴을 통째로 복제하기 전에 타격이 전달하는 힘, 크게 변하는 실루엣과 주변 파편의 반응을 별도의 제어값으로 설계한다. |
| **D · 조건 불일치** | 모든 본체를 보간하거나 모든 점화를 몇 프레임에 걸쳐 부드럽게 만드는 기본값은 흑섬에 일괄 적용하지 않는다. 의도된 흑백 컷, 격한 형태 전환, 불규칙한 전기와 짧은 유지가 사용자 의도에 들어간다. 기본 백색 코어·검은 윤곽 금지·고정 프레임값·화면 픽셀 최소치·투명 재질의 Depth Write Off도 승인된 검은 핵·붉은 외곽·가림을 대신할 수 없다. Unity 샘플 캡처 코드, 외부 도구·Skill, VFX Graph 전환은 이번 적용 범위 밖이다. |

### 흑섬 동일 구간 비교

두 방식 모두 `_local_refs/videos/blackflash_refs/주팬퍼_흑섬.mp4`의 첫 타격 **F33–52(0부터, 원본 PTS 1.100–1.733초, 1292×620, 30fps)**를 사용했다. 기존 `unity/Logs/ShibuyaPass4HL7Forensics/20261104/analysis-001/`의 `phantom-main/F0033.png`–`F0052.png`, `phantom-main-detail-1/2/3.png`와 추적표를 재검토하고, 기존 FFmpeg로 원본 PTS를 확인했다. F33은 첫 시각 임팩트의 기준이며 게임 내부 판정 시점은 확인할 수 없다. 동일 프레임과 과거 기록을 읽은 소규모 비교이며 실제 영상의 연속 원속도 시청·청취나 독립 블라인드 시험은 수행하지 않았다. [기존 구간·도구·추적 원본](../SHIBUYA_BLACK_FLASH_L7_MOTION_FORENSICS.md#3-연속-프레임과-추적-방법)

| 화면상의 특징 | A · 기존 분석이 이미 확인한 것 | B · 이번 관찰에서 구체화한 것 |
| --- | --- | --- |
| 접촉과 중심·주축 F33–39 | 흑백 임팩트 후 굵은 검붉은 대각선 PA가 짧게 유지되고 보조 윤곽이 변한다. | F33–35의 흑백과 F36–39의 컬러 주축을 별개로 기록했다. F36/37 및 F38/39는 각각 유사하고 큰 축이 유지된다. 양끝이 화면에 잘리고 중심이 광·대상·숫자로 겹쳐 루트와 팁의 성장 속도는 미확인이다. 이 구간은 이동량보다 큰 검은 면의 유지와 주변 변화가 읽힌다. |
| 주축 교체 F40–42 | F40 좌하·세로 형태, F41–42 가는 우상향 PB가 나타난다. PA와 PB의 동일성은 미확인이다. | 각 변화는 인접 녹화 표본 사이 약 33ms 간격이다. 좌상↔우하 주축에서 좌하 쪽의 넓은 면을 거쳐 우상향의 가는 획으로 시선의 방향이 바뀐다. PB의 끝은 화면 밖이며 F41 전에 진행된 성장을 볼 수 없다. PA→PB를 한 획의 회전·가속 곡선으로 잇기에는 근거가 없다. F41→42의 방향 유지와 중앙부의 윤곽 변화는 별개다. |
| 약화·재점화 후보 F43–52 | 긴 우측 PB가 F43에 사라지고 F46–47 각진 PC, F48–51 상단 PD, F52 작은 잔류의 순서다. | F43–45에서 우측 주획이 비어도 흰 압력과 주변 파편은 남는다. F46–47의 변화는 타격점 근처, F48–51의 밝은 윤곽은 공격자 위쪽이다. 화면 중심과 외곽의 수명이 겹쳐 있으므로 전체 밝기의 재상승 한 번으로 축약하지 않는다. 새로운 형상·가림·기존 형상의 재형성은 구별 불가이며, 분열된 같은 획이 특정 파편으로 이어지는 증거도 없다. |
| 외곽의 독립 표식 F44–49 | 작은 파편이 남고 카메라·캐릭터의 화면 위치도 변한다고 기록했다. | 화면 오른쪽 세 검붉은 점 중 아래쪽 검은 알갱이 후보를 수동 대응했다. 타임스탬프와 위치를 재니 주획 교체와 겹치는 시간에도 연속적으로 따라갈 수 있었다. 변위 크기와 수직 성분이 구간마다 달랐다. 이 표식은 본체 획이나 흰 아크와 별도로 기록할 수 있다. |

**표식 계측**. 좌상단 원점, +x 오른쪽, +y 아래. 알갱이 주변 약 35×27px에서 RGB 최댓값 32 미만인 검은 중심의 평균 좌표를 읽고 픽셀 단위로 반올림했다. F44–49는 `(1007,268) → (1028,255) → (1093,260) → (1126,261) → (1182,248) → (1182,248)`이다. 약 33ms마다 `25 → 66 → 33 → 57 → 0 px`의 **화면상** 변위가 관찰됐다. 수직 성분은 위→아래→거의 수평→위로 바뀌었고 마지막 두 표본의 중심은 같았다. 배경도 움직이고, 문턱값·압축·가림에 따른 오차가 있다. 마지막 표본은 실제 정지의 증거가 아니며 이 값으로 월드 속도·가속·방향이나 파편의 생성 원인을 복원할 수 없다. 단일 시점에서 실제 깊이, 셰이더, 메시 구성도 미확인이다.

**비교 판단**. 같은 획을 어디까지 추적할 수 있는지, 주획 교체와 별개 이동의 경계, 외곽과 중심의 수명 겹침을 제작에 넘길 만큼 구체화했다. 원속도 체감과 3D 연결성은 검증 대기다. 화면의 에너지 흐름은 **접촉점의 강한 응축과 주축 유지 → 다른 방향의 짧은 방출 → 본체가 약해지는 동안 이어지는 외곽 반응**으로 해석할 수 있다. 화면상 순서와 겹치는 시점을 구현 가설로 쓰고, 월드 경로와 깊이는 프로젝트의 카메라·타격 위치에서 별도로 설계한다.

### Unity 제작으로 옮기는 후보

- **흑섬 Mesh**. 후속 프리뷰에서 타격점에 붙는 루트와 바깥으로 가는 팁을 따로 본다. 기존 Cohesion Profile의 `rise`, `holdUntil`, `reformUntil`, `end`를 활용해 주획 유지·변형·퇴장과 독립 획의 시차를 분리해서 비교할 수 있다. 추적이 끊긴 큰 변화는 별도 형상 상태의 출현으로 제어하고, 검증된 연결근·공유 외곽과 별개로 시험한다. X가 과하면 시작 시간과 뻗는 방향 중 하나만 바꾼다. [Cohesion 구현과 QA](../SHIBUYA_BLACK_FLASH_L7_COHESION_CORE_REVIEW.md)
- **Particle System / Shader / Animation Curve**. L5 작은 단단한 파편에는 안정된 시드와 방향·Drag·크기/수명 곡선, 연무에는 별도 밀도·느린 확산을 비교한다. 곡선은 경로가 확인된 이동·길이·강도를 제어하는 후보이며, 순간 점화와 형상 교체는 별도 이벤트로 남긴다. 셰이더는 경계 가시성·외곽 소거·휘도 작업에 쓰고 입체 이동은 메시/파티클이 맡는다. 기존 L7 단독·L1·L5 실험과 카메라·시간 조건을 재사용할 수 있다. [기존 후속 실험](#흑섬-후속-비교-가설)
- **다른 술식**. 창(Blue)은 끌려드는 경로와 핵의 응축, 혁(Red)은 바깥으로 나가는 힘과 후행 압력, 자(Purple)는 이동 선두와 분리되는 잔류, 주력은 부착된 본체와 독립 미세 입자, 참격은 무기 궤적과 잔상, 영역전개는 경계의 전환과 내부 환경 정착을 시간상 구분해 볼 수 있다. 기존 승인 자산과 Gameplay/Presentation 경계를 기준으로 삼는다. [VFX 방향](../design/VFX_DIRECTION.md) · [영역 구조](../architecture/DOMAIN_SYSTEM.md)

**추천 · 도입 가치 충분**. 핵심 원칙을 다음 움직임 문제에서만 활용한다. 기존 프레임 근거에 주획·독립 획·잔류 중 중요한 1–3개 표식과 대응이 끊기는 시점을 짧게 덧붙이면 된다. 경로를 재는 작업은 구현 선택이 달라질 때만 한다. 별도 `jjk-vfx-reference` Skill은 이 방식이 여러 기술에서 반복적으로 유효하다고 확인되기 전에는 권장하지 않는다. 설치, 구현 비교, 시각 품질 검증은 수행하지 않았다.
