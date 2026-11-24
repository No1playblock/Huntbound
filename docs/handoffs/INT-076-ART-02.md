# INT-076-ART-02 강화 작업대 아트 인계

- 결과: 통합 대기. 2026-11-22 KST. 최신 [강화 목업](../../AssetSources/Art/INT-074/screens/02-upgrade.png)과 [완료 목업](../../AssetSources/Art/INT-074/screens/02b-upgrade-result.png)의 해시를 배정 목록과 대조했다.
- 사용자가 확정한 2열 구성에서 대상 목록과 작업대를 분리했다. ImageGen으로 작업실 배경, 대상 트레이, 작업대, 종이, 비용 스트립, 완료 증서와 밀랍 도장을 제작했다. 모델명은 미확인이다. 버튼·셀과 품목 아이콘은 기존 프로젝트에서 가져왔다. 파일별 출처는 manifest에 기록했다.
- 준비, 누름, 대상 없음, 부족, 성공, 최대 단계의 정적 조립을 두 해상도로 저장했다. 두 열, 비용 위/능력치/하단 실행 순서와 결과 상태를 확인했다. 새 장식과 그림은 참조 목업과 세부 차이가 있다.
- 기존 `growthPrimary`에서 확인 열기와 실제 강화 명령을 분리한다. 취소·닫기·다시 열기는 조회다. 최종 확인에서만 기존 적용 계약을 실행한다. 대상·비용·전후 수치·결과는 기존 선택, 재료 장부, 저장된 강화 결과를 사용한다.
- Unity·물리 기기 실행 및 실제 차감·복귀는 미검증이다.

[버튼과 좌표](../../AssetSources/Art/INT-076/02/button-state-panel-map.json) · [코딩 인계](../../AssetSources/Art/INT-076/02/coding-handoff.html) · [ready.json](../../AssetSources/Art/INT-076/02/ready.json)

