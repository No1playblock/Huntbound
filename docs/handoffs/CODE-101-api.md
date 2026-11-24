# CODE-101 제품 전투 규칙 API 인계

2026-11-20 KST, 전투시스템 구현 하위 에이전트. 기준 D:/StealTheMove develop 587bd3e 위 미커밋 변경 보존. [CODE-101 카드](../tasks/CODE-101.md)에 따라 CODE-098 검증 규칙을 제품에 병합했다. **요청 상태: 통합 검증 대기. 이 문서는 API/소스 인계이며 최신 제품 Unity 실행 결과는 부모 담당이 별도 기록한다.**

## 변경 범위와 근거

- 수정: 제품 `DeliveryAttack.cs`, `DeliveryConfig.cs`, `DeliveryRun.cs`.
- 추가: `Huntbound/Assets/Scripts/Delivery/DeliveryPurpleSealerConfig.cs`와 meta, `Huntbound/Assets/Resources/Delivery/PurpleSealer.json`과 meta.
- 기존 세 소스는 CODE-098 시작 해시와 모두 같았다. [기준 비교](../../evidence/CODE-101/merge-baseline-check.json), [수정 전](../../evidence/CODE-101/before/), [수정 후](../../evidence/CODE-101/after/), [병합 patch](../../evidence/CODE-101/product-merge.patch), [작성 직후 해시](../../evidence/CODE-101/product-authored-hashes.json)에 기록했다. 따라서 CODE-098에서 검증된 변경만 반영했으며 중간 변경을 덮어쓰는 상황은 없었다. 기존 세 meta 바이트는 [동일성 기록](../../evidence/CODE-101/existing-meta-preservation.json)에서 모두 보존 확인했다.
- `DeliveryView*.cs`, FirstRoom/LemMotion/빨간 WarehouseSealer 데이터, 씬·카메라·저장·타이틀·공유 에디터·GAME/TASKS/APK는 이 구현 담당이 변경하지 않았다.

## CODE-099 및 표시 담당 연결

제품 ID는 다음과 같다. TEST 접두사는 제품에 사용하지 않는다.

| 항목 | 제품 계약 |
|---|---|
| Resources 경로 | `Delivery/PurpleSealer` |
| profile.id | `purple-sealer` |
| attack.id | `sealer-purple-shot` |
| resend.id | `seal-return` |
| profile.sprite / sourceSilhouetteId | `Delivery/Art/sealing-machine-idle` |

```csharp
var purple = DeliveryPurpleSealerConfig.Load();
var baseConfig = DeliveryConfig.Load();
// 같은 방에 기존 빨간 봉인기가 필요하면 먼저 등록한다.
var mixedConfig = purple.RegisterInto(DeliverySealerConfig.Load().RegisterInto(baseConfig));
var run = new DeliveryRun(mixedConfig);
var enemy = run.AddEnemy(purpleSpawnXZ);
run.ConfigureEnemy(enemy, purple.profile);
```

`RegisterInto`는 원본을 복제하고 attacks/resends를 함께 추가한 새 설정을 반환한다. 같은 ID 중복 등록은 Validate 오류이며 호출자가 한 번만 등록한다. 기존 전역 enemyPattern/기존 적 profile을 교체하지 않는다. `ConfigureEnemy`는 아직 공격을 시작하지 않은 활성 적에 적용한다. 실제 1-2 배치/진입은 후속 담당이 연결한다.

기존 빨간 탄의 전역 크기/높이/색은 보존한다. 기본 설정에 projectileSize가 없을 때만 새 JSON의 size/height를 보충한다. JSON의 보라 projectileColor는 별도 표시 연결용 참조이며 등록 함수가 전역 색을 보라색으로 덮어쓰지 않는다. 기존 View만 사용하면 혼합 탄이 색으로 구별된다고 주장할 수 없다. 표시 담당은 공격 ID/흡수 가능 여부로 별도 스타일을 선택해야 한다.

## 수치와 규칙

제품 JSON에서 들어오는 탄은 예고0.9초, 속도4, 수명2초, 반경(width)0.18, 피해18, 회복1.5초이며 예고 시작 조준을 고정한다. 재발송탄은 속도8, 수명0.75초, 최대거리6, 반경0.18, HP/가드 피해24/24, 행동 시간0.28초다. 이 수치는 CODE-098 시제품 수치를 외부 데이터로 채택한 첫 통합값이며 조정 시 다시 검증한다.

접촉까지190ms 안에 특수 입력하면 해당 보라탄만 취소하고 한 통을 보관한다. 착지·특수 해제 후 새 입력은 현재 조준 방향으로 한 발을 발사한다. 이 재발송에서 플레이어는 돌진하지 않는다. 첫 살아 있는 적에서 가드 우선 피해를 적용하고 탄을 소모한다. 원거리 재발송은 기존 돌진 전용 HP 보너스를 적용하지 않는다. 이미 발사한 탄은 회피/비치명 피격 후에도 비행하며 방 전환·재시작·실패·닫기·최종 승리에 정리한다.

원 적 이동/퇴장/다음 공격과 탄의 출처는 독립이다. 후보 경합은 접촉 시각→원 적ID→공격 인스턴스ID 순서다. 새 재발송탄 최종 킬과 들어오는 탄이 동시 접촉하면 들어오는 피해를 먼저 확정하고 살아 있을 때 승리한다. 기존 돌진/기본 공격의 종결 우선순위까지 재설계하지 않았다.

## 이벤트와 출처

- `DeliveryAttackInstance.SourceKind/SourceSilhouetteId`는 생성 시 고정한 readonly get 값이다. 공개 Definition 변경으로 원 출처를 다시 계산하지 않는다.
- `DeliveryStoredAttack`는 `SourceKind/SourceSilhouetteId/SourceOwnerId/SourceInstanceId`를 보관하고 `DeliveryBattleResult` 복사/`TryRestoreEntry` 이월도 보존한다. 실제 영구 저장 형식은 변경하지 않았다.
- `run.AttackLaunched`는 실제 들어오는 발사체 생성과 재발송 시작에 각각 한 번 발생한다. `DeliveryAttackLaunch`는 readonly 필드 `Id, Generation, At, IsResend, SourceKind, ResendKind, SourceOwnerId, SourceInstanceId, SourceSilhouetteId, Position, Direction`을 갖는다. 빨간 탄 ResendKind는 null일 수 있다. Position/Direction은 XZ 지면 좌표를 담는 Vector2다.
- `LastLaunch`는 마지막 한 이벤트의 캐시다. 전체 큐가 아니므로 View는 구독 후 `(Generation, Id)`로 중복을 방지한다. 방 전환/모든 종결에 null, 재시작에는 Generation 변경이다.
- `ResentProjectiles`는 실제 재발송탄 목록이다. `Position`, `Velocity`, `Active`, `ExpiresAt`, `Generation`, `SourceInstanceId`, defensive snapshot인 `Definition`을 읽어 표시한다. `EnemyDamaged`는 기존 실제 피해 이벤트이며 발사 이벤트로 추가 피해를 만들지 않는다. 구독 해제/방 전환/종결 시 남은 연출도 정리한다.

## 검증 수준과 남은 작업

이번 구현 담당이 수행한 검증은 소스/JSON 정적 대조, CODE-098 기준 해시 및 기존 meta 보존 확인이다. [CODE-098 인계](CODE-098.md)의 독립 Unity 534 assertion 통과는 선행 시제품 근거이며 이번 제품 병합의 실행 통과로 대체하지 않는다. 부모 담당의 최신 제품 사본 컴파일·모델 실행 결과가 필요하다. 제품 씬 Play, 실제 1-2 진입, 탄별 표시, ART-071 모션/실루엣, 터치, 영구 저장, Android는 이 담당 미실행이다.

AI 작업은 Codex 도구(모델명 미확인)로 검증된 코드 선별 병합·JSON 정식 ID 변환·새 meta 생성·API 기록이다. 사용자가 밝히지 않은 판단 이유는 작성하지 않았다. 후속 담당은 정식 리소스/ID를 사용하고 1-1/빨간 탄/돌진/2타 입력 회귀와 한 통 이월을 실제 진입에서 확인한다. 최종 완료 판정과 TASKS 변경은 통합 담당이 한다.
