# CODE-110 B 제품 실행·정산·표시 인계

## 최종 2차 제품 통합 결과

2026-11-20 KST. 통합이 반환한 공용 작성권으로 **제품 `DeliveryView.cs`·`HuntViewChapterDispatch.cs`에 B 호출을 선별 병합했다.** 새 `RecoveryExpedition/Product/DeliveryViewRecoveryProductHost.cs` 및 meta를 추가하고, 기존 B `RecoveryProductSettlement.HasActiveRun`을 연결해 활성/미확정 B가 다른 출정으로 우회되지 않게 했다. 최신 C·재배달·UX-026·공용 정산 클래스·기존 레거시 구현 파일은 변경하지 않았다. **최종 검수 완료·통합 대기 요청이며 두 공용 파일의 작성권을 반환한다.** 아래1차 기록은 이력이고, 사본 훅만 있다는 설명은2차 이후 제품 상태에 적용하지 않는다.

최신 제품 자체를 새 `evidence/CODE-110/product-integration/evidence/CODE-110/Huntbound`로 복제했다. **제품 Assets·Packages·ProjectSettings 1,170파일의 현재 제품/실행 사본/준비 시 해시가 모두 일치**한다. 실행 사본의 제품 소스·씬·리소스·패키지 패치0이다. 검수기3개만 사본 Editor에 추가했고 패키지 다운로드를 피하려고 기존 Library/PackageCache를 복사했다. MCP의 batch 자동 시작을 허용하지 않아 공유 Editor에 연결하지 않았다. 1차의 `Prepare-Clone.ps1`은 제품 병합 후 다시 적용하면 안 되는 역사 자료다. 2차 준비는 `product-integration/Prepare-Fresh.ps1`이며 호출 패치를 만들지 않는다.

- 실제 최종 Play: **129검사·PNG13장·종료0**, `product-integration/product-final-exit.json` PID1648. 실제 Unity Update의 B 시계 진행도 별도로 확인한 뒤 .01초 모델/피격 시계의 제어 입력으로 두 경로를 완주했다.
- 새 프로세스: **26검사·PNG3장·종료0**, `product-integration/reentry-final-exit.json` PID11172. 기존6파일 읽기 불변과 별도 미완료 B 복사 원장의 진입 차단을 확인했다.
- 최종 자료: `product-integration/verification-summary.json`, `final-source-audit.json`, `product-source-manifest.json`, 각 `.log` 및 `evidence/CODE-110/product-final/`, `reentry-final/`의 결과/저장/그림. 이전128/129검사 시도와1차94/19를 최종 수에 더하지 않는다.

### 추가 확인한 진입 경계

1. 실제1-2 기록에서는 B가 잠기고 실제1-3 기록에서는 B 메뉴→격자→안전/위험 전투·보급→명시 정산→복귀/재진입이 이어진다. 출처는 이전과 같은 CODE-104 실제 완료 복사본이다. 최종 지급은 B 부품6·원단4·개별 일반 방어구2, 기존 지갑1 및 메인 완료 기록은 그대로다.
2. **미확정 정산**, **자연 실패의 저장 대기**, **실패 저장 완료 후 아직 열린 B 화면** 각각에서 타이틀 다른 모든 offer가 비활성이고, 첫 배달/메인1-4/재배달/C의 위조 버튼 요청도 B를 바꾸지 못했다. 해당 네 화면 API를 직접 호출해도 B 가드에서 초기화 전에 거절되어 다른 session과 원장 변경0이었다.
3. 합성 포인터4제스처로 미확정/실패 대기의 비활성 출정 목록 버튼은 닫히지 않고, 같은 출정 재시도 버튼은 원래 지급 또는 실패 영수증으로 복구함을 확인했다. 실제 panel.Pick과 PointerDown/Up을 사용했다. 물리 터치 검수로 보고하지 않는다.
4. 새 프로세스에서 **원래 B 파일을 그대로 보존한 별도 fork**에 등록된 미완료 run을 만들고 View/session 없이 그 fork를 다시 읽었다. `InterruptedRunId`/HasActiveRun이 살아 있어 위 네 화면 진입을 거절했고 fork 조회도 바이트 불변이었다. 완료된 원래 파일로 돌아오면 다시 정상 출정 가능했다. production의 일반 진입은 필요한 B 저장을 읽어 확인하며, B override가 없는 격리 레거시 검수에는 임의 제품 저장을 로드하지 않는다.
5. 기존 재배달3방과 C2라운드를 실제 메뉴/전투/정산으로 완료해 각 분리 원장 지급과 B 파일 불변을 다시 확인했다. 새 프로세스에서도 원래 B 영수증/개별 방어구 ID와 C·재배달 잔액을 복원했다.

2차 변경은 **공용2파일 및 B 전용 context1파일 수정, 새 B 호스트2파일 추가**다. `product-integration/protected-before.json`의 나머지 기존 파일은 보존했다. 실사용 저장·공유 Editor 조작·APK·GAME/TASKS는 이번에도 변경하지 않았다. 최종 로그의 Unity SearchDatabase 초기 인덱싱 예외는 검수/종료를 막지 않았지만 Console 오류0으로 보고하지 않는다.

직접 연 최종 그림은 `product-final/b-failed-pending-20x9.png`와 `reentry-final/b-receipt-wallet-20x9.png`다. HP0/저장 재시도와 지급1/현재 보유2를 구분해 확인했다. 미완료 B 전투 자체의 중단 복원·방어구 장착/소비 연결·실기기/청취/APK는 여전히 제외/미검증이며, 미완료 원장을 자동 초기화하지 않는다. 다음 조치는 통합 담당의 최종 인수와 공용 작업표 갱신이다.

## 1차 결과와 상태 · 이력

2026-11-20 KST, 성장구현 Codex. CODE-110 카드와 통합 배정의 **1차 전용 구성 검수 완료·통합 대기 요청**이다. B 전용 파일은 제품에 작성했으나 **공용 호출 훅은 격리 사본에만 있다. 현재 제품 메뉴에 B를 연결 완료했다고 보고하지 않는다.** `OpenRecoveryProduct()`는 호스트가 연결되지 않은 제품에서 첫 배달로 우회하지 않고 예외로 거절한다.

최종 격리 Unity6000.4.7f1 Play **94검사·PNG13장·종료0**, 새 프로세스 정산/잔액/화면 재조회 **19검사·PNG3장·종료0**이다. B 안전·위험 두 번 완료, 등록 전 저장 실패, 정산 저장 응답 유실, 자연 실패/재출정, 실제 재배달3방과 C2라운드의 정산까지 확인했다. 반복했던17개 재조회 결과를19개에 더하지 않는다.

작업 위치 `D:/StealTheMove`, develop/587bd3e 위 기존 변경을 보존했다. AGENTS·GAME/TASKS·CODE-110·CODE-107/105/106/109, 코딩/RPG/AI_VERIFICATION_GUIDE와 UI Toolkit 스킬을 읽었다. 사용자·통합 배정의 시범 지급3/2/일반 방어구1을 외부 데이터에 적용했다. 성격/배경·배지·새 콤보·강화 필수 출정 조건은 만들지 않았다.

## 변경 파일

아래 새9개 파일과 각각 meta로 **18파일**이다. 기존 Product Session/Content를 포함해 시작 시 기존881개 소스/리소스의 변경0, 메타 교체0이다. 새18파일은 실행한 사본과 해시가 같고, 공용 호출을 넣은 두 호스트 외 기존879파일도 사본/제품이 같다. 근거는 `evidence/CODE-110/source-audit.json`, `protected-before.json`이다.

| 제품 새 파일 | 기능 |
| --- | --- |
| `Huntbound/Assets/Scripts/Delivery/RecoveryExpedition/Product/RecoveryActivitySettlement.cs` | CODE-105에서 검증하고 현 공용 정산에 반영된 원자 바인딩/V2 저장 규칙의 B 전용 어댑터. B 한 활동·한 보상 계약만 허용 |
| 같은 폴더 `RecoveryProductExecution.cs` | 실제 B session/seed/캡처 loadout·실행 hash 고정. 최종 명시 완료와 동일 영수증의 종료 어댑터. 닫기 전 RecoveryToken을 고정 |
| 같은 폴더 `RecoveryProductSettlement.cs` | 프로필/1-3 자격·단일 출정 확인, 등록/완료/실패·포기, 분리 파일 원장, 같은 출정 재시도/조회 |
| 같은 폴더 `DeliveryViewRecoveryProduct.cs` | B 전용 View partial. 실제 기존 session 입력/전투/방·환경 동기화, 지도·선택·보급·정산·재시도·복귀 |
| 같은 폴더 `HuntViewRecoveryProduct.cs` | 기존 타이틀 snapshot을 B 항목/분리 보관분/선택한 B 영수증으로 보완하는 partial과 B 출정/획득처/재조회 처리 |
| `Huntbound/Assets/Resources/Delivery/RecoveryExpedition/Product/SettlementContract.json` | 부품3·원단2·1등급 일반 방어구1의 시범 보상. 장비/재료/희귀도/슬롯 ID는 CODE-105 후보와 동일 |
| 같은 폴더 `SettlementPresentation.json` | 한글 상태/버튼/보상/별도 보관분 문구·저장 경로 |
| 같은 폴더 `Panel.uxml`, `RecoveryProductPanel.uss` | B 지도·상태·선택/정산 패널. UXML과 USS의 리소스 이름을 달리해 UX-026과 같은 충돌을 피함 |

공용 `DeliveryView.cs`, `HuntViewChapterDispatch.cs`, `RedeliveryActivitySettlement.cs` 및 C/재배달 구현·설정은 제품에서 수정하지 않았다. 현재 공용 어댑터가 재배달/C만 허용하고 작성권이 C에 있었으므로 B 전용 클래스에 같은 검증 규칙을 한 활동으로 제한했다. 공유 DTO와 실제 게이트 reader는 재사용한다. 정산 정책을 별도로 완화하지 않았다.

## 상태·입출력·저장 계약

- 신규 B 출정은 같은 프로필의 실제1-1/1-2/1-3 확정 기록을 읽는다. 기존 첫 배달/메인/재배달/C에 활성 session·미확정 저장이 있으면 B 시작을 거절한다. 미등록 상태에는 전투 입력/시계 진행을 열지 않는다.
- 출정마다 독립 run/generation, B 활동/계약 hash, content hash를 고정한다. `runtimeExecutionHash`는 해당 content hash와 실제 `RecoveryStart`(seed·loadout 포함)의 hash이며 B에서 필수다. 실제 방 전멸·생존은 보존한 Product Session이 판정한다.
- 입구 전투→선택적 임시 강화→안전/위험 경로→보급/전투→접근 전투→감독기 순서다. 원래 CODE-107 구성·수치와 흡수/회피/가로2타를 유지한다. 출정 중 임시 효과는 종료 때 정리한다.
- 보스 제압은 Eligible까지만이다. 명시 `반송품 회수 정산 확인`에서 영수증/재료/장비를 한 원자 저장으로 확정한 뒤, **닫기 전 고정 RecoveryToken**과 같은 run의 영수증으로 Closed로 바꾼다. 현재 Token을 닫기 뒤 revision으로 바꿔 재시도하지 않는다.
- 정상 저장은 `Application.persistentDataPath/DeliveryRecoveryProduct/v1/<profile>.json`이다. 실행 바인딩과 V2 원장 payload가 한 backend CAS에 포함된다. B 활동/원장 ID는 `REM_B_T1`/`REM_B_PRODUCT_REWARD_LEDGER_V1`, 외부 container는 `REM_B_PRODUCT_SETTLEMENT_V1`이다.
- 시범 지급은 정비 부품3·보강 원단2와 `REM_BODY_ARMOR_T1_STANDARD`/`REM_BODY`/`REM_COMMON`/tier1의 개별 장비1개다. 첫 배달 무기·배지·C 장신구를 대신 지급하지 않는다.
- B 부품과 기존 첫 정비/재배달/C 보관분은 합산하거나 서로 소비하지 않는다. 화면에 B 보관분·사용 연결 전, 방어구는 장착 연결 전이라고 명시했다. 이번 작업은 방어구 장착/강화 기능을 추가하지 않는다. 방어구의 새 그림을 만들어 냈다고 보고하지 않으며 전용 아이콘 없이 글자로 표시한다.
- 등록/완료/실패 저장 오류는 원래 session/token/계약을 유지한다. pending 중 닫기·새 출정이 막히고 `같은 출정 다시 확인`으로 재조회한다. 이미 확정된 영수증은 재지급/추가 장비 생성 없이 읽는다. 원장 손상/불일치는 새 기본 저장으로 덮어쓰지 않는다.
- B 영수증은 B 선택 상태에서만 기존 타이틀 영수증을 대체한다. 다른 콘텐츠를 선택할 때 B의 과거 영수증을 전역 최신 지급으로 덮지 않는다.

## 실제 검증과 근거

전용 사본은 `evidence/CODE-110/Huntbound`, 실제 사용자 파일과 다른 프로필/경로는 각 실행 폴더다. hidden batch D3D11/worker2로 실행했으며 MCP 공유 Editor에 연결하지 않았다. 사본에서만 MCP 패키지를 제외했고 제품 패키지는 그대로다. 실제 UIDocument callback과 전투 모델을 사용하고 Time.timeScale=0에서 .01초 전투/피격 시계를 진행했다. 실제 Unity Play loop도 진행했다. 물리 터치 입력은 아니다.

| 확인 | 실제 결과 |
| --- | --- |
| 실제1-2/1-3 경계 | CODE-104 seed의1-2만 완료한 파일에서 B 잠김·위조 출정 지급/등록0. 실제 `checkpoint13/chapter.json` 복사본에서 B 출정 가능. 이 회차에1-3 전투를 다시 수행한 것은 아님 |
| 등록 전 쓰기 실패 | B run은 유지되지만 원장 run0·전투 없음. 닫기 차단. 같은 run의 재시도로 실제 등록/전투 시작 |
| 안전 경로 | 임시 강화 없이 실제4전투 승리, 앞 보급30%, 한 통 이월. 보스 제압만으로 지급0 |
| 정산 응답 유실 | 실제 파일 지급 저장 뒤 IOException 주입. local Eligible·pending·닫기 차단 유지. 같은 출정 재시도로 원래 영수증을 읽어 Closed |
| 첫 지급/중복 | 부품3/원단2/방어구1. 동일 완료/영수증 재조회는 파일 및 쓰기 횟수 불변 |
| 위험 경로 | 최대HP+20% 선택, 위험3기 전투와 뒤 보급10%, 접근·감독기까지 실제4전투. 두 번째 다른 run으로 동일 보상1회 |
| 자연 실패/Restart | 실제 적 피해로 Failed, 신규 보상0. Restart는 새로운 run·입구·최대HP·미보관·임시 선택 없음. 이후 포기 기록1개 |
| 최종 B | 완료2·실패1·포기1의4개 실행/영수증. 부품6·원단4·서로 다른 방어구 instance2개. 기존 첫 정비 부품1·장착·손+1과1-3 기록 파일은 B 전후 바이트 불변 |
| 실제 타이틀/입력 | B 탭 실제 출정/복귀와 분리 잔액/세 품목 영수증. B overlay가 공격 버튼의 실제 panel.Pick 대상을 가리지 않음 |
| 재배달 회귀 | 기존 실제3방을 별도 run으로 완주·명시 정산. 소인 합금2 지급, B 파일 불변 |
| C 회귀 | 실제 CODE-104 checkpoint14 복사본으로 기존 C 메뉴 출정·실제2라운드·명시 정산. C 개별 장신구 지급, B 파일 불변 |
| 새 프로세스 | B6/4/2·구 지갑1·C/재배달 보관분과 원래 B 영수증/개별 instance ID 복원. 성장/UI/메인/B/C/재배달6파일 전후 바이트 불변. 읽기만으로 전투 시작0 |

최종 근거는 `play-fifth/result.json`·`result.txt`·`play-fifth-exit.json`(PID34196/0), `readback-ui/result.json`·`result.txt`·`readback-ui-exit.json`(PID33728/0), `verification-summary.json`이다. 재배달 이동 보조 CODE099 검사7개는94개와 별도로 사용했으며 같은 검사 수로 합쳐 세지 않는다.

직접 연 이미지는 초기 통과 구간의 `play-fourth/b-paid-20x9.png`, `b-unknown-16x9.png`와 최종 `play-fifth/b-risk-supply-20x9.png`, `readback-ui/b-reentry-16x9.png`, `b-receipt-wallet-16x9.png`, `b-receipt-wallet-20x9.png`다. 지급3/2/1과 현재6/4/2를 구분하고, 긴 설명/하단 품목은 기존 스크롤로 읽는다. 실제 스크롤로 방어구 지급1/보유2도 확인했다. 생성된 전체PNG를 모두 육안 검수했다고 보고하지 않는다.

## 발견·수정 기록

1. B 등록 저장 실패 시 아직 Battle이 없어서 첫 방 기본 arena가 남고 B 환경과 불일치했다(`play-third.log`). B 전용 Initialize에서 session의 외부 arena/playerSpawn/최대HP를 사용하는 안전 표시를 준비했다. 같은 등록 실패→재시도까지 최종 통과했다. 적/플레이 규칙이나 공용 환경 코드는 바꾸지 않았다.
2. 정산 복귀 버튼이 Close 후 Render를 다시 호출해 ProjectSignal null 오류가 났다(`play-fourth.log`). B 버튼 wrapper가 disposed 뒤 Render를 호출하지 않도록 수정했다. 최종 두 번 지급·실패/포기 복귀에서 통과했다.
3. 새 패널의 전체 화면 TemplateContainer는 pickingMode Ignore로 두어 빈 영역이 기존 터치 버튼을 가리지 않게 했다. 최종 actual panel.Pick 검사로 공격 버튼 도달을 확인했다.
4. 초기 새 meta 생성의 guid 줄 형식 오류로 새 partial이 import되지 않아 CS0759가 발생했다(`play-first.log`). **이번 작업이 생성한 meta만 같은 GUID 값으로 형식을 수정**했다. 기존 meta는 변경하지 않았다. 최종18파일/메타와 import/컴파일을 확인했다.
5. 초기 검수 모달 잠김은 전용 중앙 저장 factory 누락이었다(`play-second`/`play-diagnose`). 검수 프로필에서만 명시한 저장을 제공했고 제품 중앙 코드는 변경하지 않았다.

최종 로그에는 Unity SearchDatabase 초기 인덱싱 ArgumentOutOfRangeException이 남아 있으나 컴파일/검수/종료를 차단하지 않았다. Console 오류0이라고 보고하지 않는다.

## 통합 담당의 연결 작업

검수 사본의 호출 위치는 **`evidence/CODE-110/Prepare-Clone.ps1`과 `host-hooks.json`**에 있다. 이 파일은 복사/검수용이며 제품에 스크립트를 실행해 사본 경로를 덮어쓰는 방식으로 통합하지 않는다.

1. 공용 View 작성권 반환 뒤 OpenMode/Initialize의 B 진입 인자, 초기화/Build, Command·PressSpecial/Flush·Tick, Sync/Render, Restart/Close/Dispose를 연결한다. 기존 C의 분기/피드백 시계를 보존한다. 새 B 호스트 partial은 사본 `Assets/Scripts/Delivery/RecoveryProductHostHooks.cs`의6행 예시처럼 `OpenRecoveryProductHost`를 구현한다.
2. 기존 타이틀 `ReadChapterProduct` 결과를 `DecorateRecoveryProductTitle(...)`로 보완하고, `RequestChapterProduct`의 모달 존재 확인 뒤 `TryHandleRecoveryProductRequest(request)`를 연결한다. 새 B가 활성 상태면 다른 출정은 기존 View 단일 소유자 검사와 B HasPending으로 막는다. 낮은 수준의 다른 context 직접 Start에도 같은 전역 단일 출정 정책을 적용할지는 통합 작성 범위에서 함께 확인한다.
3. 새 Resources/meta를 유지하고 현재 실제1-3 프로필에서 B1·정산·재진입과 기존 C/재배달을 최종 결합 검수한다. 공용 작성 전 단계이므로 GAME/TASKS를 이 담당이 완료로 바꾸지 않았다.

미검증/제외: 미완료 B 전투 자체의 프로세스 중단 복원, 기존 지갑 병합/마이그레이션, 방어구 장착/정비·효과, 다른 seed/모든 임시 강화 조합, 물리 터치·사람 청취·APK. 확정 영수증 재실행 복원은 검증했으나 진행 중 Exploring/Eligible에 영수증이 없는 저장은 안전하게 잠기며 이를 자동 새 출정으로 덮지 않는다.

## AI 작업과 판단

사용자의 기본 가로2타·배지 제거·기존 작업 보존과 통합의 CODE-110 작성 범위를 따랐다. AI가 신규 B 전용 코드/데이터/partial·검수기·이 기록을 작성했고, 시범 수량은 배정값을 사용했다. 새로운 세계관/인물·수급량·강화 효과를 사용자 확정으로 추정하지 않았다. 별도 예약·OS 루프는 만들지 않았다. 다음 우선순위는 **공용 훅 인수와 최종 제품 결합 검수**다.

예약 후속 확인: 이 배정의 94/19검사 통과와 통합 전달 완료를 확인했다. 완료된 검수를 반복하지 않고 CODE-110 점검 예약 b-5만 삭제했으며 도구의 삭제 완료 응답을 확인했다.

