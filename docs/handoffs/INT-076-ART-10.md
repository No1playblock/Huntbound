# INT-076-ART-10 출정 선택 아트 인계

- 통합 대기. UX-029-10, 10b, 10c, 10d 네 원본의 해시를 배정 목록과 대조했다.
- ImageGen으로 경로 배경, 효과/보급 창고 배경, 항구, 안전·위험 삽화와 새 빈 티켓을 제작했다. 모델명은 미확인이다. 실제로 독립 분리된 원화를 선택하고 화면형 보드로 생성된 후보는 배제했다. 효과 카드·보급함·보급지·라운드 배지 및 UIButton 일부는 기존 프로젝트 자산을 사용했다.
- 경로 미선택·안전·위험·누름, 효과 미선택·선택·효과 없음·누름, 보급·가득 참·누름, 다음 라운드·누름을 양 해상도에서 조립했다. 이미지에는 라벨·수치·회차를 굽지 않았다.
- 기존 B는 `bProductSafe/Risk`, `bProductRouteConfirm`, `bProductBuff-<id>`, `bProductBuffNone`, `bProductBuffConfirm`, `bProductSupply/Skip`, `bProductNext`를 사용한다. 효과 없음은 의도적인 선택이며 미선택과 구분한다. 실제 경로 회복 및 효과는 현재 토큰과 단계가 허용하는 동작에서만 반영한다. C의 `approvedNextRound`는 준비 전환을 재개하고 정산을 실행하지 않는다.
- 배경 구도와 장식은 목업과 다소 다르다. 정적 검증으로 확인했으며 Unity와 실기기 입력·회복·정산은 미실행이다.

[코딩 인계](../../AssetSources/Art/INT-076/10/coding-handoff.html) · [상태와 기존 ID](../../AssetSources/Art/INT-076/10/button-state-panel-map.json) · [ready.json](../../AssetSources/Art/INT-076/10/ready.json)

