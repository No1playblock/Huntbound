# CODE-045 타이틀 출정과 장비 메뉴 회귀 검사 분리

Huntbound · UI/UX 대화 단독 담당. [UX-013 인계](../handoffs/UX-013.md)의 전체 버튼 수 충돌을 최신 develop의 원본 검사로 재현한다. 첫 배달과 설정된 출정 ID의 정확한 개수·중복 금지·문구·기존 폐기 경로 검사는 유지한다. 장비 메뉴의 열기/닫기와 출정 버튼은 서로 다른 기능으로 검사한다.

작성 범위는 `Huntbound/Assets/Editor/Delivery/DeliveryPlayVerify.cs`, `docs/handoffs/CODE-045.md`, `evidence/CODE-045/`다. UX-013 작성권 반환 뒤 Unity 6000.4.7f1 격리본에서 수정 전후 동일 원본 첫 배달 전체 검사와 종료 코드를 남긴다. 제품 코드·공유 에디터는 변경하지 않는다. CODE-044 작성 파일은 확정되기 전 검증본에 혼합하지 않는다.
