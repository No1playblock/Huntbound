# CODE-091 첫 무기의 회수봉 표시와 인벤토리 아이콘

코딩대화 담당. 현재 첫 배달 정산·인벤토리·정비에서 기본 무기의 표시명과 아이콘을 회수봉으로 연결한다. ART-069의 v2 투명 아이콘을 사용한다. 기존 `REM_POSTMARK_STANDARD`·첫 claim/recipe·정비 효과 및 저장 hash는 그대로 사용한다. 공통 UI에 보이던 소인봉 명칭을 시각 표현 데이터에서 교체하고, 구 소인봉 아트는 보존한다. CODE-087의 주입 가능 화면에 품목이 들어갈 때 사용할 표현 참조도 인계한다.

소유 범위는 `Assets/Resources/Delivery/GrowthUI/GrowthText.json`, `GrowthStyles.uss`, 신규 회수봉 아이콘과 메타, 필요 시 `DeliveryGrowthScreen.cs`의 표시 바인딩, 전용 검증 및 `evidence/CODE-091/`, `docs/handoffs/CODE-091.md`다. 회수봉 판정/입력과 공동 전투 뷰, 성장 writer, 제품 출정 해금·APK는 범위 밖이다. 기존 및 신규 격리 영수증에서 회수봉 표시·정비4→1/12→15가 유지되는지와 아이콘 48px 이상 가독성을 두 화면비에서 확인한다.
