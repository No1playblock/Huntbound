# INT-076 재료 가방 구현 인계

## 결과

- 2026-11-22, `D:/StealTheMove`, `develop` 기준 커밋 `587bd3e`. 재료 가방 Unity UI Toolkit 적용과 두 기준 해상도 에디터 검수를 마쳤다.
- 1920×1080 기준 캔버스의 서랍과 상세 패널을 분리하고, 공용 장비·재료 탭의 위치와 맞춤 배율을 사용한다. 서랍은 9×5 슬롯을 표시한다. 지갑 항목이 더 많으면 서랍만 세로 스크롤된다.
- 재료 선택과 잔액은 기존 지갑 조회에서 읽는다. 0개는 흐린 아이콘과 0으로, 미확인 잔액은 확인 불가로 표시한다. 빈 슬롯은 입력을 받지 않는다.
- 기존 획득처 경로를 상세 행과 하단 버튼에 연결했다. 실제 획득처 목록에 대한 설명은 선택된 재료의 지갑 데이터를 사용한다. `SourceLinked`가 꺼진 항목은 획득처 입력을 비활성화한다. 출정 해금 여부는 연결된 상세 화면에서 판정한다.
- 장비 전환은 공용 탭이 담당한다. `growthBack`과 강화에서 진입한 경우의 `growthMaterialReturn`은 기존 Back 흐름을 사용한다. 12c 툴팁은 03 재료 셀을 기준으로 배치된다.

## 변경 파일

| 경로 | 용도 |
|---|---|
| `Huntbound/Assets/Scripts/Delivery/GrowthUI/DeliveryGrowthMaterials03.cs` | 서랍, 상세, 상태 및 기존 획득처 입력 연결 |
| `Huntbound/Assets/Scripts/Delivery/GrowthUI/DeliveryGrowthV3.cs` | 기존 재료 가방 진입을 03 빌더로 연결 |
| `Huntbound/Assets/Scripts/Delivery/GrowthUI/DeliveryGrowthMaterialTooltip.cs` | 서랍 스크롤 영역에서 툴팁 위치와 노출을 재계산 |
| `Huntbound/Assets/Resources/Delivery/GrowthUI/Materials03.uss` | 부모 기준 배치와 상태 이미지, 글자·아이콘 크기와 정렬 |
| `Huntbound/Assets/Resources/Delivery/GrowthUI/GrowthText.json` | 재료 공통 획득처 행 문구 |
| `Huntbound/Assets/Resources/Delivery/UiKitV3/UX029/Catalogs/Materials03.json`, `…/UX029/Materials03/` | 03 PNG 및 상태 이미지 등록과 Unity 메타 |

## 확인 결과

| 확인 항목 | 결과 | 근거 |
|---|---|---|
| 아트 파일 해시 | `ready.json`의 80개 행 일치. 제품에 가져온 PNG 16개도 납품 PNG와 일치 | [납품 확인 파일](../../AssetSources/Art/INT-076/03/ready.json) |
| Unity 메타와 리소스 경로 | 새 메타 20개의 GUID를 프로젝트 전체에서 대조했다. 카탈로그의 PNG 경로 16개를 확인했다. | 03 런타임 카탈로그와 각 제품 파일의 메타 |
| 배치 좌표 | 서랍·45번째 칸·상세·획득처 행과 버튼·뒤로 버튼이 1920×1080 및 1280×720의 논리 바운드 안에 들어간다. | 03 USS와 [상태·레이아웃 맵](../../AssetSources/Art/INT-076/03/button-state-panel-map.json) |
| Unity 6000.4.7f1 Game View | 1920×1080 및 1280×720에서 아홉 칸씩 다섯 행, 45개 슬롯을 확인했다. 모든 슬롯이 서랍 뷰포트 안에 들어갔다. 제목과 상세 아이콘이 각 패널 경계 안에 표시됐다. | [1920×1080](../../evidence/INT-076/03/after/1920/03-material-return.png), [1280×720](../../evidence/INT-076/03/after/1280/03-material-return.png) |
| 재료 조회, 획득처, 복귀 | 실제 재배달 정산 두 건 이후 정비 부품 보유 19개 확인. 재료 선택으로 상세와 툴팁이 열렸고 실제 획득처 1-2 상세가 표시됐다. 복귀 시 선택한 정비 부품이 복원됐다. | [재료 선택](../../evidence/INT-076/03/after/1280/03-material-selected-touch.png), [획득처](../../evidence/INT-076/03/after/1280/03-material-source.png), [복귀](../../evidence/INT-076/03/after/1280/03-material-return.png) |

## 배치 수정

1920×1080 및 1280×720 Game View에서 장비 인벤토리의 재료 탭을 연다. 첫 구현의 슬롯 폭과 여백을 더한 값이 행 너비와 같아, 해상도별 레이아웃에서 마지막 슬롯 줄바꿈 여부가 달랐다. 1920×1080에서 다섯 번째 행 이후의 슬롯이 서랍 밖으로 밀렸고 1280×720에서는 아홉 번째 칸이 오른쪽 레일에 닿았다. 아홉 칸마다 고정 행을 만들고 가로 간격을 116px로 줄였다. 기존 서랍 이미지의 명판 위에 겹친 두 번째 판을 제거해 제목도 정리했다. 첫 재현 캡처 경로는 후속 실행에서 덮어썼다.

1280×720 툴팁에서 획득처 버튼의 테두리 선이 문구를 가로질렀다. 이전 아트의 상하 슬라이스가 버튼 높이를 전부 차지했다. 툴팁 버튼도 슬라이스를 쓰지 않는 03 획득처 아트에 연결했다. 후속 에디터 캡처에서 문구가 버튼 안에 표시되는 걸 확인했다. [1920×1080](../../evidence/INT-076/03/after/1920/03-material-selected-touch.png), [1280×720](../../evidence/INT-076/03/after/1280/03-material-selected-touch.png)

## 통합 검수에서 확인할 동작

1. 1920×1080과 1280×720에서 장비 탭과 재료 탭을 왕복한다. 탭 위치, 서랍과 상세 패널 경계, 이름과 수량 정렬, 아이콘 크기를 비교한다.
2. 실제 재료 셀을 눌러 이름·수량과 툴팁을 확인한다. 화면 밖을 누르거나 뒤로 이동할 때 툴팁이 닫히는지 확인한다.
3. `growthMaterialSource` 및 `growthMaterialSourceAction`으로 실제 획득처를 열고 복귀한다. 선택 재료와 원래 화면이 복원되는지, 대표 출정 선행조건에 따른 안내가 유지되는지 확인한다.
4. 기본 제품 지갑과 함께 0개 재료를 확인한다. 검증 환경에서 조회 실패나 미연결 재료를 재현할 수 있으면 상태 표시와 재시도도 확인한다.

현재 제품은 재료별 진입 경로 한 개를 제공한다. 03 조립본의 세 푸시 버튼 대신 동일한 실제 경로를 공유하는 상세 행과 하단 버튼을 배치했다. 여러 획득처의 개별 버튼은 지갑과 출정 읽기 모델에서 마찬가지로 경로별 안내와 잠금 상태를 제공할 때 연결할 수 있다. 서랍의 45칸은 표시 기준이다.
