# CODE-046 렘 추적 카메라 60도 적용

담당은 코딩대화다. [CODE-037](CODE-037.md)과 [ART-059](../handoffs/ART-059.md)를 확인하고 첫 배달과 창고 카메라를 지면 기준 기존 38도에서 약 60도로 올린다. 각도와 거리·시야각은 기존 데이터 경로를 사용한다. 공유 카메라를 건드리기 전에 적용 경로를 확인하고, 이미 병행 수정 중인 파일에서 충돌하면 통합 담당에게 필요한 변경을 인계한다.

렘 기준 추적과 일정한 오프셋을 유지한다. 렘과 적 픽셀 면은 카메라 회전과 평행하게 두고 발 피벗·그림자·판정은 지면에 둔다. 기존 환경 소품의 수직 분류를 유지하고 2D 소품의 수직 배치·가림을 확인한다. 16:9·20:9에서 렘 가독성, 이동·방 이동 추적, 바닥 예고와 피격·흡수·재발송 위치를 비교한다. 전과 후 동일 위치 화면과 테스트 로그를 남긴다.

단독 수정 범위는 `Huntbound/Assets/Resources/Delivery/FirstRoom.json`, `Huntbound/Assets/Scripts/Delivery/DeliveryView.cs`, 카메라 기대값이 있는 `Huntbound/Assets/Editor/Delivery/DeliverySealingPlayVerify.cs`, `docs/handoffs/CODE-046.md`, `evidence/CODE-046/`다. 소스 검증과 Unity Play 검증을 구분하고, Unity가 필요하면 격리 실행으로 확인한다. 공유 에디터·씬 편집은 통합 담당이 맡는다.
