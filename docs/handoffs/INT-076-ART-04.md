# INT-076-ART-04 배달 정산과 내역 아트 인계

- 결과: 통합 대기. 2026-11-22 KST, 등록된 UX-029-04·04b·04c 원본 3장의 SHA-256 확인.
- ImageGen으로 제빵소와 재배달 보급 창고 배경, 영수증 종이, 황동 집게, 도장 외곽, 출정 지도 차량 아이콘 및 삽화를 그렸다. 모델명은 미확인이다. 배경·장식 일부는 목업과 다르다. 이전 정산 내역의 종이 목록판은 최신 목업처럼 어두운 청색으로 조정했다.
- 최초, 재배달, 내역 최초·재배달·미확정, 버튼 눌림을 1920×1080과 1280×720에서 조립했다. 재배달은 출정 지도 한 개, 최초는 실제 지급된 장비가 유효할 때만 강화 연결을 쓴다. 도장 글자와 지급 수량은 Unity에서 표현한다.
- 최초는 `growthSettlementCard`·`growthReceiptItems`와 현재 확정 영수증을 사용한다. 04b는 `chapterHistory-<receiptId>`로 기존 기록을 읽고 복귀한다. 상세 이동은 현재 선택한 실제 영수증의 임무와 대조해야 한다. 04c 전용 표현은 `ConfirmChapterStage()`가 확정한 영수증을 전달해야 한다. 임의 최신 영수증, 첫 보상 재지급, 미확정 지급 표시를 만들지 않는다.
- 정적 시각 검수와 코드 대조를 했다. Unity·실기기 입력, 실제 저장·지급의 재검증은 하지 않았다.

[코딩 인계](../../AssetSources/Art/INT-076/04/coding-handoff.html) · [상태 맵](../../AssetSources/Art/INT-076/04/button-state-panel-map.json) · [ready.json](../../AssetSources/Art/INT-076/04/ready.json)

