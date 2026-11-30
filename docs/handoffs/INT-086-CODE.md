# INT-086 Unity UI 적용 인계

2026-11-23 KST · 코딩 담당 · `D:/StealTheMove` · `develop` 작업 트리

13개 대표 상태를 제품 UXML에 연결해 통합 대기다. 격리 Unity 6000.4.7f1에서 Edit 47개, Play 709개 검사를 통과했다. 09는 실제 대사가 보이는 1920×1080 프레임을 확인했다. 나머지 대표 상태는 1920×1080, 1280×720, 1600×720 및 1920 복귀를 확인했다. [전체 비교 HTML](../reports/INT-086-CODE.html) · [최종 Edit](../../evidence/INT-086/code/final-visual/edit/result.json) · [최종 Play](../../evidence/INT-086/code/final-visual/runtime/result.json)

## 01 인벤토리 · 통합 대기

게임의 인벤토리는 UI Builder에서 여는 [01-Inventory.uxml](../../Huntbound/Assets/Resources/Delivery/UiBuilderLayouts/01-Inventory.uxml)을 직접 로드한다. 세 판, 상단 레일, 6×4 슬롯, 회수봉 틀, 장착 배지, 능력치 행과 하단 버튼은 UXML 계층에 배치했다. C#은 선택과 실제 데이터, 버튼 콜백을 바인딩한다.

| 변경 | 내용 |
| --- | --- |
| [01-Inventory.uxml](../../Huntbound/Assets/Resources/Delivery/UiBuilderLayouts/01-Inventory.uxml) | 목업 기준으로 패널과 자식 위치 수정. 장비명과 능력치 이름은 왼쪽, 능력치 수치는 오른쪽, 탭과 버튼 문구는 가운데에 배치했다. |
| [CompactInventory.uss](../../Huntbound/Assets/Resources/Delivery/GrowthUI/CompactInventory.uss) | 01의 손 장비 슬롯 상태와 아이콘 영역을 적용했다. 다른 화면에서 사용하는 슬롯 스타일은 유지했다. |
| [DeliveryGrowthCompactInventory.cs](../../Huntbound/Assets/Scripts/Delivery/GrowthUI/DeliveryGrowthCompactInventory.cs) | 실제 회수봉과 장착 선택으로 체크·장착 배지를 표시한다. 빈 가방에서는 편집 예시 아이템·능력치 판을 숨긴다. |
| [Inventory086](../../Huntbound/Assets/Resources/Delivery/UiKitV3/UX029/Inventory086/) | PNG 23장과 고유 Unity 메타를 전용 폴더에 추가했다. 원래 장비·아이콘·버튼 참조를 재사용했고, 비장착 배지 원화는 이번 상태 표현에서 미사용이다. |

### 검증

- 1920×1080에서 목업, 격리 Unity 6000.4.7f1 Edit 문서 렌더, 실제 회수봉 +1 장착 Play를 직접 확인했다. 주요 요소 28개의 Edit·Play 화면 좌표와 크기가 일치했다. [비교 HTML](../reports/INT-086-CODE.html) · [좌표 측정](../../evidence/INT-086/code/01-edit-play-rects.json)
- Edit 7개, Play 304개 검사를 통과했다. Play에서 1920×1080 → 1280×720 → 1600×720 → 1920×1080 전환, 장착·해제, 조회 중 장부 무변경, 재료 탭, 강화 화면 진입, 거점 복귀와 메인 스토리 열기 가능 상태, 교체 비활성, 빈 가방을 확인했다. [Edit 결과](../../evidence/INT-086/code/after/edit/result.json) · [Play 결과](../../evidence/INT-086/code/after/runtime/result.json)
- PNG 23장의 인계 SHA-256 및 캔버스 치수를 대조했다. 세 장의 큰 판은 서로 다른 부모에 두고, 아이콘은 원래 비율을 유지했다. [아트 대조](../../evidence/INT-086/code/01-art-verified.json) · [목표 좌표](../../evidence/INT-086/code/01-target-rects.json)
- UX 검토 후 비활성 장비판 3개를 `contain`으로 교정했다. 160×212 PNG가 슬롯 내부에서 원래 비율을 유지하고 슬롯과 내부 아이콘의 좌표는 유지된다. 기존 1672×734 배경의 Edit와 Play 스타일은 둘 다 균일 `cover`였다. 원본을 그대로 쓰므로 화면 양쪽 일부가 잘린다. [UX 측정](../../evidence/INT-086/ux/01-after-measurements.json)
- 현행 장부에서는 비교할 추가 장비가 없는 상태를 검증했다. 장비 교체 성공, 강화 차감, 보상 지급, 실제 기기 테스트는 이번 01 검수 범위 밖이다. 해상도 실측은 위 세 화면 크기에서 수행했다.

### 수정 기록

- 이전에는 가방의 금속 레일과 상세 행택의 높이, 6×4 슬롯 배치가 목업과 달랐다. 기존 UXML의 위치와 일부 아트 비율을 조정하고, 목업 크기로 제작된 판을 올린 뒤 동일 화면에서 다시 캡처했다. [수정 전 Play](../../evidence/INT-085/after/runtime/1920x1080/01-inventory.png) · [수정 후 Play](../../evidence/INT-086/code/after/runtime/1920x1080/01-inventory.png)
- 첫 검수는 격리 복사본에 남은 구형 테스트가 삭제된 `SelectedReceiptId`를 참조해 컴파일을 중단했다. 확인된 구형 스크립트만 증거 폴더에 보관하고 재실행했다. [이전 로그](../../evidence/INT-086/code/interim/Int086InventoryEdit.log) · [보관한 스크립트](../../evidence/INT-086/code/retired-audits/)

통합 시 인벤토리 화면의 UXML을 편집 원본으로 사용한다. 확인할 상태는 회수봉 +1 장착, 장착 해제, 빈 가방이다. 최신 ArtLibrary 합본 행은 [아트 인계](INT-086-ART.md)에 있다.

## 03 재료 가방

[03-Materials.uxml](../../Huntbound/Assets/Resources/Delivery/UiBuilderLayouts/03-Materials.uxml)에 목업 기준 상단 레일, 서랍 `76,149,1160,831`, 상세 행택 `1236,139,615,841`을 배치했다. 9×5 셀의 내부 아이콘은 비율을 유지한다. 상세 설명은 내부에서 세로로 스크롤하고 획득처 버튼은 행택 아래에 고정된다. 재료 가방 목업에 맞춰 탭 표시 및 클릭 영역을 장비 307×65, 재료 308×65로 잡았다.

[Materials086](../../Huntbound/Assets/Resources/Delivery/UiKitV3/UX029/Materials086/)에 03 아트 18장을 새 메타로 추가했다. 상단 금속선 네 장은 01 전용 폴더에서 기존 파일을 읽는다. 무기판·버튼 화살표는 기존 공용 이미지이며, 상세 아이콘과 수량은 기존 재료 지갑에 연결한다. 획득처는 선택 ID와 `SourceLinked`를 사용하고, 실제 설명과 단일 획득처 동작을 사용한다. [03 아트 해시·치수](../../evidence/INT-086/code/03-art-verified.json)

수정 전에는 서랍과 행택의 상단이 낮고 획득처 버튼 위치도 목업과 달랐다. 03 UXML과 [상태 스타일](../../Huntbound/Assets/Resources/Delivery/GrowthUI/Materials03.uss)에서 수정했다. 재료 선택, 빈 셀이 입력을 받지 않는 방식, 수량 조회 및 지급 계약은 기존 [C# 연결](../../Huntbound/Assets/Scripts/Delivery/GrowthUI/DeliveryGrowthMaterials03.cs)을 사용한다. [수정 전 Play](../../evidence/INT-085/after/runtime/1920x1080/03-materials.png)

## 05 미배달국 거점

새 광장 PNG의 해시와 1920×1080 크기를 대조했다. [05-Hub.uxml](../../Huntbound/Assets/Resources/Delivery/UiBuilderLayouts/05-Hub.uxml)에 연결했고, 화면 채우기에 쓰이는 배경도 같은 UXML의 이미지 참조를 읽는다. 카드 3장은 각각 842×197이며 기존 상태 PNG와 삽화를 원래 비율로 사용한다. 메달은 목업처럼 카드 위로 일부 겹치는 비입력 장식이다. [05 아트 해시·치수](../../evidence/INT-086/code/05-art-verified.json)

세 출정 카드와 인벤토리·강화 진입만 배치했다. 카드 잠금 문구·상세 진입 권한·저장 복구는 기존 [거점 코드](../../Huntbound/Assets/Scripts/HuntViewPlayerTitle.cs)를 사용한다. [수정 전 Play](../../evidence/INT-085/after/runtime/1920x1080/01-hub.png)

거점 제목은 44→36px로 줄였다. 문구 실측은 196×52이며 246×55 라벨 안에 들어간다. 메인 스토리·인벤토리·강화 진입과 새 프로필 B/C의 잠금 사유 및 상세 진입 시 출정 비활성을 확인했다. [제목 실측](../../evidence/INT-086/code/05-title-fit.json) · [거점 잠금 캡처](../../evidence/INT-086/code/final-visual/runtime/1920x1080/05-hub-fresh-profile.png)

## 추가 적용과 실제 확인

| 화면 | 제품 변경과 Play 결과 |
| --- | --- |
| 02 / 12b 강화 | [작업대](../../Huntbound/Assets/Resources/Delivery/UiBuilderLayouts/02-Upgrade.uxml)의 트레이, 비용·능력치, 장비 프레임 및 [확인 창](../../Huntbound/Assets/Resources/Delivery/UiBuilderLayouts/12-UpgradeConfirmation.uxml)의 전용 봉투와 능력치 3행을 맞췄다. 열기와 취소는 무차감, 확인은 부품 4개에서 3개 차감 및 회수봉 +0에서 +1을 한 번 적용했다. 완료 후 인벤토리 복귀를 확인했다. |
| 03 재료 가방 | 정비 부품의 실제 수량, 선택 툴팁, 획득처 진입과 선택 복귀를 확인했다. 조회 전후 장부가 같았다. 획득처 비활성은 격리 검수에서 소인 합금에 비연결 상태를 공급해 확인했다. |
| 04 배달 완료 보상 | [정산 문서](../../Huntbound/Assets/Resources/Delivery/UiBuilderLayouts/04-DeliveryReceipt.uxml)의 종이·클립·소인·보상 카드·수량판을 재배치했다. 실제 최초 지급 영수증에서 장비와 부품, 비교 진입을 확인했고 조회 전후 장부가 같았다. |
| 06 메인 스토리 | [선택](../../Huntbound/Assets/Resources/Delivery/UiBuilderLayouts/06-MainStory.uxml)·[미선택](../../Huntbound/Assets/Resources/Delivery/UiBuilderLayouts/06-MainStory-Unselected.uxml) 문서에 제목 장식을 연결했다. 실제 1-1을 선택해 의뢰서와 고리·소인을 확인했다. 닫으면 선택이 해제되고 여정 폭은 유지된다. |
| 07 장비 비교 | [비교 문서](../../Huntbound/Assets/Resources/Delivery/UiBuilderLayouts/07-EquipmentComparison.uxml)에 청사진, 5×5 가방, 두 행택을 배치했다. 동일 장비에서 교체 비활성과 뒤로를 확인했다. |
| 08 전투 HUD | [HUD 문서](../../Huntbound/Assets/Resources/Delivery/UiBuilderLayouts/08-CombatHUD.uxml)의 초상틀과 체력·목표·조작 아이콘을 조정했다. 거점에서 실제 첫 배달에 들어가 목표가 한 줄에 표시되고 빈 보관함이 숨겨지는 것을 확인했다. |
| 09 첫 배달 대사 | [대사 문서](../../Huntbound/Assets/Resources/Delivery/UiBuilderLayouts/09-IntroDialogue.uxml)의 우표·초상·이름과 말풍선을 배치했다. 경고 삼각형으로 렌더된 건너뛰기 장식은 기존 공용 쌍화살표로 교체했다. 실제 “파란 차양… 저기네.” 대사와 건너뛰기 후 전투 HUD를 확인했다. |
| 10 경로 선택 | [경로 문서](../../Huntbound/Assets/Resources/Delivery/UiBuilderLayouts/10-RouteChoice.uxml)의 창고 배경, 같은 크기의 카드 상태 7장, 소인을 적용했다. 실제 경로 선택에서 미선택 확정 비활성, 안전 경로 미리보기와 확정 입력에 따른 분기 진행을 확인했다. |
| 11 일시정지 | [일시정지 문서](../../Huntbound/Assets/Resources/Delivery/UiBuilderLayouts/11-Pause.uxml)에 판·봉랍·세 행동을 붙였다. 실제 첫 배달 전투에서 일시정지, 포기 확인 열기·취소, 계속하기를 확인했다. |

### 설치와 검증 범위

- 신규 PNG 63장의 인계 SHA-256과 캔버스 치수를 확인했다. 이번 화면 전용 이름과 Unity 메타를 추가했다. 04와 09는 기존 PNG를 재배치했다. [06 자산 확인](../../evidence/INT-086/code/06-art-verified.json) · [02·12b 자산 확인](../../evidence/INT-086/code/02-12-art-verified.json) · [07·08·10·11 자산 확인](../../evidence/INT-086/code/07-08-10-11-art-verified.json)
- 기존 격리 프로젝트의 ILPP 연결 오류는 새 격리 프로젝트를 사용해 해결했다. 최종 Edit와 Play 프로세스가 모두 종료 코드 0을 반환했다. [실패 로그](../../evidence/INT-086/code/final-retry/Int086InventoryEdit.log) · [재현 스크립트](../../evidence/INT-086/code/run.ps1)
- B 효과 없음 확정은 이번 합성 포인터에서 진행되지 않아 기존 공개 모델 메서드로 경로 상태를 준비했다. 경로 확정 버튼은 별도로 실제 입력이 통과했다. 반복 정산, 실제 장비 교체 성공, 전투 실패와 중단 기록, 물리 기기와 APK는 이번 대표 상태 검증에 포함되지 않았다.
- UI Builder 제품 문서를 직접 로드하고 기존 ID에서 실제 데이터·입력을 연결하는 기준을 [코딩 지침](../roles/code.md)에 기록했다.

## 인벤토리 슬롯 명패 후속 교정

사용자 요청으로 캐릭터 패널의 무기·조끼·장갑·장신구 명패를 각 부모 슬롯의 가로 중앙에 맞췄다. 무기 명패의 기존 고정 좌표는 라벨 중심이 슬롯 중심보다 2.5px 오른쪽에 있었다. 네 라벨 모두 왼쪽·오른쪽 여백 9px과 `middle-center`를 UXML에 지정했다.

격리 Unity에서 Edit 1920×1080과 Play 1920×1080, 1280×720, 1600×720 및 1920 복귀 시 네 명패의 해석된 정렬과 부모 슬롯 중심을 대조했다. 무기 선택 후에도 같은 정렬을 확인했다. [Play 캡처](../../evidence/INT-087/slot-alignment/runtime/1920x1080/01-inventory.png) · [Edit 로그](../../evidence/INT-087/slot-alignment/Int086InventoryEdit.log) · [Play 로그](../../evidence/INT-087/slot-alignment/Int086InventoryPlay.log)

## 장비·재료 탭 후속 교정

- 보유 장비 셀의 아이콘 영역을 슬롯 너비·높이의 60%로 줄여 중앙에 배치했다. 셀 체크를 제거하고 선택 테두리와 상세 장착 상태를 사용한다. 재료 셀 아이콘도 가운데에 놓고 수량 라벨은 오른쪽과 아래에서 8px씩 띄웠다.
- 재료 상세와 슬롯 툴팁의 획득처 버튼을 제거했다. 상세 설명에는 정비 부품의 회수봉 강화 용도와 다른 재료의 현재 사용 여부를 표시한다.
- 두 UXML은 장비 화면의 배경·상단 장식·340×74 탭·39px 탭 문구·뒤로 버튼 좌표를 공유한다. 뒤로는 화살표와 문구를 한 줄로 묶어 버튼의 가로·세로 중앙에 배치했다.
- 첫 검수에서 공용 편집 스타일이 장비 아이콘 영역을 80%로 덮어썼다. 편집과 Play에 공통으로 적용되는 규칙을 60%로 수정했다. 수량 여백은 상·하단 스타일 원본이 아니라 런타임에서 계산된 슬롯·라벨 사각형으로 확인했다. [초기 검수](../../evidence/INT-087/inventory-tab-polish/runtime/result.json) · [세 해상도 Play 검증](../../evidence/INT-087/inventory-tab-polish-verified/runtime/result.json)
- 최종 Edit 14개와 Play 160개 검사가 통과했다. 1920×1080, 1280×720, 1600×720에서 두 화면의 탭과 뒤로 버튼 크기·위치가 일치했다. 재료 선택, 사용처 안내, 격리 검수 원장 무변경과 뒤로 복귀를 확인했다. [최종 Play](../../evidence/INT-087/inventory-tab-polish-complete/runtime/result.json)

## 05 타이틀 화면 후속 교정

첫 화면의 제목은 게임의 영문 표시명인 DEAD LETTER SHIFT로 바꿨다. 일반 상태의 우측 하단 안내를 숨기고 실제 저장 복구와 오류 표시는 유지했다. 인벤토리·강화 버튼은 중심을 유지하며 높이를 78px에서 84px로 늘렸고, 아이콘과 문구를 같은 행에 묶어 가로·세로 중앙에 배치했다.

칸의 파란 선은 기존 기본 이미지에 그려져 있었다. 세 출정 카드의 기본·선택·포커스·눌림을 파란 선 없는 기존 프레임으로 연결했고 실제 B/C 잠금 표시는 유지했다. 월계수는 기존 원화 일부를 좌우 독립 요소에 사용했고 밑줄은 별도 그래픽 요소로 내려 배치했다. [이전 Play](../../evidence/INT-086/code/final-visual/runtime/1920x1080/05-hub.png) · [새 Edit](../../evidence/INT-086/code/title-screen-adjustment/edit/05-Hub.png) · [새 Play](../../evidence/INT-086/code/title-screen-adjustment/runtime/1920x1080/05-title.png)

격리 Unity Play 73개 검사를 통과했다. 1920×1080, 1280×720, 1600×720과 1920 복귀에서 버튼 정렬을 대조했다. 스토리·인벤토리·강화 버튼 진입과 새 프로필의 잠금 표시를 확인했다. [Play 결과](../../evidence/INT-086/code/title-screen-adjustment/runtime/result.json)

## 05 타이틀 카드 금색 프레임 교체

사용자가 타이틀에서 위·아래 테두리 두께 차이와 하단이 잘린 듯한 모양을 확인하고, 같은 두께의 금색 프레임을 요청했다. 기존 프레임은 842×197 이미지의 첫 줄과 마지막 줄까지 불투명 영역이 닿았다. [이전 Play](../../evidence/INT-086/code/title-screen-adjustment/runtime/1920x1080/05-title.png) · [교체 전 픽셀 측정](../../evidence/INT-086/code/title-gold-card-qa/before-frame.json)

UI 에셋 제작 담당이 ImageGen으로 금색 프레임을 제작했다. 생성 모델명은 미확인이다. 코딩 담당이 상태 PNG 10장의 SHA-256과 842×197 치수를 확인했다. 기본 프레임의 가로 방향 8개 표본에서 상·하단 금색 픽셀 수가 각각 일치했고, 첫 표시 행과 마지막 표시 행은 4와 192였다. 납품본은 가장자리마다 4px 투명 여백을 확보했다. [아트 납품표](../../AssetSources/Art/INT-086/title-gold-card/manifest.json) · [교체 후 픽셀 측정](../../evidence/INT-086/code/title-gold-card-qa/after-frame.json)

상태 PNG와 Unity 메타를 TitleGoldCard에 추가했다. 05-Hub가 읽는 상태 스타일과 Hub05 카탈로그의 기존 카드 ID에 새 자산을 등록했다. 메인 스토리, 반송품 회수, 반송국 진압에 같은 프레임을 썼으며 원래 842×197 카드 크기와 버튼 ID를 유지했다. [Unity 프레임](../../Huntbound/Assets/Resources/Delivery/UiKitV3/UX029/TitleGoldCard) · [상태 스타일](../../Huntbound/Assets/Resources/Delivery/PlayerTitle/Hub05States.uss) · [카탈로그](../../Huntbound/Assets/Resources/Delivery/UiKitV3/UX029/Catalogs/Hub05.json)

격리 Unity 6000.4.7f1에서 Edit 3개와 Play 95개 검사가 통과했다. 1920×1080, 1280×720, 1600×720 및 1920 복귀에서 새 프레임과 카드 경계를 확인했다. 실제 포인터 입력으로 세 상세 화면에 진입하고 뒤로 복귀했으며, 새 프로필에서 B/C 잠금 표시를 확인했다. 1920 Play 캡처에서 하단 금색 선이 세 카드 모두 이어진다. 포커스·눌림·비활성·선택의 개별 화면 캡처는 이번 검수 범위에 포함되지 않았다. [Edit 캡처](../../evidence/INT-086/code/title-gold-card/edit/05-Hub.png) · [Play 캡처](../../evidence/INT-086/code/title-gold-card/runtime/1920x1080/05-title-gold-unlocked.png) · [잠금 캡처](../../evidence/INT-086/code/title-gold-card/runtime/1920x1080/05-title-gold-locked.png) · [Play 결과](../../evidence/INT-086/code/title-gold-card/runtime/result.json)

## 03 재료 가방 서랍과 상세 후속 교정

- 재료 탭을 열어 서랍·상세 편지지의 상하 여백, 슬롯 경계, 실제 재료 선택 시 중복 수량 말풍선과 긴 이름을 확인한다. 이전 고정 패널과 슬롯은 별도 좌표로 놓였고 상세 아이콘 판은 직사각형이었다. [변경 전 Play](../../evidence/INT-087/inventory-tab-polish-complete/runtime/1920x1080/03-materials.png)
- `03-Materials.uxml`에서 서랍과 편지지를 중앙 그룹으로 묶고 동일한 87% 배율을 적용했다. 그리드 상단 여백을 줄이고 `Materials03.uss`에 가로 8칸과 세로 스크롤을 적용했다. 기본 위치에서 다섯 줄이 온전히 보이며, 기본 슬롯 수를 넘는 재료도 같은 서랍에 줄을 추가한다.
- `DeliveryGrowthMaterials03.cs`의 선택과 수량 연결을 유지하고 중복 말풍선 코드와 호출을 제거했다. 상세 아이콘 판을 136×136으로 바꾸고 이름·수량과 사용처를 편지지 소인 아래에 배치했다. 이름 영역은 397px이고 실제 글꼴 너비에 맞춰 20–36px 안에서 한 줄로 표시한다. 20px에서도 넘치는 이름은 말줄임을 사용한다.
- 격리 Unity 6000.4.7f1의 Edit와 Play가 종료 코드 0을 반환했다. Play 검사 52개에서 1920×1080, 1280×720, 1600×720의 패널 여백과 8칸 배치, 실제 방어구 후보의 한 줄 표시, 56개 검수 재료의 마지막 줄 선택과 스크롤 위치 유지, 말풍선 제거와 원장 무변경을 확인했다. 공유 Editor와 실제 기기는 이번 검수에 사용하지 않았다. [Edit 캡처](../../evidence/INT-087/material-drawer-refinement-final/edit/03-Materials.png) · [실제 방어구 후보 Play 캡처](../../evidence/INT-087/material-drawer-refinement-final/runtime/1920x1080/03-long-material-name.png) · [Play 검증](../../evidence/INT-087/material-drawer-refinement-final/runtime/result.json)

## 01 인벤토리 장착과 능력치 비교 후속 교정

- 캐릭터 이름과 초상화를 청사진 중앙에 배치했다. 무기·장갑은 왼쪽, 조끼·장신구는 오른쪽에서 각각 45px 띄웠으며 슬롯 크기와 행 위치를 통일했다. 첫 실행에서 장갑·조끼·장신구가 Unity 기본 버튼 여백을 물려받아 실제 경계가 2–4px 어긋난 것을 확인하고 네 슬롯에 같은 여백·아이콘 규칙을 적용했다. [초기 검수](../../evidence/INT-087/inventory-inline-equipment/runtime/result.json)
- 보유 장비 칸은 장착 여부와 관계없이 기존 강화 단계를 표시한다. 장비 수량을 뺀 명패는 세로 중앙에 배치했다. 재료 상세의 수량 배지는 제거했고 재료 칸에 실제 잔액을 표시한다. [이전 장비 화면](../../evidence/INT-087/inventory-tab-polish-complete/runtime/1920x1080/01-inventory.png) · [이전 재료 화면](../../evidence/INT-087/material-drawer-refinement-final/runtime/1920x1080/03-long-material-name.png)
- 별도 교체 화면 진입을 제거했다. 보유품을 누르면 인벤토리 상세에 현재 능력치와 해당 후보 장착 후 총합을 표시하고, '장착' 버튼만 기존 장착 명령을 실행한다. 정산 보상의 장비 선택도 일반 인벤토리에서 연다. 화살표 양쪽에 11px 여백을 두고 증가하는 후보값은 초록색, 감소하는 값은 빨간색으로 표시한다. 비교 항목은 기본 공격력, 방어 게이지 피해, 재발송 공격력, 최대 체력이다. 방어 게이지 피해는 적의 방어 게이지를 깎는 값이다. 긴 상세 이름과 강화 접미사는 한 줄에 맞춘다.
- 최종 격리 Unity 6000.4.7f1 Edit 14개와 Play 130개 검사가 통과했다. 1920×1080, 1280×720, 1600×720 및 1920 복귀에서 양쪽 슬롯 경계를 확인했다. 별도 메모리 저장으로 장비 9개와 미장착 회수봉 +1, 실제 포인터 장착, 스탯 증감과 이름·강화 한 줄 표시, 재료 슬롯 수량을 확인했다. 공유 Editor와 실제 기기는 이번 검수에 사용하지 않았다. [장비 Play](../../evidence/INT-087/inventory-inline-equipment-verified/runtime/1920x1080/01-compare-decrease.png) · [재료 Play](../../evidence/INT-087/inventory-inline-equipment-verified/runtime/1920x1080/03-materials.png) · [Play 검증](../../evidence/INT-087/inventory-inline-equipment-verified/runtime/result.json)

## 01 인벤토리와 02 강화 연결 후속 수정

사용자가 인벤토리와 강화 화면에서 슬롯이 판 밖으로 보이고, 보유 장비와 강화 대상의 관계 및 강화가 막힌 이유를 알기 어렵다고 보고했다. 기준은 develop 587bd3e의 작업 디렉터리이며, CODE-117의 시험 장비 데이터가 적용된 상태를 재현했다. [이전 강화 화면](../../evidence/INT-086/code/final-visual/runtime/1920x1080/02-upgrade-ready.png) · [시험 장비 인계](CODE-117.md)

- 기존 강화 목록은 이미 인벤토리 스냅샷을 공유했지만 모든 보유 칸에 회수봉 텍스처를 넣었고 상세에서는 손 슬롯만 읽었다. 시험 장비를 선택하면 레시피 조건에 걸려도 부족 안내로 분기할 수 있었다. 작업대에 인벤토리의 인스턴스 ID·장비명·종류별 이미지를 연결해 방어구와 장신구도 확인할 수 있도록 했다. 현행 +1 레시피가 있는 첫 배달 보상 회수봉은 작업대에서 장착할 수 있고, 다른 장비는 같은 화면에서 레시피가 없다는 이유를 표시한다. [강화 바인딩](../../Huntbound/Assets/Scripts/Delivery/GrowthUI/DeliveryGrowthWorkbench.cs) · [정비 승인 규칙](../../Huntbound/Assets/Scripts/Delivery/GrowthUI/DeliveryGrowthUIState.cs)
- 기존 작업대는 정비 부품 잔액을 읽기 위해 전체 출정·재료 카탈로그까지 조회했다. 강화 실행이 실제 차감하는 첫 배달 원장에서 보유량을 직접 읽도록 바꾸고, 레시피의 필요량과 별도 열에 배치했다. 재료 부족분·장착 요구·최대 단계·읽기 오류를 행동 영역 아래에 표시한다. 확정 모달과 기존 거래 규칙을 사용한다. [수량과 레이아웃](../../Huntbound/Assets/Resources/Delivery/UiBuilderLayouts/02-Upgrade.uxml) · [로스트아크 공식 재련 안내](https://www.playlostark.com/en-us/news/articles/lost-ark-academy-progression)
- 인벤토리 보유 판을 712×764로 키우고 6×4 그리드 양옆에 42px를 뒀다. 캐릭터 장착 칸도 부모 판의 양쪽 경계에서 58px 안으로 넣었다. 강화에서 보유 판은 580×804, 작업대는 1127×804로 넓혔으며 보유 칸이 금속 프레임 안에 들어가는지 확인했다. 배치는 UI Builder와 런타임에서 같은 UXML을 사용한다. [인벤토리 문서](../../Huntbound/Assets/Resources/Delivery/UiBuilderLayouts/01-Inventory.uxml) · [Unity UI Toolkit 배치 문서](https://docs.unity3d.com/6000.4/Documentation/Manual/UIE-LayoutEngine.html)
- Unity 6000.4.7f1 격리 Play의 가상 원장에 첫 배달 보상과 CODE-117 장비 8개를 준비했다. 양쪽 화면의 9개 항목, 선택 이관, 시험 장비 선택 시 레시피 안내, 작업대 장착, 확정 취소 무차감, 실제 강화 +1과 부품 4→1을 확인했다. 최대 단계에서 중복 차감이 막히고 인벤토리로 돌아간다. 1920×1080, 1280×720, 1600×720과 1920 복귀에서 슬롯 경계를 확인했다. 기본 계약에서 첫 보상 부품 4개로 3개가 필요한 1회 강화만 가능해, 유효 저장을 사용한 부품 부족 상태와 사용자의 실제 저장은 검수하지 않았다.

최종 Edit 10개와 Play 224개 검사가 통과했다. 동시 작업 중인 Unity 사본 대신 전용 사본에서 실행했다. 요청 상태는 통합 대기다. [인벤토리 Play](../../evidence/INT-086/code/upgrade-inventory-final/runtime/1920x1080/01-inventory-linked.png) · [강화 준비](../../evidence/INT-086/code/upgrade-inventory-final/runtime/1920x1080/02-upgrade-ready.png) · [강화 불가](../../evidence/INT-086/code/upgrade-inventory-final/runtime/1920x1080/02-upgrade-no-recipe.png) · [강화 완료](../../evidence/INT-086/code/upgrade-inventory-final/runtime/1920x1080/02-upgrade-success.png) · [Play 결과](../../evidence/INT-086/code/upgrade-inventory-final/runtime/result.json)

## 타이틀과 출정 삽화 제품 적용

- 아트 매니페스트의 제품 PNG 14장을 교체했다. 05 타이틀의 배경과 카드 삽화 3장, 06 메인 배경과 스테이지 썸네일 6장, 1-2 의뢰서와 B/C 상세 삽화가 대상이다. 교체 전후 SHA-256, 치수와 Unity GUID를 대조했고 14개 가져오기 메타 파일의 SHA-256이 일치했다. 타이틀은 `hub-wallpaper-int086.png`에 반영했다. [제품 적용 기록](../../evidence/INT-086/code/ui-scenery-style/applied-assets.json)
- Unity 6000.4.7f1 격리 Play에서 동일한 진행도와 포인터 입력으로 1920×1080 전후 캡처 5쌍을 얻었다. 메인 미선택과 1-2 선택, 반송품 회수와 반송국 진압 진입·복귀, 실제 배경·삽화 연결을 확인했다. 보이는 이름 있는 버튼의 문구와 경계, 상세 조회 전후 원장이 일치했다. 기존 미선택 빠른 시작을 유지하고 의뢰서만 닫힌 상태를 확인했다. 최초 사본에서 ILPP 연결이 지연돼 다른 격리 사본에서 동일 절차를 완료했다. [전후 검증 및 캡처 목록](../../evidence/INT-086/code/ui-scenery-style/verification.json) · [재현 스크립트](../../evidence/INT-086/code/ui-scenery-style/reproduce.ps1)
- 출정 확정 이후 전투와 실제 기기 검수는 포함되지 않았다. [비교 보고서](../reports/INT-086-ui-scenery-style.html)

### 사용자 최종 채택

2026-11-23 KST. 사용자가 전후 비교를 확인해 새 타이틀·출정 삽화 14장을 최종 채택했다. 이전 물 반사의 금빛과 금색 UI가 겹쳐 지나치게 번쩍여 보였고, 반사광을 낮춘 새 버전이 더 좋다고 판단했다. 제품 PNG 14장의 해시를 채택본과 다시 대조했다. [채택본 비교 보고서](../reports/INT-086-ui-scenery-style.html)

### 구형 타이틀 리소스 정리

구형 타이틀 배경 1장과 공용 황동 프레임으로 교체된 이전 타이틀 카드 상태 10장을 Unity Assets에서 제거했다. 구형 배경의 Hub05 카탈로그 항목도 삭제했다. Unity 제품의 경로·ID·GUID 참조를 검색했고 채택본 PNG 14장과 메타 해시, 최신 프레임의 10개 상태 파일을 확인했다. 이전 파일과 메타는 Unity 가져오기 대상이 아닌 Huntbound/Temp/restore/ui-scenery-legacy에 보관했다. 비교에 쓰인 이전 캡처와 작업 원본은 검증 기록에 둔다.

정리 후 격리 Unity Play 검사 52개가 통과했다. 타이틀과 메인 스토리 미선택·1-2 선택, 반송품 회수·반송국 진압 상세의 진입과 복귀를 확인했다. [정리 후 Play 검증](../../evidence/INT-086/code/ui-scenery-style/cleanup/result.json)

## 강화 재료 비율과 보유 장비 스크롤

- 사용자 참고 화면의 수량 표기 순서를 적용했다. 작업대에서 정비 부품 아이콘 아래에 실제 원장 보유량과 레시피 필요량을 '4 / 3'처럼 한 줄로 놓았다. 확인 창에도 순서를 맞췄다. 부족 시 보유량에 부족 색을 적용하며 강화 비용 및 승인 로직은 기존 값을 사용한다. [변경 전](../../evidence/INT-086/code/upgrade-inventory-final/runtime/1920x1080/02-upgrade-ready.png)
- `02-Upgrade.uxml`의 보유 장비 슬롯 24개를 네 열의 세로 ScrollView 안으로 옮겼다. 슬롯과 스크롤 레일이 판의 안쪽에 들어오도록 좌표를 잡았으며 보유 항목이 늘면 같은 그리드에 행을 붙인다. 실제 장비 선택으로 화면이 다시 그려져도 스크롤 위치를 복원한다.
- 초기 검수에서 옛 그리드의 절대 위치 스타일이 새 그리드에 겹쳤다. 새 그리드에 전용 클래스를 적용했다. 최신 UXML에서 이미 빠진 획득처 버튼 호출은 제거했고, 상태 안내 요소는 장착 필요·재료 부족·레시피 없음·최대와 오류를 표시할 때만 표시한다.
- 격리 Unity 6000.4.7f1 Edit와 Play가 통과했다. Play 239개 검사에서 네 열과 스크롤 경계, 아래쪽에서 장비 선택 후 스크롤 위치, 세 해상도에서 실제 '4 / 3' 표시, 확인 취소 무차감과 한 번의 실제 강화 후 재료 1개를 확인했다. 스크롤 이동은 UI Toolkit 스크롤 오프셋으로 재현하고 선택·강화는 포인터 이벤트로 실행했다. 실제 기기 터치는 미검증이다. [작업대](../../evidence/INT-086/code/upgrade-cost-scroll-verified/runtime/1920x1080/02-upgrade-ready.png) · [목록 스크롤](../../evidence/INT-086/code/upgrade-cost-scroll-verified/runtime/1920x1080/02-upgrade-scrolled.png) · [Play 결과](../../evidence/INT-086/code/upgrade-cost-scroll-verified/runtime/result.json)

## 인벤토리 뒤로 버튼 글자와 아이콘 정렬

장비 탭의 1920 Play에서 화살표가 38px, '뒤로'가 31px로 렌더링됐고 글자의 상·하 여백은 25px와 21px였다. 장비·재료 UXML에 같은 USS를 사용해 화살표와 글자 높이를 38px로 맞추고 한글 글꼴 여백을 보정했다. 최종 Play 픽셀 측정에서 두 요소 모두 위 20px, 아래 19px로 정렬됐다. 버튼이 77px 높이이므로 잉크 높이 38px를 중앙에 놓으면 짝수·홀수 차이로 1px이 생긴다. 격리 Unity의 1920×1080, 1280×720, 1600×720 검수에서 정렬과 두 탭의 뒤로 입력을 확인했다. [픽셀 측정](../../evidence/INT-086/code/inventory-back-alignment-final/ink-measurements.json) · [Play 검증](../../evidence/INT-086/code/inventory-back-alignment-final/runtime/result.json)

## 06 메인 스토리 선택과 배치 후속 수정

타이틀에서 메인 스토리에 들어가면 미선택 상태의 간편 출정이 시작 버튼을 표시했다. 최신 사용자 요청에 맞춰 간편 출정을 제거했다. 스테이지 선택은 의뢰서와 해당 스테이지의 시작 버튼을 표시한다. 잠긴 스테이지는 잠금 이유와 비활성 시작 버튼을 표시한다. 의뢰서를 닫으면 같은 가로 경로 화면으로 돌아가고 시작 버튼은 사라진다. 저장 및 정산의 기존 오류·결과 확인 경로는 유지했다. [이전 Play](../../evidence/INT-086/code/release/runtime/1920x1080/06-story-unselected.png) · [버튼 화면 연결](../../Huntbound/Assets/Scripts/Delivery/ChapterDispatchUI/ChapterDispatchScreen.cs)

메인 스토리의 선택 안내, 보유 재료 버튼과 장 완료 명패를 숨겼다. 상단 제목과 양옆 장식을 16px 내렸다. 가로등 오른쪽으로 ‘제1장 배달 여정’을 옮기고 스테이지 카드는 264×269에서 280×286으로 키웠다. 선택 여부에 관계없이 같은 가로 스크롤 영역을 쓰며, 우측 의뢰서는 그 위에 표시한다. [배치 USS](../../Huntbound/Assets/Resources/Delivery/ChapterDispatchUI/Dispatch06.uss) · [선택 UXML](../../Huntbound/Assets/Resources/Delivery/UiBuilderLayouts/06-MainStory.uxml) · [미선택 UXML](../../Huntbound/Assets/Resources/Delivery/UiBuilderLayouts/06-MainStory-Unselected.uxml)

## 인벤토리 명패, 장착·강화 버튼과 재료 수량

- 보유 장비 명패 안에서 글자 상하 여백을 30/19px에서 24/25px로 맞췄다. 장갑과 장신구는 두 열의 좌우 위치를 기준으로 같은 높이에서 24px 내렸다. [명패 픽셀 측정](../../evidence/INT-086/code/inventory-action-polish-final/heading-ink.json)
- 장착·장착 해제 버튼은 기본 황동 버튼으로 연결했다. 장착과 강화는 포인터를 누른 동안 공용 눌림 이미지를 표시한다. 재료 보유 수량의 논리 오른쪽 여백은 8px에서 14px로 늘렸고 아래 여백은 8px이다.
- 격리 Unity Edit 14개와 Play 62개 검사를 통과했다. 세 해상도에서 명패와 슬롯 경계, 배율을 적용한 재료 수량 위치를 확인했다. 포인터 누름에서 두 버튼의 이미지 전환, 놓은 후 장착과 작업대 진입을 확인했다. [장착 누름](../../evidence/INT-086/code/inventory-action-polish-final/runtime/1920x1080/01-equip-pressed.png) · [강화 누름](../../evidence/INT-086/code/inventory-action-polish-final/runtime/1920x1080/01-upgrade-pressed.png) · [Play 결과](../../evidence/INT-086/code/inventory-action-polish-final/runtime/result.json)

격리 Unity 6000.4.7f1에서 Edit 검사 6개, Play 검사 73개가 통과했다. 새 검수 프로필과 1920×1080, 1280×720, 1600×720에서 미선택·선택 배치를 대조했다. 실제 포인터로 1-1 선택·의뢰서 닫기·잠긴 1-2 선택·1-1 게임 시작을 실행했다. 선택과 닫기 시 저장 원장이 그대로였고 명시적 시작에서 첫 배달에 진입했다. 별도 기기와 APK 검증은 수행하지 않았다. [미선택](../../evidence/INT-086/code/story-selection-final/runtime/1920x1080/06-story-unselected.png) · [선택](../../evidence/INT-086/code/story-selection-final/runtime/1920x1080/06-story-selected.png) · [Play 검사 결과](../../evidence/INT-086/code/story-selection-final/runtime/result.json)

## 인벤토리 안내와 세 출정 화면 하단 정리

기존 인벤토리 하단 안내는 조작이 없는 상태에도 공용 기본 문구로 표시됐다. 기본 문구를 텍스트 데이터에서 삭제하고 일반 인벤토리의 확인 문구도 숨겼다. 저장 충돌이 발생하면 기존 오류 문구를 표시한다. 재료 탭 제목을 장비 탭과 같은 좌표·크기의 ‘인벤토리 · 재료’로 맞췄고, 서랍 제목은 ‘보유 재료’로 바꿨다. 장갑·장신구 슬롯은 각 부모 판 안에서 57px 내렸다. 장착 체크 4개의 오른쪽·아래 기준 여백을 10px에서 20px로 조정했다. [장비 UXML](../../Huntbound/Assets/Resources/Delivery/UiBuilderLayouts/01-Inventory.uxml) · [재료 UXML](../../Huntbound/Assets/Resources/Delivery/UiBuilderLayouts/03-Materials.uxml)

메인 스토리·반송품 회수·반송국 진압의 공용 하단 안내에서 일반 출정 가능·완료 상태를 제거했다. 진행 중과 조회 실패처럼 조치에 필요한 메시지는 상단에 표시한다. 반송품 회수와 반송국 진압의 ‘필요 메인 보기’ 버튼을 빌드하지 않도록 변경했다. 기존 본문 잠금 사유와 정산 동작은 유지한다. 공용 돌아가기 아이콘과 문구는 버튼 내부의 한 행에서 세로 중앙에 정렬했다. [이전 메인 스토리](../../evidence/INT-086/code/story-selection-final/runtime/1920x1080/06-story-selected.png) · [출정 화면 연결](../../Huntbound/Assets/Scripts/Delivery/ChapterDispatchUI/ChapterDispatchScreen.cs) · [돌아가기 배치](../../Huntbound/Assets/Resources/Delivery/ChapterDispatchUI/Dispatch06.uss)

격리 Unity의 Edit 20개, Play 97개 검사가 통과했다. 장비와 재료의 제목 위치·크기, 실제 장착된 장갑·장신구의 체크와 슬롯 경계를 확인했다. 체크 여백은 USS의 해석된 값 대신 화면에 렌더된 버튼과 이미지 경계의 좌표 차로 판정했다. 세 출정 화면을 1920×1080, 1280×720, 1600×720에서 열어 하단 공지 제거와 화살표·문구 중앙 정렬을 확인했고, 돌아가기를 눌러 거점으로 복귀했다. 잠금 안내가 있는 두 전용 화면의 이동 버튼 부재도 확인했다. 저장 오류 발생 상황과 실기기 입력은 이번 검수에서 실행하지 않았다. [장비](../../evidence/INT-086/code/inventory-dispatch-cleanup-verified/runtime/1920x1080/01-inventory-clean.png) · [재료](../../evidence/INT-086/code/inventory-dispatch-cleanup-verified/runtime/1920x1080/03-materials-clean.png) · [메인](../../evidence/INT-086/code/inventory-dispatch-cleanup-verified/runtime/1920x1080/06-chapterDispatchOpen.png) · [반송품 회수](../../evidence/INT-086/code/inventory-dispatch-cleanup-verified/runtime/1920x1080/06-playerRecoveryOpen.png) · [반송국 진압](../../evidence/INT-086/code/inventory-dispatch-cleanup-verified/runtime/1920x1080/06-playerSealOpen.png) · [Play 결과](../../evidence/INT-086/code/inventory-dispatch-cleanup-verified/runtime/result.json)

## 메인 의뢰서 보상과 강화 재료 판

- 납품 PNG 3장의 SHA-256과 치수를 확인하고 제품 경로에 새 GUID를 등록했다. 최초·반복 보상에 서로 다른 9-slice 판과 UI Toolkit 제목·수령 배지·구분선을 적용했다. 1-2 완료 기록과 실제 반복 보상 정비 부품 ×3, 소인 합금 ×2가 1920×1080에서 함께 보인다. 1-1은 실제 최초 지급 품목과 수령 상태를 표시하며 잠긴 스테이지의 시작 제한을 유지한다. [제품 PNG·GUID·9-slice](../../evidence/INT-086/code/story-upgrade-panels/assets.json)
- 강화 재료 판은 효과 표 왼쪽의 360×294 영역에 놓았다. 재료 아이콘 밑에 보유/필요를 표시하며 기존 원장에서 읽은 4 / 3 및 확인 취소 무차감을 검증했다. 부족 상태는 테스트용 사본에서 화면 잔액만 1로 주입해 붉은 수량, 사유 표시, 버튼 비활성, 원장 무변경을 확인했다. 현행 첫 배달 원장으로 자연스럽게 재현한 부족 상태는 아니다.
- 격리 Unity 6000.4.7f1 Edit 6개 및 Play 59개 검사에 통과했다. 기존 사본 전용 구형 스크립트는 제품에 영향 없이 증거 폴더로 옮겼다. 새 UI에서 최종 강화 승인 거래와 실제 기기는 이번 검수에 포함하지 않았다. [Unity Play 전후 비교](../reports/INT-086-story-upgrade-panels.html) · [Play 결과](../../evidence/INT-086/code/story-upgrade-panels-final/runtime/result.json)

### 하단 상태 오브젝트 제거

이전 변경에서 숨겨 둔 인벤토리와 출정용 하단 라벨을 실제 UXML에서 삭제했다. 출정 화면에서는 읽기·시작 확인 오류나 처리 중에만 별도의 안내를 생성하고 상태가 정상으로 돌아오면 계층에서 제거한다. 인벤토리 저장 충돌의 안내는 장비 상세 판 안에서만 생성한다. Edit 24개와 Play 99개가 통과했다. 장비와 세 출정 화면의 계층에서 기존 라벨이 없으며, 시작 확인 오류가 발생할 때만 새 안내가 생성됐다가 정상 재조회 시 제거되는 것을 확인했다. 장비 저장 충돌은 실행하지 않았다. [Edit 확인](../../evidence/INT-086/code/footer-object-removal/edit/result.json) · [Play 확인](../../evidence/INT-086/code/footer-object-removal/runtime/result.json)

### 제목과 장식 여백

06의 '우편 임무 의뢰서'는 황동 클립 오른쪽에 배치하고 소인을 60px 더 오른쪽으로 옮겼다. 02의 '강화 효과' 제목은 왼쪽 위 리벳 기준으로 종이 안쪽에 더 들여 배치했다. 격리 1920×1080 Play에서 의뢰서 레이블과 양쪽 장식 사이 여백이 각각 8px 이상임을 확인했다. 효과 제목과 리벳 영역도 분리됐다. 최신 캡처를 비교 보고서에 연결했다. [비교 보고서](../reports/INT-086-story-upgrade-panels.html) · [재검증](../../evidence/INT-086/code/story-upgrade-title-clearance/runtime/result.json)

## 메인 스토리 의뢰서 여백과 잠김 표시

메인 의뢰서의 좌우 안쪽 여백을 각각 6px 늘리고 '우편 임무 의뢰서'와 본문을 6px 내렸다. 의뢰서 제목은 실제 임무 이름만 사용하며 스테이지 번호는 카드에 표시한다. 잠긴 의뢰서에는 종이 배경과 대비되는 자물쇠와 '잠김'을 배치하고 기존 잠금 배경판과 '필요 메인 보기' 버튼을 제거했다. 출정은 기존 규칙으로 제한한다. 메인 스토리의 공용 돌아가기 버튼은 y966에서 y964로 올렸다.

격리 1920×1080 Unity Play 42개 검사를 통과했다. 1-1과 1-2 의뢰서의 제목, 1-2 보상 두 판의 화면 내 표시, 1-3 잠김 상태와 출정 비활성, 선택·미선택의 돌아가기 위치와 실제 복귀를 확인했다. [1-2](../../evidence/INT-086/code/story-mission-spacing-final/runtime/1920x1080/06-story-rewards-1-2.png) · [1-3 잠김](../../evidence/INT-086/code/story-mission-spacing-final/runtime/1920x1080/06-story-rewards-locked.png) · [Play 결과](../../evidence/INT-086/code/story-mission-spacing-final/runtime/result.json)

## 장착·해제 시 인벤토리 그대로 갱신

- 장착·해제 요청은 저장 전에 기존 요청 ID를 보관한다. 동기 저장에 성공하면 대기 화면에 들어가지 않고 열려 있는 UXML에서 장착 슬롯, 장착·해제 버튼, 장착 중 배지와 비교 수치를 갱신한다. 강화 버튼과 나머지 화면 요소는 기존 인스턴스를 사용한다. 저장 결과를 확인할 수 없으면 이전과 같이 요청을 보존하고 복구 화면을 표시한다.
- 이전 깜빡임은 저장 시작 때 대기 화면으로 전환한 뒤 인벤토리 UXML을 다시 만들면서 생겼다. 장착 버튼의 요소 ID가 바뀌어 이전 포커스가 사라지면 강화 버튼으로 포커스가 이동했다. 두 가지 모두 실제 인벤토리의 기존 요소를 유지하고 장착 버튼의 표시와 ID만 갱신하도록 수정했다.
- 메인 스토리 돌아가기 버튼 내부의 글자만 3px 올렸다. 버튼 경계의 y964 위치와 클릭 영역은 그대로다.
- 격리 1920×1080 Unity Play 검사 70개가 통과했다. 기본 저장 형식과 별도 장비 저장 형식에서 장착·해제 사이 화면과 강화 버튼이 교체되지 않고 강화 버튼 이미지와 포커스가 유지됨을 확인했다. 저장 오류를 한 번 주입한 검수에서는 복구 화면이 열리고 같은 요청을 재시도해 장착 해제가 완료됐다. [Play 검증](../../evidence/INT-086/code/inventory-live-equip-final/runtime/result.json) · [돌아가기 캡처](../../evidence/INT-086/code/inventory-live-equip-final/runtime/1920x1080/06-return-label.png)

## 우편 임무 의뢰서 잠김 표시와 버튼 제거

메인 스토리와 반송품 회수·반송국 진압에 공통으로 의뢰서 이미지의 자식 라벨을 생성해 ‘잠김’을 가운데에 배치했다. 기존 별도 잠김 행·명패를 제거하고 잠금 요건은 이미지 아래 본문에 텍스트로 표시한다. 반복되던 요건 문장의 ‘잠김 · ’ 접두어도 제거했다. 잠김은 기존 오퍼를 기준으로 판단한다.

공용 06 선택·미선택 UXML의 보유 재료 토글, 재료 목록과 별도 닫기 버튼을 제거했고, C#의 해당 입력 연결과 열림 상태도 제거했다. 우편 의뢰서 진입 후 돌아가기는 기존 거점 복귀로 이어진다. [선택 UXML](../../Huntbound/Assets/Resources/Delivery/UiBuilderLayouts/06-MainStory.uxml) · [미선택 UXML](../../Huntbound/Assets/Resources/Delivery/UiBuilderLayouts/06-MainStory-Unselected.uxml) · [출정 연결](../../Huntbound/Assets/Scripts/Delivery/ChapterDispatchUI/ChapterDispatchScreen.cs)

최종 격리 Unity Edit 8개와 Play 113개 검사 통과. 1920×1080, 1280×720, 1600×720에서 세 잠금 의뢰서의 이미지와 글자 중심이 일치하고 잠금 버튼이 비활성임을 확인했다. 선택 전 메인과 잠금이 해제된 1-1, 세 화면의 거점 복귀도 확인했다. [메인 스토리](../../evidence/INT-086/code/mission-lock-cleanup-final/runtime/1920x1080/06-chapterDispatchOpen.png) · [반송품 회수](../../evidence/INT-086/code/mission-lock-cleanup-final/runtime/1920x1080/06-playerRecoveryOpen.png) · [반송국 진압](../../evidence/INT-086/code/mission-lock-cleanup-final/runtime/1920x1080/06-playerSealOpen.png) · [검증 결과](../../evidence/INT-086/code/mission-lock-cleanup-final/runtime/result.json)

## 메인 스토리 의뢰서 닫기 황동 X

- 승인 A의 기본·누름 50×50 PNG의 SHA-256, 픽셀별 알파 일치와 투명 모서리를 확인하고 제품에 새 GUID로 등록했다. 메인 스토리 선택 의뢰서의 황동 X는 x1792, y229의 50×50에 9-slice 없이 표시한다. 입력 영역은 x1776, y215의 82×78이다. 버튼의 '닫기' 이름과 툴팁은 유지했다. [제품 자산과 GUID](../../evidence/INT-086/code/story-close-brass/assets.json)
- 앞선 UI 정리에서 없앴던 의뢰서 닫기 동작만 다시 연결했다. 정상 클릭하면 선택만 해제하고 메인 스테이지 카드로 포커스를 돌린다. 포인터를 누른 상태에서 바깥으로 이동하거나 입력을 취소하면 기본 PNG로 돌아온다.
- 1920×1080 격리 Unity Play 검사 30개에 통과했다. 1-2 기본과 누름의 실제 PNG, 바깥에서 놓기와 취소, 정상 클릭, 선택 해제 후 버튼 숨김과 저장 원장 무변경을 확인했다. 반송품 회수와 반송국 진압 상세에서는 표시되지 않는다. 실제 기기 터치는 미검증이다. [기본·누름 비교](../reports/INT-086-story-close-brass.html) · [Play 검증](../../evidence/INT-086/code/story-close-brass/runtime/result.json)

## 2026-11-24 타이틀 잠금 표시와 반송품 회수 경로 입력

- 사용자가 타이틀의 밑줄과 곡물 모양 장식 제거, 큰 자물쇠, 반송품 회수 경로의 선택·누름 표시 및 확정 즉시 이동을 요청했다. [이전 타이틀 잠금 화면](../../evidence/INT-086/code/title-gold-card/runtime/1920x1080/05-title-gold-locked.png) · [이전 경로 선택 화면](../../evidence/INT-086/code/final-visual/runtime/1920x1080/10-route-selected-preview.png)
- Codex가 05 UXML의 카드별 월계수와 밑줄 요소 및 대응 USS를 제거하고, 반송품 회수·반송국 진압의 잠금 아이콘을 카드 높이의 가운데에 48×60으로 배치했다. 실제 진입 조건과 해금 화살표 연결은 유지했다. [05 UXML](../../Huntbound/Assets/Resources/Delivery/UiBuilderLayouts/05-Hub.uxml) · [타이틀 USS](../../Huntbound/Assets/Resources/Delivery/PlayerTitle/PlayerTitle.uss)
- 10 경로 버튼의 인라인 배경 선언과 런타임의 공용 배경 바인딩이 상태별 USS를 가렸고, 카드 변경 때 선택 화면을 다시 구성했다. 기존 상태별 PNG를 10의 USS에 연결하고 선택 시 마운트된 두 카드의 클래스만 바꾼다. ‘선택 확정’의 버튼 입력은 유효한 경로를 저장한 후 기존 방 이동 경로를 새 토큰으로 이어서 호출한다. 첫 방은 안전 경로의 보급, 위험 경로의 전투로 각각 진행한다. [10 UXML](../../Huntbound/Assets/Resources/Delivery/UiBuilderLayouts/10-RouteChoice.uxml) · [상태 USS](../../Huntbound/Assets/Resources/Delivery/RecoveryExpedition/Product/RunChoice10.uss) · [입력 연결](../../Huntbound/Assets/Scripts/Delivery/RecoveryExpedition/Product/DeliveryViewRecoverySelection10.cs) · [방 이동](../../Huntbound/Assets/Scripts/Delivery/RecoveryExpedition/Product/DeliveryViewRecoveryProduct.cs)

- 현재 작업본은 Git 기준점 587bd3e의 미커밋 UI 변경을 포함한다. Unity의 C# 컴파일러와 프로젝트 응답 파일로 제품 코드 및 검수 코드를 별도 컴파일했다. UXML 두 개와 버튼 상태 PNG 11개 참조를 확인했다. 제품 경로 데이터로 실행한 상태 검사에서 안전 경로는 보급실, 위험 경로는 전투 상태에 도달했고 잘못된 경로와 이전 토큰의 재입력이 거절됐다. [정적 검증](../../evidence/INT-086/code/title-recovery-route/static-validation.log) · [제품 C# 컴파일](../../evidence/INT-086/code/title-recovery-route/csharp-compile.log) · [경로 상태 검사](../../evidence/INT-086/code/title-recovery-route/route-model.log)
- 6000.4.7f1 격리 사본 두 곳의 시작이 스크립트 컴파일 단계에서 멈췄다. 수정본의 Play 화면 캡처, 실제 포인터 누름과 해상도별 배치는 미검증이다. [첫 사본 로그](../../evidence/INT-086/code/title-recovery-route/Int086InventoryEdit.log) · [재시도 로그](../../evidence/INT-086/code/title-recovery-route/Int086InventoryPlay-082.log)

## 반송품 회수 미니맵·HP·보급·정산 후속 수정

- 미니맵에서 지역 이름을 뺐다. 현재 위치와 방문 여부는 네모 색으로 표시하고, 경로가 확정된 뒤 실제 선택 경로에 없는 칸에만 X를 붙인다. 08 HUD 좌표계에 포함해 해상도 변경 시 함께 맞춘다. [전투 화면 바인딩](../../Huntbound/Assets/Scripts/Delivery/RecoveryExpedition/Product/DeliveryViewRecoveryProduct.cs) · [미니맵 스타일](../../Huntbound/Assets/Resources/Delivery/RecoveryExpedition/Product/RecoveryProductPanel.uss)
- 반송품 회수의 HP 채움은 빨간색으로 바꾸고 수치와 바를 12px 내렸다. 초상 원 안쪽에 불투명한 배경을 추가했다. [HUD UXML](../../Huntbound/Assets/Resources/Delivery/UiBuilderLayouts/08-CombatHUD.uxml) · [HUD 스타일](../../Huntbound/Assets/Resources/Delivery/CombatHud08.uss)
- 보급 전후 값에서 실제 차이를 구해 카드 하단에 회복량을 표시한다. 지급 완료 시 같은 출정 ID의 확정 영수증에서 보상 행을 읽어 스토리와 공용인 04 정산 화면을 채운다. 반송품 회수용 배경과 출정 목록 복귀 버튼을 사용한다. [보급 카드](../../Huntbound/Assets/Scripts/Delivery/RecoveryExpedition/Product/DeliveryViewRecoverySelection10.cs) · [정산 공용 화면](../../Huntbound/Assets/Scripts/Delivery/GrowthUI/DeliveryReceipt04.cs)

Unity Edit Mode에서 08과 공용 04 UXML 로드를 확인했다. 최종 C# 변경은 Unity가 생성한 응답 파일과 같은 Roslyn 컴파일러로 다시 검사했고 오류 없이 통과했다. 최종 UXML과 USS의 HP 배경, 보급 수량 양식, 공용 보상 목록을 정적으로 확인했다. 격리 Play는 IL 후처리 프로세스와 연결되지 않아 전투·안전 경로·보상 확정과 화면 캡처를 확인하지 못했다. 기존 사본 두 개와 별도 임시 폴더를 가진 새 사본에서 재시도했다. [Edit 결과](../../evidence/INT-086/code/recovery-ui/edit/result.json) · [최종 C# 컴파일](../../evidence/INT-086/code/recovery-ui-compile/compile.log) · [Play 실행 로그](../../evidence/INT-086/code/recovery-ui-clean/Int086InventoryPlay.log)

### HP와 초상 변경을 전체 전투 HUD에 적용

앞선 구현은 반송품 회수에만 HP 배색·좌표와 초상 배경을 선택적으로 적용했다. 사용자 범위 정정에 따라 공용 08 USS에 빨간 HP, 12px 아래로 조정한 수치·바, 불투명한 초상 원 배경을 적용하고, 다른 전투의 HP 채움에 기존 이미지를 다시 연결하던 코드를 제거했다. 첫 배달, 후속 메인 스토리, 재배달, 반송품 회수, 반송국 진압과 중앙 전투가 공용 DeliveryView 구축 경로에서 08 HUD를 읽는다. [공용 USS](../../Huntbound/Assets/Resources/Delivery/CombatHud08.uss) · [전투 HUD 구축](../../Huntbound/Assets/Scripts/Delivery/DeliveryViewCombatHud08.cs)

Unity Roslyn 컴파일러로 제품 변경 C#을 확인했고 공용 USS·UXML의 HP 위치·색·초상 배경 정적 검사를 통과했다. 격리 Unity 배치는 스크립트 컴파일 초기 단계에서 로그 갱신이 중단되어 120초 제한에 도달했다. 메인 스토리 전투 Play 검수는 실행되지 않았다. [컴파일](../../evidence/INT-086/code/shared-hud-vitals-compile/compile.log) · [공용 스타일 검사](../../evidence/INT-086/code/shared-hud-vitals-compile/layout-checks.json) · [격리 Unity 로그](../../evidence/INT-086/code/shared-hud-vitals/Int086InventoryEdit.log)

## 2026-11-24 1-2 재배달 정산 황동 보드

- 사용자가 확인한 04 정산 목업을 재배달 완료 화면에 적용했다. Codex가 납품 PNG 8장의 SHA-256과 원본 크기를 검증해 각각 고유 Unity GUID로 등록했다. 황동 외곽판·스테이지 판·번호 배지·종이·보상 카드·지도 버튼 3상태를 새 UXML과 USS로 연결했다. 새 종이와 보상 카드의 원본 비율을 유지했다. [승인 목업](../../AssetSources/Art/INT-086/pause-settlement-mockups/04-Stage-Settlement-Brass-Board.png) · [등록 근거](../../evidence/INT-086/code/stage-settlement-brass/asset-registration.json) · [납품 배치 대조](../../evidence/INT-086/code/stage-settlement-brass/layout-checks.json)
- 출정 지도와 동일한 스테이지 표시 데이터에서 번호와 제목을 가져오고, 완료한 재배달의 마지막 방 데이터에서 최종 구역을 표시한다. 지급이 완료된 현재 출정 영수증의 품목과 수량을 연결했다. 지도 버튼은 기존 Close 콜백을 사용한다. 최초 배달, 일반 본편과 반송품 회수 정산의 호출은 공용 기존 레이아웃을 사용한다. [제품 UXML](../../Huntbound/Assets/Resources/Delivery/UiBuilderLayouts/04-StageSettlement.uxml) · [제품 USS](../../Huntbound/Assets/Resources/Delivery/GrowthUI/StageSettlement04.uss) · [런타임 바인딩](../../Huntbound/Assets/Scripts/Delivery/DeliveryViewChapterStage.cs)
- Unity 6000.4.7f1 격리 Edit 검사 3개와 최종 Play 검사 125개가 통과했다. 전후 모두 동일한 진입 자격을 가진 검수 프로필로 출정 버튼을 눌러 1-2 재배달의 세 방을 실제 전투 명령으로 제압하고, 방 사이를 도보로 이동한 뒤 정산 버튼을 눌렀다. 지급 완료, 최종 구역 ‘구호품 인계 지점’, 확정 영수증의 정비 부품 ×3과 소인 합금 ×2를 확인했다. 제목과 지도 버튼 화살표의 텍스트 영역 높이를 조정한 뒤 1920×1080, 1280×720, 1600×720과 1920×1080 복귀에서 글자와 카드 경계를 확인했다. 지도 버튼의 포커스와 누름 이미지, 바깥에서 놓았을 때 취소, 클릭 후 1-2 출정 지도 복귀 및 중복 지급 없음도 실행했다. 최초 배달·다른 정산 경로 및 실기기 입력은 재실행하지 않았다. [변경 전 Play](../../evidence/INT-086/code/stage-settlement-brass/before/runtime/1920x1080/04-stage-1-2-repeat-settlement.png) · [최종 Play](../../evidence/INT-086/code/stage-settlement-brass/runtime/1920x1080/04-stage-1-2-repeat-settlement.png) · [버튼 누름](../../evidence/INT-086/code/stage-settlement-brass/runtime/1920x1080/04-stage-1-2-map-pressed.png) · [지도 복귀](../../evidence/INT-086/code/stage-settlement-brass/runtime/1920x1080/04-stage-1-2-return-map.png) · [Edit 캡처](../../evidence/INT-086/code/stage-settlement-brass/edit/04-StageSettlement.png) · [Play 검증 결과](../../evidence/INT-086/code/stage-settlement-brass/runtime/result.json)
