# CODE-033 창고의 적 안내와 잠긴 문 표시

## 결과와 반환

- 2026-11-18 KST, 코딩대화 Codex. 기준은 `D:/StealTheMove`, `develop` / `587bd3eccf48a95ee826664cc9880160c06860ba` 위 기존 미커밋 작업본이다. [카드](../tasks/CODE-033.md)·[INT-044 관찰](INT-044.md)과 역할·AI 검증 지침에 따라 수정했다. 요청 상태는 **통합 대기**다.
- **아래 네 파일의 작성권을 통합 담당에게 반환한다. 활성 런타임 편집은 없다.** 기존 CODE-032 봉인기·카메라와 INT-043 감독기 준비 자세, 공격·피해·문 개방/충돌 조건을 유지했다. GAME/TASKS·공유 씬·아트 원본·공유 Editor는 수정하거나 조작하지 않았다.

## 재현과 원인

격리본에서 수정 전 창고162·봉인기46 Play 검사를 실행해 종료0을 확인하고, 해당 실행의 화면을 직접 열었다. [입구](../../evidence/CODE-033/before-warehouse/warehouse-entry-16x9.png)에는 적이 없는데 상부 봉인기 안내가 있었다. [상부 실탄 화면](../../evidence/CODE-033/before-sealer/upper-projectile-launched.png)에서는 잠긴 문 바닥과 봉인기 사선이 같은 빨강이었다.

`DeliveryViewWarehouse.RenderWarehouse`가 boss 외 모든 방의 message에 전역 `placeholderNote`를 대입한 것이 안내 원인이다. 문 바닥은 `ordinaryColor`를 잠금 색으로 사용해 빨간 공격용 색을 공유했다. 플레이 관찰은 INT-044가 먼저 보고했고, 이번 대화가 같은 조건의 격리 실행·코드 대조로 확인해 수정했다. 사람의 수동 경로 완주를 수행한 것으로 보고하지 않는다.

## 변경 파일과 동작

| 파일 (`Huntbound/Assets/` 기준) | 수정 |
|---|---|
| `Scripts/Delivery/DeliveryWarehouseSession.cs` | `Guidance`에서 실패/완료·보스·안전/제압 방·살아 있는 봉인기/비행 중 봉인탄·순찰기 전투를 구분한다. 문 전용 색과 안내/문구 설정을 읽고 누락·비정상 색을 검증한다. |
| `Scripts/Delivery/DeliveryViewWarehouse.cs` | 현재 Guidance를 표시한다. 안전/제압/실패/완료의 동일 안내가 message와 phase 두 줄에 반복되면 message만 숨겨 한 번 표시한다. 문 바닥에 공격 색 대신 문 전용 색을 사용하고 잠금 라벨 클래스를 적용한다. |
| `Resources/Delivery/WarehouseEncounters.json` | 전역 placeholder를 `sealerNote`·`patrolNote`로 교체. 황금색 잠금 `(0.8,0.68,0.32,1)`·청록색 개방 `(0.35,0.75,0.72,1)`, `[X] 잠김`·`[ ] 문`을 데이터로 지정한다. 조우 배치·수치·카메라 가중치는 유지한다. |
| `Resources/Delivery/Warehouse.uss` | 잠금 라벨의 황금색 글자/테두리와 미니맵 잠금 연결선의 황갈색 스타일. 기존 x 기호·방향·잠금 정보는 유지한다. |

봉인기가 살아 있거나 발사 후 남은 활성 탄체가 있으면 봉인기 안내를 표시한다. 봉인기만 처치하고 순찰기가 남았으며 탄체도 없으면 순찰기 안내로 바뀐다. 마지막 적 제압 후에는 제압/이동 안내가 나오며 실패·새 출정에서도 전투 안내가 남지 않는다. 보스의 전용 note·실시간 패턴 phase를 유지한다. 빨강 사선/위험·보라 실선/봉투의 공격 분류는 변경하지 않았다.

[수정 전 네 파일](../../evidence/CODE-033/before/)·[실제 변경 diff](../../evidence/CODE-033/changes.patch)·[원본/격리본 해시8건](../../evidence/CODE-033/verified-files.json)을 남겼다. 네 산출물과 기존 meta 모두 격리 검증본과 일치한다. 신규 게임 에셋/meta는 만들지 않았다.

## 검증 환경과 실제 결과

Unity **6000.4.7f1**, 격리 프로젝트 `D:/StealTheMove/evidence/CODE-033/Huntbound`에서 실행했다. 원본 Assets/Packages/ProjectSettings와 기존 패키지 캐시를 복사했고 공유 Editor를 열지 않았다. 공통 실행은 `Unity.exe -batchmode -force-d3d11 -projectPath <이 격리본> -executeMethod <아래 메서드> -logFile <CODE-033 전용 로그>`다. `DELIVERY_PLAY_EVIDENCE`를 각 CODE-033 하위 증거 폴더로 명시했다. [프로세스 종료 기록](../../evidence/CODE-033/verification-exits.txt).

| 검사 | 결과와 근거 |
|---|---|
| 수정 전 창고/봉인기 | 창고162·봉인기46 PASS, 종료0. `before-warehouse.log`·`before-sealer.log`와 캡처로 두 문제 재현. 기존 기능 검사가 통과해도 안내 문제가 남아 있었음을 구분한다. |
| 수정 후 창고 | `Code033PlayVerify.Run` **224 PASS**, 종료0. [로그](../../evidence/CODE-033/after-warehouse.log). 기존162검사를 바탕으로 입구·하부 전투/제압·상부 전투/제압·보스·완료·패배·재출정의 안내, 중복 줄 숨김, 표시 중인 문의 색·기호·잠금 스타일/개방 갱신을 추가 확인. 실제 문 이동·제압·보급·왕복·실패 후 새 출정도 실행. |
| 수정 후 봉인기 | `DeliverySealingPlayVerify.Run` **48 PASS**, 종료0. [로그](../../evidence/CODE-033/after-sealer.log). 기존46검사에 남은 탄체가 있는/소비된 상태의 안내2검사를 추가. 실탄·빨강 특수 거절·회피·한 번 피해·상부/검수실 제압과 이동 회귀 포함. |
| 보스 회귀 | `DeliveryBossPlayVerify.Run` **62 PASS**, 종료0. [로그](../../evidence/CODE-033/after-boss.log). 기존 감독기 준비 자세와 빨강 충격파·보라 돌진/흡수·두 공략 제압/완료 유지. |

창고·봉인기 전용 추가 검사는 **격리본 Editor 코드에만** 두었다. 카드 밖 원본 Editor 파일은 편집하지 않았다. [prepare_checks.py](../../evidence/CODE-033/prepare_checks.py)는 기존 검사에서 전용 harness를 만드는 재현 스크립트다. 테스트에서 방까지 이동하고 실제 공격으로 제압하는 경로와 버튼 Clickable 콜백/합성 입력을 사용했으며 OS 손 조작 완주가 아니다.

**표시만 검증하는 별도 fixture**에서는 봉인기 HP를 일시0으로 두었다가 복원하고, 활성 탄체 Completed 상태를 reflection으로 일시 전환 후 복원했다. 이 세 가지 표시 조건은 실제 처치/피격 플레이로 주장하지 않는다. 실제 상부 전체 제압·문 개방·이동은 별도 기존 경로 검사에서 확인했다.

## 수정 전후 화면 확인

- [수정 후 입구16:9](../../evidence/CODE-033/after-warehouse/warehouse-entry-16x9.png): 봉인기 안내가 사라지고 이동 안내 한 줄을 표시한다.
- [하부 전투](../../evidence/CODE-033/after-warehouse/lower-active.png): 순찰기의 보라 흡수/빨강 회피 안내와 황금색 `[X] 잠김`을 표시한다. 제압 후 이동 안내/문 개방은 검사로 확인했다.
- [상부 실탄과 잠긴 문16:9](../../evidence/CODE-033/after-sealer/upper-projectile-launched.png): 빨간 사선·보라 실선과 황금색 잠금 문/테두리/`[X]`를 같은 화면에서 구분해 직접 확인했다.
- [보스 충격파20:9](../../evidence/CODE-033/after-boss/red-pulse-warning-20x9.png): 기존 감독기 안내·빨간 원형 사선과 황금색 잠긴 문이 함께 표시되는 것을 직접 확인했다.

## 실행 중 문제와 한계

- 첫 제한 환경 실행은 라이선싱 IPC 연결에 실패해 Play 전에 멈췄다. [로그](../../evidence/CODE-033/before-licensing-blocked.log)를 보존하고 명령줄로 확인한 **CODE-033 격리 Unity PID만** 종료했다. 이후 승인된 실행 환경에서 격리 검사를 완료했다. 공유 Editor·다른 프로젝트 프로세스는 건드리지 않았다.
- 추가 fixture 초안은 Editor 어셈블리에서 internal setter를 직접 써 컴파일 실패했다. [실패 로그](../../evidence/CODE-033/fixture-before-property-fix.log)를 보존하고 fixture만 reflection 접근으로 고쳤다. 제품 코드의 컴파일 오류로 분류하지 않는다. 이후 최종 검사 모두 종료0이다.
- 기존 Unity Search 인덱싱 예외·라이선싱 시작 진단이 로그에 있어 콘솔 무오류라고 보고하지 않는다. 별도 규칙 전체 회귀와 첫 배달 Play는 이번에 반복하지 않았다. 수정 범위는 창고 표시/설정이며, 이번에 실제 실행한 결과는 위 표로 한정한다.
- Android·물리 멀티터치·색각/회색조 사용자 인지·190ms 타이밍 체감·모든 위치의 문 라벨/미니맵 비중첩·영구 저장/보상·APK는 미검증이다. 기존 라벨 투영/회피 규칙을 재설계하지 않았다.
- 통합에는 CODE-033 상태 판정과 네 파일 인수를 요청한다. 다음 우선순위는 INT-044 수동 경로 재검수에서 황금색 통로 잠금과 실제 공격 신호를 쉽게 구별하는지 확인하는 것이다. 사용자 외형/조작감 승인 칸은 **미확인**이며 AI가 대신 채우지 않았다.
