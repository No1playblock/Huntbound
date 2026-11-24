# CODE-055 최근 지급 배지의 비교 바로가기

코딩대화 담당. [DES-055](../handoffs/DES-055.md)의 최소안대로 타이틀의 최근 확정 영수증에서 실제 지급 배지를 기존 비교 화면의 선택 후보로 연다. 최근 완료가 정식 격자 지급이고 등록된 실제 품목과 수량이 있을 때만 제공한다. 기존 영수증과 동일한 원본을 사용하고 문자열을 파싱하지 않는다. 최신 보유량을 다시 읽고 비교 열기·닫기에는 쓰기를 하지 않는다. 명시적인 장착 이후 새 출정에서 기존 효과가 적용되는 경로를 유지한다.

우선 범위는 `Huntbound/Assets/Scripts/HuntView.cs`, `HuntViewDeliveryEquipment.cs`, `Delivery/DeliveryProgressIntegration.cs`의 기존 기록 읽기 표현, `Huntbound/Assets/Resources/Delivery/DeliveryBadgeEquipmentUI.json` 및 필요한 전용 USS, `docs/handoffs/CODE-055.md`, `evidence/CODE-055/`다. 두 부분 클래스와 Delivery 경로의 스크립트 기준은 `Huntbound/Assets/Scripts/`다. UX-020이 담당하는 DeliveryView와 FirstRoom.uss, 룰·지급·효과값과 공유 씬은 읽기 전용이다.

기존 패널/포커스/입력 제약을 재사용한다. 양 화면비에서 지급 배지 선택, 읽기 실패·미확정·보상 없는 완료, 두 배지의 비교/닫기와 명시 교체, 다음 출정의 기존 효과를 격리 검사한다. 실제 지급 기록을 쓰는 경로와 모델 fixture를 구분해 인계한다.
