# CODE-101 보라 봉인탄 제품 규칙 병합

2026-11-20 KST, 전투시스템 Codex. 요청 상태: **제품 규칙 병합·검증 완료, 통합 대기**. 기준 `D:/StealTheMove`, `develop` `587bd3eccf48a95ee826664cc9880160c06860ba` 위 기존 작업 트리다. [CODE-101 카드](../tasks/CODE-101.md) 범위에서 [CODE-098](CODE-098.md)의 검증된 규칙을 선별 병합했다. 제품의1-2 진입이나 새 표현이 완성됐다는 보고가 아니다.

## 변경 파일

| 경로 | 변경 |
|---|---|
| `Huntbound/Assets/Scripts/Delivery/DeliveryAttack.cs` | 원 공격 종류/실루엣 고정 메타데이터, 재발송탄, readonly 발사 이벤트 추가 |
| `Huntbound/Assets/Scripts/Delivery/DeliveryConfig.cs` | 흡수 가능한 projectile 및 같은 종류 재발송 등록 검증. 기존 돌진/빨간 탄 조건 보존 |
| `Huntbound/Assets/Scripts/Delivery/DeliveryRun.cs` | 보라 탄 후보·흡수·보관·직선 재발송·연속 충돌·이월·종결 정리 연결 |
| `Huntbound/Assets/Scripts/Delivery/DeliveryPurpleSealerConfig.cs` + `.meta` | 기존 설정을 보존하는 신규 등록 API |
| `Huntbound/Assets/Resources/Delivery/PurpleSealer.json` + `.meta` | 별도 적 프로필/공격/재발송 외부 데이터 |

기존 세 제품 소스는 CODE-098 시작 해시와 같음을 확인한 뒤 변경을 병합했다. [기준 비교](../../evidence/CODE-101/merge-baseline-check.json), [수정 전](../../evidence/CODE-101/before/), [수정 후](../../evidence/CODE-101/after/), [검토 patch](../../evidence/CODE-101/product-merge.patch), [기존 meta 보존](../../evidence/CODE-101/existing-meta-preservation.json)이 근거다. 원본의 기존 meta3개를 유지했고 신규 meta2개의 GUID 중복 없음도 확인했다.

이 인계·[API 인계](CODE-101-api.md)·`evidence/CODE-101/`도 작성했다. View/기존 FirstRoom·LemMotion·빨간 WarehouseSealer 데이터/환경/저장/타이틀/공유 에디터/씬/프로젝트 설정/GAME/TASKS/APK는 본 작업에서 수정하지 않았다.

## CODE-099 연결 계약

세부 호출 예시·시각 이벤트·수치는 먼저 작성한 [CODE-101-api.md](CODE-101-api.md)를 사용한다. 제품에서 TEST 접두사를 제거한 실제 계약은 다음과 같다.

| 항목 | 값 |
|---|---|
| Resources | `Delivery/PurpleSealer` |
| profile / attack / resend | `purple-sealer` / `sealer-purple-shot` / `seal-return` |
| sourceSilhouetteId | `Delivery/Art/sealing-machine-idle` |
| 등록 | `DeliveryPurpleSealerConfig.Load().RegisterInto(source)` → 새 설정 반환 |
| 적 연결 | `run.ConfigureEnemy(enemy, purple.profile)` |

기존 빨간 탄과 같이 쓸 때는 `DeliverySealerConfig.Load().RegisterInto(DeliveryConfig.Load())`에 보라 등록을 추가한다. 기존 전역 적 패턴이나 빨간 탄의 색을 보라색으로 덮어쓰지 않는다. 신규 JSON의 보라색은 표현 연결 참조이며 View는 아직 수정하지 않았다.

접촉 전190ms 안의 특수 입력으로 해당 보라 탄만 취소하고 한 통을 보관한다. 착지·버튼 해제·새 입력은 조준한 직선 한 발을 발사하며 첫 살아 있는 적에서 소모된다. 렘은 발사 중 돌진하지 않는다. 이미 발사한 탄은 회피/비치명 피격 이후에도 비행하고 방/종결 때 정리한다. 돌진 전용 보너스를 원거리로 확대하지 않았다. 보관 중 기본 공격은 한 통을 소비하지 않는다.

**이월은 실제 Won 결과의 `Result.StoredAttack` → 새 Run의 `TryRestoreEntry`를 사용한다.** navigation Run을 거쳐도 출처·HP를 유지함을 이번에 실행했다. 기존 `DeliveryRegionRun.CopyStored`는 여전히 돌진 전용 검증/복사다. 이 경로를 새 보라 탄 이월에 그대로 재사용하지 않는다. 해당 파일은 이번 소유 범위 밖이며 변경하지 않았다. 영구 저장 지원을 추가한 것은 아니다.

발사 표현은 `AttackLaunched`의 readonly `DeliveryAttackLaunch`와 `ResentProjectiles`를 읽는다. 실제 피해는 기존 `EnemyDamaged`에서만 표시한다. 이벤트 ID/Generation은 **같은 Run 안의 식별자**다. 새 Run으로 바인딩할 때 구독·중복 방지 캐시를 초기화하거나 Run 참조까지 키에 포함한다. 이월된 SourceOwnerId도 이전 Run의 출처이므로 현재 방의 동명 적을 다시 찾아 실루엣을 계산하지 않는다. 보관된 SourceKind/SourceSilhouetteId를 사용한다. LastLaunch는 마지막 한 이벤트 캐시이며 전체 큐가 아니다.

## 실제 검증

현재 제품의 Assets·Packages·ProjectSettings **866개 파일을 새 `evidence/CODE-101/ProductProject`로 복제**하고 해당 제품의 PackageCache를 복사해 Unity6000.4.7f1에서 컴파일·모델 규칙을 실행했다. 공유 에디터/MCP를 조작하거나 Play에 진입하지 않았다. 제품 소스/API/리소스를 직접 사용했으며 CODE-098의 TestConfig·TEST ID로 대체하지 않았다.

**두 배치 실행 모두 종료0, 총844개 assertion PASS**. CODE-098의 과거534개를 재사용해서 합산한 것이 아니라 이번 제품 복제본에서 새로 실행한 수다.

| 이번 실행 | 결과 | 근거 |
|---|---|---|
| 신규 제품 리소스/등록/보라·빨간 혼합/경계/출처/발사/최신 콤보 | 293 PASS | [규칙 로그](../../evidence/CODE-101/unity-product-rules.log)·[신규 assertion](../../evidence/CODE-101/code101-assertions.txt) |
| 기존 기본/흡수/재발송·돌진·빨간 봉인탄 | 145 +54 +42 PASS | 같은 로그, [요약](../../evidence/CODE-101/code101-projectile-result.txt), [종료0](../../evidence/CODE-101/exit-code.txt) |
| 실제 첫 배달 정의/로더 | 53 PASS | [호환성 로그](../../evidence/CODE-101/unity-product-compatibility.log) |
| 첫 배달 세션·문 이동·보관/HP·재시작·종료 | 30 PASS | 같은 호환성 로그 |
| 기존 창고 지역 정의·문·원자적 전이·이월/보급/재시작 | 202 PASS | 같은 로그의 `DELIVERY REGION VERIFY` |
| 실제 보라 탄 보관→기본 타격 승리→navigation/다음 전투 이월→조준 재발송 | 25 PASS | [결과 JSON](../../evidence/CODE-101/product-compatibility-result.json), [실제 trace](../../evidence/CODE-101/product-compatibility-trace.txt), [종료0](../../evidence/CODE-101/compatibility-exit-code.txt) |

보라 탄 검사는191/190/189/0ms 접촉 경계·늦은 입력·홀드/해제·후보 경합·원 적 이동/퇴장/새 공격·같은 대상 중복 방지·가드 우선·이동 적 상대속도·30/60/120Hz와 큰delta·정확 수명/거리/벽 경계·들어오는 탄과의 동시 치명타·방/실패/승리/재시작 정리를 포함한다. HP18 동시 접촉은 실패, HP19는 피해 후 생존 승리다. 자세한 fixture 범위는 [검증 계획](../../evidence/CODE-101/verification-plan.md)과 assertion 목록에 남겼다.

추가 이월 검사는 실제 보라 탄을 흡수해 HP93/한 통을 보관한 뒤, HP1 적을 **실제 기본 타격/Damage/Finished**로 쓰러뜨려 Won 결과를 생성했다. 결과의 방어 복사·옛 Run 종료 이후 보존·navigation/새 전투 복원을 확인했고 새 조준으로 발사한 한 발의 HP24 피해 이벤트가 정확히1회였다. HP1·배치·AI 지연은 명시적 모델 fixture이며 실제 난도/수동 플레이 결과가 아니다.

옛 검사 사본의 배율1/범위1.2 fixture와 현재 배율0.8/범위1.5 콤보 검사는 분리했다. 구640×640 ART-047 임포트/피벗 검사21개는 **제외**했으며 통과로 합산하지 않았다. 첫 배달 세션 검사의 WinFixture도 복제본에서만 `ImpactTime/speedScale`로 환산했다. 제품 Editor 검사 원문은 수정하지 않았다. clone에서 다른 제품 입력과 다른 파일은 이 네 검사 fixture뿐임을 확인했다.

[최종 무결성 기록](../../evidence/CODE-101/final-integrity.json): 제품866개 입력은 복제 시점 이후 동일, View/기존 데이터13개 보존, 작성한 소스/리소스/meta7개는 실행 사본과 모두 SHA-256 일치. [실행 스크립트](../../evidence/CODE-101/Run-Verification.ps1)는 기본값으로 규칙, `-Suite compatibility`로 추가 호환성을 실행한다. [무결성 스크립트](../../evidence/CODE-101/Audit-Integrity.py)도 재실행 가능하다.

## 남은 검증과 통합 요청

CODE-099는 위 정식 리소스/API로1-2에 연결하고, ART-071 표시 담당은 탄별 보라/빨강 구별·머리 흡수/재발송·원 공격자 실루엣·새 방 바인딩의 이벤트 정리를 구현한다. 두 작업은 이번 카드에서 실행하지 않았다. 기존 View는 새 탄을 표시/구별하도록 수정되지 않았으므로 제품에서 보라 탄 전투가 시각적으로 완성됐다고 보고하면 안 된다.

실제1-2 진입/제품 씬 Play, 실제 터치·조준 가독성, ART-071 재생, 새 스테이지 난도/성능, 실제 저장/정산·해금, Android는 **미검증**이다. 다음 우선순위는 승인된 새 방·표현 연결 뒤 실제 Play에서 흡수→보관→재발송과 문 이동 이월을 확인하는 한 건이다. 통합 담당에게 CODE-101의 규칙 납품 수락과 상태 갱신을 요청한다.

## AI 작업과 판단 기록

통합이 CODE-098의 검증된 규칙을 지정된 제품 파일에 병합하도록 범위와 보존 대상을 정했다. Codex가 구현/검사 하위 담당에게 독립 파일을 배정했고 부모가 최신 제품 전체 복제·Unity 실행·추가 이월 검증·최종 대조를 수행했다. 도구에 표시된 세부 모델명은 미확인이다. 테스트 fixture의 시간 환산과 옛 아트 검사 제외는 검증 범위를 정확히 분리하기 위한 AI의 판단이며 사용자 실제 체감 평가를 대신하지 않는다. 이번 CODE-101 실행에서 제품 결함을 새로 발견/수정한 것으로 보고할 항목은 없고, 초기 보라 탄 분기·동시 피해 문제의 수정 이력은 CODE-098 인계를 따른다.
