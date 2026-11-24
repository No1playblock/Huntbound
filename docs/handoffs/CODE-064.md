# CODE-064 첫 소인봉 정비 거래

## 결과

- 강화시스템 Codex, 2026-11-20 KST. [CODE-064 카드](../tasks/CODE-064.md)에 따른 **통합 대기 · 원장 작성권 반환**이다. 기준은 `D:/StealTheMove`, develop / HEAD `587bd3e` 위 기존 미커밋 작업본이다. 프로젝트·코딩·RPG 강화/코딩 검수 지침·AI_VERIFICATION_GUIDE와 [CODE-062 인계](CODE-062.md)를 읽고 기존 작업을 보존했다.
- 구현은 **소유한 소인봉의 명시 손 장착 → 첫 정비 승인 → 부품4→1·손단계0→1·영수증을 한 CAS 저장**이다. 기존 최초 지급·장착·해제·반복 완료도 정비 후 잔액과 함께 검증한다. 장착/해제는 손 단계를 지우거나 비용을 다시 쓰지 않는다.
- 실제 검증은 .NET10 모델/파일 검사 총 **195 PASS**(기존111 + 신규84)다. Unity 네이티브 직렬화·컴파일·Play·피해 변화·화면·제품 저장 연결·사용자 실제 프로필·APK는 **미실행**이다. 공유 에디터/씬·배지/중앙/구 성장 원장·타 담당 파일은 수정하지 않았다. 중지된 자동화도 재개하지 않았다.

## 변경 파일

| 파일 | 변경 |
| --- | --- |
| [DeliveryGrowthLedger.cs](../../Huntbound/Assets/Scripts/Delivery/Growth/DeliveryGrowthLedger.cs) | MaintainHand·MaintenanceReceipt, 승인/레시피내용 확인, 원자적 차감/단계/영수증, 시점별 재료/장착 이력 검증 |
| [DeliveryGrowthSettings.cs](../../Huntbound/Assets/Scripts/Delivery/Growth/DeliveryGrowthSettings.cs) | 기존 지급 계약 JSON 형상 보존, 정비 레시피 내용 hash, 편집 가능한 HP보너스 |
| [InitialContract.json](../../Huntbound/Assets/Scripts/Delivery/Growth/InitialContract.json) | 같은 첫recipe의 firstMaintenanceHpBonus=3 추가. 지급4·비용3·최대단계1 유지 |
| [Run-Headless.ps1](../../Huntbound/Assets/Scripts/Delivery/Growth/Verification/Run-Headless.ps1) | 기존 검사와 신규 검사 함께 실행, 영속 증거 경로 지정 옵션 |
| [DeliveryGrowthMaintenanceVerify.cs](../../Huntbound/Assets/Editor/Delivery/DeliveryGrowthMaintenanceVerify.cs) 및 신규.meta | 독립 모델·주입 오류·경합·파일 검증. 기존 검증 파일은 수정하지 않음 |
| [검증 소스 해시](../../evidence/CODE-064/verified-sources.json), CODE-064 증거 폴더, 이 문서 | 실행 근거와 연결 계약 |

기존 `.meta`와 GUID는 유지했다. 신규 검증 스크립트의 메타만 추가했다. 소스 수정/JSON은 기존 카드 소유 폴더 안이며 실행 증거는 공통 기록 지침에 따라 `evidence/CODE-064/`에 남겼다.

## 공개 API와 호출 계약

```csharp
var settings = DeliveryGrowthSettings.Parse(initialContractTextAsset.text);
var ledger = new DeliveryGrowthLedger(store, settings, profileId);
var preview = ledger.Snapshot; // 최신 재료/장착/손단계/revision
var approvedRecipeHash = ledger.MaintenanceRecipeHash;
// UI는 같은 settings의 비용/최대단계/HP보너스를 미리보기로 표시한다.
// 아래 값은 사용자 확인 시 함께 고정해, 결과 불명 재시도에도 그대로 사용한다.
var receipt = ledger.MaintainHand(
    requestId, preview.equippedHandInstanceId, settings.slotId,
    settings.recipeId, settings.recipeVersion, preview.handMaintenanceLevel,
    preview.revision, approvedRecipeHash);
// 오류 후 같은 프로필에서 재로드한 뒤:
var saved = ledger.MaintenanceReceipt(requestId);
// saved가 없고 미반영이 확인됐으면 원래의 모든 승인 인수로 재시도한다.
```

- 빈 requestId, 미소유/미장착/다른instance·slot·recipe/version/hash, 바뀐 expectedLevel/revision, 이미 최대단계는 거절하며 저장0이다. 비용·최대단계·피해보너스는 settings의 같은 recipe에서 읽는다. HP보너스0인 기존 카탈로그는 지급/장착 읽기는 가능하지만 정비 확정은 불가다.
- 같은 요청의 확정 영수증을 **현재 단계/장착 검사보다 먼저** 읽는다. 동일한 instance/slot/recipe/version/hash/expectedLevel/revision이면 기존 결과를 반환하고 새 저장/차감0이다. 같은 요청ID의 인수를 바꾸면 거절한다. 장착 승인ID와 정비 승인ID를 서로 재사용하지 못하게 했다.
- 유지비 차감·손단계·영수증은 한 Snapshot의 한 CompareExchange로 확정한다. UI 잠금 외에 모델 CAS로도 한 건만 반영한다. 다른ID 연타는 단계/revision 검사로 거절하며 CAS 경쟁의 진 요청은 자동 재승인하지 않는다.
- 저장 전 오류는 동일 승인으로 재시도한다. 반영 후 응답 오류/readback 오류는 재로드·MaintenanceReceipt로 성공을 확인한다. 알 수 없는 상태에서 새 요청ID·자동 환불·새 출정으로 우회하지 않는다. UI가 처리 중 입력/프로필 이동/출정을 막는 것은 후속 화면 책임이다.
- 이 API는 **신뢰된 타이틀/거점 어댑터의 명시 승인용**이다. 원장 자체는 현재 플레이 화면/전투 상태를 알지 못하므로 호출만으로 거점 인증이 되지 않는다. 후속 연결 담당이 전투 중 호출을 차단해야 한다. 자동 정비·자동 장착·무료 선택권 소비는 구현하지 않았다.
- 반환 영수증은 별도 역직렬화 사본이다. 당시 cost/잔액전후/단계전후/hpBonus와 현재 Snapshot을 구분한다. 과거 영수증 조회로 이후 해제를 되돌리거나 첫 지급 당시 잔액4를 현재1에 덮어쓰지 않는다.

## 기존 저장과 설정 hash 호환

기존 CODE-062의 payout `contractJson/contractHash`는 기존 필드와 **같은 선언 순서의 명시 DTO**로 생성한다. 새 firstMaintenanceHpBonus는 이 과거 계약에 넣지 않는다. 지급4·비용3·recipeVersion·최대단계 등 기존 필드는 그대로 hash에 포함되므로 변경하면 이전처럼 호환 오류로 거절한다. 소유·지급·장착 영수증과 기존 프로필 경로를 재발급/초기화하지 않는다.

정비는 별도 `MaintenanceRecipeHash`에 recipe/slot/equipment/material ID·version·비용·최대단계·HP보너스를 묶는다. 미리보기 이후 같은 version의 내용만 바꿔도 예전 hash 승인은 거절된다. 새 정비 영수증에 hash와 HP보너스를 저장해 현재 카탈로그와 대조한다. 정비 후 이 내용을 변경하면 명시 마이그레이션 없이 읽기를 막으며 임의로 최신 효과를 덮어쓰지 않는다.

원장 검증은 첫 지급 한 번과 비용 한 번, 단계1과 거래1개, 영수증 직전의 실제 장착, 시점별 반복 완료 잔액, 모든 committedRevision의 유일/연속성을 대조한다. 정비 뒤 반복 보상0 영수증은1→1을 기록하고 최초 지급 영수증은0→4 그대로 남는다. naked 단계1·잔액 변조·null/중복 거래·다른 레시피·지급 전 정비 등은 오류로 거절하고 저장을 덮어쓰지 않는다.

구 CODE-062 writer는 정비 단계1 저장을 지원하지 않고 이미 fail-closed 검사를 가지고 있다. 새 거래 후 과거 writer와 혼용하거나 신형 필드를 버리는 재저장은 지원하지 않는다. 실제 이전 Unity 바이너리로 round-trip한 결과를 주장하지 않는다.

## 실제 검증과 근거

실행 명령:

```powershell
& Huntbound/Assets/Scripts/Delivery/Growth/Verification/Run-Headless.ps1 -OutputRoot D:/StealTheMove/evidence/CODE-064
```

최종 [실행 로그](../../evidence/CODE-064/growth-headless-f5ed69ee69bb4b6c87ba3e938c1fa372/verification.log), [재현 프로젝트](../../evidence/CODE-064/growth-headless-f5ed69ee69bb4b6c87ba3e938c1fa372/Verify.csproj), [직렬화 대체 shim](../../evidence/CODE-064/growth-headless-f5ed69ee69bb4b6c87ba3e938c1fa372/Program.cs), [검증 소스 SHA256](../../evidence/CODE-064/verified-sources.json)을 남겼다. .NET JsonUtility 대체는 System.Text.Json의 공개 필드 직렬화이며 Unity 네이티브와 동일하다고 보장하지 않는다.

| 실행 검사 | 결과/범위 |
| --- | --- |
| 수정 전 CODE-062 검사 | 111 PASS. 이후 동일 원본 검사 파일을 수정 없이 실행 |
| 최종 기존 지급/장착·오류/파일 회귀 | 111 PASS |
| 첫 정비·재요청·변경 인수·타입 간 ID충돌·미장착·원장 변조·CAS·DTO 사본 | 신규84 PASS에 포함 |
| 반영 전/후·readback 오류, 같은 요청 재로드/재시도 | 각각 거래1개·부품1·손단계1 |
| 데이터 조정 | 지급7/비용5/보너스8 fixture에서 잔액2·보너스8. 제품 JSON은4/3/3 유지 |
| 계약 호환 | CODE-062 필드 형상의 JSON/hash 일치·0단계 payload 읽기. 저장 재초기화 없음 |
| 실제 파일 I/O | 신규 전용 임시경로에서 저장·새 객체 재읽기·재확정 무변경·stale CAS 거절. 실사용자 파일/OS 전원 차단 아님 |

부족 경계는 과장하지 않는다. 현재 유효 원장은 최초4개를 받고 정비 외 소비가 없으므로 정상 `+0·보유2` 상태가 만들어지지 않는다. 잔액2를 단독 주입하면 거래에 앞서 원장 변조로 거절하며 비용 차감0이다. 성공 뒤 잔액1의 재요청은 최대단계로 차단된다. 임의 지갑 fixture를 정상 사용자 흐름으로 보고하지 않았다. 향후 다른 소비가 들어오면 그 원장을 반영한 정상 부족 검수를 추가해야 한다.

## 도구 오류와 미검증 사항

이전 호출의 임시 백업을 다음 호출에서 재사용한 별도 구 writer 비교 하네스는 격리 임시 경로가 사라져 소스를 포함하지 못하고 컴파일 오류로 종료했다. 제품 런타임 버그가 아니다. 이후 Run-Headless에 영속 OutputRoot를 추가해 위 최종 로그를 작업별 증거 폴더에 보존했다. 임시 백업을 사용한 ‘구 writer 실제 실행’은 성공 근거에서 제외했다. 호환 주장은 명시 DTO의 기존 JSON 형상/hash 검사와 기존111건 회귀 수준이다.

공유 Unity 에디터 실행은 카드에 따라 통합 담당에게 남긴다. 신규 검증 메뉴 `Tools > Delivery > Verify Growth Maintenance (isolated)`와 기존 Growth Ledger 검사를 네이티브 JsonUtility로 실행해야 한다. .NET195건 통과를 Unity 컴파일/직렬화·Play 성공이나 실제 피해12→15 검증으로 바꾸지 않는다.

## 통합 담당이 할 일·다음 작업

1. 담당 Growth 파일과 신규 검증 스크립트/meta를 인수하고 Unity 네이티브 검사 및 기존 지급/장착 회귀를 실행한다. 기존 메타를 유지한다. TASKS 완료 판정은 통합이 수행한다.
2. 후속 정비 화면은 같은 settings와 Snapshot으로 보유/필요/잔량·현재/다음 단계·recipeHash를 표시하고 사용자 승인에서 위 인수를 고정한다. 부품 부족·미장착·결과 불명과 단순 취소를 구분한다.
3. 후속 전투 연결은 새 정식 출정에서 확인된 장착+손단계/정비 영수증을 읽고 HP보너스를 한 번만 반영한다. 현재는 **저장만 구현**했으며 실제 기본 공격·가드/재발송·흡수 창을 수정하지 않았다.
4. 신규 제품 저장/튜토리얼 완료 연결은 별도 카드다. 배지/중앙/옛 저장을 이 원장에 복사하지 않는다. 자동화·새 부위·+2·확률 실패·APK는 추가하지 않는다.
