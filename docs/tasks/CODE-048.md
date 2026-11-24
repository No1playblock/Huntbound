# CODE-048 창고 하역 통로의 전투 환경 배치

코딩대화 담당. [CODE-047 인계](../handoffs/CODE-047.md)와 [ART-060 인계](../handoffs/ART-060.md)의 손수레·작업등을 사용한다. 첫 창고 전투방인 하역 통로에 입구에서 검증한 바닥·수면·단면 구조를 재사용한다. 손수레와 작업등은 내부와 가장자리의 2D 수직 소품으로 배치한다. 시야와 이동 동선을 확인하고 위치·크기·순서는 기존 환경 데이터 방식으로 관리한다. 렘과 적의 카메라 평행 배치, 방 전환·전투·충돌 규칙은 보존한다.

작성 범위는 `Huntbound/Assets/Scripts/Delivery/DeliveryViewEnvironment.cs` 및 연결에 필요한 `DeliveryView.cs`, `Huntbound/Assets/Resources/Delivery/Environment/`와 메타, `evidence/CODE-048/`, `docs/handoffs/CODE-048.md`다. UI/UX가 사용 중인 USS·HUD 아이콘과 공유 Unity 씬은 읽기 전용이다. 현재 별도 검증 중인 UX-017과의 결합 확인은 통합 단계에서 한다.

격리 에디터 16:9·20:9에서 입구→하역 통로 진입, 추적, 적 예고, 공격·회피 또는 흡수, 문으로 이동을 확인한다. 렘·적·예고가 소품 때문에 가려지면 위치·크기 조정 후 같은 화면을 다시 확인한다. 전투 중 HUD로 가려지는 부분은 캡처와 함께 따로 기록한다.
