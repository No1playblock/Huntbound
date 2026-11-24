# CODE-092 B·C 완료와 다재료 정산의 격리 검증

성장구현 담당. CODE-081/084 신규 원장과 CODE-085 B, CODE-083 C의 실제 최종 결과를 이어주는 검수용 어댑터를 격리 환경에서 작성한다. 최종 제압·생존과 명시 종료를 구분하고, 출정 시 고정 계약·등급과 같은 실행에만 지급한다. TEST 카탈로그의 B 방어구/부품/원단, C 장신구/부품/잔재로 한 번 지급과 재조회, 실패·포기 및 중간방/라운드 무지급을 검증한다. 검수용 값은 제품 드롭/정비량으로 반영하지 않는다.

소유 범위는 신규 `Huntbound/Assets/Scripts/Delivery/GrowthLedgerV2/VerificationIntegration/` 및 메타, 전용 Editor 검사·메타, `evidence/CODE-092/`, `docs/handoffs/CODE-092.md`다. 기존 세션과 원장/공유 View·제품 Resources·사용자 프로필 및 저장 라우팅은 읽기 전용이다. API가 부족하면 해당 경계를 기록한다. 구 파일 전환·실제 제품 지급·APK는 범위 밖이다.
