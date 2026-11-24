# CODE-063 첫 배달 전용 데이터 로더

콘텐츠제작 담당. DES-062의 `Delivery/BakeryTutorialRegion`을 정식 C# DTO와 독립 로더에서 읽고 검증한다. 방 순서와 단방향 전이, 적별 ID·위치·첫 대기, 역할별 독립 전투 설정을 런타임 어댑터에 제공한다. 기반 FirstRoom 설정을 읽고 순찰기 HP/가드 또는 감독기 프로필 병합 후 HP/가드를 설정한다. 원본과 로드 결과 사이의 가변 데이터 공유를 피한다. 수치·공격 ID·리소스 참조는 JSON에서 읽는다.

소유 범위는 신규 `Huntbound/Assets/Scripts/Delivery/DeliveryBakeryTutorialDefinition.cs`, 신규 `Huntbound/Assets/Editor/Delivery/DeliveryBakeryTutorialDefinitionVerify.cs` 및 각 메타, `docs/handoffs/CODE-063.md`다. 미등록 참조, 중복 ID, 순방향 도달 불가, 잘못된 경계·스폰 등을 검증한다. 현재 활성 씬, 기존 Region·DeliveryRun·DeliveryView·HuntView 및 다른 DATA/코드/APK는 수정하지 않는다.

가능한 독립 검증을 기록한다. 같은 Unity 인스턴스는 코딩/통합과 동시 조작하지 않는다. 전투방 시작·재시작·문과 제품 진입점 적용은 후속 통합 카드가 맡는다.
