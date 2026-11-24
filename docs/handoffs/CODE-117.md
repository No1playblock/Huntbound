# CODE-117 테스트 장비 8종과 실제 장착

## 통합 검토 요청

사용자가 코딩 대화에서 무기·조끼·장갑·장신구 각 2개를 자신의 인벤토리에 넣고 실제 장착 기능까지 구현하라고 확정했다. 통합 카드 `docs/tasks/CODE-117.md`의 코딩 단독 범위에서 구현했다. AI(Codex, 모델명 미확인)가 코드·테스트·문서를 작성하고 실행했으며, UX는 실제 PNG를 독립 시각 검토했다. 사용자의 별도 전투 밸런스 선택으로 수치를 포장하지 않고 카탈로그의 테스트 수치임을 표시한다.

제품은 `D:/StealTheMove/Huntbound`, 검수는 단독 `evidence/CODE-113/Huntbound`, Unity6000.4.7f1이다. 기존 dirty·브랜치·원화·기존 meta·INT087 무기 명패의 Pretendard Medium24/외곽0/그림자·INT084 시작 처리를 유지했다. GAME/TASKS/다른 작업 카드는 수정하지 않았다.

## 사용자 실제 추가 결과

- 사용자 프로필 `862ebd4d-52e4-4e6f-b939-230880ed3634`에 테스트 장비 8개(각 부위2개)를 명시적으로 한 번 추가했다. 기존 회수봉1개와 함께 총9개다. 사용자 장비는 자동 장착하지 않았다.
- 새 저장: `C:\Users\JG_HAN\AppData\LocalLow\DefaultCompany\DEAD LETTER SHIFT\DeliveryEquipment\v1\862ebd4d-52e4-4e6f-b939-230880ed3634.json`. `code/grant-result.json`에 실제 읽기 검증/지급/같은 요청 재시도/원래 착용 상태 보존을 기록했다. 기존 비Equipment 저장 JSON5개의 경로/해시가 전후 동일하다.
- 원본 프로필 백업: `D:/StealTheMove/evidence/CODE-117/user-backup/20261123T033919-5e01c6d0b4304add9c9c3c8c08c66da3`. 현재 원본 첫 원장 부품 잔액1, 강화1, 손 미장착을 유지했다. 이 잔액은 첫 원장 값이며 공통 재료 가방 전체 잔액으로 오인하지 않는다.
- 게임을 다시 실행하거나 인벤토리를 다시 열어 새 코드를 로드한 뒤 선택 → 장착/장비 교체/장착 해제를 시험한다. Android APK나 원격 단말에 넣었다는 주장은 아니다.

## 구현

- 별도 CAS 이벤트 원장이 새 소유8개와 부위별 장착 override를 저장한다. 기존 첫 보상1개 계약을 풀거나 가짜 완료/영수증을 만들지 않는다. `SeedTestSet`은 명시 호출이고 `allowExplicitTestGrant` 데이터 경계에 따르며 같은 요청/다른 반복 호출 모두 중복 지급하지 않는다. 게임 진입만으로 자동 지급하지 않는다.
- 카탈로그 `EquipmentTestCatalog.json`: 무기는 기본 피해+2/+4, 조끼는 최대 체력+10/+20, 장갑은 가드 피해+2/+4, 장신구는 재발송 피해+2/+4. 정식 드롭 밸런스가 아닌 테스트 정의다. 종류 아이콘은 기존 자료를 재사용했다. 신규 외형 원화·외형 토글·추가 부위 강화는 범위 밖이다.
- 기존 인벤토리/비교 문서를 사용해 네 부위 슬롯, 가방 선택과 장착 체크, 실제 이름/부위, 4스탯 총합 비교를 연결했다. 선택만으로 저장하지 않고 명시 버튼으로만 장착한다. 첫 무기 강화 단계는 부위 단계로 유지되어 새 무기에도 적용한다.
- 추가 원장의 기존 회수봉 장착은 기존 강화의 권한과 일치해야 한다. `syncLegacyHand`/두 예상 리비전을 같은 UI 승인에 저장한 뒤 기존 장착 API → 새 장착 API를 동일 요청으로 실행한다. 새 8종 장착은 첫 원장에 쓰지 않는다. 저장 결과 불명 때 승인을 유지하고 같은 요청의 영수증을 재조회한다.
- 첫 배달/Main/재배달/B/C 새 출정에 immutable 장비 추가값을 한 번 캡처한다. 진행 중 장비 변경은 현재 전투 값을 바꾸지 않고 다음 출정부터 적용된다. 기존 기본 피해 보너스와 중복하지 않으며 명시적 빈손이면 손 강화가 남지 않는다. 타이밍·판정·콘텐츠 수치의 나머지는 동일성 검사했다.
- B 고정 StartInfo 재구성에서 재발송 증가분을 잃지 않도록 원본 초기 템플릿과 시작 스탯 차이를 source별 기본 피해에 복원한다. 기존 Hash를 속이거나 기존 출정/보상을 초기화하지 않았다. 새로운 완전한 중간 전투 저장 기능은 아니다.

## 실제 실행

- equipment_model: 64검사, exit0 — 중복 지급·CAS·소유/부위 검증·미리보기·읽기 실패.
- ui_save_boundary: 28검사, exit0 — 기존 회수봉 장착/강화와 두 원장의 응답 유실·같은 요청 복구.
- combat_model: 117검사, exit0 — 첫 배달/Main/재배달/B/C 실제 모델 입구·진행 중 고정/다음 출정 변경.
- play1920: 227검사, exit0 — 1920×1080 실제 UI 포인터: 4부위 장착/비교/교체/해제와 다음 전투.
- reload1920: 12검사, exit0 — 별도 Unity 프로세스에서 파일과 4부위 착용 복원.
- play1280: 227검사, exit0 — 1280×720 동일 실제 장착 동작.
- reload1280: 12검사, exit0 — 1280 검수 파일의 별도 Unity 프로세스 복원.
- user_grant: 11검사, exit0 — 실제 사용자 새 장비 원장만 지급, 원래 저장·착용 상태 보존.

원본: `verification-summary.json`, `code/play/{1920,1280}/result.json`과 `reload-result.json`, `ui-equipment-boundary-result.json`, `combat-model-result.json`, `../equipment-equip-test/backend-result.json`. HTML은 `evidence/CODE-117/index.html`, 최종 시각 검토는 `evidence/CODE-117/ux/final-review.md`다.

Play는 합성 UI Toolkit 포인터와 실제 panel.Pick/버튼 콜백이며 물리 단말 검증은 아니다. 별도 Editor 프로세스로 같은 파일을 읽어 네 부위 착용을 복원했다. 전투 모델 검사는 5제품 실제 시작 경로, A장착 → 진행 중B변경에도A고정 → 다음 새B출정, 모든 재발송 정의, 기존 보상·강화·재료 보존과 실패 경계를 검사했다. 자연 전체 전투 완주/Android/48dp/멀티터치/APK는 미실행이다.

## 오류와 보완 기록

- 최초 보상 장비1개 제한이 원인이므로 실제 저장에 임의 장비 배열8개를 덧붙이는 대신 별도 원장을 구현했다.
- Main 모델 검수의 완료 임무 진입 실패는 `failures/combat-completed-main-fixture.json`에 보존하고 새 메모리 챕터의 합법 미완료1-2로 교정했다. 제품 완료 재출정 정책은 바꾸지 않았다.
- 원본 무기 미장착+단계0에서 새 원장 장착 뒤 강화 권한이 달라질 수 있는 경계를 보완했다. 원본/새 저장소의 응답 유실 각각에 대해 durable UI context 재생성 → 같은 승인 Recover → 영수증1회/추가 차감0을 실행했다.
- 조끼에 ‘손 장착 해제’가 뜨는 중간판은 `failures/vest-hand-label-before.png`에 보존했다. 중성 문구·4부위 insidecheck·현재 장착 없음·다른 부위 유지 안내로 보완 후 재촬영했다. UX가 최종3PNG를 직접 확인했다.
- 검사 수와 시각 판정을 구분한다. 실제 지급 확인은 사용자 저장의 새 파일과 기존5JSON 해시이며, 네 부위 B를 모두 입은 캡처는 격리 검수 프로필이다.

## 수정 파일

- `Huntbound/Assets/Resources/Delivery/GrowthUI/GrowthText.json`
- `Huntbound/Assets/Resources/Delivery/UiBuilderLayouts/01-Inventory.uxml`
- `Huntbound/Assets/Resources/Delivery/UiBuilderLayouts/07-EquipmentComparison.uxml`
- `Huntbound/Assets/Scripts/Delivery/ChapterStages/ChapterStageProduct.cs`
- `Huntbound/Assets/Scripts/Delivery/ChapterStages/ChapterStageSession.cs`
- `Huntbound/Assets/Scripts/Delivery/DeliveryBakeryGrowthOverlay.cs`
- `Huntbound/Assets/Scripts/Delivery/DeliveryBakeryGrowthProduct.cs`
- `Huntbound/Assets/Scripts/Delivery/DeliveryBakeryTutorialSession.cs`
- `Huntbound/Assets/Scripts/Delivery/GrowthUI/DeliveryGrowthCompactInventory.cs`
- `Huntbound/Assets/Scripts/Delivery/GrowthUI/DeliveryGrowthComparison.cs`
- `Huntbound/Assets/Scripts/Delivery/GrowthUI/DeliveryGrowthScreen.cs`
- `Huntbound/Assets/Scripts/Delivery/GrowthUI/DeliveryGrowthUIState.cs`
- `Huntbound/Assets/Scripts/Delivery/RecoveryExpedition/Product/RecoveryProductSession.cs`
- `Huntbound/Assets/Scripts/Delivery/Redelivery/RedeliveryProduct.cs`
- `Huntbound/Assets/Scripts/Delivery/Redelivery/RedeliverySession.cs`
- `Huntbound/Assets/Scripts/Delivery/SealProduct/DeliverySealProductEntry.cs`
- `Huntbound/Assets/Scripts/Delivery/Equipment/DeliveryEquipmentCatalog.cs`
- `Huntbound/Assets/Scripts/Delivery/Equipment/DeliveryEquipmentContext.cs`
- `Huntbound/Assets/Scripts/Delivery/Equipment/DeliveryEquipmentProduct.cs`
- `Huntbound/Assets/Scripts/Delivery/DeliveryEquipmentCombatLoadout.cs`
- `Huntbound/Assets/Scripts/Delivery/GrowthUI/DeliveryGrowthEquipmentSlots.cs`
- `Huntbound/Assets/Resources/Delivery/Equipment/EquipmentTestCatalog.json`

신규 파일/폴더에는 새 meta만 생성했다. 기존 meta 비교와 UXML 이름·무기 명패 보존, 실제 새 저장 재조회는 `source-and-grant-audit.json`을 참조한다. 원본/하네스/로그/모델 결과는 evidence/CODE-117과 equipment-equip-test에 있다. 공유 Unity 조작·Git전환/커밋·APK·자동화·사용자 파일 삭제는 수행하지 않았다.

## 다음 우선순위

통합 담당의 최종 수용 판정으로 닫는다. 이번 작업에 새로운 드롭·강화·장비 외형 제작을 확대하지 않는다. 테스트 장비의 제거/수치 계약 변경/정식 지급 전환은 별도 요청으로 처리한다.
