# CODE-093 봉인 해제전 C 게임 화면 검수 연결

## 결과·기준

- 콘텐츠제작 Codex, 2026-11-20 KST. [작업 카드](../tasks/CODE-093.md)에 대한 **통합 대기** 요청. `DeliveryView.cs`와 신규 파일 작성권을 반환한다. 추가 제품 연결은 별도 배정을 기다린다.
- 기준 `D:/StealTheMove`, `develop`, HEAD `587bd3eccf48a95ee826664cc9880160c06860ba` 위 기존 미커밋 변경을 보존했다. 기존 View의 배정된 진입/생명주기만 연결하고, 기존 피격/환경/회수봉 모듈·FirstRoom/LemMotion·타이틀·씬·원장은 수정하지 않았다.
- C의 기존 `DeliverySealChallenge`를 **실제 DeliveryView의 카메라·캐릭터·입력·배경·피격 HUD**로 연결했다. CODE-090 평면 EditorWindow를 게임 화면으로 간주한 결과가 아니다. 실제 제품 런타임 자산을 복제한 격리 프로젝트의 빈 검수 씬에서 실행했다.
- 제품 출정 등록·등급 해금·실 사용자 저장·제품 지급은 미연결이다. 공유 Editor/MCP·APK는 사용하지 않았다.

## 변경 파일

| 경로 | 변경/용도 |
| --- | --- |
| `Huntbound/Assets/Scripts/Delivery/DeliveryView.cs` | C 선택 인자/초기화, 입력·갱신·렌더/재시작/종료 연결, C 종료 때 피격 표시 유지 조건. 기존 활동은 C가 null일 때 원래 경로 사용 |
| 신규 `Huntbound/Assets/Scripts/Delivery/DeliveryViewSealChallenge.cs` 및 `.meta` | Editor 전용 검수 진입, C 입력 토큰·세션, 실제 피해 이벤트 전달, 준비/완료 안내·피격 종료 대기 |
| 신규 `Huntbound/Assets/Editor/Delivery/SealGamePreview/DeliverySealGamePreviewEntry.cs`, `DeliverySealGameViewVerify.cs`, `Catalog.json` 및 메타 | 검수 메뉴/현재 설정 로더·전용 TEST 수치/문구·실제 Play 검증 |
| `evidence/CODE-093/Prepare.ps1`, `Run-Play.ps1`, `Open-Preview.ps1` | 제품 런타임 복제·자동 검수·개발자 진입 |
| `evidence/CODE-093/DeliveryView.before.cs.txt`, `DeliveryView-hooks.patch` | 기존 미커밋 View를 보존한 변경 전 사본과 이번 연결부 diff |
| `evidence/CODE-093/protected-before.json`, `final-verification.json` | 기존 읽기 전용 파일 불변·실제 검증 사본/원본 SHA256 일치 |
| `evidence/CODE-093/play-final-v3.log`, `result.json`, `events.txt`, `exit.json`, PNG10개 | 최종 실행·렌더 증거 |

새 런타임 공개 진입 `DeliveryView.OpenSealChallengeVerification(owner, definition, settings)`은 `UNITY_EDITOR`에서만 있으며 정확히 `evidence/CODE-093/Huntbound` 프로젝트를 요구한다. TEST 정의/텍스트는 새 Editor 카탈로그에서 제공하며 제품 Resources에 C 출정/보상을 등록하지 않았다. 기존 public 시작 메서드의 호출 형식은 유지했다.

## 연결에서 해결한 경계

기존 C 코디네이터는 승리 직후 실제 Run을 닫아 피해 기록을 지운다. 이를 그대로 갱신에 연결하면 마지막 피해 숫자/섬광이 사라진다. 기존 C 모델과 피격 모듈을 수정하지 않고 다음 순서로 연결했다.

1. 현재 C Run의 `EnemyDamaged`에서 기존 `SyncHitFeedback()`을 호출해 **실제 피해 사건을 닫히기 전에** 기존 HUD에 전달한다. C에서만 이 이벤트 전달이 피해 처리 안에서 일어날 수 있다.
2. C가 닫은 승리 Run을 보유하는 준비/최종 자격 동안 공통 연결부의 피격 동기화가 캐시를 즉시 지우지 않게 한다. 기존 숫자·섬광과 기존 피격 시계의 수명 처리는 재사용한다.
3. 숫자/섬광이 남아 있으면 준비 진행을 기다리고 입력을 열지 않는다. 표시가 끝나면 남은 준비 시간이 진행된다. 최종 확인 버튼도 마지막 타격 표시 뒤에 연다. 자격은 실제 모델 승리에서 생기며 지급으로 바꾸지 않는다.
4. 다음 Run으로 바뀌면 현재 config·순찰/감독기 그림·걷기 추적·입력 토큰/포인터를 갱신한다. HP/보관의 결정은 기존 C 모델이 맡는다. 재시작/종료에서는 C 구독과 입력/피격 표시를 정리한다.

독립적인 전투/피해/성장 규칙을 복제하지 않았다. 기존 모델의 준비 상태가 생성되는 마지막 승리 Tick의 잔여 시간 처리는 유지하고, 그 이후 표시가 남은 동안 준비 Tick을 보류한다.

## 실행 방법·시험 조건

- 저장소 루트에서 `./evidence/CODE-093/Prepare.ps1` 후 `./evidence/CODE-093/Run-Play.ps1 -LogName review.log`를 실행한다. 원본 Assets/메타·프로젝트 설정을 복제하고 clone에서만 원래 Editor 검증 코드와 MCP 연결 패키지를 제외한다. 원본 패키지/설정은 미수정이다.
- 직접 여는 방법은 `./evidence/CODE-093/Open-Preview.ps1` 또는 **격리 프로젝트**의 `Tools > Delivery > C game-view isolated verification`다. 빈 씬에서 Play를 시작하고 기존 UIDocument/View를 연다. Game View에 포커스를 주며, 기존 키는 **J 공격·Space 회피·K 흡수/재발송**이다. 기존 스틱/포인터 버튼도 사용한다. CODE-090의 별도 창 키 배치와 다르다.
- 수동 메뉴/OS 키 완주는 이번 회차에 실행하지 않았다. 자동 검수는 같은 View 생성 경로를 사용한 실제 Play + 합성 UI 포인터/NavigationSubmit 입력이다. 렌더는 카메라와 UIDocument가 공유하는1280×720 RenderTexture에서 PNG로 확인했다. 데스크톱 임의 영역 캡처가 아니다.
- `Catalog.json`의 TEST 적은 R1 HP36·R2 HP48·가드0·AI 대기2.5초·준비3초·근접 시작이다. 플레이어/공격/애니메이션/카메라/범위는 준비 시점의 현재 `FirstRoom`을 읽고, R2는 기존 Supervisor 설정을 적용한다. 첫 데이터/회수봉을 검수 때문에 덮어쓰지 않는다.
- 현재 standalone 배경인 **제빵소 골목**을 두 라운드에서 같은 전장으로 재사용했다. C 전용 창고 배경이나 새로운 맵을 제작/등록한 것이 아니다. 정식72/96 난도 검증도 아니다.

## 실제 검증

Unity6000.4.7f1, 전용 `evidence/CODE-093/Huntbound`, 실제 MonoBehaviour Update/Play와 기존 렌더·입력·HUD를 사용했다. 종료 상태/적 HP/피격을 주입하지 않았다. **최종44회 assertion 통과(반복 버튼 가용성 검사 포함), 프로세스32736 종료0**, frame1→49233이다.

| 항목 | 실제 결과·증거 |
| --- | --- |
| 실제 렌더 | 60도 카메라, 기존 렘/회수봉 공격 프레임 일치, 기존 제빵소 환경. `c-entry.png`, `actual-hit-hud.png`, `supervisor-entry-held.png` |
| 자연 피격/흡수/두 라운드 | 자연 공격으로 HP64, 실제 흡수한 보관 source ID3과 HP64가 R2로 유지. 실제 기본 HP피해60·재발송24, 기존 HUD 피해 사건 전달6회. `result.json`, `events.txt` |
| 피격 표시 | 피해 숫자 최대2·섬광 최대1·적 HP 바 최대1. 마지막 숫자/섬광 동안 준비가 진행하지 않음. `terminal-hit-before-preparation.png`, `actual-hit-hud.png` |
| 준비/명시 완료 | 준비 안내가 실제 표시되고 HP/미사용 봉투 유지가 읽힘. 완료 확인 후 안내가 완료로 바뀌고 확인 버튼이 사라짐. `c-preparation-countdown.png`, `c-completed.png` |
| 실패/재시작 | 무입력 자연 공격으로 HP0/Failed, 재시작 시 새 runId·R1·HP100·빈 보관 확인. `c-failed.png`, `events.txt` |
| C의 저장 경계 | C 동안 성장/컨텍스트/구 진행 전용 메모리 spy의 추가 쓰기0. 이후 회귀도 실 사용자 저장소 대신 이 전용 spy 사용 |
| 기존 진입 회귀 | 기존 단독 첫 방, 실제 제빵소 첫 배달 진입(전용 성장 store), 기존 `OpenWarehouse` 진입/카메라 통과. `regression-first-room.png`, `regression-bakery.png`, `regression-warehouse.png`. 각 본선 전체 완주는 아님 |
| 보존/검증 사본 | 기존 피격/환경/회수봉 등 읽기 전용 소스와 FirstRoom/LemMotion이 작업 전 해시와 일치. 수정/신규 파일도 최종 clone과 일치. `final-verification.json` |

최종 PNG의 피해 표시·준비·감독기 진입·완료·창고 입구를 직접 열어 확인했다. 제품 화면과 같은 렌더러를 사용했다는 확인이며 실제 사람 플레이·모바일 터치·20:9·실기기·APK/배포 성공을 뜻하지 않는다. 제품/해금/지급은 실행하지 않았다.

## 수정 과정·한계

- Codex가 신규 partial/Editor 카탈로그·검수기·허용된 View 연결부·기록을 작성하고 실행했다. 세부 모델 식별자는 미확인이다. 사용자의 채택 이유나 수동 플레이를 추정하지 않았다. Unity UI Toolkit/CLI의 격리 Play 절차를 적용했다.
- v1의41회 assertion과 첫 화면 확인 후, 준비 안내가 기존 첫 배달의 비전투 표시 조건에 가려지는 것을 발견했다. 공통 안내 모듈은 유지하고 C 전용 렌더에서 안내를 보이게 했다. 개발 검수 닫기 버튼도 제품의 ‘타이틀’ 대신 ‘검수 닫기’로 구분했다. v2의43회 검사와 준비 화면에서 재확인했다.
- v1/v2의 `c-completed.png`는 확인 동작 직후라 이전 렌더 프레임(최종 자격)을 담았다. 최종 검수기는 실제 완료 안내와 버튼 제거가 반영된 뒤 네 갱신을 기다려 캡처한다. v1/v2 이미지를 완료 표시의 증거로 사용하지 않는다. 최종 `c-completed.png`는 완료 안내/버튼 제거를 확인했다. 버전별 로그/결과/이미지는 `v1/`, `v2/`와 `play-v1.log`, `play-v2.log`에 보존했다.
- Python 실행 별칭 접근이 불가해 준비 도구는 PowerShell로 작성했다. Unity CLI 업데이트 조회도 CDN DNS 실패여서 설치된 지정 Editor를 사용했다.
- 로그에 기존 Unity Search 초기화 `ArgumentOutOfRangeException`, 빈 검수 씬의 오디오 리스너 없음 경고 등이 남아 있다. 컴파일·게임 흐름·렌더는 통과했으나 Editor 전체 무오류나 소리 청취 성공은 주장하지 않는다. 실제 오디오·휴대폰 입력/화면·정식 난도·전체 회수봉 모션/가림/도달 회귀는 미검증이다.
- 검수 메뉴 자체의 OS 조작/네이티브 Game View 완주는 미실행이다. 자동 검사에서 직접 같은 owner/카탈로그/View API를 사용했다. 회귀의 제빵소/창고도 입장·현재 설정·HUD/카메라 수준이며 정산/성장 전체 회귀가 아니다.

## 통합 요청·다음 우선순위

통합 담당은 `DeliveryView-hooks.patch`와 신규 partial을 검토하고 공유 View 작성권 인수 및 카드 상태를 판단한다. GAME/TASKS·타 작업 문서는 변경하지 않았다. 이번 진입을 제품 타이틀/출정 목록이나 제품 보상 원장에 등록하지 않는다. 이후 실제 C 지역/정식 난도·완료 연출·전용 씬 오디오·모바일 입력/배율·제품 정산 연결은 별도 배정한다. 검수 완료는 TEST 메모리 결과이며 제품 지급 영수증이 아니다.
