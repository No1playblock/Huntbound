# CODE-056 저장 없는 중앙 반송국 검수 출정

코딩대화 담당. CODE-055와 UX-020의 파일 반환 이후 시작한다. [DES-056](../handoffs/DES-056.md)과 [DES-057](../handoffs/DES-057.md)의 신규 데이터로 중앙 반송국 3방을 기존 룰에서 로드한다. 진행 바인딩 없이 열리는 검수 전용 실행 경로를 만들고 임시 바닥과 기존 적으로 안전 입구→혼합방→임시 감독기를 플레이한다. 검수 진입은 에디터·테스트 전용으로 두고 제품 타이틀·진행·보상 설정에 넣지 않는다. 기존 Verification과 다른 무바인딩·무쓰기 보장을 확인한다.

수정 범위는 `Huntbound/Assets/Scripts/Delivery/DeliveryView.cs`, `DeliveryViewWarehouse.cs`, 필요시 해당 폴더 신규 전용 부분 클래스, 기존 Unity Editor 검사와 분리한 전용 검수 실행 파일, `docs/handoffs/CODE-056.md`, `evidence/CODE-056/`다. 수정하는 두 View의 기준 경로는 `Huntbound/Assets/Scripts/Delivery/`다. DES-057의 신규 JSON은 기본적으로 읽기 전용이며 로더 검증에 의해 변경이 필요한 경우 통합에 인계한다. 기존 진행과 보상을 수정하지 않는다.

검수판에서 두 화면비 진입·예고·제압·다음 문·최종 전투·종료·재시작을 확인한다. 저장을 시도하면 드러나는 검증과 기존 원장의 전후 대조로 진입, 완료, 실패·복귀 등에서 쓰기 0회를 확인한다. 실제 손 조작과 제품 출정은 별도다.
