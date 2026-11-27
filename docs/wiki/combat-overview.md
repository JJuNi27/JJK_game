# 공통 전투

2026-11-27 KST · CURRENT · 시부야 MVP의 규칙 및 연출 연결.

- 이동, 공격·방어·피격, 치명타/흑섬, Zone 등 공통 전투의 MVP 범위는 [시부야 전투 기획](../design/SHIBUYA_COMBAT_REBOOT.md)과 [PASS4G 체크포인트](../SHIBUYA_PASS4G_CHECKPOINT.md)에서 확인한다. 개별 사용자 승인과 잠금값은 [승인 원본](../locked/USER_VERIFIED_SETTINGS.md)에 따른다.
- 기존 전투 엔진이 타격 판정과 실제 피해를 소유한다. 흑섬 presentation은 `ShibuyaCombatDamageResults.Resolved`에서 적용된 흑섬, 유한한 양수 HP 감소, 유효한 월드 좌표를 확인한다. Unity 실행 없이 연결부를 확인했다. [Match 연결](../../unity/Assets/Shibuya/Scripts/ShibuyaMatch.cs) · [런타임 observer](../../unity/Assets/Shibuya/Scripts/ShibuyaBlackFlashPresentation.cs)
- 캐릭터별·기술별 튜닝은 Profile / Definition / Inspector를 우선한다. 캐릭터나 GameObject 이름 문자열로 규칙을 분기하지 않는다. [Combat Data-driven](../architecture/COMBAT_DATA_DRIVEN.md)
- 영역 판정 반경, 보이는 결계 반경, 내부 공간은 별개다. 시네마틱의 카메라 소유권과 타격 음향 동기화는 해당 변경 때만 읽는다. [영역전개](../architecture/DOMAIN_SYSTEM.md) · [카메라](../architecture/CAMERA_PRESENTATION.md) · [오디오](../architecture/AUDIO_PRESENTATION.md)
