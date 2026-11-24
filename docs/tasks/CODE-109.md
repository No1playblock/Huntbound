# CODE-109 C 봉인 해제전 실제 메뉴·정산 연결

전투시스템. CODE-108의 실제 1-4 확정 자격과 두 라운드 제품 세션을 타이틀 C 출정 및 CODE-105 확정 정산에 연결한다. 기존 CODE-106 재배달 파일과 보상은 보존한다. 공용 정산 모듈을 재사용하되 기존 재배달 생성 규칙과 카탈로그·파일은 그대로 두고 C 전용 프로필별 파일/계약을 구분한다. C 시범 보상은 외부 데이터의 정비 부품 3, 봉인 잔재 2, 1등급 일반 장신구 후보 1이다. 기존 지갑과 합산하지 않는다.

작성권은 `HuntViewChapterDispatch.cs`의 C 진입·표시, `DeliveryView.cs`의 CODE-108 훅, `DeliveryViewSealProduct.cs`·SealProduct 전용 소스/설정과 공용 정산 구현의 선택적 활동 계약에 한정한다. `ChapterDispatchScreen.cs` 및 스타일은 UX-026, B runtime은 CODE-107 담당이다. 실제 1-3 C 잠김→1-4 실제 완료 저장의 C 진입, 두 라운드·실패/재시작·명시 정산, 저장 응답 유실·중복·새 프로세스 재조회, 기존 재배달과 C TEST 제한 회귀를 격리 Unity에서 확인한다. 실제 사용자 저장/공유 Editor·APK를 사용하지 않는다.
