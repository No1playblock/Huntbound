# CODE-050 출구 라벨의 렘 가림 개선

코딩대화 담당. [CODE-049](../handoffs/CODE-049.md) 및 [UX-018](../handoffs/UX-018.md)의 실제 캡처에서 출구 라벨이 렘 하단에 겹치는 사례를 같은 진입점에서 먼저 확인한다. 기존 안전 영역·장애물 회피 방식에 현재 렘의 화면 영역을 반영한다. 라벨과 문 위치의 연관 및 조작 버튼과의 비중첩을 유지한다. 문 판정과 카메라는 변경하지 않는다.

작성 범위는 `Huntbound/Assets/Scripts/Delivery/DeliveryViewWarehouse.cs`, `docs/handoffs/CODE-050.md`, `evidence/CODE-050/`다. USS와 `DeliveryView.cs`는 UX-019에 배정했다. 기준 파일을 고정해 Unity의 정상 갱신에서 두 화면비의 입구·하역 통로 문 접근을 전후 비교하고 한계를 기록한다.
