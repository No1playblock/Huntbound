# CODE-081 독립 다재료 성장 원장 형식·거래 검증

## 결과

- 성장구현 Codex, 2026-11-20 KST. [작업 카드](../tasks/CODE-081.md)에 따른 **통합 대기**다. 기준 `D:/StealTheMove`, `develop` / `587bd3e` 위 기존 미커밋 작업을 보존했다.
- 신규 **schemaVersion=2** 모듈을 작성했다. 품목별 단일 잔액, 고정 출정 등급/계약, 장비 등급·희귀도·슬롯 정비 분리, 다중 재료 지급/소비, 원자 CAS와 중복 영수증·과거 이력 재계산 검증을 구현했다.
- **순수 .NET116건 / 격리 Unity116건 각각 통과**, 두 프로세스 종료0. 같은116개 조건을 두 환경에서 실행한 결과이며232개의 서로 다른 테스트라고 합산하지 않는다.
- 현재 제품으로 연결하지 않았다. 구 Ledger/Resources/UI·제품 프로필·최초 지급·실제 장별 게이트·CODE-079/080·공유 에디터·APK는 수정/사용하지 않았다. 배지나 구 데이터를 신규 장비로 변환하는 API도 없다.

## 신규 파일

| 경로 | 역할 |
| --- | --- |
| `Huntbound/Assets/Scripts/Delivery/GrowthLedgerV2/DeliveryGrowthV2Catalog.cs` | 외부 입력 ID·등급·희귀도·출정/recipe 버전·재료 행 검증, 사본/hash |
| `.../DeliveryGrowthV2Records.cs` | 주입 저장소 인터페이스, Snapshot/run/token/재료 변화/장비/슬롯/영수증 DTO |
| `.../DeliveryGrowthLedgerV2.cs` | 조회·출정·자격·정산·비용 거래·멱등 조회·순서 있는 원장 재계산 검증 |
| `Huntbound/Assets/Editor/Delivery/DeliveryGrowthLedgerV2Verify.cs` | 같은 테스트 카탈로그를 사용하는 독립 검사와 격리 batch 진입 |
| 위 신규 폴더/파일의 `.meta` | 신규 GUID5개. 기존 메타는 변경하지 않음 |
| `evidence/CODE-081/` | 테스트 카탈로그, 두 실행기, 재현 프로젝트·로그·검증 소스 hash |
| 이 인계서 | 공개 계약과 확인 수준·후속 범위 |

## 형식과 검증 경계

`IDeliveryGrowthV2Store`는 `Read()`와 `CompareExchange(expected,replacement)`만 받는다. **파일 경로/ForProfile/Current/Resources 기본 카탈로그가 없다.** 제품 저장 라우팅·구 writer 차단·파일 백엔드·마이그레이션은 후속이다. 이번 검사의 저장소는 격리 메모리 문자열 CAS이며 실제 사용자 파일/디스크 원자 교체 검사가 아니다.

| 항목 | 구현한 계약 |
| --- | --- |
| Snapshot | schema2, 지정 profileId/catalogId, revision, runs/receipts/balances/equipment/slots. 실제 부재(null)만 새 읽기 기본값이며 생성/조회 쓰기0 |
| 단일 잔액 | 등록된 itemId별 한 행. 이력에 등장한 품목을 ID 정렬로 저장하고 정확한0 잔액도 보존. 미등록 품목을 정상0 지갑처럼 조회하지 않음 |
| 출정 | runId와 contractId/version/tier, 전체 고정 contractJson/hash, 시작/자격 revision·종결 영수증 참조 |
| 장비 | instanceId/definitionId/slotId/tier/rarityId/획득 영수증. 인스턴스 ID는 profile+run+contract+행 위치로 결정되어 같은 정산에 고정 |
| 정비 | 별도 slotId/level. recipe의 from/to와 재료 벡터로 거래하며 장비 tier/rarity를 바꾸지 않음. 실제 장착/전투 효과는 미구현 |
| 영수증 | 고유 ID·종류·원인 run/계약 또는 recipe·expected revision/단계·각 재료 before/delta/after·장비/단계 결과·확정 revision |

잔액·장비·슬롯 단계는 별도의 진실로 신뢰하지 않는다. 생성/조회/저장 때 시작→자격→정산/recipe 이벤트를 revision 순으로 다시 적용해 모든 영수증과 현재 projection을 대조한다. 시작 당시 게이트가 충족됐는지도 그 시점의 완료 기록으로 확인한다. 나중에 해금됐다는 이유로 먼저 시작한 고등급 출정을 정당화하지 않는다. 이벤트 revision은 유일하고 연속이어야 한다.

재료 중복 행·음수/변조 잔액·장비/희귀도/단계 변경·중복 인스턴스·중복 영수증·오래된 승인·미지 스키마/프로필/카탈로그·깨진 계약 hash를 거절한다. 거절 시 저장을 리셋/덮어쓰지 않는다. 리스트 projection은 Serializable 래퍼 안에서 직렬화해 Unity JsonUtility의 최상위 List 직렬화 제약에 의존하지 않는다.

## 외부 카탈로그와 버전

- 실제 지급량·비용·게이트·등급/희귀도는 **카탈로그 인수만** 사용한다. 검수 [test-catalog.json](../../evidence/CODE-081/test-catalog.json)은 `TEST_*` ID만 사용하며 제품의1-1/2-1/3-1, 부품4/첫 비용3, 최초 소인봉 또는 확률표를 등록하지 않는다.
- 계약은 명시한 tier와 같은 tier의 장비만 지급한다. 희귀도는 명시 입력이며 추첨/확률 알고리즘은 없다. 테스트는1/2등급과 TEST_COMMON/TEST_RARE를 사용한다.
- 현재 카탈로그는 과거 run/거래가 쓴 **변경되지 않은 id+version**을 보유해야 한다. 새 버전을 추가할 수 있지만 같은 버전의 행 순서·비용·보상 내용을 바꾸거나 archive를 없애면 해당 저장 읽기를 막는다. 자동 최신 계약 적용/보상 재계산/마이그레이션은 없다.
- profile당 claimKey는 입력 카탈로그의 선택 규칙이다. 비어 있으면 유효 새 run마다 지급, 있으면 같은 key의 최초 완료만 지급한다. 이 기능이 기존 첫 지급을 읽거나 복사하는 것은 아니다.
- prototype recipe는 소유 인스턴스·정의/슬롯·현재 단계·revision·동일 승인 hash만 확인한다. **거점·장착 상태·실제 Product/최종 보스·입력 승인 인증은 모른다.** 후속 신뢰 어댑터에서 보장해야 한다. 테스트의 다음 단계 recipe는 테스트 데이터일 뿐 현재 제품 손+2를 여는 기능이 아니다.

## 공개 API 예시와 오류 복구

```csharp
// store/catalog/profile은 명시적으로 제공한 격리 입력이다.
var ledger = new DeliveryGrowthLedgerV2(store, testCatalog, testProfileId);
bool allowed = ledger.CanEnter(contractId, version, selectedTier);
var token = ledger.BeginRun(runId, contractId, version, selectedTier);
ledger.MarkEligible(token); // 신뢰 어댑터가 실제 조건을 확인한 뒤에만 보고
var reward = ledger.Complete(token);

var current = ledger.Snapshot;
string approvedHash = ledger.RecipeHash(recipeId, recipeVersion);
var result = ledger.ApplyRecipe(requestId, ownedInstanceId, recipeId, recipeVersion,
    expectedSlotLevel, current.revision, approvedHash);
// 결과 불명확: 새 ID를 만들지 않고 원래 operation의 영수증부터 조회
var saved = ledger.Receipt(requestId); // 정산 영수증 ID는 runId
```

- BeginRun은 잘못 선택한 tier와 잠긴 입력 계약을 저장 전에 거절한다. 같은 run 재등록은 같은 고정 token이고, 다른 계약으로 재사용할 수 없다.
- Eligible은 보상0이다. Complete의 첫 성공에서 모든 재료·장비·완료/claim·영수증을 한 Snapshot/CAS로 저장한다. 같은 run 성공 재조회는 새 쓰기0이다.
- EndRun은 Exploring의 Failed/Abandoned만 허용하며 이번 보상0이다. Eligible은 완료 결과를 먼저 해결해야 한다. 종결된 run을 다른 종결로 바꾸지 않는다.
- ApplyRecipe는 소유 대상/recipe/expectedLevel/revision/hash를 고정한다. 같은 ID의 같은 승인은 현재 단계 검사보다 먼저 과거 영수증으로 반환하고 추가 차감0이다. 다른 인수 또는 run/정산 ID와의 충돌은 거절한다. 의미 충돌을 새 revision으로 자동 재승인하지 않는다.
- 두 재료 중 두 번째 부족이나 정수 overflow가 나도 첫 번째 변화가 저장되지 않는다. 변경은 지역 계산 후 한 CAS로만 기록한다.
- IO 예외는 미반영 보장이 아니다. 쓰기 전/후/readback 오류 모두 원래 run/request로 재조회·재시도한다. 메모리 CAS 검사에서 커밋 뒤 오류에도 지급/비용1회임을 확인했다. UI 입력 잠금·문맥 영속 보존·제품 재실행 복구 연결은 후속이다.
- Snapshot/영수증은 저장에서 새로 읽거나 복제한 DTO다. 조회 객체를 수정해도 원장에 저장되지 않는다. 일반 소비자가 쓸 수 있는 무검증 Save/임의 잔액 수정 API는 없다.

## 실행한 검사

| 조건 | 실제 결과 |
| --- | --- |
| 새 형식 읽기 | schema2의 빈 Snapshot/0 잔액, 생성·조회 쓰기0. synthetic schema1·외부 프로필·미지 형식 거절 |
| 고정 등급/게이트 | TEST_GATE 전2등급 등록 차단. 1등급 run 시작→다른 run에서 TEST_GATE 완료→원래 run 정산은 여전히1등급·9/6·common. 새2등급 run만14/8·rare |
| 다재료 지급 | TEST_B 완료로 TEST_PART9·TEST_FABRIC6과 장비1개가 같은 영수증/commit에 반영 |
| 다재료 비용 | TEST recipe로3/2 차감해6/4·슬롯+1. 장비 tier1/rarity 유지. 별도 테스트 recipe로 정확한0/0 잔액도 검증 |
| 부족/overflow | 첫 재료 충분·두 번째 부족에서 양쪽 원본 불변. int 한계 지급 overflow에서 영수증/잔액 wrap 없이 거절 |
| 중복/경합 | 같은 run/recipe 영수증 재조회 쓰기0, 서로 다른 run의 같은 claim은 지급1회. 다른 recipe request 경합은 비용 벡터1회·진 요청 자동 승인0 |
| 오류 복구 | 정산/recipe 각각 쓰기 전·반영 후 응답·readback 오류를 주입. 같은 요청 재로드/재시도로 각 한 거래 |
| 이력/변조 | 음수/증가 잔액·중복 material 행·변조 delta/단계·tier/rarity·중복 receipt/instance·revision 공백 거절, 원본 문자열/쓰기0 유지 |
| 시작 시점 자격 | 현재는 해금됐어도 게이트 전의 run을 고등급 계약으로 위조한 입력을 거절 |

실행 증거:

- .NET10: [로그](../../evidence/CODE-081/headless-9dbfae781fc34904b59edb6686db9ceb/verification.txt), [재현 프로젝트](../../evidence/CODE-081/headless-9dbfae781fc34904b59edb6686db9ceb/Verify.csproj), [JsonUtility 대체 shim](../../evidence/CODE-081/headless-9dbfae781fc34904b59edb6686db9ceb/Program.cs). 공개 필드 System.Text.Json 대체로 실행했으며 네이티브와 같은 환경이라고 보지 않는다.
- 격리 Unity6000.4.7f1: [네이티브 결과](../../evidence/CODE-081/unity/verification.txt), [전체 로그](../../evidence/CODE-081/unity.log). `-batchmode -nographics -quit`으로 순수 C#과 네이티브 JsonUtility를 실행했다. Play/씬/렌더/실기기 검증은 아니다.
- [검증 소스 SHA256](../../evidence/CODE-081/verified-sources.json). 각 실행은 원본 신규 소스를 링크/복제했고 기존 Ledger를 빌드 입력에 넣지 않았다.
- 정적 인계 검사: 메타 누락0·신규 GUID 중복0·문서 링크 누락0·줄 끝 공백0. 현재 소스와 검증 hash, 네이티브 복제본의 source hash 불일치도 각각0이다.

재현: `& evidence/CODE-081/Run-Headless.ps1`, `& evidence/CODE-081/Run-Unity.ps1`. 두 실행기와 테스트 입력은 지정 evidence 폴더만 사용한다. native RunBatch는 CODE-081 격리 projectPath가 아니면 거절한다. 샌드박스 라이선스 IPC 제한을 피하기 위해 승인된 별도 격리 Editor 프로세스로 실행했으며 공유 Editor는 조작하지 않았다.

## 한계와 다음 통합 작업

- **미구현/미검증:** 제품 파일 저장/라우팅·디스크 원자 교체/전원 차단, 실제 다중 프로세스 경쟁, 기존 v1 reader/writer 차단·마이그레이션, 실제 최초 지급/장별 게이트·희귀도 확률·장착·거점 승인·게임/전투/UI. CAS 경합은 결정적인 메모리 interleave이며 실제 프로세스 동시 실행이라고 보고하지 않는다.
- 이력 전체를 재계산하는 정확성 우선 prototype이다. 큰 저장/장기 플레이의 크기·성능·압축/정리 정책은 측정하지 않았다. archive를 임의 삭제하면 읽을 수 없으므로 보관/명시 이전 정책이 후속으로 필요하다.
- **다음 우선순위:** DES-063의 미확정 게이트/재료량을 제품 기본값으로 넣기 전에, 신규 스키마의 저장 어댑터·구 writer 차단·명시 프로필 전환을 별도 카드로 배정한다. 첫 지급/배지 역사 데이터의 자동 변환은 하지 않는다. 이후 승인된 한 활동의 Product 완료→다재료 정산을 연결한다.

AI가 신규 모델·카탈로그/DTO·검사·실행기를 작성하고 위 검사를 실행했다. 사용자 지시는 독립 모듈/테스트 카탈로그 및 기존 제품 분리이며, TEST 수치·API/재계산 방식은 구현 판단이다. 제품 성장이 바뀌었다거나 사용자가 새 수치를 승인했다고 기록하지 않는다. 새 게임 버그를 재현·수정한 보고가 아니며 공용 GAME/TASKS와 최종 완료 판정은 통합 담당에게 남긴다.
