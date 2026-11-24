# CODE-041 실제 창고 출정의 해금과 배지 정산 연결

코딩대화가 단독 작성하며 기획·통합이 인수한다. 현 로컬 develop, [CODE-038](../handoffs/CODE-038.md), [CODE-040](../handoffs/CODE-040.md), [DES-052 UI](../handoffs/DES-052-ui.md)를 읽는다.

## 검수판 동작

- 타이틀의 창고 본선 진입에서 본선을 시작한다. 격자 진입은 본선 완료 저장 전 잠기고 그 이유를 표시한다. 정식 출정과 테스트의 검수 진입은 명시적으로 구분하며 사용자 타이틀에 동일 활동 카드가 두 개 나타나지 않는다. 첫 배달과 창고 본선 사이의 사전 해금 도입은 별도다.
- 정식 본선에서 감독기를 제압한 뒤 완료를 확정해야 본선 완료 기록과 격자 해금이 생긴다. 정식 격자에서는 같은 원칙으로 확인한 영수증의 배지 1개·보유량을 결과에 표시한다. 실패/포기와 검수 진입은 지급하지 않는다.
- CODE-040의 실제 저장 계약을 쓴다. 같은 출정 연타·확정 진입·저장 응답 실패·재시작을 검증한다. 저장 성공을 확인하기 전 완료나 보유량 증가를 표시하지 않는다. 명시적 재시도에서는 같은 출정·영수증을 사용한다. 장착·전투 효과·정비는 별도다.

## 범위와 검증

- `Huntbound/Assets/Scripts/HuntView.cs`, `Huntbound/Assets/Scripts/Delivery/DeliveryView.cs`, `DeliveryViewWarehouse.cs`, `DeliveryWarehouseSession.cs`, 필요 시 신규 `DeliveryProgressIntegration.cs` 및 메타.
- `Huntbound/Assets/Resources/Delivery/DeliveryEntry.json`, `DeliveryProgression.json`의 해금·결과 표시 데이터, `docs/handoffs/CODE-041.md`, `evidence/CODE-041/`. 기존 등록 ID/저장 해시의 비호환 변경은 인계 후 조정한다. UX-011 라벨 배치와 카메라·걷기·문 전이는 유지한다.
- Unity 6000.4.7f1 격리본에서 전용 테스트 프로필로 신규 저장을 사용한다. 타이틀 잠김 → 유효 본선 완료 → 격자 진입 → 유효 완료·배지 한 개 → 재진입/재로딩 → 동일 영수증, 별도 실패/포기·검수 진입을 검증한다. 기존 첫 배달, 격자, 본선 및 UX-011 근거와 충돌이 없는지 확인한다. 필요한 원본 테스트 범위 확장은 통합과 먼저 조정한다. 공유 에디터·씬과 기존 사용자 저장은 통합 담당이다.
