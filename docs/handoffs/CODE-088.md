# CODE-088 기존 v1 성장 저장의 읽기 전용 사전 점검

## 결과

- 성장구현 Codex, 2026-11-20 KST. [작업 카드](../tasks/CODE-088.md)에 따른 **통합 대기** 요청이다. 작업 위치 `D:/StealTheMove`, `develop` / `587bd3e` 위 기존 미커밋 작업을 보존했다.
- 테스트용 v1 파일을 읽어 첫 지급 권리·현재 잔액·장비 인스턴스·장착·손 단계·원래 영수증 참조·미해결 출정을 보고한다. 미확정 장비 등급/희귀도·새 장 완료 연결은 필요한 매핑으로 남긴다.
- **같은 80개 조건**을 .NET 및 격리 Unity6000.4.7f1에서 각각 통과했다. 고유 조건을160개로 합산하지 않는다. 각 실행은 실제 v1 읽기 전용 검증12회를 포함하며 원본 디렉터리의 주 파일/백업/잠금 파일 이름·SHA256 불변과 검증 쓰기 호출0을 확인했다.
- 활성 프로필·기존 원장·제품 라우팅·UI·공유 Editor·GAME/TASKS·타 작업 파일은 변경하지 않았다. V2 파일/선택 생성, 구 저장 복사, 전환, writer 차단, 마이그레이션 및 APK는 수행하지 않았다.

## 변경 파일과 산출물

| 신규 파일 | 역할 |
|---|---|
| [DeliveryGrowthV1Preflight.cs](../../Huntbound/Assets/Scripts/Delivery/GrowthLedgerV2/DeliveryGrowthV1Preflight.cs) 및 `.meta` | 검사 API, 보존 사실/원본 참조/필요 매핑 보고서. v1 모델 타입에 직접 의존하지 않음 |
| [DeliveryGrowthV1PreflightVerify.cs](../../Huntbound/Assets/Editor/Delivery/DeliveryGrowthV1PreflightVerify.cs) 및 `.meta` | 전용 fixture 생성과 실제 v1 검증기/원자 파일 저장을 사용한 읽기 전용 검사 |
| [evidence/CODE-088](../../evidence/CODE-088/) | 실행 스크립트, 테스트 설정, 로그, 주입 실패 사례와 보고서, 검증 복제 및 해시 |
| 이 인계 | 실제 결과·사용 계약·범위와 다음 조치 |

기존 폴더와 파일의 meta/GUID는 유지했다. 기존 CODE-081/084 검증 manifest에 포함된 원본12건의 해시가 그대로이며 이번 원본/Unity 복제19건과 별도 테스트 설정이 일치한다. [현재 대조](../../evidence/CODE-088/verified-sources.json) · [기존 소스 불변](../../evidence/CODE-088/earlier-sources-unchanged.json)

## 입력·출력과 사용 계약

`DeliveryGrowthV1Preflight.Inspect(expectedProfileId, readPayload, fingerprintRawFile, validateLegacyPayload)`를 호출한다.

1. 프로필은 명시 GUID이며 잘못된 값은 원본 접근 전에 거절한다. 기본 프로필 탐색/선택은 없다.
2. `readPayload`는 기존 envelope를 검증해 해제한 **v1 JSON**을 반환한다. 실제 파일 부재만 null이며 손상/읽기 오류/백업만 있는 상태는 오류여야 한다. 자동 복구하거나 쓰는 reader를 주입하지 않는다.
3. `fingerprintRawFile`은 envelope를 포함한 **주 파일 바이트의 SHA256 64자리**를 반환한다. 실제 부재만 null, I/O 오류는 예외다. 검사 전후 지문을 비교하며 불일치/확인 실패는 `SourceChanged`다.
4. `validateLegacyPayload(raw, profile)`는 캡처된 같은 payload를 전체 검증해야 한다. 이번 어댑터는 immutable `ReadOnlyPayload`를 실제 `DeliveryGrowthLedger`에 주입한다. `CompareExchange`는 거절하고 시도를 계수한다. 기존 `ForProfile`/활성 저장 팩토리를 호출하지 않는다. 원본 계약과 일치하는 v1 설정이 필요하며 새 가격/레시피를 대신 넣지 않는다.
5. 헤더/프로필/지원 버전과 전체 v1 검증이 통과한 경우에만 보존 사실을 추출한다. 오류면 `preservation`/`requiredMappings`는 비워 가짜 잔액0/미사용 권리를 만들지 않는다.

출력 `status/statusName`은 `Valid`, `Missing`, `ForeignProfile`, `UnsupportedFormat`, `InvalidOrUnreadable`, `SourceChanged`다. `Valid`는 원본을 읽어 검증했다는 뜻이다. 미해결 출정 blocker와 미승인 매핑이 있을 수 있으므로 **전환 가능/승인 상태가 아니다**. `sourceUnchanged`는 존재하는 주 파일의 검사 전후 지문 일치일 때만 참이다. 부재에서 지문 둘 다 null이어도 불변 원본으로 인증하지 않는다.

## 보존 사실과 새 저장의 경계

| 보고 항목 | 출처와 해석 |
|---|---|
| 첫 권리 | 원 계약 `completionId` 및 `firstGrantRunId`. 지급됐으면 소비됨을 유지하고 다시 지급하지 않음 |
| 잔액 | `snapshot.materialBalance` 현재값. 정비 후 **1**, 최초 영수증의 `materialAfter` **4**는 역사값으로 별도 표시 |
| 장비 | 원 `instanceId/definitionId/slotId/grantRunId/recipeId/recipeVersion`을 그대로 보고. 소인봉 ID를 회수봉으로 개명하거나 신규 등급/희귀도를 채우지 않음 |
| 장착·손 단계 | 실제 장착 인스턴스와 슬롯 단계. 해제 상태라도 이미 보유한 손+1을 지우거나 중복 적용하지 않음 |
| 영수증·승인 | v1 지급 영수증은 별도 receiptId가 없으므로 프로필+runId+contractHash와 확정 revision으로 참조. 장착/정비 requestId와 원 기대 revision/단계·전후 잔액·비용·레시피 hash도 보존 |
| 미해결 출정 | Exploring/Eligible의 원 run/activity/hash·revision·상태. 원 흐름에서 처리하도록 blocker를 남기며 자동 완료/포기/지급하지 않음 |
| 종결 이력 | 완료/실패 등의 원 영수증 참조. 새 장 완료나 자격으로 추정하지 않음 |

필요 매핑 코드는 `mapping.first-claim`, `mapping.material`, `mapping.slot-stage`, 장비가 있으면 `mapping.equipment-tier`, `mapping.equipment-rarity`, `mapping.presentation`, `mapping.recipe`, 완료가 있으면 `mapping.completion-stage`다. 이는 명시 승인이 필요한 항목 목록이며 V2 카탈로그/잔액/완료를 만드는 변환 출력이 아니다. 기존 배지 원장의 전환/신규 C 장신구 교환도 이 검사 범위가 아니다.

## 실제 검증

| 실행 | 실제 결과·근거 |
|---|---|
| .NET10 + System.Text.Json 기반 JsonUtility shim | **80 PASS**, 전체 v1 검증12회. [원 실행 로그](../../evidence/CODE-088/headless-2f60fc4559bb4671afce7590b7ad3b24/verification.txt) |
| 격리 Unity6000.4.7f1, 실제 JsonUtility·파일 저장, 배치 실행 | **80 PASS**, 전체 v1 검증12회, 프로세스 종료0. [결과](../../evidence/CODE-088/unity-result.txt) · [로그](../../evidence/CODE-088/unity.log) |
| 원본/검증 사본 및 이전 모듈 해시 | 현재19건 일치, 이전 manifest12건 불변, 테스트 설정 일치. `Verify-Sources.ps1` 실행 성공 |

검사한 사례는 저장된 미지급 / 지급 후 미장착 / 장착 / 정비 / 정비 후 해제 / Exploring / Eligible / 정비 뒤 반복 출정 정산 대기 / 실패 / 반복 완료 / 실제 부재 / 손상 envelope / 정상 envelope 안 잘못된 잔액 / 미지원 버전 / 타 프로필 / 주입 읽기 오류 / 주 파일 없이 백업만 존재 / 호환되지 않는 레시피 / 지문 불일치 주입 / 잘못된 호출 프로필이다.

테스트 준비 단계에서만 실제 v1 API로 각 fixture를 만들거나 손상/백업 상태를 조성했다. 그 뒤 `Inspect` 전후 디렉터리 파일 목록과 바이트 SHA256을 대조했다. 보고서는 원본 디렉터리 밖 `reports/`에 기록한다. **활성 사용자 파일을 복사한 fixture가 아니다.** 지문 불일치는 콜백 주입이며 실제 동시 writer 경쟁을 실행한 결과로 보고하지 않는다.

대표 네이티브 결과: [정비 후 잔액1/역사4](../../evidence/CODE-088/unity-inspection/reports/maintained.json), [미확정 Eligible](../../evidence/CODE-088/unity-inspection/reports/eligible.json), [타 프로필](../../evidence/CODE-088/unity-inspection/reports/foreign-profile.json), [부재](../../evidence/CODE-088/unity-inspection/reports/missing.json). 전체 사례는 같은 `reports/`에 있다.

재현은 `evidence/CODE-088/Run-Headless.ps1`, `Run-Unity.ps1`, `Verify-Sources.ps1` 순이다. .NET은 매번 새 harness를 생성한다. Unity는 명시적 전용 `evidence/CODE-088/Huntbound`에만 실행되며 매번 새 GUID fixture를 만든다. 결과 로그/보고서는 같은 이름으로 교체하므로 기존 증거를 보존해야 하면 먼저 별도 보관한다. Unity CLI 최신 확인은 DNS 조회 실패였고 프로젝트 지정 버전6000.4.7f1로 실행했다. 에디터 Play/실제 게임 UI/Android/APK·실제 프로세스 간 마이그레이션/중단복구는 미실행이다.

## AI 작업·사용자 판단과 다음 조치

사용자 요청은 구 기록 읽기·보존 대상/매핑 필요/미해결 출정 보고 및 파일 불변 검증이다. AI는 신규 검사/검증과 전용 fixture·실행 스크립트를 작성하고 위 검사를 수행했다. 신규 등급/희귀도/완료 매핑이나 전환 승인을 사용자가 내렸다고 추정하지 않았다. 이번 검사에서 기존 제품 버그를 수정한 것으로 보고하지 않는다.

통합 담당은 이 인계를 검토해 통합 대기 상태를 반영한다. 원본 v1 출정이 미해결이면 원 흐름에서 해결하는 작업을 먼저 정하고, 별도 승인 매핑/전환 카드를 배정해야 한다. 후속 전환에는 실제 잠금·동시 writer 차단·목적지 검증·원자 전환과 중단 재개가 필요하다. **검사 시점의 SHA 일치는 이후 파일의 불변 보장이나 전환 락이 아니다.** 제품 경로나 프로필 선택에 이번 점검기를 자동 연결하지 않는다.
