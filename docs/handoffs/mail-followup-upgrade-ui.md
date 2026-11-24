# 무기·방어구 +5 강화 UI 연결 인계

## 결과와 범위

- 2026-11-24 KST, 강화 UI 코딩 하위 담당 Codex(모델 세부명 미확인). 사용자 요청은 승인한 무기6종·방어구8종·+5 설계를 실제 게임에 적용하면서 기존 장비/저장을 유지하는 것이다. 상위 담당 `/root`가 backend·보상·실행 검증을 통합하며 이 담당은 기존 UI Toolkit 화면과 승인 조정자를 연결했다.
- 기준은 `develop / 587bd3e` 위 공유 변경이다. 소스 수정 전 `evidence/mail-followup-upgrade/before/`와 `before-ui-sha256.json`에 담당 원본을 보존했다. 추가 복구 사본은 `Huntbound/Temp/restore/upgrade-ui-20261124/`다. 사용자 저장·공유 Unity·씬/설정·GAME/TASKS·다른 인계·APK·자동화는 수정/실행하지 않았다.
- 요청 상태는 **통합 대기**다. 담당 UI의 모델·실제 Play 검수와 캡처 확인 결과는 아래와 같다. 전체 성장/보상 인수 판정은 상위 담당 범위다.

## 변경 파일

| 파일 | 연결 내용 |
| --- | --- |
| `Huntbound/Assets/Scripts/Delivery/GrowthUI/DeliveryGrowthUIState.cs` | 슬롯별 단계·recipe·비용·장착/최대/부족, 신규 강화 승인과 영수증, 기존 W0 승인 및 구 pending 복구 |
| `Huntbound/Assets/Scripts/Delivery/GrowthUI/DeliveryGrowthWorkbench.cs` | 기존 02/12 화면에 두 재료·획득처·성공100%·부위별 전후 능력치·최대+5·결과 연결 |
| `Huntbound/Assets/Scripts/Delivery/GrowthUI/DeliveryGrowthEquipmentSlots.cs` | 같은 슬롯 단계 비교와 총합, 24개 초과 장비 페이지 이동 |
| `Huntbound/Assets/Scripts/Delivery/GrowthUI/DeliveryGrowthComparison.cs` | 지급 장비/소켓에서 선택한 장비의 실제 목록 페이지 유지 |
| `Huntbound/Assets/Scripts/Delivery/GrowthUI/DeliveryGrowthScreen.cs` | legacy/new 강화 영수증 공통 성공 안내 |
| `Huntbound/Assets/Scripts/Delivery/GrowthUI/DeliveryGrowthMaterials03.cs` | 합금/원단의 실제 강화 사용처 문구 |
| `Huntbound/Assets/Scripts/Delivery/DeliveryBakeryGrowthOverlay.cs` | 현재 순잔액 wallet snapshot/provider를 UI에 명시 주입 |
| `Huntbound/Assets/Resources/Delivery/GrowthUI/GrowthText.json` | 부위·재료·100%·잔량·최대·오류·페이지 문구 |
| `evidence/mail-followup-upgrade/UpgradeUiChecks.cs` | 메모리 UI 조정자·기존 UXML 요소 검사 하네스 |
| `evidence/mail-followup-upgrade/UpgradeUiPlay.cs` | 전용 빈 씬의 실제 Play panel·pointer·캡처 하네스 |

기존 UXML·원화·메타·장비 시험 카탈로그는 변경하지 않았다. 신규 종류의 외형을 생성했다는 뜻이 아니며 기존 종류 아이콘을 그대로 사용한다.

## 연결 계약과 유지 규칙

- `MaterialWalletQuery`는 한 번 읽은 공용 순잔액 snapshot, `MaterialWalletProvider`는 같은 프로필의 `DeliveryMaterialWallet`을 공급한다. 제품 overlay에서 주입한다. 격리 테스트 호출자도 명시 주입해야 새 다중 재료 강화를 실행할 수 있다.
- 최초 원본 무기의 손0→1만 W0로 분기한다. 기존 부품4→1·기본피해12→15를 유지하며 `PrepareHandMaintenance`가 만든 `legacyWalletApproval` 전체를 UI pending에 직렬화한다. 구 UI 저장에 이 필드가 없는 pending은 `MaintainHandLegacy`로 원래 request/recipe/revision을 그대로 복구한다.
- 새 +1~+5는 `equipmentMaintenanceApproval` 전체와 같은 requestId를 먼저 pending에 저장하고 `Equipment.Maintain`으로 실행한다. 새 영수증 ID는 `equipmentMaintenanceReceiptId`로 구 W0 ID와 구분한다. 준비 전 I/O 오류는 readError, 상태/자격 변경은 conflict이며 pending/차감0이다. 이미 제출한 결과 불명은 같은 승인만 조회한다.
- 무기/조끼/장갑은 각각 backend의 `MaintenanceLevel`, `CostFor`, `MaintenanceBonus`, `Stats`를 읽는다. 실제 제품의 `Stats`는 기존 손+3을 포함한 전체 정비 보너스이므로 UI가 다시 +3을 더하지 않는다. 생산 카탈로그가 없는 옛 직접 생성 테스트 context에서만 이전 비교 방식의 +3을 유지한다.
- 비교는 동일 부위 단계에서 장비 고유값을 교체하고, 강화는 동일 장비에서 backend의 현재/다음 단계 차를 적용한다. 조끼는 최대 HP 행, 장갑은 가드 행, 무기는 기본 HP 행에서 실제 변화가 보인다. +5는 비용0/최대 안내/확정 불가다.
- 취소·재료 탭·획득처 왕복·다른 장비 선택은 소비0이다. 다른 장비를 선택하면 직전 장비의 성공 카드 표시를 해제해 과거 영수증과 새 후보가 섞이지 않게 한다. 인벤토리 24칸을 넘는 기존/신규/중복 장비는 페이지로 모두 접근한다.

## 검증과 한계

- 실제 수행한 정적 검사: GrowthText 141개 key, 중복0, GrowthUI의 literal `T` 참조 누락0. 결과는 `evidence/mail-followup-upgrade/ui-text-static.json`이다.
- 상위 담당 첫 Native UI 실행은 96개 검사 뒤 응답 유실/재생성 검수에서 중단됐다. 신규 승인에 비어 있어야 할 legacy 승인 DTO가 Unity JsonUtility의 inline null 객체 정규화로 빈 객체가 되어 strict 검증에 걸렸다. 승인 종류를 각각 0/1 List 필드로 저장하고 singular 접근은 비직렬화 property로 바꿨다. null/복수/두 종류 동시 존재를 거절하며, 새 필드가 없는 구 pending은 두 빈 List로 기존 W0 복구를 사용한다. 이 문제는 사용자 원본 저장이 아닌 메모리 검수에서 발견했다. 수정 뒤 **UIState 119검사 통과**를 `ui-state-result.json`에서 확인했다. 실패 근거는 `ui-state-result-before-fix.json`/`ui-state-before-fix.log`다.
- 첫 실제 Play는 1280×720/1600×720에서 각각48검사를 통과했으나, 상위 담당 PNG 열람에서 긴 품목명+등급+희귀도를 넣은 하단 강화 버튼이 두 줄로 넘치고 결과 영수증의 두 줄 요약이 아이콘과 겹쳤다. 이 담당도 1280의 결과 PNG를 직접 열어 겹침을 확인했다. 실행 검사와 시각 수용을 구분해, 버튼을 `조끼 +5 강화` 같은 부위명으로 줄이고 신규 결과를 `+4 → +5 · 부품959 · 보강 원단85` 한 줄로 바꿨다. 하네스에는 실제 버튼 텍스트 한 줄 측정과 결과 슬롯 비중첩 검사를 추가했다. **수정 뒤 두 해상도 각각51검사 통과**와 exit0을 확인했다. 전후 근거는 `ui-play-before-visual-fix/`와 `ui-play/{1280,1600}/`다.
- `UpgradeUiChecks.Run`은 합성 재료 공급을 쓰는 메모리 저장으로 W0, 3부위+5, 양쪽 재료 차감, 최대, 중복 탭, 결과 재조회, 응답 유실 후 같은 승인 재생성, 준비 시 gate 변경/읽기 오류, 기존 장비8+원본+신규14 보존을 검사한다. 이것은 실제 재배달/B 수급 실행 검증과 다르다.
- `UpgradeUiPlay.Run`은 공유 씬을 열지 않고 전용 빈 씬에서 실제 UI Toolkit panel과 기존 UXML을 렌더한다. `UPGRADE_UI_WIDTH`를 1280/1600/1920 중 지정한다(높이720, 1920만1080). 조끼+4→확정 취소→재확정+5→최대, 두 재료/100%/효과/버튼 경계·중첩, 24개 초과 페이지를 합성 pointer로 확인하고 `ui-play/<width>/`에 PNG/노드JSON/result를 저장한다.
- Unity 프로세스 실행은 상위 담당이 수행했다. 이 담당은 전달 결과 파일과 수정 뒤 1280의 `01-plus4-ready.png`/`03-plus5-result.png`, 1600의 `02-plus5-confirmation.png`를 직접 열어 짧은 버튼·한 줄 결과·두 재료·100%·HP140→145와 겹침 해소를 확인했다. 빈 씬 UI 배경은 기존 작업대 이미지이며 본편 전투 배경의 검수가 아니다. 물리 터치·실기기·APK는 미실행이다.

## 판단·다음 우선순위

사용자는 종류와 단계 구현 및 저장 보존을 승인했다. AI는 기존 화면 구조를 유지하고 규칙층을 읽는 연결과 오류 경계를 작성했다. 개별 수치/외형의 새로운 사용자 판단은 추정하지 않았다. `using-unity`, `unity-cli`, `create-ui` 및 프로젝트 code/RPG/AI_VERIFICATION_GUIDE를 읽었다. create-ui는 6000.7+ 중심이지만 이 작업은 기존 6000.4 UI Toolkit의 targeted edit이며 새 PanelRenderer/패키지/API 이전은 하지 않았다.

다음 우선순위는 검증된 UI 소스와 backend·보상 검증 소스의 최종 일치를 상위 담당이 확인하고 통합 판정하는 것이다. 이 담당의 추가 제품 변경은 동결했다. 새 화면/새 슬롯/아트 확대는 하지 않는다.
