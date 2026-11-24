# CODE-100 1장 확정 완료 writer · 격리 인계

2026-11-20 KST, 성장구현 Codex. [카드](../tasks/CODE-100.md) / INT-055 기준. **통합 대기** 요청이다. 조기 API 전달 뒤 격리 구현과 검증을 마쳤다. `D:/StealTheMove`, `develop` / `587bd3e` 위 기존 작업을 보존했다. 소유 범위는 `evidence/CODE-100/`와 이 문서뿐이며 제품/구 저장/writer/보상·공유 Editor·APK는 변경하지 않았다.

CODE-099가 검토할 구현 API는 다음과 같다. .NET10과 격리 Unity6000.4.7f1에서 **동일88단언**, 각각 새 프로세스 재조회 **40단언 PASS**다. Unity 두 프로세스 종료0. 검수 observer는 합성된 신뢰 세션 관찰이며 실제 DeliveryRun/제품 출정을 관찰한 결과가 아니다.

- 독립 `ChapterCompletionWriter(store, catalog, profileId, domain, firstDeliveryReader)`를 구성한다. Product와 Test는 카탈로그/저장 header/출정 stamp/영수증에서 구분하며 같은 파일을 다른 domain으로 열지 않는다. 이 단계의 Product 메타데이터도 **evidence 안의 합성 fixture**이며 실제 제품 기록을 생성하지 않는다.
- 1-1은 기존 `REM_TUTORIAL_FIRST_DELIVERY`의 실제 첫 지급 Completed 영수증을 같은 임무로 읽는 **후보**다. 기존 첫 원장을 전체 검증하고 첫 지급 run/계약 참조를 읽는다. 새1-1 행/보상은 쓰지 않으며 구 창고/격자는 읽거나 매핑하지 않는다.
- 1-2~1-6 후보 고정 ID: stage `MAIN_1_2`~`MAIN_1_6`, contract `REM_MAIN_1_2_COMPLETION`~`REM_MAIN_1_6_COMPLETION`, completion `REM_MAIN_1_2_COMPLETED`~`REM_MAIN_1_6_COMPLETED`, 각 version1. 별도 TEST 카탈로그는 TEST 접두 ID를 사용한다. 제품 등록/승인 전 후보임을 유지한다.
- `Contract(stageId)`에서 시작 시 바인딩할 계약을 얻고, 신뢰된 실제 세션 evidence에 profile/run/stage/계약/hash/catalog/domain/세대 stamp를 고정한다. `Register(evidence, expectedRevision)`가 최신 선행 자격을 다시 확인해 토큰을 저장한다.
- 최종 생존·목표 달성 뒤 실제 세션의 **명시 종료** 관찰을 `Confirm(token, evidence, expectedRevision)`에서 확인한다. 외부 UI Allowed/bool만으로 완료하지 않는다. 실패·포기는 완료가 아니며 `EndWithoutCompletion`으로 미해결 run을 종결한다. 같은 stage의 반복 완료 행을 만들거나 재화를 지급하지 않는다.
- `Receipt(runId)`는 같은 요청을 재조회한다. 확정 뒤 응답/읽기 오류는 새로운 run으로 우회하지 않고 원래 토큰으로 확인한다. 기존 동일 완료 영수증은 오래된 UI revision보다 먼저 멱등 조회하며, 다른 계약/세대/프로필 token은 거절한다.
- DES-067 `ICompletionSource`로 신규 완료 원장을 읽고 첫 배달 후보 source와 합쳐1-2/3/4 해금을 평가한다. 완료 writer는 보상 금액/장비·재료·강화 필드를 갖지 않는다. 실제 Product evidence를 만드는 CODE-099 세션 바인딩과 제품 writer 등록은 별도 인수 단계다.

## 산출물과 CODE-099 적용 순서

| 산출물 | 역할 |
|---|---|
| [ChapterCompletionWriter.cs](../../evidence/CODE-100/Prototype/ChapterCompletionWriter.cs) | 완료 전용 로그, 고정 token, 자격/종료 검증과 멱등/재조회 API |
| [ChapterReadSources.cs](../../evidence/CODE-100/Prototype/ChapterReadSources.cs) | 기존 첫 원장 전체 읽기 검증, 신규 완료 로그와 첫 바인딩을 DES-067 source로 투영 |
| [ChapterCompletionVerify.cs](../../evidence/CODE-100/Prototype/ChapterCompletionVerify.cs) | 합성 세션 observer + 실제 파일 저장/기존 첫 원장의 격리 검사 |
| [product-contract-candidate.json](../../evidence/CODE-100/product-contract-candidate.json) · [product-access-candidate.json](../../evidence/CODE-100/product-access-candidate.json) | Product 메타데이터의 고정 계약/접근 **후보**. 제품 Resources 등록 아님 |
| [test-contracts.json](../../evidence/CODE-100/test-contracts.json) · [test-access.json](../../evidence/CODE-100/test-access.json) | 별도 Test domain/catalog/ID |
| [StageAccessModel.cs](../../evidence/CODE-100/Dependencies/StageAccessModel.cs) | DES-067 원본과 동일한 읽기 모델 복사. [의존성 해시](../../evidence/CODE-100/dependency-proof.json) |

후보 Product catalog ID는 `REM_CHAPTER1_COMPLETION_CANDIDATE_V1`, Test는 `TEST_CHAPTER1_COMPLETION_V1`이다. Product의 각 contract/completion/condition은 `REM_*`, Test는 `TEST_*`로 구분한다. terminalConditionId는 `REM_MAIN_STAGE_EXPLICIT_DELIVERY`이며 실제 stage별 전체 방/목표·생존·명시 종료의 증거는 CODE-099가 바인딩해야 한다. 이 문자열만으로 완료하지 않는다.

```csharp
var writer = new Code100.ChapterCompletionWriter(explicitStore, catalog,
    profileId, Code100.RecordDomain.Product, firstDeliveryReader);
var contract = writer.Contract("MAIN_1_2");
// 실제 세션 observer의 stamp에 contract와 실행 문맥을 고정한다.
var token = writer.Register(realSessionEvidence, writer.Snapshot.revision);
// 등록 성공 확인 후 실제 runner를 진행. 최종 목표/생존/명시 종료 뒤:
var receipt = writer.Confirm(token, realSessionEvidence, writer.Snapshot.revision);
// 응답 불명: 원 run의 확정 결과부터 조회한다.
var saved = writer.Receipt(Guid.Parse(token.RunId));
```

`IChapterCompletionStore`는 decoded JSON `Read/CompareExchange`다. 기존 atomic store delegate wrapper를 명시 주입하며 기본 프로필/제품 경로 factory를 호출하지 않는다. 검수 파일은 전부 `evidence/CODE-100/<run>/saves/<GUID>/Product-completion.json` 또는 `Test-completion.json`이다. Product-labelled 파일도 합성 fixture이며 실제 제품 기록 생성이 아니다.

`IChapterRunEvidence`의 `Stamp`에는 profile/catalog/domain/run/stage/contractId/version/hash/generation을 고정한다. contractHash는 `ChapterCompletionWriter.Hash(contract)`, generation은 새 실행 세대 GUID다. `Observe()`는 같은 stamp와 RunOutcome/alive/objectivesSatisfied/explicitEnd/terminalConditionId를 반환한다. 실제 CODE-099 전체 방 증거 없이 TEST preflight/가짜 Won/UI Allowed 값을 Product 관찰로 바꾸면 안 된다.

## 상태·저장·오류 계약

- `Register`는 현재 revision·선행과 Running/생존 관찰을 검증한다. 등록 확인 전 runner를 진행하지 않는다. 같은 run/stamp 재등록은 원 token, 다른 새 run은 미해결 Running이 있으면 거절한다. 이미 완료된 stage의 새 완료 run도 만들지 않는다.
- `Confirm`은 같은 세션의 Completed·생존·전체 목표·명시 종료와 종료 condition을 확인한다. ReadyForExplicitEnd/Won만으로는 거절한다. 현재 첫 영수증/선행도 재조회한다. 같은 저장 영수증은 token/stamp 검증 뒤 오래된 UI revision보다 먼저 멱등 반환한다.
- `EndWithoutCompletion`은 실제 관찰된 Failed/Abandoned만 종결하고 완료 영수증을 만들지 않는다. 같은 종결 재요청은 멱등, 다른 결과 교체는 거절한다. 종결 확인 후 새 실제 run을 등록해 같은 미완 임무를 재시도한다.
- 로그는 schema1의 profile/catalog/domain과 연속 revision 이벤트 배열이다. Running 등록/Completed/Failed/Abandoned만 쓴다. 재생은 revision/기대 revision/등록 문맥/계약 hash·세대/상태/선행·임무 중복을 검사한다. 완료 영수증 id는 runId이며 이벤트에서 재구성한다. 재화·장비·강화·지급 필드는 없다.
- CAS 뒤 payload 재조회까지 확인한다. 쓰기 전 오류는 같은 요청을 다시 처리하고, 반영 후 응답/readback 오류는 원 run을 조회해 저장된 영수증을 반환한다. 미확인을 새 run·빈 원장·다른 domain/catalog로 우회하지 않는다. 파일 손상·백업만 존재·미지 schema·타 프로필/domain/catalog·같은 버전 계약 내용 변경은 거절한다.

## 1-1 후보·구 저장 보존

`FirstDeliveryReader`는 기존 payload를 immutable 쓰기 금지 store로 실제 `DeliveryGrowthLedger`에 넣어 전체 검증한다. `firstGrantRunId`의 Completed+firstGrant 영수증에서 원 profile/run/contractHash/activity/completion을 읽는다. `bakery-first-delivery` / `REM_TUTORIAL_FIRST_DELIVERY`의 동일 임무 **후보**이며 Eligible은 인정하지 않는다. sourceRevision은 관찰 메타데이터이고 이후 정상 정비로 revision이 바뀌어도 같은 첫 영수증이면 유지한다.

새1-1 행/보상은 쓰지 않으며 기존 장비1·부품 잔액1·손+1과 영수증/파일을 그대로 유지했다. 첫 파일이 손상·타 프로필/미지원이면 신규로 바꾸지 않는다. 구 창고/격자를 받는 reader/매핑은 없다. 테스트의 인접 `warehouse-history.json`은 무시되는 `gridUnlocked=true` sentinel이며 실제 창고 전체 읽기를 다시 검증한 결과는 아니다. 기존 창고 전체 읽기 검증은 DES-067과 구분한다.

DES-067 접근 후보는 첫 참조→MAIN_1_1 한 건만 `CODE100_SAME_MISSION_CANDIDATE_ONLY`로 연결한다. 이는 후보 검증이고 정식 동등 임무 승인을 대체하지 않는다. 신규 source는 고정 완료/계약/버전을 내고1-2 재배달·1-3 B·1-4 C를 연다. B/C 완주·장비·정비는 메인 선행이 아니다.

## 실제 검증·재현

| 실행 | 실제 결과·증거 |
|---|---|
| .NET10, 필드 전용 JsonUtility shim | **88 PASS**, 새 프로세스 **40 PASS**. [실행](../../evidence/CODE-100/headless-cd75576d211f4135ab2c1150e314ce62/run.log) · [재조회](../../evidence/CODE-100/headless-cd75576d211f4135ab2c1150e314ce62/readback.log) |
| 격리 Unity6000.4.7f1, 실제 JsonUtility/atomic files | **88 PASS**, 종료0. [결과](../../evidence/CODE-100/native/result.txt) · [로그](../../evidence/CODE-100/native.log) · [종료 코드](../../evidence/CODE-100/native-exit.json) |
| 새 Unity 프로세스 재조회 | **40 PASS**, 종료0. 9개 합성 프로필의 완료 snapshot·DES-067 해금·13개 원 run 영수증·파일 불변. [결과](../../evidence/CODE-100/native/readback-result.txt) · [로그](../../evidence/CODE-100/readback.log) · [종료 코드](../../evidence/CODE-100/readback-exit.json) |
| 원본/사본 보존 | 제품 읽기 C#4개와 meta 일치·불변, 신규 시제품3개 일치. [기준](../../evidence/CODE-100/product-baseline.json) · [시제품 hash](../../evidence/CODE-100/verified-prototype.json) · [요약](../../evidence/CODE-100/verification-summary.json). DES-067 원본/의존성/컴파일 사본도 동일 |

검사는 첫 미확정/확정 후보, 1-1 쓰기 거절, 1-2~1-6의 고정 ID/버전·선형 해금, TEST evidence와 파일의 Product 승격 거절, 타 profile/catalog/version/generation, 미명시 종료/사망/목표 부족/다른 condition/오래된 새 승인, 등록/완료 중복, 실패/포기 종결·재도전, 등록·완료의 쓰기 전/반영 후/readback 오류6조합과 동일 원 요청의1회 기록, 손상/미지원/백업/계약 변조·프로세스 재조회를 포함한다. 같은 조건을 환경별 중복 합산하지 않는다.

거절과 주요 성공/오류에서 기존 `first*` 주 파일/백업/잠금 바이트 SHA256 불변을 확인했고 첫 reader 쓰기 시도0이다. fixture 첫 지급·정비는 setup에서만 기존 API로 생성했다. 신규 완료 writer가 기존 보상을 지급한 것이 아니다.

재현: `evidence/CODE-100/Prepare.ps1` → `Run-Headless.ps1` → `Run-Unity.ps1` → `Run-Unity.ps1 -Readback` → `Verify-Sources.ps1`. 전용 evidence/CODE-100/Huntbound만 Unity batch로 실행한다. .NET harness는 새 GUID이며 native 결과/로그는 재실행 시 교체되므로 기존 증거는 먼저 보관한다.

## 판단·한계·통합 요청

AI가 조기 초안·시제품·검사·실행·인계를 작성했다. 사용자 요청은 완료 writer 경계·첫 동일 임무 후보·구 저장 보존이며 보상 수치/신규 지급·제품 저장 전환 승인은 추정하지 않는다. 이번 검증에서 제품 버그를 발견/수정했다고 주장하지 않는다.

테스트 observer는 **합성된 신뢰 세션 관찰**이다. 실제 DeliveryRun/전체 방/회수 확인을 관찰한 것이 아니므로 제품 플레이 완료/실제 Product 출정 증거로 사용하지 않는다. Product enum은 보안 인증이 아니며 CODE-099의 승인된 실제 runner에 바인딩한 observer가 필요하다. Game UI/터치/전투 Play/제품 writer 등록/Android/APK는 미실행이다.

카탈로그는5개 v1 계약 시제품이며 향후 버전 archive/업그레이드, legacy/new 로그의 전역 잠금·클라우드 충돌·실제 디스크 장애·진행 중 runner 복구는 미검증이다. 첫 영수증 동일성은 확인하지만 다중 원장 동시 writer lease는 없다. 보상·재배달 반복 지급 정책도 이 writer가 정하지 않는다.

통합에 CODE-099 실제 세션 evidence/고정 후보 ID 검토와 **제품 파일 작성권·공식 catalog/store 등록의 별도 배정**을 요청한다. 그 전에는 evidence 파일을 제품 Assets/실사용 경로로 복사하거나 writer를 등록하지 않는다. GAME/TASKS·타 인계는 수정하지 않았다.
