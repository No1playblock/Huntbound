# CODE-067 Unity 첫 배달 3방 연결

콘텐츠제작 담당. CODE-065의 세션을 타이틀의 제품 첫 배달 진입에 연결한다. 기존 DeliveryView 장면, 조작, 카메라, 피격 UI를 재사용한다. 첫 방에서 즉시 플레이하고 제압된 방에서 다음 출구로 직접 이동한다. 방별 1/3 진행·출구·실패 후 새 출정·보스 뒤 명시 배달 확인을 연결한다. 완료 버튼은 아직 메모리 완료이며 지급됐다는 문구를 먼저 표시하지 않는다.

소유 범위는 `Huntbound/Assets/Scripts/Delivery/DeliveryView.cs`, `Huntbound/Assets/Scripts/HuntView.cs`, 신규 `DeliveryViewBakeryTutorial.cs`와 메타, 전용 편집기 검증 파일과 메타, `docs/handoffs/CODE-067.md`, `evidence/CODE-067/`다. CODE-066 담당인 `DeliveryViewHitFeedback.cs`, HitFeedback 리소스, ART-062 모션, 성장 원장, 기존 창고/중앙 지역 모듈은 직접 수정하지 않는다. 관련 API가 필요하면 통합에 요청한다.

기존 첫 방 검수 API와 제품 첫 배달의 진입을 구별하고 창고·중앙·배지 흐름을 보존한다. 적/공격·Run 교체에 맞춰 해제·포인터·HP 바·플래시·시간 기준을 정리한다. 격리 Unity에서 정상 타이틀, 1/2/1, 두 문, 패배 후 시작, 보스 뒤 명시 완료를 실제 입력 순서로 검사한다. 수치 주입 검사와 원래 난도 검수를 구분한다. 공용 에디터와 APK는 건드리지 않는다.
