# CODE-038 창고 본선 단일 출구와 격자 검수 진입 분리

- 단독 담당은 코딩대화다. 기획·통합이 인수한다. 기준은 현재 `D:/StealTheMove`의 `develop` 작업본과 [DES-052](DES-052.md), [코딩 조사](../handoffs/DES-052-code.md), [콘텐츠](../handoffs/DES-052-content.md), [스토리](../handoffs/DES-052-story.md), [UI](../handoffs/DES-052-ui.md) 인계다.
- 통합이 검수판에 안전 입구 → 근접전 → 혼합전 → 검수실 → 감독기실의 5방을 채택한다. 스토리의 하역 통로·검수실 앞은 하나의 이야기 단계가 두 전투 방에 걸친다. 실패 시 이번 검수판에서는 창고 본선 입구에서 새로 시작한다.
- 기존 타이틀 검수 진입에서 `창고 본선`과 `장신구 파밍 · 창고 격자`를 따로 선택한다. 첫 배달은 원래 진입을 사용한다. 이 단계는 검수 진입이며 제품 해금·영구 지급·옛 거점 라우팅 교체는 별도 카드다.

## 작성 범위

- `Huntbound/Assets/Scripts/HuntView.cs`, `Huntbound/Assets/Scripts/Delivery/DeliveryView.cs`, `DeliveryViewWarehouse.cs`, `DeliveryWarehouseSession.cs`, `DeliveryRegionDefinition.cs`, `DeliveryRegionRun.cs`.
- 별도 데이터가 필요한 경우 `Huntbound/Assets/Resources/Delivery/WarehouseMainRegion.json`, `WarehouseMainEncounters.json`, `DeliveryEntry.json`과 신규 메타. 최초 근거를 코드에 고정하지 않고 맵·문·조우·표시값은 데이터로 설정한다.
- `docs/handoffs/CODE-038.md`, `evidence/CODE-038/`. 필요한 전용 테스트는 격리 Unity 6000.4.7f1 프로젝트에 작성한다. 공유 에디터·씬은 통합이 맡는다.

## 완료 조건

1. 본선은 안전 입구에서 앞으로 진행하고, 전투 중 진행 문은 닫히며 목표를 충족한 뒤 다음 문 하나가 열린다. 앞 방으로 돌아갈 수 없고 보급 샛길이나 격자 미니맵은 표시하지 않는다. 감독기 제압 후 최종 확인과 귀환이 가능하다.
2. 두 진입은 서로 다른 맵/모드 문맥을 사용한다. 격자는 기존 그래프, 미니맵, 보급, 왕복, 재출정을 그대로 실행한다. HP·보관과 방 전이의 공용 기능을 재사용할 경우 두 모드의 경계를 테스트한다.
3. 렘 카메라/걷기와 첫 배달·격자 경로를 회귀 검증한다. 본선 전 구간·이전 출구 거절·두 진입의 모드 일치·재시작과 완료를 로그로 남긴다. 미검증과 영구 획득/해금 대기도 인계한다.
