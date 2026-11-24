# INT-096 전투 VFX·SFX 실행 경로 인계

## 결과 / 범위

2026-11-24 KST, 전투시스템. **원거리 우선 전달 완료, 전체 단계표는 정적 검토·통합 대기.** 기준 `D:/StealTheMove`, develop, HEAD `587bd3eccf48a95ee826664cc9880160c06860ba` + 기존 미커밋 제품 상태. 카드 `docs/tasks/INT-096.md`, GAME/TASKS, 기획/RPG전투 역할 및 AI_VERIFICATION_GUIDE를 읽었다. 이 문서와 자체 조사 증거만 소유하며 제품·자산·Unity·저장·APK는 수정하지 않는다.

**최신 상태:** 아래1~7절은 신규 연결 전 조사·제작 계약이다. 이후 원거리탄5개와 효과음이 제품에 연결됐고, 실제Play·현재제품대조 및 전투측 화면/녹음 분석은 마지막 후속 절에 기록했다. 아래의 '현재 사각형/미연결'을 최신 제품 상태로 인용하지 않는다.

## 1. 우선 납품: 실제 원거리 공격 / 재발송

시간0은 적 Warning 시작이다. 최초 입장delay는 별도. 방향은 Warning 시작에 잠기며, 선회/유도는 없다. 비행시간은 최대수명으로 실제 명중·벽·흡수 시 더 빨리 끝난다. active50ms는 발사기 본체 상태이며 탄이50ms 후 사라진다는 뜻이 아니다.

| 원 공격 ID | 주인/색/규칙 | 준비→발사→회복 | 비행/판정 | 보관 후 재발송 |
|---|---|---|---|---|
| `sealer-shot` | 빨간 봉인기 `sealer` / 빨강·회피, 흡수불가 | 900ms→50ms→1500ms | 직선speed4/lifetime2초/width0.18/피해18 | 없음 |
| `sealer-purple-shot` | 보라 봉인기 `purple-sealer` / 보라·흡수가능 | 900ms→50ms→1500ms | 직선4/2초/0.18/18 | `seal-return` |
| `int077-pressure-shot` | 압송 우편기 `int077-pressure-mailer` / 보라·흡수가능 | 1100ms→50ms→1700ms | 직선3.5/2초/0.18/18 | `seal-return` |
| `seal-return` | 렘이 위 보라탄을 보관한 뒤 실제 재발송한 탄. 두 원본을 보존 | 재발송launch에 즉시 생성. 렘 동작280ms와 탄750ms 수명은 별개 | 직선speed8/lifetime750ms/거리6/width0.18/HP24·가드24 | 다시 흡수할 적탄이 아님 |
| `patrol-dash` | 순찰기/감독기의 보라dash를 재발송. **비행 탄 아님** | launch 즉시 재발송dash, 동작280ms | 거리3/width0.6/HP24·가드24 | 탄의 seal-return과 별도 |

근거 데이터: `Huntbound/Assets/Resources/Delivery/WarehouseSealer.json`, `PurpleSealer.json`, `EnemyMotion/Expansion.json`, `FirstRoom.json`의 attacks/resends. `DeliveryRun.LaunchProjectile`은 적발사 시 AttackLaunched를 발행하고 projectile을 생성한다. `Special` 재발송은 실제 StoredAttack의 재발송 종류와 원본ID를 사용하며, 별도 ResentProjectiles 목록을 갖는다. 원본2종이 `seal-return` 하나를 공유해도 원본 얼굴/echo는 같아지지 않는다.

### 현 자산과 실제 표시 경로

| 구간 | 현 자산/구현 | 새 제작 필요 / 보호할 것 |
|---|---|---|
| 적 탄 비행 | `DeliveryView.RenderProjectiles`의 `groundSquare` 생성스프라이트. `RenderMailProjectiles`가 보라/빨강색·billboard·지면깊이정렬을 적용 | **최우선 새 비행탄**. red seal / purple seal / pressure-purple의 attackId별 매핑 필요 |
| 렘 탄 재발송 | `DeliveryViewMailPresentation.RenderMailProjectiles`, `mailOutgoing[shot.Id]`, 역시groundSquare | **새 outgoing 비행탄**. seal-return + SourceSilhouetteId로 봉인/압송 원본구분. 새 resendId를 만들 필요 없음 |
| 탄을 투입구로 흡수 | `Delivery/Art/Markers/absorb-envelope`, `RenderMailIntake` | 이미 있음. 비행탄을 새로 그렸다고 이 봉투원화를 적비행탄으로 오인하지 않음 |
| 투입구 흡수/방출 FX | `Delivery/Art/MailPresentation/layers/intake/intake-00~05`, `release/release-00~05` | 각각6컷/144ms/24ms간격. 기존 body/lip 앵커·흡수소리와 중복하지 않음 |
| 적 포구→바닥 탄 연결 | `DeliveryViewEnemyLaunchBridge.cs`, Catalog.launchBridge, `Delivery/EnemyMotion/SharedFx/muzzle-link/frame-00~02` | 3컷,0/30/60ms,총90ms. 발사포구→바닥탄시작점의 연결이며 새포구폭발로중복하지 않음 |
| 재발송 원본 echo | MailPresentation.echoes, MailEchoNeon 재질 | 최신형광청록·최대alpha0.6/900ms/launch위치고정·독립인스턴스 보호. 신규탄 제작으로 재생성하지 않음 |

실제 비행 기본 표시: 적탄 FirstRoom.projectileSize / height를 `RenderProjectiles`에서 사용한다. 후속 MailPresentation은 적탄색을 incomingPurple(.65,.25,.9,1)/incomingRed(1,.25,.2,1)로 덮어쓴다. 렘 outgoing은 MailPresentation.projectileSize(.22,.22),height.25,outgoingColor(.78,.45,1,1)다. 아트의 새 PNG 크기를 물리 width0.18로 자동 대입하지 않는다.

## 2. 독립 큐 / 이벤트 계약

- 적탄은 `Run.Projectiles`의 공격 instance Id별, 재발송탄은 `Run.ResentProjectiles`의 shot.Id별 renderer다. `SourceInstanceId`는 원본 공격의 ID이므로 서로 다른 재발송 인스턴스의 큐 키로 단독 사용하지 않는다.
- 적발사 VFX는 실제 `AttackLaunched(IsResend=false, SourceKind=projectile)`에 맞춘다. Warning 진입, active 매 Render, LastLaunch 재읽기에 중복 발사하지 않는다. 원본 attackId는 owner 현재공격을 지연조회하지 말고 해당 launch/projectile의 snapshot과 연결한다.
- 렘 방출FX는 실제 `AttackLaunched(IsResend=true)` 한 번. 재발송 본체280ms가 끝나도 outgoing 탄은 물리 Active/수명이 끝날 때까지 유지한다. 렘 회피/기본공격이 탄을 시각적으로 잘라서는 안 된다.
- outgoing 표시의 포구→지면 보간180ms는 `mailFlightOrigins[shot.Id]`에 별도 보관한다. 탄 경로/속도는 바꾸지 않는다. 흡수 봉투의 투입구 이동100ms와 혼동하지 않는다.
- 적탄 소멸사유를 구분한다: 플레이어 실제HP명중, 유효회피로 피해없음, 흡수성공, 벽/수명. 명중하지 않은 소멸에 적피격 VFX/SFX를 재생하지 않는다. 현재 모델이 해당 사유 이벤트를 공개하지 않으면 코딩이 관찰 가능한 근거를 먼저 제시하고 신규소리를 임의 합성하지 않는다.
- 보라탄 흡수는 그 탄만취소하며 발사기 본체의 다음 예고·recovery를 끊지 않는다. 빨간탄에는 흡수 봉투/성공음을 재생하지 않는다.
- Run참조·Generation·launch/shotID로 중복과 퇴역큐를 관리한다. pause는 기존시계정지, 방교체·패배·종료·Destroy는 renderer/구독/재질을 정리한다. 같은enemyId를 재출정에 재사용했다고 이전탄을 복원하지 않는다.

## 3. 아트 우선 제작 명세 — 기획 제안

새 기본 묶음은 **빨간 봉인탄 / 보라 봉인탄 / 보라 압송탄 / 렘 재발송탄**4개다. 재발송탄은 원본봉인·압송의몸체변형을 공유할 수 있으나 manifest에는 두 SourceSilhouetteId 매핑을 명시한다. red를보라색으로단순교체해같은위험으로읽히지않게 실루엣/코어모양도구분한다. 신규SFX 수는 기존 큐 감사 후 최소화한다.

원화 기본 진행축은 오른쪽(+X), 회전방향은 구현시 camera화면투영된실제velocity로 결정한다. 60도 사선에서 지면방향과 화면각도를 혼용하지 않는다. 각프레임duration·loop/one-shot·중심pivot·전방tip·trail anchor·알파여백·body와glow의범위를 manifest에 적는다. 회전/atlas/반전상태 검수는 코드에 인계한다. 비행loop 길이는 새 아트제안으로 정하되 실제탄수명을 늘리거나 정해진PNG마지막컷을 피해시각으로 쓰지 않는다.

첫 검증: 세 적탄 실제발사→좌/우/상/하·대각비행→흡수가능/빨강회피→두원본seal-return 재발송→수명/벽/명중소멸→동시여러탄. 새탄이 지면예고/HP바/재발송얼굴/렘실루엣을 덮지 않는지1920×1080과 작은가로에서 확인한다. 아트원본제작은 아트, 소리생성은 SFX, 제품연결·Unity는 코딩소유다.

## 4. 렘 1·2타 — 궤적/접촉/소리의 경계

현재 FirstRoom.clips는1타11프레임/430ms, 2타10프레임/395ms이며 starts는 **애니메이션 시간**이다. speedScale0.8로 실제 시뮬레이션 시간은 나눗셈한다. 기존 ART-047의8+7컷 또는 연결635ms를 현재 제품의 실제길이라고 복사하지 않는다. 프레임은 아래1-based다.

| 단계 | 1타 가로 휘두르기 | 2타 반대 가로 되치기 | 현행/신규 큐 |
|---|---|---|---|
| 준비 | 개별공격시작0~162.5ms | 개별시작0~118.75ms | body/directional sprites 기존. 준비음은새로필수추가하지않음 |
| 발동/타격 | 5번 starts130ms → 실제162.5ms | 4번 starts95ms → 실제118.75ms | `BasicImpact` 실제1회. 휘두름궤적/공기음 후보, 헛스윙도발생. 판정은단발180°/거리1.5 유지 |
| 접촉 성공 | 실제명중대상마다DamageHits. 별도ContactHits는1타만 | DamageHits만. 현재2타contact stamp없음 | 기존흰색 flash55ms/감속65ms, HP피해숫자650ms. **1타 소인contact80ms와 새공통impact를 중복하지않음** |
| 자세유지/회수 | 1타단독 전체537.5ms. 예약2타는300ms에전환 | 전체493.75ms. 실제타격후375ms 남음 | 회수구간에새판정/소리반복없음. 취소되면새로예약된휘두름은재생안함 |

연계전체 기준: 1타명중162.5ms → 2타시작300ms → 2타명중418.75ms → 전체끝793.75ms(계산값). 피격 로컬 감속이 있으면 화면실시간은 달라진다. 콤보 시작/적명중/소리 프레임을 Render횟수로 재구성하지 않는다.

기존 contact `Delivery/Art/lem-postmark-contact`, worldSize.36/lifetime80ms/alpha1→.75→.4→0(0/20/50/80ms). 실제 상대표면 `ContactSurface`에 붙는다. 새가로궤적은 무기 tip/손잡이원점을manifest에 기록하고 렘의 수평/사선 방향별 재생과반전을대조한다. 넓은 궤적은 판정을새로호출하지않는다. 2타는반대방향이므로1타를그대로재생해같은방향으로읽히지않게제작한다.

`DeliveryRun.BasicImpact`는 impacted=true 직후, ResolveBasicImpact(피해계산) 전에 발생하며 헛스윙도포함한다. 현재 유일소비자는 `DeliveryViewBreakableScenery`의 실제지형파괴다. 이를보존한다. 기본공격whoosh 신규소비자는 해당시점에1회, target-impact는 나중실제DamageHits를사용한다. NavigationOnly에도BasicImpact가발행되므로 전투전용소리/지형연계소리의적용모드를코딩이명시한다.

## 5. 적 6종의 준비·발동·접촉·회복 VFX/SFX 표

6종은 외형기준이다. 봉인기는빨강/보라프로필2개, 순찰기/감독기/회전기는복수attackId를갖는다. 모든수치는Warning시작0 기준의시뮬레이션ms. Rest는공격별양수recoverySeconds가우선, 없으면Config.enemyRest(기본1100/C2500 등).

| 종 / 실제 attackId | 준비 | 발동 | 실제 접촉 | 회복 | VFX 최소 제작/소리 제안 |
|---|---:|---|---|---|---|
| 순찰기 `patrol-marked` / `patrol-ordinary` | 800 | dash350, 거리3.5 | active중실제접촉1회/피해18, 보라만흡수 | Config Rest | 기존직선보라/빨강예고유지. 새구동/제동먼지계열1세트, active에모터돌진음1회 |
| 봉인기 `sealer-shot` / `sealer-purple-shot` | 900 | 발사50 | 탄독립비행, 적탄접촉/회피/흡수분기 | 1500 | 1절비행탄우선. 기존포구연결90ms보호, 발사공기음공유 |
| 감독기 `supervisor-dash` | 1100 | dash500, 거리5 | active실제접촉1회/18, 보라흡수 | Config Rest | 순찰기구동계열강도/크기변형. 모터음재사용, 별도새보스경고음필수아님 |
| 감독기 `supervisor-pulse` | 900 | pulse50 | active시작즉시반경2/18한번, 빨강 | Config Rest | 새압력충격파계열, 실제active1회금속압력음. 경고원은공격FX로교체하지않음 |
| 집게기 `int077-clamp-pulse` | 1000 | pulse50 | active시작반경1.25/18한번, 빨강 | 1500 | 위압력계열재사용/짧은지면파편. 원형전체판정이며정면부채꼴로읽히게그리지않음 |
| 압송 `int077-pressure-shot` | 1100 | 발사50 | 보라독립탄, 흡수가능 | 1700 | 1절탄, 포구연결90ms재사용. 공기발사음공유, 무거운변형은선택 |
| 회전기 `int077-rotor-lateral` | 700 | 횡이동400/거리2 | **무피해**, movement중립신호 | 200 | 구동흔적/제동먼지. 모터음공유, 빨간damage FX/적HP hit음금지 |
| 회전기 `int077-rotor-pulse` | 900 | pulse50 | active시작반경1.5/18한번, 빨강 | 1600 | 회전압력계열변형+배기. 충격음은active1회, 1600ms동안반복하지않음 |

회전기 연결누적700/1100/1300/2200/2250/3850ms. pulse hit는2200ms이며 lateral700ms가아니다. 회전기용새음악/경고루프를추가하지않는다. 준비/발동/회복 body포즈는 EnemyMotion/Catalog에이미연결돼있으며 VFX원본과별개다. 신규VFX가 body전체를또그리거나공격예고/HP바를가려서는안된다.

모든적의 렘기본/재발송피격은기존공통flash/숫자/HP. 가드만감소하면숫자/EnemyHit음없음. 가드파괴경직은AI에없고표시전용. 사망/정지/흡수급제동은기존body상태이며새전투VFX마다별도사망폭발을필수화하지않는다. 적공격으로렘이맞았을때는 `Hurt`결과와실제피해를확인해야하며, 적HP용EnemyHit 이벤트를갖다쓰지않는다.

## 6. 현 SFX 자산 / 중복 방지 / 최소 신규

| 실제 cue | 제품 리소스 | 발생 근거 / 중복 정책 |
|---|---|---|
| 흡수 성공 | `Delivery/Audio/mailbox-capture-c` / volume1 | `OnMailboxAbsorbed`, Run.Absorbing+동일Stored객체, dash/projectile, (ownerId,sourceInstanceId)최초1회. Bind당시보관중이면이력만등록 |
| 재발송 성공 | `Delivery/Audio/resend-a` / volume1 | `AttackLaunched.IsResend`, generation+단조launch.Id, 실제dash/projectile. LastLaunch과거이력재생안함 |
| 적HP 명중 | `Delivery/EnemyHit` / HitFeedback.volume.55 | DamageHits.Generation/Id + ActualHpDamage>0, (Kind,AttackId)당1회. 다수적명중도1음, 최대Render당3, 누락분몰아재생안함 |
| BGM/빗소리 | CombatAudio/CombatAmbience 경로 | 공격SFX가아니며INT-097 별도담당. 두loop/볼륨/전역AudioListener 변경범위아님 |

현재소스에서렘휘두름/적준비/적발사/구동/pressure-active/회복의공격별전용SFX소비자는없다. 이 표는자산폴더에wav가없다는뜻이아니라 **실제소비자연결이없음**을뜻한다. 제작전SFX담당의기존후보원본과대조해재사용가능하면중복생성하지않는다.

최소신규제안은4계열: (1)기계공기발사1개—빨강/보라봉인/압송공유, (2)회수봉whoosh1개—1·2타공유, (3)금속압력충격1개—3종pulse공유, (4)구동모터1개—순찰/감독dash·회전횡이동공유. 준비/회복루프·새공통명중음은1차에서보류한다. 우선순위는원거리발사→whoosh→pressure→motor이며, 원본은AssetSources/Voice/INT-096, 실제리소스ID는SFX/코딩인계로정한다. 이문서의계열이름을미생성wav ID로보고하지않는다.

적발사소리는 AttackLaunched(!IsResend&&SourceKind=projectile), key=(Run참조,Generation,launch.Id). 실제snapshot공격ID는동기matchingProjectile에서확보. 반대로pulse/dash/lateral은현재AttackLaunched를발행하지않는다. 이들active큐는코딩이실제전환근거를연결해야하며pose프레임/매Render/target피해횟수에붙이지않는다. 큰Tick에pulse50ms를건너뛰어도active큐가유실/중복되지않는지검증한다. 새VFX의애니메이션콜백이Run판정을호출해서는안된다.

## 7. 실행 검증 인계 / 미검증

1. 실제사용경로(Main신규편성/B회전기/C감독기)에서attackId/instance/generation/owner/모델시각을로그화한다. 신규4탄표시를attack정의키로검증, 재발송은SourceKind+ResendKind+SourceSilhouetteId도기록한다.
2. prepare/active/실제접촉/recovery경계와FX/AudioSource제출시각을대조한다. 적탄발사50ms≠비행2초, 렘동작280ms≠재발송탄750ms, echo900ms모두분리한다.
3. 같은attack의반복Render, 큰Tick, 동시다수탄/적, 1타만/2타연계/예약후회피/헛스윙/가드만/실HP/다수적명중을검사한다. whoosh는헛스윙1번, 기존hit는실HP공격당1번, 흡수/재발송각1번이기대다.
4. 일시정지/방교체/세대변경/원공격자사망/재출정/직접Destroy에서이전FX/Audio큐·구독이남지않는지확인한다. 신규원거리FX가stage저장hash/공격JSON/장비수치/보상에영향주지않는지대조한다.
5. 1920×1080실제Play영상·화면, 오디오제출로그와실제루프백청취를구분해기록한다. 생성시안/정적소스검토를플레이/청취완료로부풀리지않는다. APK요청없음. 

실제수행: source/JSON정적대조, 16개제품파일SHA/크기기록 `evidence/INT-096/combat/source-inventory.json`. 기준커밋만으로미커밋최신제품을재현할수없어이SHA를함께남겼다. 제품수정/컴파일/Unity/청취/새이미지·음성생성은미실행이다. 확인한소스의누락큐는연결보완제안이며실행재현된버그로표기하지않는다.

AI(Codex,모델명미확인)가소스조사·읽기전용하위조사교차대조·명세를작성했다. 사용자의확정요청은카드의실제공격VFX/SFX제작이며, 위4신규소리계열·아트최소묶음은AI제안이다. 사용자채택/청취판단을추정하지않는다.

원거리초안을아트제작/기존SFX대화/코딩대화에전달했다. 전체표도같은문서로이어진다. 통합은문서인수및GAME/TASKS반영, 아트는원본/manifest/ArtLibrary, SFX는기존원본대조·실음성제작/청취, 코딩은파일소유·실제이벤트/자산연결·공유Editor조작·Play를담당한다. 본문기술큐가현재제품기능인지신규연결제안인지구분한상태로각인계를대조한다.

## 후속 요청 — 실제 원거리 적용·흡수·재발송 확인

사용자 직접 요청: '원거리 투사체부터 실제 게임에 적용하고, 흡수랑 재발송까지 이펙트와 소리가 제대로 나오는지 확인'. 최신ART/SFX/CODE 인계를 다시 읽어 이미 적용된 부분을 재생성하지 않고 현재 제품과 실제 검증 근거를 대조했다. 제품 연결·Unity는 코딩 대화가 소유하고, 전투 대화는 대표 화면과 실제 녹음 분석을 추가했다.

### 실제 적용 상태와 검증 근거

- 제품 원거리PNG5개: `Huntbound/Assets/Resources/Delivery/Art/INT096/Projectiles/` 아래 봉인빨강/봉인보라/압송보라/봉인재발송/압송재발송. `CombatVfx/INT096Catalog.json`이 실제attackId와원본실루엣을 매핑한다. 신규 `sealer-launch`/`pressure-launch`는 적의 실제발사에만 발생하고 흡수C·재발송A는 기존큐를 유지한다.
- `first-play-v2/result.json`: 실제Play17검사/exit0. 보라봉인탄비행→실흡수→seal-return→기본2타. 단계PNG/JSON에서 적발사1→흡수1→재발송1, outgoing `return-seal.png`를 확인했다.
- `pressure-v1/result.json`: 실제Play18검사/exit0,1280×720. 실압송탄흡수→원본유지재발송, 본체동작종료후에도 outgoing1과 `return-pressure.png`가 남는다. 해당시점 적발사/흡수/재발송 카운터는 각각1이다.
- `campaign-v3/result.json`: 정상HP/스폰의 MAIN1-2~1-5 12방·8회 실제문통과·4완료 메모리저장70검사/exit0. 별도고HP진단표본과 구분한다. 물리단말이나양방향도보/새보상검수로 확대하지 않는다.
- 현재제품의소스보호표18파일을 전투측도대조했다.16개일치, DeliveryView.cs/DeliveryViewCombatPresentation96.cs는후속변경. 코딩대화는이차이가렘걷기/가로공격·근접VFX앵커에국한됨과원거리실행경로/자산35개동일을대조했고, 이후표시변경본의흡수/재발송/실루엣실제Play261검증을기존원거리검증과구분해CODE인계에기록했다. 과거소스전체가현재와동일하다고기록하지않는다.

### 전투 대화가 추가로 확인한 것

직접열람: `first-play-v2/02-absorb-existing.png`, `pressure-v1/03b-return-pressure-after-body-action.png`, `campaign-v3/stage-3-room-3-return-seal.png`. 흡수투입구효과·본체동작후남은압송탄·정상캠페인의재발송과청록echo가 실제화면에있음을확인했다. 앞의두표본은HP1000진단이며 마지막은HP100정상캠페인이다. 이이미지를직접새로플레이한증거로보고하지않는다.

Earshot doctor 정상확인 후 실제AudioListener녹음2개를 `timeline(detail=low)`로분석했다. 별도외부LLM 업로드는사용하지않았다.

| 실제Play녹음 | 길이 | integrated LUFS | true peak | clipping |
|---|---:|---:|---:|---:|
| first-play-v2/native-sfx-background0.wav | 2.005초 | -27.6 | -12.2dBTP | 0 |
| pressure-v1/native-sfx-background0.wav | 1.728초 | -27.8 | -10.6dBTP | 0 |

두파일모두무음이아니며짧은공기/휘두름성분과발동구간의음향이검출됐다. 여러event태그는한소리의부분악센트도포함하므로 태그개수로효과음중복여부를판정하지않는다. 장르/북소리등분류는낮은확신의모델추정이며 실제음악혼입으로보고하지않는다. 큐별1회재생은위Play의실제제출카운터·이벤트로그에근거한다. PCM분석은사람이기기스피커로청취/음량취향승인한것과구분한다.

자체증거: `evidence/INT-096/combat/earshot-first-play-review.json`, `earshot-pressure-review.json`. 전체제품변경·실행근거는 `docs/handoffs/INT-096-CODE.md`, 검토화면은 `docs/reports/INT-096.html`이다. 기존source-inventory.json은연결전조사스냅샷이므로덮어쓰지않았다.

결과: 원거리투사체의제품적용과흡수/재발송표시·각큐출력은실제Play근거로확인됐고, 추가녹음분석에서도무음/클리핑문제는검출되지않았다. 미검증은실기기터치/스피커믹스·물리단말성능·사용자최종시청각승인이다. 이번전투대화는제품/실저장/공유Unity/APK를수정하지않았다.
