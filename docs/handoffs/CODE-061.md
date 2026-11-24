# CODE-061 적 HP 바·실제 피해 숫자·명중 플래시·로컬 감속

## 결과와 기준

- 코딩대화 Codex, 2026-11-20 KST. 요청 상태 **통합 대기**.
- 기준 `D:/StealTheMove`, `develop`, `587bd3eccf48a95ee826664cc9880160c06860ba` 위 최신 미커밋 결합판. 카드·GAME/TASKS·코딩/RPG 전투 지침·AI_VERIFICATION_GUIDE와 현행 Run/View·VOICE-003 인계를 읽었다.
- 기존 피해 계산/전투 수치를 유지하고 실제 변화 이벤트를 추가했다. 적별 실제 HP/최대 HP 바, 실제 감소량 숫자, 알파 보존 순간 흰 실루엣, 짧은 로컬 감속을 연결했다. 가드만 감소하면 숫자는 없고 플래시/감속만 발생한다. 미스/실제 변화0은 효과를 만들지 않는다.
- 작업표에서 VOICE-003 파일·음향 분석 인수를 확인한 뒤 신규 Resource WAV로 복제해 명중음 슬롯에 연결했다. 실제 HP 피해가 적용된 기본1/2타 및 재발송의 `(Kind,AttackId)`마다 한 번 요청하며 같은 타의 여러 적에 중첩 재생하지 않는다.
- 타이틀·정산/저장·3방 구성·아트 원본·씬은 수정하지 않았다. 공유 에디터/APK 작업 없음. 자동화 일시중지는 유지한다.

## 변경 파일과 설정

기존2파일과 신규7쌍(메타 포함14파일), 제품 총16파일이다.

| 경로 | 용도 |
|---|---|
| `Huntbound/Assets/Scripts/Delivery/DeliveryRun.cs` | 실제 HP/가드 변화 직후 이벤트·읽기 전용 이력, Spawn 시 최대 HP 고정, 세션 경계 정리. 기존 Damage/ContactHits 규칙 유지 |
| 같은 폴더 `DeliveryDamageHit.cs`, `.meta` | 불변 피해 스냅샷: Id/Generation/EnemyId/AttackId/Step/Kind/시각/위치/HP·Guard 전후/실제 감소량 |
| 같은 폴더 `DeliveryView.cs` | 피격 표시 생성/렌더·수명 정리와 로컬 시뮬레이션 델타 연결 |
| 같은 폴더 `DeliveryViewHitFeedback.cs`, `.meta` | HP 바·숫자·흰 플래시·명중 AudioSource, Run/세대/이벤트 ID 중복 방지와 승리 막타 보존 |
| 같은 폴더 `DeliveryHitFeedbackSettings.cs`, `.meta` | 표시/소리 설정 로드와 별도 실시간 피드백 시계·감속 구간 적분 |
| `Huntbound/Assets/Resources/Delivery/HitFeedback.json`, `.uss`, `.meta` 각각 | 위치/크기/수명/감속/소리 리소스·볼륨 데이터와 표시 스타일 |
| 같은 폴더 `HitFlash.shader`, `.meta` | 기존 Sprite 알파만 흰색으로 그리는 Built-in 투명 셰이더 |
| 같은 폴더 `EnemyHit.wav`, `.meta` | 인수된 VOICE-003 원본 복사, mono48kHz·PCM·6912samples·preload/DecompressOnLoad |
| `evidence/CODE-061/` | 시작 상태/사본·격리 프로젝트·검사 코드/로그·전후 PNG·해시·실행 스크립트 |

기본 조정값은 HP 바58×7, 기존 적/경고 포즈의 `signalLift` 위0.4world, 피해 숫자27px/0.65초·초당42px 상승·가로15px/세로26px 분산, 흰 점멸0.055초, 감속0.065초/배율0.18, 명중음 볼륨0.55다. 한 화면 숫자32개, 동시에 읽은 별개 공격 소리 최대3개로 제한한다. 모두 신규 JSON에서 조정하며 원래 전투/아트 설정을 복제해 재정의하지 않는다.

WAV SHA256은 원본과 동일한 `277320C6D0FEB81266F7D22E4F31FD98110040EBCB63FC0FCCE29800F47B9EA5`. Unity에서 로드된 PCM 피크0.3162231도 원본10362/32768과 일치했다. `import-v2.log`/`audio-peak.log`에서 실제 임포트·헤더·셰이더 지원·샘플 피크를 확인했다. 사람 청취나 실기기 믹스 검증으로 확대 해석하지 않는다.

## 이벤트·시간·경계 계약

- `DeliveryEnemy.MaxHealth`는 실제 AddEnemy 당시 Config.enemyHealth를 고정한다. 보스 방은 기존 RegionBattle의 Config.bossHealth120 설정을 그대로 사용한다. 현재 HP와 최대 HP의 실제 비율을 UI fill에 사용한다.
- 모델 `EnemyDamaged`와 `DamageHits`는 기본1/2타·재발송의 실제 변화만 알린다. HP 초과 피해는 남은 HP만 기록하며 가드만 감소하면 ActualHpDamage0이다. 단일 타의 같은 적 중복 명중 규칙은 기존대로다.
- View는 이력을 Run 참조+Generation+Id로 소비한다. 늦은 렌더/큰 Tick에서도 마지막 이벤트를 놓치지 않고 반복 Render로 숫자·소리를 다시 만들지 않는다. `EnemyHitPresented`는 적별 유효 변화 수신 이벤트다. 소리는 HP 피해가 있는 공격 그룹당 한 번이다.
- 승리 직후 Warehouse가 navigation Run으로 바뀌어도 현재 방 Token의 끝난 Battle을 잠시 읽어 막타 숫자/짧은 흰 실루엣을 보존한다. 그 실루엣은 새 피격/적 개체가 아니라 짧은 표시용 Sprite다. 새 방/세대/재시작/배달 완료/패배/종료에서 기존 표시와 감속을 정리한다.
- OnDisable은 표시/오디오를 정리하며 다시 켤 때 기존 이력을 재생하지 않는다. 기존 공격의 소리 그룹도 복원해 같은 재발송 도중 재활성화되더라도 과거 소리를 다시 요청하지 않는다. 종료 때 생성 Material도 해제한다.
- **전역 Time.timeScale/fixedDeltaTime을 변경하지 않는다.** Time.deltaTime에 로컬 감속을 적분한 값만 Run/Warehouse.Step으로 보낸다. 큰 frame이 감속 만료를 가로지르면 남은 감속 구간만 줄인다. 흰 점멸/숫자는 별도 unscaled 시계로 진행하며 실제 전역 일시정지(timeScale0) 또는 중앙 확인 시트에서는 이 시계도 멈춘다. 따라서 감속 때문에 UI 수명이 길어지거나 종료 후 전역 속도가 남지 않는다.

## 실제 검증

격리 프로젝트 `evidence/CODE-061/Huntbound`, Unity6000.4.7f1, 숨김 batchmode. 실제 Play 검사에는 전용 DeliveryPlayTestProfile/중앙 factory를 부팅 전에 설치해 사용자 실제 저장을 사용하지 않았다. 기본 소유권 범위의 파일만 검증본에 반영했다.

| 검사 | 결과와 조건 |
|---|---|
| 피해 모델 | `model-v1.log` **118 PASS/종료0**. config 복제·명시 Spawn 배치의 모델 fixture로1/2타·재발송·가드/미스·다중 적/중복 방지·막타5/7clamp·이벤트 순서·불변 스냅샷·Won 보존/경계 정리·30/60/120Hz와 큰3초 Tick 검사 |
| 피드백 시계/리소스 | `clock-v1.log` **8 PASS/종료0**. 실시간/시뮬레이션 분리·pause freeze·만료 구간 적분·같은 frame 다중 타의 시간 누적 없음·Reset·전역 시간 불변·승인 오디오 로드 |
| 기존 첫 방 입력 회귀 | `first-regression-v2.log` **143 PASS/종료0**. 기존 첫 방 공격/회피·가로채기 후보/예고·흡수/착지/놓기/새 재발송 등의 기존 fixture/실제 UI 콜백 회귀. 이 검사는 일부 전용 모델 배치를 포함하며 무수정 실제 플레이만으로143개를 수행했다는 뜻이 아님 |
| 실제 피격 표시/수명/재발송 통합 | `hit-play-final.log` **1154 PASS/종료0**, 카메라2699표본·PNG26장. 실제 적 가드/HP1·2타, 두 번의 실제 흡수/재발송 중 guard-only와 HP 피해24, HP 바 비율·숫자·흰 RT 픽셀·소리 그룹1회, pause/정상 Update 수명/감속, 다중 적·막타·문 전이/보스120·종료 확인 |

최종 합계는 **1423검사(모델/시계126 + Unity Play1297)**다. 프레임별 시계 관찰도 포함된 단언 수이며1423개의 독립 플레이 완주가 아니다. 초기/v2 반복 실행을 중복 합산하지 않았고, 정상 실시간 만료 관찰의 frame 수에 따라 반복 실행의 단언 수는 달라질 수 있다. 실제 캡처의 자세한 비교는 `hit-play-final/`과 로그를 기준으로 한다.

새 피격 Play 검사는 실제 titleStart로 열고 적에게 걸어가며, HP/위치/적 타이머를 주입하지 않았다. 기본 가드1/2타에서 HP 숫자/소리0, 실제 HP1/2타에서 각각 정확한 숫자/비율·흰 셰이더/RenderTexture 흰 픽셀 증가·명중 AudioSource 호출, pause/반복 Render·정상 Update 재개와 실제 감속/만료·글로벌 시간 불변, 흡수/놓기/새 입력, 다중 적 바·실제 제압·막타/Won fallback·실제 다음 방의120/120 바·이전 표시 정리와 Close를 검사한다.

정지된 첫타 캡처는 timeScale0의 명시적 테스트 pause이며 새 피드백도 멈춘다. 긴 bot 전투는 피드백 clock의 Advance(sim,real,false) 반환값으로 모델을 Step하는 **명시적 입력 컨트롤러**를 사용해 정상 UI 시간/로컬 감속을 모사한다. 별도로 timeScale1의 실제 활성 View.Update에서 감속과 수명 만료를 관찰했다. 실제 물리 터치 또는 오디오 청취 검증은 아니다.

최종 `resend-hp-hit-number-16x9.png`를 직접 열어 실제 재발송 피해24와 적48/72 HP, 흰 실루엣을 확인했고 `won-final-numbers-20x9.png`에서 종료 직후 막타12의 표시 보존을 확인했다. v1/v2의 기본 타격·세 적 바·보스 바 캡처도 일부 직접 대조했다. 모든 위치에서 숫자/HUD 가림이0이라는 뜻은 아니며 전체 PNG를 모두 육안 확인했다고 주장하지 않는다. 막타/재발송 clip 호출은 AudioSource API 계수와 실제 로드된 PCM으로 확인했고 스피커 청취/게임 믹스 평가는 남아 있다.

## 발견·수정·재검증 기록

1. 최초 표시 캡처에서 Sprite의 투명 캔버스 bounds.maxY를 사용한 HP 바가 머리에서 멀었다. 숫자도 연속으로 겹쳐 기존 보라 예고 아이콘과 섞였다. `hit-play-v1`의 `enemy-full-health-16x9.png`/`hp-hit2-number-16x9.png`와 `presentation-v1/`에 보존했다. 바는 기존 적/포즈의 머리 표식 높이를 사용하고 숫자는 그 위 별도 높이·세로 분산으로 배치했다. `hit-play-v2` 같은 캡처에서 머리 위 바·두 개12 숫자·예고 아이콘이 분리됨을 직접 확인했다.
2. 최초 오디오 임포트 검사 `import-v1.log`는 Unity6000.4에서 폐기된 AudioImporter.preloadAudioData API 때문에 컴파일 실패/종료1이었다. 제품이 아닌 임포트 검사만 SampleSettings.preloadAudioData로 바꿨고 `import-v2.log`에서 정상 임포트/종료0을 확인했다. 수정 전 검사 소스는 `import-v1-source/`에 있다.
3. 첫 방 회귀의 최초 실행은 중앙 상세가 생기기 전의 전체 버튼 수 기대값 때문에 중단됐다. 타이틀 제품을 바꾸지 않고 이번 전용 검사에서 이미 인수된 중앙 컨트롤을 별도로 인식하게 했다. 같은 검사의 v2가143 PASS였다. `first-regression-v1-source/`에 초기 소스/실패 로그를 보존했다.

## 보존·통합·한계

- 이 작업 시작의 Assets511개 중 바뀐 기존 파일은 승인된 Run/View2개뿐이다. 다른 담당이 그 뒤 추가한 성장/튜토리얼18개 파일은 `concurrent-other-additions.txt`에 읽기 전용으로 기록하고 건드리지 않았다. 이들은 이번 격리 검증본에 합쳤다고 주장하지 않는다. 제품16파일의 검증본 일치는 `verified-product-hashes.txt`로 식별한다.
- 인수는 신규 파일/메타와 기존 두 파일 delta를 함께 반영한다. 데이터/스타일/셰이더/AudioClip은 Resources 로드이므로 씬 수정이 필요 없다. VOICE-003은 원본을 교체하지 않고 복제했다. GAME/TASKS·VOICE-003 인계의 상태 변경은 통합 담당이 수행한다.
- AI가 모델/표시/오디오 연결과 검사·이미지 판독·기록을 수행했다. 보조 에이전트는 독립 모델 코드/검사와 읽기 전용 리뷰를 맡았다. 표시 모델명은 미확인이다. 사용자가 지정한 판단은 적 HP·실제 피해 피드백·짧은 감속과 명중음 연결이며 미적 승인 이유는 추정하지 않는다.
- 새 지역/튜토리얼·저장/보상·아트 원본은 범위 밖이다. Android/GLES Player 셰이더·실기기 성능/컷아웃·물리 입력·사람의 소리/타격감 청취 평가는 미검증이다. 기존 콘솔의 Unity SearchDatabase 시작 예외/라이선스 진단은 있으나 최종 검사 완료/종료0으로 판정했으며 콘솔 오류0으로 보고하지 않는다.
- 다음 우선순위는 통합 담당의 실제 손 조작으로 흰 점멸/감속 강도·HP 바 위치와 명중음0.55 믹스를 확인하는 것이다. 추가 성장/새 전투 기능으로 확장하지 않는다.
