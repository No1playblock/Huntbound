# INT-076-CODE-05 거점 적용 인계

- 범위는 [INT-076 작업 카드](../tasks/INT-076.md)의 첫 화면군이다. 개발 기준은 develop 587bd3e 작업 디렉터리와 Unity 6000.4.7f1의 Hunt 씬이다.
- UX-029-05 원본과 ArtLibrary PNG는 모두 1920×1080이며 [발주 목록](../../evidence/INT-076/mockup-inputs.json)의 SHA-256과 일치한다. 세로는 카드 세 장의 배치 방향이다. 플레이 화면은 기존 가로 방향이다.
- 05 납품의 42개 파일 SHA-256과 manifest의 32개 PNG 해시를 대조하고 필요한 29개 PNG를 UI 자산 카탈로그에 등록했다. 요청 상태는 통합 대기다. [아트 납품](INT-076-ART-05.md)

## 기존 연결 대조

| 요소 ID | 현재 동작과 유지할 조건 |
| --- | --- |
| chapterDispatchOpen | 본편 출정 화면을 연다. 06에서 명시적 본편 허브 진입의 미선택 상태를 연결한다. 별도 오퍼를 전달하는 진입은 해당 오퍼를 표시한다. |
| playerRecoveryOpen | 실제 B_T1 오퍼를 지정해 B 상세를 연다. 잠겨 있어도 상세 조회는 가능하고 기존 출정 검증이 실제 시작을 막는다. |
| playerSealOpen | 실제 C_T1 오퍼를 지정해 C 상세를 연다. 잠금 사유·해금 조건은 기존 데이터 기준이다. |
| deliveryGrowthOpen / playerUpgradeOpen | 인벤토리와 정비 미리보기를 각각 연다. 열기 동작에서 장착 변경이나 재료 차감이 일어나지 않는다. |
| playerReceiptsOpen | 기존 거점의 정산 내역 진입 버튼이다. 적용 화면의 거점에서는 숨기고 정산 및 출정 상세의 기존 내역 진입을 유지한다. |
| playerTitleRecovery / deliveryProgressResume | 이전 저장 확인이나 중단 기록이 있을 때 현행 복구 흐름과 우선순위를 사용한다. |
| playerRedeliveryOpen | 기존 거점에서는 숨긴 진입점이다. 본편 완료 후 연결되는 재배달 경로는 06에서 유지한다. |

## 배치 준비

- 기존 구조는 HuntViewPlayerTitle.cs에서 만드는 UI Toolkit 계층이며 PlayerTitle.uss와 Presentation.json을 사용한다. 명칭·활동 아이콘·잠금 조건과 실제 버튼 ID의 결합을 유지한다.
- 1920×1080 목업에서 세 카드의 판넬은 대략 x≈167–1005, 높이≈200이고 같은 너비·높이로 세로 정렬한다. 제목은 상단 중앙, 인벤토리·강화는 카드 밑 같은 부모 안의 보조행, 오른쪽은 배경의 주요 장면이다. 실제 픽셀 위치와 자산 ID는 납품 manifest 및 인계서로 확정한다.
- 상태가 바뀌어도 세 카드의 상하 간격과 입력 영역을 유지한다. 제목·잠금 안내·아이콘은 해당 카드의 자식으로 두고 긴 잠금 안내가 버튼 밖으로 넘치는지 1920×1080과 1280×720에서 확인한다.

## 변경과 검증

- HuntViewPlayerTitle.cs에서 기존 버튼과 호출자를 사용해 세로 활동 카드와 하단 보조 버튼을 배치했다. PlayerTitle.uss, Hub05Layout.json, Hub05States.uss와 UiKitV3/UX029/Catalogs/Hub05.json이 배치·상태 그림을 제공한다. 첫 배달 안내, 지급 원장과 저장 복구 명령은 기존 호출을 사용한다.
- 첫 적용에서 Unity JsonUtility가 선택적 잠금 레이어를 비어 있는 객체로 역직렬화했다. 잠금 아이콘의 자산 ID를 확인하도록 고쳤다. 보조 버튼의 한글은 40에서 34 논리 픽셀로 줄여 라벨 경계를 재검증했다.
- 격리된 Unity 6000.4.7f1의 실제 Hunt 씬에서 적용 전 진행 저장 36개씩, 적용 후 진행 저장 50개씩, 새 저장 40개씩 통과했다. 버튼 누름·취소, B/C 직행과 새 저장의 출정 비활성, 기존 인벤토리·강화 진입, 거점에서 정산 내역이 사라진 뒤 출정 상세의 기존 내역 경로, 라벨 경계를 검사했다.
- [1280×720 적용 전](../../evidence/INT-076/05/before/1280/hub.png) · [1280×720 적용 후](../../evidence/INT-076/05/after/1280/01-hub.png) · [1920×1080 새 저장 잠금](../../evidence/INT-076/05/after-fresh/1920/01-hub.png) · [검사 기록](../../evidence/INT-076/05/after/1280/audit.txt)
- 지정된 제품 Huntbound 에디터에서 임포트와 스크립트 갱신 후 05 배경의 로드 크기 1920×1080과 콘솔 오류 0개를 확인했다. [제품 에디터 검사](../../evidence/INT-076/product-editor-verification.json)
- Android 기기 터치와 컷아웃 검수는 미실행이다.
