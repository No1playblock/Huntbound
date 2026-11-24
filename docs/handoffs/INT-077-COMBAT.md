# INT-077 전투 상태·적 확장 인계

## 결과와 소유 범위

- 작성: 전투시스템, 2026-11-22. 문서 검토·통합 대기. 아트/런타임 완료를 뜻하지 않는다.
- 기준: `docs/tasks/INT-077.md`, GAME, TASKS, 기획/RPG 전투 역할, AI_VERIFICATION_GUIDE. 작업 디렉터리 `D:/StealTheMove`, develop, HEAD `587bd3eccf48a95ee826664cc9880160c06860ba`. 다른 작업자의 미커밋 변경이 있는 상태에서 읽었다.
- 이 작업의 변경 파일은 본 문서 하나다. 게임 코드·데이터·자산·공유 Unity·APK는 조작하지 않았다.
- **아트 우선 착수 기준: 순찰기 한 외형에 보라 돌진과 빨간 돌진을 연결한다. 둘 모두 예고 800ms → 돌진 350ms → Rest 1100ms. 조준은 예고 시작에 고정된다. 추격·가드 파괴 경직·사망 유지 시간은 현재 없다.** 아래 수치는 시뮬레이션 시간이며 실제 화면 시간은 피격 감속에 따라 길어진다.

## 1. 현행 적과 제품 연결

제품에서 활성화하는 외형은 3종, 역할은 4종이다. 새 적 3종은 아직 제작 후보이며 기존 적 표에 섞지 않는다. MAIN/C의 순찰기와 감독기는 `enemy.Profile == null`인 기본 Config 경로도 사용한다. 아래 역할 ID를 모든 경로의 실제 `Profile.id`라고 간주하지 않는다.

| 역할/식별 | 제품 스프라이트 Resources 키 | 역할·공격 | 흡수/재발송 |
|---|---|---|---|
| 회수 순찰기 / `patrol` | `Delivery/Art/recovery-patrol-idle` | `patrol-marked` → `patrol-ordinary` 반복. 둘 다 dash | 보라 marked만 `patrol-dash`; 빨간 ordinary 불가 |
| 빨간 원거리 봉인기 / 배치 `red`, 프로필 `sealer` | `Delivery/Art/sealing-machine-idle` | `sealer-shot`, 고정 발사 | 빨간 탄, 불가 |
| 보라 원거리 봉인기 / 배치 `purple`, 프로필 `purple-sealer` | 위와 같은 외형 | `sealer-purple-shot`, 고정 발사 | `seal-return` 보관·재발송 |
| 창고 감독기 / `supervisor` | `Delivery/Art/warehouse-supervisor-idle` | `supervisor-pulse` → `supervisor-dash` 반복 | 빨간 원형 pulse 불가; 보라 dash만 `patrol-dash` |

실제 PNG는 `D:/StealTheMove/Huntbound/Assets/Resources/Delivery/Art/` 아래 해당 키의 파일이다. 감독기는 `warehouse-supervisor-dash-windup`, `warehouse-supervisor-pulse-windup` 두 준비 포즈도 사용한다. 빨간 봉인탄과 빨간 충격파는 서로 다른 공격이다. 색만 바꾸어 같은 모션·판정을 공용하지 않는다.

근거: `FirstRoom.json:18–56,249,289`, `WarehouseSealer.json:3–15`, `PurpleSealer.json:3–45`, `WarehouseSupervisor.json:2–60` (이 절의 JSON은 모두 `Huntbound/Assets/Resources/Delivery/`). 로더: `ChapterStageSession.cs:49–80`, `RecoveryProductContent.cs:46–68`, `DeliverySealProductCatalog.cs:36–50` (Scripts/Delivery 하위 파일명).

### 현재 방별 출현과 오버라이드

표의 시간은 입장 후 **예고 시작까지**이며 예고 길이와 별개다. P=순찰기, U=보라 봉인기, R=빨간 봉인기, S=감독기.

| 제품 경로 | 실제 방별 출현 / 최초 지연(초) | HP/가드 |
|---|---|---|
| 1-1 튜토리얼 | T01 P(1.6); T02 P(1.6)+P(2.6); T03 S(1.8) | P 48/12; S 96/24 |
| 1-2 / Stage12 | R1 U(2.5); R2 R(2.5); R3 P(1.6)+U(3.2) | P 48/12; U/R 36/0 |
| 1-3 / Stage13 | R1 P(1.6)+P(2.9); R2 P(1.6)+U(3.2); R3 P(1.8)+R(3.4) | 동일 |
| 1-4 / Stage14 | R1 U(2.2); R2 P(1.6)+R(3.2); R3 U(1.8)+R(3.2) | 동일 |
| 1-5 / Stage15 | R1 P(1.6)+U(3.2); R2 P(1.6)+P(2.8)+R(4.2); R3 P(1.6)+P(2.8)+U(4.2) | 동일 |
| 1-6 / Stage16 | R1 안전; R2 P(1.6)+U(3.3); R3 S(2.4) | S 120/48; 나머지 동일 |
| B `REM_B_E_START` | P | 아래 B 공통 |
| B `REM_B_E_RISK` | P+P+R | 아래 B 공통 |
| B `REM_B_E_MIX` | P+U | 아래 B 공통 |
| B `REM_B_E_PATROLS` | P+P | 아래 B 공통 |
| B `REM_B_E_SEALERS` | U+R | 아래 B 공통 |
| B `REM_B_E_BOSS` | S | S 120/48 |
| C 1라운드 / 2라운드 | P / S, 각각 최초 지연2.5초. 라운드 준비3초는 별도 | P 72/24; S 96/24 |

B 일반 적은 봉인기까지 48/12, 최초 지연은 배열 순서대로 1.6/2.8/4.0초다. B START→START, RISK_EARLY→RISK, FIGHT_AFTER_REST·APPROACH_M→MIX, APPROACH_P→PATROLS, APPROACH_S→SEALERS, BOSS→BOSS. REST_EARLY/LATE는 보급이며 적이 없다. 기본 `FirstRoom` 72/24를 위 방의 실제 HP/가드로 오인하지 않는다.

근거: `BakeryTutorialRegion.json:19–64`; `ChapterStages/Stage12~16.json` 각 `enemies`; `RecoveryExpedition/Product/Content.json`의 encounters/nodes 및 `RecoveryProductContent.cs:68`; `SealProduct/Catalog.json:7–15` (모두 Resources/Delivery 하위). 제품 로드 경로는 위 로더를 기준으로 하며 Editor Preview용 JSON과 구분한다.

## 2. 실제 공격 타임라인과 아트 발동점

t=0은 `BeginEnemyAttack`의 Warning 진입. 전 공격 방향은 이때 플레이어 위치로 계산해 저장한다. 발동 직전 재조준하지 않는다(`DeliveryRun.cs:202–224`). **각 클립의 충돌 프레임은 아트 미납품 상태여서 아직 확정할 수 없다.** 시간 계약부터 맞추고, 코딩 담당이 manifest의 1-based 발동 프레임 시작 누적 시간이 아래 active 시작과 일치하는지 확인한다. 프레임 재생이 피해·탄 생성 시점을 새로 결정하면 안 된다.

| 공격 | Warning | 실제 발동/Charge | 이후 Rest | 예고 시작 기준 발동·다음 예고 |
|---|---:|---|---:|---|
| patrol-marked / ordinary | 800ms | 350ms 동안 XZ 직선 이동·접촉 판정 | 1100ms | 800ms / 2250ms |
| sealer-shot / sealer-purple-shot | 900ms | 900ms에 탄 1발 생성; Charge 50ms | 1500ms | 900ms / 2450ms |
| supervisor-pulse | 900ms | 900ms에 원형 피해 1회; Charge 50ms | 기본1100ms | 900ms / 2050ms |
| supervisor-dash | 1100ms | 500ms XZ 직선 이동·접촉 판정 | 기본1100ms | 1100ms / 2700ms |

C는 Config의 Rest가 2500ms이므로 순찰기 다음 예고3650ms, pulse3450ms, 감독기dash4100ms다. 정상 종료 기준이며 흡수·사망·방 전환 시 달라진다. 순찰기 초기 T01은 입장1600ms에 예고,2400ms에 첫 돌진,2750ms에 Rest,3850ms에 다음 빨간 예고가 시작하는 계산이다. 실제 Play 측정 결과는 아니다.

- 순찰기: 거리3.5, width0.4, 피해18. 이동 끝점은 arena에 Clamp되어 벽 근처에서 실제 이동 거리가 짧다. 원본과 발동 모션을 시간에 맞춰 이동시키고 아트에 별도 전진 루트 모션을 넣지 않는다.
- 봉인탄: speed4, lifetime2초, 피해18. 발사 후 포탑이 Rest에 들어가도 탄은 남을 수 있다. 탄이 날아가는2초를 본체 발동 모션으로 늘리지 않는다.
- 감독기: dash 거리5/width0.4/피해18; pulse 반경2/피해18. pulse는 시작 시점 원형 판정이고50ms 동안 매프레임 피해가 아니다.
- 순찰기/감독기 재발송 `patrol-dash`: 280ms/거리3/width0.6/HP피해24·가드피해24. 봉인탄 재발송 `seal-return`: speed8/lifetime750ms/거리6/동작280ms/HP24·가드24. 원 공격의 warning은 재발송에 복사하지 않는다.
- aimLock=예고 **시작 시점**, 즉 active보다 순찰기800ms·봉인기900ms·감독기dash1100ms 앞이다. 봉인탄의 실제 `aimLockSeconds=0`은 예고 시작0초 고정 계약이며, Config 검증도0만 허용한다(`DeliveryConfig.cs:124`). 발사 직전 추적으로 바꾸거나 새 `aimLockMs` 조정 필드가 있는 것으로 해석하지 않는다.

근거: `DeliveryRun.cs:589–591,638–687`의 이동/phase/펄스/탄 생성, 공격 JSON. 흡수 없는 기본 반복만 위 주기로 계산했다.

## 3. 상태 → 대표 포즈 → 지원 범위

실제 AI enum은 `Rest / Warning / Charge` 세 가지다(`DeliveryRun.cs:7`). 아래 표시 상태명은 **제안하는 프레젠테이션 계약**이며 AI enum을 추가하라는 지시가 아니다. 시뮬레이션 시간으로 phase를 재생하고 실제 히트 플래시의 별도 실시간 시계와 혼동하지 않는다.

| 표시 키(제안) | 실제 근거 / 종료 | 순찰기 | 봉인기(두 색) | 감독기 |
|---|---|---|---|---|
| spawn | 현재 전용phase 없음, 입장 즉시 idle | 바퀴 접지·장치 닫힘 | 고정 지지대 접지 | 프레스 내려놓은 기준 자세 |
| idle | Rest의 남은 시간. 초기 지연도 Rest | 짧은 엔진 떨림 | 투입구 닫고 조준등 | 피스톤 미세 진동 |
| move/aim | 자율 추격·배회 없음 | Charge/dash만 이동 | 고정식, 본체 이동 없음 | Charge/dash만 이동 |
| turn | 전용phase 없음, 방향 표시만 | 기계 전면/바퀴 방향 | 저장된 발사 방향 투입구 | 프레스 전면 유지 |
| warn-dash | Warning | 몸을 낮추고 구동축 압축; 보라/빨강은 동일 준비+별도 신호 | 해당 없음 | 기존 dash-windup을 기준으로 피스톤 압축 |
| warn-projectile | Warning | 해당 없음 | 압력 축적→투입구 열림. 보라/빨강 탄은 별도 FX | 해당 없음 |
| warn-pulse | Warning | 해당 없음 | 해당 없음 | 기존 pulse-windup 기준 프레스 들어 올림 |
| active | Charge 진입을 정확히 맞춤 | 몸을 크게 전방 기울여 돌진350ms | 첫 발사 컷에서 탄 생성;50ms 발사 반동 | dash500ms / pulse 첫 컷에 지면 충격·50ms |
| recovery | Charge 종료 후 Rest 앞부분에 표시; 새 무적/경직 없음 | 제동·상체 되세우기 | 압력 빼기·투입구 닫기 | dash 제동 / pulse 프레스 회수 |
| hurt | EnemyDamaged 이벤트; 현재 흰 플래시55ms·감속65ms/0.18 | 작은 외장 흔들림 | 파이프 흔들림 | 장갑/프레스 흔들림 |
| guard-break | 가드>0→0 이벤트로만 표시; 현재 AI 중단·가드 회복 없음 | 장갑 벌어짐 | MAIN은guard0; B에서만 해당 가능 | 장갑 열림·몸 기울임 |
| absorbed/cancel | 흡수 성공 해당 공격 취소. 본체 생존 | 급제동, Rest 복귀 | 탄만 소멸; 본체phase 강제변경 금지 | 보라dash만 급제동 |
| source-echo | 실제 재발송 launch 이벤트, 원 공격자 실루엣 | 저장된 순찰기 실루엣 | 저장된 봉인기 실루엣 | 원본 ID는 저장되지만 현재 매핑 없음. 추가 연결 필요 |
| death/stop | HP0. 현재 body/shadow 즉시 숨김 | 엔진 정지·접지 유지 후보 | 압력 꺼짐·투입구 낙하 후보 | 프레스 내려앉음 후보 |

### 표시 시간을 혼동하지 않는 규칙

- 현행 hurt55ms 플래시와65ms 로컬 감속은 `Delivery/HitFeedback.json`이다. 새로운 피격 원샷을 넣어도 공격phase·다음 발동을 지연시키지 않는다. Warning 도중 명중하면 공격 예고 가독성을 유지하는 오버레이를 권장한다.
- **가드 파괴에 정해진 stun/recovery 시간은 없다.** `Damage`는 가드가 있으면 가드만 감소시키고 초과분을HP로 넘기지 않는다. 가드0 뒤 다음 명중부터HP를 줄이며 AI는 계속 진행한다(`DeliveryRun.cs:754–766`). UI의 가드0 tint가 현재 표시다.
- **현재 사망 유지0ms**(즉시 비활성)다. death 원샷240ms, break 강조120ms, 회복 모션300ms를 초기 **표시 전용 후보**로 제안한다. 남은 Rest보다 길면 잘라 다음 Warning으로 전환한다. 사망잔상은 게임플레이 적과 분리해야 하며 출구·승패·정산을 지연시키지 않는다. 아직 제품에 적용된 수치가 아니다.
- 본체 우선순위 제안: 사망 > 실제 active/warning > 흡수중단 > Rest 회복 > idle. 피격/브레이크는 현재phase를 잠식하지 않는 보조 레이어. 연속피격은 마지막 이벤트 갱신하되 클립 예약을 누적하지 않는다.
- 보라dash 흡수 성공은 Attack.Cancelled, ChargeHit, Rest 복귀, `NextEvent=Time+Config.enemyRest`다. 봉인탄 흡수는 해당 projectile을 취소하며 포탑phase를 되감지 않는다. 실패한 빨간 흡수에 취소 모션을 재생하지 않는다(`DeliveryRun.cs:369–383`).
- source-echo는 원본 실루엣 참조를 보존한다. 흡수 때 본체가 렘에게 빨려 들어가 사라지거나 재발송 때 새로운 적이 스폰되는 연출로 바꾸지 않는다. 공격 인스턴스/owner/generation을 연결하고 방 이동·재출정 때 남은 표시를 정리한다.
- 정적 조사에서 확인한 기존 연결 누락: `MailPresentation.json:210–265`의 echoes는 순찰기와 봉인기 두 sourceSilhouetteId만 등록한다. 감독기 자체 돌진을 흡수해 재발송하면 `warehouse-supervisor-idle`에 맞는 echo 매핑이 없다. **감독기 echo는 현행 지원 완료가 아니다.** 아트에 감독기 별도 실루엣을 요청하고 코딩 소유 데이터에서 매핑하는 보완을 제안한다. 현재 두 echo의 표시 길이는125ms다. 순찰기 공격을 보관한 채 감독기 방에 와서 재발송하면 순찰기 echo가 맞다. 실제 제품 재현은 미실행이다.
- 피격 감속은 적 개별 경직이 아니라 전투 시뮬레이션에 적용된다. 가드 감소에도 flash·감속이 있으며 HP 피해일 때만 피해 숫자·소리가 난다. HP0 본체가 숨겨진 뒤에도 독립 피격 플래시가 최대55ms 남을 수 있으므로 death 원샷과 중복을 검수한다.
- 현행 View는 `RenderEnemies`에서 HP0 body/shadow 숨김, WarningPose는 실제 Warning에만 사용, guard0 tint를 적용한다(`DeliveryView.cs:741–812`). turn은 projectile 활성 중 저장된 AttackDirection.x, 그 외 상대 위치로 flipX를 고른다. 모션에서 비대칭 장치가 반전될 수 있으므로 두 방향 실물 확인이 필요하다.

## 4. 아트·코드가 맞출 납품 계약

순찰기부터 위 상태를 준비하고 다음에 봉인기·감독기로 진행한다. 제품 순찰기640×640,PPU100,발피벗(320,566),scale0.3 기준을 아트 담당이 확인해 사용 중이다. 다른 적까지 같은 픽셀 규격이라고 추정하지 않고 기존 메타를 각각 대조한다. 모든 적의 접지·위험 판정은XZ, 스프라이트 면은60도 제품 카메라와 평행이다.

manifest에는 roleId/attackId/displayState, loop/one-shot, 프레임별durationMs, 1-based프레임 번호, groundPivot, aimPoint, projectileMuzzle/FXanchor, 기준PNG·미리보기 절대경로를 기록한다. 연결 표에는 Warning 시작 / active 시작 / recovery 시작의 누적ms와 실제 Run 이벤트를 함께 적는다. 본체 모션과 보라·빨강 탄/바닥예고/배기/충격파를 분리한다.

순찰기 첫 세트의 통과 조건: 보라와 빨강을 같은800/350/1100 시간으로 재생하면서 공격 신호가 구분됨; 돌진 첫 컷은800ms; 흡수는 그 순간 급제동으로 분기; 빨강은 흡수 불가. 프레임 수/개별 hold는 아트 manifest를 받은 뒤 합계로 확정한다. 임의로 '5번이 타격' 같은 미납품 프레임 번호를 지정하지 않는다.

## 5. 신규 적 3종 — 아직 미등록인 제작 초안

아래 ID·수치·HP/가드·방 배치는 AI 제안이다. 사용자/통합 채택 및 코딩·아트 격리 검증 전 제품 사실로 쓰지 않는다. 초안 ID는 현재 제품 ID를 교체하지 않는다. 모든 시간은 예고 시작0 기준이고 거리/반경은 XZ 월드 단위다.

| 후보 ID/역할 | 타임라인 초안 | 대표 포즈·반격 기회 | 구현 의존성/흡수 |
|---|---|---|---|
| `int077-load-clamp` 하역 집게기 / 근접 점유 | warning1000ms → t1000 pulse1회/active50ms → recovery1500ms. 다음예고2550ms. HP60/guard12, radius1.25, damage18 | 집게 벌림→피스톤 들기→지면 찍기→집게 빼내기. 후딜 앞400ms에 회수 자세, 나머지idle | 기존pulse 재사용 후보. **원형 전체 반경** 예고; 정면부채꼴로 오인시키지 않는다. 빨강/흡수불가. pulse별recovery1500을 지정하려면 현재 Config 공통Rest와의 충돌을 코딩에서 해결해야 함 |
| `int077-pressure-mailer` 압송 우편기 / 고정 중거리 | warning1100ms → t1100 탄1발/active50ms → recovery1700ms. 다음예고2850ms. HP48/guard0, speed3.5/lifetime2, damage18 | 파이프 압력 축적→투입구 열기→발사→배기.900~1100ms에 포구 읽힘 유지 | 기존projectile 재사용 후보. 보라/흡수가능→`seal-return` 기존재발송. 별도 방사·유도·다중탄 없음 |
| `int077-sorting-rotor` 분류 회전기 / 측면 진입 후 범위 압박 | 측면이동예고700ms→이동400ms(거리2)→정지200ms→회전예고900ms→pulse50ms→배기회복1600ms. 전체3850ms. HP72/guard12, pulse radius1.5/damage18 | 셔터 닫힘→옆 레일 이동→정지→회전→정지·뜨거운 배기 | **현행은 대상을 향한dash뿐**. 전용횡이동/순차행동 데이터가 필요하므로 신규코드 의존. 빨강/흡수불가. 미지원이면 본편투입 보류; 추격 AI가 이미 있는 것처럼 표시하지 않음 |

집게기와 감독기의 차이는 작은 원형 점유·긴 회수, 우편기와 기존 봉인기의 차이는 긴 압력 예고·느린 단발이다. 이 차이가 실제 플레이에서 약하면 새 적을 수만 늘리지 말고 실루엣/포즈/수치 조정을 먼저 한다. 분류 회전기의 이동 구간에도 접촉 피해를 주려면 별도 예고와 판정 합의가 필요하다. 위 초안은 이동 자체 무피해, pulse만피해다.

### 격리·혼합 배치 초안과 저장 영향

1. 제품 밖 격리 fixture에서 세 적을 각각1기씩 시험한다. 시작거리3 이상, 벽/출구로 몰리지 않는 공간을 준다. pulse반경과 우편탄 line을 실제 발피벗에서 확인한다.
2. 다음은 집게기1+기존 보라봉인기1. 집게기는 플레이어 정면중거리, 봉인기는 그 뒤쪽 측면에 놓아 회수중집게기를 재발송 표적으로 삼는다. 첫 예고는1.6초/3.3초, 세 번째적은 넣지 않는다. 이 배치는 위치/지연 초기 가설이며 실제 arena와정적소품을 대조한 뒤 좌표를 확정한다.
3. 본편 첫 후보는 **1-3 이후 하역 구역의 기존 혼합 방**. 1-1과1-2의 첫 보라/빨강 단독학습,1-6감독기를 보존한다. Stage13 R2는 P+U인 현행을 기준으로 집게기+U 교체안을 별도revision에서 비교한다. 아직방데이터변경지시가 아니다.
4. 우편기는 기존 원거리 혼합 방에서 **기존봉인기1기 교체**부터 비교한다. 원거리2기+근접을 즉시증원하지 않는다. 분류회전기는 B 후반 APPROACH 분기 후보이며 횡이동검증 전 배치하지 않는다. B보급노드를 전투로 바꾸지 않는다. C는 두라운드의현행조합유지.
5. 혼합방에서 회피1번으로 최소한한방향의안전지대가남는지, 보라흡수를노릴때빨간원형이퇴로를봉쇄하지않는지 확인한다. 최초예고간격이 반복주기의중첩까지보장하지않으므로 최소30초또는전투종료까지반복을본다. 공정성을위해필요한동시공격제한은 아직현행시스템이아니며 코딩합의없이존재한다고가정하지않는다.

MAIN Stage정의·B Content변경은 encounter ID/적순서/실행정의hash·진행저장·정산호환 검토대상이다. 새로시작한출정과기존미완료출정을나눠 비교하고, revision/hash가바뀐구실행기록을어떻게거절/복구할지코딩/통합이정한다. 적추가에보상을암묵추가하지않는다. C무변경도공유공격수치변경시실행계약회귀를확인한다.

## 6. 검증 체크리스트와 현재 결과

이번 회차는 소스·JSON 정적 대조다. 실제이미지재생·컴파일·Play·모바일빌드는 실행하지 않았다. 이하 모두 코딩/통합의 **실행 대기**이며 체크 수를 통과 수로 보고하지 않는다.

| 검수 | 동일 조건과 기대 결과 | 남길 근거 |
|---|---|---|
| 순찰기 보라→빨강 | T01 초기값, 무입력시 warning800/active350/rest1100; 보라는흡수·빨강은회피. 실제예고색과attackID일치 | 시뮬레이션시각/phase/attackID, 양쪽방향영상 |
| 방향고정 | 예고시작후반대편으로이동. active전재조준없음, XZ실제경로와예고일치 | Warning시AttackDirection/ChargeTo와발동값 |
| 흡수성공·실패 | 보라dash성공시급제동·살아있는본체·1통보관; 빨강실패시공격지속. 봉인탄은탄만취소 | Cancelled/owner/보관상태·본체phase |
| 재발송 | 버튼해제후재입력으로한번만발송, 같은종류·원실루엣; dash/탄각각시험 | LastLaunch/instance/StoredAttack·영상 |
| 피격·가드0 | 가드有→0→다음HP타격; 예고중명중으로발동시간밀리지않음. HP/guard전후와55msflash분리 | EnemyDamaged/NextEvent·클립상태 |
| 사망·정리 | 마지막적HP0에즉시Won·출구열림. 죽은적/방이동/패배후돌아온적의모션·탄·echo남지않음 | 전후영상과generation/상태 |
| 봉인기2색 | 같은외형의보라/빨강구분, t900탄1발, 본체회복중에도탄유지; 보라만흡수 | 탄spawn시각/수/색/피해 |
| 감독기2패턴 | pulse t900원형1회→Rest→dash t1100; 준비포즈·범위·충격시점일치 | attackID/피해발생시각/영상 |
| MAIN/B/C변형 | 표의HP/guard/초기지연, C Rest2500·준비3000보존 | 각진입로/리소스revision·로그 |
| 신규3종단독 | 각초안타임라인·접지·각방향·겹프레임·회복중피격·사망·흡수가능분기 | 아트manifest와Run이벤트동시기록 |
| 혼합방 | 30초반복중동시예고·안전지대, 제압·다음방·패배재출정·메뉴정산회귀 | seed/적배열/위치/장비/영상 |
| 저장호환 | 구출정이어하기/새출정/완료중복확정, MAIN/B/C개별보상보존 | 실행hash·저장전후·정산결과 |

## AI 작업과 판단 / 남은 인계

사용자가 요구한 적 모션 전상태 제작과 신규 적 추가를 작업 카드 범위로 정리했다. AI(Codex, 모델명미확인)가 현행데이터·로더·Run/View를 읽고 조사하위작업과 교차대조해 본문을 작성했다. 사용자판단으로 확인된 내용은 작업카드의요청뿐이며 신규수치채택·플레이만족도를 추정하지 않았다. 실행증거파일을 새로 만들었다고 주장하지 않는다.

다음 우선순위는 순찰기 manifest의 active 컷과800ms 경계 대조, 흡수취소 복귀, 그다음 봉인탄2색이다. 아트manifest가 도착하면 경로·프레임번호·합계를 추가 대조해야 한다. 

### 작성 중 도착한 코딩 초안과 대조

최종 읽기에서 `INT-077-CODE.md`와 새 `DeliveryEnemyMotion.cs`, `DeliveryViewEnemyMotion.cs`, `Resources/Delivery/EnemyMotion/Catalog.json`이 생긴 것을 확인했다. 다른 담당의 작업 중 변경이며 이 대화가 작성하거나 실행 검증한 파일이 아니다. 카탈로그는 세 프로필 모두 `placeholder:true / clips:[]`이므로 상태 재생 틀이 있어도 새 모션이 납품된 것은 아니다.

- 실제 코드 초안의 키는 `spawn,idle,move,turn,warning,active,recovery,hurt,guard-break,absorbed,death`다. 본문의 `warn-dash/warn-projectile/warn-pulse`는 모두 `state=warning`에 `attackId`를 붙여 매핑한다. `move/aim`의 고정포탑 조준은 새 aim 키를 만들지 않고 warning/idle로 표시한다. source-echo는 이 카탈로그 밖 기존 MailPresentation 경로다.
- 초안 표시 설정은 spawn200/hurt160/guardBreak250/absorbed300/turn120/movementHold120ms다. 이는 현행 AI 경직 시간이 아니며 위55ms 피격플래시와도 별개다. 본문의 break120ms 제안과는 차이가 있으므로 아트는 **코드 초안250ms를 표시 길이의 잠정 기준**으로 하고 최종 클립을 대조한다. death240ms 후보는 clip.duration으로 합의해야 한다.
- `Sample`은 warning/active/recovery를 실제 PhaseStarted~NextEvent에 정규화해 클립을 재생한다. 따라서 recovery300ms 파일이라도 Rest1100ms 전체에 늘어날 수 있다. 제동을300ms에 끝내고 나머지를 idle로 유지하려면 시작/홀드 배분을 아트·코딩이 명시해야 한다. C의 Rest2500ms도 함께 대조한다.
- 초안 우선순위는 death > warning/active > hurt/guard-break > absorbed > recovery > spawn/turn/move/idle다. 본문 제안과 흡수/피격 순서가 다르다. 흡수 직전 피격이 겹칠 때 급제동을 읽을 수 있는지 검수하고 최종 우선순위를 정한다. AI 판정은 그대로 유지한다.
- 개별 프레임 최종 합의와 Play 검증은 여전히 미완료다. 작성 중 파일은 계속 바뀔 수 있으므로 다음 담당은 최신 CODE 인계와 실제 카탈로그를 다시 읽는다.

통합에는 본 문서의 정적검토 인수를 요청한다. TASKS/GAME 공통상태 갱신과 `docs/reports/INT-077.html`의 제품화면·최종판정은 통합소유다. 새적 본편연결, 모션자산생성, Play검증, Android검증은 이 문서만으로 완료처리할 수 없다.

## 후속 회차 — 봉인기 발사·탄 흡수의 본체 분리 (2026-11-22 11:29 KST)

카드·CODE 인계·motion-contract.json·아트 실제 파일을 다시 읽었다. 이 회차는 **봉인탄을 흡수해도 발사기의 몸은 급제동하지 않는 설계 단위**를 보완한다. ART 인계 MD는 아직 없지만 `AssetSources/Art/INT-077/sealer/ready.json`과 state-table.csv는 도착했다. 순찰기 ready.json은 이 확인 시점에 없었다. 따라서 아래는 봉인기 소스 패키지의 정적 확인이며 아트 전체 완료나 제품 임포트 완료가 아니다.

### 도착한 프레임과 코드 키 매핑

각 번호는 개별 클립 1-based다. 두 공격 ID `sealer-shot / sealer-purple-shot`에 같은 본체 클립을 연결하고 탄·예고 색상은 기존 공격 데이터로 구분한다.

| 코드 state | 소스 프레임 수 / starts_ms | 길이 | Warning 시작 기준 연결 |
|---|---|---:|---|
| idle | 1 / 0 | 900ms 루프 | 최초 Rest의 대기 |
| warning | 4 / 0,150,350,650 | 900ms | t0~900. 마지막 컷을 발사 전에 유지 |
| active | 2 / 0,25 | 50ms | t900에 1번 컷과 탄 생성. 2번 컷 t925. 별도 추가탄 없음 |
| recovery | 4 / 0,140,280,400 | 1500ms | t950,1090,1230,1350에 각 컷. 마지막 자세는 t2450까지 유지 |

이 패키지의 recovery는 이미1500ms이며 앞400ms에 회수 동작, 뒤1100ms에 마지막 컷 홀드다. 앞 절의 일반적인 '300ms 파일이 전체 Rest에 늘어날 수 있음' 문제를 이 패키지에 그대로 적용하지 않는다. 현재 봉인기 실제 Rest1500과 동일해서 비례 재생 배율1이다. 프레임별 duration 합계가 각 클립 길이와 같고, ready.json에 적힌 총11개 PNG 경로가 모두 존재함을 PowerShell JSON 파싱·Test-Path로 확인했다. 그림의 포즈 품질·루프·포구 정렬을 눈으로 검수한 것은 아니다.

### 탄 흡수 후 본체 표시 계약과 회귀 조건

`DeliveryRun.cs:364–382`는 탄 흡수에서도 공유 `target.Attack.Cancelled=true`로 만들지만, projectile 분기에서는 탄만 취소하고 본체 PhaseStarted/NextEvent를 바꾸지 않는다. 반면 작성 중인 `DeliveryEnemyMotion.cs:122`의 absorbed 선택 조건은 Rest+Attack.Cancelled만 검사한다. 따라서 **탄 발사 뒤 초기 Rest300ms 안에 흡수하면 발사기의 표시가 absorbed로 오분류될 가능성**이 정적 검토에서 보인다. 현재 absorbed 클립은 미납품이어서 실제 화면 오류를 확인한 결과는 아니다.

코딩 보완 요청: `absorbed` 본체 반응은 실제 dash 소유자의 흡수중단에만 연결한다. projectile 취소에는 본체 recovery/idle을 유지하고 탄·흡수 FX만 처리한다. `Cancelled` 하나로 모든 취소 사유를 흡수로 해석하지 않는다. 이 문서는 코드나 타 역할 파일을 수정하지 않았다.

검증 fixture 제안:

1. 같은 보라 봉인기 공격을 두 번 비교한다. 무흡수 기준과, 발사 후 Rest 초기 구간에 탄이 실제 접촉하는 배치를 각각 준비한다. 공격 시작/발사 시각·플레이어 위치·원거리 탄 위치를 기록한다. 플레이어 입력 시각을 고정 추측하지 않고 기존 흡수 허용 접촉190ms 이내인지 함께 확인한다.
2. 성공 순간 탄만 취소되고 한 통이 보관되며, 본체의 PhaseStarted/NextEvent가 기준 실행과 같다. 본체 state는 recovery를 유지하고 absorbed가 되지 않아야 한다. t2450의 다음 예고도 유지한다. 피격 감속이 없는 조건에서 먼저 비교한다.
3. 같은 검사를 탄이 늦게 도착하는 Rest300ms 이후에도 반복한다. 이후 원 공격자가 새 Warning에 들어간 동안 이전 탄을 흡수하는 경우에도 새 예고를 끊지 않는다.
4. 대조군 순찰기 보라 dash 흡수는 실제 Rest 전환과 absorbed 표시가 남아야 한다. 빨간 탄은 흡수 불가이며 어떤 본체 흡수 반응도 없어야 한다.

현재 결과: 데이터 합계·경로 확인 통과, 표시 조건의 정적 불일치 발견. 실제 재현·코드 수정·재검증은 미실행이다. 다음 우선순위는 코딩 담당의 projectile/dash 취소 분리 확인 후, 봉인기 t900 발사 컷과 실제 포구·탄 시작점의 제품 화면 대조다. 새 적 추가 범위는 확대하지 않았다.

## 후속 회차 — 순찰기 원본 프레임과 C 긴 회복 구간 (2026-11-22 11:39 KST)

최신 카드·ART/CODE 인계·원본 ready.json·표시 코드를 다시 읽었다. 이번 설계 단위는 **같은 순찰기 회복3컷을 일반 Rest1100ms와 C Rest2500ms에 매핑하는 것**이다. `AssetSources/Art/INT-077/patrol/ready.json`이 도착했고 `profile.clips`에 실제 계약이 있다. 봉인기 패키지의 최상위 `clips`와 구조가 다르므로 가져오기 작업에서 자동으로 같은 스키마라고 가정하지 않는다.

| 아트/코드 state | 원본 개별 클립 starts(ms), 1-based 순서 | 일반 실행의 프레임 시작 | C 실행의 프레임 시작 |
|---|---|---|---|
| warning / patrol-marked·ordinary | 0,200,400,600 / 총800 | Warning 시작+0,200,400,600 | 동일 |
| active / patrol-marked·ordinary | 0,116,233 / 총350 | Warning 시작+800,916,1033 | 동일 |
| recovery / patrol-marked·ordinary | 0,150,350 / 총1100 | Rest 시작+0,150,350 | Rest 시작+0,340.909,795.455 |
| absorbed / 공용 | 0,100,200 / 총300 | 실제 dash 흡수시점+0,100,200 | 동일. C Rest2500에 늘리지 않음 |

C 회복3번 컷은 Rest 시작 약795.455ms부터2500ms까지 유지한다. 이는 현재 재생기의 `elapsed / 실제 phase 길이 * clip.duration` 비례 규칙으로 계산한 기대값이며 측정값이 아니다. 일반 실행은 마지막 컷350~1100ms, C는795.455~2500ms다. **이 회차 권고는 비례 재생을 유지하고 C의 느린 제동 체감을 격리 화면에서 비교하는 것**이다. AI Rest를 줄이거나 아트의 마지막 컷 뒤에 별도 공격/추격을 추가하지 않는다. C 화면에서 늘어진 제동이 부자연스럽다면, 그때 '앞350ms 실제속도 재생 후 마지막 컷 홀드'를 표시 전용 대안으로 비교한다. 현재 대안이 구현됐다고 보지 않는다.

프레임 경계 검수는 매 경계 직전/직후(허용 오차를 기록한 시뮬레이션 시간)와 다음 Warning 진입을 확인한다. C에서 전체 Warning 시작 기준 recovery 첫 컷1150ms, 마지막 컷1945.455ms, 다음 Warning3650ms가 기대값이다. dash 피해는 active 전구간의 실제 접촉1회이며 특정3번 컷에 새 피해를 예약하지 않는다. 흡수할 때만 정상회복 대신300ms absorbed를 재생하고 본체생존·다음예고시간을 실제 Run과 대조한다.

### 이전 정적 지적의 최신 상태

- 최신 `DeliveryEnemyMotion.cs:120–126`은 projectile의 owner phase 표시를 유지하며 absorbed 조건에 `kind==dash`, generation, 보관된 SourceInstanceId 일치 검사를 추가했다. 앞 회차의 탄 흡수 오분류 조건은 **코드상 보완됨**으로 갱신한다. 이 대화가 수정한 것은 아니며 실제 흡수 Play 회귀는 아직 미확인이다.
- `evidence/INT-077/code/boundary-fallback-final.json`은 코딩 측 격리 규칙검사26개 통과를 기록한다. 문서에 적힌 범위는 기존 이미지를 반복하는 synthetic frame probe이며, 최종 아트나 native Play 완료가 아니다. 이 회차는 그 결과 파일을 읽었고 검사를 직접 재실행하지 않았다. 위 C 프레임 매핑이나 실제 탄 흡수 검사가 이26개에 포함됐다고 추정하지 않는다.
- 제품 카탈로그에 신규 후보3종의 placeholder 항목이 생겼지만 모두 clips가 비어 있다. 신규 적의 실제 행동·방 배치·아트 완료로 승격하지 않는다.

현재 검증은 원본 profile.clips의 시간 파싱과 코드 비례식 대조까지다. 이미지 재생·Unity·APK는 수행하지 않았다. 다음은 코딩의 순찰기 원본 임포트 후 위 일반/C 양쪽 경계값과 보라 흡수 취소를 실제 재생으로 확인하는 일이다. 다른 역할 파일은 수정하지 않았다.

## 아트·코드 공용 확정표 — 신규 적 격리 제작

이 절은 앞의 ID 미정 초안을 **현재 격리 데이터와 일치하는 제작 계약**으로 구체화한다. 근거는 `Huntbound/Assets/Resources/Delivery/EnemyMotion/Expansion.json:4–13`, `DeliveryEnemyExpansion.cs`의 RegisterInto/Spawn, 최신 Run/Config다. 신규3종의 본편 배치·보상·최종 밸런스 승인이나 Play 완료를 뜻하지 않는다. 현재 placeholder 외형을 유지하므로 완성 원화를 연결할 때 기존 임시 스프라이트를 새 적의 확정 외형이라고 쓰지 않는다.

| art-id = profile.id | 확정 격리 attackId / kind | warning → active → recovery(ms) | 흡수·판정 |
|---|---|---|---|
| `int077-load-clamp` | `int077-clamp-pulse` / `pulse` | 1000 → 50 → 1500 | 빨강·흡수불가. active 첫 컷에 반경1.25 원형 피해18 한 번 |
| `int077-pressure-mailer` | `int077-pressure-shot` / `projectile` | 1100 → 50 → 1700 | 보라·흡수가능. active 첫 컷에 탄1발, speed3.5/lifetime2초/width0.18/피해18. 재발송 `seal-return` |
| `int077-sorting-rotor` | `int077-rotor-lateral` / `lateral` | 700 → 400 → 200 | 이동 안내 `movement`. 거리2, 접촉피해0, 흡수불가 |
| 위와 같은 회전기 | `int077-rotor-pulse` / `pulse` | 900 → 50 → 1600 | 빨강·흡수불가. active 첫 컷에 반경1.5 원형 피해18 한 번 |

### 회전기 3850ms 전체 연결: 두 attackId를 분리

| 전체 누적 구간(ms) | state / attackId | 아트 제작·연결 요구 |
|---|---|---|
| 0~700 | warning / int077-rotor-lateral | 셔터 닫힘·측면 구동 준비. 이동 안내를 붉은 피해 예고로 그리지 않음 |
| 700~1100 | active / int077-rotor-lateral | 레일/바퀴의 횡이동. 몸체 전진은 Run이 처리, 그림의 root 이동 중복 금지 |
| 1100~1300 | recovery / int077-rotor-lateral | 200ms 제동·정지 자세. 다음 회전 준비의 첫 컷과 연결 |
| 1300~2200 | warning / int077-rotor-pulse | 붉은 원형 예고와 함께 회전 구동 축적 |
| 2200~2250 | active / int077-rotor-pulse | 첫 컷에 회전 충격. 피해는2200ms에 단1회, 잔상·FX가 추가피해를 호출하지 않음 |
| 2250~3850 | recovery / int077-rotor-pulse | 회전 정지·뜨거운 배기, 마지막 안정 자세 유지 |
| 3850 | 다음 warning / int077-rotor-lateral | 위 사이클 반복. 최초 입장 지연은 이 표 밖 별도값 |

회전기 초안의 '측면이동예고700/이동400/정지200/회전예고900/발동50/배기1600'과 정확히 같은 경계다. 횡이동은 현재 Run의 `IsMovement` 분기에서 대상을 향한 방향의 수직벡터를 계산한다. `lateral`을 자동 좌우교대·추격으로 해석하지 않는다. arena Clamp 때문에 실제 이동이2보다 짧아질 수 있으며 이동 끝 위치가 다음 pulse 중심이다. pulse의 방향·중심은 그 공격 Warning 시작 때 새로 저장한다.

아트 ready/profile에는 새 state명 `spin-pulse`, `lateral`을 만들지 않는다. **`warning/active/recovery` + 위 정확한 attackId** 조합으로 같은 이름의 세 클립을 각각 구분한다. 세 state는 loop=false로 납품하고, 마지막 회복 컷 hold를 duration 안에 포함한다. 발동은 개별 active의1번 컷이며 개별 원화 frame 번호와 누적전체 번호를 혼용하지 않는다. 프레임 수·중간 hold는 아직 도착하지 않아 지정하지 않는다.

### 현재 코드 반영과 남은 연결

- Run의 공격 종료는 양수 `recoverySeconds`가 있으면 이를 우선하고 없으면 Config.enemyRest를 쓰도록 보완돼 있다(`DeliveryRun.cs:654`). 따라서 앞 초안의 '집게 pulse1500을 쓰려면 공통Rest 문제 해결 필요'는 현재 **코드상 반영됨**으로 갱신한다. 기존 공격의 recoverySeconds=0 경로와 C Rest2500은 회귀 검증해야 한다.
- `int077-pressure-shot.sourceSilhouetteId`는 아직 기존 `Delivery/Art/sealing-machine-idle`로 명시돼 있다. 새 우편기 원화 적용 시 해당 값을 새 원본키로 바꾸고 MailPresentation에 같은 키의 echo를 연결하는 코딩/아트 보완이 필요하다. 새 몸체만 연결하면 재발송 때 기존 봉인기 실루엣이 나타날 수 있다. 현 데이터의 임시 대체임을 유지하며 독자 실루엣 연결 완료로 보고하지 않는다.
- 격리에서는 집게기 HP60/guard12, 우편기48/0, 회전기72/12다. 현재 json의 후보 수치 일치만 확인했으며 피격 수·가드 파괴 체감·혼합방 난이도를 실측하지 않았다. 기존 MASTER/GAME/TASKS나 본편 방 데이터는 이 대화에서 수정하지 않았다.

검증: JSON을 직접 파싱해 warning+duration+recovery 합계 집게2550/우편2850/회전3850ms와 ID를 대조했다. 실제 아트 프레임의 active 경계·방향·배기·루프, 신규 횡이동 Play, 흡수·재발송·저장 회귀는 미검증이다. 제작 시에는 본 절의 격리 ID/구간을 사용하고, 제품 반영 전 코딩 인계의 최신 구현·아트 manifest를 다시 대조한다.

## 후속 회차 — 격리 혼합 방 MIX-CLAMP-U01 (2026-11-22 11:49 KST)

카드·역할 인계·코드 결과를 다시 읽고, 앞의 추상적인 '집게기+보라 봉인기' 배치 한 곳을 재현 가능한 비교안으로 구체화했다. **제품 Stage13.json은 수정하지 않는다.** 코딩이 소유한 격리 fixture에서만 구성하는 제안이며 완료된 혼합 방이 아니다.

### 기준 방과 한 가지 변경

`ChapterStages/Stage13.json`의 `D66_13_R2`는 하역 우회로이며, 현행 P(-0.5,0.8)/HP48/guard12/delay1.6 + U(2.9,-0.6)/HP36/guard0/delay3.2다. arena는XZ 반범위(6,4), 최초 스테이지 시작은(-3,0), 동향이다. **실제 R2 입장은 전 방에서 넘어온 위치/방향/HP/보관 공격을 전달**하므로 스테이지 시작을 R2 제품 입장 좌표라고 기록하지 않는다(`ChapterStageSession.CreateBattle`).

격리 비교 fixture는 arena(6,4), 플레이어(-3,0)·동향·HP100·보관없음·미장착 보정0으로 초기화한다. 기준 실행은 위 P+U, 비교 실행은 **P만 집게기60/12로 교체**하고 위치·delay는 유지한다. U의HP36/guard0·delay3.2는 MAIN 기준으로 고정한다. B의48/12를 섞지 않는다. 두 실행 모두 같은 입력 기록을 사용하고 적 수를 늘리지 않는다. 집게기 추가와 별개로 정비·재발송 피해·적HP를 조정하지 않는다.

| 실행 | actor 순서 / 위치(X,Z) | 최초 예고 | 반복 주기와 첫 피해/발사 |
|---|---|---:|---|
| 기준 | 1 patrol / (-0.5,0.8), 2 purple-sealer / (2.9,-0.6) | 1.6s / 3.2s | P2.25s주기·첫dash2.4s; U2.45s주기·첫탄4.1s |
| 비교 | 1 int077-load-clamp / (-0.5,0.8), 2 purple-sealer / (2.9,-0.6) | 1.6s / 3.2s | 집게2.55s주기·첫pulse2.6s; U는기준동일 |

집게 pulse 예상시각은2.60/5.15/7.70초, U 탄 생성은4.10/6.55/9.00초다. 모두 무피격 감속·흡수/사망 없는 계산값이다. 탄 접촉 시각은4.10초가 아니라 실제 탄 경로와 플레이어 위치로 결정된다. 최초 지연을 벌려도 두 주기의 상대 위상은 계속 바뀌므로30초 이상 또는 전투 종료까지 관찰한다.

### 플레이 입력과 통과 기준

1. 먼저 무입력으로 양쪽 실제 예고·발동·회수 시각, 대상의 좌표를 기록한다. 집게는 고정pulse이며 **플레이어에게 추격하지 않는다**. 시작점에서 집게 반경 밖이면 pulse가 빗나가는 것이 정상이다. 접근하지 않는 플레이어에게 압박을 못 주는지는 별도 설계 평가로 남긴다.
2. 다음은 실제 이동 입력으로 집게 중심1.25 이내에 접근하고 붉은 예고를 읽어 회피·이탈한다. 프레임에서 발피벗 거리를 확인하고 실제damage18 1회/회피성공0을 구분한다. 이동 속도를 추정해 성공 입력시각을 문서에서 확정하지 않는다.
3. 보라탄을 접촉 직전에 흡수하고 집게 회복 중을 노려 재발송한다. U 본체 recovery 유지, 보관1통→재발송1회, 집게guard12→0과 그다음HP피해를 각각 기록한다. 가드초과분이 같은 명중에서HP로 넘어갈 것으로 기대하지 않는다.
4. 같은 입력이 두 실행에서 실패하더라도 억지로 통과시키지 않는다. 바뀐 공격 선택·회피 방향·빈틈과 실패 원인을 비교한다. 벽·소품·출구 근처에서 원형+탄의 안전지대가 사라지는지 추가 확인하고 실제 카메라/HUD 가림도 본다.
5. 마지막적 제압·다음방·패배 재출정은 격리 전투 검증 후 실제 stage 통합본에서 별도로 확인한다. 현재 ChapterStageSession 로더는 actor.role의 red/purple만 별도 설정하므로 새 role 문자열을 기존 Stage13에 적는 것만으로 집게기가 스폰된다고 보지 않는다. 제품 연결에는 명시적 새적 등록 경로·정의revision/저장호환 검토가 필요하다.

### 수신된 검증 결과와 제한

코딩의 `expansion-result.json`(exit0/19검사)은 모델 격리에서 신규3종 타이밍과 우편탄 실제 흡수 뒤 본체recovery 보존을 확인한다. 이전 회차 탄 흡수 지적은 **모델 격리 재검증 자료 수신**으로 갱신한다. `native/result.json`(exit0/92검사)은 실제 Unity Play Mode의 통제된 모델 상태에서 DeliveryView·기존3외형의 임포트프레임·신규placeholder 상태를 확인했다고 명시한다. 본 대화는 결과 파일을 읽었으며 직접 Unity를 조작하거나 검사를 재실행하지 않았다.

이 결과를 MIX-CLAMP-U01의30초 실제 입력 검증, 신규3종 최종아트, 본편배치, 실제모바일 검증으로 확대해 해석하지 않는다. 다음 우선순위는 코딩의 혼합fixture 실행과 새 집게 원화 도착 후 실제 반경/접지 비교다. 이번 변경 파일은 이 인계 하나다.

## 후속 회차 — 회전기 도착 프레임의 실제 구간 매핑 (2026-11-22 11:59 KST)

카드·최신 CODE/ART 인계·전투 인계를 다시 읽었다. 신규3종 ready.json이 도착했으며, 이번 단위는 `AssetSources/Art/INT-077/int077-sorting-rotor/ready.json`의 첫 횡이동+회전 세트와 앞의3850ms 계약을 대조하는 것이다. 현재 Expansion.json의 외형은 여전히 기존 감독기 placeholder이므로 **새 원본 도착과 제품 연결을 구분**한다.

| attackId / state | 원본 개별 프레임 starts(ms), 1-based 순서 | cycle 시작 기준 각 프레임 시작(ms) |
|---|---|---|
| int077-rotor-lateral / warning | 0,250,500 | 0,250,500 |
| int077-rotor-lateral / active | 0,200 | 700,900 |
| int077-rotor-lateral / recovery | 0 | 1100 |
| int077-rotor-pulse / warning | 0,450 | 1300,1750 |
| int077-rotor-pulse / active | 0,25 | 2200,2225 |
| int077-rotor-pulse / recovery | 0,100,200,350,500 | 2250,2350,2450,2600,2750 |

위6구간의 source duration은700/400/200/900/50/1600ms이며 기존 격리 데이터와 일치한다.

회복 마지막5번 컷은2750~3850ms의1100ms 홀드다. pulse 피해는2200ms의active1번 컷에 한 번이고2225ms의2번 컷·배기 프레임에 새 피해가 없다. 이동400ms 구간의2번 컷도 무피해다. **회전기 폴더명 `warning-lateral` 등의 리소스 경로를 state명으로 오인하지 않고 ready.profile의 state+attackId를 그대로 가져온다.** 두 attackId에 같은 warning/active/recovery 이름이 있으므로 state만으로 덮어쓰면 안 된다.

코드의 phase 비례 재생과 원본 길이가 같아 배율1이다. 최초 입장 delay는 위0에 더해지는 값이며, frame starts를 입장시간으로 바로 해석하지 않는다. 벽 Clamp에 따른 실제 이동거리 감소에도 발동 구간은400ms 그대로다. 바닥 피벗은top-left(320,566), pulse-origin도같은 점이다. 이미지 중심/회전축(320,340)을 판정 원점으로 대체하지 않는다. 실제 XZ 반경1.5 원형과 위 피벗의 제품 화면 일치는 아직 미검증이다.

정적 검증은 ready의 files 배열에 명시된 PNG16개의 경로·SHA256 전수 대조(불일치0) 및6개 공격 클립 duration 합계3850ms 확인까지 수행했다. PNG를 눈으로 열거나 Play를 실행하지 않아 회전 방향·접지 흔들림·포즈 이음새 품질은 판정하지 않는다. ready.remaining은 idle 원본1컷 placeholder, spawn/hurt/guard-break/death 미납품, 별도turn AI 없음, 빨간 공격의absorbed 미지원으로 명시한다. 따라서 '전상태 완료'로 바꾸지 않는다.

다음 우선순위는 코딩의 신규원화 임포트 후2200ms 원형1회 피해·두 공격별프레임 선택·3850ms 재시작을 함께 캡처하는 일이다. 새 격리방을 더 추가하지 않고 MIX-CLAMP-U01의 실행 결과는 계속 기다린다. 다른 역할 파일과 Unity는 수정·조작하지 않았다.

## 후속 회차 — 압송 우편기 원본 실루엣의 보관·재발송 연결 (2026-11-22 12:09 KST)

카드·CODE/ART 인계와 최신 원본을 다시 읽었다. 이번 단위는 앞서 미결로 남긴 **신규 우편기 source-echo의 실제 원본키 확정**이다. `AssetSources/Art/INT-077/int077-pressure-mailer/ready.json`의 sourceEcho/expansionPatchAdvisory가 도착했다. 격리 데이터와 MailPresentation은 아직 이 키로 연결되지 않았으므로 아래는 코딩 인계 계약이다.

- 확정 원본키: `Delivery/EnemyMotion/int077-pressure-mailer/idle/frame-00`.
- 실제 원본: `D:/StealTheMove/AssetSources/Art/INT-077/int077-pressure-mailer/frames/idle/frame-00.png`. SHA256 `8592910727a053c7ad0a00a8e87210ddb0edc83d96301ea9edda210548ae402a`. 파일 존재와 SHA 일치를 직접 확인했다.
- profile.id는 `int077-pressure-mailer`, attackId는 `int077-pressure-shot`, 재발송은 기존 `seal-return`을 유지한다. 새 본체 sprite와 공격의 sourceSilhouetteId를 위 원본키로 맞추고 MailPresentation.echoes에 같은 키의 표시를 연결한다. 기존 sealer 매핑을 덮어쓰지 않는다.
- sourceSilhouetteId는 공격 생성 시 snapshot에 들어간다. 이미 날아가는 탄이나 보관한 공격을 나중에 현재 적 sprite로 다시 조회하지 않는다. 새 출정에서 생성된 우편탄을 흡수해 새 원본키가 보관되는지 확인해야 한다. 기존 저장된 sealer 키를 신규 우편기 키로 일괄 변환하는 작업은 요구하지 않는다.

필수 비교 시나리오: 다른 적1기를 살려 전투를 유지한 상태에서 신규 우편탄 흡수→버튼해제→원 공격자만 제압→재입력으로 재발송. 원 공격자가 죽어도 보관된 우편기 실루엣이 나타나고 탄은 seal-return 한 발이어야 한다. 마지막 적을 죽여 Won으로 끝내는 조건과 혼동하지 않는다. 기존 보라 봉인기의 탄을 같은 조건으로 흡수했을 때는 기존 봉인기 실루엣이 남는다. 화면에 보이는 적·보스의 종류로 echo를 바꾸면 실패다. 본체 absorbed 반응을 추가하거나 새 적을 소환하지 않는다. 흡수 시점에는 echo가 아닌 기존 흡수표시만, 재발송 launch 시점에만 원본 실루엣을 연결한다.

참고로 도착한 우편기 active1번 컷은Warning 시작1100ms,2번은1125ms다. recovery는1150/1300/1450/1600ms에1~4번이 시작하고 마지막 컷은2850ms까지 유지한다. 기존1100/50/1700ms 격리 계약과 일치한다. 원본 idle은900ms 원화1컷이며 새 idle 루프 작화 완료로 세지 않는다.

이번 검증은 JSON의 원본키·경로·SHA·시간 대조까지이며, 실제 echo 재생과 신규원화 제품 연결은 미검증이다. native-six-final/result.json의 존재를 확인했으나 그 결과만으로 신규 원본 source-echo나 MIX-CLAMP-U01의 검증을 인정하지 않는다. 다음 우선순위는 코딩이 위 세 곳(sprite/sourceSilhouetteId/echo mapping)을 연결한 뒤 보관 중 원 적 사망 조건을 재생하는 일이다. 다른 역할 파일·공유 Unity는 수정하지 않았다.

## 후속 회차 — 혼합 방 반복 예고의 중첩 구간 (2026-11-22 12:19 KST)

최신 카드·역할 인계·코드 결과를 다시 읽었다. `EnemyMotion/Stage13-INT077.json`의 D66_13_R2가 MIX-CLAMP-U01과 같은 집게60/12(-0.5,0.8)/delay1.6 + U36/0(2.9,-0.6)/delay3.2로 구성돼 있다. `Maps.json.enabled=false`이므로 현재는 명시적으로 로드하는 신규 정의이며 일반 제품 경로에 활성화됐다는 뜻이 아니다. 새 방을 늘리는 대신 이 혼합 방의 반복 예고 겹침 한 건을 계산했다.

집게 Warning은 `[1.6+2.55n,2.6+2.55n)`, 봉인기 Warning은 `[3.2+2.45m,4.1+2.45m)`이다(n,m≥0). 무피격 감속·흡수·사망 없는 기본 반복에서 처음30초의 동시 Warning은 다음과 같다.

| 구간(시뮬레이션 초) | 집게/봉인기 회차(1-based) | 겹치는 길이 |
|---|---|---:|
| 20.35~20.45 | 8 / 8 | 100ms |
| 22.80~23.00 | 9 / 9 | 200ms |
| 25.25~25.55 | 10 / 10 | 300ms |
| 27.70~28.10 | 11 / 11 | 400ms |

따라서 첫20초의 단독 예고만 보고 '혼합 예고 안전'을 통과시키면 안 된다. 격리에서 두 적을 살려두고 최소28.10초 이상 실행하거나, 같은 실제 Run을 해당 시각까지 Tick하며 입력 기록을 남긴다. 위치를 임의 고정해 성공 처리하지 않는다. 중첩 구간은 둘 다 피해가 동시에 난다는 뜻이 아니다. 집게 pulse는 각 Warning 끝에서1회, 보라탄은 별도 발사 후 비행하므로 실제위치·접촉시각을 함께 본다. 감속이 있으면 wall-clock 대신 Run.Time으로 비교한다.

통과 기준은 각 겹침에서 두 색·형태가 함께 읽히고, 실제 원형 밖 이동/회피 또는 유효 보라흡수를 선택할 공간이 남는 것이다. 방 전체를 덮는 회피불가 상황이나 HUD 뒤 사각이 발견되면 실제좌표·탄위치·입력·피해시각을 남긴 뒤 지연/배치를 한 항목씩 조정한다. 현재 계산만으로 안전성 통과 또는 밸런스 수정 필요를 확정하지 않는다.

수신 결과 갱신: `main-maps/model-result.json`은269통과/0실패지만 스스로 native 화면/UI·실기기·성장지급·첫튜토리얼 재실행을 제외한다. 단독 신규 적의 첫/반복 공격 안전 위치 검사도 위 동시예고4구간을 실제 입력으로 통과한 증거는 아니다. `b-compat/runtime-result.json`은 최신 exit0/59검사로 바뀌어 앞 CODE 인계의 진행 중 실패 기록과 시점 차이가 있다. 이 대화는 파일 읽기만 수행했으므로 최종 B호환 판정은 코딩 인계의 후속 확인에 맡긴다.

앞 회차 우편기 sourceSilhouetteId·감독기 echo 누락도 현재 데이터에서는 새 키/매핑이 추가돼 코드상 연결됨을 확인했다. 원 공격자 사망 뒤 재발송 시나리오의 실제 결과는 별도 대기한다. 이번 변경은 본 문서뿐이며, 새 구현·Unity 조작·APK는 수행하지 않았다. 다음은 위20.35~28.10초 구간의 혼합 방 실행 근거 수신이다.
