# CODE-098 보라 봉인탄 격리 전투 인계

2026-11-20 KST, 전투시스템 Codex. 기준 `D:/StealTheMove`, `develop` `587bd3eccf48a95ee826664cc9880160c06860ba` 위 기존 변경을 보존했다. [작업 카드](../tasks/CODE-098.md)와 [INT-055](INT-055.md)의 독립 규칙/데이터 시제품 범위다. **요청 상태: 시제품 통합 대기. 제품 연결 전 단계다.** GAME/TASKS/타 작업 카드·제품 런타임·공유 에디터·실제 저장·APK를 변경하지 않았다.

## 구현과 연결 계약

기존 DeliveryRun/Attack/Config를 [prototype](../../evidence/CODE-098/prototype/)에 복사해 실제 전투 규칙 흐름을 확장했다. 원 탄 접촉 예측으로 접촉 전190ms 안에 흡수하고, 원 탄만 취소하여 한 통 보관한다. 착지·특수 버튼 해제·새 입력 후 현재 조준 방향으로 한 발을 발사한다. 렘은 이 재발송에서 돌진하지 않으며, 탄은 첫 살아 있는 적에게 피해/가드 피해를 적용하고 소모된다. 이미 발사한 탄은 회피/비치명 피격 뒤에도 비행하며, 방 전환·실패·재시작·종료·최종 승리에 정리된다.

보라 돌진과 보라 탄의 후보는 실제 접촉까지 시간→원 적ID→공격 인스턴스ID 순서로 고른다. 빨간 탄은 후보에서 제외한다. 날아온 탄이 원 적의 이동·사망·퇴장·다음 공격과 독립적으로 출처를 유지한다. 오래된 탄을 흡수하면서 그 적의 새 공격/회복 상태를 취소하지 않는다. 기존 돌진 재발송과 돌진 전용 HP 보너스는 유지하며, 새 원거리 재발송에 그 보너스를 확대하지 않는다.

### 외부 TEST 데이터

[PurpleSealer.json](../../evidence/CODE-098/prototype/PurpleSealer.json)은 신규 정의, [TestConfig.json](../../evidence/CODE-098/prototype/TestConfig.json)은 돌진/빨간 탄과 결합한 검사 설정이다. 다음 ID와 수치는 **시제품용 제안**이며 제품 확정/연결을 주장하지 않는다.

| 항목 | 시제품 값 |
|---|---|
| profile | `test-purple-sealer` |
| attack / resend | `test-sealer-purple-shot` / `test-seal-return` |
| 원 적 sprite / sourceSilhouetteId | `Delivery/Art/sealing-machine-idle` |
| 들어오는 탄 | 예고0.9초·속도4·수명2초·논리 반경(width)0.18·피해18·회복1.5초·예고 시작 방향 고정 |
| 재발송탄 | 속도8·수명0.75초·최대거리6·논리 반경0.18·HP/가드 피해24/24·첫 적에서 소모 |
| 재발송 행동 시간 | 0.28초. 이 행동 종료와 탄 비행 종료는 별개 |

`DeliveryPurpleSealerConfig.Load().RegisterInto(source)`가 공격/재발송을 함께 등록한 새 설정을 반환한다. 원본 설정을 수정하지 않고 중복ID는 거절한다. 돌진 기본 설정 또는 기존 빨간 봉인기 등록 뒤에 사용하고, 새 적에 `run.ConfigureEnemy(enemy, purple.profile)`를 적용한다. 공통 `enemyPattern`을 보라 패턴으로 덮어써 기존 적을 바꾸지 않는다. 실행용 리소스는 격리 프로젝트의 `Resources/CODE098/PurpleSealer.json`이다. 제품 리소스 등록은 통합의 별도 작성권 배정이 필요하다.

기존 빨간 탄의 전역 색/크기를 보존한다. 분리 JSON의 보라색은 후속 View 연결용 참조이며 **이 시제품이 보라/빨강 혼합 렌더를 구현한 것은 아니다**. 위 silhouette ID는 실제 존재하는 원 적 그림의 참조다. 새 검은 실루엣 그림이나 ART-071 모션을 만들거나 연결하지 않았다.

### 원 공격자와 시각 발사 이벤트

- `DeliveryAttackInstance`의 생성 시 고정 `SourceKind`·`SourceSilhouetteId`, 보관 객체의 `SourceOwnerId`·`SourceInstanceId`를 사용한다. 설정/원 적/공개 Definition이 나중에 바뀌어도 이 출처 값은 바뀌지 않는다. 이월 복사도 같은 출처를 보존한다. 실제 공용 저장 형식은 수정하지 않았다.
- `AttackLaunched`는 실제 들어오는 발사체 생성과 재발송 시작에 각각 한 번 발생한다. `DeliveryAttackLaunch`는 readonly 값으로 `Id, Generation, At, IsResend, SourceKind, ResendKind, SourceOwnerId, SourceInstanceId, SourceSilhouetteId, Position, Direction`을 갖는다. 들어오는 빨간 탄의 ResendKind는 null일 수 있다. 기존 적 돌진 시작용 새 이벤트까지 추가한 것은 아니다.
- Position/Direction은 XZ를 담는 Vector2 지면 좌표·정규 방향이다. 현재 원 적 Transform으로 다시 계산하지 않는다. 재발송탄 목록 `ResentProjectiles`의 위치/속도/활성 상태를 표시하고, 피해 연출은 기존 `EnemyDamaged`의 실제 HP/가드 변화로 처리한다. 발사 이벤트로 추가 피해를 만들지 않는다.
- `LastLaunch`는 마지막 이벤트 한 개의 캐시이며 전체 이벤트 큐가 아니다. View는 이벤트를 구독하고 `(Generation, Id)`로 중복 재생을 막는다. 같은 Run에서 Id는 단조 증가하며 방/재시작에 Generation이 바뀐다. 모든 종결/방 전환에 LastLaunch를 비운다. 재진입·닫기 때 구독과 남은 연출도 정리한다.

## 실행 기록

Unity6000.4.7f1의 별도 `evidence/CODE-098/RulesProject`에서 `-batchmode -nographics -executeMethod Code098ProjectileVerify.Run`을 실행했다. **최종534개 assertion PASS, 종료 코드0**. 실행 방법은 [검증 README](../../evidence/CODE-098/README.md), [스크립트](../../evidence/CODE-098/Run-Verification.ps1)에 있다. [최종 로그](../../evidence/CODE-098/unity-rules.log), [요약](../../evidence/CODE-098/projectile-result.txt), [종료 코드](../../evidence/CODE-098/exit-code.txt), [신규 assertion 목록](../../evidence/CODE-098/assertions.txt), [경합 관찰값](../../evidence/CODE-098/observations.txt)이 실제 증거다.

| 실행 범위 | 결과 |
|---|---|
| 신규 CODE098 규칙/등록/경계 | 293 PASS |
| 기존 기본 공격·흡수·재발송 DeliveryVerify | 145 PASS |
| 기존 돌진 공격 인스턴스 DeliveryAttackVerify | 54 PASS |
| 기존 빨간 봉인탄 DeliverySealingVerify | 42 PASS |
| 구 ART047 그림 임포트/피벗 검사 | 21개 명시 제외. 통과 수에 포함하지 않음 |

신규 검사는 접촉 전191/190/189/0ms와 늦은 입력, 예고 중 후보 없음, 원 탄1회 소비·피해0·보관1개·한 발 재발송, 버튼 홀드/해제, 원 적 퇴장/새 공격, 설정/공개 Definition 변조 후 출처 보존, 기본/빨간 탄 등록과 원본 불변, 외부 profile의 자동 Rest→Warning→실제 발사를 확인했다. 첫 살아 있는 대상만 명중, 가드 우선/HP 넘침 없음, 조준 고정·행동 중 제자리, 발사 후 회피/피격 비행 유지, 수명/거리/벽의 정확 경계와 바깥 거절도 통과했다.

재발송은30/60/120Hz·0.2/2초 delta, 이동 적과의 상대속도 접촉은60Hz·0.4/2초 delta로 비교했다. 두 outgoing 동시 경합은 생성자/목록에 명시 주입한 fixture이며 한 통에서 두 발을 발사한 결과가 아니다. 적AI 지연·배치·HP·벽 밖 표적 중심 등 경계 fixture를 제품의 실제 방 배치/수동 플레이로 보고하지 않는다. ID/세대, 방 이동·실패·닫기·재시작·최종 킬 정리와 늦은 중복 명중도 확인했다.

최신 설정 배율0.8/범위1.5의 단독 명중162.5ms·연계418.75ms·예약 후 회피 취소는 별도 신규 검사다. 옛 회귀 checker는 **검사 복사본에서만** 배율1/범위1.2로 fixture를 고정했고 구640×640 그림 검사는 제외했다. 옛 assertion 본문을 제품 현재 값 전체의 검증으로 확대하지 않는다. 제품/복사 리소스의 최신 배율과 범위는 되돌리지 않았다.

원본 제품 소스4개 SHA-256 보존과 실행 사본9개 일치를 [final-integrity.json](../../evidence/CODE-098/final-integrity.json)에 기록했다. 최종 확인 수준은 **정적 검토·Unity 컴파일·실제 모델 실행**이며 씬 Play/화면/터치/대상 빌드 검증과 구분한다. 초기/두 번째 실패는 검사 fixture와 아트 범위 불일치 이력이고 최종 통과로 숨기지 않았다.

## 수정 중 확인한 문제

1. 초기 사본의 흡수 가능 등록 조건에서 정상 kind 일치도 `else if`로 내려가 거절하는 분기를 정적 검토로 발견하고 분리했다. 실제 Unity 실패로 발견한 것으로 기록하지 않는다.
2. 초기 시제품은 outgoing 피해를 MoveTo에서 적용하므로 최종 적 킬과 빨간 탄 동시 접촉 때 빨간 피해보다 먼저 승리할 수 있었다. 정적 검토 후 incoming 피해→생존 확인→outgoing 피해 순서로 옮겼다. 수정 후 실제 모델에서 같은125ms 접촉의 HP18은 Failed/HP0/적HP12, HP19는 Won/HP1/적HP0을 확인했다. 수정 전 동시 피해 실행 로그는 없다. 이 수정은 새 원거리 재발송 경로에 적용한다. 기존 돌진/기본 공격의 모든 동시 종결 우선순위를 재설계한 것은 아니다.
3. 옛 회귀 검사는 배율1·범위1.2·640×640 ART-047을 가정한다. 최신 제품 설정은 배율0.8·범위1.5이고 그림도 교체됐다. 첫 실행은 신규164개 통과 뒤 옛130ms 검사에서 실패, 두 번째는 신규279개 통과 뒤 옛 그림 검사에서 실패했다. 제품 값을 되돌리지 않고 격리 검사 fixture만 분리했다. [첫 로그](../../evidence/CODE-098/unity-rules-initial.log) · [두 번째 로그](../../evidence/CODE-098/unity-rules-second.log).

## 통합 대기와 다음 우선순위

통합은 [prototype.patch](../../evidence/CODE-098/prototype.patch)를 검토한 뒤 공유 전투 파일의 작성자를 배정한다. 이 자료를 제품 폴더에 통째로 복사하면 동명 클래스가 중복되므로 기존 파일에 변경을 병합하고 독립 등록 파일/외부 데이터를 추가해야 한다. CODE-099/DES-066의1-2 배치에서는 위 TEST ID를 모두 함께 참조하거나, 정식 ID로 결정한 경우 profile/attack/resend/배치 전체를 일관되게 바꾼다.

다음 우선순위는 권한을 받은 제품 통합에서1-2 실제 방에 보라 적을 연결하고 ART-071/원 적 실루엣·탄별 색·조준·버튼 표시를 실제 Play로 대조하는 한 건이다. 이후 기존1-1/빨간 탄/돌진 및 문 이동·미사용 한 통 이월을 제품 진입에서 확인한다. 제품 Play, 혼합 탄 렌더, 새 머리 흡수/재발송 애니메이션, 실제 터치, 성능, 실제 저장, Android는 미검증이다.

## AI 작업과 사용자 판단

사용자/통합이 돌진과 별도 보라 원거리 탄, 기존 빨간 탄 유지, 시제품 선검증 범위를 정했다. Codex가 복사본 구현·검사·배치 Unity 실행·이 인계서를 작성했고 하위 구현/검사 담당이 독립 파일을 분담했다. 도구에 표시된 세부 모델명은 미확인이다. 비관통·TEST 수치·동시 새 탄 접촉의 피해 우선은 AI가 시제품 구현 판단으로 제안했으며 사용자의 별도 확정 사실로 적지 않는다. 사용자 실제 조작 평가를 수행한 것으로 기록하지 않는다.
