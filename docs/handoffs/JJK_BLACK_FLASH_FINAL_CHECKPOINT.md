# 흑섬 최종 체크포인트

2026-12-05 KST · 기준 `feat/shibuya-combat-mvp`, 저장 직전 로컬 HEAD와 `origin`의 같은 브랜치는 `82dccc86eb07f8a39d9715f8da1f08e1439c1dda`였다. 같은 날 사용자가 아래 A·B·C와 FBX 생성 스크립트 9개의 staging·commit·push를 승인했다. 이 문서를 포함한 커밋의 SHA와 원격 반영은 Git 이력에서 확인한다.

저장 승인은 파일 보존에 대한 것이다. 흑섬의 승인 범위는 [외형·QA 연출](../locked/USER_VERIFIED_SETTINGS.md)뿐이며 실제 전투 통합 승인이 아니다. 실제 전투는 REV1이다.

## 저장 목록

파일별 목록은 [manifest](JJK_BLACK_FLASH_CHECKPOINT_MANIFEST.tsv)(그룹·분류·바이트·Git blob ID·경로)에 있다. 폴더 단위가 아니라 이 목록의 경로만 저장한다.

| 그룹 | 파일 | 바이트(작업 파일) | 내용 |
| --- | ---: | ---: | --- |
| A | 570 | 3,330,879 | `unity/Assets`의 코드·셰이더·프리셋·모션 JSON과 `.meta` |
| B | 20 | 4,225,942 | 흑섬 FBX 10개와 `.meta` |
| C | 22 | manifest에서 합산 | 문서(기존 수정 15, 새 보고서 5, 이 문서와 manifest) |
| D | 9 | 61,679 | FBX 생성 Python 스크립트(`tools/`) |
| 합계 | 621 | | |

manifest의 분류:

- `승인연쇄` — 승인한 세 에셋과 비교 창에서 코드 타입·GUID·같은 폴더 설정으로 연결되는 파일. 화면에 실제로 그려지는 파일만 가린 것은 아니다.
- `이전후보` — 위 연결에 없는 파일. 과거 후보를 다시 열어 비교할 때 필요하다. 통째로 연결이 없는 폴더는 CLAUDE-V1·V2·V3·V4·V5·V7·V8·V11, FullComposite, PairedV3이다.
- `원본도구` — D의 생성 스크립트. `문서` — C. B의 FBX는 A처럼 `승인연쇄`로 표시한다.

`승인연쇄`만 골라 저장하는 최소 구성은 컴파일해 보지 않았으므로 권하지 않는다.

## FBX 출처와 참조

- 10개 모두 바이너리 FBX이며 내부 Creator가 `Blender (stable FBX IO) 5.2.1 LTS`다. 생성 스크립트는 `bpy`·`bmesh`·`mathutils`만 사용하고 외부 메시·이미지·라이브러리를 불러오지 않는다. 형상 좌표는 스크립트에 직접 적혀 있다. 자체 제작으로 판단하며, 좌표를 정할 때 참고한 영상과의 관계는 파일로 확인할 수 없다.
- 텍스처·릭·애니메이션 클립 참조가 없고 파일 안에서 PC 계정명이나 사용자 폴더 경로는 발견되지 않았다. 각 1MB 미만이라 Git LFS는 필요 없다.
- AGENTS 규칙상 FBX 추가에는 명시적 허락이 필요하며 2026-12-05 사용자가 허락했다. 이 저장 전에는 저장소가 추적하는 FBX가 없었다. 2026-12-05 비로그인 API 조회에서 저장소가 응답했으므로 **공개 저장소**로 본다.

| FBX | 생성 스크립트(`tools/`) | 직접 참조 에셋 |
| --- | --- | --- |
| `BlackFlashBurst3D` | `blackflash_rupture_burst_3d.py` | BlackFlashBurst3D QA |
| `BlackRuptureFragments` | `blackflash_rupture_fragments.py` | BlackFlashBurstPolish QA |
| `BlackFlashCoupledRupture` | `blackflash_coupled_rupture.py` | BlackFlashCoupled QA |
| `BlackFlashDirectionalPrimary`, `BlackFlashSecondaryRuptures` | `blackflash_directional_multi.py` | BlackFlashDirectional QA |
| `BlackFlashFracturedRupture` | `blackflash_fractured_rupture.py` | BlackFlashFractured QA |
| `BlackFlashPairedBurst` | `blackflash_paired_burst.py` | BlackFlash Paired QA |
| `BlackFlashPairedPolish` | `blackflash_paired_polish.py` | BlackFlash Paired Polish QA |
| `BlackFlashPeakMass3D` | `blackflash_peak_mass_3d.py` | BlackFlashPeakMass3D QA |
| `BlackFlashStrokeHybrid` | `blackflash_stroke_hybrid.py` | BlackFlash Stroke Hybrid QA |

**PeakMass3D도 필요하다.** 12-04의 "10개 중 9개 연쇄 참조"는 설정 에셋 참조만 따라간 결과였다. 코드까지 따라가면 `BlackFlashBurst3DPreview`의 비교 모드가 PeakMass3D 설정을 경로로 불러온다. 승인 화면에 그려지는지와 별개로, 빼면 PeakMass3D 후보와 그 비교 모드를 재현할 수 없다.

저장한 생성 스크립트 9개는 `bpy`·`bmesh`·`mathutils`와 표준 라이브러리만 불러오며, 계정명·절대 경로·URL·비밀값·외부 자산 로드는 검색에서 발견되지 않았다. 실행하지 않았다.

## 의존성 점검 (정적 검사)

- 새 파일의 `.meta` 누락 0, 폴더 `.meta` 누락 0, 짝 없는 `.meta` 0, GUID 중복 0.
- 새 에셋의 GUID 참조 중 해석되지 않는 것 0. 코드의 `Assets/…` 경로 중 저장 목록과 기존 추적 파일에 없는 것은 메뉴 이름과 Gojo 모델 경로뿐이다.
- 새 `.mat`·텍스처 파일은 없다. 머티리얼은 코드가 셰이더로 실행 중에 만든다.
- `unity/Assets`에서 Git이 무시하는 코드·셰이더는 0개다. 수정된 추적 Unity 파일은 `unity.slnx`뿐이므로, 새 파일을 모두 저장하면 커밋의 `unity/Assets` 추적 대상은 현재 작업 트리와 같아진다.

**원격 사본에서 재현되지 않는 것:**

- Gojo 모델 검수(`LocalModels`, Git 제외). `ImpactFrameCharacterStage`와 캡처 검증이 사용한다. 비교 창의 블록 캐릭터 화면은 이 경로를 읽지 않는다.
- 0px 회귀의 기준 프레임(`_local_refs/`), V10 검증이 읽는 이전 로그(`unity/Logs/`), QA 영상·결과.
- 깨끗한 사본의 import·컴파일·렌더는 실행하지 않았다. 작업 트리 복제·worktree가 필요한 검사이며 별도 승인 대상이다.

## 승인 조합과 줄바꿈

승인 화면은 V12 최종 프리셋, D3 프리셋, 임팩트 프레임 QA 설정의 **세 에셋**이 함께 있어야 한다. SHA-256, Git blob ID, 줄바꿈 변환 시 달라지는 값은 [잠금 문서](../locked/USER_VERIFIED_SETTINGS.md#git-줄바꿈-변환과-해시-2026-12-05-점검-coreautocrlftrue-gitattributes-없음)에 있다. 줄바꿈을 고정하려면 `.gitattributes`를 추가하는 방법이 있으나 이번에는 추가하지 않았다.

## `tools/` 43개 분류 — 생성 스크립트 9개만 저장

| 분류 | 파일 | 판단 |
| --- | --- | --- |
| 흑섬 재현에 필수 | 없음 | 완성 FBX가 `Assets`에 있다 |
| 원본·재사용 도구 (**저장**) | 위 표의 생성 `.py` 9개 | FBX의 편집 가능한 원본이다. 닫힌 3D 파열, Birth/Peak/Tear 형태 키, 정점색 마스크, Unity용 FBX 내보내기 설정을 다른 술식에서 참고할 수 있다 |
| `.blend` 10개 | `tools/*.blend` | **그대로는 올리지 않는다.** 10개 모두 내부에 PC 계정명이 포함된 사용자 폴더 경로가 있다. 생성 스크립트로 다시 만들 수 있다(결과 동일성은 미확인) |
| 과거 비교 후보 도구 | `*_evidence.py` 17개 | 해당 QA 캡처의 영상·비교판 생성용. 후보 이름과 레이어에 묶여 있어 재사용하려면 손봐야 한다 |
| 일회성 조사 | 루트의 `.cs` 7개(audit·probe·supplement·context) | 당시 현상 확인용 |

`blackflash_directional_multi.py`는 `blackflash_rupture_burst_3d.py`와 그 `.blend` 출력(`tools/BlackFlashBurst3D.blend`, Git에 없음)을 읽는다. 다시 만들 때는 burst 스크립트를 먼저 실행해야 한다.

**작업 트리에서 생성 스크립트를 실행하지 않는다.** 각 스크립트는 `unity/Assets/Shibuya/Editor/<폴더>/*.fbx`를 바로 덮어쓰고 `tools/*.blend`를 다시 저장한다. 10개 FBX는 모두 승인 연쇄에 있다. 필요하면 승인을 받아 임시 사본에서만 실행하며, 다시 만든 결과가 현재 FBX와 같은지는 확인한 적이 없다.

## 제외

- `.tmp/` — 흑섬과 무관한 다른 작업 파일.
- `tools/`의 나머지 34개 — `.blend` 10개, 과거 비교 도구 17개, 일회성 조사 도구 7개. 로컬에 그대로 둔다.
- `unity/unity.slnx` — 줄 순서만 바뀜.
- Git 제외 대상 — `LocalModels`, `LocalAudio`, `_local_refs/`, `unity/Logs/`.

## 저장 방법

승인 범위 전체(621개)를 manifest의 경로만으로 staging했다. 폴더 단위 `git add`는 쓰지 않았다. Git Bash 기준:

```bash
awk -F'\t' 'NR>1' docs/handoffs/JJK_BLACK_FLASH_CHECKPOINT_MANIFEST.tsv | cut -f5 | tr -d '\r' \
  | git --literal-pathspecs add --pathspec-from-file=-
```

manifest의 바이트는 저장 당시의 작업 파일 기준이다. CRLF 파일은 LF로 저장되어 Git 안의 크기는 더 작다. 문서의 blob ID 칸은 비워 두었다.
