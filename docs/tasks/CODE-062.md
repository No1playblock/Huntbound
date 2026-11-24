# CODE-062 첫 배달 보상과 장착 원장

성장구현 담당. DES-059와 DES-060을 바탕으로 첫 배달 완료 영수증, 최초 1회 보상, 소인봉 인스턴스 소유와 명시 장착을 독립 C# 모듈에 구현한다. `bakery-first-delivery` 및 `REM_TUTORIAL_FIRST_DELIVERY`를 사용한다. 품목·재료·손 슬롯·정비 레시피 ID는 DES-060 후보를 초기 통합 ID로 사용하되 실제 중복을 조회한다. 첫 지급은 소인봉 1개와 정비 부품 4개, 첫 비용 3개로 분리하고 문서의 1회 지급 수치가 코드에 고정되지 않도록 입력 계약으로 전달한다.

수정 범위는 신규 `Huntbound/Assets/Scripts/Delivery/Growth/`와 해당 폴더 메타, 신규 `Huntbound/Assets/Editor/Delivery/DeliveryGrowthLedgerVerify.cs`와 메타, `docs/handoffs/CODE-062.md`다. 기존 런타임·배지·중앙·UI·씬과 APK는 범위 밖이다. 정비 단계를 저장할 단일 손 슬롯 필드와 거래 영수증 경계는 설계하고 실제 차감·강화는 다음 카드로 넘긴다.

프로필별 저장, 지급과 소유 및 잔액의 단일 원자 저장, 동일 run 재조회, 다른 run 경쟁으로 인한 중복 지급 방지, 적격 외 지급 방지, 손상 파일 보호, 새 프로필 기본값, 명시 장착을 검사한다. 에디터를 사용하는 검수는 통합과 조율하고 실행하지 못한 항목은 인계에 표시한다.
