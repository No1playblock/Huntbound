# CODE-099 1장 스테이지·콘텐츠 열기 제품 연결

1-2 검수 뒤 1-3~1-6 배치는 [DES-069 인계](../handoffs/DES-069.md)의 자산·적·출구 후보를 현재 stage 스키마에 맞춰 사용한다. 후보 JSON을 기존 창고/튜토리얼 정의로 덮어쓰지 않는다.

코딩. 기존 HuntViewChapterDispatch의 데이터 참조와 실제 첫 배달/창고 진입을 조사하고 6스테이지·해금 계약이 붙을 경계를 조기에 인계한다. DES-066/067과 UX-025 인수 후 데이터 기반 순차 개방과 실제 1-2부터 연결하고 확인된 나머지 스테이지와 B/C로 확장한다. 검증 가능한 최소 실행부터 진행한다. 확정 완료·재진입 후 해금과 저장 읽기, 실패·잠김 우회·중복 지급, 기존 첫 배달/정비/창고 진입 회귀를 검증한다. 선행 인계 전에는 evidence/CODE-099와 docs/handoffs/CODE-099.md만 작성한다. 제품 파일 소유권과 지급 연결은 인계 후 통합이 배정한다.

[CODE-100 조기 API](../handoffs/CODE-100.md)를 시제품의 제품 연결 검토에 사용한다. 임무 계약·ID·토큰은 후보이므로 확정 구현에 복사하기 전에 CODE-100 최종 인계와 대조한다. 마지막 방의 확인 가능 상태를 완료 저장 성공 전 UI 해금으로 바꾸지 않는다.

[CODE-101 제품 전투 API](../handoffs/CODE-101-api.md)의 `Delivery/PurpleSealer`, `purple-sealer`, `sealer-purple-shot`, `seal-return`을 1-2 방 배치 등록에 사용한다. 실제 쓰기·연결은 전투 모듈 최종 검수 뒤 배정한다. 렌더·투입구·실루엣은 CODE-102에서 별도로 연결한다.

제품 연결 1차 작성권은 신규 `Delivery/ChapterStages/` C#·검증·데이터·메타, `HuntViewChapterDispatch.cs`, 필요한 `DeliveryView.cs`의 진입·생명주기와 신규 Stage partial에 둔다. CODE-100 최종 API에 맞춰 기존 1-1의 첫 확정 영수증을 같은 임무의 완료로 읽고, 1-2의 실제 방 완료·명시 확인을 새 프로필별 장 완료 기록으로 연결한다. `DeliveryAttack.cs`·`DeliveryConfig.cs`·`DeliveryRun.cs`, 기존 첫 배달·창고 설정과 저장 writer, 환경/전투 표현 partial은 다른 작업 범위다. 1-2 플레이·정산을 우선 검증하며 아직 실행 경로가 없는 활동은 진입을 막는다. 새 장비/재료 지급은 별도 카드로 연결한다.
