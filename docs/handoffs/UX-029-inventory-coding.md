
# UX-029 인벤토리 Unity 연결 인계

- 작업 ID는 UX-029-inventory-coding이며 INT-070에서 검토한 인벤토리 아트를 장비 화면에 연결한다.
- 작업 환경은 D:/StealTheMove의 develop, 기준 커밋은 587bd3e다. 기존 작업 디렉터리의 변경을 유지했다.
- 사용자는 라벨 좌우 정렬, 부모 패널 안의 글자·아이콘 경계, 해상도 변경에 따른 버튼 위치를 우선 검수하도록 요청했다. AI가 인계표와 Unity UI Toolkit을 기준으로 제품 코드와 배치를 작성했다. 상태 이미지와 아이콘은 기존 납품본을 사용했다.
- 통합 검수 기준은 실제 거점에서 인벤토리를 열고 가로 1280×720과 1600×720에서 배치, 장착 표시, 탭 전환, 기본 입력과 복귀를 확인하는 것이다. 별도 비교 화면과 Android 기기 검수는 후속 범위다.

## 인계표 연결

화면과 상태의 원본 기준은 [인벤토리 버튼 상태·동작 인계표](UX-029-inventory-button-states.md)와 [아트 manifest](../../AssetSources/Art/UX-029-inventory/Inventory%20UI/manifest.json)다. 원본 에셋은 [ArtLibrary 인벤토리](../../ArtLibrary/UI/Growth/Inventory%20UI/)에서 볼 수 있다.

| Unity 요소 | 제품 연결 및 표시 기준 |
| --- | --- |
| growthGearTab, growthMaterialTab | 같은 부모를 공유하며 장비·재료 양쪽에서 위치, 크기와 이미지 원본 비율을 유지한다. 배경판과 텍스트는 각각 별도 요소다. |
| growthHandSocket, growthDisplaySlot-0~2 | 손 슬롯은 장착품 또는 첫 보유품을 선택한다. 미지원 슬롯은 비활성 그림과 해당 아이콘을 표시한다. 외형 버튼은 안내용이다. |
| growthGear-\*, growthEquipmentGrid | 선택 ID와 장착 ID를 별도로 사용한다. 셀 상태 PNG 위에 장착 체크를 한 번 표시하고, 강화 단계는 기존 저장 데이터를 읽어 그린다. 빈 셀은 표시용이다. |
| growthEquipmentDetail, growthGearComparison | 장비명 왼쪽 정렬, 피해 이름 왼쪽 정렬, 실수치와 미리보기 오른쪽 정렬. 장착·해제 후 기존 원장 결과에서 손 슬롯, 선택품, 피해 표시를 다시 계산한다. |
| growthEquip, growthUnequip, growthPrimary | 장착과 해제는 선택품의 장착 여부에 맞춰 하나씩 보인다. 강화는 선택품이 있을 때 현행 정비 화면을 연다. |
| growthBack, growthSwap, growthClose | 뒤로는 기존 복귀 경로를 사용한다. 교체는 장착품과 같은 부위의 다른 유효 후보가 있을 때 인벤토리 상세를 갱신한다. 현행 원장은 손 장비 한 개를 지급하므로 정상 저장에서는 비활성 상태를 확인할 수 있다. 기존 닫기 입력을 하단에 유지하고 뒤로 버튼 그림을 재사용했다. |

## 구현 파일

| 경로 | 용도 |
| --- | --- |
| Huntbound/Assets/Scripts/Delivery/GrowthUI/DeliveryGrowthCompactInventory.cs | UI Toolkit 시각 요소, 상태 표시, 부모 기준 확대·축소, 상세 표시 |
| Huntbound/Assets/Scripts/Delivery/GrowthUI/DeliveryGrowthScreen.cs, DeliveryGrowthV3.cs | 기존 인벤토리 진입 경로, 상태 복구 중 기존 화면 사용, 탭 전환과 포커스 순서 |
| Huntbound/Assets/Resources/Delivery/GrowthUI/CompactInventory.uss, InventoryLayout.json, GrowthText.json | 기준 크기, 로컬 위치, 텍스트 정렬과 색상, 상태 그림 및 문구 |
| Huntbound/Assets/Resources/Delivery/UiKitV3/UX029/Catalogs/Inventory.json 및 Inventory/ | 기존 DeliveryUiKit 레지스트리에 34개 ID, 사용 PNG 82개와 Unity 메타 등록 |

배경과 장식은 1672×734 기준으로 유지하고, 부모를 한 번 균일하게 확대·축소한다. 장비판, 가방, 상세, 탭과 하단 버튼마다 그 안의 아이콘·라벨을 자식으로 둔다. 좁아질 때도 장비 아이콘의 비율과 버튼 상태 간 외곽이 유지된다. 최종 통합은 현재 제품 씬의 기존 성장 UI 진입점을 사용한다.

## 검증 자료

- 기준본은 격리 Unity 6000.4.7f1의 Hunt 씬에서 실제 거점 → 인벤토리 → 거점 진입을 두 해상도로 확인했다. [수정 전 캡처 1280×720](../../evidence/UX-029-inventory-coding/before/1280/equipment.png) · [1600×720](../../evidence/UX-029-inventory-coding/before/1600/equipment.png)
- 첫 실제 적용에서 장비→재료 전환 시 탭 위치와 크기가 바뀌었고, 상세 피해 수치 색이 종이 배경에서 흐렸다. 공통 탭 부모와 배율을 적용하고 피해 숫자를 어두운 색으로 지정했다. 외형 안내는 짧은 한 줄로 바꾸고 보유량은 가방 명패 안으로 이동했다. [첫 적용 검사](../../evidence/UX-029-inventory-coding/first-after/audit.txt)
- PNG 82개에 대해 Unity 등록 치수와 제작 manifest의 SHA256, ArtLibrary 열람본 바이트, PNG GUID의 중복 여부를 대조했다. 공용 UI 카탈로그의 321개 ID는 모두 고유했다.
- 실기기 터치, 컷아웃 방향별 표시 및 다중 장비 교체 후보는 미검증이다. Android 빌드는 실행하지 않았다.


- 최종 Unity Play Mode에서 684개 검사를 모두 통과했다. 두 해상도에서 생산 씬의 거점으로 진입한 뒤 장비·재료 탭 좌표, 제목과 탭 사이 간격, 글자·아이콘의 부모 경계, 피해 값의 좌우 정렬, 선택+누름 그림, 키보드 Tab·Shift+Tab, 모의 터치 취소, 장착·해제, 강화 진입 및 뒤로 복귀를 확인했다. [검사 로그](../../evidence/UX-029-inventory-coding/after/audit.txt) · [Unity 로그](../../evidence/UX-029-inventory-coding/after.log)
- 실제 화면을 열어 장착, 해제, 버튼 누름, 재료 탭의 배치를 검토했다. [1280×720 장비](../../evidence/UX-029-inventory-coding/after/1280/equipment.png) · [1600×720 장비](../../evidence/UX-029-inventory-coding/after/1600/equipment.png) · [1600×720 재료](../../evidence/UX-029-inventory-coding/after/1600/materials.png)
- 같은 인벤토리를 열어 둔 채 1280×720 → 1600×720 → 1280×720으로 UIDocument 렌더 대상 크기를 바꿨다. 330개 검사에서 동일한 선택품과 UI 인스턴스를 유지했고, 손 슬롯과 뒤로 버튼은 부모 안에서 클릭 가능한 위치를 지켰다. 원래 해상도에서 두 요소의 경계가 1 패널 단위 이내로 복원됐고, 뒤로 버튼은 거점으로 돌아갔다. [해상도 전환 검사](../../evidence/UX-029-inventory-coding/resize/audit.txt)
- Play Mode 픽스처는 장비 한 개를 보유한 프로필을 사용했다. 완전 미보유 프로필의 Play Mode 실행은 미검증이다.
- Unity Editor 시작 시 Search 인덱스 예외가 수정 전 에디터 로그에도 나타났다. 최종 검증의 컴파일과 검수 실행은 성공했다.

통합 대기 상태로 인계한다. 팀 작업표 및 ArtLibrary의 Unity 적용 상태는 통합 담당자가 최종 판정할 때 갱신한다.

