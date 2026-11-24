# CODE-033 제방 창고의 적 안내와 잠긴 문 표시 수정

- 담당 및 단독 작성자는 코딩대화다. 검수는 기획·통합이 맡는다.
- 기준은 로컬 `D:/StealTheMove`의 `develop` 작업본이다. HEAD는 `587bd3e`이며 창고 구현은 현재 작업본의 미커밋 파일을 포함한다.
- 선행 작업은 [CODE-032](CODE-032.md)와 [INT-044](INT-044.md)의 화면 관찰이다. INT-044는 격리본을 검수 중이다.

## 목표

입구·하부·전투 종료 뒤에 상부 봉인기 안내가 뜨는 현상을 수정한다. 잠긴 통로와 빨간 공격 범위를 플레이어가 한눈에 구분할 수 있게 한다.

## 수정 범위

- `Huntbound/Assets/Scripts/Delivery/DeliveryViewWarehouse.cs`, `Huntbound/Assets/Scripts/Delivery/DeliveryWarehouseSession.cs`
- `Huntbound/Assets/Resources/Delivery/WarehouseEncounters.json`, `Huntbound/Assets/Resources/Delivery/Warehouse.uss`
- `docs/handoffs/CODE-033.md`, `evidence/CODE-033/`
- 표시 문구와 색은 기존 데이터·스타일을 통해 설정한다. 보스 안내, 공격 신호, 문 개방 조건과 충돌 판정은 보존한다. 필요 시 범위 밖 변경은 인계한다.
- Unity 6000.4.7f1은 격리 복사본에서 검증한다. 공유 에디터와 씬은 기획·통합 담당이다.

## 완료 조건

| 확인 | 기대 결과 |
|---|---|
| 입구, 하부, 상부 봉인기 전투 중과 처치 후, 보스방을 비교 | 봉인기 안내는 해당 위협이 활성일 때 표시되고, 보스 안내는 기존대로 유지된다. |
| 봉인기의 빨간 단발과 잠긴 통로를 같은 화면에서 확인 | 색과 표식으로 구분된다. 빨강과 보라 공격 신호의 의미 및 문 방향·잠김 정보는 보존된다. |
| 창고 경로 및 봉인기 Play Mode 검증 | 전투 종료 뒤 문이 열리고 이동할 수 있다. 실패 후 입구에서 안내가 초기화된다. |

재현 절차, 원인, 수정 내용, 변경 전후 캡처와 검증 결과를 인계한다. 합성 입력과 실제 조작을 구분한다.
