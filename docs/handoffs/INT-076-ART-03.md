# INT-076-ART-03 재료 가방 아트 인계

- 결과: 통합 대기. 2026-11-22 KST, [최신 재료 목업](../../AssetSources/Art/INT-074/screens/03-materials.png)의 배정 SHA-256 확인.
- 9×5 서랍과 재료 상세를 독립 레이어로 조립했다. ImageGen으로 정비 부품·소인 합금·보강 원단·봉인 잔재 아이콘을 그렸다. 모델명은 미확인이다. 기존 승인 인벤토리 상태 PNG 및 05 획득처 장면, 12 툴팁을 재사용했다. 원본과 출처는 manifest에 있다.
- 선택, 잠긴 획득처, 누름, 미보유를 1920×1080과 1280×720에서 조립했다. 새 아이콘·배경 질감에는 참조 목업과 차이가 있다.
- `growthMaterial-<id>`의 선택은 조회다. `growthBalance`가 비어 있으면 미확인으로 표시한다. 기존 `growthMaterialSource`는 실제 `SourceLinked`와 재료별 해금 경로를 유지한다. 새 필터나 용량 라벨은 지원되는 데이터가 있을 때 연결하며 목업의 카운트를 정책으로 적용하지 않는다. 툴팁과 상세는 선택 ID를 공유한다.
- Unity 적용, 실제 보유·획득처 조회와 기기 입력은 미실행이다.

[코딩 인계](../../AssetSources/Art/INT-076/03/coding-handoff.html) · [상태 맵](../../AssetSources/Art/INT-076/03/button-state-panel-map.json) · [ready.json](../../AssetSources/Art/INT-076/03/ready.json)

