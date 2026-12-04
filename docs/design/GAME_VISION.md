# JJK_game — 게임 방향 / 장기 비전

상태: **장기 설계 기준**

> **2026-12-05 갱신.** 사용자가 확인한 최신 방향: 고죠는 첫 번째 캐릭터이며 고정 주인공이 아니다 · 기존 고죠 모델과 VFX 작업을 보존한다 · 시부야 공통 전투 시스템을 먼저 개발한다 · 검증된 공통 구조에 실제 캐릭터를 통합한다 · 자유 이동 3D 격투 · 초기 1:1 검증 뒤 장기 다인전으로 확장한다. 전환 근거는 [시부야 전투 기획](SHIBUYA_COMBAT_REBOOT.md#0-새로운-프로젝트-방향--기존-작업-보호), 계획 탐색은 [개발 로드맵](../wiki/development-roadmap.md)이다. ‘이전 기록’으로 표시한 문장은 현재 지침이 아니다.

## 한 문장 정의
**주술회전 팬텀 퍼레이드의 기술 연출과 원작의 술식/영역/패시브 규칙을 3D Unity에서 최대한 고증하여 구현하고, Strikeborn급 이상의 타격감과 연출 밀도를 지향하는 넓은 도시형 전투 맵 기반 1:1 캐릭터 액션 격투게임.**

2026-12-05: 위 정의의 ‘1:1’은 초기 검증 단계의 범위다. 장기 목표는 자유 시점·자유 이동 난전, 다인전, 멀티플레이까지다. [시부야 전투 기획](SHIBUYA_COMBAT_REBOOT.md#1-장르--플레이-루프)

## 매우 중요한 캐릭터 원칙
**Gojo는 주인공으로 고정된 캐릭터가 아니다.**
Gojo는 첫 번째 캐릭터다. 기존 모델·VFX를 보존하고, 지금은 블록 캐릭터로 공통 전투를 먼저 검증한 뒤 실제 캐릭터를 통합한다.

> 이전 기록(2026-10-17 전환 전 · SUPERSEDED): “현재 첫 번째 production-quality 캐릭터로 Gojo를 먼저 개발하고 있을 뿐이다.”

장기적으로 플레이어는 캐릭터를 선택한다.

예:
- Gojo
- Yuji
- Sukuna
- Yuta
- Megumi
- Maki
- 이후 추가 캐릭터

따라서 공통 Combat / VFXLab / Audio / Presentation 시스템을 Gojo 전용 구조로 설계하지 않는다.

## 핵심 목표

2026-11-28 사용자 방향 보강. 팬텀 퍼레이드는 술식 표현과 캐릭터별 전투 조건을 해석하는 주요 참고 기반이다. 자유 시점 전투의 조작감·카메라·연출은 드래곤볼 스파킹! 제로와 나루티밋 스톰 등의 사례를 사용자 취향에 맞게 발전시킨다. Strikeborn은 타격감과 연출 밀도의 기준으로 참고한다. 더 나은 규칙·캐릭터 시스템·연출은 기존 승인 결과를 보호하며 연구·제안할 수 있다. 채택은 사용자와 논의해 결정한다. [캐릭터 조사 기준](../PHANTOM_PARADE_REFERENCE.md) · [VFX 기준](VFX_DIRECTION.md)

### 1. 원작 고증 우선
게임상 불가피한 예외를 제외하고:
- 만화 설정
- 애니 연출
- 팬텀 퍼레이드의 기술 표현
을 가능한 한 충실하게 반영한다.

단순히 기술 이름/색만 재현하지 않고:
- 발동 조건
- 대상 판정
- 상성
- 영역 규칙
- 패시브
- 특수 체질
까지 gameplay rule로 시스템화한다.

### 2. VFX / 타격감 품질
상세 기준:
`docs/design/VFX_DIRECTION.md`

핵심:
원작 정체성을 유지하면서 실제 플레이 presentation density는 Strikeborn급 이상을 목표로 한다.

기술을 단순 `발사 → 폭발 → 끝`으로 처리하지 않고,
필요한 기술은:
- anticipation
- release
- travel
- impact
- environment reaction
- aftermath
- camera/screen feedback
까지 하나의 presentation으로 설계한다.

### 3. 1:1 중심
초기 핵심 전투는 1:1.

2026-12-05: 1:1은 초기 검증 범위이며 장기적으로 자유 난전·다인전·멀티플레이로 확장한다. 아래의 2v2 / 3v3 / tag 보류는 팀전·태그 형식에 대한 것이며 그대로다.

지원 우선순위:
1. Training
2. VS Bot
3. Local/Online 1v1
4. 추후 Custom / Ranked

2v2 / 3v3 / tag battle은 현재 보류.
코어 1v1이 안정된 뒤 재검토.

### 4. 넓은 도시형 전투 맵
작은 링형 격투장이 아니라:
- 신주쿠
- 시부야
- 도쿄형 도시 공간
처럼 넓은 맵에서 싸우는 구조를 지향.

기술과 환경 상호작용:
- Red가 적을 날림
- projectile이 건물/오브젝트와 충돌
- Purple이 경로를 찢거나 scar를 남김
- 참격/폭발/영역이 환경과 상호작용

환경 파괴는 단계적으로 구현하며, 초기에는 제한된 destructible set부터 시작한다.

### 5. VFXLab / Preview
VFXLab은 Gojo 전용 scene이 아니다.

장기 목표:
Character Select
→ 선택한 캐릭터의
- movement
- basic attack
- techniques
- VFX
- audio
- domain
을 빠르게 preview / regression check.

현재 Gojo 작업을 보존하면서 공통 presentation lab으로 확장한다.

### 6. 캐릭터별 강한 정체성
모든 캐릭터를 같은 공통 스킬 템플릿에 억지로 맞추지 않는다.
공통 시스템은 재사용하되 캐릭터별 원작 특성을 충분히 표현할 수 있어야 한다.

예:
- Gojo: Six Eyes / Infinity / RCT / Limitless / Unlimited Void
- Sukuna: Shrine / RCT / Open Barrier Domain
- Yuta: Rika / Copy / RCT / massive cursed energy
- Maki / Toji: Zero cursed energy Heavenly Restriction
- Mahoraga: adaptation to phenomena

## 원작 규칙을 시스템으로 만들기

### Trait / 상태 기반
캐릭터 이름 하드코딩을 피한다.

예:
- `CursedEnergyPresence.Normal`
- `CursedEnergyPresence.Low`
- `CursedEnergyPresence.Zero`
- `HeavenlyRestriction`
- `CanUseRCT`
- `OpenBarrierDomain`
- `AdaptivePhenomenon`

### Domain
Domain은 단순 Ultimate가 아니라 별도 규칙 시스템.

후보 데이터:
- Refinement
- Output
- Activation Speed
- Barrier Type
- Range
- Stability
- Sure-Hit Type
- Target Policy

### Domain Clash
동시 또는 근접 타이밍의 Domain 전개 시:
- 기본 Domain 성능
- 현재 cursed energy/output
- cast timing
- player clash input
등을 조합하는 구조를 지향.

단순 "버튼 먼저 누른 쪽 승리" 또는 "숫자 하나 큰 쪽 승리"만으로 제한하지 않는다.

### Heavenly Restriction / Zero CE
"Toji인가?" 같은 이름 체크 대신 Trait/Target Policy로 처리.

Domain별로:
- Zero CE target을 인식하는가
- trap 가능한가
- physical matter를 대상으로 하는가
를 독립 규칙으로 정의할 수 있어야 한다.

### RCT
RCT 가능 캐릭터는 공통 passive/ability framework를 사용.

후보 튜닝:
- Heal Rate
- CE Cost
- Startup Delay
- Combat Exit Delay
- Can Heal Others
- 특수 재생 조건

### Mahoraga Adaptation
특정 기술 ID만 외우는 방식이 아니라 가능하면 **현상/계열 태그**에 적응.

예:
- Technique
- Damage Type
- Phenomenon
- Exposure
- Adaptation Progress
- Resistance
- Fully Adapted

## Data-driven 원칙
캐릭터/기술 밸런스는 가능한 한 코드 하드코딩이 아니라 Inspector/Data에서 조절.

장기 후보:
- CharacterDefinition
- AbilityDefinition
- PassiveDefinition
- DomainDefinition
- TraitDefinition
- DamageProfile
- TargetingProfile
- CharacterPresentationProfile
- TechniquePresentationProfile

사용자-facing Inspector/Data 표시는 가능한 한 한글.

## 현재 개발 전략
2026-12-05 기준.

1. 시부야 교차로의 블록 캐릭터로 공통 전투(조작·공격·피격·방어·충돌·데이터)를 먼저 검증한다.
2. 검증된 공통 구조에 고죠를 비롯한 실제 캐릭터와 고품질 연출을 통합한다. 기존 고죠 모델·애니메이션·VFX와 승인값은 보존한다.
3. 초기 1:1 검증 뒤 자유 난전·다인전·멀티플레이로 넓힌다.

작업 순서와 다음 후보는 [현재 작업](../active/CURRENT_TASK.md#현재-상태)이 우선한다.

### 이전 전략 (2026-10-17 전환 전 기록 · SUPERSEDED)
> 지금은 Gojo를 첫 production-quality 기준 캐릭터로 완성한다. Gojo에서 검증된 구조를 일반화하여 이후 캐릭터에 확장한다.
> 초기부터 10개 캐릭터를 동시에 만들지 않는다. 한 캐릭터를 깊게 완성하고 공통 시스템을 추출한다.

위의 ‘Gojo를 먼저 완성’ 순서는 대체됐다. ‘초기부터 여러 캐릭터를 동시에 만들지 않는다’를 바꾼 결정은 기록에서 확인하지 못했다.
