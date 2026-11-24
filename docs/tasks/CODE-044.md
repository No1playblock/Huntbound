# CODE-044 장착 배지의 창고 출정 전투 효과

코딩대화가 단독 작성한다. 현 develop의 [CODE-043 장착 모델](../handoffs/CODE-043.md), [CODE-041 정식 출정](../handoffs/CODE-041.md), [강화 제안](../handoffs/DES-052-upgrade.md)을 읽는다. UX-013의 타이틀·장착 화면 파일과 겹치지 않는다.

- 검수 수치는 봉인 배지로 돌진 재발송의 유효 HP 피해 +2, 완주 배지로 최대 HP +5다. 등록된 품목 ID와 효과를 별도 편집 데이터로 읽고, 정식 창고 본선/격자에 진입할 때 확인된 장착을 해당 출정 전투에 적용한다. 직접 검수 진입·첫 배달·미장착은 기본이다.
- 방 전이·보급·패배 후 재출정에서 해당 최대 HP를 일관되게 사용한다. 재발송은 공격별·표적별 기존 명중만 발생하며 보관 공격 원본, 가드 피해, 190ms 흡수, 기본 콤보, 카메라와 걷기를 유지한다. 장착 UI·승인 저장·지급표·정비는 수정하지 않는다.
- 범위는 `DeliveryRun.cs`, `DeliveryConfig.cs`, `DeliveryWarehouseSession.cs`, `DeliveryView.cs`(모두 `Huntbound/Assets/Scripts/Delivery/`), 신규 `DeliveryBadgeEffects.cs`와 `Huntbound/Assets/Resources/Delivery/DeliveryBadgeEffects.json` 및 전용 메타, `docs/handoffs/CODE-044.md`, `evidence/CODE-044/`다.
- Unity 6000.4.7f1 격리 프로필에서 실제 장착/해제 후 신규 정식 출정, 기본/효과 각각, 방 전이/보급/초기화, 기존 전투·정산의 회귀를 검증한다. 실제 플레이와 수치 fixture, 실기기 미검증을 구분해 인계한다.
