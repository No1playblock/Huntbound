# CODE-068 첫 정산·인벤토리·손 정비 UI

## 결과

- 성장구현 Codex, 2026-11-20 KST. 요청 상태: **통합 대기**. [카드](../tasks/CODE-068.md), CODE-062/064의 현재 원장과 UX-022 batch02~04를 읽고 독립 UI Toolkit 화면을 구현했다. 기준은 `D:/StealTheMove`, `develop` / `587bd3e` 위 기존 작업본이다.
- 실제 원장의 **Eligible 완료 확인 → 확정 지급품 → 장비/재료 인벤토리 → 명시 손 장착 → 정비 미리보기/확인 → 원자 정비 → 같은 요청 결과 복구**를 연결했다. 숫자는 영수증·Snapshot·레시피에서 읽는다. 전투 비교 수치는 호출자가 제공한 데이터만 표시한다.
- 격리 Unity 6000.4.7f1에서 **101 PASS**, 1280×720/1600×720 캡처 **17장**. 실파일 임시 프로필을 사용했다. 제품 타이틀/DeliveryView/원장·공용 씬·공유 에디터·APK는 수정하거나 실행하지 않았다.

## 변경 파일과 아트

| 신규 경로 | 내용 |
| --- | --- |
| `Huntbound/Assets/Scripts/Delivery/GrowthUI/DeliveryGrowthUIState.cs` | 원장 조회·화면 상태·고정 승인·같은 요청 복구·직렬화 가능한 호출 문맥 |
| `Huntbound/Assets/Scripts/Delivery/GrowthUI/DeliveryGrowthScreen.cs` | UIDocument/VisualElement 진입, 정산·인벤토리 3열·재료·장착/해제·정비 확인/결과, 닫기/뒤로/포커스 |
| `Huntbound/Assets/Resources/Delivery/GrowthUI/` | `GrowthScreen.uxml`, `GrowthStyles.uss`, `GrowthTheme.tss`, `GrowthText.json`, `Art/` PNG11개 |
| `Huntbound/Assets/Editor/Delivery/DeliveryGrowthUIVerify.cs` | 전용 격리 UI/실거래/오류/캡처 검사. 제품 프로젝트 실행을 경로 검사로 거부 |
| 각 신규 폴더/파일 메타 | 신규 GUID. PNG는 네이티브 임포트 설정을 반영 |
| `evidence/CODE-068/` | 전용 실행기·격리 프로젝트·로그·프로필/문맥·캡처·검증 소스 해시 |

아트는 batch02의 소인봉/부품/패널/버튼7개, batch03의 탭3개, batch04의 비교 화살표1개를 **원본 PNG 그대로 복사**했다. 원본 폴더는 수정하지 않았다. Text/수량은 코드 Label이며 이미지에 굽지 않았다. PNG는 Texture2D, sRGB, Bilinear, Clamp, 밉맵 없음, 무압축, 읽기 비활성으로 임포트했다. 패널32/24/32/24와 버튼16px slice를 USS에서 적용한다. 기존 NanumGothic 폰트를 참조하며 폰트/배지/다른 아트 등록은 바꾸지 않았다.

## 호출 API

이 화면은 저장 팩토리를 만들거나 제품 완료 이벤트를 추측하지 않는다. 호출자가 승인된 ledger/settings와 **현재 프로필의 실제 완료 runId**를 전달한다.

```csharp
var snapshot = ledger.Snapshot;
var context = new DeliveryGrowthUIContext {
    profileId = snapshot.profileId,
    contractHash = snapshot.contractHash,
    rewardRunId = completedOrEligibleRunId,
    page = DeliveryGrowthUIPage.Settlement
};
var screen = DeliveryGrowthScreen.Attach(
    document, // 또는 이미 크기가 정해진 VisualElement host
    ledger, settings, context,
    contextChanged: value => SaveCallerContext(value),
    closed: () => RestoreCallerInputAndFocus(),
    combat: approvedCombatPreview);
```

- `combat`은 `DeliveryGrowthCombatPreview { baseHpDamage, guardDamage, resendHpDamage }`다. 호출자가 승인한 같은 규칙층의 기본값/배지 반영 재발송 값을 전달한다. 이 UI는 기본 HP 피해에 손 보너스를 한 번 더해 비교할 뿐 현재 전투를 변경하지 않는다. 데이터가 없으면 숫자를 지어내지 않고 전투 상세 미제공 안내를 표시한다. 검수의12/12/24는 호출 fixture이며 실제 출정 연결 결과가 아니다.
- `context:null`이면 최신 장착품→첫 유효 소유품→빈 목록 순으로 인벤토리에 진입한다. 정산에서 열면 실제 reward instanceId를 선택한다. 성공 문맥을 받아도 화면은 `ledger.Receipt(token)`을 다시 읽는다. 공급 카탈로그는 ledger 지급 계약 및 정비 hash와 일치해야 한다.
- UIDocument는 살아 있는 PanelSettings와 테마가 필요하다. 새 검수용 PanelSettings에는 제공 `GrowthTheme.tss`, reference1280×720/Expand를 사용했다. 일반 VisualElement는 호출자가 유효 크기를 제공해야 한다. 화면은 host 자식의 전면 overlay를 소유한다. 게임 업데이트·타이틀/출정 입력·기존 거점의 활성/복귀는 **호출자가 차단/복원**해야 한다. 제품 팩토리/완료 훅은 후속 카드다.
- 닫기는 `TryClose()`이며 미확인 요청 또는 조회 오류가 있으면 false다. `Back()`은 확인→정비→인벤토리→원래 정산 순으로 복귀한다. 탭·선택·페이지별 스크롤은 context에, 현재 화면의 버튼 포커스는 재렌더 때 보존한다. 키보드 Tab은 화면 내 활성 버튼을 순환하고 Escape는 같은 뒤로 경로를 쓴다. 외부 원래 버튼 포커스는 closed 콜백 책임이다. 물리 키보드/패드 검수는 하지 않았다.

## 미확인 문맥과 복구 API

`DeliveryGrowthUIContext`는 profileId/contractHash, rewardRunId, 페이지·재료탭·선택 instanceId, 페이지별 스크롤, 마지막 정비 영수증 ID와 **0~1개의 pending 승인**을 직렬화한다. `screen.State.CaptureContext()`는 네이티브 JSON 사본을 반환한다.

```csharp
// 호출자에서 이미 완료 저장을 요청했으나 결과를 확인하지 못한 경우:
context.pending.Add(new DeliveryGrowthUIApproval {
    action = DeliveryGrowthUIAction.Complete,
    runId = context.rewardRunId
});
// 원래 문맥을 그대로 Attach에 전달한다. 새 run을 만들지 않는다.
// 이후 사용자 '같은 요청 결과 확인' 또는 승인된 호출자의 명시 복구:
screen.State.Recover();
```

장착/해제 pending은 원래 action/requestId/instanceId/expectedRevision을, 정비는 추가 slotId·recipeId/version/hash·expectedLevel을 고정한다. UI가 만든 승인은 **제출 전에** `contextChanged`로 알린다. 호출자가 이 문맥을 실제로 보존해야 앱 종료 뒤 복구할 수 있다. 콜백은 원래 승인 인수를 바꾸지 않고, 정상 반환 전에 보존을 완료해야 한다. 원장의 요청/프로필 불변 조건도 함께 적용한다.

`Recover()`는 같은 승인 인수를 원장의 멱등 API에 전달한다. 모델은 기존 영수증을 먼저 반환하며 과거 장착이나 차감을 다시 적용하지 않는다. IO 오류면 pending을 유지하고, 검증된 의미 충돌이면 최신 상태를 표시한 뒤 새 사용자 승인을 요구한다. 새 ID/revision으로 자동 승인하지 않는다. 미확인 동안 탭·장착·정비·출정 복귀를 잠그고 결과 확인만 제공한다. **새 잔액·최대 단계·성공 표시도 숨긴다.** 확인된 정비 영수증의0→1/4→1은 복구 성공 뒤 고정 하단에 표시한다.

`Dispose()`는 host 파괴용 강제 분리다. pending을 취소하거나 원장을 되돌리지 않는다. 강제 분리 전에 context를 보존하고 다음 진입에서 같은 프로필/계약/승인을 복구해야 한다. 프로필/계약이 다른 문맥은 생성 시 거절한다. 재조회 실패를 정상0/빈 목록으로 바꾸지 않는다. 최초 Attach에서 원장 자체를 읽을 수 없으면 호출자에게 예외를 반환하므로 호출자 오류 화면을 사용한다.

## 데이터·정상 흐름

| 화면 | 실제 원본/변경 |
| --- | --- |
| 확정 전/정산 | Eligible은 완료 확인만. `ConfirmDelivery`의 실제 영수증에서 최초/반복·equipmentQuantity·materialDelta·당시 before/after. 재열기/인벤토리 왕복은 지급0. |
| 인벤토리 | 최신 equipment/equippedHandInstanceId/handMaintenanceLevel/materialBalance. 소유품은 손 슬롯 하나이며 자동 장착/구 인벤토리 합치기 없음. |
| 장착·해제 | 실제 EquipHand/UnequipHand의 고유 승인·표시 revision. 소유·부품·손 단계는 보존. |
| 정비 미리보기/확인 | settings의 첫 비용/최대단계/HP보너스와 현재 Snapshot, ledger.MaintenanceRecipeHash. 명시 장착한 소유품만 최종 확정 가능. 미리보기/취소는 저장0. |
| 정비 성공/최대 | 실제 MaintainHand·MaintenanceReceipt. 부품4→1·손0→1을 같은 원장 거래로 확인. 최대에서는 추가 확정 버튼 없음. 현재 잔액1과 최초 지급 당시4는 별도 표시. |
| 획득처 | 최초 배달1회·반복 지급 없음. 새 파밍/재화/부위를 만들지 않음. |

현재 승인 원장에는 최초4 지급 후 정비 외 소비가 없으므로 **정상 +0/보유2 상태가 존재하지 않는다**. 화면에 부족량 계산/미장착·최대·오류 분기는 있지만 정상 부족 거래를 실행했다고 주장하지 않는다. 검수에서는 잔액2 단독 변조가 원장에서 거절되는 것을 확인했다. 다른 소비/부족 fixture를 구현하려고 원장을 변경하지 않았다.

## 실제 검증과 증거

실행: Windows, Unity6000.4.7f1, CODE-068 전용 최소 프로젝트 `evidence/CODE-068/Huntbound`. 새 합성 프로필의 실제 DeliveryProgressStore 파일, 원본 CODE-062/064 C#과 JsonUtility를 사용했다. 프레임은 실제 Time.frameCount 변화에 맞춰 검사했다. 입력은 **Button.clicked 콜백을 호출하는 합성 입력**이며 손가락/실기기 입력이 아니다.

- 최종 [결과](../../evidence/CODE-068/ui-final/result.json): **101 PASS**, 종료0. [Unity 로그](../../evidence/CODE-068/ui-final.log), [검증 소스 SHA256](../../evidence/CODE-068/verified-sources.json).
- 정적 인계 검사: 메타 누락0·신규 GUID 중복0·문서 링크 누락0·검증 소스 hash 불일치0·줄 끝 공백0. [아트 대조](../../evidence/CODE-068/art-links.json)는11/11 원본 바이트 일치를 확인했다.
- [실행기](../../evidence/CODE-068/Run-Isolated.ps1): `& evidence/CODE-068/Run-Isolated.ps1 -Suffix <새이름>`. 공유 에디터가 아닌 지정 projectPath에 숨김 별도 프로세스를 띄운다. 라이선스 IPC 때문에 최종 네이티브 실행은 샌드박스 밖에서 승인된 격리 프로젝트로 수행했다.
- [정산](../../evidence/CODE-068/ui-final/settlement-16x9.png), [장착 인벤토리](../../evidence/CODE-068/ui-final/inventory-equipped-16x9.png), [정비 확인](../../evidence/CODE-068/ui-final/maintenance-confirm-16x9.png), [미확인 요청](../../evidence/CODE-068/ui-final/maintenance-unknown-16x9.png), [성공20:9](../../evidence/CODE-068/ui-final/maintenance-success-20x9.png), [정산 복귀20:9](../../evidence/CODE-068/ui-final/settlement-return-20x9.png)를 직접 이미지로 확인했다. 최종 폴더에17장 있다.

| 실제 실행 조건 | 관찰 결과 |
| --- | --- |
| Eligible→완료→인벤토리 | 지급 전0, 최초 영수증 소인봉1·부품4·미장착, 실제 장착 승인으로만 손 장착 |
| 미장착 정비 열기/뒤로 | 확정 불가·안내 표시, 저장/차감0. 이후 명시 장착→정비 확인 가능 |
| 커밋 뒤 응답 오류 | 실제 원장1/+1이지만 UI는 미확인으로 잠김. 직렬화 사본으로 UI 재생성, 같은 requestId 복구 후 거래1개·잔액1·손+1 |
| 쓰기 전 오류 | 잔액4/+0 유지·같은 요청 잠금, 원래 승인 재시도 후1/+1 |
| 장착 응답 오류/재생성 | 같은 approvalId의 EquipmentReceipt를 확인, 장착 승인1회·추가 차감0 |
| 확인 중 외부 해제/revision 변경 | 오래된 정비 승인을 거절, 최신 상태로 재승인 안내·잔액4 유지 |
| 재료 탭→정산 왕복/반복 | 현재1과 역사0→4 구분. 완료 재요청 저장0, 새 run 반복 영수증 지급0 |
| 재조회 오류/빈 프로필 | 오류를0/미보유로 숨기지 않음. 재조회 후현재1 회복. 실제 빈 프로필에는 유령 장착 버튼 없음 |
| 두 화면비 | 전면 패널과 하단 버튼 중심이 패널 안, 버튼 높이64 이상 검사. 비용/역사 결과/미확인 상태를 캡처. 긴 설명은 본문 스크롤 사용 |

실제 OS 강제 종료·다중 프로세스 UI 경쟁·손 입력·모바일 컷아웃/글자 확대·제품 전투 적용은 미검증이다. UI 재생성과 JSON 사본 복구를 앱 재부팅 시험으로 부르지 않는다. 키보드 포커스/Tab/Escape는 구현돼 있으나 실제 장치 입력을 검증하지 않았다. isolated 전체 프로젝트에는 Unity Editor SearchDatabase 초기 인덱싱 예외가 로그에 남아 있다. UI 검증 오류나 C# 컴파일 오류로 합산하지 않았으며 ‘콘솔 전체 오류0’도 주장하지 않는다.

## 발견·수정·재검증 기록

1. 초기 격리 실행은 샌드박스 라이선스 IPC에서 정지했다. 자체 PID와 CODE-068 projectPath를 확인해 해당 프로세스만 종료한 후 격리 실행을 재시도했다. [초기 로그](../../evidence/CODE-068/ui-v1.log).
2. 초기 화면의 스타일/버튼 검사 실패: 분리한 UXML 루트의 스타일 연결을 명시했고, TextureImporter의 Texture2D shape를 지정했다. 이후에도 동명 UXML/USS Resources 조회에서 빈 스타일(m_Rules0)이 반환됐다. [진단](../../evidence/CODE-068/ui-v8/stylesheet-diagnostic.json)과 [실패 로그](../../evidence/CODE-068/ui-v8.log). USS를 `GrowthStyles`로 분리해 고유 Resources 경로로 조회한 뒤 [v9](../../evidence/CODE-068/ui-v9.log)에서91건 통과했다. GameView/실제 프레임 및 기존 프로젝트 방식의 테마 초기화도 검수 환경에 반영했다.
3. 이미지 검토에서 보조 버튼 대비와 성공 결과 위치를 보완했다. 성공 영수증을 고정 하단으로 옮기고 20:9 패널 기준을 맞췄다. 미확인 문맥을 재생성했을 때 최신 Snapshot을 성공처럼 먼저 보이지 않도록 별도 대기 본문을 사용했다. 최종101건과 위 캡처로 재확인했다.

## 다음 통합 작업

1. 제품의 완료/결과 경로에서 실제 ledger/settings/token 문맥을 이 Attach API에 연결하고, pending 문맥 저장 및 외부 게임 입력 차단·닫기 포커스 복귀를 배정한다. 타이틀/DeliveryView와 팩토리는 이번 카드에서 수정하지 않았다.
2. 다음 정식 출정에서 손 정비+3의 실제 피해 반영을 연결한다. 이 화면의 caller combat preview만으로 현재 전투 피해가 바뀌었다고 판단하지 않는다. 기존 배지·중앙 원장은 그대로 사용한다.
3. 실제 가로 모바일 터치/컷아웃·접근성/키보드 복귀와 제품 흐름을 검수한다. UI 호스트는 유효 크기/PanelSettings가 있어야 한다. APK 작업은 없다.

AI가 수행한 일은 독립 UI·조정기·검증기와 아트 연결, 격리 실행·이미지 검토·수정이다. 사용자/통합의 요구 범위와 이 구현 판단을 구분하며 사용자의 판단 이유나 물리 입력 결과를 추정하지 않았다. 공용 GAME/TASKS·다른 카드 변경 및 최종 완료 판정은 통합 담당에게 요청한다.
