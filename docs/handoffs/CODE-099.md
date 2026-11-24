# CODE-099 준비 인계 · 1장 6스테이지와 해금 연결점

**최신 결과: 제품 연결1차 구현·격리 Play 검증 완료, 통합 대기.** 승인된 기존1-1 확정 영수증→실제1-2 3방→명시 확인→CODE-100 원 run 영수증 재조회→재배달 자격/1-3 미연결 표시를 연결했다. 이번 제품 결합 검증은 **364개 단언 / 45 PNG / Unity4회 종료0**이며, 아래의 과거 정적8건·preflight343개와 별개다. 제품 단계의 상세는 마지막 ‘제품 연결1차’ 절을 따른다. 공유 DeliveryView.cs의 이번 작성권을 통합에 반환하며 CODE-102 훅은 아직 병합하지 않았다.

## 초기 준비 기록

2026-11-20 KST, 코딩대화 Codex. 기준 `D:/StealTheMove`, develop `587bd3eccf48a95ee826664cc9880160c06860ba` 위 기존 미커밋 변경. [INT-055](../tasks/INT-055.md)·[CODE-099](../tasks/CODE-099.md)에 따른 **준비분 인계 완료 / 제품 구현은 선행 인수·작성권 배정 대기**다. 이번 수정은 이 문서와 `evidence/CODE-099/`뿐이다. 제품 코드·데이터·다른 카드·GAME/TASKS·공유 Editor·APK는 수정/실행하지 않았다.

## 확인한 현재 연결

| 경계 | 실제 위치와 현행 동작 | 1-2/6스테이지 연결 시 필요한 변경 제안 |
| --- | --- | --- |
| 출정 화면 읽기 | `HuntViewChapterDispatch.cs:52`의 ReadChapterProduct는 첫 배달 activity 1개와 미연결 B/C 2개를 구성. `:83` revision도 첫 배달 원장/UI 문맥 중심 | 승인된 스테이지 카탈로그와 완료 읽기 모델로 Main offer 6개 생성. ID·완료·진입 가능·실제 실행 연결·잠김 이유를 구분하고 완료 원장 revision/카탈로그 버전도 화면 revision에 포함 |
| 출정 요청 | 같은 파일`:86` RequestChapterProduct, `:94`에서 settings.activityId 외 거절하고 `:95` BeginHunt로 전달 | 버튼 표시와 별개로 요청 시 최신 프로필·선행 완료·미확정 저장·실행 연결을 다시 검사. 알려지지 않은 ID·타 프로필·가짜 Allowed 플래그는 거절 |
| 첫 배달 | `HuntView.cs:256` BeginHunt→`:260` OpenBakeryTutorial. `DeliveryBakeryGrowthProduct.cs:61` Start는 기본 BakeryTutorialLoader만 사용 | 1-1 경로·첫 보상·장착/정비·도입은 그대로 두고 1-2를 별도 실행 경계로 추가. FirstRoom이나 기존 기본 출정 resource를1-2로 갈아끼우지 않음 |
| 맵/전투 | BakeryTutorialDefinition`:23/:27/:76`은 정확히3방·2출구·1/2/1 적·한 보스, DeliveryConfig/SupervisorConfig만 허용. DeliveryRegionDefinition`:62`도 안전 시작방·보스1방을 요구 | Bakery와 Region JSON 어느 쪽에도 보스 없는1-2를 그대로 로드할 수 없음. 기존 토큰·단일 출구·전투 결과 적용 방식을 참고하되 새 메인 stage 정의/runner/완료 어댑터를 별도 소유 범위로 배정. 구 정의 검사를 완화하지 않음 |
| 기존 창고 | `DeliveryWarehouseSession.cs:118`은 route별 맵/encounter를 읽지만`:153`에서 기존 ProgressIntegration.ValidateRoute 호출. Integration`:42/:43`은 warehouse-main/grid 두 활동만 허용 | 임의 stage route를 OpenProductRegion에 넣으면 제품 계약 검사에서 거절됨. stage 전용 등록/완료 바인딩이 먼저 필요하며 구 창고의 ID·입장·저장을 재사용해 해금을 우회하지 않음 |
| 첫 배달 확정 완료 | BakeryGrowthBridge`:82` Observe는 Eligible까지, `:97` ConfirmCompletion→`:143` ledger.ConfirmDelivery 이후 세션 완료. 기존 View는 확정 receipt 뒤 BakeryCompleted 이벤트 발행 | 1-1 승인 매핑이 주어지면 확정 영수증으로만 읽기 모델에 반영. View 이벤트는 화면 갱신 힌트로 쓰고 재실행 복원 근거는 저장된 완료 기록으로 함 |
| V1 성장 저장 | Growth/DeliveryGrowthLedger`:156/:159`은 단일 설정 activity만 허용, `:279`는 기존 contractJson 일치 요구. 최초 지급·손 정비 계약과 해시를 고정 | InitialContract의 activity/map/completion을 바꾸면 기존 프로필과 충돌. 여기에6스테이지/새 재료 지급을 임의 추가하지 않음 |
| 기존 B/C 검수 | GrowthLedgerV2/VerificationIntegration/DeliveryGrowthBCVerification은 TEST 조합 전용. C의 OpenSealChallengeVerification은 Editor/CODE-093 격리 경로 전용 | 화면 해금만으로 제품 실행·지급을 주장할 수 없음. 승인된 B/C 제품 실행/계약 어댑터가 없으면 해금 자격과 ‘실행 미연결’을 함께 표시하고 출정은 막음 |

ChapterDispatchScreen은 이미 같은 Main mode의 offer 목록을 순회한다. 단순히6개 행을 보이는 데 새 탭 enum은 필요하지 않다. ‘추천 다음 임무/완료 표식/선행 스테이지로 이동/잠김 사유/정산 후 복귀 선택’의 표현은 UX-025 인수 뒤 조정한다. Prerequisite 요청은 현재 첫 배달 ID로만 돌아가므로 실제 미충족 선행 ID를 찾는 경계도 바뀌어야 한다. UI Allowed/Linked는 표시 값이며 제품 진입 권한의 권위로 삼지 않는다.

## 저장 권위와 호환 위험

실제 저장이 한 파일에 모여 있지 않다. 첫 배달 성장은 `DeliveryGrowth/v1/<profile>.json`, 성장 UI 승인 문맥은 `DeliveryGrowthUI/v1/<profile>.json`, 기존 창고는 `DeliveryProgress/v1/<profile>.json`이다. 모두 Application.persistentDataPath 아래이며 IDeliveryProgressStore.Read/CompareExchange가 기존 원자 교체 경계다. Read의 null은 진짜 부재이고 손상·I/O 실패는 예외다. 읽기 실패를 미완료/새 프로필로 바꿔 잠금을 풀면 안 된다.

V2에는 HasCompletion/CanEnter/BeginRun/Complete 및 불변 writer 선택 도구가 있지만 현행 타이틀/첫 배달의 기본 writer가 아니다. TEST B/C catalog·새 프로필 선택을 실제 사용자에게 자동 적용하거나 기존 V1을 새 빈 원장으로 대체하지 않는다. DES-067의 승인된 독립 완료 읽기/쓰기 API와 경로·프로필·계약 버전을 받은 뒤 하나의 권위를 정한다. 한 완료를 ‘첫 보상 지급 파일’과 ‘해금 파일’에 무관한 두 번 쓰기로 처리하면 중간 실패가 생기므로, 승인된 원자 계약 또는 확정 receipt를 재조회하는 멱등 복원 계약이 필요하다. 이 준비 작업은 새 저장 포맷을 확정하지 않는다.

특히 구 warehouse-main 완료를1-6 완료, 기존 warehouse-grid 개방을 새 B 개방, V1 회수봉을 임의1등급/일반으로 환산하지 않는다. 구 첫 배달 Completed와1-1의 동일성도 DES-067의 명시적 매핑으로만 사용한다. Exploring/Eligible·미확정 승인·단순 전투 승리·보유 장비·정비+1은 완료 증거가 아니다. B/C 보상은 해금 때 소급 지급하지 않는다.

## 인수 후 최소 구현 순서 제안

1. DES-066의6개 고정 stage ID/순서/선행/실제 resource와 DES-067의 completion ID·버전·writer/프로필·구 기록 매핑을 대조한다. 각 stage 실행 연결과 완료 계약을 따로 검증한다. 카탈로그 오류·누락 resource는 미연결/오류로 남기고 임의 기본 출정으로 대체하지 않는다.
2. 먼저1-1 확정 완료 읽기→1-2 진입→실제 룸 진행→완료 확인→재진입 후 완료 유지의 수직 경로를 구현한다. 기존1-1 factory/원장을 유지한 채 새 stage runner 및 승인된 완료 어댑터를 쓴다. 추가 지급 수량·최초/반복 정책은 DES-067 인수 전 정하지 않는다.
3. 1-2의 원거리 봉인탄은 CODE-098 납품 attack/resend/profile ID와 등록 API를 받는다. 현재 WarehouseSealer.json의 sealer-shot은 **absorbable:false**이므로 원래 빨간 탄을 보라 탄으로 이름만 바꿔 수업을 대체하지 않는다. 통합 작성권 없이 전투 파일을 수정하지 않는다.
4. 승인된 나머지 stage 자산을 차례로 연결한다. 확정 완료1-2→재배달,1-3→B,1-4→C를 읽고, 선형 Main의 다음 stage는 해당 선행 완료만 요구한다. B/C 완주를 메인 필수 조건으로 추가하지 않는다. 자산·제품 지급 경계가 없는 행은 미연결로 유지한다.
5. 타이틀 복귀/앱 재시작 때 완료 원장을 다시 읽어 잠금과 다음 임무를 복원한다. 미확정 요청은 같은 operation/run ID로 조회·재시도하며 새 출정으로 덮지 않는다. 정산·비교·재진입 조회는 지급 writer를 다시 호출하지 않는다.

제안하는 작성권 묶음은 (a) HuntViewChapterDispatch와 Product 문구/새 stage catalog, (b) 신규 stage runner·완료 어댑터·데이터, (c) 공유 HuntView/DeliveryView의 신규 진입·수명주기 훅이다. (c)는 통합이 배정·순서를 확정해야 한다. Bakery/창고/V1/V2 writer·전투 파일을 일괄 위임된 것으로 간주하지 않는다. 미연결 stage를 그려 놓는 것과 실제 실행을 인수하는 시점을 분리한다.

## 선행 인수에 필요한 값

| 담당 | 반드시 받아 대조할 내용 |
| --- | --- |
| DES-066 | 6개 stage의 고정 ID/표시명·순서·방/출구·완료 목표·맵/encounter/배경 resource, 특히1-2 실제 방별 데이터 및 기존 자산 대응 |
| DES-067 | 확정 완료 읽기/쓰기 및 같은 요청 재조회 API, 프로필/저장 경로·버전·권위,1-1/구 창고 매핑 여부, Eligible/Completed/오류·재시작/중복 계약, 단계별 해금 ID, 최초/반복 지급 정책과 writer 소유자 |
| UX-025 |6스테이지 선택·다음 임무·잠김/미연결/오류 구분·미충족 선행으로 이동, 재배달/B/C 해금 안내, 정산/목록 복귀·선택/포커스,16:9/20:9 기준 |
| CODE-098/통합 | 흡수 가능 봉인탄의 실제 공격/재발송 ID·등록 API·첫 유예, stage의 제품 경로 작성권과 공유 Editor/검증 시간 |

최초 준비 조사 때 세 인계 파일이 없었고, 준비 중 DES-066이 도착해 아래와 같이 추가 대조했다. 그 시점에는 DES-067·UX-025가 없었다. 이후 도착분 확인과 독립 시제품 결과는 문서 마지막의 후속 인계를 따른다. 파일 도착만으로 인수·제품 작성권이 자동 부여되는 것은 아니다.

### DES-066 도착분 추가 대조

[DES-066](DES-066.md)의6스테이지18방은 콘텐츠 담당의 첫 제작 제안이며 사용자 확정 총방 수로 올리지 않는다. 1-2는 `evidence/DES-066/Stage12/Stage12.draft.json`에 D66_12_R1/R2/R3, 전투 적1/1/2, 단일 출구2개, 마지막 구호품 회수 확인으로 구성되어 있고 **보스가 없다**. 설계용 schema는 `DES066-design-plan-v1-NOT-runtime-import`다. D66 ID는 후보이며 제품 activity/completion ID로 임의 채택하지 않는다.

방1/2/3 환경 후보는 WarehouseMelee/Mixed/Inspect를 복제한 `Stage12/Environment/D66_12_R*.json`이다. 실제 스테이지 환경 등록에 새 room ID를 연결해야 하고 기존 MAIN_WH_*/BAK_* 환경 목록을 바꾸지 않는다. 좌표 x,z는 runtime Vector2에 연결할 때만 z→y로 변환한다. HP와 미사용 한 통 이월, 문 이동 시 잔류 공격/입력 정리, 전멸+생존 및 마지막 확인이 추가 검증 조건이다. 흡수 횟수를 완료 필수 조건으로 하지 않는다.

보라 역할 `S_PURPLE_PENDING_CODE098`와 null combatResource/profileId는 미납 선행을 나타내는 설계 별칭이다. 실제 CODE-098 등록 ID가 와야 방1/3을 실행할 수 있다. 재배달은 같은 맵의 별도 activity이며 정비 부품+소인 합금 수량은 아직 null이다. 초회1-2 완료를 반복 지급 run으로 대체하거나 기본 부품4/회수봉을 다시 지급하지 않는다.

따라서 최소 제품 배정은 ‘DES-066 JSON을 기존 로더에 그대로 연결’이 아니라 **새 메인 stage 정의·runner와 DES-067 완료 계약의 작은1-2 어댑터**다. 이는 준비 인계의 보완이며 아직 구현하지 않았다. [des066-review.json](../../evidence/CODE-099/des066-review.json)에 해당 후보 JSON과 실제 기존 Region 제한의 해시/줄 번호를 남겼다.

## 후속 검증 계획 · 아직 미실행

| 묶음 | 조건과 기대 결과 |
| --- | --- |
| 새 프로필/구 프로필 | 새 프로필은 승인된 시작 stage만 실행. 구 첫 배달/창고 Completed는 명시된 동일 임무만 매핑, 미매핑·손상·미확정 기록으로 새 해금/보상 없음 |
|1-1 보존 | 기존 타이틀/새 출정 화면 모두 첫 배달, 자루 도입 정상/스킵·입력 해제·3방·첫 장비1/부품4·정비 비용3·다음 피해12→15, 흡수/재발송24 유지 |
|1-2 실제 실행 | 첫 완료 확정 전 직접 함수/위조 ID/과거 snapshot 요청 거절. 확정 후 승인 맵·방·선형 단일 출구·돌진/흡수 가능한 탄·보라/위험 표식·빈 보관/유예/피격·성공/패배·재시작 검증 |
| 확정 경계 | 보스/방 승리 및 Eligible만으로 다음 해금 안 됨. 완료 확인 성공 후 원장 재조회에서만 다음 임무/재배달/B/C 개방. 지급은 계약 수량과 같은 원천 확인 |
| 실패와 중복 | 완료 쓰기 전 실패·쓰기 성공 후 응답 유실·중복 확인·오래된 revision·타 프로필·다른 run·죽은 세대 이벤트에서 중복 지급/우회 없음. 같은 ID로 복원 |
|6스테이지 해금 | 승인 ID 기반1-2/1-3/1-4 완료가 각각 재배달/B/C만 개방. B/C 미완주 상태에서도 메인 선형 진행 가능. 미래 stage·다음 장/등급이 일괄 열리지 않음 |
| 읽기/복원 | 정산 재열기·타이틀 복귀·프로세스 재실행으로 동일 완료/잔액/장착/정비 유지. 조회 전후 저장 바이트/수정 시각 대조, 별도 프로세스에서 재독해 |
| UI/공유 회귀 |16:9/20:9,6행 스크롤·긴 한국어·선행 이동·정산 뒤 선택·더블 탭·모달 아래 입력·포커스/안전 영역. 기존 창고 본선/격자·중앙·B/C 검수 진입도 각 원장으로 회귀 |

실행은 전용 evidence 프로필/가짜 실패 store를 주입한 격리 Unity에서 단계적으로 수행하는 안이다. 공유 Editor와 APK는 통합 소유다. 기존 CODE-094/096의 검증은 하네스 참고자료이며 이번 새1-2/해금 검증 통과로 재사용하지 않는다.

## 이번에 실제 수행한 검증과 증거

[static-audit.py](../../evidence/CODE-099/static-audit.py)를 실행해 실제31개 소스/데이터/카드의 해시·줄 번호 연결점과 JSON을 수집했다. [source-audit.json](../../evidence/CODE-099/source-audit.json)의 **정적 사실8건 일치**가 이번 실행 결과다. 첫 배달 단일 activity, 창고2개 route, 튜토리얼3방/2출구 및1/2/1 제한, UI와 V1 원장의 타 activity 거절, 기존 봉인탄 흡수 불가, B/C TEST 전용을 확인했다. 이는 컴파일·플레이 테스트8건을 통과했다는 뜻이 아니다. Unity·새1-2·지급·마이그레이션·APK는 미실행이다.

AI가 조사 스크립트와 이 연결 제안을 작성했다.6스테이지/해금 순서는 INT-055의 지시이며 저장 권위·새 API 이름/자산·지급 값은 AI가 확정하지 않았다. 기존 변경을 보존하고 역할·AI_VERIFICATION_GUIDE를 읽었다. 통합 담당에게 준비분 검토와 선행 인수 뒤의 파일 소유권 배정을 요청한다.

## 후속 배정 · 독립 Stage12 preflight 완료

통합이 ‘제품 작성권 없이 evidence 내부에서 독립 stage 정의/runner와 가짜 전투 경계부터 확인’하도록 추가 배정했다. **독립 시제품 인계 완료 / 실제 제품 연결은 미구현**이다. 산출물은 [preflight](../../evidence/CODE-099/preflight/)의 StageDefinition.cs, StageRunner.cs, Program.cs, Console csproj/NuGet.Config, 재현 실행기와 README다. 기존 로더·게임 코드·실제 사용자 저장을 연결/수정하지 않았다.

정의는 DES-066의 실제 draft를 읽어3전투방·적1/1/2·단일 출구·보스 없음과 이월/완료 조건을 확인한다. 방마다 현재 BattleLease와 runner/run/세대/entry/stage/room 토큰을 고정하고 가짜 BattleReport만 받는다. 전멸과 생존이 확인돼야 중간 출구를 열고, 마지막 방은 AwaitingConfirmation에 멈춘다. 명시 회수 확인 뒤 **메모리 Eligible까지만** 전이한다. Completed·지급·해금·영구 저장 API는 의도적으로 작성하지 않았다.

HP와 미사용 보관 payload는 새 방의 가짜 전투 입구에 그대로 전달한다. 보관은 TEST 이름·원 role/방·캡처 ID만 가진 불투명 fixture이며 실제 보라 탄 구현이 아니다. 사용돼 null이 되면 다시 채우지 않는다. 실패는 남은 보관과 가짜 입력/잔류 탄을 정리하고, 재시작은 새 run/세대·첫 방·HP최대·빈 보관·빈 방 완료로 만든다. 마지막 적 처치와 HP0이 겹치면 실패 우선이다.

### 실제 실행 결과

- .NET SDK10.0.300 / Release 컴파일, [final/run.log](../../evidence/CODE-099/preflight-results/final/run.log): **343개 단언 PASS**, [exit.txt](../../evidence/CODE-099/preflight-results/final/exit.txt) 종료0. [result.json](../../evidence/CODE-099/preflight-results/final/result.json)에 실행 환경·단언 목록과 상태 전이31개, DES-066 입력 해시가 있다. 독립 조건343가지/Unity Play343회를 뜻하지 않는다.
- 확인 범위: 실제 draft 파싱, HP/보관/도착점 이월, 가짜 입력/탄의 terminal 정리1회,3방 각각 실패·마지막 막타/사망 동시, 실패 후 첫 방 초기화, 이전 방/죽은 세대·타 runner·위조 lease·닫힌 세션 콜백 거절, 같은 결과 중복과 동일 ID payload 변경·다음 문에 이전 요청 재사용 차단, 마지막 적1기만 죽인 결과 차단, 제압순서2종과 흡수0회 모두 Eligible 가능, 조기 문/조기 확인 차단, 정의 오류10종과 문 경계.
- 초기321개 성공 결과는 `preflight-results/initial/result.json`에 남겼다. 이후 보관 중 실패·request ID 재사용·비정상 결과/적 key 중복 검사를 보강한 최종343개만 인계 수치로 사용한다. 제품 결함을 발견/수정했다고 보고하지 않는다.
- 결과의 입력 SHA256은 DES-066 draft 실제 파일과 일치한다. [input-hashes.json](../../evidence/CODE-099/preflight-results/final/input-hashes.json)에 실행 소스·프로젝트·설정 해시를 기록했다. 관찰 대상31개 중 제품 파일 해시 변화는 없고, 통합이 갱신한 CODE-099 카드만 바뀌었다. [observed-source-changes.json](../../evidence/CODE-099/preflight-results/final/observed-source-changes.json)을 참고한다. 저장 파일/API 호출 자체가 없는 모델이다.

재현: 작업 루트에서 `powershell -NoProfile -ExecutionPolicy Bypass -File evidence/CODE-099/preflight/run-preflight.ps1 -RunName <새이름>`. 기존 출력은 덮어쓰지 않는다. .NET10/System.Text.Json/record 기반 격리 원본이며 Unity API/컴파일 호환 또는 실제 DeliveryRun 결과 연결은 아직 확인하지 않았다. FakeBoundary의 정리 콜백은 동기·무예외 stub이므로 엔진 정리 실패/롤백도 미검증이다. 가짜 탄 정리를 실제 Unity 잔류 탄 제거로 보고하지 않는다.

### 도착한 선행과 CODE-100 조기 API 대조

시제품 수행 중 DES-067·UX-025·CODE-098 인계가 도착했다. DES-067은 `StageAccessModel.Evaluate(profileId)`의 읽기 모델이며 정확한 source/completion/contract/version과 검증된 Completed만 인정한다. UX-025는 해금 자격과 제품 연결 여부를 분리하고, 완료 저장 성공 전에는 UI 해금을 바꾸지 않는다. CODE-098의 보라 탄은 아직 evidence/prototype 납품이므로 이 시제품에 실제 전투가 연결된 것으로 올리지 않는다. 각 담당의 기존 Unity 결과를 이번 runner의 검증 수치에 합산하지 않는다.

최신 카드가 지정한 [CODE-100 조기 API](CODE-100.md)도 읽었다. 조기 문서는 아직 작업 중이며 후보 ID/토큰을 확정 제품 코드에 복사하지 않는다. 향후 연결은 다음과 같다.

1. 실제 runner 생성 시 승인된 stage/contract/catalog/domain/profile/hash/세대 stamp를 고정하고 **Register 성공 및 최신 선행 확인 후** 전투를 시작한다. 현재 가짜 runner 생성자는 즉시 가짜 첫 방을 시작하므로 제품 진입 등록을 대신하지 않는다.
2. 마지막 회수 확인의 메모리 Eligible은 명시 종료의 후보 신호다. 실제 DeliveryRun 결과/생존/전체 방 증거가 바인딩된 CODE-100 evidence로 Confirm해야 한다. 현재 preflight의 TEST payload/가짜 Won/표시 stageKey `1-2`/RoomToken을 Product evidence나 writer token으로 사용하지 않는다.
3. Confirm 응답 불명은 같은 token/run의 Receipt 재조회로 해결하고, 확정 완료 영수증이 읽힌 뒤 DES-067을 재평가해 다음 임무·재배달/B/C UI를 갱신한다. 새 run·빈 원장·기존 첫 지급 재발급으로 우회하지 않는다.
4. 실패/포기는 CODE-100의 EndWithoutCompletion 계약과 대조해야 한다. 현재 RestartAfterFailure는 메모리에서 새 run을 만드는 검증 API이며, 제품에서는 기존 run의 종결/등록 상태가 확인되기 전 새 run을 시작하면 안 된다.

다음 우선순위는 CODE-100 **최종 실행 검증 인계** 및 통합의 제품 stage runner/공유 View·카탈로그 작성권 배정이다. 그 전에는 독립 원본을 제품 Assets에 복사하거나 저장 writer·실제 보라 탄·UI를 연결하지 않는다. 이번 시제품은 가짜 경계만 검증했으며 Unity·터치·영구 해금·새 지급·APK는 계속 미실행이다. AI가 독립 원본·가짜 검증·이 후속 인계를 작성했고 사람의 플레이 성공이나 제품 승인을 추정하지 않았다.

## 제품 연결1차 · 실제1-2 완료 기록

통합이 CODE-100 최종88/40과 preflight343을 인수한 뒤 최신 카드로 제품 작성권을 배정했다. CODE-101 최종 제품 규칙/이월 API도 읽고 실제 등록 파일을 사용했다. **제품 연결1차 통합 대기**이며 1-3 이후·재배달/B/C 실행 및 새 지급은 미연결이다. 기존1-1·창고·원장·전투 모델·환경/흡수 표시 모듈을 수정하지 않았다.

### 변경 파일과 게임 연결

| 경로 | 실제 변경 |
| --- | --- |
| `Huntbound/Assets/Scripts/Delivery/ChapterStages/` 및 meta | CODE-100 ChapterCompletionWriter/ChapterReadSources와 DES-067 StageAccessModel을 바이트 그대로 승격. 신규 ChapterStageDefinition/Session/Product는 실제 전투 세션·프로필별 등록/완료/같은 요청 재조회 연결 |
| `Huntbound/Assets/Resources/Delivery/ChapterStages/` 및 meta | Product Contracts/Access/Presentation, 실제 Stage12의3방·2출구·적1/1/2, 독립 Environment-D66_12_R1/R2/R3. DES-066 환경 placement는 유지하고 전용 standalone 문맥으로 변환 |
| `Huntbound/Assets/Scripts/HuntViewChapterDispatch.cs` | 데이터 기반6개 메인+별도 재배달/B/C offer, 정확한 완료/미연결/잠김·원 영수증 표시, 요청 시 재검증, 다음 임무 선택/스크롤과 실제1-2 진입 |
| `Huntbound/Assets/Scripts/Delivery/DeliveryView.cs` | Stage 선택 인자·초기화/입력/업데이트/Run 교체/렌더/재시작/완료/종료 호출만 추가. 기존 C·Bakery/Intro·LemMotion·흡수/탄 표시 본문은 유지 |
| 신규 `Huntbound/Assets/Scripts/Delivery/DeliveryViewChapterStage.cs` 및 meta | 기존 카메라·전투 HUD·피격 표시를 사용한 stage 전용 입력/문/생명주기, 독립 환경 등록, 완료 확인/같은 기록 재조회/출정 목록 복귀 |

현재 1-1은 기존 activity `bakery-first-delivery`와 V1 경로를 그대로 실행한다. 실제 첫 지급 Completed 영수증만 같은 임무 MAIN_1_1로 읽는다. 새1-1 행·보상·등급 승격·구 창고 매핑은 없다. Product metadata는 `REM_CHAPTER1_COMPLETION_V1`, Access는 `REM_CHAPTER1_ACCESS_V1`, 명시 매핑 승인은 `INT055_CODE099_SAME_FIRST_DELIVERY`로 등록했다. 계약/완료/종료 ID·version은 CODE-100 최종의 REM_MAIN_* 계약을 유지했다. 이 채택은 이번 통합의 제품1차 배정에 따른 것이며 과거 후보 검증이 스스로 제품 승인이 된 것은 아니다.

새 완료 파일은 `Application.persistentDataPath/DeliveryChapterCompletion/v1/<profile>.json`이다. 기존 IDeliveryProgressStore atomic envelope를 주입해 CODE-100 writer가 이 파일만 쓴다. 첫 원장은 현재 선택된 기존 성장 원장의 전체 검증 snapshot으로 읽기 전용 참조하며 기존 DeliveryGrowth/DeliveryGrowthUI/DeliveryProgress 경로를 바꾸지 않았다. 새 완료 로그에는 재화·장비·정비 필드/지급 호출이 없다. CODE-100 원본3개 일치는 최종 summary에서 검사했다.

### 실제 세션과 저장 경계

1-2는 DeliverySealerConfig.RegisterInto 뒤 DeliveryPurpleSealerConfig.RegisterInto로 실제 빨강/보라 정의를 함께 등록한다. 방별 실제 DeliveryRun에 적을 배치·ConfigureEnemy하고 원래 유예를 각 방 Time0부터 시작한다. 두 번째 적을 만들 때 private run의 spawn template enemyHealth만 잠시 바꿔 AddEnemy의 MaxHealth를 데이터대로 고정하고 복원한다. 그래서 마지막 혼합 방의 MaxHealth는48/36이며 전역 설정을 덮어쓰지 않는다. 시작 장착의 기본 피해 보너스도 한 번만 캡처해 방마다 유지한다.

writer Register의 같은 stamp/token 저장 확인 전에는 입력/전투 시간을 막는다. 실제 Finished 콜백의 source Run·방 token·원 Result 동일성, 전멸·생존을 확인한 방만 증거로 쌓는다. 피격 표시 수명이 끝나면 `Won.Result.StoredAttack`과 HP를 TryRestoreEntry로 navigation에 넘기고, 실제 문 이동 뒤 새 전투에 다시 복원한다. CODE-101이 경고한 돌진 전용 RegionRun.CopyStored를 거치지 않는다. 방 전환 시 이전 입력/실제 탄은 정리하고 old Run 구독을 해제한다.

마지막3방 증거와 생존이 있어도 AwaitingConfirmation에 머문다. ‘구호품 회수 · 완료 기록 확정’을 눌러 실제 세션의 명시 종료를 관찰한 뒤 writer Confirm을 호출하며, **원래 RunId로 Receipt를 다시 읽은 후** Completed를 표시한다. 반영 후 응답 유실은 같은 세션/stamp/token에 고정하고 입력·재시작/종료를 막아 ‘같은 출정의 기록 다시 확인’으로 조회한다. 실패/포기는 EndWithoutCompletion이 확정돼야 새 run을 시작한다.

MAIN_1_2 확정 뒤 MAIN_1_3 진입 자격과 REDELIVERY_T1 자격을 읽지만 양쪽 실행은 Linked=false/Allowed=false다.1-3~1-6과 B/C도 실제 경로가 생기기 전에는 실행할 수 없다. Source의 Allowed만 신뢰하지 않고 실행 요청 시 최신 완료·미확정 기록·제품 resource를 다시 검사한다. B/C 완주를 메인 선행으로 추가하지 않았다. 새 재료는 잔액/획득처 미연결을 유지하며 보상을 추정해 그리지 않는다.

### 이번 제품 단계에서 실제 실행한 검증

Unity6000.4.7f1의 별도 `evidence/CODE-099/Huntbound`를 사용했다. 실제 Hunt 씬·타이틀 버튼과 DeliveryView/DeliveryRun/첫 보상·정비·신규 writer를 실행했고, 모든 성장/중앙/새 완료 저장은 evidence 하위 전용 프로필로 주입했다. 기존 사용자 파일·공유 Editor/MCP·APK는 사용하지 않았다.

| 실행 | 결과/증거 |
| --- | --- |
| 기존+신규 제품 Play | **주 하네스336 + 방/문 보조7 =343 단언**,38 PNG, [product-final/result.json](../../evidence/CODE-099/product-final/result.json), [stage-checks.json](../../evidence/CODE-099/product-final/stage-checks.json), [로그](../../evidence/CODE-099/product-final.log), 종료0 |
| 새 프로세스 실제 완료 프로필 재진입 | **14 단언**,5 PNG, [reentry-final](../../evidence/CODE-099/reentry-final/result.txt), 종료0. 실제 위 실행의 기존/신규 저장을 그대로 읽어 다음1-3 기본 선택, 재배달 자격·실행 미연결, B/C 잠김 및 세 파일 바이트 불변 확인 |
| 미종결 checkpoint 격리 조회 | **7 단언**,2 PNG, [interrupted-final](../../evidence/CODE-099/interrupted-final/result.txt), 종료0. 실제 완료 로그 사본의 마지막 Completed 이벤트를 제외하고 envelope hash를 다시 만든 **명시 fixture**. 새 출정/가짜 완료를 막고 원 run 조회만 수행하며 파일을 바꾸지 않음. 실제 앱 강제종료/자동 복원 시험이 아님 |
| 새 batch 프로세스 모델/파일 재독해 | [readback-final.log](../../evidence/CODE-099/readback-final.log), 종료0. 기존 성장 장비1·부품1·손+1·완료2, 신규 완료 revision4·Failed1+Completed1·원 run 영수증1,1-3/재배달 자격·B/C 잠김, old/new 파일 바이트 일치. 이 묶음 검사를 단언 수에 임의 가산하지 않음 |

최종 합계는 **364개 실행 단언 /45 PNG /4개 Unity 프로세스 종료0**다. preflight343·이전 product-initial/reviewed 성공 수와 CODE-100/101의 과거 단언을 합산하지 않았다. 원본/사본 및 보호 경계는 [product-verification-summary.json](../../evidence/CODE-099/product-verification-summary.json), 소유 파일의 변경 전 사본/diff는 [product-source](../../evidence/CODE-099/product-source/)에 있다. 최종 소유 파일은 검증 복제본과 모두 같고 기존 전투3파일·FirstRoom/LemMotion·빨간 탄/첫 지급 설정·HuntView·Bakery/Intro·환경·첫 성장 writer·씬은 제품 단계 시작 해시와 같다.

제품 Play는 합성 UI 포인터/버튼과 제어한 모델 시간 입력을 사용한다. 적 HP/위치·AI 유예를 검수 코드로 낮추거나 텔레포트해 새1-2를 완료하지 않았다. 첫1-1은 실제3방·최초 지급·장착/정비·재완료까지 실행해1-2 선행 영수증을 만들었다.1-2 첫 시도는 자연 보라 탄 피해로 실패시킨 뒤 새 run으로 재시작했다. 성공 run은 자연 보라 탄 접촉을 흡수해 기본 타격 승리 뒤 navigation/다음 방의 같은 출처·HP를 확인하고, 방2에서 실제 재발송 HP24가 한 번 적용됨을 확인했다. 혼합 방은 실제48/36 HP 적 둘을 제압했다. 디스크 실패는 명시 FaultStore로 등록 전 및 완료 반영 후 응답 유실을 각각 주입했다.

등록 실패 때 Time/위치/보관이 멈추고 같은 run 재시도로 등록된다. 마지막 승리만으로는 영수증/다음 자격이 없으며, 완료 응답 유실 뒤 같은 영수증 조회는 새 쓰기 없이 원 로그 바이트를 유지했다. 전체 새 stage 경로 전후 첫 성장 파일 바이트와 구 창고 snapshot도 유지했다. 재진입 프로세스는 성장/UI문맥/새 완료 세 파일을 읽기 전후 모두 대조했다.

확인한 화면은 [마지막 혼합 방](../../evidence/CODE-099/product-final/stage12-room3-mixed-20x9.png), [완료 확인 대기](../../evidence/CODE-099/product-final/stage12-awaiting-confirm-20x9.png), [응답 유실 대기](../../evidence/CODE-099/product-final/stage12-completion-unknown-16x9.png), [1-3 미연결](../../evidence/CODE-099/product-final/chapter-after12-stage13-unlinked-20x9.png), [재배달 자격](../../evidence/CODE-099/reentry-final/reentry-redelivery-qualified-20x9.png)이다. 기존 Unity SearchDatabase 시작 예외가 로그에 있어 Console 오류0으로 보고하지 않는다.

### 보정·제한·다음 통합

첫 성공 캡처에서 미완료1-3의 preview가 ‘완료 기록 저장됨’으로 읽혔다. 완료된 행과 완료 전 기록 전용 설명·미연결 설명을 구분해 수정했다. 다음 선택 행도 ScrollTo로 목록 안에 보이게 하고 새 프로세스에서도 다음 미완료 자격 임무를 선택하게 했다. 원래 UI Toolkit 화면/스킨은 유지했으며 UX-025의 별도 오른쪽 해금 카드3열 시안 전체를 새 UXML로 구현한 것은 아니다.

진행 중 Running 기록으로 강제 종료되면 현재는 새 출정을 차단하고 원 기록을 재조회한다. **이전 전투의 자동 재구성·종결 복구 UI는 미구현**이다. 없는 세션의 승리/실패를 꾸며 저장하거나 새 run/빈 원장으로 우회하지 않는다. 해당 복구 정책은 후속 완료 writer/통합 작업으로 배정해야 한다. 물리 멀티터치·실기기 safeArea·음향 청취·실제 앱 중단·Android/APK는 미실행이다.

CODE-102의 MailPresentation partial/훅 인계가 병렬로 도착했다. 이 작업은 해당 partial/데이터/흡수/실루엣을 수정하거나 미검증 훅 patch를 병합하지 않았다. 따라서 위 탄/흡수/재발송 **규칙·이월 검증을 ART-071 새 표시 완성으로 해석하면 안 된다**. CODE-102가 최종 검증한 훅을 통합이 최신 DeliveryView에 병합한 뒤 색/슬롯/실루엣·새 방 이벤트 캐시를 실제 Play로 재확인하는 것이 다음 우선순위다. 공유 View 작성권은 여기서 반환한다.1-3 이후 및 재배달/B/C 실제 실행·새 지급도 다음 별도 배정 범위다.

AI가 제품 session/바인딩/데이터·검증·UI 보정과 이 인계를 작성했다. 사용자/통합이1차 제품 작성권과 기존1-1 영수증의 동일 임무 연결을 지정했다. 새 기록 경로/catalog ID·실패 시 동결·행 선택 보정은 AI의 구현 선택이며 사용자 체감/성능/아트 승인으로 추정하지 않았다. 통합 담당에게1차 경로 인수와 공유 작업표의 상태 반영을 요청한다.
