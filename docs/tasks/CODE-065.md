# CODE-065 첫 배달 세 전투방 세션

콘텐츠제작 담당. CODE-063의 전용 로더를 이용해 1기→2기→보스 세 전투방을 신규 세션에서 동작시킨다. 첫 전투방 시작 및 패배 뒤 입구 재출정, 제압 후 단방향 문 두 개, HP/보관 공격 전달, 보스 제압 후 명시 완료 시점과 정리를 구현한다. 기존 DeliveryRun 피해 이벤트·설정·입력 계약을 읽어 재사용한다.

소유 범위는 신규 `Huntbound/Assets/Scripts/Delivery/DeliveryBakeryTutorialSession.cs`, 신규 `Huntbound/Assets/Editor/Delivery/DeliveryBakeryTutorialSessionVerify.cs` 및 각 메타, `docs/handoffs/CODE-065.md`다. 추가 소스 파일이나 공개 API 변경이 필요한 경우 통합에 요청한다. 현행 Run/View·창고/중앙·타이틀·씬과 성장 원장·APK는 수정하지 않는다.

전용 세션의 방별 1/2/1 생성과 적 수치·첫 예고, 미제압 문 잠금·중복 진입 방지, HP/보관 유지·재시작 초기화, 보스 제압 전후 완료 자격을 검증한다. 입력/UI 연결과 실제 Unity 플레이는 후속 통합에서 확인한다.
