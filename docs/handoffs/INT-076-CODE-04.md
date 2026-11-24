# INT-076 배달 정산과 내역 구현 인계

## 결과

- 2026-11-22, `D:/StealTheMove/Huntbound`, Unity 6000.4.7f1, `develop` 기준 `587bd3e`.
- 첫 배달 확정 정산과 재배달 확정 정산에 04 분리 아트를 연결했다. 제목과 상태, 품목과 수량은 Unity UI Toolkit이 실제 확정 데이터를 표시한다. 04b는 같은 영수증을 조회하며, 출정 상세에서 뒤로 가면 선택 영수증으로 복귀한다.
- 04c는 세 방 재배달을 마친 현재 세션의 run ID로 기존 원장의 확정 영수증을 찾는다. 지급을 확정하는 콜백은 기존 `ConfirmChapterStage`를 그대로 사용한다. 정산 화면은 읽기 전용이며 출정 지도 버튼으로 기존 소유자 콜백에 복귀한다.
- 첫 배달의 실제 보상 장비는 비교와 강화 작업대를 연다. 입장 가능 여부, 강화 비용과 적용은 기존 화면과 계약을 따른다. 허브의 정산 내역 보조 버튼을 추가하지 않았다.

## 변경 파일

| 경로 | 용도 |
|---|---|
| `Delivery/GrowthUI/DeliveryReceipt04.cs`, `Delivery/GrowthUI/Receipt04.uss` | 첫 배달·재배달의 화면 맞춤, 종이 레이어, 품목과 버튼 |
| `DeliveryGrowthScreen.cs`, `DeliveryGrowthV3.cs`, `GrowthText.json` | 첫 배달의 확정 화면, 비교·강화·이력 경로 |
| `DeliveryView.cs`, `DeliveryViewChapterStage.cs`, `DeliveryViewApprovedUi.cs`, `Redelivery/Presentation.json` 및 설정 | 현재 확정 재배달 영수증 전달, 조회 중 전투 입력 종료, 기존 복귀 사용 |
| `ChapterDispatchHistory.cs`, `ReceiptHistory04.uss`, `ChapterDispatchScreen.cs`, `ChapterDispatchData.cs`, `ChapterDispatchPresentation06.cs` | 04b 선택, 스크롤, 상세·되돌아오기, 12 조회 대기 |
| `HuntViewChapterReceipts.cs`, `HuntViewMaterialWallet.cs`, `HuntViewApprovedNavigation.cs` | 실제 영수증에 출정 ID 연결, 읽기 투영과 화면 복귀에서 원래 ID 보존 |
| `Resources/Delivery/UiKitV3/UX029/Receipt04/`, `Catalogs/ReceiptHistory04.json`, `Catalogs/ReceiptCompletion04.json` | 분리 PNG, 카탈로그, Unity 메타 |

## 검증 기록

- 정적 입력 검증. [아트 납품 확인 파일](../../AssetSources/Art/INT-076/04/ready.json)의 78개 해시가 일치했다.
- 변경 전 Unity Play Mode는 [04 기준 실행](../../evidence/INT-076/04/before/audit.txt)에 보존했다. 최종 [격리 Play Mode 검증](../../evidence/INT-076/04/after/audit.txt)은 1920×1080과 1280×720에서 03·04 합계 564개 검사를 통과했다. 실제 프로젝트 에디터에서 USS, 카탈로그, 호출 지점 임포트와 콘솔 오류 0건을 [별도로 확인했다](../../evidence/INT-076/04/product-editor-verification.json).
- 첫 배달 검수는 실제 화면 진입점에 이미 확정된 검증용 데이터의 동일한 정산 ID를 전달했다. 회수봉 1개·정비 부품 4개가 표시됐고, 내역에서 1-1 상세를 열고 돌아왔을 때 같은 영수증과 정산 화면을 확인했다. [첫 배달 정산](../../evidence/INT-076/04/after/1280/04a-first-grant.png)
- 재배달 검수는 실제 1-2 반복 출정의 등록, 세 방의 완료, 저장과 확정을 거쳤다. 검증 코드가 전투와 이동 진행을 가속했다. 두 해상도에서 각 출정의 정확한 run ID로 정비 부품 3개와 소인 합금 2개가 한 번씩 기록됐고, 출정 지도 복귀와 이력 재조회 후 잔액이 유지됐다. [재배달 정산](../../evidence/INT-076/04/after/1920/04c-repeat-confirmed.png)
- 반송품 회수에서 보상 없이 종료된 내역에는 `기록 확정`과 실제 빈 보상 영역을 확인했다. [지급 없는 내역](../../evidence/INT-076/04/after/1280/04b-history-no-payout.png)
- 첫 04b 검수에서 공용 패널의 축소 때문에 1920×1080과 1280×720의 하단 버튼이 화면 밖으로 밀렸다. 06과 같은 고정 논리 크기 기준을 적용하고, 정산 보상은 밝은 종이 위에서 읽히도록 조정했다. 재배달 행에는 실제 동일한 반복 출정 계약을 제공하는 1-2 카드가 표시된다.
- 04a에서 내역을 열고 돌아오면 확정 정산이 빈 상태로 보였다. 바깥 화면으로 이동하기 전에 확보한 정산 ID를 성장 화면을 다시 열 때 전달하도록 수정했다.
- 04c의 출정 지도 버튼에 상태 이미지가 빠져 있었다. 전투 정산도 버튼 상태를 정의하는 공용 인벤토리 스타일을 읽도록 연결했다.
- Android 기기와 APK는 이번 검증 범위에서 제외했다.
