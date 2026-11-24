# CODE-051 첫 배달 제빵소 골목 아트 연결

코딩대화 담당. [INT-047](../handoffs/INT-047.md)로 검증한 창고 배치 방식과 데이터 경로를 활용해, 기존 첫 배달의 제빵소 앞 전투 한 방에 [ART-060](../handoffs/ART-060.md)의 차양과 모래주머니를 연결한다. ART-061이 도착하면 골목 바닥과 제빵소 입면을 반영한다. 지면 경계와 따뜻한 창가로 골목을 구별하며, 최종 라벨 회피·HUD·카메라·첫 배달 경로와 충돌·보상 규칙을 유지한다. 새 방·퍼즐·스토리·보상을 추가하지 않는다.

작성 범위는 `Huntbound/Assets/Scripts/Delivery/DeliveryView.cs`, 전용 환경 부분 클래스, `Huntbound/Assets/Resources/Delivery/Environment/`와 메타, `docs/handoffs/CODE-051.md`, `evidence/CODE-051/`다. 공유 씬·USS는 읽기 전용이다. ART-061 전에는 기존 바닥으로 차양·모래주머니 배치부터 확인한다. 최종 16:9·20:9에서 정상 진입, 보라 예고, 흡수·재발송, 미루에게 배달, 재시작과 창고 배치 유지 여부를 검증한다.
