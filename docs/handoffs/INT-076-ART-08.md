# INT-076-ART-08 전투 HUD 분리 에셋

- 통합 대기. UX-029-08과 08b의 입력 해시를 확인했다. ImageGen으로 체력·임무·보관 프레임, 공격·보조·정지 버튼 스킨과 렘 초상을 생성했다. 모델명은 미확인이다. 기존 실제 체력 리소스, 포인터, 스틱, 흡수·재발송 기호와 회수봉 아이콘을 활용했다.
- 빈 보관, 후보, 발동 대기, 돌진·투사체 재발송 준비, 재발송, 공격 눌림, 입력 차단을 1920×1080 및 1280×720으로 조립했다. 배경은 HUD 확인용으로 재배치한 기존 게임 월드 자산이며 목업이나 런타임 프레임을 UI에 포함하지 않는다. 테두리와 장식은 새 원화와 목업 사이에 차이가 있다.
- `approvedCombatHeld`는 빈 상태에서 전체를 숨긴다. 단순 미사용과 실제 흡수/보관/발동 가능을 현행 Run 모델에서 읽는다. `deliverySpecial`은 기존 직접 포인터 캡처에서 발동·해제를 처리한다. `deliveryEnemyHealth-<id>`와 `deliveryEnemySignal-<id>`는 실제 적 위치와 경고 종류를 따라야 한다.
- PNG 외곽과 상태군 고정 크기, 빈 보관 HUD 숨김, 실제 글자 없는 상태 차이를 정적으로 검사했다. Unity 입력·동시 터치·전투 및 실기기 검수는 미실행.

[코딩 인계](../../AssetSources/Art/INT-076/08/coding-handoff.html) · [버튼과 포인터 상태](../../AssetSources/Art/INT-076/08/button-state-panel-map.json) · [ready.json](../../AssetSources/Art/INT-076/08/ready.json)

