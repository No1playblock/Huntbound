# CODE-058 중앙 반송국 전용 진행 저장

## 결과

- 코딩대화 Codex, 2026-11-19 KST. 요청 상태 **통합 대기**.
- 기준 `D:/StealTheMove`, `develop`, `587bd3eccf48a95ee826664cc9880160c06860ba` 위 CODE-057 인수 후 미커밋 결합판. 카드·DES-056·GAME/TASKS·코딩/RPG 코딩·성장 지침·AI_VERIFICATION_GUIDE와 기존 저장 모델/저장소를 읽었다.
- 기존 창고·격자·배지 원장을 변경하지 않는 중앙 전용 모델을 구현했다. 기존 `IDeliveryProgressStore`와 `DeliveryProgressStore`의 원자 교체/CAS/체크섬을 **다른 경로**에 재사용한다. 중앙에는 지급·장착·추첨 필드가 없다.
- Unity 6000.4.7f1 격리 Editor 배치 검사 **168 PASS**, 새 프로세스 재로드 **4 PASS**, 합계 **172 PASS**. 컴파일/설정 로드도 별도 통과했다. Play Mode 전투·타이틀 연결 검증은 아니다.
- 제품은 신규8파일뿐이다. 기존 Assets648개 해시 변경0, GAME/TASKS·검수 런타임·타이틀·기존 저장/보상/효과 파일 수정0. 자동화5-2는 일시중지 유지, 공용 에디터/APK 작업 없음.

## 변경 파일

| 경로 | 내용 |
|---|---|
| `Huntbound/Assets/Scripts/Delivery/DeliveryCentralProgressSettings.cs`, `.meta` | 중앙 ID·맵/배치 버전·리소스·완료 ID·선행 활동·저장 경로의 데이터 로드/검증 |
| 같은 폴더 `DeliveryCentralProgress.cs`, `.meta` | 별도 중앙 snapshot/run/token/receipt, 기존 완료 읽기, 상태 전이, 최초 완료 원자 확정, CAS/재조회/복구 |
| 같은 폴더 `DeliveryCentralProgressBinding.cs`, `.meta` | 같은 출정 ID와 완료 의도를 유지하는 오류/재시도 연결 클래스. 현재 화면/세션에는 연결하지 않음 |
| `Huntbound/Assets/Resources/Delivery/DeliveryCentralProgression.json`, `.meta` | 중앙 계약과 `DeliveryCentral/v1` 경로 설정. 기존 progression JSON은 유지 |
| `evidence/CODE-058/` | 시작 상태/해시, 격리 프로젝트, 검사 소스·실제 파일 fixture·로그·검증본 해시·재현 스크립트 |

신규 메타만 생성했다. 최종 제품8파일의 SHA256이 격리 검증본과 일치한다(`verified-product-hashes.txt`). 기존648파일의 시작 해시는 `before/assets-hashes.csv`, 브랜치/변경 목록은 `before/`에 보존했다.

## 저장 계약과 읽기 경계

- 기본 경로는 `Application.persistentDataPath/DeliveryCentral/v1/<profileId>.json`. `DeliveryCentralProgress.ForProfile(settings, profileId)`로 기존 파일 저장소 인스턴스를 만든다. 경로값은 신규 설정에서 읽으며 상대 한 경로 조각만 허용하고 기존 `DeliveryProgress` 디렉터리는 거절한다. 프로필은 비어 있지 않은 D형식 GUID, 기존 모델과 같이 원문 대소문자를 보존한다.
- 중앙 schema1/profile/contractHash/revision, 출정 ID·고정 설정 JSON·선행 창고 run/hash, Exploring/Eligible/Completed/Failed/Abandoned 상태, 상태 전이 revision과 단일 종결 영수증을 기록한다. 최초 완료 runId와 해당 receipt의 `firstCompletion`/`REM_CENTRAL_RETURN_COMPLETED`를 **같은 CAS**로 저장한다. 두 번째 출정의 정상 완료는 firstCompletion=false이며 같은 출정 재확정은 동일 영수증/무쓰기다.
- `legacy.Snapshot`은 기존 `DeliveryProgress`가 검증한 저장만 제공한다. 중앙은 이 읽기 API만 사용하며 기존 `BeginRun`, `RecoverInterruptedRuns`, Binding, Current를 호출하지 않는다. 선행 조건은 과거의 **Product 본선 Completed 영수증**이다. `gridUnlocked`, 감독기 제압(Eligible), Verification 완료나 최근 영수증 하나로 추정하지 않는다. 최근 격자 보상·중복 배지·장착 이력이 있어도 과거 본선 완료를 찾는다.
- 기존 원장의 Eligible 미확정이 있으면 새 중앙 등록은 오류로 막고, 정상 선행 부재는 `Prerequisite()==null`로 구별한다. 읽기 오류/프로필 불일치도 오류이며 잠김이나 새 저장으로 바꾸지 않는다. 저장된 중앙 run의 고정 선행 run/hash도 매번 기존의 유효 완료와 대조한다.
- 조회/생성자는 파일을 생성하지 않는다. 명시적 BeginRun이 최초 저장이다. 최종 제압 보고는 Eligible만 쓰고 완료 ID/영수증을 만들지 않는다. 전달 확정 호출만 Completed를 쓴다. 한 시점의 중앙 미종결 출정은 하나다.
- 읽을 수 없는 envelope, schema/profile/고정 계약 불일치, 잘못된 최초 완료/전이 revision/선행 근거, 백업만 남은 primary 부재는 오류로 유지한다. 자동 초기화·백업 승격·기존 파일 마이그레이션은 없다. 설정 계약 변경은 기존 중앙 파일에 대해 실패하므로 라이브 계약 변경/마이그레이션은 별도 배정해야 한다.

## 후속 연결 API

```csharp
var settings = DeliveryCentralProgressSettings.Load();
var central = new DeliveryCentralProgress(
    DeliveryCentralProgress.ForProfile(settings, profileId), settings,
    profileId, validatedLegacyProgress);
var proof = central.Prerequisite(); // null=정상 잠김, 예외=읽기/미확정/프로필 오류
// 사용자가 정식 출정을 승인할 때 한 번 생성; 오류 시 이 ID와 Binding을 보존한다.
var binding = new DeliveryCentralProgressBinding(central, Guid.NewGuid());
```

1. `Snapshot`/`Prerequisite()`는 조회다. 기존 완료가 있어도 중앙 Eligible이 남아 있으면 새 등록은 막히므로 화면은 중앙 Snapshot의 미종결 상태도 읽어야 한다.
2. Binding은 등록을 시도한다. `Registered && !Blocked`를 확인한 후에만 후속 정식 전투를 시작한다. 오류면 같은 Binding의 `Retry()`로 결과를 조회한다. 새 GUID로 대체하지 않는다.
3. 실제 최종 감독기 제압과 생존을 확인한 신뢰된 게임 어댑터가 `ReportEligibility()`를 호출한다. 이 호출 자체는 전투 판정을 검증하지 않는다.
4. 사용자 전달 확정에서만 `Settle(Completed)`. 쓰기 전/후 오류는 `Pending` 의도를 유지하고 `Blocked`로 표시한다. 다른 Failed/Abandoned 의도로 바꿀 수 없다. `Receipt` 확인 후 결과를 표시한다.
5. 아직 Exploring인 실패/포기는 `Settle(Failed/Abandoned)`. 이미 Eligible은 버리지 않는다. 재실행 시 `RecoverInterruptedRuns()`를 **명시적으로** 호출하면 Exploring만 중앙 Abandoned로 끝내고 Eligible은 확인 대기 상태로 남긴다. 이 복구는 중앙 파일에 쓰는 동작이므로 단순 화면 조회와 분리한다.
6. 기존 run 복원은 `Resume(Guid)` 또는 같은 runId로 Binding 생성. 저장된 종결 영수증을 먼저 조회하므로 다른 인스턴스가 완료한 같은 출정도 이전 단계 재실행 없이 복구한다. 원자 교체 충돌은 자동 새 출정이 아니라 동일 요청 재조회/재시도다.

검수 전용 `OpenUnboundVerificationRegion`이나 기존 Product 창고 세션에 이 Binding을 바로 끼우지 않았다. 기본 능력 정책·정식 전투 어댑터·타이틀/잠금/확정/귀환 UI는 후속 연결 작업이다. 기존 검수 경로는 계속 무저장이다.

## 실제 검증

격리 경로 `evidence/CODE-058/Huntbound`, Unity `D:/UnityHub/6000.4.7f1/Editor/Unity.exe`. `-batchmode -nographics` Editor 메서드 실행이며 Play Mode는 진입하지 않았다. 실제 파일은 `storage-v1/io/run-<GUID>/`에만 만들었다. 기존 원장들은 유효한 모델 fixture로 본선 완료·격자 중복 보유·장착 이력을 구성한 뒤 읽기 전용 프록시로 교체했다. 사용자 실제 프로필을 읽거나 쓰지 않았다.

| 검사 | 결과/근거 |
|---|---|
| 컴파일·설정·맵/배치 리소스 로드·기본 중앙/기존 경로 분리 | `compile.log` PASS/종료0. 경로 인스턴스만 만들고 실제 persistentDataPath 파일은 쓰지 않음 |
| 선행 없음/Exploring/Eligible/Verification/Failed/Abandoned 및 이후 미확정·읽기 오류/프로필 불일치 | 중앙 등록 차단, 새 중앙 primary 생성0. 과거 본선 완료+최근 격자 보상과 대문자 프로필은 통과 |
| 등록/Eligible/명시 완료·반복 완료·다른 종결 거절·방어 복사 | 제압만으로 완료0, 최초 플래그와 영수증 한 번, 같은 완료 재시도 무쓰기 |
| Begin/Eligible/Confirm의 쓰기 전 실패·commit 후 응답 실패·모델 최종 readback 실패 | 같은 GUID/의도로 재조회 후 단일 기록 복구. Binding이 오류 중 포기/실패 우회 거절 |
| 다른 인스턴스가 같은 run을 완료한 경우 | 잃어버린 자격 저장 응답 뒤 Retry/자격 재보고/명시 완료 재시도가 기존 Completed 영수증 복구, 추가 쓰기0 |
| CAS 경쟁 | 실제 저장소에서 두 모델의 Begin과 같은 run Confirm을 교차 실행. 패자는 stale CAS 오류, 재조회하면 동일 승자 영수증/최초 완료1회 |
| 인스턴스 재생성/명시 복구 | Exploring만 Abandoned, Eligible 자동 완료0·자동 포기0, 같은 Failed 재호출 무쓰기 |
| 손상/unknown schema/foreign profile/계약/첫 완료/선행 근거·primary 유실 | 실패를 신규 저장으로 덮지 않음, 백업만 남아도 명시 복구 요구 |
| 기존 원장 보존 | 모든 감시 fixture의 기존 쓰기 시도0, primary/backup/lock 파일 집합과 해시·snapshot revision/영수증/보유/장착 동일 |
| 새 Unity 프로세스 재로드 | `ReadBack`에서 원래 최초 완료/단일 receipt/중복 확정 무쓰기 및 중앙/기존 primary 해시 유지,4 PASS/종료0 |

검사 소스 `Code058CentralProgressTests.cs`, 실행 로그 `storage-v1.log`의 **168 PASS/종료0**, 별도 프로세스 `readback-v1.log`의 **4 PASS/종료0**. `storage-v1/readback.json`은 별도 프로세스에서 읽은 실제 파일 위치·run ID·해시다. `run-verification.ps1`로 Run 후 새 프로세스 ReadBack 순서를 재현한다. 저장 검사는 UI가 없으므로 이번 증거는 로그/실제 파일이며 화면 캡처는 생성하지 않았다.

## 검토에서 보완한 문제

1. 중앙 프로필 GUID를 소문자로 바꾸면 대문자 D형식을 허용하는 기존 프로필 문자열과 충돌했다. 읽기 전용 리뷰에서 발견해 원문 보존으로 수정했고 실제 대문자 기존 파일 fixture의 등록 통과를 확인했다. 기존 원장은 바꾸지 않았다.
2. A의 Eligible 저장 후 응답 실패→B가 같은 run 완료→A 재시도에서 자격 보고부터 다시 하면 이미 Completed여서 회복하지 못하는 순서 문제가 있었다. Binding에서 저장된 receipt를 먼저 조회하도록 바꿨다. 같은 조건의 세 진입 경로를 실제 파일 fixture로 통과했고 추가 쓰기0을 확인했다.

두 문제는 실행 실패를 꾸며낸 사례가 아니라 구현 중 정적 리뷰에서 발견한 위험이다. 첫 저장 실행과 최종 별도 프로세스 실행은 모두 통과했다. AI가 설계/구현/검사/리뷰를 수행했고 모델명은 미확인이다. 보조 에이전트는 evidence 전용 검사 작성과 읽기 전용 검토만 수행했다. 사용자가 지정한 판단은 별도 중앙 저장·기존 원장 보존·신규 파일 범위이며 별도 승인 이유를 추측해 기록하지 않는다.

## 한계와 통합 요청

- 이번 결과는 저장 모델/배치 Editor 검사다. 실제 중앙 전투의 제압/생존 연결, 정식 타이틀 출정/잠금/재시도/귀환 UI, 두 화면비/실기기 터치, Android 파일시스템/전원 강제 종료는 미검증이다. 새 프로세스 검증은 Completed 파일 재로드이며 Exploring/Eligible 복구는 같은 검사 프로세스에서 새 모델 인스턴스로 확인했다.
- 오류 주입은 파일 교체 전후/응답/readback의 소프트웨어 seam과 실제 CAS 경쟁이다. 실제 OS 디스크 고장이나 프로세스 강제 종료를 재현한 것은 아니다. 기존 스토어의 체크섬은 손상 감지이며 부정행위 방지 서명이 아니다.
- 통합 담당에게 신규8파일과 API 인수를 요청한다. 다음 우선순위는 UX-021 설계와 합쳐 별도 정식 세션 어댑터를 배정하고, 등록 저장 확인→실제3방→전달 확정→오류 재시도→재실행 결과를 한 흐름으로 검증하는 일이다. 기존 배지 원장·효과·지급표와 무저장 검수 경로를 재사용 명목으로 변경하지 않는다. GAME/TASKS·최종 완료 판정은 통합 담당이 갱신한다.
