# CODE-084 테스트 파일 저장과 단일 writer 선택

## 결과

- 성장구현 Codex, 2026-11-20 KST. [작업 카드](../tasks/CODE-084.md)에 따른 **통합 대기**. `D:/StealTheMove`, `develop` / `587bd3e` 위 기존 변경을 보존했다.
- 기존 `DeliveryProgressStore`의 해시 봉투·파일 잠금·Flush/원자 교체·백업·CAS를 **수정 없이 재사용**했다. 신규 모듈은 주입한 원자 저장소에 writer 선택과 payload를 한 레코드로 저장한다.
- **.NET 실제 파일82건 + 실제 별도 프로세스4건 통과**, **격리 Unity 네이티브에서 같은 파일82건 통과**, 종료0. 같은82건을164개의 별도 조건으로 합산하지 않는다.
- 구 Ledger/저장 경로·Current/Resources·사용자 프로필·UI·공유 씬/에디터·CODE-079/080·APK는 변경/사용하지 않았다. 기존 파일 복사·마이그레이션·live writer 전환도 구현하지 않았다.

## 변경 파일

| 신규 경로 | 용도 |
| --- | --- |
| `Huntbound/Assets/Scripts/Delivery/GrowthLedgerV2/DeliveryGrowthV2ProfileFiles.cs` 및.meta | delegate 기반 원자 저장 bridge, 프로필별 immutable writer 선택, 선택된 payload 저장소 |
| `Huntbound/Assets/Editor/Delivery/DeliveryGrowthLedgerV2FileVerify.cs` 및.meta | 실제 격리 파일·오류·별도 프로세스 검증 |
| `evidence/CODE-084/` | TEST 카탈로그·실행기·재현 프로젝트·프로필/경합 결과·네이티브 결과·hash |
| 이 문서 | 호출/보존/오류 경계와 다음 작업 |

기존 CODE-081 소스/검증기/카탈로그의 기록된 hash는 모두 그대로다. Runtime에는 기존 v1 모델/파일 저장 클래스의 직접 의존을 추가하지 않았다. `DeliveryGrowthV2AtomicBridge`가 전달받은 Read/CompareExchange delegate를 사용하며 검수의 factory가 실제 기존 `DeliveryProgressStore`를 연결한다. 기존 CODE-081 독립 모듈의 컴파일 분리를 유지한다.

## 파일 구조와 생성/기존 프로필 구분

호출자가 명시한 절대 root와 D형식 profile GUID만 사용한다. 상대·드라이브 상대·루트 상대 경로와 경로 탈출 profile 값을 거절한다. 제품 루트/ForProfile/Current 기본값은 없다.

```text
<명시 root>/<profileId>.writer.lock
<명시 root>/<profileId>/profile.json
                                .bak / .lock / 임시 파일은 기존 원자 저장기가 관리
```

`profile.json`의 기존 해시 봉투 안에는 선택 레코드(format1)가 있고 그 안에 writer1/2, profileId, 안정된 selectionId, initialized, payload가 있다. **선택과 initialized/payload가 같은 원자 레코드**이므로 첫 payload만 반영되고 새 프로필 표시가 따로 남는 부분 저장을 만들지 않는다. writer 버전과 payload.schemaVersion은 같아야 한다. schema2 payload의 전체 원장 검증은 CODE-081 Ledger가 수행한다.

| 상태 | 실제 처리 |
| --- | --- |
| 생성자만 호출 | 디렉터리/프로필 데이터 생성0 |
| 명시 `SelectNew` | 새 선택 작업 GUID와 writer1 또는2 필수. 새 위치에 선택을 저장한 뒤에만 빈 프로필 사용 가능 |
| 유효 선택·initialized=false | **이 경우만** 선택 저장소 Read가 null을 반환. CODE-081의 읽기 기본값으로 초기 거래 시작 가능 |
| 기존 열기·파일/디렉터리 없음 | IOException. null 신규값으로 바꾸거나 SelectNew로 자동 우회하지 않음 |
| 같은 selectionId 재요청 | 저장된 동일 profile/writer 선택이면 읽기만 반환. 다른 선택/버전으로 바꿀 수 없음 |
| 손상/외부/미지 레코드·payload | 거절하고 파일 보존. 빈 지갑/새 프로필로 초기화하지 않음 |
| 백업만 남음 | 기존 저장기의 보호를 유지. 자동 복원/백업 승격/초기화 없음 |
| 선택 이전의 v1형 파일 | 외부 기존 파일로 거절, 원본 bytes 보존. 새 선택 레코드로 자동 포장/복사/채택하지 않음 |

profile writer 잠금은 모든 선택/조회/교체가 공유하는 OS FileShare.None으로 획득하며, 같은 프로필에서 다른 프로세스도 같은 gate를 거친다. 잠금 파일의 존재를 현재 잠금 보유로 오해하지 않는다. 최초 생성의 흔적/실패 상태를 구분하는 표식으로 남기고 ‘stale lock’이라 삭제하지 않는다. 선택과 payload를 확인한 뒤 원자 저장기의 별도 CAS도 적용한다.

## 호출 API

```csharp
var files = new DeliveryGrowthV2ProfileFiles(explicitTestRoot, testProfileId, path => {
    var atomic = new DeliveryProgressStore(path); // 기존 구현 재사용
    return new DeliveryGrowthV2AtomicBridge(atomic.Read, atomic.CompareExchange);
});
// 신규임을 명시한 경우에만. selectionId는 오류 재시도에도 유지한다.
var selection = files.SelectNew(stableSelectionId, DeliveryGrowthWriterVersion.V2);
var dataStore = files.Open(selection);
var ledger = new DeliveryGrowthLedgerV2(dataStore, suppliedTestCatalog, testProfileId);

// 재실행/기존 프로필: SelectNew가 아니라 명시 writer를 읽어 연다.
var restored = files.OpenExisting(DeliveryGrowthWriterVersion.V2);
var reopened = new DeliveryGrowthLedgerV2(files.Open(restored), suppliedTestCatalog, testProfileId);
```

- `Open`은 선택 객체를 복제하고 매 Read/CAS에서 현재 파일의 profile/selection/writer를 다시 확인한다. 같은 프로필의 V1과 V2를 둘 다 활성화하는 API가 없다. 이미 선택한 writer의 변경/재선택은 거절한다.
- `OpenExisting(V1)`의 검수는 **합성 schema1 payload/선택 경계**다. 실제 기존 `DeliveryGrowthLedger`나 그 계정을 연결해 사용한 검증이 아니다. 전체 v1 규칙 검증은 해당 모델 책임이며 이번 코드는 v1→v2 어댑터가 아니다.
- `CompareExchange`는 payload의 profile/schema를 확인하고 같은 기대값에서만 한 전체 payload를 교체한다. 빈 payload를 써 초기화하는 요청은 거절한다. 저장소 헤더 검사만으로 임의 내용을 유효 성장 원장으로 승인하지 않는다. 실제 사용은 CODE-081 Ledger를 통해야 한다.
- 결과 미확인 시 같은 run/request ID를 Ledger 영수증으로 재조회한다. 반영 전이면 같은 승인으로 재시도, 반영 후이면 기존 영수증 반환이다. 선택 ID나 writer를 새로 만들지 않는다.

이것은 **이 선택 게이트에 참여하는 클라이언트의 파일 경계**다. 기존 제품의 독자적인 v1 경로/직접 writer를 가로채거나 OS 접근 권한으로 차단한 것이 아니다. 제품 old writer 차단·프로필 레지스트리/라우팅·전환은 후속 카드가 필요하다.

## 실제 검사·근거

최종 .NET 실행: [verification.txt](../../evidence/CODE-084/headless-591e726ae2d94e0791259e43c8c9d90c/verification.txt), [재현 프로젝트](../../evidence/CODE-084/headless-591e726ae2d94e0791259e43c8c9d90c/Verify.csproj), [JsonUtility 대체 shim](../../evidence/CODE-084/headless-591e726ae2d94e0791259e43c8c9d90c/Program.cs). 실제 파일은 기존 원자 저장 구현을 사용했지만 JSON은 System.Text.Json 공개 필드 대체다.

네이티브 실행: Unity6000.4.7f1의 별도 `evidence/CODE-084/Huntbound`에서 `-batchmode -nographics -quit`, [82건 결과](../../evidence/CODE-084/unity-result.txt)·[전체 로그](../../evidence/CODE-084/unity.log). 실제 JsonUtility/파일 저장을 실행했으며 Play/렌더/UI 검증이 아니다. 라이선스 IPC 환경 때문에 승인된 격리 batch 프로세스를 사용했다. 공유 에디터는 조작하지 않았다.

| 실제 실행 조건 | 결과 |
| --- | --- |
| 새 선택·기본값·재열기 | 유효한 선택만 null payload. 선택 ID 재조회 파일 불변, 실제 payload 재열기 일치 |
| 한 writer 선택 | 선택V2에 V1 열기/교체·다른 selection ID 거절. 선택V1에도 V2 거절. 합성V1 원본 bytes 보존 |
| 새 payload 첫 쓰기 전/후 오류 | initialized와 payload의 실제 결과가 일치. 같은 run 등록 재시도 후 run1·revision1·지급0 |
| 정산·정비 쓰기 전/후 오류 | 실제 파일을 새 객체로 읽고 같은 영수증 확인. 지급9/6·정비 후6/4/슬롯1, 거래/차감 중복0. 전 오류는 이전 bytes 동일 |
| 읽기 오류 | 예외를 새 프로필로 해석하지 않음. 정상 재조회로 원래 선택/빈 상태 유지 |
| 실제 두 프로세스 동시 쓰기 | 양쪽이 같은 기대값을 읽고 barrier 뒤 한 번씩 요청. 하나 성공(exit0), 하나 충돌(exit3), 최종 payload는 한 완전한 값 |
| 별도 프로세스 재실행 | 실제 Ledger의6/4·슬롯1 재조회, 원래 정비 영수증 재요청 후 payload/file hash 동일·exit0 |
| 순차 stale 기대값 | 첫 교체 뒤 같은 이전 기대값의 두 번째 교체 거절. 최종 payload와 선택 불변 |
| 손상/외부/미지 선택·백업 | 오류/다른 profile·writer99·format99·빈 결과·lost primary를 거절하고 원본/백업 보존. 새 초기화0 |

실제 경합 증거는 [race 폴더](../../evidence/CODE-084/headless-591e726ae2d94e0791259e43c8c9d90c/fixtures/) 아래 `race-*`의 a/b.txt·ready·release다. 최종 실행은 a=exit3, b=exit0이며 **진 요청은 writer.lock의 실제 공유 위반 IOException**이었다. 두 번째 요청이 lock을 기다린 뒤 stale CAS를 관찰한 것으로 바꿔 보고하지 않는다. 별도 순차 stale CAS도 위82건에서 확인했다. [reopen-process.txt](../../evidence/CODE-084/headless-591e726ae2d94e0791259e43c8c9d90c/fixtures/reopen-process.txt)는 별도 .NET 프로세스의 읽기/같은 영수증/bytes 보존 결과다. 네이티브82건에 .NET 프로세스4건을 네이티브 프로세스 검사로 합치지 않는다.

재현: [Run-Headless.ps1](../../evidence/CODE-084/Run-Headless.ps1), [Run-Unity.ps1](../../evidence/CODE-084/Run-Unity.ps1). 원본/복제의 [검증 소스 hash](../../evidence/CODE-084/verified-sources.json)와 TEST 카탈로그를 보존했다. 네이티브와 .NET의 fixture는 별개이며 두 직렬화 환경이 파일을 서로 교환하는 마이그레이션 검사가 아니다.

정적 인계 검사는 문서 링크 누락0·줄 끝 공백0·신규 메타 GUID 중복0·현재 소스 및 네이티브 복제 hash 불일치0이다. CODE-081의 기존 기록 소스 hash 변화도0이다.

## 실패 경계·다음 작업

- **첫 선택 레코드 생성 이전 실패:** 새 디렉터리/표식만 남고 레코드가 없으면 같은 ID라도 안전하게 신규로 판정할 수 없어 격리 상태로 거절한다. 자동 삭제/재초기화/추정 복구는 없다. 별도 명시 복구가 후속이다. 반면 레코드가 커밋됐으나 응답만 실패한 경우는 같은 selectionId 재조회로 정상 복구를 검증했다.
- 전체 테스트 루트/모든 흔적이 외부에서 삭제됐을 때 계정의 과거 존재를 판정할 전역 레지스트리는 없다. 기존 열기는 항상 거절하며, 실제 제품에서 신규 계정 판정/생성 권한은 후속 프로필 라우터가 가져야 한다.
- CAS/잠금의 파일 경합은 확인했지만 OS 전원 차단·손상 복구/백업 승격·잠금 재시도 정책·대형 저장 성능·모바일 파일시스템은 미검증이다. 경합 loser에 자동 재승인/재선택을 하지 않는다.
- 제품 저장 위치 선택, 실제 v1 writer 차단, 구 레코드 복사/변환, 사용자 계정의 명시 마이그레이션, 실제 첫 지급/게이트·UI 연결은 **이번 작업에 없다**. 승인 전 게이트/수량을 확정하지 않았으며 카탈로그는 TEST 입력만 사용했다.
- 다음 우선순위: 이 저장 경계를 제품에 연결하기 전 프로필 출처/버전 레지스트리와 구 writer 차단 계약을 별도 카드로 정한다. 구 데이터의 새 성장 자동 변환이나 배지 재지급은 하지 않는다.

AI가 새 파일 경계·검증기·실행기와 합성 fixture를 작성하고 위 파일/프로세스 검사를 실행했다. 기존 원자 저장을 재사용하고 제품/마이그레이션을 분리하라는 사용자 범위를 따랐다. 제품 버그 재현·사용자 데이터 복구나 실제 게임 플레이 성공을 보고하는 작업은 아니다. GAME/TASKS 및 최종 완료 판정은 통합 담당에게 남긴다.
