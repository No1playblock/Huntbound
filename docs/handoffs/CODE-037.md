# CODE-037 렘 중심 카메라와 걷기

## 결과와 반환

- 2026-11-19 KST, 코딩대화 Codex. 기준은 `D:/StealTheMove`, `develop` / `587bd3eccf48a95ee826664cc9880160c06860ba` 위 최신 작업본이다. [카드](../tasks/CODE-037.md), [INT-045](INT-045.md), [ART-054](ART-054.md)와 코드/RPG·AI 검증 지침을 적용했다. 사용자가 직접 테스트 뒤 요청한 **렘만 추적하는 카메라와 걷기**를 구현했다. 요청 상태는 **통합 대기**다.
- CODE-036 인계를 먼저 확정한 뒤 이 카드로 이어갔다. **아래 여섯 파일의 작성권을 통합에 반환하며 활성 편집은 없다.** 공유 Editor/씬·아트 원본·기등록 걷기 PNG/meta·GAME/TASKS는 수정하지 않았다. CODE-036 접촉 효과와 CODE-035 재시작 입력 취소를 유지했다.
- 최신 판에서 규칙 **327 PASS**, Play **1,931 PASS**, 최종 실행 모두 종료0이다. 이 수치는 합성 입력·명시한 fixture 검사 수이며 물리 입력/사용자 승인 수가 아니다. 걷기 연결과 카메라 불변식은 확인했고, 아래의 지도 차폐 및 발 미끄러짐/외형 판단은 남긴다.

## 구현

카메라 위치는 모든 방·전투 상태에서 `Ground(Run.PlayerPosition) + Vector3.up - Quaternion.Euler(cameraPitch,0,0) * Vector3.forward * cameraDistance`다. 기존 피치38도·오프셋·FOV를 유지한다. 적 위치/생존 수를 섞던 분기와 `combatCameraGroupWeight` 필드/JSON 항목을 제거했다. INT-045의 가중치0 선적용 결과를 코드에서 고정한 것이다.

걷기는 `walk.sprites/starts/duration/minimumDistance`를 읽는다.8장·각80ms·전체640ms, 최소 실제 변위0.00001이다. 실제 관찰 지상 거리의 누적값을 `Run.Config.speed`로 나누어 루프 위상을 계산하므로 정상 속도3에서는1.92단위 이동이 한 주기다. 입력만 존재하거나 벽에서 실제 변위가0이면 대기한다. 같은 시각의 반복 Render는 위상을 진행/초기화하지 않는다.

정지·새 Run/문 도착·시간 되감기·재시작에서 위상을 초기화한다. 공격·회피·흡수·재발송은 기존 자세가 우선이다. 상위 상태 종료 직후의 강제 이동을 걷기로 오인하지 않도록 첫 복귀 관찰은 정리하고, 다음 실제 걷기 구간부터 재생한다. 좌향은 기존 `flipX` 한 번만 사용하고 추가 발 오프셋/상하 bob/월드 보폭은 넣지 않았다. 그림자·지면 위치·공격 판정은 그대로다.

## 수정 파일

| 파일 (`Huntbound/Assets/` 기준) | 변경 |
|---|---|
| `Scripts/Delivery/DeliveryView.cs` | 적 중심 카메라 제거, 걷기8장 사전 로드·실제 변위/위상 관찰·우선순위 선택과 재시작 초기화. CODE-036 효과 로직 유지. |
| `Scripts/Delivery/DeliveryConfig.cs` | 데이터 기반 `DeliveryWalkClip`·검증·루프 프레임 선택. |
| `Scripts/Delivery/DeliveryWarehouseSession.cs` | 사용하지 않는 적 중심 카메라 가중치와 검증 제거. 보급/조우/전투 안내 유지. |
| `Resources/Delivery/FirstRoom.json` | 걷기8참조·80ms 시작 시각·640ms 길이·실제 변위 문턱만 추가. 기존 접촉 효과/전투 수치 유지. |
| `Resources/Delivery/WarehouseEncounters.json` | INT-045에서0이 된 가중치 항목만 제거. 조우·안내·문 표시·보급 데이터 유지. |
| `Editor/Delivery/DeliverySealingPlayVerify.cs` | 선반 적 중심 구도 기대 대신 렘 기준점/피치/고정 오프셋 검사.16:9/20:9과 실제 경로 매 Step을 확인. |

[수정 전 파일](../../evidence/CODE-037/before/)·[diff](../../evidence/CODE-037/changes.patch)·[현재/격리본 파일·meta12건 해시](../../evidence/CODE-037/verified-files.json)를 보존했다. 기등록 걷기8PNG는 [원본/manifest/Resources 해시8건](../../evidence/CODE-037/walk-assets.json)이 모두 일치한다.640캔버스·PPU100·피벗(299,74)/정규화(.4671875,.115625)·기존 스케일0.3을 그대로 사용했다. [contracts.json](../../evidence/CODE-037/contracts.json)은 기존 FirstRoom 데이터와 카메라 항목 외 Warehouse 데이터가 그대로임을 대조한다.

## 수정 전 재현

CODE-036 완료 소스와 INT-045의 가중치0·기등록 걷기 자산을 새 격리본으로 복사했다. [before-play.log](../../evidence/CODE-037/before-play.log) **8 PASS·종료0**, [관찰기](../../evidence/CODE-037/Code037BeforePlay.cs).

- 실제 Tick으로 지상 위치를 움직여도 [우향](../../evidence/CODE-037/before-play/right-moving-idle-before.png)·좌향 모두 대기 Sprite를 유지했다.
- 기존 가중치0에서는 이미 렘 기준 카메라가 맞았다. **격리 fixture에서만** 남아 있던 필드를0.6으로 되돌리면 [적 중심 이동](../../evidence/CODE-037/before-play/warehouse-legacy-weight06-fixture.png)이 재현됐다. 이 화면을 최신 실제 프로젝트의0 설정 화면으로 오인하지 않는다. 실제 프로젝트 JSON을0.6으로 되돌리지 않았다.

## 최종 실행 검증

Unity **6000.4.7f1**, `D:/StealTheMove/evidence/CODE-037/Huntbound`에서 실행했다. `DELIVERY_PLAY_EVIDENCE`는 각 CODE-037 하위 폴더로 지정했고 이전 증거를 덮어쓰지 않았다. [종료 기록](../../evidence/CODE-037/verification-exits.txt).

| 검사 | 실제 결과 |
|---|---|
| `Code037WalkingPlay.Run` | **1,465 PASS**, [walking-play.log](../../evidence/CODE-037/walking-play.log).8장/8→1·누적 거리 위상·반복 Render·정지·부분/완전 벽 충돌·미세 변위·좌우/상하·속도 설정·Run교체/되감기/재시작·공격/회피/흡수/재발송 우선/복귀·CODE-036 효과 보존·16:9/20:9 카메라·실제 입구↔분기점 왕복/상부 진입. |
| 첫 배달 회귀 | **112 PASS**, [first-delivery.log](../../evidence/CODE-037/first-delivery.log). |
| 창고 회귀 | **162 PASS**, [warehouse.log](../../evidence/CODE-037/warehouse.log). 기존 방/보급/패배/새 출정·지도·문/전투 안내 유지. |
| 봉인기/카메라 경로 | **48 PASS + 카메라 샘플4,713회**, [sealer.log](../../evidence/CODE-037/sealer.log). 실제 상부 전투·이동/처치·문 전이·재방문에서 매 Step 카메라 불변식 확인. 선반16:9/20:9 확인. |
| 보스 회귀 | **62 PASS**, [boss.log](../../evidence/CODE-037/boss.log). 기존 준비 자세·양 공략·제압/완료 유지. |
| CODE-036 접촉 재검증 | **63 PASS**, [contacts.log](../../evidence/CODE-037/contacts.log). 현재 순찰기 좌우/근거리/외곽·가드·335ms·80ms·빗나감/취소·다중·빨강/보라·마지막제압 표시 유지. C07 물리 접촉 통과와 구분. |
| CODE-035 재시작 입력 재검증 | **19 PASS**, [pointers.log](../../evidence/CODE-037/pointers.log). 두 합성 touch 포인터·정상 Update에서 이전 입력 취소/새 입력·특수 캡처 유지. |
| 기존 규칙/접촉 규칙 | **166+54+107 =327 PASS**, [rules.log](../../evidence/CODE-037/rules.log). |

Play 합계1,931이며 전부 종료0이다. 일반 명령은 `Unity.exe -batchmode -force-d3d11 -projectPath <위 격리본> -executeMethod <표의 메서드> -logFile <CODE-037 전용 로그>`다. 규칙만 `-nographics -quit`을 썼다. [걷기 전용 검사](../../evidence/CODE-037/Code037WalkingPlay.cs)는 하위 코딩 담당 초안을 부모가 실행·보완한 것이며 원본 Editor에 추가하지 않았다. 접촉/포인터 전용 검사는 이전 작업에서 이름·증거 경로를 현재 작업에 맞춘 격리 사본이다.

첫 전용 검사는 `heightBaked=true`인 기존 공중제비에도 transform.y>0을 요구해 실패했다. [초기 fixture 로그](../../evidence/CODE-037/walking-before-baked-height-fixture-fix.log)를 보존하고 실제 pose Sprite·그림 내 높이 정책을 비교하도록 **검사만** 수정했다. 제품의 흡수 동작은 바꾸지 않았으며 최종1,465검사로 재확인했다.

## 화면과 확인 수준

직접 연 [우향 걷기](../../evidence/CODE-037/walking/right-walk-frame-02.png)·[좌향 걷기](../../evidence/CODE-037/walking/left-walking-frame-02.png)·[20:9 실제 상부 진입](../../evidence/CODE-037/walking/warehouse-upper-walking-20x9.png)에서 보행 자세·동일 지면 피벗·좌우 반전·렘 기준 화면을 확인했다.8개의 실제 렌더 프레임과 대기/벽/우선 자세 캡처는 walking 폴더에 있다.

전용 검사에는 reflection으로 Run을 바꾼 **탐험/보스 프로필·적 이동/사망 표시 fixture**가 있다. 해당 적 사망을 실제 공략 제압으로 주장하지 않는다. 별도 실제 창고·보스·봉인기 경로는 모델 방향/delta·게임 입력으로 실행했다. 모두 합성 입력이며 물리 방향키·터치/손 조작 완주를 대신하지 않는다. 현재 최하단 발 피벗 일치와 지지발의 월드 미끄러짐/체감 승인은 구분한다. ART-054에 기록된 모자 높이·가방/발 볼륨 차이는 원본 그대로이며 추가 왜곡/bob으로 보정하지 않았다.

## 범위 밖 개선 요청과 남은 한계

**고정 카메라에서 지도 차폐는 남아 있다.** 직접 연 [선반16:9](../../evidence/CODE-037/sealer/shelf-two-independent-projectiles.png)·[20:9](../../evidence/CODE-037/sealer/shelf-player-camera-20x9.png)에서 오른쪽 봉인기 몸체와 빨간 사선 일부가 우하단 미니맵 뒤에 가려진다. 기호는 보이지만 적 전체/사선 전체가 비중첩이라고 보고하지 않는다. 재현은 상부→선반에서 왼쪽 도착 위치를 유지한 채 두 봉인기가 사격하는 시점이다.

기존의 '선반 두 몸체를 모두 지도 밖에 넣는 적 중심 구도' 검사는 사용자 카메라 요구에 맞게 교체했다. 새48검사는 **렘 카메라 불변식·두 기의 등록·실탄/피해 경로**를 검사하며, 적 전체의 화면 내/지도 비중첩을 보증하지 않는다. 렘 고정 기준을 유지한 채 UI 담당에게 `DeliveryViewWarehouse.cs`·`Warehouse.uss`의 전투 중 지도 차폐 개선을 별도 카드로 배정할 것을 요청한다. 이 두 파일은 CODE-037 범위 밖이어서 수정하지 않았다.

Android·물리 멀티터치·지지발 미끄러짐/실시간 루프 감각의 사용자 승인·모든 화면/안전영역·저사양 성능·영구 저장·APK는 미검증이다. 기존 Unity Search/라이선싱 진단이 로그에 있어 콘솔 무오류라고 보고하지 않는다. 다음 우선순위는 사용자의 최신 판 카메라/걷기 체감 확인과 지도 차폐의 독립 UI 개선이다. GAME/TASKS 상태 판정과 최종 외형/조작감 승인은 통합/사용자에게 남긴다.
