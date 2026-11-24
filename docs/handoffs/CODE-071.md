# CODE-071 첫 배달 세션과 성장 원장 브리지

## 결과와 범위

- 강화시스템 Codex, 2026-11-20 KST. [작업 카드](../tasks/CODE-071.md)에 따라 **통합 대기 · 신규 모듈 작성권 반환**을 요청한다. 기준은 `D:/StealTheMove`, `develop` / HEAD `587bd3e` 위 현재 미커밋 작업본이다.
- [CODE-062](CODE-062.md)/[CODE-064](CODE-064.md) 원장과 [CODE-065](CODE-065.md) 세션을 주입으로 연결했다. 시작 등록·실제 패배·명시 포기·최종 제압 자격·명시 완료 저장·동일 요청 복구·앱 중단 상태 정리와 다음 출정용 장비 스냅샷을 제공한다.
- 기존 원장·세션·Run/Config·타이틀·View·CODE-067/068·공유 씬은 수정하지 않았다. 제품 리소스/프로필 팩토리·실제 화면/전투 연결은 후속이다. 제품의 보스 승리/완료 자격을 임의 주입하는 API나 보상 테스트 버튼은 추가하지 않았다.
- .NET10 독립 검사 **275 PASS = 브리지80 + 기존 원장111 + 정비84**. Unity CoreModule의 managed Vector2/Mathf를 참조했으며 Resources/JsonUtility는 파일 로딩/System.Text.Json 대체다. 공유 에디터·Unity Play·물리 입력·APK는 실행하지 않았다.

## 변경 파일과 증거

| 경로 | 내용 |
| --- | --- |
| [DeliveryBakeryGrowthBridge.cs](../../Huntbound/Assets/Scripts/Delivery/DeliveryBakeryGrowthBridge.cs) 및 신규.meta | 주입형 브리지·미확인 연산·복구·불변 장비 스냅샷 |
| [DeliveryBakeryGrowthBridgeVerify.cs](../../Huntbound/Assets/Editor/Delivery/DeliveryBakeryGrowthBridgeVerify.cs) 및 신규.meta | 세션/원장 통합 규칙 fixture80건 |
| [Run-Bridge.ps1](../../evidence/CODE-071/Run-Bridge.ps1) | 읽기 전용 의존 소스와 Unity managed DLL을 사용한 재현 하네스 |
| [최종 실행 로그](../../evidence/CODE-071/run-20523fe735bd48bb94e81783fd90a11f/verification.log), [종료 코드0](../../evidence/CODE-071/run-20523fe735bd48bb94e81783fd90a11f/exit-code.txt), [소스 해시](../../evidence/CODE-071/run-20523fe735bd48bb94e81783fd90a11f/verified-sources.json) | 실행/소스 변경 없음 근거 |
| [파일 복구 fixture](../../evidence/CODE-071/run-20523fe735bd48bb94e81783fd90a11f/bin/Release/net10.0/fixtures/CODE071-e2094f60efb84ec2ab1bb1d9b384808f/growth.json) | 신규 테스트 프로필의 실제 파일 저장·재읽기. 사용자 프로필 아님 |
| 이 문서 | 연결 방법·지원 경계·통합 요청 |

기존 .meta는 변경하지 않았고 신규 두 GUID만 만들었다. 기존 CODE-062/064 검증 파일도 수정하지 않고 실행했다. 제품/의존 소스의 실행 전후 SHA256을 같은 하네스에서 대조했다.

## 호출 순서와 API

```csharp
// settings와 ledger는 후속 제품 팩토리가 같은 프로필/카탈로그로 주입한다.
var bridge = new DeliveryBakeryGrowthBridge(ledger, settings, DeliveryGrowthEntryKind.Product);
bridge.RecoverInterruptedRuns(); // 앱 시작 때, 살아 있는 세션을 붙이기 전에만
var pending = bridge.PendingCompletions(); // Eligible은 자동 지급하지 않는다.
// pending이 있으면 사용자에게 같은 배달의 명시 완료 확인을 제공한다.
// bridge.ConfirmRecovered(Guid.Parse(pending[0].runId));

// 미해결 출정이 없어야 다음 제품 세션을 붙일 수 있다.
var nextLoadout = bridge.CaptureNextLoadout(); // 후속 전투 팩토리에 한 번 전달할 값
var session = new DeliveryBakeryTutorialSession(content);
bridge.Bind(session, content, settings.encounterVersion); // 최초 입력 전, 같은 content
// 실제 session.Command/Step/문 이동의 상태 전이를 처리한 뒤:
bridge.Observe(session.CurrentToken);
// 보스 후 사용자의 별도 배달 확인에서:
var receipt = bridge.ConfirmCompletion(session.CurrentToken);
// 성공 반환 뒤에만 실제 정산 화면/Delivered 안내를 연다.
bridge.Detach();
```

`CaptureNextLoadout()`과 `Bind()`의 snapshot 조회 사이에 장착 승인을 끼워 넣지 않는다. 최종 실제 전투 적용은 후속 생성 경계에서 한 값으로 묶어야 한다. `BoundLoadout`은 Bind 당시 한 Snapshot의 소유·장착·손단계·revision·레시피hash/저장 보너스를 고정하며 이후 모델 변화로 바뀌지 않는다. 브리지는 이미 생성된 첫 Run이나 방별 Config에 보너스를 적용하지 않는다.

| API | 보장 / 호출 측 책임 |
| --- | --- |
| 생성자 | 설정을 복제. Product는 주입 원장과 지급/정비 계약 일치를 확인. 프로필 파일 생성/기본 제품 factory 없음 |
| Bind | activity/map/version 및 전달 encounterVersion을 카탈로그와 대조. 처음 방·EntryId1·전투시각0·현재 전투의 새 세션만 허용. 기존 Exploring/Eligible 또는 같은 runId 재활용은 거절. 첫 입력 전에 원장 BeginRun을 저장 |
| Observe | 현재 방/출정 토큰만 수락. 중간방 제압은 영구 변화0, 실제 최종 생존 제압은 MarkEligible만, 실제 Failed는 무보상 Failed 저장. 먼저 메모리 Completed/Closed를 만들었으면 오류 |
| ConfirmCompletion | 현재 실제 세션의 CompletionEligible을 확인하고 자격 저장→ConfirmDelivery→성공 뒤 TryComplete 순서. 같은 완료 재요청은 저장 영수증 반환. Failed/Abandoned를 승리로 바꾸지 않음 |
| Abandon | Exploring에서 사용자가 포기할 때 EndRun Abandoned 저장 성공 후 세션 Close. Eligible/Failed에는 해당하지 않음 |
| Pending / RetryPending | Register/Eligibility/Complete/Failed/Abandoned 중 원래 연산과 token을 고정. 실패 전/후 같은 연산 재시도. 저장 성공 뒤 응답 오류도 원장 영수증으로 중복 지급0 |
| Detach | Product는 확정 종결 영수증이 있어야 세션 Close/바인딩 해제. 진행 중/미확인 상태를 새 출정으로 덮지 못함 |
| Receipt(runId) | 같은 프로필의 저장된 영수증 조회. 미확정은 null, 모르는 runId/잘못된 GUID는 원장 검증 오류. 미확인 연산 중에는 RetryPending 사용 |
| RecoverInterruptedRuns | 살아 있는 Bind 없이 앱 시작 복구에서만. Exploring을 같은 token의 무보상 Abandoned로 저장. Eligible/Completed는 변화0. 부분 저장 실패 후 남은 연산을 먼저 RetryPending하고 재조회 |
| PendingCompletions | 실제 저장된 Eligible의 복사본 목록. 방/HP/봉투/전투를 복원하지 않음 |
| ConfirmRecovered | 사용자의 명시 확인에서만 기존 Eligible을 정산. 기존 Completed는 같은 영수증. Exploring/Failed/Abandoned/모르는run은 거절. 신규 자격을 만들지 않음 |

### 미확인 결과 처리

`HasUnconfirmedOperation`이 true면 호출 측은 **전투 입력·시간 진행·문 이동·세션 Restart/Close·프로필 이동·새 출정**을 잠그고 같은 브리지의 RetryPending만 제공한다. 새 요청이나 다른 종결로 우회하지 않는다. 정상 반환되면 Pending=None을 읽고 결과를 갱신한다. 예외를 성공 문구로 표시하지 않는다.

등록·자격 저장의 응답 오류 뒤에도 재시도는 원래 runId다. 자격 저장만 재시도한 경우에는 지급하지 않으며 완료 버튼을 다시 명시 승인해야 한다. 완료 저장이 확정될 때까지 메모리 세션은 Exploring/확인 대기다. 저장 후 메모리 TryComplete 전에 외부가 세션을 바꿨다면 원장을 되돌리지 말고 새 브리지에서 같은 영수증/Eligible을 복구한다.

원래 세션의 RunId가 바뀌면 바인딩도 무효다. 패배/포기를 저장·Detach한 뒤 새 세션을 만들고 Bind한다. 기존 세션의 RestartNewRun을 먼저 실행하고 옛 원장 token을 새 판에 붙이지 않는다. 브리지 자체가 기존 입력/화면 컨트롤러를 강제로 잠그지는 않는다.

### Verification 격리

`DeliveryGrowthEntryKind.Verification`은 원장을 읽거나 쓰지 않고 자격/보상 token도 발급하지 않는다. 같은 세션의 명시 완료만 메모리에서 처리하고 영수증은null·피해보너스0이다. 주입된 Product 원장이 있어도 무시한다. 실제 검사에서 Product 저장소의 Reads/Writes/bytes 모두 불변을 확인했다. Verification을 제품 출정으로 자동 승격시키지 않는다.

## 다음 출정의 피해 스냅샷

`DeliveryBakeryGrowthLoadout`은 setter 없는 ProfileId·InstanceId·DefinitionId·RecipeHash·Revision·HandLevel·BasicHpBonus를 반환한다. 원장의 단일 Snapshot에서 장착 소유와 정비 거래를 읽는다. +1의 저장 hpBonus는3, 단계0/미장착은 보너스0이다. 해제해도 HandLevel1은 유지하되 효과만0이다. 과거 Snapshot은 최신 장착/해제로 소급 변경되지 않는다.

이 값은 **기본 공격 HP보너스**다. 재발송/가드피해/흡수190ms·재시도0ms·기본 콤보를 변경하지 않는다. 이 카드의 검수는 보너스3을 정확히 조회하고 기존 Config.attackDamage12/guardDamage12를 브리지가 수정하지 않는 데까지다. 실제12→15·동일 적·뜬 숫자 검증은 전투 연결 후 수행한다.

## 실제 검증

재현: `& evidence/CODE-071/Run-Bridge.ps1`. 소스는 원본을 읽기 전용으로 참조하고 `.NET10 + Unity6000.4.7f1 CoreModule`로 컴파일·실행했다. 같은 프로젝트에서 기존 원장111건·정비84건을 다시 실행했다. 첫 시도 브리지73건 통과 후 stale live eligibility 차단과 파일 재로드 검수를 추가해 최종80건이 통과했다. 실패한 제품 버그를 수정한 것으로 기록하지 않는다.

- 정상·반복·실패·포기·중간방 무지급·보스 자격 무지급·명시 완료·같은 영수증 재조회.
- 등록/자격/완료 각각 쓰기 전·쓰기 후 응답·readback 오류와 같은 연산 재시도. 실패/포기의 응답 불명 복구.
- 앱 종료를 모사한 새 브리지에서 Exploring 정리·Eligible 보존·명시 복구·Completed 재조회. 실제 파일 객체를 다시 열어 같은 결과와 재조회 무쓰기 확인.
- 오래된 방/출정 token·잘못된 설정/조우version·활성 바인딩 덮기·미확인 중 다른 행동·외부 세션 변경 거절.
- 장착→정비+1→다음 조회3, 옛 바인딩0 유지, 해제 후 신규 조회0·단계1 유지, Verification 원장 접근0.

전투 fixture는 적HP1/가드0·근접 위치·긴 다음 행동을 설정한 뒤 실제 Run 기본 공격과 문까지의 이동을 사용한다. 원래48/12·96/24 난도 공략, 손 입력/실기기·Play 검증이 아니다. 저장 오류는 명시 메모리 저장소 주입이며 OS 중단/전원 손실이 아니다. 실제 파일 복구는 같은 .NET 프로세스의 새 객체로 재읽었으며 별도 프로세스/Unity 네이티브 JsonUtility 검증으로 확대하지 않는다.

## 미지원 API와 통합 요청

1. **기존 세션에 장비 스냅샷 적용:** CODE-065 생성자는 content만 받고 방 전환 때 CreateEnemyConfig로 기본값을 다시 만든다. 최초/모든 방/이동 Run·재시작에 같은 bonus를 한 번만 반영할 공식 생성 인수나 config 변환 hook이 현재 없다. 후속 소유권 카드에서 추가해야 한다. 이 카드에서 content/Run.Config를 몰래 수정하지 않았다.
2. **실제 세션/콘텐츠 신뢰 경계:** 세션이 content/조우버전을 공개하지 않는다. Bind는 주입 content와 version을 대조하지만 둘이 실제 세션 생성에 쓰인 것인지 자체 증명하지 못한다. 신뢰된 후속 팩토리가 같은 인수를 생성/Bind에 사용해야 한다. 진짜 전투 사실의 안티치트 인증이 아니다.
3. **Eligible 포기:** 현 원장 EndRun은 Exploring만 포기할 수 있다. 브리지는 이를 우회하지 않고 Eligible을 명시 완료/앱 복구 대상으로 유지한다. 사용자에게 ‘자격을 버리고 포기’를 제공하려면 원장 종결 정책/API를 별도 배정해 바꿔야 한다.
4. **제품 연결:** CODE-067의 메모리 완료 버튼과 CODE-068의 성공/미확인 화면을 후속 카드에서 이 순서에 연결한다. Raw session.TryComplete를 먼저 호출하는 현재 경로를 별도 소유권 인수 뒤 교체해야 한다. 설정 TextAsset/프로필 store 등록도 후속이다.
5. 통합 소유 에디터에서 신규 메뉴 `Tools > Delivery > Verify Bakery Growth Bridge (isolated)`와 기존 네이티브 검증을 실행하고 실제3방→완료 저장→정산→장착/정비→다음 출정/피해를 검수한다. 공유 에디터·APK 작업은 이 대화에서 수행하지 않았다.

AI가 브리지·검증기·독립 하네스·인계를 작성하고 실행했다. 사용자 수치/체감 승인이나 말하지 않은 판단 이유는 추정하지 않았다. 작업 전/인계 시 AI_VERIFICATION_GUIDE를 읽었고 새 공용 API는 이 문서에 인계했다. 다음 우선순위는 **CODE-067/068 반환 뒤 통합의 연결 카드 배정**이다. GAME/TASKS·타 작업 카드 변경과 최종 완료 판정은 통합에 요청한다.
