# Unity 전투 MVP

> **2026-12-05 안내:** 2026-07 CombatMVP(고죠·스쿠나) 프로토타입 설명이다. 아래 경로·조작·구현 목록은 당시 기록이며 현재 시부야 공통 전투의 기준이 아니다. 최신 방향과 작업은 [Wiki 인덱스](../docs/wiki/index.md)에서 찾는다.

Unity 6.3 LTS URP에서 고죠와 스쿠나의 전투 규칙을 검증하는 프로토타입입니다. 현재 장면은 런타임 자동 확장을 사용하므로 일반적인 코드 변경 뒤에는 장면을 다시 만들 필요가 없습니다.

## 프로젝트 위치

```text
D:\GitHub\JJK_game\unity
```

최초 장면 생성 메뉴:

```text
Tools → JJK Game → Build Combat MVP Scene
```

## 공통 조작

```text
WASD 이동
SPACE 회피
TAB 타깃 전환
LMB 3단 기본 공격
F1 조작 도움말
ENTER 승패 뒤 재시작

1 현대 고죠 선택 후 장면 재시작
2 시부야 스쿠나 선택 후 장면 재시작
```

### 현대 고죠

```text
Q 창
E 혁
R 허식 자
V 무량공처 입력
X 영역 입력 취소
```

### 시부야 스쿠나

```text
Q 해
E 팔
R 푸가
V 복마어주자
```

`푸가`는 사용자가 글로벌 한국어 클라이언트 기준으로 검수한 UI 명칭입니다.

## 런타임 플레이어 구조

```text
Player
├─ CharacterController
├─ Health
├─ ThirdPersonPlayerController
├─ BasicAttack
├─ TargetLockController
├─ CursedEnergyController
├─ CombatActionGate
├─ PrototypeCombatAudio
├─ PrototypeCharacterController
│
├─ 고죠 선택 시
│  ├─ GojoVariantController
│  ├─ GojoTechniqueController
│  ├─ GojoTechniqueChainController
│  ├─ GojoDomainController
│  ├─ GojoInfinityDefense
│  ├─ TechniqueBurnoutController
│  └─ GojoPrototypeAvatar
│
└─ 스쿠나 선택 시
   ├─ SukunaTechniqueController
   ├─ SukunaFugaProjectile
   ├─ SukunaDomainController
   ├─ SukunaMalevolentShrineVisual
   └─ SukunaPrototypeAvatar
```

현재 캐릭터 전환은 완성형 선택 화면이 아니라 `1`·`2` 입력과 장면 재시작을 사용하는 최소 테스트 경로입니다.

## 공통 피해 구조

`DamageContext`가 피해량과 공격 성질을 함께 전달합니다.

```text
DamageDeliveryType
PhysicalStrike
CursedTechnique
DomainSureHit
Environmental

DamageTraits
DomainAmplification
TechniqueNullification
IgnoresInfinity
Unblockable
```

처리 순서:

```text
회피 무적
→ 활성화된 방어 판정
→ 실제 HP 감소
```

캐릭터 전환으로 비활성화된 무하한 같은 방어 컴포넌트는 피해 판정에서 제외됩니다.

## 현대 고죠

### 주력

```text
프로필 SIX EYES · 육안 효율
최대 100
Q/E/R/V 실제 소비 각각 1
초당 회복 12
```

### 기술

- Q 창: 락온 대상 근처 또는 정면에 지속 수렴장 생성
- E 혁: 이동·관통하는 반발 발사체
- R 허식 자: Q와 E 사용 자체로 준비
- V 무량공처: 장인 입력 성공 시 영역 전개
- 영역 종료 후 약 5초 술식 번아웃

### 무하한

- 일반 타격과 일반 술식 차단
- 영역전연, 영역 필중, 술식 무효화와 명시적 특수 우회는 통과
- 차단·우회 사유를 HUD로 표시

## 시부야 스쿠나

내부 ID:

```text
SukunaShibuyaYujiBody
```

### 주력

```text
프로필 VAST RESERVE · 시부야 스쿠나
최대 160
시작 95
초당 회복 4
사용 후 회복 지연 1.2초
```

### Q · 해

```text
소비 15
쿨타임 약 3초
적 1명: 집중 4히트, 타격당 8
적 2명 이상: 전방 넓은 2히트, 타격당 10
```

락온 대상을 우선하고 `DamageContext.CursedTechnique`을 사용합니다.

### E · 팔

```text
소비 45
쿨타임 약 5초
사거리 약 3.4m
단일 대상 7히트, 타격당 8
마지막 타격 강화 넉백·경직
```

빗나가도 주력 소비와 팔 사용 기록은 남습니다.

### R · 푸가

```text
해 사용 1/1 + 팔 사용 1/1 필요
영역 밖 살아 있는 적 정확히 1명 필요
소비 35
준비 약 0.52초
현재 최대 추적 거리 약 24m
단일 대상 피해 78
쿨타임 약 11초
```

- 적이 두 명 이상이면 발동하지 않고 준비 상태를 보존합니다.
- 추적 화염 발사체가 지정된 한 대상에게 접근해 폭발합니다.
- 폭발은 시각적으로 넓지만 영역 밖 피해는 지정된 한 대상에게만 적용합니다.
- 성공 발동 뒤 해·팔 준비 상태를 소모합니다.
- `DamageContext.CursedTechnique`이라 무하한을 자체적으로 우회하지 않습니다.
- 약 24m 제한은 원작 조건이 아닌 조정 가능한 테스트 수치입니다.

### V · 복마어주자

```text
V 직접 입력
준비 약 0.65초
소비 80
반경 약 30m
지속 약 3.2초
필중 참격 8회
회당 피해 12
쿨타임 약 18초
```

현재 구현:

- 장벽 벽이나 밀폐 구체를 만들지 않는 개방형 영역
- 발동 위치에 고정된 Primitive 사당과 지면 범위선
- 범위 안 살아 있는 적 모두에게 반복 참격
- `DamageDeliveryType.DomainSureHit`
- 기존 무하한 우회 구조와 연결
- 영역 준비·전개 중 Q/E/R, 기본 공격과 새 회피 차단
- 전개 중 WASD 이동 허용
- V 직접 입력은 Python 장인·음성 인식 연결 전까지의 임시 입력

현재 포함하지 않음:

- 영역 안 푸가 광역 전환
- 팬텀 퍼레이드식 최대 주력 증가·대량 회복
- 영역 후 스킬 변화
- 영역 충돌·상쇄·덮어쓰기
- 완성형 환경 파괴

## HUD와 외형

- 고죠와 스쿠나 선택에 따라 다른 플레이어 제목·주력 프로필·기술 패널 표시
- 스쿠나 선택 시 고죠 무하한·번아웃·영역 컴포넌트 비활성화
- 고죠: 흰 머리·안대·검은 복장의 Primitive 프록시
- 스쿠나: 분홍 머리·얼굴 문양·붉은 눈의 Primitive 프록시
- 둘 다 최종 모델이 아닌 캐릭터 식별용 외형

## 전투 환경

- 약 65×65 전투장
- 주령 두 마리
- TAB 락온
- 개별 HP와 전체 처치 승리
- 주령 A 일반 공격은 고죠 무하한에 막힘
- 주령 B 영역전연 테스트 공격은 고죠 무하한을 우회
- Y=-12 아래 낙사

## 사운드와 피드백

현재 합성 효과음:

- 기본 공격·3타 마무리
- 피격·회피
- 고죠 창·혁·허식 자·무량공처
- 스쿠나 해·팔은 임시 공용 참격·타격음
- 푸가는 임시 시전음·폭발음과 카메라 피드백
- 복마어주자는 현재 공통 영역 효과음 재사용
- 승리·패배

로컬 음원 교체 방법은 `docs/AUDIO_SETUP.md`를 따릅니다.

## 아직 없는 기능

- 영역 안 푸가 광역 전환
- 영역 충돌·상쇄·덮어쓰기
- 완성형 캐릭터 선택 화면
- 최종 고죠·스쿠나 모델과 전용 애니메이션
- 완성형 참격·화염·영역 VFX
- 스쿠나 전용 보이스와 사운드 믹싱
- 회옥·옥절·신주쿠 고죠 버전
- 메구미 육체·헤이안 진신·세계참 스쿠나
- Python 음성인식과 Unity 전투 연결
