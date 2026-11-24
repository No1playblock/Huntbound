# CODE-071 첫 배달과 성장 원장 연결 모듈

강화시스템 담당. CODE-062/064 원장과 CODE-065의 세션을 이어줄 독립 제품 연결 모듈을 구현한다. 시작·패배·포기·보스 제압 자격·사용자의 명시 완료를 구분한다. 화면의 완료 전 저장, 동일 출정 영수증 재조회, 미확인 결과 재시도, 앱 종료 뒤 Eligible 회복과 Exploring 무보상 정리를 지원한다. 다음 정식 출정의 장착 장비와 저장된 손 정비 피해 보너스를 한 번 읽을 조회 API를 제공한다. 조작 경로를 우회하는 제품 테스트 완료·보상 기능은 추가하지 않는다.

소유 범위는 신규 `Huntbound/Assets/Scripts/Delivery/DeliveryBakeryGrowthBridge.cs`와 메타, 신규 `Huntbound/Assets/Editor/Delivery/DeliveryBakeryGrowthBridgeVerify.cs`와 메타, `docs/handoffs/CODE-071.md`, `evidence/CODE-071/`다. 기존 원장, UI·타이틀·세션·전투 Config·공용 씬은 수정하지 않는다. Settings/원장은 주입받고 제품 리소스 등록과 실제 화면 및 전투 연결은 후속이다.

정상·반복·실패·격리·재시도·회복과 장착/해제의 피해 스냅샷 범위를 독립 검사한다. 현재 원장에 필요한 미지원 공개 API는 통합에 인계한다. 공유 에디터와 APK를 사용하지 않는다.
