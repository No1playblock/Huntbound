# CODE-092 B·C 실제 최종 상태와 V2 다재료 정산의 격리 검증

## 결과

- 성장구현 Codex, 2026-11-20 KST. [작업 카드](../tasks/CODE-092.md)의 **통합 대기** 요청이다. `D:/StealTheMove`, `develop` / `587bd3e` 위 기존 미커밋 작업을 보존했다.
- CODE-085 B와 CODE-083 C의 실제 전투 결과를 TEST V2 파일 원장에 잇는 전용 어댑터를 추가했다. 최종 승리·생존은 지급 자격이고, 명시 `Confirm`에서만 정산한다. 중간방/라운드·실패·포기는 장비와 재료를 지급하지 않는다.
- 격리 Unity6000.4.7f1 최종 **215조건 PASS**, 별도 Unity 프로세스의 **14조건 PASS**, 두 프로세스 종료0. 초기175조건 결과도 별도 보존했다. 마지막 실행은 실제 전투 모델 콜백과 파일 저장을 사용하는 배치 규칙 검사이며 Play/제품 화면 검증이 아니다.
- 현재 제품 라우팅·기존 B/C 세션/전투/원장·Resources·활성 사용자 저장·마이그레이션·공유 Editor·APK는 변경하지 않았다. 게임에 새 보상이 적용됐다고 안내하지 않는다.

## 신규 파일과 근거

| 경로 | 용도 |
|---|---|
| [DeliveryGrowthBCVerification.cs](../../Huntbound/Assets/Scripts/Delivery/GrowthLedgerV2/VerificationIntegration/DeliveryGrowthBCVerification.cs) 및 신규 파일/폴더 `.meta` | TEST B/C 실행 생성·원장 계약 고정·실제 결과 관찰·명시 정산 어댑터 |
| [DeliveryGrowthBCSettlementVerify.cs](../../Huntbound/Assets/Editor/Delivery/DeliveryGrowthBCSettlementVerify.cs) 및 `.meta` | 격리 배치 실행과 새 프로세스 재조회 |
| [evidence/CODE-092](../../evidence/CODE-092/) | TEST 입력4종, 전용 프로젝트·파일 프로필·실행 로그·검사 스크립트·해시 |
| 이 인계 | 연결 계약, 실제 검증과 남은 API 경계 |

신규 런타임은 V2 최상위 파일과 분리된 `VerificationIntegration/`에 둔다. 기존 독립 원장의 소스나 인터페이스를 수정하지 않았다. 원본/최종 검사 사본 **18개 C#와 각 meta 일치**, 기존 코드 **16개 SHA256 불변**이다. [작업 전 목록](../../evidence/CODE-092/baseline-sources.json) · [최종 검사 소스](../../evidence/CODE-092/compiled-sources.json) · [해시 검사 요약](../../evidence/CODE-092/verification-summary.json)

## 연결·입출력 계약

1. `BeginB(store, catalog, contractId, version, tier, route, identity, battles)` 또는 `BeginC(store, catalog, profileId, contractId, version, tier, challenge)`가 실제 세션을 생성한다. B runId는 입력 identity, C runId는 실제 세션이 생성한 ID다. 동일 프로필/실행 ID로 V2 `BeginRun`을 호출해 계약 hash·버전·등급을 시작 시 고정한다. 이미 등록된 실행을 새 세션으로 재구성하지 않는다.
2. 카탈로그와 등록된 재료·장비·슬롯·희귀도·계약·완료·권리는 TEST ID만 허용한다. 활동은 B의 `TEST_B_`, C의 `TEST_C_` 계열과 맞아야 한다. B는 TEST 경로/조우, C는 기존 TEST-only 정의 검증을 요구한다. 파일 저장소는 호출자가 주입하며 이번 검증은 **오직 `evidence/CODE-092/profiles/<새 GUID>/`**를 사용한다. 제품 저장소를 자동 탐색하는 팩토리는 없다.
3. 실제 입력은 노출된 기존 `B`/`C` 세션에 전달한다. 각 방/라운드가 만들어지면 **전투 입력 전** `ObserveCurrentBattle()`을 호출한다. C 첫 라운드는 생성 시 자동 관찰한다. B는 `TryStart` 뒤 관찰한다. 콜백 관찰이 빠진 전투는 최종 지급을 허용하지 않는다.
4. 관찰은 실제 `EnemyDamaged`의 동일 세대 사망 사건과 `Finished` 결과의 참조·실제 적 객체·전멸·HP를 묶는다. 최종 방뿐 아니라 B가 확정한 전투 수/C 전체 라운드 수와 실제 관찰 승리 수가 맞아야 한다. 외부 승리 bool·임의 결과를 받는 지급 API는 없다. 최종 B 보스 자격/C 전체 라운드와 생존도 다시 확인한다.
5. 최종 결과 뒤 `Confirm(expectedRunId)`를 명시 호출한다. C는 기존 `TryConfirm`으로 같은 실행의 완료 결과를 만든 뒤 V2 자격/정산을 호출한다. B는 기존 최종 자격을 검증해 호출한다. 실제 재료 벡터·장비·완료·영수증은 기존 V2의 단일 원자 커밋이다. 같은 요청 재호출은 기존 영수증을 반환하고 추가 지급/쓰기0이다.
6. 실제 실패는 `RecordFailure()`, 중간 포기는 `Abandon()`으로 무지급 종결한다. 서로 다른 종결로 바꿀 수 없으며 최종 자격을 포기로 우회하지 않는다. C를 `Restart()`한 뒤 옛 어댑터로 정산하면 실행 ID 불일치로 거절한다.

어댑터는 `Snapshot`, `RunId`, `ProfileId`, `FrozenContractHash`를 읽기로 노출한다. 생성자 뒤 외부 카탈로그를 수정해도 이미 고정된 원장 계약은 바뀌지 않는다. 정비·등급 해금·추첨·제품 장착은 이번 어댑터에 넣지 않았다.

## TEST 값과 실제 관찰

| 명시 종료 | TEST 지급/상태 |
|---|---|
| B 최종 제압·생존 뒤 확인 | `TEST_ARMOR`1, `TEST_PART`9, `TEST_FABRIC`6. 계약v1/등급1 유지 |
| C 두 라운드 생존 뒤 확인 | `TEST_ACCESSORY`1, `TEST_PART`7, `TEST_RESIDUE`5. 계약v1/등급1 유지 |
| 같은 TEST 프로필 B→C | 공용 부품16·원단6·잔재5, 장비2·영수증2. 뒤에서 첫 영수증을 재조회해도 잔액 복원/재지급 없음 |
| 중간방·준비·최종 자격만 존재 | 무지급. 거절된 `Confirm`은 원장 payload/쓰기 수 불변 |
| B 첫 전투 실패 / C 두 번째 라운드 실패 | Failed 무지급 영수증. 재호출 같은 영수증 |
| B 중간 포기 / C 라운드 사이 포기 | Abandoned 무지급 영수증. 성공으로 변경 불가 |

**위 숫자/품목은 검수 전용**이며 제품 드롭/정비량이 아니다. TEST 입력은 [test-catalog.json](../../evidence/CODE-092/test-catalog.json), [B 경로](../../evidence/CODE-092/test-route.json), [B 조우](../../evidence/CODE-092/test-battles.json), [C 정의](../../evidence/CODE-092/test-challenge.json)다. B 입력은 CODE-085의 TEST 자료를 복사했고 C는 CODE-083 정의를 복사해 적HP12·가드0·AI대기1000초·근접 위치로 준비했다. 실제 Attack/Tick 피해로 승리했으며 자연 AI 난도 완주/밸런스 검증으로 확대하지 않는다. 실패는 기존 `Hurt(100)` API 주입으로 발생시켰다. 적 HP 직접0은 **거절 검사에서만** 사용했으며 사망 피해 사건 없는 첫 라운드로는 지급이 안 됐다.

## 실행과 재현

| 검사 | 실제 결과·근거 |
|---|---|
| 첫 실행 | 175 PASS, 종료0. [보존 로그](../../evidence/CODE-092/native-v1.log) · [초기 결과](../../evidence/CODE-092/result-v1.txt) |
| 최종 격리 네이티브 | **215 PASS**, 종료0. [결과](../../evidence/CODE-092/result.txt) · [로그](../../evidence/CODE-092/native.log) · [종료 코드](../../evidence/CODE-092/native-exit.json) |
| 새 Unity 프로세스 재조회 | **14 PASS**, 종료0. 6개 TEST 프로필의7개 지급 영수증(같은 프로필 B/C2건 포함)을 재조회해 정확한 JSON·장비/영수증 수·주 파일 지문 불변 확인. [결과](../../evidence/CODE-092/readback-result.txt) · [로그](../../evidence/CODE-092/readback.log) · [종료 코드](../../evidence/CODE-092/readback-exit.json) |
| 기존 파일/검사 사본 | `Verify-Sources.ps1` 성공. C#18개/meta18개 일치, 기존16개 불변 |

추가로 다른 실행 ID·계약과 선택 등급 불일치·B/C 활동 교차·생산 ID 카탈로그·C 재시작·정산 후 포기 변경을 거절했다. 자격 커밋 직후/정산 커밋 직후 응답 예외를 각각 주입하고 **같은 어댑터/실행**으로 재조회·재시도해 지급1회와 원 영수증을 확인했다. 프로세스 강제 종료/실제 디스크 장애를 주입한 검증은 아니다.

재현 순서: `evidence/CODE-092/Prepare.ps1` → `Run-Unity.ps1` → `Run-Unity.ps1 -Readback` → `Verify-Sources.ps1`. 배치 실행은 전용 `evidence/CODE-092/Huntbound` 경로에서만 허용된다. 새 TEST 프로필은 매 실행 GUID로 구분한다. 로그/결과/재조회 목록은 같은 이름으로 교체되므로 증거를 보존하려면 먼저 별도 보관한다. 프로필 지문 함수는 `SHA256(Base64(파일 바이트))`이며 전후 동일 바이트 검증용이다. 소스 manifest의 SHA256은 원 파일 바이트 기준이다.

이번 실행은 Unity 네이티브 규칙/직렬화/원자 파일 커밋과 새 프로세스 읽기다. .NET shim, Play Mode, UI/렌더, 터치, 실제 사용자 프로필, Android/APK는 실행하지 않았다. Unity CLI 스킬 지침을 적용했으며 이전 단계에서 최신 조회 DNS 실패를 확인했고 이번에는 설치된 프로젝트 지정6000.4.7f1을 사용했다.

## 남은 API 경계와 통합 요청

- **B의 후속 닫기:** `RecoveryRun.CloseAfterExternalCommit`은 있지만 기존 `RecoveryBattleAdapter`가 전달 API를 노출하지 않는다. 소유 범위 밖인 기존 파일은 수정하지 않았으며 지급 후 B는 Eligible로 남는다. 영수증은 확정/재조회 가능하지만 임시 상태 정리·세션 닫기까지 완료했다고 보고하지 않는다. 제품 연결 전 해당 어댑터 담당에게 명시 후속 API를 배정해야 한다.
- 실행 중단/재구성은 미지원이다. C 재시작은 새 실행이므로 옛 어댑터를 재사용하지 않는다. 프로세스 재조회 검증은 **정산 영수증 읽기**이며 진행 중 전투/미해결 자격을 복원한 것이 아니다. 제품 연결 전에 실행과 고정 계약의 영속 바인딩·결과 미확인 입력 잠금·복구 정책이 필요하다.
- 기존 모델의 공개 전투/설정은 신뢰된 검수 제어자용이다. 이번 콜백 관찰은 임의 코드 실행자를 막는 보안 인증이 아니다. 제품 입력/상태 변조 방어를 새로 구현한 것으로 보고하지 않는다.
- TEST 활동 계열은 격리 매핑이며 새 메인 스테이지/정식 B·C 완료 ID, 제품 카탈로그, 기존 사용자 저장 전환을 승인/등록하지 않는다. 정식 해금/카탈로그/화면·장착은 별도 배정한다.

AI는 신규 연결 코드·TEST 입력/검증·스크립트·인계를 작성하고 위 명령을 직접 실행했다. 사용자의 판단은 TEST 한정 실제 결과 연결과 제품/구 저장 보존이라는 요청이며 수치/제품 전환 승인은 추정하지 않았다. 신규 기능 작업 중 제품 버그를 수정했다고 기록하지 않는다. 다음 우선순위는 **B 확정 후 닫기 API와 실행·계약 영속 복구 계약**을 정한 뒤, 별도 승인된 제품 연결 범위를 배정하는 것이다. GAME/TASKS 상태 갱신과 최종 완료 판정은 통합 담당에게 요청한다.
