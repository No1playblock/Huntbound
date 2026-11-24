# CODE-084 다재료 원장의 테스트 파일 저장과 쓰기 권한

성장구현 담당. CODE-081의 `IDeliveryGrowthV2Store`에 주입할 수 있는 독립 파일 저장과 프로필별 writer 선택 경계를 만들고, 격리 폴더에서만 검증한다. 기존 저장의 읽기/쓰기 방식과 검증을 먼저 조사해 재사용 가능한 원자 저장 로직을 사용한다. 하나의 테스트 프로필에서는 v1 또는 v2 한 writer만 쓰도록 명시 선택을 검증한다. 기존 프로필의 파일이 없다고 해석하는 오류 경로와 신규 프로필의 최초 생성을 구분한다.

소유 범위는 `Huntbound/Assets/Scripts/Delivery/GrowthLedgerV2/`의 새 저장/라우팅 파일과 메타, 전용 Editor 검증·메타, `evidence/CODE-084/`, `docs/handoffs/CODE-084.md`다. 현재 `DeliveryGrowthLedger`·저장 경로·제품 Current·Resources·실사용 프로필·UI·공유 씬은 수정하지 않는다. 구→신 파일 복사나 live writer 전환은 아직 구현하지 않는다.

격리 파일의 읽기와 재실행, 동시에 같은 기대값으로 쓰는 두 요청 중 한 번만 성공, 기존/외부 프로필과 미지 버전 거부, 전후 I/O 오류에서 같은 영수증의 재조회, 임의 초기화/양쪽 writer 활성화 방지를 확인한다. 실제로 수행한 프로세스/파일 검증을 구분한다. 공유 에디터와 APK는 사용하지 않는다.
