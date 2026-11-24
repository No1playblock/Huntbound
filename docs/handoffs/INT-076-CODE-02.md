# INT-076-CODE-02 강화 작업대 Unity 적용

- [INT-076](../tasks/INT-076.md)의 02 및 12b·12d를 적용했다. develop 587bd3e 작업 디렉터리, Unity 6000.4.7f1 Hunt 씬을 기준으로 했다.
- [02 아트](INT-076-ART-02.md) 납품 71개와 [12 아트](INT-076-ART-12.md) 납품 92개의 SHA-256을 대조했다. 작업실, 대상 트레이, 작업대, 비용·능력치 판, 결과 증서와 봉투는 신규 카탈로그에 등록했다. 기존 버튼 상태와 장비 그림의 등록·GUID를 재사용했다.
- DeliveryGrowthWorkbench.cs, DeliveryGrowthScreen.cs, DeliveryGrowthV3.cs, DeliveryGrowthNavigation.cs에 바인딩했다. Upgrade02Common12.uss, GrowthText.json 및 Upgrade02Common12.json으로 배치, 문구 및 그림을 등록했다.
- 2열에서 실물 보유품만 대상으로 선택한다. 작업대는 실제 장착 단계, 장부의 보유량·비용·부족량, 전투 수치를 표시한다. 최대 단계와 대상 없음에서 강화 입력이 잠긴다. 성공 증서는 확정된 영수증의 전후 단계와 HP 보너스를 표시하고, 인벤토리로 돌아간 뒤 뒤로를 누르면 호출자로 돌아간다.
- 적용 전에는 작업대 버튼의 유효한 릴리스가 확인 페이지 이동과 결제를 한 콜백에서 처리했다. 적용 후에는 growthPrimary가 확인 봉투만 열고 growthConfirmApply만 기존 강화 명령을 한 번 호출한다. 열기·취소·재열기는 원장 변경 없이 진행되며, 확정 시 실제 장비 ID·단계·보유량을 다시 확인한다. 취소·Escape는 같은 작업대로 돌아가고 확인 모달 뒤에는 입력이 전달되지 않는다.
- 최초 적용 캡처에서 확인 제목의 끝이 봉투 삼각형 밖으로 걸쳤다. 제목을 종이가 넓어지는 위치로 내리고 두 해상도에서 전체 문구를 확인했다.
- 1280×720 및 1920×1080 격리 Play Mode에서 적용 전 22개, 적용 후 68개 검사를 통과했다. 실제 4개를 보유한 +0 장비를 기준으로 열기·취소·재열기·누름 중 원장 무변경, 명시적 확인 후 정비 부품 3개 차감 1회와 +1 영수증, 최대·미보유 잠금, 화면 복귀를 확인했다.
- [적용 전 검사](../../evidence/INT-076/02/before/audit.txt) · [작업대 1280×720](../../evidence/INT-076/02/after/1280/ready.png) · [완료 1920×1080](../../evidence/INT-076/02/after/1920/completed.png) · [최종 검사](../../evidence/INT-076/02/after/audit.txt)
- 지정된 제품 Unity 에디터에서 Hunt 씬, 확정 메서드, 작업실과 확인 봉투의 로드를 확인했다. 에디터 콘솔 오류는 0개였다. [제품 에디터 검사](../../evidence/INT-076/02/product-editor.json)

02는 통합 대기다. 독립 부족 프로필과 Android 실기기 터치는 미검증이다.
