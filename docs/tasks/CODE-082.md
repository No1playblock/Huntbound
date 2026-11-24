# CODE-082 1등급 B 경로와 임시 선택 시제품

콘텐츠제작 담당. DES-064의 안전/위험 경로, 고정 시드와 한 판 임시 강화 선택을 독립 테스트 코드와 데이터로 구현한다. 제품에서 아직 열린 B를 표시하지 않는다. 같은 시드의 조우·선택·복구 일치, 두 갈래 중 하나만 진입, 한 번 선택, 마지막 보스 자격, 실패 후 임시 상태 초기화를 검사한다. 문서의 HP/재료량/효과는 확정 밸런스가 아니므로 검증용 데이터에서만 공급한다.

소유 범위는 신규 `Huntbound/Assets/Scripts/Delivery/RecoveryExpedition/`, 신규 `Huntbound/Assets/Editor/Delivery/DeliveryRecoveryExpeditionVerify.cs`와 메타, `docs/handoffs/CODE-082.md`, `evidence/CODE-082/`다. 본선/격자 제품 진입, 가드·전투 로직·보상 원장·UI·공유 씬은 변경하지 않는다. 방 전투 연동과 지급은 CODE-081 및 후속 카드에 의존한다. Unity 실행은 격리 검증 범위로 조율한다.
