# CODE-107 B 반송품 회수의 제품 플레이 준비

CODE-086의 TEST 진입과 현행 RecoveryBattleAdapter를 사용해 제품 B의 실제 격자 출정 화면과 경로·전투 흐름을 준비한다. 1-3 확정 뒤의 자격을 실제 CODE-104 재조회와 대조한다. 현재 첫 단계는 신규 B 전용 runtime/설정·격리 Play 검증이다. 기존 연습용 TEST ID·자료를 제품 계약으로 승격하지 않는다. 전투는 기본 규칙과 60도 카메라, 적 예고, 실제 HP와 흡수 보관의 이월을 사용하고 경로/보급 선택, 패배 새 출정, 마지막 정산 자격을 검증한다.

현재 소유 범위는 신규 `Delivery/RecoveryExpedition` 하위 B 제품 전용 소스·Resources, `evidence/CODE-107/`, `docs/handoffs/CODE-107.md`다. 제품 `HuntViewChapterDispatch.cs`·`DeliveryView*.cs`는 CODE-106 작성권과 겹치므로 변경하지 않는다. 임시 View 훅은 격리 사본만 쓴다. 실제 B 메뉴·지급 연결은 CODE-106의 공용 계약과 작성권 인수 뒤 진행한다. C와 기존 창고 격자는 바꾸지 않는다.
