# CODE-081 다재료 성장 원장 형식과 거래 검증

성장구현 담당. [DES-063](../handoffs/DES-063.md)의 등급·희귀도·정비 분리, 품목별 단일 잔액, 고정 출정 계약과 영수증의 핵심 부분을 신규 독립 C#과 단위 검사로 작성한다. 구 성장 계정으로 연동하지 않고, 새 형식의 읽기와 명시 검증에 필요한 구조를 확인한다. 지급 품목·비용·해금은 테스트 카탈로그로 공급한다. 정확한 장별 게이트, 최초 보상량, 희귀도 확률을 제품 기본값으로 확정하지 않는다.

소유 범위는 신규 `Huntbound/Assets/Scripts/Delivery/GrowthLedgerV2/`와 각 메타, 신규 `Huntbound/Assets/Editor/Delivery/DeliveryGrowthLedgerV2Verify.cs`와 메타, `evidence/CODE-081/`, `docs/handoffs/CODE-081.md`다. 기존 Ledger, Resources, UI, CODE-079/080, Unity 공유 에디터 및 사용자 프로필은 수정하지 않는다. 실제 제품 저장 라우팅, 기존 writer 차단, 명시 마이그레이션은 후속 별도 카드다.

격리 데이터에서 두 종류 재료의 한 거래 반영, 부정 잔액·중복 재료 행·미지 형식/프로필·중복 영수증 거부 또는 재조회, 고정 출정 등급/계약 보존을 검증한다. 구 영수증과 저장을 자동 변환하거나 현재 첫 지급을 재발급하지 않는다. Unity와 순수 .NET 확인 범위를 구분해 인계한다.
