# 재발송 실루엣 고정·1.3초 유지 — 코딩 인계

2026-11-23 · 요청 상태: 통합 검토 대기. 사용자의 전투 창구 직접 지시를 받아 수동 구현했다. 실제 기준은 `D:/StealTheMove/Huntbound`, develop의 기존 dirty 작업 디렉터리다. GAME/TASKS/타 작업 카드·문서는 수정하지 않았다. 통합 담당에게 소유 범위와 작업 ID 배정을 요청했으며 기술형 이름으로 인계한다.

## 문제와 사용자 판단

사용자는 원 공격자 실루엣이 너무 짧게 보인다며 재발송 순간 렘 뒤에 생성된 월드 위치/방향/크기로 고정하고, 이후 렘의 동작과 분리해 약1.3초 유지하라고 요청했다. 새 그림이나 피해·쿨다운 변경은 요청하지 않았다.

확인된 원인: 기존 `RenderMailEcho`가 Resending 본체 분기 안에서만 호출되고 매 Render마다 `Run.PlayerPosition`·현재 카메라/flip으로 재배치됐다. 데이터 duration125ms, 마지막 alpha0 phase도125ms였다. duration만 늘려서는 모션 종료와 위치 추종 문제를 해결할 수 없었다. 수정 전 격리 Play14검사로 실제50ms 동안 잔상이 이동하고200ms/1.29초에는 사라짐을 재현했다. 이는 성공 기능14검사가 아니라 **결함 재현**이다.

## 실제 적용3파일

| 파일 | 변경 |
|---|---|
| `Huntbound/Assets/Scripts/Delivery/DeliveryViewMailPresentation.cs` | 발사마다 `MailEchoInstance` 생성. launch.Position/Direction, 당시 카메라rotation, playerScale·echo.scale, ground sorting을 한 번만 적용. world 직속이라 actor SortingGroup에 묶이지 않는다. Render는 각 인스턴스의 Run.Time-age에 따라 sprite/alpha/만료만 처리한다. 기존 본체 종료·회피·공격·LastLaunch 변경과 분리. 이전 인스턴스를 재활용해 새 위치로 옮기지 않는다. Reset/Dispose에서 전부 해제하며 파괴된 outgoing renderer도 null-safe 처리. |
| `Huntbound/Assets/Resources/Delivery/MailPresentation.json` | 순찰/봉인/감독/압송4종 duration1.3. alpha 시작0/0.05/0.15/1.2/1.3초, alpha0.15/0.35/0.5/0.3/0. 끝 전까지 투명해지지 않는다. 원본 sourceSilhouetteId·sprite·offsetLocal·scale는 그대로. |
| `Huntbound/Assets/Scripts/Delivery/DeliveryView.cs` | 기존 OnDestroy 첫줄 `DisposeMailPresentation();` 추가만 수행해 Close 없이 직접 파괴할 때도 이벤트 구독과 잔상 목록을 정리한다. INT090 입력/Update/환경 블록과 기존 dirty 변경은 유지. 이 한줄 소유 경계를 통합에 전달했다. |

3파일의 기존 meta는 동일하다. 전후 source/meta는 `evidence/mail-echo-fixed/before-source/`, 현재제품/실검수 clone 일치는 `source-protection.json`에 기록했다. 전투 모델·보상·장착·원장·피해·흡수/재발송 타이밍·쿨다운과 기존 성공음 후킹은 수정하지 않았다.

## 실제 검증과 근거

- 전용 `evidence/CODE-113/Huntbound` Unity6000.4.7f1,1920×1080 실제 Play. 공유 Unity와 실사용자 저장 미사용. 등록된 실제 공격을 흡수해 실제 재발송하며 메모리 원장5종을 override했다. 검수의 높은 HP는 전투 종료에 의한 기존 정리가 수명 검사를 끊지 않도록 한 fixture이며 제품 밸런스를 바꾸지 않았다.
- **수정 후252검사 exit0**: 네 종류 sourceSilhouetteId/원래 pose 유지, 이동·좌우반전·회피·기본공격 후 월드 position/rotation/lossyScale/flip 불변.1.29초 visible/1.3초 제거. 적의 실제 별도 발사로 LastLaunch가 바뀌어도 유지. 짧은 연속 실제 재발송2개가 각각 독립 인스턴스·만료시각 유지. 실제 pause/resume 버튼으로 Run.Time 정지/재개. 같은 Run의 새 generation·Run교체/Bind·Close·Close 없이 직접 Object.Destroy에서 정리. 파괴한 View는 옛 Run의 AttackLaunched 구독 대상0, 후속 실제 적발사에서 재생성·예외0. 원장5종 불변.
- 결과 `evidence/mail-echo-fixed/play/result.json`, 로그 `play.log`, 실제1920 PNG20장·transform JSON. root가 수정 전 이동추종 및 수정 후 순찰/압송1.29·중첩 원본 PNG를 직접 열었다. 생성 시안이 아니다.
- 정적35검사 실패0: `static-review.json/md`. 데이터의 비echo 필드/소리 후킹 불변,3meta 및 OnDestroy1줄 외 host 보존, 반복Dispose의 null/empty 안전성.
- 기존 흡수·재발송 효과음 회귀도 별도 `MailboxAudioPlay.Run` **84검사 exit0**으로 재실행했다. 최종결과는 `audio-regression-result.json`/`audio-regression.log`에 별도 보존했다. 성공 C4/A2 제출, 실패·연타·재연결·재시작/퇴역Run 중복0과 메모리 원장5종 불변을 확인했다. 실제청취와 PlayOneShot 제출은 구분한다.

첫 최종 검수는 적 공격 준비 직후 시간 진행 없이 LastLaunch를 검사해25검사 뒤 중단됐다. 제품은 변경하지 않고 검수기에1ms 실제 Tick을 추가해 실제 탄 발사를 기다린 뒤252검사로 통과했다. 실패는 `rejected-first-launch-probe/`와 같은 이름log에 보존했다. 컴파일 요청 단계의 로그 갱신이 늦어 종료/재실행을 검토했으나 대상 프로세스가 이미 정상 종료돼 소유권 guard에서 중단했고 **kill·재실행은 수행하지 않았다**.

## 경계와 미검증

수명은 기존 Run.Time 표시 정책으로 동작하며 일시정지 중 흐르지 않는다. 승리·패배·기존 MailPresentationBlocked 화면에서는 원래 정책대로1.3초 전이라도 정리한다. 자연 플레이의 문 통과는 미실행이며 실제 방 전환에서 사용하는 Run교체/Bind 경계를 검사했다. 모바일 물리입력/Android/APK/배포/스피커청취는 미검증이다. 새 자동화 없음.

대표 결과: `docs/reports/mail-echo-fixed.html`. 통합 담당이 실제 적용·한계와 증거를 검토하고 작업표의 최종 상태를 기록해 달라.

## 사용자 검토 후 0.9초 조정 (2026-11-23)

사용자가 직접1.3초는 길다고 확인하고0.9초를 선택했다. 현재 제품 `MailPresentation.json`의4종 echo duration은0.9, starts는0/0.05/0.15/0.8/0.9초다. 이전1.3초 검증은 역사 기록이며 현재값과 구분한다. 위치고정·독립수명 C#은 수정하지 않았고 sourceID·sprite·offset·scale·alpha배열·meta·판정·원장도 유지했다.

후속 증거는 `evidence/mail-echo-09/`와 `docs/reports/mail-echo-09.html`에 따로 보존한다. 변경 전1.3 JSON과 meta도 같은 폴더에 남겼다. 새로운 Play는0.89/0.9 경계로 검사하며 실제 실행 판정은 그 폴더의 `play/result.json`을 기준으로 한다. 기존252/84 결과를 후속값의 재실행으로 자동 승계하지 않는다.

후속 실제 실행 완료: Unity6000.4.7f1 전용 CODE113,1920×1080 **252검사 exit0**. 네 종류0.89초 visible/0.9초 종료, 고정위치·동작분리·중첩·pause·Run교체·직접파괴·원장불변을 새값으로 재확인했다. `change-check.json`에서 duration/starts 외 설정과meta불변 및 실제검수clone과제품JSON해시일치를 확인했다. 효과음84 전체는 이 데이터 조정 뒤 재실행하지 않았으며 이전 회귀기록과 구분한다.
