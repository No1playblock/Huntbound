# CODE-027 제방 창고의 흡수 공격 계약과 다중 적

코딩대화가 [DES-051](../handoffs/DES-051.md#첫-시제품에-적용할-결정)과 [코딩 인계](../handoffs/DES-051-code.md), [INT-041 코드 인계](../handoffs/INT-041-code.md)를 기준으로 실제 구현한다. 기존 전환 코드와 렘의 가로 2단·화면 흡수·공중제비·재발송을 회귀 검증한다.

단독 쓰기 범위는 Huntbound/Assets 아래 Scripts/Delivery, Editor/Delivery, Resources/Delivery의 전투 계약과 전투 검증에 필요한 파일이다. 공용 씬과 HuntView는 통합 담당이 관리한다. INT-041 아트 교체를 위한 FirstRoom.json과 DeliveryView 연동은 이 작업에서 파일이 반환된 뒤 통합한다.

먼저 공격 정의·개별 발생·흡수 가능 여부·재발송 타입을 데이터에 두고, 표시와 판정이 같은 공격을 참조하게 한다. 첫 방의 기존 조작과 190ms·재시도 0ms를 회귀 검사한다. 이후 고정 검수방에서 보라 돌진 두 건과 빨강 공격이 겹쳤을 때 해당 후보 한 건, 다른 공격의 피해와 1회 사용을 검증한다. 방 이동·미니맵·본 보스방은 이 결과를 받아 후속 카드에서 연결한다. 격리 Unity 규칙·Play Mode 결과와 미검증을 docs/handoffs/CODE-027.md에 기록한다.
