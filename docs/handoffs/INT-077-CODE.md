# INT-077 · 적 모션 코딩 인계

## 2026-11-23 승인 외형 6종 제품 적용

- 사용자가 승인한 회수 순찰기·원거리 봉인기·창고 감독기·하역 집게기·압송 우편기·분류 회전기의 새 외형을 제품 표시 카탈로그에 연결했다. 대기는 6종 모두 `four-view-motion`, 걷기는 순찰기·감독기·회전기의 `walk-arm-occlusion`과 나머지 세 적의 `four-view-motion`, 공격·피격·사망은 `character-motion`을 사용했다. 원본 PNG를 재가공 없이 `Huntbound/Assets/Resources/Delivery/EnemyMotion/<적ID>/character-v1/`에 등록했다.
- `EnemyMotion/Catalog.json`에서 승인 걷기 800ms와 대기 1800ms를 연결했다. 공격별 준비·타격·복귀는 승인 원화의 접촉 컷과 실제 모델의 구간 경계에 대응한다. 감독 돌진과 회전기 횡이동은 전용 컷을 사용하고 사망 표시 시간은 기존 240ms다. 포즈가 복귀하는 마지막 컷은 새 대기 기준 컷에 맞췄다. 등장·방향 전환에는 해당 외형의 대기 포즈, 가드 브레이크·흡수 반응에는 해당 외형의 피격 포즈를 사용한다. 독립 보행은 표시 카탈로그에 연결했으며 기존 AI에는 별도 자유 이동이 없다. 실제 공격 중 이동에는 승인된 돌진·횡이동 동작이 재생된다.
- 적별 단일 표시 배율을 기존 대기 원화의 화면 높이에 맞췄다. 원본은 896×640 RGBA, 좌상단 발 피벗 (448,562)이며 Unity의 Single Sprite pivot은 (0.5,0.121875), PPU는 100이다. 빨강/보라 봉인탄과 압송 우편탄의 발사 표시 앵커는 포구 픽셀에서 다시 계산했다. `MailPresentation.json`에서 흡수 후 재발송 잔상을 새 타격 포즈로 바꿨으며 기존 `sourceSilhouetteId`는 유지했다. 적 프로필 ID, 방 편성, 공격 판정·발동 구간·저장 데이터와 기존 PNG/meta는 보존했다.
- [정적 임포트 감사](../../evidence/INT-077/code/character-integration/import-audit.json)에서 신규 PNG 156개와 원본 SHA, 74클립의 256프레임 참조, 기존 PNG와 meta 468개의 SHA 불변을 대조했다. [원화 대조](../../evidence/INT-077/code/character-integration/source-review.png)와 [포구 픽셀 확인](../../evidence/INT-077/code/character-integration/muzzle-source-grid.png)을 저장했다. AI가 프레임과 재생 구간을 매핑했고 Unity Play 확인은 통합 담당이 별도 수행한다.

## 현재 상태 · 코딩 완료 / 통합 검토 대기

- 2026-11-22, D:/StealTheMove, develop. 기존 dirty 변경을 보존한다. 카드 INT-077의 코딩 범위만 담당하며 GAME/TASKS/아트·전투 인계는 수정하지 않는다. APK·자동화 요청 없음.
- 사용자 요청은 기존 활성 적의 전투 상태 모션과 신규 적3종의 실제 게임 연결이다. AI(Codex, 세부 모델명 미확인)가 표시 재생·데이터 연결·격리 검증을 담당한다. 아트·전투 담당의 확정 인계를 기다리는 동안 기존 이미지는 **임시 연결**로만 쓴다. 아직 최종 모션/Play 검증 완료로 보고하지 않는다.

## 기존 진입점과 소유 파일

- `Huntbound/Assets/Scripts/Delivery/DeliveryView.cs`: RenderEnemies에서 WarningPose.sprite → Profile.sprite → Config.enemySprite를 고르고 body/그림자/예고/신호를 갱신한다. 이 함수의 최소 연결 부분을 코딩 단독 소유한다.
- 새 독립 `DeliveryEnemyMotion` 카탈로그·재생기 및 `DeliveryViewEnemyMotion.cs`, `Resources/Delivery/EnemyMotion/`의 표시 데이터와 임포트를 담당한다. 현재 전투 수치/방 배치 원본은 수정하지 않는다. 신규적 ID/공격/배치는 전투 인계 후 격리 데이터부터 연결한다.
- 읽는 모델은 `DeliveryEnemy`(Rest/Warning/Charge, PhaseStarted,NextEvent,Health,Guard,Attack), `DeliveryAttackInstance`(Id,Generation,Cancelled,Completed), `DeliveryRun.Generation/Time/DamageHits`다. 보라/빨강의 흡수 판정과 공격 발동은 기존 Run에만 둔다.
- 순찰기 기본 이미지는 FirstRoom.enemySprite=`Delivery/Art/recovery-patrol-idle`, 적 프로필 없는 감독기는 Supervisor.Apply로 Config.enemySprite를 바꾼다. 봉인기 `sealer`와 `purple-sealer`는 같은 base sprite를 쓰지만 공격ID와 흡수 규칙이 다르므로 프로필 우선 매핑한다.

## 재생 경계 설계

- 공격 예고/발동/후딜은 현재 PhaseStarted~NextEvent를 읽어 프레임을 선택한다. 프레임 이벤트가 피해·발사·흡수·보상·저장을 호출하지 않는다. 같은 공격 재생은 instance ID로 구별한다.
- 실제 AI에는 독립 경직/가드브레이크/사망 애니메이션 상태가 없다. 피격/가드 소진/흡수 취소는 읽기 전용 표시 반응이며 AI 중단/무적/타격시간 변경을 만들지 않는다. 공격 예고/발동 가독성이 반응 포즈보다 우선한다.
- Run 참조·Generation 변경/시간 역행에 재생 상태를 초기화하고 방 전환·재출정·같은enemyId 재사용에서 이전 프레임을 가져오지 않는다. 정지에서는 표시 시계도 멈추고, 원샷 사망은 같은 실행 문맥에서만 끝까지 표시한다.
- 아트 인터페이스/상태 매핑은 `evidence/INT-077/code/motion-contract.json`에 저장했다. `Delivery/EnemyMotion/<art-id>/<state>/frame-00` 리소스, Sprite single/PPU100, 바닥 피벗은 Unity bottom-left 정규화(소스 top-left는 y반전). 원본 PNG·기존GUID는 보존하고 신규 아트 경로만 등록한다.
- 실제 Rest 회복은 Attack.Completed 뒤 PhaseStarted~NextEvent이며 원거리 발사 후 recoverySeconds, 그 외 enemyRest다. Warning/active/recovery 프레임은 이 모델 구간에 비례 맞춤한다. 아트의800ms/350ms는 메타로 보존하되 실제 공격 경계가 우선하며 판정을 늘리거나 줄이지 않는다. 새프로필ID는 전투 인계까지 확정하지 않는다.

## 검증 계획과 현재 한계

- 기존 단독소유 격리 Unity 또는 INT-077 전용 사본에서 컴파일·실제 Play 캡처, 순찰기→봉인기→감독기와 신규3종 단독/혼합, 예고/발동/피해/흡수/재발송·방 전환·패배 재출정·저장/보상 불변을 검사한다.
- 아트 도착 전 연결 검사와 실제 최종 프레임 검수를 구분한다. 미실행 검증은 성공으로 쓰지 않는다. 공유 Unity/제품 임포트는 카드 위임에 따라 이 대화가 단독 담당하되 우선 격리 환경을 사용한다.

## 확장 중간 기록

- 통합이 신규 `int077-load-clamp`/`int077-pressure-mailer`/`int077-sorting-rotor` 및 전투 인계 수치를 **격리용으로 채택**했다. 이에 한해 Run/Config의 최소 동작 분기를 추가한다. 기존 serialized attack 필드는 추가하지 않고 kind=`lateral`(또는반대방향lateral-right)을 데이터에 지정한다. 이 구간은 damage0·흡수불가·movement 신호만 허용하며 Hurt(0)도 호출하지 않는다. 같은 기존 pattern 순서가 횡이동→200ms정지→별도pulse 예고/1회피해/회복을 구성한다.
- 기존 recoverySeconds 필드가 양수인 공격만 공격별Rest를 쓴다. 기존 dash/pulse의0은 기존Config.enemyRest, 기존 projectile은 기존 recoverySeconds로 동작한다. 새 필드에 의한 기존 저장 해시 변경을 만들지 않는다. 맵/방/해금 데이터는 아직 미변경이다.
- `boundary-result.json` 26검사/exit0: 기존 규칙trace와 확장 전 golden 일치, 프레임 경계/동일시각재표시/Run·Generation 재시작/과거사망snapshot/실제 가드·HP반응 확인. 초기 하네스가0.8배속 실제 명중시간을 놓친 실패와 float400ms 경계 오차는 로그 보존 후 수정·재검증했다.
- `expansion-result.json` 19검사/exit0: 집게기1000ms pulse1회·1500ms회복, 우편기1100ms탄1발·1700ms회복·실제흡수/재발송, 회전기400ms횡이동·200ms정지·900ms예고 뒤pulse1회·1600ms회복·총3850ms를 실제 모델에서 확인. 이동은 체력/콤보 손상0, 기존Definition 없는 config는 byte-equivalent. 기존 이미지를 쓴 **모델 격리 검사**이며 새 적 최종아트/Play/제품배치 완료가 아니다.
- 전투 담당 정적 검토에 따라 absorbed 반응을 현재generation의 실제로보관된 dash owner에만 허용했다. projectile Cancelled는 owner active/recovery 시계를 바꾸지 않는다. 위 우편기 실흡수에서 Rest 초기 본체가 recovery로 남고 PhaseStarted/NextEvent 동일함을 확인했다.
- 순찰기·봉인기·감독기 첫 세트71개PNG/91개클립참조가 격리 임포트검사를 통과했다(`art-import-result.json`). 제품 PNG/GUID는 아직 교체하지 않았고 실제카메라Play 검수 예정이다. 순찰기turn은명시fallback, 봉인기/감독기 미납품lifecycle는미완료로구분한다. 다른 크기의640/1024 canvas와개별바닥pivot/PPU100을manifest대로검증했다.

## 2026-11-22 12시대 격리 재검증

- 최신 `art-import-result.json`: 164PNG / 177클립 참조, exit0. 기존3종과 신규3종 첫 공격, 순찰·봉인·감독·회전기의 납품된 lifecycle, 중립 포구FX3장을 포함한다. 집게기는 다른 적과 달리 top-left pivot250,566을 사용한다. 압송 우편기·집게기의 lifecycle는 아직 미납품이다.
- `native-six-final/result.json`: 실제 Unity Play Mode 150검사 / exit0. 실제 DeliveryView에 실제 모델 상태를 넣어 이미지·피벗·공격별 예고/발동/회복·실제 타격·사망/재시작을 확인했다. red/purple/압송 포구 연결은 좌우 방향과90ms 종료를 검사했다. 제어된 시각 샘플이므로 전체 자연 전투 완주나 단말 검증으로 계산하지 않는다.
- 발견/수정: 아트의 rich lifecycle 메타는 정규화된 catalog-patch를 우선 읽어야 했다(`art-import-rich-clips-schema-failed.log`). 실루엣 설정 검증기가 기존 Delivery/Art 경로만 허용해 새 EnemyMotion 실루엣에서 Play 초기화가 실패했다(`native-echo-prefix-failed.json`). echo.sprites만 새 경로를 추가 허용하고 기존 플레이어/FX 경로 검증은 유지했다. 격리 사본의 오래된 Expansion API 동기화 누락도 보완했다(`native-clone-stale-api-failed.log`). 수정 후 위150검사 통과.
- `main-maps/model-result.json`: 원본·신규 MAIN1-2~1-6 실제 모델 전투/문 이동/완료 영수증/3회 중복확정/재읽기, 세션 정의 고정, 집게기·우편기 첫/반복 예고 안전 방향 **269검사/실패0**. 최초 튜토리얼 완료 참조는 명시 fixture다. UI Play 및 성장 지급 원장 검수와는 별도다.
- 현재 제품 Maps.enabled=false. 신규 방 편성은 격리 검증 중이며 GAME/TASKS 상태를 임의 변경하지 않았다. B 구 저장 호환과 첫 튜토리얼 실제 보상 회귀는 진행 중이다. B 초기 하네스가 구 CODE110 성장 snapshot을 최신 성장 계약으로 읽지 못한 실패는 `b-compat/runtime-result.json`에 남았으며 아직 통과로 보지 않는다.

## 최종 적용 · 2026-11-22

위 중간 기록의 미납품·미실행은 아래 최종 결과로 대체한다. GAME/TASKS/타 역할 인계는 변경하지 않았다. 제품 `EnemyMotion/Maps.json`은 검증 완료 후 enabled=true로 전환했다.

### 제품 연결

- `DeliveryEnemyMotion.cs`, `DeliveryViewEnemyMotion.cs`: 6종 / 64클립의 실제 모션. 모델의 공격 시각을 관찰하며 판정 이벤트를 재생 프레임에서 호출하지 않는다. 모든 납품 lifecycle를 병합했다. 독립 AI가 없는 이동·회전·본체흡수 및 guard0 조건은 `final-audit.json`의 unsupported_or_conditional에 분리했다. 순찰기 turn은 명시 placeholder다.
- `DeliveryViewEnemyLaunchBridge.cs`: 실제 projectile launch 인스턴스에만 90ms 포구→기존 바닥탄 시작점 연결. 실제 탄 좌표·피해/흡수 시각은 유지. 좌우 실제 발사 방향, 빨강/보라 동시 발사, 흡수 즉시 취소, 재발송 시 재생 없음 확인.
- `DeliveryEnemyExpansion.cs`, `DeliveryRun.cs`, `DeliveryAttack.cs`, `DeliveryConfig.cs`, `DeliveryView.cs`: 하역집게기/압송우편기/분류회전기 데이터 매핑, 공격별 회복과 무접촉 횡이동. 구 데이터의 양수 recoverySeconds 및 공통Rest 기본값을 보존했다. 기존 공격 DTO에 새 직렬화 필드는 추가하지 않았다.
- `ChapterStages/ChapterStageDefinition.cs`, `ChapterStageSession.cs`, `ChapterStageProduct.cs`: 신규 출정만 승인 Stage13/15 편성, 기존 세션의 정의/프로필/공격 고정. 1-3 R2는 집게기+보라 유지, 1-5 R3는 우편기+순찰기2 유지. 원본 Stage13/15 파일은 그대로다.
- `RecoveryExpedition/Product/RecoveryProductContent.cs`, `RecoveryProductSession.cs`, `RecoveryProductSettlement.cs`: B 접근P의 근접1곳만 회전기로 교체. 원본 Content는 그대로 두고 version2의 실제 hash를 사용한다. 구 진행/정산자격은 strict legacy로 읽고 명시 처리 후 신규 출정부터 최신 정의를 쓴다. 모르는 hash는 양쪽 검증에서 거부하며 저장을 초기화하지 않는다.
- `DeliveryMailPresentationSettings.cs`와 `MailPresentation.json`: echo 항목만 EnemyMotion 경로를 허용하고 감독기·새 우편기 원본 실루엣을 연결했다. 기존 플레이어/FX 경로 검증 및 기존 echo는 유지했다.
- `Assets/Resources/Delivery/EnemyMotion/`: 실제195PNG와 임포트 meta, Catalog/Expansion/Maps 및 신규 Stage13/15/B 데이터. `product-import.json`, `final-audit.json`에서 소스 SHA, 제품 SHA, pivot/PPU importer meta와 신규 GUID를 대조했다. 기존 타 작업의 PNG/meta를 삭제·재생성하지 않았다.

### 최종 실행 근거

| 근거 | 실제 확인 | 결과 |
|---|---|---|
| `art-import-result.json` | 195PNG / 206클립 프레임 참조, 개별 크기·pivot·PPU | exit0 |
| `main-maps/model-result.json` | 원본/신규 MAIN1-2~1-6 실제 전투·출구·영수증, 세션 고정 | 269 / 실패0 |
| `b-compat/runtime-result.json` | 구 Exploring/Eligible/완료 기록, strict 복구, 신규 회전기 경로 완주·정산·중복0, 성장/챕터 bytes 불변 | 59 / exit0 |
| `main-maps/tutorial-result.json` | 빈 메모리 프로필에서 첫3방 실제 입력·이동·최초 보상, 반복확정/재읽기 추가 저장0 | 59 / exit0 |
| `native-product-final/result.json` | 최종6종 원화, 실제 DeliveryView, 좌우/동시/흡수 포구, 실제 혼합방 진입·예고 | 171 / exit0 |
| `native-absorb-final/result.json` | 순찰기·감독기 실제 돌진 흡수 포즈/기존 원본 실루엣 재발송, 포구 회귀 | 55 / exit0 |
| `native-lifecycle-final/result.json` | 전6종 타격 플래시 뒤 사망 원화·240ms 종료·재시작 | 120 / exit0 |
| `native-maps-repeat-final/result.json` | 실제3혼합방, 같은 공격의 전체 패턴 재시작까지 이동 경로 추가 피해0 | 6 / exit0 |
| `native-confirmed-960/result.json` | 960 자연렌더, 집게기 문구 한줄, 실제 flip false/true 포구 전후 | 73 / exit0 |

검사 수는 서로 겹치는 회귀를 포함하므로 합산하지 않는다. 대표 실제 캡처·결과 링크는 `evidence/INT-077/code/index.html`, 근거 해시는 `final-summary.json`에 있다. 이번 카드의 화면 전반/입력/원장 회귀를 이전 CODE113 등의 성공으로 대체하지 않았다.

### 오류와 수정 기록 보완

- B 초깃값 실패 원인은 계약 변경이 아니라 체크섬 봉투(format/payload/sha256)를 스냅샷으로 직접 넘긴 fixture 오류였다. `DeliveryProgressStore.Read()`로 검증·해제한 정상 payload를 쓰도록 수정했다. `b-compat/fixture-reader-fix.json`에 원인/원본 checksum을 기록했고 제품·기존 fixture는 수정하지 않았다. 최종59검사 통과.
- 초기 포구 ±1 fixture는 player=-2여서 양쪽 모두 왼쪽 발사였다. enemy±3과 actual AttackDirection 부호 검사를 넣어 실제 flip false/true를 재검증했다. 이전 결과에는 scope_correction을 추가하고 최종과 구분했다.
- 강제 `Camera.Render()`가 UI Toolkit HUD를 지운 중간 캡처는 최종 시각 근거에서 제외했다. 자연 프레임 두 장으로 FX 표시/미표시를 비교한 `native-confirmed-960/pixel-difference.json`은 포구→바닥 주변 좁은 영역만 변하며 실제 좌우 반전을 확인했다.
- Unity Editor SearchDatabase의 시작 인덱싱 예외가 일부 clone 로그에 있다. 제품 스크립트 예외로 분류하지 않으며 전체 Console 오류0을 주장하지 않는다. 최종 Play 하네스는 끝까지 실행해 각 exit0/실측을 기록했다.

### 범위와 다음 확인

- 실제 캡처는 격리 Editor Play에서 실제 Run/DeliveryView를 쓴다. 혼합방은 합법 선행 전투·정산·문 이동을 통과한 세션의 Run/환경을 표시한 진단 fixture이며, 화면 상단 목표는 fixture 기본 문구다. 전체 제품 메뉴/HUD 콜백을 끝까지 조작한 증거로 계산하지 않는다. 전체 MAIN/B 완료·보상은 별도 실제 모델/메모리 원장 검사로 구분했다.
- 물리 단말, OS 강제 종료의 파일 내구성, Android APK·배포는 미실행이다. 기존 저장은 건드리지 않았고 자동화도 생성·재개하지 않았다.
- 사용자 판단: 신규3종 ID/수치/배치는 전달된 통합 확정 범위다. 실제 아트 채택은 아트 담당 납품과 검수에 근거하며 사용자의 미표명 취향/동기를 추측하지 않았다. AI가 재생 코드·어댑터·격리 검수를 작성/실행했다.
- 통합에 요청: 본 인계와 실제 캡처를 대조해 카드 상태를 갱신하고 ArtLibrary 공용 목록·INT-077 보고서를 마무리해 주세요. 사용자가 직접 확인할 항목은 최종 게임에서 새3종 크기·예고 가독성·손 조작 체감이다.
