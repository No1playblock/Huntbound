# CODE-028 제방 창고 출정과 방 상태

코딩대화가 [확정 규칙](../handoffs/DES-051.md#첫-시제품에-적용할-결정), [방과 문 목록](../handoffs/DES-051-content.md), [CODE-027 인계](../handoffs/CODE-027.md)를 기준으로 출정 관리자와 지역 데이터를 구현한다.

수정 범위는 새 DeliveryRegionDefinition.cs와 DeliveryRegionRun.cs 및 해당 .meta, 새 Resources/Delivery/WarehouseRegion.json 및 .meta, 새 Editor/Delivery/DeliveryRegionVerify.cs 및 .meta, docs/handoffs/CODE-028.md, evidence/CODE-028이다. 기존 DeliveryRun·DeliveryView·FirstRoom 및 Play Mode 파일은 통합이 아트를 연결하는 동안 읽기만 한다. 조우 전투와 화면 연결은 후속 작업에 인계한다.

제방 창고 9개 방과 9개 양방향 문, 북·남 경로, 방문·제압·발견·개방 상태, 보급 1회 회복, 검수실 제압 후 보스 공개와 진입, 살아 있는 출정 왕복 보존 및 패배 뒤 입구 새 출정을 데이터와 규칙으로 구현한다. 보스 결말은 지역 완료 자격까지만 반환하고 영구 정산은 후속 연결 대상으로 둔다. 데이터 검증과 Unity 격리 규칙 검사로 어느 경로로도 보스 도달, 잘못된 문 거절, 같은 출정 상태 이월, 패배 후 초기화, 만피 보급권 유지와 중복 사용 차단을 확인한다.
