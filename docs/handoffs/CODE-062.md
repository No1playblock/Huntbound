# CODE-062 첫 배달 보상·장착 원장 구현

## 결과

- 성장구현 Codex, 2026-11-20 KST. [작업 카드](../tasks/CODE-062.md)의 독립 C# 모듈과 검증을 작성했다. 요청 상태: **통합 대기**. 기준은 `D:/StealTheMove`, `develop` / `587bd3e` 위 기존 미커밋 변경이다.
- 초기 통합 지시에 따라 `bakery-first-delivery` / `REM_TUTORIAL_FIRST_DELIVERY`, 소인봉 1개·부품 **지급 4 / 첫 비용 3**, **손 슬롯 단일 단계** 계약을 사용한다. 이는 DES-059의 기존 ‘필요량만큼 지급/인스턴스 단계’ 제안을 대체하는 이번 배정 범위다. 다른 설계 문서는 수정하지 않았다.
- 실제 구현: Product 출정 등록 → 신뢰 어댑터의 자격 보고 → 명시 완료 원자 지급, 반복/동시 완료 중복 방지, 소인봉 인스턴스 보유, 명시 손 장착/해제·영수증, 프로필별 저장과 엄격한 원장 검증.
- 실제 차감·정비, 화면·튜토리얼 런타임·전투 효과는 연결하지 않았다. CODE-061·기존 배지/중앙/구 성장 원장·씬·APK는 수정하지 않았다.

## 변경 파일

| 신규 파일 | 용도 |
| --- | --- |
| `Huntbound/Assets/Scripts/Delivery/Growth/DeliveryGrowthSettings.cs` | 입력 카탈로그 검증. 지급량·비용·품목/부위/레시피·맵 버전의 단일 계약. |
| `Huntbound/Assets/Scripts/Delivery/Growth/InitialContract.json` | 초기 통합 데이터. 지급4와 비용3을 별도 필드로 제공하며 런타임 기본값으로 하드코딩하지 않는다. |
| `Huntbound/Assets/Scripts/Delivery/Growth/DeliveryGrowthLedger.cs` | 상태·영수증·소유/잔액·장착·파일 팩토리·원장 검증. |
| `Huntbound/Assets/Editor/Delivery/DeliveryGrowthLedgerVerify.cs` | 격리된 모델·오류 주입·CAS 경합·실제 임시 파일 검증 111건. |
| `Huntbound/Assets/Scripts/Delivery/Growth/Verification/Run-Headless.ps1` | .NET 10에서 같은 검사와 실제 입력 JSON을 실행하는 재현 도구. |
| 위 파일/폴더의 `.meta`, `Growth.meta` | 신규 GUID. 기존 메타를 변경하거나 재생성하지 않았다. |
| 이 인계서 | 계약·검증 한계·다음 연결 작업. |

실제 Assets의 C#/JSON을 검색해 후보 품목/부품/손/레시피 ID의 선행 제품 정의가 없음을 확인했다. `bakery-first-delivery`는 기존 `BakeryTutorialRegion.json`의 활동 ID와 같고 mapId는 `bakery-tutorial`을 사용한다. 검증용 기대값 외 제품 C#에는 지급4/비용3을 고정하지 않았다.

## 저장·지급 계약

- `new DeliveryGrowthLedger(store, settings, profileId)`는 입력 설정을 복제·검증하고 기존 저장을 읽기만 한다. `DeliveryGrowthLedger.ForProfile(profileId)`가 반환하는 기존 공용 파일 저장기의 경로는 `Application.persistentDataPath/DeliveryGrowth/v1/<profileId>.json`이다. 기존 `DeliveryProgressStore.cs`는 사용만 하며 수정하지 않았다.
- `InitialContract.json`은 이 카드 소유 폴더에 둔 명시 입력 TextAsset이다. Resources 아래가 아니므로 `Resources.Load` 기본 경로를 가정하지 않는다. 후속 통합에서 직렬화 TextAsset 참조 또는 담당 Resource로 등록해 `.text`를 `DeliveryGrowthSettings.Parse()`에 전달한다.
- 설정 전체와 hash를 Snapshot에 고정한다. 동일 프로필이라도 설정/버전이 바뀌면 자동 리셋/이전 없이 거절한다. 다음 설정/마이그레이션 카드가 호환을 명시해야 한다.
- 최초 지급은 프로필의 `firstGrantRunId`와 고정 completionId로 유일하다. 완료·장비·부품·영수증을 같은 Snapshot의 한 CompareExchange로 저장한다. 첫 소인봉 instanceId는 최초 지급 runId의 GUID를 사용해 재시도에서도 같은 인스턴스를 식별한다.
- 반복 완료는 새 run의 영수증만 남기고 장비/부품 delta는 0이다. Failed/Abandoned도 지급 0이며 최초 권리를 소모하지 않는다. 지급 후에도 장착은 빈 상태, 부품은4, 손 단계는0이다.
- 조회 결과는 저장에서 새로 읽거나 복제한 객체다. 반환 Snapshot/영수증을 수정해도 원장이 바뀌지 않는다. 역사 영수증의 before/after와 최신 잔액은 별개다.
- 현재 writer는 **정비 미지원**이다. `handMaintenanceLevel`만 유일한 슬롯 단계 필드로 두고 인스턴스에 단계를 중복 저장하지 않는다. `maintenanceTransactions`와 요청/단계/비용/잔액/레시피/확정revision 영수증 타입은 다음 카드의 거래 경계다. 현재는 단계0·거래목록 비어 있음만 허용하며, 임의로 단계1을 주입하면 거절한다. 다음 카드가 차감·단계·거래와 검증을 함께 확장해야 한다. 정비 후 저장을 이 구 writer로 읽으면 오류로 막아 덮어쓰기를 방지한다.

## 공개 API와 런타임 인계

```csharp
var settings = DeliveryGrowthSettings.Parse(initialContractTextAsset.text);
var ledger = new DeliveryGrowthLedger(DeliveryGrowthLedger.ForProfile(profileId), settings, profileId);
// 사용자 출정 확인 때 생성한 runId를 오류/재실행 재시도에서도 유지한다.
var token = ledger.BeginRun(runId, settings.activityId);
// 실제 최종 보스 제압·생존을 검증한 어댑터에서만 호출한다.
ledger.MarkEligible(token);
// 별도 배달 완료 확인 입력: 성공 반환 뒤에만 지급 결과/Delivered를 표시한다.
var reward = ledger.ConfirmDelivery(token);
// 아래는 인벤토리에서 명시적으로 승인한 별도 거래다.
var current = ledger.Snapshot;
var equip = ledger.EquipHand(approvalId, reward.instanceId, current.revision);
```

| API/상태 | 보장과 호출 측 의무 |
| --- | --- |
| `BeginRun` | 정확한 configured activity와 Product만 허용. 동일 run은 재등록 없이 같은 token. Verification은 원장을 바인딩하지 말아야 하며 등록 요청 자체를 거부한다. 실제 맵/모드 검증은 후속 신뢰 어댑터의 책임이다. |
| `MarkEligible` | Exploring→Eligible, 같은 자격 재보고는 무변경. 자격만으로 지급하지 않는다. 임의 버튼이 아니라 실제 최종 보스/생존 검증에서 호출한다. token은 안티치트 증명이 아니다. |
| `ConfirmDelivery` | Eligible→Completed. 동일 run 재확정은 기존 영수증. 다른 run의 경쟁은 CAS 실패 후 같은 token 재조회·재시도로 최초1회/반복0을 결정한다. |
| `EndRun` | Exploring의 Failed/Abandoned만 종결. 같은 종결 재조회는 무변경, 종결 변경은 거절. Eligible은 포기/새 run으로 우회하지 말고 완료 확인을 해결한다. |
| `Receipt(token)` | 실제 확정 여부 읽기. 저장 후 응답 오류면 같은 token으로 먼저 조회하고 기존 결과를 사용한다. |
| `EquipHand` / `UnequipHand` | 고유 approvalId·instanceId·expectedRevision. 소유한 인스턴스만 장착, 빈 슬롯은 별도 해제 API. 현재와 같은 상태의 새 거래는 거절. 부품/정비 단계 변화0. |
| `EquipmentReceipt(requestId)` | 동일 승인 재시도는 같은 영수증 반환. 같은 ID에 다른 대상/revision은 거절. 과거 장착 영수증을 다시 조회해도 이후 해제를 되돌리지 않는다. |

앱 재실행에는 `Snapshot.runs`를 읽어 Eligible을 명시 완료 확인 대상으로 제공한다. token 복구는 `new DeliveryGrowthToken(snapshot.profileId, run.runId, snapshot.contractHash)`로 같은 문맥을 사용한다. Exploring 중단을 포기로 정리할 때는 그 token으로 `EndRun(...Abandoned)`를 호출한다. 생성자/조회가 자동 복구하거나 지급하지 않는다.

IO 오류는 미처리 보장이 아니다. 쓰기 후 오류도 가능하므로 결과 불명확 중 새 출정/새 승인·강화를 막고 같은 요청을 재조회한다. 오래된 expectedRevision의 승인은 자동으로 새 revision에 대입하지 않는다. 모델은 손상·외부 프로필·알 수 없는 스키마·원장/보유/잔액/장착 불일치를 거절하고 파일을 덮어쓰지 않는다. 백업만 남은 기존 파일도 신규 프로필로 취급하지 않는다.

## 독립 검증 결과

실행 환경: Windows PowerShell, .NET SDK 10.0.300. 저장의 해시·파일 교체·CAS는 **실제 `DeliveryProgressStore.cs`**를 링크했다. Unity `JsonUtility`와 `Application`만 임시 harness에서 System.Text.Json 필드 직렬화/임시 경로로 대체했다. 이는 Unity 원생 직렬화·에디터 컴파일·플레이 검증과 다르다.

재현 명령:

```powershell
& 'D:/StealTheMove/Huntbound/Assets/Scripts/Delivery/Growth/Verification/Run-Headless.ps1'
```

최종 실행 출력: **`DELIVERY GROWTH LEDGER 111 PASS`**.

정적 검사: 담당 텍스트의 줄 끝 공백0, 인계 상대 링크 누락0, 신규 메타7개의 Assets 내 GUID 중복0을 확인했다. 이는 Unity 임포트 실행 검증은 아니다.

| 실행한 범주 | 실제 결과 |
| --- | --- |
| 신규 기본값/설정 | 빈 조회 쓰기0, 입력 JSON의 초기 ID·4/3 확인, 지급량7로 바꾼 별도 설정에서도 실제7 지급. 비용을 지급량으로 사용하지 않음. |
| 최초/반복/부적격 | 첫 보상 장비1·부품4·미장착, 같은 run/다른 run 반복0, 무자격/외부/검수 거절, 실패/포기0. |
| 저장/경쟁 | 쓰기 전·커밋 후·readback 오류, 등록/자격 응답 오류 복구, 두 writer의 서로 다른 run을 결정적으로 교차시킨 CAS 경합. 최초 지급1회. |
| 장착 | 미소유/빈/음수·오래된 승인 거절, 명시 장착·해제, 동일 요청 멱등, 요청 신원 변경 거절, 과거 영수증 재적용0, 응답 오류 복구. |
| 손상 검증 | 외부 프로필·설정 변경, 스키마·수량·소유·레시피·단계·이력·revision 변조를 거절하고 원본 보존. |
| 실제 임시 파일 | 해시 봉투·원자 파일 교체, 재생성 ledger의 재조회, 영수증 재조회 바이트 불변, 오래된 CAS 거절, 별도 프로필/주변 파일 보존, 손상/백업만 남은 파일 보호. |

최종 harness 및 `verification.log`의 실제 생성 위치:

`C:/Users/JG_HAN/AppData/Local/Packages/openai.codex_2p2nqsd0c76g0/AC/#!sandbox.{ed1c19c2-cae8-42bd-973a-466a9844e73e}/Temp/CODE062-headless-1bff62a36e9e4f10b799816d83180a31/`

이 임시 로그는 영구 증거 경로가 아니다. 담당 수정 범위에 evidence 폴더가 없어 별도 영구 로그 파일은 추가하지 않았다. 후속 통합 검증에서 위 명령 또는 Editor 검증기의 출력과 실제 플레이 증거를 담당 evidence 범위에 보존한다. 검사기는 GUID 임시 디렉터리의 합성 파일만 만들고 정리하며 실사용 프로필은 열지 않는다.

## 한계·통합 담당의 다음 작업

1. **Unity 원생 검사:** 공유 에디터를 조작하지 않았다. 통합이 소유권을 확보한 뒤 `Tools/Delivery/Verify Growth Ledger (isolated)` 또는 `DeliveryGrowthLedgerVerify.Run()`을 실행한다. 같은 초기 JSON과 임시 파일 검사를 Unity JsonUtility로 수행하며 성공 여부를 기록한다.
2. **튜토리얼 연결:** 3방 런타임의 실제 activity/map/보스·생존을 검증한 뒤 위 API를 연결한다. 완료 버튼의 메모리 Delivered를 영구 지급 증거로 쓰지 않는다. CODE-061의 피격 런타임은 이 카드에서 수정하지 않았다.
3. **UI:** 실제 reward instanceId와 Snapshot의 최신 잔액/장착을 결과·인벤토리에 연결한다. 배지의 최근 완료/받은 배지 비교 데이터는 기존 원장에서 계속 읽는다. 새 성장 API는 기존 배지·중앙·PlayerPrefs 참조가 없다.
4. **다음 정비 카드:** 같은 원장에서 손 단계0→1·부품4→1·고유 정비 영수증을 한 거래로 확장한다. 소유·손 장착·recipe/revision을 재검증하고 이전 writer 제한을 유지한다. 현재 타입에 실제 정비 성공을 저장하는 API는 없다.
5. **남은 검증:** 실제 다중 프로세스 동시 실행/전원 차단, 모바일 터치, Unity 컴파일·원생 직렬화, 튜토리얼 완료→보상→인벤토리→다음 전투의 연속 플레이는 미검증이다. deterministic CAS 경합을 실제 다중 프로세스 시험으로 보고하지 않는다. 빌드/APK 작업 없음.

AI가 수행한 일은 신규 모델/데이터/검사 코드 작성과 위 독립 실행이다. 사용자의 초기4/3·손 슬롯 지시와 AI의 구체적 API·검증 설계를 구분한다. 기존 게임 지급 버그를 플레이로 재현·수정한 작업은 아니며, 통합의 세부 채택/플레이 판정은 아직 없다. 최종 완료 및 GAME/TASKS 갱신은 통합 담당에게 요청한다.
