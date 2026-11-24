# CODE-113 · 승인 UI v3 최종 인계

최신 상태 형상 수정은 [v4 보고서](../reports/CODE-113-shape.html)와 이 문서 끝의 v4 후속 절을 기준으로 한다.

최신 결과는 아래 **최신 판정 · 수동 v3 연결·검수** 절과 [최신 전체 보고서](../reports/CODE-113-v3.html)를 기준으로 한다. 81행+공통 G01–G10/32상태/113자산을 대조했고 자동화 중단을 유지했다. 다음1·2차 및 자동화 종료 설명은 역사 기록이다.

## 1차 허브·스토리 역사 기록

- 2026-11-21, D:/StealTheMove / develop, 시작 당시 dirty workspace를 보존. **1차 제품 적용·격리 검증 완료, 통합 검토 대기. 전체 CODE-113은 진행 중**이다. 사용자용 화면/증거/실패 기록은 [HTML](../reports/CODE-113.html).
- 승인 기준: INT-068, 허브 A revision-09, 메인 스토리 revision-06, UI kit manifest. UI Toolkit 지침, RPG UI/강화 지침과 AI_VERIFICATION_GUIDE를 읽었다. AI가 제품 코드·문구/스타일·검수/보고서를 작성했고 사용자 승인 이유는 추측하지 않았다.

## 적용과 수정 파일

- `Huntbound/Assets/Scripts/HuntViewPlayerTitle.cs`, `Resources/Delivery/PlayerTitle/Presentation.json`, `PlayerTitle.uss`: 허브 A의 메인 스토리·인벤토리·강화 직접 진입과 B/C·정산 진입. 기존 제빵소 배경을 우측에서 재사용하며 새 메뉴 아이콘·버튼 PNG를 실제 UITK 요소에 연결. titleStart와 legacy 검수 콜백은 숨겨 보존. 기존 성장 overlay의 State.Navigate로 강화 페이지에 직접 연결한다.
- `HuntViewChapterDispatch.cs`: 기존 원장·계약에서 최초/반복 표시 DTO를 만든다. 1-1 재료 수량은 FirstMaterialQuantity, 수령 후 장비 수량은 실제 firstGrant 영수증을 사용한다. 1-2 최초 물품은 없으며 반복 품목/수량은 RedeliveryProduct.Settlement.Contract의 실제 항목을 displayId로 매핑한다. 완료 1-2에서 RepeatAllowed일 때 실제 별도 REDELIVERY_T1 실행 ID를 요청한다. 복귀는 같은 MAIN_1_2 카드로 매핑한다. ScrollTo는 실제 내용 자손인 경우만 호출하도록 기존 위험을 수정했다.
- `Delivery/ChapterDispatchUI/ChapterDispatchData.cs`: readonly 표시 전용 ChapterDispatchRewards와 optional 필드를 추가했다. 저장 schema·보상 계약을 변경하지 않았다.
- `ChapterDispatchScreen.cs`, 신규 `ChapterDispatchCards.cs`/meta, 신규 `Resources/Delivery/ChapterDispatchUI/StoryCards.uss`/meta, `Skin.json`: 가로 6카드·B/C 분기·아래 상세·최초/반복 보상 행·숨긴 스크롤바. 선택/현재/완료는 기존 접근 상태를 읽는다. 카드 제목만 짧은 표시 데이터를 쓰며 상세 정식 이름은 유지한다. 기존 목록/정산/잠금/요청 콜백은 유지했다.
- `Resources/Delivery/PlayerTitle/Kit/` PNG20장/meta 및 폴더 meta: UX 담당의 static-verified 원본을 픽셀 편집 없이 복사. 기존 GUID를 재생성하지 않았다. 버튼/패널 20px 슬라이스와 NPOT 원본 크기를 적용했다. `evidence/CODE-113/kit-import.json` 매핑 참조. 51개 키트 전체의 엔진 검수를 완료했다고 보고하지 않는다.
- 공용 HuntView.cs, DeliveryView.cs/FirstRoom.uss, 공유 씬/Editor, 전투/애니메이션, 성장/재배달 저장 계약, GAME/TASKS/카드는 수정하지 않았다. 동시 CODE-114 결과를 전체 파일 해시 불변이라고 주장하지 않는다.

## 실제 검증과 증거

- 격리 `evidence/CODE-113/Huntbound`, Unity6000.4.7f1/D3D11. 회사/제품 이름 CODE113Verification. legacy·성장·UI context·본선·재배달·B/C·중앙을 모두 명시적인 메모리 저장소로 주입했다. 완료 fixture는 UX-027의 실제 이전 검수 파일을 CODE-113/seed로 복사하고 DeliveryProgressStore.Read로 외부 envelope/해시를 검증해 읽었다. 실사용 저장 및 원본 검수 파일 변경 없음.
- **최종 신규 프로필: 69개 PASS / 포인터3회 / PNG6장 / 종료0.** 실제 허브, 1-1 목표/최초 설정, 첫 배달 도입 러너, 포기 후 물품 지급0. `phase1-fresh/result.json`, `phase1-fresh.log`, `phase1-fresh.exit`.
- **최종 완료 프로필: 93개 PASS / 포인터9회 / PNG10장 / 종료0.** 계약과 일치하는 반복 수량, 1-2 카드에서 실제 Redelivery 러너, 종료 뒤 MAIN_1_2 복귀, 기존 성장 원장/재배달 잔액 보존, 인벤토리·강화·실제 영수증 직접 열기와 닫기. `phase1/result.json`, `phase1.log`, `phase1.exit`.
- 실제 panel.Pick와 pooled PointerDown/Up으로 버튼을 누른 합성 포인터 검수이며 물리 마우스/터치라고 보고하지 않는다. 1920×1080·1280×720에서 카드·목표·최초 보상·반복 보상 행 전체의 worldBound가 각 ScrollView viewport 안에 들어오는지 검사한다. 스크롤바 미노출도 검사했다. 동일 조건 재실행 결과를 중복 합산하지 않았다.
- 메모리 쓰기는 신규2회/완료4회로 기존 출정/포기/화면 문맥 콜백 실행 결과다. 단순 무저장 캡처로 보고하지 않는다. 첫 지급과 재배달 완주 정산을 새로 실행한 검수는 아니며, 실기기·프로세스 재진입은 이번 회차 미검증이다.
- 20개 PNG 원본 해시·기존 meta GUID·소스/검수 사본·보호 계약·NPOT를 `verify.py`로 확인했다. 실제 panel 좌우/상하 슬라이스20 값도 native 검사에 포함했다. `source-verification.json` 참조.
- 직접 연 최종 화면: 허브1920, 최초/반복 상세1280, 반복 상세1920. 승인 생성 시안과 실제 게임 캡처를 HTML에서 구분한다. 나머지는 실제 캡처/레이아웃/동작 검사이며 모두 직접 열었다고 하지 않는다.

## 실패와 수정

1. 초기 fixture 외부 envelope를 본문으로 넘겨 성장 validation에서 실패했다. 제품 guard는 유지하고 Seed 리더를 수정했다. 신규/완료 시나리오를 분리했다. `initial-fixture/`.
2. 초기 카드 하단 잘림, 흰 가로 스크롤바, 목표/보상 가림을 직접 캡처 및 통합 피드백으로 확인했다. 헤더 높이 축소, 보유 재료 버튼의 헤더 이동, 제목/품목/조건의 명시적인 행, 스크롤바 숨김과 내용 폭 제한으로 수정했다. `initial-layout-*`, `initial-first-reward-viewport-fail.log`, `initial-repeat-viewport-fail.log`, `initial-repeat-layout-flow-fail.log`.
3. 반복 품목 검수에서 계약 itemId와 표시 displayId를 그대로 비교한 fixture 오류가 있었다. 실제 product 매핑을 따라 비교하도록 수정했다. 지급 로직을 바꾼 것이 아니다.
4. 최종 실제 슬라이스 검사에서 기존 임포터 템플릿의 nPOTScale1이 패널/버튼 크기를 바꾸는 것을 확인했다. 새 키트20개의 NPOT를0으로 바꿔 원본 크기·20px 슬라이스를 유지했다. `initial-npot-slice-fail.log`. 기존 meta GUID는 유지했다.
5. 기존 Unity SearchDatabase 시작 예외가 로그에 있으며 Console 오류0으로 보고하지 않는다. 위 실패 회차의 통과 수는 최종69/93에 합산하지 않았다.

## 다음 회차와 통합

- 성장 UI의 작은 슬롯/렘 주변 배치, 재료 가방, 강화 전후+0/+1 표시와 정산 내부 개편은 **아직 미적용**이다. 현재 인벤토리·강화·정산 버튼은 기존 실제 화면으로 직접 진입한다. 스토리 썸네일은 기존 실제 자산의 대체 이미지이고 승인된 풍경 재제작이 아니다.
- 다음은 revision-08 기준 공통 작은 아이템 셀/상태 → 인벤토리·재료 → 강화·정산 순으로 같은 소유 범위에서 적용하고 실제 장착/강화 승인·취소·부족/최대·복귀를 검증한다. UI 예시 외형/보유량/확률·금화는 추가하지 않는다.
- 기존 `ui-2` 예약을 조회한 뒤 5분 ACTIVE와 이 대화 대상은 유지하고 다음 성장 묶음으로 갱신했다. 도구 저장 성공과 설정을 확인한다. 중복 예약/OS 루프/새 예약 생성 없음. 전체 승인 범위가 남아 있어 종료하지 않았다.
- 통합은 1차 허브/스토리 제품 연결과 실제 캡처를 검토하고, 전체 CODE-113 완료와 구별해 상태를 반영한다. 공유 Editor 및 CODE-114 파일은 소유자에게 유지한다. APK 없음.

## 2차 · 작은 손 장착 슬롯과 보유 장비 셀

- 2026-11-21 예약 ui-2 회차. 1차 인계·현재 카드/작업표·코드/RPG UI 지침·AI_VERIFICATION_GUIDE·승인 revision-08 인벤토리 원본을 다시 대조했다. 큰 기존 인벤토리 열을 작은 셀과 렘 주변 실제 손 슬롯으로 바꾸는 한 묶음을 완료했다. **2차 적용·격리 검증 완료, 통합 검토 대기. 전체 카드는 진행 중**이다. 위 1차의 성장 화면 미적용 설명은 당시 상태이며 현재 장비 탭은 아래 변경이 반영됐다.
- 변경 파일: `GrowthUI/DeliveryGrowthScreen.cs`에 partial 분리·전용 스타일 로드·장비 페이지 분기를 추가했다. 신규 `DeliveryGrowthCompactInventory.cs`/meta, `Resources/Delivery/GrowthUI/InventoryLayout.json`/meta와 `CompactInventory.uss`/meta를 추가했다. `GrowthText.json`의 화면/행동 명칭은 강화로 바꾸고 재료 고유명 ‘정비 부품’은 유지했다. 선택·장착·해제·승인·지급·UI context 모델/원장/schema는 변경하지 않았다.
- 기존 `State.Select`, `State.Equip`, `State.Navigate`, `TryClose`를 그대로 연결했다. 24 표시 셀 중 실제 equipment 목록만 버튼이며 나머지는 비활성 빈 칸이다. 표시 셀 수가 새 인벤토리 저장 용량을 뜻하지 않는다. 원장의 장착 instanceId에서만 체크와 +단계 배지를 만들며 단계는 손 부위 귀속이라고 상세/슬롯 문구에 명시한다. 미지원 조끼·장갑·장신구나 외형 토글을 구현한 것처럼 보이지 않게 실제 손 슬롯만 배치했다.
- 렘 그림은 기존 `Delivery/Art/lem-walk-01`의 정지 프레임이며 새 전신/대기 아트를 생성한 것이 아니다. 기존 키트 slot-item·equipment-retrieval-pole·icon-check·panel/button PNG를 재사용했다. 새 원본 이미지 편집·생성·기존 GUID 재생성 없음. 단계 시작 복원 사본: `phase2-before/`.

### 2차 실제 검증

- 같은 전용 Unity 사본/메모리 저장 주입에서 실행했다. source/fixture 원본을 변경하지 않았다. 전용 `Code113InventoryPlay.cs`, `run-inventory.ps1`, `phase2.log`, `phase2-fresh.log` 참조. 다른 진행 중 검수와 겹치지 않게 이전 전용 프로세스 종료 후 실행했다.
- **보유 프로필 190개 PASS / 합성 포인터11회 / 메모리 쓰기11회 / 캡처3장 / 종료0**. 실제 선택만 한 뒤 성장 원장 직렬화 동일 확인. 기존 요청으로 해제 후 실제 hand instance가 비고 체크가 사라짐, 재장착, 재료 탭 왕복, 닫기/재진입 같은 선택 유지, 기존 강화로 이동/복귀, 부품/부위 단계/장비 소유/최초 지급 ID 보존. 장착·해제 승인과 영수증으로 원장 revision은 바뀌므로 파일 전체 불변이라고 주장하지 않는다.
- **신규 프로필 68개 PASS / 합성 포인터1회 / 캡처2장 / 종료0**. 실제 소유 장비0·보유 장비 버튼0·장착 체크 없음. 하네스 집계 메모리 쓰기0. 표시만으로 보상·장비·장착을 생성하지 않았다.
- 양 시나리오 1920×1080·1280×720. 세 열 및 모든 표시 셀 전체가 growthBody.contentViewport 안에 들어오는지 worldBound로 검사했다. 모든 가방 셀 실제 크기80 UI 단위 이하, 실제 캐릭터/슬롯 텍스처 연결을 확인했다. 단언 수는 반복 레이아웃 확인을 포함하며 고유 기능 수가 아니다. 실제 panel.Pick와 PointerDown/Up으로 입력했고 reflection clicked 호출이 아니다.
- 최종 `phase2/inventory-1280.png`를 직접 열어 작은 셀·렘 주변 슬롯·키트 버튼·강화 표기·장착 +1을 확인했다. 1920 화면도 개편 초안에서 직접 열었으며 최종 파일은 같은 소스의 레이아웃/동작 검사 근거다. 최초 통과 후보 `phase2-first/`는 보존했고 최종 통과 수에 중복 합산하지 않았다. phase2-fresh 1280은 HTML에 실제 신규 캡처로 포함했다.
- `verify.py` 소유 범위에 GrowthUI를 추가했다. 소스/사본·기존 GUID·키트 원본/NPOT·보호된 원장/계약 검사 **138개 PASS** 및 HTML 로컬 링크 검사 통과. 기존 SearchDatabase 시작 예외와 Console 오류0은 구분한다. 새 제품 버그/실패 검수는 이번 작은 슬롯 묶음에서 없었다. 물리 터치·새 강화 실행/비용 차감·오류 주입·재진입 프로세스 검수는 미실행이다.

### 2차 이후 우선순위

- 현재 장비 탭의 작은 손 슬롯/보유 장비 묶음은 적용됐다. 재료 탭은 기존 화면이고, 승인 시안의 재료 가방·강화 비교/확정·정산 내부 개편은 아직 남았다. 다음 회차에 실제 계약별 지갑/소유 ID를 읽는 재료 가방부터 적용한다. B/C/재배달 원장 잔액을 첫 배달 부품과 합쳐 쓰지 않는다.
- 기존 ui-2를 도구로 갱신하여 5분 ACTIVE·같은 대화 대상을 유지하고 완료된 1·2차 반복을 피하도록 기록했다. 저장 성공을 확인했다. 남은 승인 범위 때문에 예약을 삭제하지 않았다. 공용 HuntView.cs·공유 Editor·씬·전투 HUD·사용자 저장·APK는 이번 회차 변경하지 않았다.

## 2026-11-21 · 자동 승인 검토 거부에 따른 예약 종료

- 다음 예약은 한글이 깨진 지시문으로 도착했다. 기존 유효 카드와 인계를 읽고 지시문을 복원해 ACTIVE로 유지하려 했으나 자동 승인 검토가 거부했다. 사유는 이전 사용자의 자동화 중단 지시 때문에 지속적인 프로젝트 자동 수정이 승인되지 않았다는 것이다. 검토 판단을 우회하지 않았다.
- 안전한 대안으로 ui-2를 PAUSED로 바꿨고 도구가 저장 성공을 반환했다. 이 종료 보고와 기존 실제 캡처·수정/검증 실적을 HTML에 보존한 다음 해당 예약만 삭제한다. 기존 ACTIVE 표기는 과거 단계의 기록이며 현재 예약 상태를 뜻하지 않는다.
- 이번 점검에서는 제품 수정이나 새 검수를 수행하지 않았다. 1차69/93과 2차190/68 검사 및 캡처는 기존 실행 결과 그대로다. 전체 CODE-113은 완료가 아니고 재료 가방·강화·정산 후속은 대기다. 사용자 명시 승인 전 후속 자동 수정을 재개하지 않는다.
- 근거: `evidence/CODE-113/automation-review-stop.md`, [종료 HTML](../reports/CODE-113.html). 공유 작업표/카드·사용자 저장·Editor·APK는 변경하지 않았다.
- 삭제 확인: 도구가 ui-2의 `deleteStatus=deleted`를 반환했다. 다른 예약은 변경하지 않았다.
## 최신 판정 · 2026-11-21 수동 v3 연결·검수

**지원 화면 구현·격리 Unity 검수 완료, 통합 검토 대기.** 이 절이 아래1·2차 및 자동화 종료 당시의 미적용 상태를 대체한다. GAME/TASKS/작업 카드는 통합 소유이므로 수정하지 않았다. 자동화는 재개하지 않았고 APK 추출·배포는 수행하지 않았다.

- 전체 근거: [최신 보고서](../reports/CODE-113-v3.html), [81행 적용/검증/미적용 사유](../../evidence/CODE-113/v3-acceptance/annotations-81.json), [공통 G01–G10](../../evidence/CODE-113/v3-acceptance/common-rules-10.json), [32상태·양 해상도 캡처](../../evidence/CODE-113/v3-acceptance/screens-32.json), [113자산 사용/미사용](../../evidence/CODE-113/v3-acceptance/assets-113-usage.json), [실행 원문](../../evidence/CODE-113/v3-acceptance/runs.json).
- 기준은 develop의 기존 dirty 작업이다. 복원 기준 `evidence/CODE-113/v3-before/`와 hashes.json, 기존1·2차 증거를 보존했다. 소스/격리 사본 일치·보호 코드·GUID·원본 PNG·보고서 링크 검사는 `v3-source-verification.json`이다.
- 실제 변경 파일과 전후 SHA256은 `evidence/CODE-113/v3-acceptance/source-changes.json`이다. 제품 코드/표시 데이터30파일, PNG113개를 구분하며 기존 PNG 수정이 아닌 원본 일치 임포트다. 전체 원본 로드113개 중69개는 최종 캡처에서 실제 표시됐고 나머지는 각 ID의 대체/미지원/미사용 사유를 기록했다.

### 적용 범위와 실제 파일

- 허브 A의3개 직접 메뉴/실제 그림/B·C/정산 내역: `Huntbound/Assets/Scripts/HuntViewPlayerTitle.cs`, `Resources/Delivery/PlayerTitle/Presentation.json`, `PlayerTitle.uss`. 실제 접근 데이터의 잠금·조건을 클릭 전에도 표시한다.
- 6개 본편 카드/상향 B·C 분기/선택과 현재 진행 분리/최초 수령 완료와 반복 계약/정산 내역: `HuntViewChapterDispatch.cs`, 신규 `HuntViewChapterReceipts.cs`, `Delivery/ChapterDispatchUI/ChapterDispatchScreen.cs`, `ChapterDispatchCards.cs`, 신규 `ChapterDispatchHistory.cs`, `ChapterDispatchData.cs`, `DeliveryUiKit.cs` 및 대응 Resources. 기존 지급 계약과 출정 라우팅을 사용한다. 첫 회수봉은 기존 one-instance 계약의 ×1을 표시하며 최초/반복 지갑을 합치지 않는다.
- 실제 재료 목록·획득처·복귀 및 영수증 선택 복원: 신규 `HuntViewApprovedNavigation.cs`. 실제 ID를 보존해 원래 성장 페이지/선택 재료/호출 영수증으로 돌아간다.
- 작은 손 소켓/보유품·후보·장착 체크/비교/한 목록 정산/재료가방/강화 전후·배지·비용·가능·최대·없음·저장 불명: `Delivery/GrowthUI/DeliveryGrowthScreen.cs`, `DeliveryGrowthCompactInventory.cs`, 신규 `DeliveryGrowthV3.cs`, 대응 `GrowthV3.uss`, GrowthText/InventoryLayout 데이터. 담당 세부 인계는 `evidence/CODE-113/v3-growth/HANDOFF.md`와37행 annotations.json이다.
- HUD/실제 스틱·공격·회피·흡수·보관·재발송/정지·포기·패배·재출정·저장 불명/C 다음 라운드/B 임시 효과·경로·보급: `Delivery/DeliveryView.cs`, 신규 `DeliveryViewApprovedUi.cs`, BakeryIntro/ChapterStage/Seal UI partial, `RecoveryExpedition/Product/DeliveryViewRecoveryProduct.cs`, 대응 ApprovedCombatUi.json/uss 및 FirstRoom.uss. CODE-114 완료 후 카드5번으로 넘겨받은 UI 범위다. 특수 준비는 청록, 흡수·놓기 대기는 회색이며 실제 상태만 읽어 표시한다.
- B 중단 기록 조회·포기 검토·취소·확정과 정산 재개: UI 전용 `RecoveryExpedition/Product/HuntViewRecoveryRecords.cs`, `HuntViewRecoveryProduct.cs`, RecoveryRecordStyles.uss. 카드 밖 HuntView.cs는 수정하지 않았다.
- 자산은 `Assets/Resources/Delivery/UiKitV3/`와 Catalog.json/ApprovedUi.uss에 연결했다. 원본112개를 그대로 보존하고 UX의 panel-content-clean1종을 추가했다. 원본113개 모두 SHA256 일치. 내용 기판은 이 새32px slice 원화로 재사용하고 카드 외곽은 consumer16px 코너 보존, 그림/아이콘/원형은 비율을 유지한다. 원본 slice와 consumer 적용값은 `v3-import.json`에서 구분한다.
- 일반 버튼은 down 시각 피드백/inside-up 실행/outside 취소를 유지한다. 원화 alpha와 opacity를 중복 곱하지 않으며 내부 원화만0.98배로 줄인다. hit영역·글자·실제 전투 입력 시점은 유지한다.
- 공통 `DeliveryUiKit.Enter/Exit`는 Catalog의140/120ms로 실제 opacity를 보간한다. 퇴장 시 root·자손을 즉시 비활성/피킹 제외하고 캡처 포인터를 해제한다. 요소 이름과 CSS 선택자를 유지해 퇴장 중 배치가 바뀌지 않게 한다. 재진입은 세대 번호로 이전 완료 콜백을 취소하고 피킹을 복원한다. 화면 제거/displayNone만 시각 완료 콜백이며 기능·저장·입력 해제는 즉시 처리한다. 성장의 새 Closing 이벤트로 영수증 복귀를 지연된 Detach와 분리했다.

### 검증 조건과 판정

- Unity6000.4.7f1, D3D11, 전용 `evidence/CODE-113/Huntbound`, 메모리 저장소와 기존 합법 fixture를 사용했다. 공유 Editor/MCP와 사용자 저장은 조작하지 않았다. 실제 RenderTexture1280×720/1920×1080 PNG와 같은 시점 layout.json을 남겼다. 생성 시안·4분할 설명보드를 제품 캡처로 쓰지 않았다.
- 최종 결과는 `v3-acceptance/runs.json`의 각 result 원문으로 확인한다. 성장302검사/16입력, 허브 신규75·기존75, 본편6완료26, Fresh전투57, B 전체 경로·C 두 라운드·보급·저장 불명·중단 기록·정산 재개를 각각 분리했다. 검사 수는 반복 레이아웃 단언을 포함하며 고유 기능 수가 아니다.
- Fresh: 실제 원래 도입 tick을 대사 시점까지 진행하고 실제 스킵을 눌렀다. 스틱+특수+공격의 독립 포인터, 정지 시 입력 해제, 복귀·스킵 관통 방지를 검사했다. 자연 순찰기 가로채기→흡수 종료에도 입력 유지 시 대기→실제 PointerUp→재발송 활성/청록→실제 재누름→사용 후 빈 보관함을 양 해상도로 촬영했다.
- B: 기존 수치 그대로 실제 전투를 완주했다. 임시 효과/안전·위험 경로는 미리보기와 확정을 분리했다. 별도 실제 피격 fixture에서는 보급 전후의 정확한 HP 증가와 사용한 token4회 거절/추가 HP·원장 쓰기0을 확인했다. 효과 없이 진행/체력 가득 차 지나가기와 혼동하지 않는다.
- C: 원래2개 라운드와 명시적 다음 라운드 확인, 최종 확정 영수증을 검사했다. 중간 라운드에서 정산하지 않는다.
- 저장/복구: 실제 after-commit 결과 불명과 readback 불가 주입 뒤 같은 요청 조회·추가 등록/지급0을 검사했다. 자연 무공격 패배→실제 재출정은 원래 run과 다른 새 run1개 등록/패배 보상0이다. 실제 B 등록을 같은 저장소에서 다시 열어 중단 기록 조회·포기 취소·확정을 검사했고, 실제 B 정산 직전 Eligible commit을 별도 재개해 같은 출정 영수증1개/추가 지급0을 검사했다.
- 32개 상태 모두 두 해상도 증거를 갖는다. 기판 painted frame과 실제 내용이 맞는지는 worldBound 검사에 더해 실제 PNG를 열어 확인했다. UX 독립 검토 `docs/reports/UX-027-implementation-review.html`도 연결했다. 원화113개 로드/참조 null·크기·NPOT·alpha·slice 검사와 원본/제품 해시 비교는 별도 근거이며 화면 PASS와 동일시하지 않는다.
- G05/G10 최종 추가: `v3-motion/native-wide/result.json`88검사/11입력/종료0. 실제140ms 중간 resolved opacity0.7281122,120ms 모달0.4375를 확인했다. 진입 중 즉시 복귀→재진입, 이전 화면 피킹0, 같은 모달의 빠른 닫기→재열기에서 낡은 hide 콜백 취소, 즉시 host/입력 guard 해제를 검사했다.1600×720의 허브/스토리/인벤토리/대상 없는 강화/HUD/도입/모달의 비중첩·viewport를 확인했다. 넓고 낮은 화면에서만 chapter-wide/hub-wide/growth-wide 배치를 사용한다.
- 전환 이후 전체 회귀를 다시 실행해 `*-motion-final*.log`의 성장302·허브75/75·완료26·Fresh57·B31·C8·중단19·재개14·보급22·오류29와113자산 로드를 모두 종료0으로 확인했다. 최종 일반 캡처는 하네스에서 시각 전환 정착 후 촬영하며, 중간 opacity 캡처는 별도로 구분했다.

### 발견·수정과 같은 조건 재검증

- contain 기판의 실제 그림이 컨테이너보다 작아 인벤토리·재료·강화·정산 내용이 밖으로 나갔다. consumer fit 후 내부 장식선이 글자를 가로질렀으므로 UX가 제작한 선 없는 공통 기판을 실제 연결했다. 성장의 패딩 증가로1920에서 높이411.33>403.33이 된 실패도 하단 여백32→18로 교정했다. 최종302검사와 실제 캡처에서 해소했다.
- 반복 상세의 보상 행이 body clip 아래로 내려가고 하단 뒤로가 겹쳤다. 같은 뒤로 콜백을 상단으로 이동하고 상세 label 여백·행동 한 줄 배치를 조정했다. 카드 라벨 기본 여백을 줄이고 실제 외곽을16px slice로 맞췄다. 완료 프로필의 두 해상도에서 반복 품목/조건·카드 내부 수량·버튼 비중첩을26검사로 확인했다. read-error에서도 상단 뒤로를 중복 생성하지 않게 했다.
- B 가로 선택 행에 세로 choice-card를 써 모서리가 늘어나고 미니맵이 가렸다. 버튼용 primary/secondary 기판, 같은 패널 안 제목/선택/확정, 메뉴 중 미니맵 숨김으로 교정했다. 실제 두 해상도 선택/확정 분리와 완주를 재검증했다.
- 강화 성공 시 큰 frame-selected 이미지가 내용을 가렸다. 성공 후220ms 동안 내용에 겹치지 않는2px 청록 테두리로 교정했다. 성공 문구도 줄바꿈해 끝 수량을 보존했다.
- 이전 ready PNG는 상태 전환 직후 이전 렌더 프레임이었다. 실제 액션 종료·입력 놓기·재발송 문구/활성까지 기다리고4frame 정착 뒤 촬영해 상태와 PNG를 맞췄다. 일부 B1280 이름에 실제1920 텍스처가 담긴 하네스 오류도 매 상태의 Resize+정착으로 교정하고 실제 픽셀 크기로32행을 감사했다.
- 검수 하네스의 잔여 승리 피드백 대기 누락·전투 조작 패배·같은 프레임 Pick·숨겨진 pooled 버튼 null 가정·스크롤 아래 영수증 직접 탭·완료 모드 출력 경로 누락을 각각 교정했다. 제품 수치·게임 규칙을 바꾸어 검사를 통과시키지 않았다. 실패 로그는 보존했고 동명 PNG/result는 최종 재실행으로 갱신하므로 이전 실패의 영상 원본이라고 주장하지 않는다.

### AI 작업·사람의 판단과 현재 한계

- 사용자 확정: 실제 에셋을 Unity에 연결하고 화면/버튼 상태까지 확인, 기존 동작·저장 보존, 자동화 중단 유지, APK 없음. AI(Codex, 세부 모델명 미확인)는 담당별 UI 구현·데이터 연결·격리 하네스·로그·표를 작성했다. UX 담당의 독립 PNG/코드 검토가 contain/구분선/반복 보상/ready 렌더 차이를 발견했고 코딩 측이 수정·재검증했다. 이 판단을 사용자의 독립 판단으로 추측해 쓰지 않는다.
- 81행은76 적용 검수/2 문장 넘김 조건부 미지원/1 외형 미지원 명시/2 부족 표시 probe로 분류했다. 미지원 조끼·장갑·장신구 장착/외형 토글/다음 장을 새 모델로 만들지 않았다. 실제 B/C 원장 보유품과 지원 장착 UI는 구별한다.
- 현재 최초 계약은 부품4·강화비용3·최대+1이라 정상 owned+0/부족 상태는 도달 불가다. 복사한 UI snapshot만 부족으로 투영해 문구/비활성/획득처를 확인했고 backing 원장4/추가CAS0을 유지했다. 이를 정상 플레이 통과로 세지 않는다.
- 강화는 같은 전후/비용 화면의 명시 확정 CTA이며 별도 재확인 모달은 없다. 도입은 기존6.5초 타임라인/스킵이고 문장 탭·다음 API가 없다. 아이템은 탭 선택 지속 상세를 사용하며 별도 hover 툴팁은 없다.60/100ms 누름 복원/내부 원화0.98배 및 실제140/120ms 전환을 검사했다.
- 물리 단말 멀티터치·Android 실행/빌드는 미검증이다. 시작 시 Unity SearchDatabase의 기존 ArgumentOutOfRangeException이 남아 있어 Console 오류0이라고 보고하지 않는다. 공유 Editor/씬·플랫폼 빌드·사용자 저장 검수와 별개다.
- 다음 우선순위 제안: 통합 담당이 최신81+공통10/32/113표와 UX 독립 검토를 대조해 카드 상태를 반영하고, 사용자가 별도로 원할 때 물리 단말48dp·두 손·Android 뒤로·safe area 검수를 배정한다. 이번 요청의 지원 UI 작업을 여기서 인계하며 새 요구/자동화/APK로 확대하지 않는다.

---


## 최신 후속 · v4 상태 형상 결함 수정 (2026-11-21)

- 제품 적용·격리 검수 완료, 통합 검토 대기. [최종 보고서](../reports/CODE-113-shape.html), `evidence/CODE-113/v4-shape/summary.json`과5종 확대 전후를 최신 형상 판정으로 한다. 위 v3의 CSS2px 성공선 설명은 이번 동일 원화 rim으로 대체했다.81+공통10/32/113의 모델 미지원·물리 단말 한계는 그대로다.
- 재현: 완료 본편1-2 선택 / 인벤토리 후보 선택 / 허브 버튼 누름 / 강화 성공 / 공격 누름. CSS 사각선과 별도 상태 PNG가 기본 그림과 다른 모서리를 만들었다. 사용자가 실제 캡처로 발견했고 UX가 원화 패밀리 불일치를 확인했다.
- 수정: 공통 DeliveryUiKitStates.cs에서 실제 resolved base PNG의 밝은 프레임과 원본 alpha shade를 캐시 생성하고 같은 slice/Contain/rect로 합성. selected/pressed/focus/success의 별도 사각선과 circle-disabled 그림을 제거. Apply의 inline border0는 오래된 기본 CSS 외곽도 제거한다. 글자/아이콘과 hit영역,60/100ms·0.98배, 입력·전투·저장 규칙은 유지했다.
- 첫 after는 cream focus가 cyan 선택선을 덮어 UX 검토에서 반려됐다. Layer.Insert(0)를 Add로 바꿔 shade→focus→selected→pressed 우선순위를 고쳤고 최종 스토리 cyan을 재촬영했다. 반려본은 UX evidence에 구분 보존했다. 최종5종은 UX 독립 확대 검토도 통과했다.
- 최종 Unity6000.4.7f1/D3D11 전용 사본: 완료26/허브75/성장303/Fresh전투57검사, 각 exit0. 실제 포인터2/20/16/9회. mask shape 원문과 같은 시점 PNG/layout은 v4-shape/after 각 폴더에 있다. 최종 source-verification.json1093검사 실패0: 제품과 검수 사본 일치,113PNG 해시와 GUID, HuntView.cs·원장·UIstate·계약 보호 확인.
- 변경 범위: ChapterDispatchUI DeliveryUiKit(.cs/States.cs/새meta), Screen/History, 성장 CompactInventory/V3, DeliveryViewApprovedUi, UiKitV3/ChapterDispatch/Growth/Combat/Recovery USS와 Catalog/import script 및 자체 검수·보고. 원본 PNG는 수정하지 않았다. 정적 감사 S01–11 처리와 개별 native 미재실행 범위는 보고서 표에 명시했다.
- AI(Codex, 세부 모델명 미확인)가 구현·검증 기록을 작성했고 UX 담당이 원화·실제 캡처를 검토했다. 사용자 판단은 실제 모서리 불일치 지적과 적용 요청으로 기록하며 선택 이유를 추정하지 않는다.
- 한계: v4는 표적 UI 회귀이며 B/C 전체·1600wide를 재실행하지 않았다. 비활성 tint는 원본 형태 재사용/소스 확인이며 별도 확대쌍 없음. 물리 Android/48dp/두손/safearea/Android뒤로 미검증. 후행 미실행 test-only xy/short-B 편집은 성공으로 세지 않는다. APK/자동화 없음.
- 환경: 마지막 저장 단계의 일시적 disk/tool 실패는 재시도 후 복구됐다. 사용자 원화·저장·증거·캐시 삭제 없음. 다음 우선순위는 통합의5종 전후·소스 보호 대조와 카드 상태 반영이며 새 기능을 추가하지 않는다. GAME/TASKS는 변경하지 않았다.

