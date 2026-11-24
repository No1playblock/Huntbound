# CODE-040 창고 해금·배지 정산과 독립 저장

## 결과와 작성 범위

- 코딩 대화, 2026-11-19 KST. 기준 `D:/StealTheMove`, develop / `587bd3eccf48a95ee826664cc9880160c06860ba` 위 기존 미커밋 작업본. 요청 상태: **통합 대기**, 신규 파일 소유권을 반환한다.
- CODE-040에서 채택한 검수용 초안만 구현했다. 본선 창고의 정식 완료 저장 후 격자 자격을 열고, 유효한 제품 격자의 감독기 제압 후 명시적 완료에 배지1개, 실패/포기/직접 검수에는0개다. 중복 배지는 수량을 누적한다.
- 신규 파일: `Huntbound/Assets/Scripts/Delivery/DeliveryProgress.cs`, `DeliveryProgressStore.cs`, `Huntbound/Assets/Resources/Delivery/DeliveryProgression.json` 및 각각 신규 `.meta`. 산출물은 이 인계와 `evidence/CODE-040/`다. 기존 게임/화면/전투/진입·구 저장·UX-011 소스와 공유 에디터는 수정·조작하지 않았다.
- 영구 완료·소유·영수증의 독립 규칙이며 **현행 타이틀/실제 플레이에는 아직 연결하지 않았다**. 장착·전투 보너스·정비·부품2·무료 초도 선택·구 저장 이전은 포함하지 않는다.

## 데이터와 공개 연결 API

`DeliveryProgression.Load()`가 지급표·활동·맵/조우/지급표 버전을 읽는다. mainActivityId=`warehouse-main`, mainMapId=`warehouse-main`, gridActivityId=`accessory-grid`, gridMapId=`warehouse`다. 현재 맵 버전은 각각1, 독립 조우/지급표 버전은1이다. 두 후보 `REM_BADGE_SEAL`(봉인 배지), `REM_BADGE_FINISH`(완주 배지)의 weight1:1로 지급 수량1·종류50:50이다. 해금 ID는 이 신규 계약의 `REM_WAREHOUSE_GRID_UNLOCKED`다. 기존 게임 ID로 이미 등록됐다는 뜻은 아니다.

후속 연결 담당은 다음 순서를 사용한다.

```csharp
var definition = DeliveryProgression.Load();
// profileId는 호출자가 유지하는 새 렘 프로필의 비어 있지 않은 GUID-D 문자열.
var progress = new DeliveryProgress(DeliveryProgressStore.ForProfile(profileId), definition, profileId);
// 실제 route.id, map.id/version, 조우 버전이 definition의 해당 문맥과 맞는지 어댑터에서 먼저 확인한다.
var token = progress.BeginRun(region.RunId, route.id, DeliveryProgressEntryKind.Product);
// 타이틀 직접 검수 진입이면 Product 대신 Verification을 반드시 사용한다.
// 같은 출정에서 실제 감독기 제압·생존·지역 순서를 확인한 단발 이벤트:
progress.MarkSupervisorDefeated(token); // 자격만 저장, 지급/해금 없음.
// 사용자가 명시적으로 완료 확인을 선택한 경우:
DeliveryProgressReceipt receipt = progress.ConfirmCompletion(token);
// 실패/포기에서는 위 완료 호출 대신 각각:
// progress.EndRun(token, DeliveryProgressRunState.Failed);
// progress.EndRun(token, DeliveryProgressRunState.Abandoned);
```

- `IsGridUnlocked`, `OwnedCount(itemId)`, `Snapshot`, `Receipt(token)`은 재조회용이다. 반환 DTO는 별도 역직렬화본/복사본이며 외부에서 바꿔도 저장을 바꾸지 않는다. 영수증은 당시 itemId/quantity/ownedBefore/ownedAfter/Duplicate·활동·버전·종결 사유를 유지하므로 재조회로 지급하지 않는다.
- 제품 격자는 잠김 상태에서 BeginRun을 거절한다. Verification은 입장 가능하되 본선 완료여도 해금0, 격자 완료여도 배지0이다. 검수 판을 Product로 자동 승격시키지 않는다. 정식 완료 어댑터/프로필 선택 UI는 후속 카드가 소유한다.
- `BeginRun`은 runId·활동·진입 종류·데이터/맵/조우/지급표 전체 계약 해시를 고정한다. 같은 ID의 같은 요청은 기존 출정을 돌려주며, 다른 활동·진입 종류·버전으로 재사용하면 거절한다. 패배/포기/완료는 단일 종결이며 이후 다른 종결로 바꿀 수 없다. 재출정은 새 Guid다. 기존 실제 방·HP·보관·입력 초기화는 기존 지역 담당이 수행한다.
- 자격 보고 API는 신뢰된 게임 어댑터용이다. 임의 호출만으로 실제 전투 사실을 인증하는 보안 API가 아니다. 같은 경계의 사망/보스 제압/복귀는 기존 전투의 확정 순서대로 단일 종결을 연결해야 한다. terminal 이후 MarkSupervisorDefeated는 거절하며 완료 연타는 ConfirmCompletion으로 같은 영수증을 읽는다.

## 저장·실패·재시도 계약

- 기본 경로는 `Application.persistentDataPath/DeliveryProgress/v1/<profileId>.json`이다. PlayerPrefs/HuntProgress/옛 `mobile-rpg-hunt-v1`을 읽거나 쓰지 않는다. 테스트는 명시적인 절대 경로 생성자로 CODE-040 증거 폴더만 사용한다.
- 출정 발급 저장에 보상용 난수 정수와 지급표 전체를 먼저 고정한다. 완료 시 그 값으로 종류를 계산하므로 최종 저장 전 실패·앱 재시작에서도 재추첨하지 않는다. BeginRun 저장 자체가 전혀 반영되지 않고 토큰도 반환되지 않았다면 아직 유효 출정이 아니다. BeginRun 저장 후 응답 불명일 때는 **같은 runId**로 재요청한다.
- 별도 pending 지급과 소유를 나눠 저장하지 않는다. durable 출정/roll/contract가 재시도 근거이며 **종결·영수증·소유·해금을 한 스냅샷 교체로 확정**한다. 적 제압 자격만으로 보유량은 늘지 않는다.
- `IDeliveryProgressStore.Read/CompareExchange`로 저장소를 주입한다. 파일 저장은 별도 `.lock` 파일의 독점 핸들, 예상 payload 비교(CAS), 같은 디렉터리 임시 파일 write+Flush(true), 원자적 Move/Replace와 readback을 사용한다. 기존 저장이 있으면 `.bak`을 남긴다. 잠금 경쟁/쓰기/읽기 오류는 예외이며 성공으로 보고하지 않는다.
- 저장 중 IOException 등 발생 시 완료 UI를 먼저 표시하거나 새 출정을 만들지 말고, 동일 프로필/데이터로 재로드 후 **같은 token과 원래 종결 API**를 재시도한다. 반영 전 실패이면 같은 roll을 다시 적용하고, 실제 반영 후 응답만 실패했으면 최종 영수증을 반환해 증가0이다. 메모리에만 확정해 둔 소유 상태는 없다.
- 프로세스 재시작 후에는 Snapshot.runs의 runId/활동/entryKind로 같은 BeginRun을 호출해 토큰을 다시 얻는다. Eligible은 미확정 완료 재개, terminal은 기존 영수증 조회, Exploring은 아직 완료 자격이 없다는 뜻이다. 전투 중단 후 새로운 실제 출정을 시작한다면 과거 출정은 포기로 종결하고 새 runId를 발급하는 연결이 필요하다. 방/HP를 이 저장에서 복원하지 않는다.
- checksum 불일치·foreign profile·지원하지 않는 schema/계약·소유/영수증 불일치·잃어버린 primary+남은 backup은 거절한다. 자동 초기화나 옛 backup 승격은 중복 지급 위험이 있어 하지 않는다. 지급표/맵 버전을 바꾸면 같은 저장도 명시적인 마이그레이션 전에는 fail-closed다.
- SHA256은 우발 오염 검출이며 변조 방지 서명이 아니다. 실제 OS 전원 차단·스토리지 손상까지 보증하지 않는다. File.Replace 미지원 플랫폼은 성공으로 간주하지 않는다. 완료 ledger는 중복 방지를 위해 보존하고 현재 압축/보관 한도는 없다.

## 실제 검증과 AI 작업

- Unity 6000.4.7f1 격리 `evidence/CODE-040/Huntbound`, batchmode/nographics 컴파일 exit0(`compile.log`). 실제 UI·전투·Android·APK는 이번 카드에서 실행하지 않았다.
- AI Codex(정확한 모델명 미확인)가 규칙/저장/데이터를 작성했다. 하위 코딩 에이전트는 전용 규칙 테스트만 작성했다. 사용자/통합이 정한 규칙과 AI 구현 선택을 구분했으며 사용자 체감 승인을 추정하지 않았다.
- 최종 규칙 실행은 **141 PASS, exit0**이다. `rules.log`, `Code040Rules.cs`, `verification-exits.txt`에 근거가 있다. 검사 항목은 잠김/정식 해금·Verification 무지급·완료 전0·데이터 두 후보 추첨 경계·중복 수량·연타·동일 영수증·활동/프로필/버전 토큰 변조·단일 종결·등록/자격/정산 쓰기 전 실패·실제 반영 후 응답 오류·다른 난수 공급자로 재로드 후 같은 결과·CAS 경쟁·DTO 방어 복사·오염 ledger 거절이다.
- 실제 파일 I/O는 `io/b118964e61d0405fbefa53ad61f5dd32/` 안에서만 실행했다. 새 파일 쓰기, 원자적 교체/백업, 실제 서비스 재로드, stale CAS 거절, checksum/format/잘린 JSON, primary 유실+backup, 디렉터리 오인, 남은 tmp 미승격, 별도 legacy sentinel 보존을 확인했다. 실제 시스템의 옛 사용자 저장을 편집해 시험한 것은 아니다. 주입 오류는 메모리 저장소의 명시된 Before/AfterFailure seam이고 실제 전원 차단과 구별한다.
- `verified-files.json`의 신규 소스/JSON/메타 6파일이 원본과 격리 실행본 모두 SHA256 일치다. `excluded-files-baseline.json`의 HuntView/DeliveryView/DeliveryRegionRun/기존 PlayVerify 해시도 작업 중 일치했다. 메타 신규 GUID를 보존한다.
- GAME/TASKS/다른 카드의 상태 변경과 최종 완료 판정은 통합 담당에게 요청한다. 다음 우선순위는 별도 연결 카드에서 실제 지역의 생존/보스 자격·완료 버튼·실패/포기·새 출정을 위 API에 맞추고 제품/검수 문맥을 검증하는 것이다.

## 재현된 직렬화 버그와 수정

최초 규칙 실행(exit1)은 Verification 출정을 저장한 뒤 MarkSupervisorDefeated에서 `Receipt/terminal mismatch`로 실패했다. Unity JsonUtility가 null인 중첩 직렬화 클래스 영수증을 빈 인스턴스로 복원해, 미종결 출정에 영수증이 있는 것으로 읽은 것이 원인이다. 수정 전 소스 `DeliveryProgress-before-receipt-serialization-fix.cs`와 실패 로그 `rules-before-receipt-serialization-fix.log`를 증거 폴더에 보존했다.

저장 표현을 finalReceipts의 0/1개 목록으로 바꾸고, 공개 receipt 속성은 동일하게 유지했다. 빈 목록은 영수증 없음으로 round-trip되고 종결 시 한 개만 저장한다. 검증은 2개 이상·종결/영수증 불일치도 거절한다. 동일 전체 검사 재실행으로 초기 출정→자격→종결·재로드를 포함해141건이 통과했다. 수정 후 규칙 실행이 컴파일도 함께 수행했으며 Play나 제품 화면 연결 성공으로 확대 보고하지 않는다.
