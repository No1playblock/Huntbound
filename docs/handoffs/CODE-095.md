# CODE-095 B 정산 확정 뒤 종료와 임시 효과 정리

## 결과

- 성장구현 Codex, 2026-11-20 KST. [작업 카드](../tasks/CODE-095.md)에 대한 **통합 대기** 요청. `D:/StealTheMove`, `develop` / `587bd3e` 위 기존 작업본을 보존했다.
- 같은 원장에서 동일 프로필·출정·계약의 완료 영수증을 읽은 뒤에만 B를 Closed로 바꾼다. 보관 공격·임시 강화·초과 최대 HP를 정리하고, 같은 성공 요청 재진입은 영수증을 읽기만 하며 지급/종료 진행을 추가하지 않는다.
- 격리 Unity6000.4.7f1에서 **기존 B/C 회귀215단언 + 종료 전용325단언 PASS**, 별도 프로세스 재조회 **14단언 PASS**, 각 종료0이다. 이는 TEST 입력·실제 모델 콜백·실제 원자 파일 저장을 사용한 배치 규칙 검사다. 제품/공유 Editor·활성 사용자 저장·마이그레이션·씬·APK는 변경하지 않았다.

## 변경 파일

| 파일 | 변경 |
|---|---|
| [RecoveryBattleAdapter.cs](../../Huntbound/Assets/Scripts/Delivery/RecoveryExpedition/RecoveryBattleAdapter.cs) | 영수증 읽기 콜백을 받는 좁은 `CloseAfterExternalCommit` API, 읽기 전용 영수증 projection과 상태 enum, 동일 종료 요청의 기억. 기존 전투/진행 메서드는 보존 |
| [DeliveryGrowthBCVerification.cs](../../Huntbound/Assets/Scripts/Delivery/GrowthLedgerV2/VerificationIntegration/DeliveryGrowthBCVerification.cs) | 고정 원장/토큰의 영수증 재조회와 B 종료 연결. C 완료 흐름은 유지 |
| [DeliveryGrowthBCSettlementVerify.cs](../../Huntbound/Assets/Editor/Delivery/DeliveryGrowthBCSettlementVerify.cs) | B 지급 후 Closed 기대값, CODE-095 전용 복제 경로 허용. 기존 B/C 검증을 새 프로젝트에서 회귀 실행 |
| [DeliveryGrowthBAfterCommitVerify.cs](../../Huntbound/Assets/Editor/Delivery/DeliveryGrowthBAfterCommitVerify.cs) 및 신규 `.meta` | 실제 보관 공격·임시 HP 효과, 거절/응답 불명/재시도/종료 멱등 검사 |
| [evidence/CODE-095](../../evidence/CODE-095/) 및 이 인계 | 전용 복제·TEST 저장·로그·수정 전 파일·해시와 재현 스크립트 |

기존3개 C#의 수정 전 사본은 [before](../../evidence/CODE-095/before/)에 있다. 기존 파일의 meta/GUID와 RecoveryRun 핵심·V2 원장 구현·제품 Resources/라우팅은 수정하지 않았다. CODE-092의 증거·인계는 보존했으며 그 인계의 **B 지급 후 Eligible 경계는 본 후속 변경으로 대체**된다.

## 종료 계약과 오류 복구

`B.CloseAfterExternalCommit(finalToken, frozenSettlementHash, readCommittedReceipt)`를 사용한다. 영수증 reader는 신뢰된 연결 담당이 실제 원장을 **읽기 전용으로 재조회**해야 한다. 반환 projection은 `ProfileId/RunId/ContractHash/ReceiptId/Outcome`이다. 이 타입은 Recovery 파일에 두어 B 모델이 V2 타입/저장 구현에 직접 의존하지 않게 했다.

- 최초 호출은 정확한 현재 토큰·Eligible·생존·실제 방 결과 반영 상태가 필요하다. 중간·실패·포기·잘못된 토큰은 reader를 호출하기 전에 거절할 수 있다.
- reader가 없거나 미확정/실패/포기 영수증, 타 프로필/출정/계약/영수증이면 종료하지 않는다. 이번 V2 정산의 영수증 ID는 runId이므로 이 대응도 확인한다. I/O 예외는 그대로 올리고 경로/임시 상태를 유지한다.
- CODE-092 검수 연동은 private 원장의 같은 `RunId`를 조회하고 `Settlement` 종류·Completed·profile/run/id/고정 contractHash를 검사해 projection을 만든다. `Complete`가 반환했다는 사실만으로 닫지 않고 **확정 영수증을 다시 읽는다**.
- 확인 후 기존 `RecoveryRun.CloseAfterExternalCommit`을 단 한 번 호출한다. 마지막 Eligible 토큰과 계약/영수증을 기억해 동일한 종료 요청 재호출은 성공을 반환하되 revision/명령을 늘리지 않는다. 종료 뒤 새 revision 토큰을 원래 종료 요청으로 받아들이지 않는다.
- 결과 불명 시 새 run이나 새 계약을 만들지 않고 같은 검수 어댑터의 `Confirm(원래RunId)`를 재호출한다. 이미 원장에 저장돼 있으면 그 영수증을 읽어 닫기만 한다. 저장이 아직 안 됐으면 원래 토큰으로 원장 멱등 재시도를 한다. 닫기 뒤 영수증 조회 오류가 나도 이미 종료된 경로를 다시 진행시키지 않는다.

## 실제 검증

| 사례 | 실제 관찰 |
|---|---|
| 정상 종료 | 실제 순찰 공격 흡수→보관 공격 유지→실제 기본 공격으로 각 방 승리. `B_TEMP_HEALTH` 선택 후 최종 Eligible에서 HP120·최대HP120·보관 공격 유지, 정산 영수증 확정 뒤 Closed·HP100·최대HP100·선택 buff 빈 값·보관 payload/action 빈 값 |
| 종료 진행 | ExternalCompletion 명령1개, revision 정확히+1. 재조회/동일 원래 종료 요청에는 revision/명령/원장 payload/쓰기 수 변화0 |
| 잘못된 요청 | 다른 run/node/revision/entry 토큰·미확정·타 프로필/run/계약/receiptId·Unknown/Failed/Abandoned 영수증·reader I/O 오류 모두 종료0, 임시 상태와 payload 불변 |
| 중간·실패·포기 | 성공 종료로 바뀌지 않음. 실패/포기 장비·재료 지급0. 기존 C/중간 정산 회귀도 통과 |
| 저장 전후 오류7종 | 자격 쓰기 전/후, 정산 쓰기 전/후, 정산 readback, 종료 직전 영수증 재조회, 최초 영수증 조회의 예외. 모두 B는 원 Eligible·HP120/보관/임시 buff를 유지. 실제 커밋된 영수증 유무를 구분하고 같은 요청으로 지급1회·종료1회 복구 |
| 이미 종료된 뒤 조회 오류 | 상태 Closed 유지·추가 지급/명령0. 같은 요청으로 재조회 복구 |

TEST 값은 CODE-092 외부 자료를 그대로 복사했다. B 지급 부품9/원단6/방어구1 등은 검수 값으로 제품 수치에 반영하지 않았다. 회귀에 사용하는 C와 카탈로그도 동일한 TEST 입력이다. 실제 전투 승리는 Attack/Tick, 흡수는 기존 BeginEnemyAttack/Special/Tick 모델 경로다. 자연 AI 난도·실제 터치 검증이 아니다. 실패는 기존 Hurt API 주입이다.

| 실행 | 근거 |
|---|---|
| Unity 배치, 기존215 + 신규325 PASS, 종료0 | [기존 B/C 결과](../../evidence/CODE-095/result.txt) · [종료 전용 결과](../../evidence/CODE-095/after-commit-result.txt) · [전체 로그](../../evidence/CODE-095/native.log) · [종료 코드](../../evidence/CODE-095/native-exit.json) |
| 새 Unity 프로세스, 재조회14 PASS, 종료0 | 현재 회귀 실행이 만든6개 TEST 프로필/7개 확정 영수증의 동일 JSON·장비/영수증 수·파일 지문 불변. [결과](../../evidence/CODE-095/readback-result.txt) · [로그](../../evidence/CODE-095/readback.log) · [종료 코드](../../evidence/CODE-095/readback-exit.json). 진행 중/종료된 B 어댑터 복원 검증은 아님 |
| 원본/최종 검사 사본 | C#19개와 meta19개 일치, 수정 범위 밖 기존15개 해시 불변. [검증 요약](../../evidence/CODE-095/verification-summary.json) · [컴파일 소스](../../evidence/CODE-095/compiled-sources.json) |

재현: `evidence/CODE-095/Prepare.ps1` → `Run-Unity.ps1` → `Run-Unity.ps1 -Readback` → `Verify-Sources.ps1`. 전용 `evidence/CODE-095/Huntbound`만 실행한다. 테스트 프로필은 새 GUID이며 정산은 `profiles/`, 종료 오류 사례는 `close-profiles/` 아래에 있다. 재실행은 결과/로그 이름을 교체하므로 이전 증거가 필요하면 먼저 보관한다. 프로젝트 지정 Unity6000.4.7f1을 사용했으며 Play/제품 UI/Android/APK는 미실행이다.

## 판단·남은 범위와 통합 요청

AI가 기존 좁은 종료 API·검수 연결·전용 검사와 인계를 작성하고 실제 명령을 실행했다. 사용자 판단은 같은 영수증 확정 뒤 B 정리와 미확정 재조회·중복 방지의 요청이다. TEST 수치/제품 저장 전환/추가 게임 규칙 승인은 추정하지 않았다. 선행 CODE-092에서 기록한 API 부재를 해결한 것이며 별도 제품 버그나 사용자 피해를 재현했다고 주장하지 않는다.

영수증 콜백은 신뢰된 연결 담당의 경계다. 임의 코드가 가짜 영수증 projection을 만드는 것을 막는 보안 인증은 아니다. 실제 검수 연동은 private 원장을 재검증해 읽으며 외부 bool로 지급/종료하지 않는다. 진행 중 세션·원장 계약의 프로세스 재구성이나 종료 상태 영속 복구는 이번 카드에서 추가하지 않았다. 동일 요청 멱등 상태는 현재 B 어댑터 인스턴스에 유지된다. 별도 프로세스 결과는 **정산 영수증 재조회**로 구분한다.

통합 담당에게 카드 판정과 GAME/TASKS의 필요한 최신 상태 반영을 요청한다. 다음 우선순위는 **제품 연결 전 실행/계약/종료 기록의 영속 복구 계약**이며 별도 배정 전 제품 라우팅이나 사용자 저장에 연결하지 않는다.
