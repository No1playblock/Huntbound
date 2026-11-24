# CODE-047 60도 보스 검사와 창고 환경 연결

코딩대화 담당. 먼저 [CODE-046 인계](../handoffs/CODE-046.md)의 제안대로 원본 보스 검사에서 예고 위치 기대값을 카메라 기준으로 동기화하고 격리 검증한다.

이어서 [ART-060 첫 묶음](../handoffs/ART-060.md)을 제방 창고 첫 방에 연결한다. XZ의 바닥·수면과 앞 단면, 월드 수직의 선반·수위 표지·말뚝을 각각 배치한다. ART-060 인계의 카메라 평행 소품 제안보다 GAME의 수직 소품 기준을 따른다. 렘과 적만 카메라 면과 평행하게 두고, 발 피벗은 지면에 맞춘다. 다른 방의 바닥과 전투·벽·경계 판정은 유지한다. 기존 구성에 맞는 데이터 파일 또는 새 데이터 자산으로 위치·스케일·에셋 참조를 관리한다.

작성 범위는 `Assets/Editor/Delivery/DeliveryBossPlayVerify.cs`, `Assets/Scripts/Delivery/DeliveryView.cs`와 신규 전용 부분 클래스, `Assets/Resources/Delivery/Environment/`와 메타, `docs/handoffs/CODE-047.md`, `evidence/CODE-047/`다. Unity 경로의 기준은 `Huntbound/`다. 별도 에디터 검증 사본으로 원본 보스 검사 및 16:9·20:9 최초 창고 배치, 가림과 예고를 확인한다. 공유 에디터·씬은 통합에 인계한다.
