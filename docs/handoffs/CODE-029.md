# CODE-029 지역 관리자와 실제 방 전투 연결

## 결과

2026-11-18 KST, 코딩 담당 Codex(모델명 미확인). `D:/StealTheMove`, `develop`, `587bd3e` 위 기존 변경을 보존했다. [작업 카드](../tasks/CODE-029.md), CODE-028 인계와 DES-051 확정 절, 역할/RPG 코딩 지침, AI_VERIFICATION_GUIDE를 읽고 실제 규칙 연결을 구현했다. **통합 대기**를 요청한다. 사용자 확정은 살아 있는 출정의 HP·미사용 보관 이월과 패배 후 입구 새 출정이다. AI가 구현·검사·격리 실행을 수행했고, 사용자의 플레이 판단은 작성하지 않았다.

## 변경 파일

| 파일(Huntbound/Assets 기준) | 실제 변경 |
| --- | --- |
| `Scripts/Delivery/DeliveryRun.cs` | 새 전투의 HP·보관을 한 번 복원하는 TryRestoreEntry, 승리 직전 보관/HP를 캡처한 DeliveryBattleResult, 첫 종료 한 번의 Finished 이벤트 추가. 기존 단독 Won/Deliver/Close의 보관 비움 동작은 유지한다. |
| `Scripts/Delivery/DeliveryRegionBattle.cs` + `.meta` | 지역과 실제 DeliveryRun 사이 규칙 어댑터. 방 진입 토큰·조우 수·좌표 검사, 실제 적 생성, HP/보관 복원, 토큰을 받은 입력/틱/상태 전달, 종료 결과 한 번 적용, 방 전이 전 구 전투 닫기, 패배·새 출정 연결. |
| `Editor/Delivery/DeliveryRegionBattleVerify.cs` + `.meta` | 신규56검사. 독립 하위 코딩 담당에게 이 파일만 배정했다. [검수 기록](../../evidence/CODE-029/tests-notes.txt) |

**INT-042가 소유한 View·Config·FirstRoom·아트·기존 Play Mode 소스와 공용 씬·GAME/TASKS는 편집하지 않았다.** DeliveryRun.cs의 기존 `.meta`도 유지했다. 수정 전 코어는 [before/DeliveryRun.cs](../../evidence/CODE-029/before/DeliveryRun.cs)에 보존했다. 이 인계 이후 코어와 신규 파일은 통합에 반환한다.

## 해결한 경계

이전에는 DeliveryRun.Restart가 기본 HP·빈 보관으로 시작하고, End(Won)도 보관을 지웠다. 따라서 지역에서 HP·보관을 유지해도 실제 다음 전투를 생성하면 잃거나 승리 뒤 null로 덮어쓸 수 있었다.

- `TryRestoreEntry(health, stored)`는 살아 있는 유효 HP(1..Config.health)와 검증된 dash 스냅샷을 새 전투에 한 번만 복원한다. 잘못된 입력은 상태를 바꾸지 않는다. 이미 이동/입력/공격/피격 등으로 진행한 전투에는 복원할 수 없다. 전달 DTO는 복사한다.
- `End`가 처음 종료될 때만 Result를 만들며, Won의 HP와 **보관 비우기 전 실제 미사용 슬롯**을 복사한다. 내부 기존 종료 정리를 끝낸 뒤 Finished를 호출한다. 실패/닫기 결과에는 보관을 싣지 않는다. Deliver·반복 Close가 최초 결과를 바꾸거나 이벤트를 반복하지 않는다. Restart는 새 전투 수명으로 Result를 초기화한다.
- 지역 어댑터는 현재 출정/진입/방 토큰과 실제 Battle.Result 참조가 맞을 때만 결과를 적용한다. Won은 실제 살아 있는 적0도 검사한 뒤 HP/보관 갱신→방 제압을 처리한다. Failed는 HP0과 빈 슬롯으로 출정을 실패시킨다. UI의 직전 프레임 보관 캐시를 추측하지 않는다.
- 재발송 입력 시 슬롯이 실제로 소비되면 같은 어댑터 입력 처리에서 지역 슬롯도 비운다. 재발송으로 마지막 적을 처치한 승리 결과 역시 null이므로 소비한 기술을 복원하지 않는다.
- 각 최초 방 전투는 새 DeliveryRun이다. 시간0·빈 콤보/예약·기술 이동/쿨다운과 해제 상태에서 HP·보관만 복원한다. 이전 방·출정 토큰의 입력/틱/결과는 거절한다. 구 전투의 구독을 해제하고 닫아 뒤늦은 이벤트도 현재 방에 적용하지 않는다.

## 실제 검증

Unity **6000.4.7f1**, 격리 `evidence/CODE-029/Huntbound`. 검증된 **CODE-028 격리 프로젝트**를 복사하고 이번 코어·헬퍼·검사와 신규 meta 총5파일만 갱신했다. 진행 중인 INT-042의 새 아트/화면 적용 상태에 대한 검증이 아니다. 공유 Unity는 조작하지 않았다.

| 검사 | 실제 결과와 증거 |
| --- | --- |
| `-batchmode -nographics -quit -executeMethod DeliveryCarryRegression.Run` | 종료0. **478 PASS = Delivery166 + 공격54 + 지역202 + 신규 연결56**. wrapper는 격리 프로젝트에만 있다. [rules.log](../../evidence/CODE-029/rules.log) |
| 기존 `DeliveryPlayVerify.Run` | 종료0, **DELIVERY PLAY90 PASS**. 기존 단독 첫 방의 패널 합성 포인터·콤보·흡수 아트·착지 해제·재발송·제압/배달·귀환/재진입·다중 공격 회귀. 소스 수정 없음. [playmode.log](../../evidence/CODE-029/playmode.log) |
| LOWER 실제2기 → 왕복 → YARD 실제3기 | 실제 DeliveryRun을 생성해 HP100→83·지정 돌진 흡수·착지를 실행했다. 기본 공격으로 LOWER2기를 실제 처치하고 승리 결과로 보관을 넘겼다. 문 왕복 시 생성0, YARD 새 전투에 HP83·보관 복원. 재발송으로 YARD3기를 실제 처치하면 다음 결과 보관은 null. 적 Health=0이나 지역 제압을 직접 대입해 성공 처리하지 않았다. 위치/적 HP/가드는 검사 전용 fixture다. |
| 수명/원자성 | 복원1회/유효 HP/복사, Won 결과 방어 복사·Finished1회, 같은 조우 중복 생성·이전 토큰 입력/틱/결과 거절. 2타 예약 중 실제 치명 피해 뒤 새 출정에서 입구·초기 HP·빈 보관, 이전 예약/닫힌 전투가 영향을 주지 않음. |
| 동일성 | 원본5파일과 실행 복사본 SHA-256 일치. [verified-files.json](../../evidence/CODE-029/verified-files.json), diff 공백 검사 통과. |

최종 [단독 첫 방 제압 캡처](../../evidence/CODE-029/basic-clear.png)를 직접 열어 기존 보관 비움·배달 버튼을 확인했다. 신규 지역 전투 연결56건은 규칙 객체 검사이며 문/미니맵이 화면에 표시된 Play Mode 검증은 아니다. 첫 규칙 실행은51건 모두 통과했고 검사 실패를 숨기기 위한 기대값 수정은 없었다.

Play 로그의 UnityEditor.Search.SearchDatabase 초기화 ArgumentOutOfRangeException1회는 이전 회차에도 있던 편집기 스택이다. 이후90검사와 종료0을 확인했으나 콘솔 무오류로 보고하지 않는다.

**증거 저장 실수:** 첫 Play 실행에서 기존 검증기의 기본 PNG 경로(CODE-027)를 놓쳐 CODE-027의 동명 캡처가 이번 실행 결과로 교체됐다. 기존 CODE-027 로그·소스 snapshot은 유지되지만 해당 PNG를 당시 실행 원본으로 간주하면 안 된다. 최초 로그를 `playmode-first-capture-path.log`로 보존하고, `DELIVERY_PLAY_EVIDENCE=D:/StealTheMove/evidence/CODE-029/`를 실행 프로세스 환경에 지정해 최종90건을 다시 실행했다. CODE-029 PNG/최종 playmode.log는 이 재실행 결과다. 과거 PNG가 원상 복구됐다고 보고하지 않는다.

## 후속 화면 연결 방법

1. 지역 출정 수명 동안 **하나의** `DeliveryRegionBattle(definition, region, combatConfig)`를 유지한다. 헬퍼는 내부 설정 사본에 지역 MaxHealth·arena·입장 위치/시선을 적용한다. 보스 방이면 지역 데이터의 HP/가드 검수값도 적용하지만 실제 보스 패턴은 추가하지 않는다.
2. Region.TryCommitDoor가 성공한 `entry`와 해당 방의 실제 spawn 목록으로 TryStartEncounter를 호출한다. 목록 수는 entry.EnemyCount와 일치하고 영역 안의 유한 좌표여야 한다. 조우/재발송 데이터와 위치의 실제 안전성은 후속 연결 담당이 확인한다. 안전 방·제압 재방문은 RequiresEncounter=false라 전투를 만들지 않는다.
3. 입력을 수집할 때 **그 시점의 entry.Token을 함께 저장**한다. 나중에 flush할 때 현재 토큰으로 바꿔 붙이지 말고 TryCommand/TryCommandBatch/TryTick에 원래 토큰을 전달한다. 같은 시각 입력 묶음은 TryCommandBatch로 보내면 기존 CommandBatch의 회피→특수→기본 공격 우선순위를 보존한다. B07은 수집 순서와 이전 출정 묶음 거절을 실제로 검사한다. 이 카드에서 기존 포인터/입력 큐를 바꾸지 않았다.
4. 직접 Battle.Hurt 등 외부 변경을 했다면 살아 있는 상태는 TrySync(token)로 전달한다. 입력/틱의 헬퍼 경유는 자동 동기화한다. 종료는 Finished에서 동기 처리되므로 Win 이후 Battle.StoredAttack(null)을 지역에 다시 직접 덮어쓰지 않는다.
5. 승리 후 Region.TryBeginDoor로 예약한 entry에 TrySuspendForDoor를 호출해 구 전투를 닫는다. 그 뒤 준비 완료면 Region.TryCommitDoor, 실패면 TryCancelDoor다. 이미 제압된 방이므로 취소돼도 적을 다시 만들지 않는다. 다음 최초 전투의 새 entry로 TryStartEncounter한다. 지역 새 출정은 헬퍼.RestartNewRun, 종료는 헬퍼.Close를 사용해 구독과 구 전투도 함께 정리한다.

미검증/다음 작업: 실제 지역 화면·문 충돌·미니맵·적 배치·실제 손/멀티터치·Android·영구 저장/정산. INT-042 결과와 이 코어의 실제 공유 프로젝트 결합 검증도 통합 담당이 해야 한다. 다음 우선순위는 **화면 연결 카드에서 토큰을 지닌 포인터 큐와 지역 전이 commit을 연결하고 LOWER 왕복을 실제 플레이로 확인**하는 것이다. 신규 원거리/보스 패턴·경제·성장 기능은 확대하지 않았다. APK·자동화 변경 없음. GAME/TASKS 갱신과 최종 완료 판정은 통합 담당에게 요청한다.
