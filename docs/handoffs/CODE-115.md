# CODE-115 실제 시작점 복귀·스테이지 탐색 인계

## 결과

- 2026-11-21 · D:/StealTheMove / develop · 기존 dirty 변경 보존. 제품 적용·격리 Play 검수 완료, **통합 대기**. 최신 보고서: [CODE-115.html](../reports/CODE-115.html), 근거 `evidence/CODE-115/summary.json`.
- 사용자 발견: 허브 인벤토리 뒤로가 첫 배달 정산으로 튀고 A/B/C 전환·1-6 탐색이 불안정. 확정 범위에서 탐색/복귀 C#·UXML과 위임된 물품 콜사이트를 수정했다. USS는 UX-028, 재료 원장·공개 어댑터는 CODE-116 산출물을 연결했으며 그 소유 코드는 수정하지 않았다. GAME/TASKS/타 작업 카드는 수정하지 않았다.

## 원인과 변경

- Overlay가 null receipt 진입에도 과거 rewardRunId를 채우거나 유지했고 Inventory Back이 ID 유무만 보고 Settlement로 향했다. 허브 진입은 과거 ID를 제거하고, GrowthScreen 실제 페이지 이력으로 뒤로 가기를 구현했다. 강화/정산/재료/획득처 왕복에서 출발 페이지와 선택을 보존한다. Chapter receipt caller는 실제 screen 세션에서 한 번 소비하며 종료된 caller 재사용을 막는다. Chapter 비교 진입에 가짜 legacy Settlement를 중간으로 만들지 않는다.
- 탭 Clear/재생성을 없애고 Screen.uxml의 같은3버튼을 갱신한다. 모든 tab-normal 기판을 쓰고 선택/포커스는 기존 동형 renderer다. 각 모드 선택·스크롤을 보존한다. 카드 row의 실제 너비를 ScrollView extent로 반영하고 capture target의 Move/Up/Cancel를 함께 처리하여 터치/마우스 드래그가 선택/출정이 되지 않게 했다.
- 완료1-6은 비활성 완료, 실제 재진입/반복 허용은 다시 출정으로 구분했다. 잠긴 미완료에만 prerequisite를 만들고 Recovery decorator가 잃은 gate 잠금은 최종 projection에서 실제 access로 보존한다.
- 목록용 ListTitle은 표시 DTO의 선택 인수이며 기본Title 호환. chapter 목록은 짧은 stageTitle+지급 상태, 우측에는 원래 긴 Title을 유지한다. runID·선택·복귀와 저장 포맷은 그대로다.
- WithApprovedMaterialWallet이 Snapshot.Rows의 단일 잔액/Definition·CanonicalId를 가방·정산·반복 품목으로 투영한다. 정산 이번 수량은 원래 delta/계약을 보존하며 총보유를 지급량으로 복사하지 않는다. 미연결 fabric/residue placeholder를 제거하고 B 장비 후보는 유지했다. 최초 부품 획득처는 미수령1-1→미해금 실제 선행단계→해금 후 재배달로 분기한다.
- 강화 보유·전후 예상 잔액·성공 실제 잔액은 공통조회다. 승인 pending 포맷/기존 Ledger 원자적차감·같은 ID복구는 유지했다. 현행1회 손 정비의 불변식 아래 실행·조회가 일치함을 확인했으며 새 다중원장 소비 경로는 추가하지 않았다.

## 실제 검증

- Unity6000.4.7f1 D3D11, 기존 단독소유 evidence/CODE-113/Huntbound 격리 사본 재사용, 결과는 evidence/CODE-115/native. 실제 UIDocument/RenderTexture1280×720·1920×1080, panel.Pick와 callback으로 클릭. 마우스 이동·휠·합성 TouchEvent를 실제 dispatcher에 보냈다. 단말 터치 증거와 구분한다.
- 최종 368검사/86포인터, exit0. 각stage1~6을 두 해상도에서 ScrollTo→actualClick→선택확인→PNG로12장 남겼다. 같은 탭 identity/위치/단일선택, 메인1-6 선택·스크롤복원, 허브/강화/실제정산/Chapter receipt복귀와 source왕복 이력, 오래된 영수증 재표시 없음이 포함된다.
- 이후 최신 UX 정산행88px 스타일과 ListTitle을 동기화하고 목록만 72검사/6포인터 exit0으로 재검수했다. 모든 행의 실제 MeasureTextSize 높이≤contentRect 높이, 긴 행 선택 후 같은runID·상세Title전문을 검사했다. native-receipts의 양해상도4PNG와receipt-text-measure.json이 최종 목록 증거다.
- 마지막 UX 원본 확대에서 성공status2줄로body가16 줄어들 때402기판이390~391viewport에서11~12 잘린 것을 발견했다. 이전368 기능PASS가 이 시각 결함까지 보증한 것은 아니라고 정정한다. UX-028의 단독CSS 여백 수정만 동기화했고 전용 native-maintenance를 32검사/4포인터 exit0으로 재실행했다. 전후·양해상도에서upgradeColumns/3기판 fullInsideViewport16회, 성공 높이384≤391/383.33≤390을 확인하고 두 실제 PNG를 직접 열어 하단 외곽을 확인했다. 강화16→13·중복 차감0도 통과. 과거 잘린 그림/스타일은 rejected-success-clip에 보존하며 **최신 강화 전후 증거는 native-maintenance**이다. 전체368/정산72를 다시 실행한 것으로 쓰지 않는다.
- CODE116의 실제 과거 저장 fixture를 메모리에 읽어 부품13·원단4 단일행, placeholder없음·B후보유지, 정산·반복과 통합표시를 확인했다. 단순탐색 동안5개 도메인원장은 byte-equivalent snapshot이다. 별도 합법 새손fixture는4개 최초지급+타출정12개=16에서 실제 UI강화1회→총13/손+1/원장차감3, 다른원장불변·추가Maint호출2회 차감0·가방13을 확인했다. fixture 최초 지급은 model API이며 이번 자연 전투 완주가 아니다.
- 최종 소스 보호 171검사 실패0. 제품/검수 사본이 일치하고 기존 GUID·113원본PNG 해시·HuntView.cs/UIState/ChapterWriter 보호 확인. 소스·주체 목록은 summary/source-verification JSON에 저장했다.
- 이전 licensing sandbox 실패/PointerType 컴파일 실패/scroll extent0/captured event 누락/합성 touch 실패 로그는 개별보존했고 수정 후 최종 exit0과 구분한다. 실행 명령: 승인된 전용 `evidence/CODE-115/run-native.ps1`. 기존 시작 진단·obsolete 경고가 있으므로 Console 오류0이라 보고하지 않는다.

## 변경 파일·연결

- `Huntbound/Assets/Scripts/HuntViewApprovedNavigation.cs`
- `Huntbound/Assets/Scripts/HuntViewChapterDispatch.cs`
- `Huntbound/Assets/Scripts/HuntViewChapterReceipts.cs`
- `Huntbound/Assets/Scripts/HuntViewMaterialWallet.cs`
- `Huntbound/Assets/Scripts/Delivery/DeliveryBakeryGrowthOverlay.cs`
- `Huntbound/Assets/Scripts/Delivery/GrowthUI/DeliveryGrowthScreen.cs`
- `Huntbound/Assets/Scripts/Delivery/GrowthUI/DeliveryGrowthCompactInventory.cs`
- `Huntbound/Assets/Scripts/Delivery/GrowthUI/DeliveryGrowthV3.cs`
- `Huntbound/Assets/Scripts/Delivery/GrowthUI/DeliveryGrowthNavigation.cs`
- `Huntbound/Assets/Scripts/Delivery/ChapterDispatchUI/ChapterDispatchScreen.cs`
- `Huntbound/Assets/Scripts/Delivery/ChapterDispatchUI/ChapterDispatchData.cs`
- `Huntbound/Assets/Scripts/Delivery/ChapterDispatchUI/ChapterDispatchNavigation.cs`
- `Huntbound/Assets/Scripts/Delivery/ChapterDispatchUI/ChapterDispatchCards.cs`
- `Huntbound/Assets/Scripts/Delivery/ChapterDispatchUI/ChapterDispatchHistory.cs`
- `Huntbound/Assets/Resources/Delivery/ChapterDispatchUI/Screen.uxml`
- `Huntbound/Assets/Resources/Delivery/ChapterDispatchUI/Skin.json`
- `Huntbound/Assets/Resources/Delivery/GrowthUI/GrowthText.json`

새 ChapterDispatchNavigation.cs/DeliveryGrowthNavigation.cs/HuntViewMaterialWallet.cs의 meta를 포함한다. UI/UX3USS와 CODE116 Wallet/Materials.json은 의존성으로 동기화했다. AI(Codex, 세부 모델명 미확인)가 코드/하네스/기록을 작성했고 통합과 UX가 실제 이미지로 추가 결함을 검토했다. 사용자에게 없는 판단 이유는 쓰지 않았다.

## 통합·한계·다음

- 통합 담당이 카드 완료 조건과 본보고서/실제 캡처를 대조해 TASKS 상태를 갱신한다. 사용자 저장·공유 Editor·씬·APK·배포·자동화는 건드리지 않았다.
- 물리 Android/48dp/두손/safe area/Android뒤로는 미검증. 이번에 전체 전투를 새로 완주하지 않았으며 명시한 fixture와 실제 UI 입력을 구분한다.
- 다음 우선순위는 UX-028의 최종 양해상도 이미지 대조와 통합 사용자 저장 재촬영이다. 새 기능이나 반복 전체 전투로 확대하지 않는다.
