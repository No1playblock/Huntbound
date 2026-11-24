# 인벤토리 UI 버튼 상태·동작 인계표

Unity UI Toolkit에서 인벤토리 아트를 연결할 때 사용하는 문서다. PNG에는 패널·테두리·기호가 들어 있다. 버튼 라벨, 품목명, 강화 단계와 피해 수치는 Unity UI에서 표시한다.

- PNG 파일 위치: [ArtLibrary/UI/Growth/Inventory UI](../../ArtLibrary/UI/Growth/Inventory%20UI/)
- 배치 원점, 캔버스 크기, 알파 경계: [manifest.json](../../AssetSources/Art/UX-029-inventory/Inventory%20UI/manifest.json)
- 조립 화면 및 상태별 이미지: [인벤토리 검수 페이지](../reports/UX-029-inventory-reference.html)
- 검증 범위: 현행 동작은 연결된 소스 기준으로 확인했다. 새 PNG의 Unity 연결, Play Mode, 실기기 터치는 미실행이다.

## 상태별 PNG 선택

파일명은 `<파일군>-<상태>.png`다. 예를 들어 장비 탭이 선택된 상태에서 누르는 동안에는 `tab-equipment-selected-pressed.png`를 쓴다. 한 요소의 상태를 교체할 때는 같은 UI Rect를 사용한다. 별도 장비 아이콘은 자체 비율을 유지하며 슬롯 중앙에 배치한다.

| 표시 조건 | 상태 | 언제 표시하는가 |
| --- | --- | --- |
| 기본 | `normal` | 사용할 수 있고 선택·포커스·누름이 없을 때 |
| 누름 | `pressed` | 선택되지 않은 요소를 누르는 동안 |
| 포커스 | `focus` | 선택되지 않은 요소에 입력 포커스가 있을 때 |
| 선택 | `selected` | 현재 탭이나 품목, 또는 강조하는 동작을 표시할 때 |
| 선택 중 누름 | `selected-pressed` | 선택된 요소를 누르는 동안 |
| 선택 중 포커스 | `selected-focus` | 선택된 요소에 입력 포커스가 있을 때 |
| 비활성 | `disabled` | 준비 중이거나 실행할 수 없을 때. 입력도 비활성화한다. |

상태가 겹칠 때 적용할 순서는 **비활성 → 누름 → 포커스 → 선택 → 기본**이다. 누름과 포커스를 표시할 때 기존 선택 여부에 맞는 조합 파일을 쓴다. 입력을 놓거나 취소하면 현재 선택·포커스를 다시 계산한다. 실제 동작은 유효한 버튼 활성화 이벤트에서 실행한다. 현행 활성 버튼은 Tab과 Shift+Tab으로 탐색할 수 있다.

## 화면 요소와 활성화 결과

| 요소 | PNG와 표시 조건 | 현행 동작 및 연결 지점 |
| --- | --- | --- |
| 장비 탭 | `tab-equipment`. 장비 페이지에서 선택. 탭 두 개의 뒤에 `panel-equipment-material-tabs.png`를 사용한다. | `growthGearTab`으로 장비 목록과 상세를 연다. 기존 장비 선택이 유효하면 유지한다. |
| 재료 탭 | `tab-materials`. 재료 페이지에서 선택. | `growthMaterialTab`으로 같은 인벤토리의 재료 보기로 이동한다. 조회 전환이며 장착 변경이나 재료 차감은 발생하지 않는다. |
| 캐릭터 부위 슬롯 | `slot-character`. 무기 슬롯은 선택 상태를 표시할 수 있다. 미지원 부위는 `slot-character-disabled.png`와 해당 `icon-equipment-…-empty.png`를 쓴다. | 손 슬롯은 장착 중인 장비를 선택한다. 손이 비어 있고 보유품이 있으면 첫 품목을 선택한다. 현행 조끼·장갑·장신구는 표시용이다. |
| 외형 표시 준비 중 | `button-appearance-disabled.png` 위에 `icon-checkbox-unchecked.png`. `icon-checkbox-checked.png`는 향후 외형 표시가 켜진 상태에 사용할 수 있다. | `growthAppearanceUnsupported`는 안내 표시다. 현행 화면에는 외형 토글과 저장 동작이 없고 렘은 고정 초상으로 표시된다. |
| 보유 장비 칸 | `cell-inventory`. 빈 칸은 기본 판넬을 표시한다. 품목 그림은 판넬 위에 얹는다. | 보유 셀 활성화 시 `State.Select(instanceId)`로 상세 후보를 변경한다. 빈 칸에는 클릭 동작이 없다. |
| 장착 해제 / 장착 | `button-unequip`. 목업의 강조된 해제에는 `selected`, `selected-pressed` 등을 사용한다. 장착에도 같은 파일군을 재사용할 수 있으며 라벨은 Unity에서 바꾼다. | 선택품이 장착 중이면 `growthUnequip`에서 `State.Equip(true)`, 미장착이면 `growthEquip`에서 `State.Equip(false)`를 호출한다. 처리 결과를 받아 인벤토리를 다시 표시한다. |
| 강화 | `button-upgrade`. 목업은 기본·누름을 사용한다. 대상이 없으면 현행 화면에서 강화 동작을 표시하지 않는다. | `growthPrimary`로 선택 ID를 전달해 정비 화면을 연다. 실제 비용 차감과 강화 단계 변경은 정비 화면에서 별도로 확정한다. |
| 뒤로 | `button-back` 위에 `icon-nav-back.png`. | `growthBack` 또는 Escape가 `Back()`을 호출한다. 내부 이동 기록이 있으면 이전 화면·탭과 유효한 선택을 복원한다. 기록이 없으면 창을 닫고 호출자에게 제어를 돌려준다. 처리 중·읽기 오류는 기존 복구 흐름을 따른다. |
| 장비 교체 | `button-swap` 위에 `icon-nav-swap.png`. 유효한 다른 장비가 없으면 비활성을 사용한다. | 현행은 상세 영역에서 후보를 비교한다. 하단 교체 버튼과 별도 비교 화면은 설계상의 연결 대상이다. 구현 시 같은 부위의 다른 유효한 후보에서만 비교를 열고, 실제 장착은 별도 확정으로 처리한다. |

## 인벤토리 셀과 장착 표시

1. 현재 보는 품목 ID로 셀의 기본·선택을 정하고, 누름·포커스에 따라 해당 PNG를 고른다. 인벤토리 셀 상태 파일은 모두 **83×85px**다.
2. 품목 아이콘을 올린다. 품목 ID가 장착된 손 슬롯 ID와 일치하면 `icon-check.png`를 셀 우하단에 한 번 표시한다. 강화 단계는 Unity 텍스트를 사용한다.
3. 체크를 포함한 `cell-inventory-equipped.png`는 **선택+장착**, `cell-inventory-equipped-unselected.png`는 **기본+장착** 조립본이다. 이 파일을 쓰면 별도 체크 오버레이는 생략한다. 장착 상태에서 누름·포커스까지 표시할 때는 기본 상태 PNG와 분리 체크를 조합한다.
4. 상세에서 선택 ID와 장착 ID가 같으면 `panel-equipped-status-on.png` 위에 체크와 라벨을 배치한다. 다르면 `panel-equipped-status-off.png`와 미장착 라벨을 사용한다. 능력치에는 `panel-stat-table.png`와 `icon-stat-basic-hp.png`, `icon-stat-guard.png`, `icon-stat-resend-hp.png`를 사용한다.
5. 장착·해제 명령의 결과를 읽은 다음 손 슬롯, 셀 체크, 상세 배지와 능력치를 갱신한다. 해제한 품목은 가방에 남으므로 기존 상세 선택을 유지할 수 있다. 결과가 불명확하면 기존 복구 흐름에서 저장 상태를 확인한다.

## 연결 소스

- 장비 목록·상세·장착·정비 진입: [DeliveryGrowthCompactInventory.cs](../../Huntbound/Assets/Scripts/Delivery/GrowthUI/DeliveryGrowthCompactInventory.cs), [DeliveryGrowthUIState.cs](../../Huntbound/Assets/Scripts/Delivery/GrowthUI/DeliveryGrowthUIState.cs)
- 장비·재료 탭 및 화면 전환: [DeliveryGrowthV3.cs](../../Huntbound/Assets/Scripts/Delivery/GrowthUI/DeliveryGrowthV3.cs), [DeliveryGrowthNavigation.cs](../../Huntbound/Assets/Scripts/Delivery/GrowthUI/DeliveryGrowthNavigation.cs)
- 뒤로·키보드·호출자 복귀: [DeliveryGrowthScreen.cs](../../Huntbound/Assets/Scripts/Delivery/GrowthUI/DeliveryGrowthScreen.cs), [CODE-115 복귀 인계](CODE-115.md)
- 별도 비교 화면 설계: [기존 UX-029 동작 맵](../../AssetSources/Art/UX-029-inventory/button-state-panel-map.json)

