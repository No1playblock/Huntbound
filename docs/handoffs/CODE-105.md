# CODE-105 1등급 반복 콘텐츠 정산 · 격리 검증 인계

2026-11-20 KST, 성장구현 Codex. [카드](../tasks/CODE-105.md)에 따른 **통합 대기** 요청이다. 조기 API 초안을 통합에 전달한 뒤 격리 구현·검증을 완료했다. `D:/StealTheMove`, `develop` / `587bd3e` 위 기존 변경을 보존했다. 수정은 `evidence/CODE-105/`와 이 인계뿐이며 제품/구 저장/공유 코드·Editor/APK는 변경하지 않았다.

- CODE-100의 같은 profile/domain 확정 완료와 DES-067 읽기 모델에서 1-2 재배달, 1-3 B, 1-4 C 자격을 읽는다. V2 보상 원장 안에 가짜 메인 완료를 만들지 않는다.
- 구현 API: `Register(activityId, executionEvidence, expectedRevision)` → 실제 별도 실행 → `Confirm(token, evidence, expectedRevision)` → `Receipt(runId)`. 열람/자격 조회는 등록/지급하지 않는다. 실패·포기는 `EndWithoutReward(token, evidence)`에서 관찰된 종결로 V2 무지급 영수증만 남긴다.
- profile/domain/catalog/activity/contract/version/tier1/run/generation/execution 계약을 시작 시 고정한다. 반복은 매번 새 run이며 같은 run 재요청은 원 영수증이다. 다른 활동/등급/TEST 증거로 같은 프로필/run을 재사용하지 않는다.
- 실행 바인딩과 V2 payload를 같은 atomic container에 저장해 등록 사이드카/지급 원장의 어긋남과 이중 등록을 막는다. 기존 원장 타입/제품 저장 라우팅은 수정하지 않았다.
- B는 실제 최종 보스 자격 후 명시 정산하고, 같은 원장의 확정 영수증 재조회 뒤 CODE-095 종료 API로 임시 상태를 정리한다. C는 실제 전체 라운드 생존과 명시 완료를 연결한다. 재배달의 실제 제품 runner 바인딩은 별도 승인 단계다.
- 외부 보상 **후보**는 재배달: 공용 부품+소인 합금, B: 부품+원단/방어구, C: 부품+잔재/장신구다. 수량·장비 풀·실행 시간/수급 효율은 아직 제품 승인/밸런스 검증값이 아니다. 기존 첫 지급/잔액/정비/장비는 읽기 보존하고 새 보상 지갑에 합치지 않는다.

최종 격리 Unity6000.4.7f1 **150단언 PASS**, 별도 Unity 프로세스 재조회 **43단언 PASS**다. 아래 합성 Product 경계 검증과 실제 TEST 규칙 실행을 구분한다. 제품 실행/지급을 인수한 결과가 아니다.

## 신규 산출물

| 파일 | 역할 |
|---|---|
| [TierOneActivitySettlement.cs](../../evidence/CODE-105/Prototype/TierOneActivitySettlement.cs) | 고정 실행/게이트 바인딩·동일 atomic container·V2 정산·멱등/조회 API |
| [RuleActivityExecution.cs](../../evidence/CODE-105/Prototype/RuleActivityExecution.cs) | 기존 실제 B/C와 단일 전투 재배달 TEST observer·최종 증거·명시 종료·B 영수증 후 닫기 |
| [TierOneActivityVerify.cs](../../evidence/CODE-105/Prototype/TierOneActivityVerify.cs) | 실제 CODE-100 파일 게이트, 합성 Product 메타데이터 경계와 실제 TEST 규칙 검사 |
| [activity-product-candidate.json](../../evidence/CODE-105/activity-product-candidate.json) | REM ID의 승인 전 품목군/수량/실행 계약 **후보**. 실행 hash는 미연결 후보 표식이며 실제 제품 실행 인증 아님 |
| [activity-test-candidate.json](../../evidence/CODE-105/activity-test-candidate.json) · [bound-test-catalog.json](../../evidence/CODE-105/bound-test-catalog.json) | 별도 TEST 계약. 실제 TEST 정의를 정규화한 hash를 setup에서 결합한 검증본 |
| [reward-candidate-notes.md](../../evidence/CODE-105/reward-candidate-notes.md) | 후보 수량·품목군 근거와 미검증 수급/드롭 조건 |
| [Dependencies](../../evidence/CODE-105/Dependencies/) | CODE-100 writer/read source와 DES-067 모델의 변경 없는 복사 |

제품 읽기 C#16개 및 meta가 작업 전/검증 사본과 일치한다. 시제품3개+의존성3개 사본이 일치하고 이전 의존성 원본3개도 불변이다. [작업 전](../../evidence/CODE-105/product-baseline.json) · [검증 소스](../../evidence/CODE-105/compiled-product-sources.json) · [시제품/의존성](../../evidence/CODE-105/verified-prototype.json) · [요약](../../evidence/CODE-105/verification-summary.json)

## 외부 보상 후보·실제 관찰

| 활동·CODE-100 선행 | 완료당 후보 | 품목군·지급 경계 |
|---|---|---|
| 재배달·1-2 | 정비 부품3 + 소인 합금2 | 장비 없음. 메인/첫 지급 완료 ID를 반복 완료로 사용하지 않음 |
| B·1-3 | 정비 부품3 + 보강 원단2 + 일반1등급 방어구1 | 방어구 표준1종 후보. 원단/장비군은 C와 섞지 않음 |
| C·1-4 | 정비 부품3 + 봉인 잔재2 + 일반1등급 장신구1 | 장신구 표준1종 후보. 옛 봉인/완주 배지를 재사용·승계하지 않음 |

공용 부품3은 현재 첫 손 정비 비용3과 비교할 수 있는1회분 출발점이다. 특화 재료2는 다재료 벡터 검수용 임시 수량이다. 실제 정비 비용·실행 시간/난도별 효율은 미검증이다. 장비1 확정도 검수 후보이며 희귀도 확률/풀 확장/중복 분해/보장·고유 효과를 확정하지 않았다. CODE-092의 TEST9/6·7/5를 제품 수치로 승계하지 않는다. 코드의 지급량은 외부 V2 계약 행을 읽는다.

같은 프로필에서 각 활동2회씩 별도 run으로 완료한 합성 Product 경계 검사는 영수증6·장비4·새 보상 지갑의 부품18/합금4/원단4/잔재4였다. 기존 첫 배달 지갑은 여전히 부품1·손+1·장비1이며 두 지갑을19로 합치거나 자동 복사/환산하지 않았다. 정식 소비/통합/승계 정책은 별도 승인 범위다. 새 장비의 실제 장착/능력치 적용도 이번 범위가 아니다.

## 실행·정산 연동 계약

`TierOneActivitySettlement(atomicStore, catalog, profileId, domain, chapterGateSource)`를 구성한다. `ChapterActivityGateSource`는 같은 profile/domain의 실제 `ChapterCompletionWriter.Snapshot`과 DES-067을 새로 읽는다. 1-2/1-3/1-4의 정확한 이전 메인 단계 집합을 외부 설정에서도 검증한다. 빈 선행이나 B에 재배달 조건을 연결하면 source 생성부터 거절한다.

1. `Definition(activityId)`와 `Contract(activityId)`에서 실행 ID/hash·고정 tier1 보상 계약을 얻는다. activity stamp에 profile/catalog/domain/activity/kind/contract/version/hash/tier/run/generation/execution ID·hash를 고정한다. 실제 실행의 run은 첫/메인 영수증 run을 재사용할 수 없다.
2. `CanEnter(activityId)`와 `Snapshot`/`Receipt(runId)`는 읽기만 한다. 새 실행은 **전투 입력 전 atEntry**에서 `Register`한다. 최신 expectedRevision·메인 자격과 stamp를 검사하고, gate의 실제 stage receipt 참조·chapter revision/hash와 V2 BeginRun을 같은 CAS로 저장한다. 등록이 확인되기 전 runner를 진행하지 않는다.
3. 미해결 Exploring/Eligible이 있으면 다른 새 run 등록을 막는다. 같은 run/stamp 등록 재시도는 원 token이며 다른 활동·계약·등급·TEST·세대로 바꾸면 거절한다. 별도 반복은 이전 run이 종결된 뒤 새 run으로 시작한다.
4. 최종 목표/생존을 observer가 확인한 뒤 사용자 명시 `Confirm`을 호출한다. 게이트를 다시 읽고 `execution.ConfirmEnd()` 후 V2 Eligible→Complete로 지급한다. 중간방/라운드는 자격이 아니며 지급0이다. 새 메인 완료를 V2 보상 원장에 써서 자격을 가장하지 않는다.
5. `AfterCommitted(readSameReceipt)`는 같은 원장의 해당 profile/run/contract/tier1 Completed 영수증을 재조회한다. B는 이 reader로 CODE-095 `CloseAfterExternalCommit`을 호출한다. C는 기존 명시 `TryConfirm`, 재배달 TEST는 실제 `DeliveryRun.Deliver()`를 사용한다.
6. 실제 Failed/Abandoned는 `EndWithoutReward`에서 재료/장비0 영수증을 남긴다. 이미 Eligible인 미확정 지급은 포기로 우회하지 않는다. 같은 완료/실패 재요청은 원 영수증이며 새 CAS/재지급0이다.

원자 컨테이너는 format/profile/domain/catalog·실행 binding 배열과 원래 schema2 V2 payload를 함께 저장한다. binding 수/run 수·고정 계약/생성 revision·게이트 참조를 대조한다. 등록 단계의 metadata만 쓰고 V2 run이 빠지거나 그 반대가 되는 별도 사이드카는 없다. 기존 V2 원장 구현은 수정하지 않았다. 두 registry 객체의 오래된 요청뿐 아니라 **최신 revision인 두 번째 run**과 **기존 run을 다른 활동/계약으로 바꾸는 요청**도 거절했다. 이것을 다중 스레드/프로세스 실제 동시 race 실험으로 확대하지 않는다.

## 저장 오류·재실행

등록/자격/정산 각각 쓰기 전·반영 후 응답·readback 오류 **9조합**을 주입했다. 등록 응답 불명은 같은 원 evidence/run으로 Register를 재조회하고, 지급 응답 불명은 원 token/run으로 Confirm/Receipt를 확인했다. 이미 Eligible인 원 요청의 초기 revision은 해당 eligibleRevision-1일 때만 복구 경로로 인정한다. 저장된 완료 영수증은 같은 고정 token 검증 뒤 오래된 UI revision보다 먼저 반환한다.

각 조합에서 binding1/run1/지급1을 유지하고 새 요청으로 우회하지 않았다. 같은 영수증 재조회에서 추가 지급·B 닫기/합성 닫기 횟수·원장 쓰기0을 확인했다. 이미 저장된 영수증 조회는 새로운 메인 자격을 만들어 내지 않으며, 확정 조회 자체에 메인 파일의 추가 쓰기는 없다. 손상/읽기 오류를 신규 프로필·빈 지갑으로 reset하는 API는 없다.

반복 metadata와 확정 영수증은 새 프로세스에서 읽지만 진행 중 전투·실행 observer/token 세대의 실제 복원은 구현하지 않았다. 실행 담당이 원 문맥을 보관해야 하며 새 실행/세대로 같은 미확정 run을 위장하지 않는다. 현재 원래 증거가 살아 있는 요청의 멱등 복구와 **확정 파일 재조회** 검증을 구분한다.

## 실제 검증과 재현

| 실행 | 결과·근거 |
|---|---|
| 초기/중간 격리 Unity | 146 PASS [결과](../../evidence/CODE-105/native-result-v1.txt) · [로그](../../evidence/CODE-105/native-v1.log). 게이트 설정 거절2건 추가 뒤148 PASS [결과](../../evidence/CODE-105/native-result-v2.txt) · [로그](../../evidence/CODE-105/native-v2.log). 최종은 최신 revision/같은 run 활동 변경 거절2건을 추가 |
| 최종 Unity6000.4.7f1 배치 규칙 | **150 PASS**, 종료0. [결과](../../evidence/CODE-105/native/result.txt) · [로그](../../evidence/CODE-105/native.log) · [종료 코드](../../evidence/CODE-105/native-exit.json) |
| 새 Unity 프로세스 재조회 | **43 PASS**, 종료0. 12개 검수 프로필·19개 원 run 영수증의 동일 지갑/장비/이력·주 파일/메인/첫 파일 불변. [결과](../../evidence/CODE-105/native/readback-result.txt) · [로그](../../evidence/CODE-105/readback.log) · [종료 코드](../../evidence/CODE-105/readback-exit.json) |

검증은 두 층이다. **Product-labelled 경계**는 합성 trusted execution/메인 observer와 실제 CODE-100·V2 파일 저장을 사용해 도메인·자격·반복·오류를 검사했다. 실제 Product 플레이/성공 증거가 아니다. **TEST 규칙 연결**은 기존 DeliveryRun의 실제 Attack/Tick 피해 사건·적 전멸·생존/최종 결과를 관찰해 B 실제4전투 경로·C2라운드·재배달 단일 전투를 정산했다. 중간방/라운드·실제 Hurt(100) 실패·각 모드 포기의 무지급도 확인했다. B는 명시 무강화/보급 건너뛰기로 진행했고 신규 B/C 장비를 메인 필수 조건으로 넣지 않았다.

TEST 규칙 데이터는 CODE-092의 기존 저HP12·가드0·AI대기1000초 fixture다. 자연 AI 난도/정식 배달 전체 경로를 검증한 것이 아니다. 재배달은 **단일 전투의 명시 Deliver 바인딩 검수**이며 실제 재배달 콘텐츠 runner가 아니다. 실제 Product provider로 TEST observer를 승격하는 factory 호출은 거절했다. B의 Closed와 보관 없음/동일 닫기 재진입을 확인했으며 이번 B는 임시 buff 미선택이다. CODE-095의 실제 HP120→100 검증325개를 이번150개에 합산하지 않는다.

보상 조회/거절/오류/실제 TEST 성공 중 기존 첫 주 파일/백업/잠금과 메인 완료 파일의 바이트 SHA256 불변을 확인했다. 기존 첫 reader의 쓰기 시도0이다. fixture 최초 보상/정비는 setup에서만 생성했고 새 보상 writer가 기존 첫 지급을 재발급한 것이 아니다.

재현: `evidence/CODE-105/Prepare.ps1` → `Run-Unity.ps1` → `Run-Unity.ps1 -Readback` → `Verify-Sources.ps1`. 오직 `evidence/CODE-105/Huntbound`에서 batch 실행한다. native 로그/결과·후보 JSON은 재실행 시 교체되므로 기존 증거가 필요하면 먼저 보관한다. 이 회차는 .NET/Play Mode/렌더·터치/제품 UI·실제 사용자 파일/Android/APK를 실행하지 않았다.

## AI 작업·판단과 다음 우선순위

AI가 조기 계약·격리 원자 wrapper/observer·외부 후보/근거·검사/실행/인계를 작성했다. 사용자는 최신 1-2/3/4 자격·품목군별 후보·원장 보존·반복/오류 검증을 요청했다. 후보3/2·장비1/풀·공식 Product execution hash·소비/승계·확률을 사용자가 승인했다고 추정하지 않는다. 제품 버그를 새로 발견/수정했다고 보고하지 않는다.

Product enum/합성 observer는 보안 인증이 아니다. 실제 실행 담당은 승인된 runner 정의/모든 방·최종 생존/명시 종료/세대를 결합한 Product evidence를 별도 구현해야 한다. Candidate Product execution hash는 미연결 표식이므로 TEST 규칙을 이름만 바꿔 Product로 쓰지 않는다. 새 지갑을 기존 소비/장착 원장에 연결하거나 합산하는 정책도 아직 없다.

카탈로그 v1 archive 확장·실제 다중 프로세스 경쟁·강제 종료/디스크 장애·클라우드 충돌·진행 중 실행 복구·프로필 전환·제품 지급 파일 등록은 미검증/미연결이다. 메인과 새 보상 컨테이너 사이 전역 transaction lease는 없고 gate는 관찰 시점의 확정 기록이다. 강화/장비·콤보/흡수 입력창은 바꾸지 않았다.

통합 담당에게 API·후보 수치/장비 풀·실행 정의 hash 검토 후 **실제 반복 runner/Product evidence 및 정식 저장·UI 바인딩의 소유권**을 별도로 배정하도록 요청한다. 기존 첫 보상/정비와 메인 게이트를 유지하는 제품 회귀도 그 단계에서 수행한다. GAME/TASKS·다른 담당 문서는 직접 수정하지 않았다.
