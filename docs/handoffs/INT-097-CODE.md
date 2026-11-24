# INT-097 단일 전투 배경음 설정 인계

2026-11-24 KST, 코딩 대화. develop `587bd3e` + 기존 작업본 보존. INT-094의 제품/CODE113 소유 반환 통보 후 작업했다. **제품 적용·핵심 검증 통과, INT-096 신규 발동음의 master0 대조는 해당 단계에서 이어서 확인**한다. GAME/TASKS/타 역할 문서는 수정하지 않았다.

## 사용자 확정과 AI 작업

사용자는 기존 재즈와 비를 유지하며 단일 배경음 100/50/0을 각각 재즈·비 **1/.2, .5/.1, 0/0**으로 요청했다. 새 기본은100이다. 코딩은 데이터·설정 저장·UI를 변경하고 실제 Unity 출력과 입력을 검증했다. BGM 담당의 27초 오프라인 참조와 Unity 출력은 구분한다. 새 음원을 만들거나 원본에 게인을 굽지 않았다.

## 변경 파일

기준 `D:/StealTheMove/Huntbound/`의 아래7개만 INT-097 제품 변경이다. 기존 meta/GUID와 두 WAV 바이트는 유지했다.

| 경로 | 내용 |
| --- | --- |
| `Assets/Scripts/Delivery/DeliveryCombatAudioSettings.cs` | schema2, baseMusicGain/baseRainGain/defaultBackgroundVolume 및 단일 라벨 검증 |
| `Assets/Scripts/Delivery/DeliveryAudioPreferences.cs` | BackgroundVolume 하나, schema2 CAS 저장, 유효 구 설정 명시 호환, IO 오류 보호 |
| `Assets/Scripts/Delivery/DeliveryCombatAmbience.cs` | 기존 소스 두 개의 게인을 같은 master로 계산. DSP/각 길이 loop/정리 유지 |
| `Assets/Scripts/Delivery/DeliveryViewCombatAudio.cs` | 단일 Slider 바인딩/실행 중 값/저장 실패 안내 |
| `Assets/Resources/Delivery/Audio/CombatLoops.json` | 기본1·재즈1·비.2·배경음 라벨 |
| `Assets/Resources/Delivery/Audio/CombatAudioControls.uss` | 한 행·상태 공간 |
| `Assets/Resources/Delivery/UiBuilderLayouts/11-Pause.uxml` | 기존 버튼 ID/콜백 유지, 단일100 슬라이더와 코너 보존 기판760px |

리소스 ID와 clip 길이는 기존 `Delivery/Audio/Music/dark-noir-jazz` 25.81462585초, `Delivery/Audio/Ambience/r7-light-rain` 12초다. Hub D1 소유권과 기존 SFX/Listener 볼륨은 변경하지 않았다. 새로고침/슬라이딩 때문에 source를 생성하거나 seek/PlayScheduled를 다시 하지 않는다.

## 구 개별 설정의 해석

- 유효한 schema1의 두 값/has 플래그/필수 필드가 확인되면 **새 기본100**으로 해석한다. 이전 두 값이 모두0이어도 같은 정책이다. 구 비율은 새 고정 비율에 유일하게 매핑할 수 없어 BGM의 제안을 채택했다. 사용자가 구 음소거를 그대로 유지하도록 요청했다고 추정하지 않는다.
- 읽기만으로 파일을 쓰거나 삭제하지 않는다. 사용자가 새 슬라이더를 명시적으로 조절할 때 같은 별도 오디오 경로 `DeliveryAudio/v1/settings.json`에 schema2를 CAS 저장한다.
- schema2는 `hasBackgroundVolume`과0~1 값을 저장하고0을 유효하게 읽는다. 누락/비정상/미지원 schema는 원본을 보존하며 오류를 알린다. 저장 실패에도 이번 실행의 게인은 적용하고 게임 진행을 막지 않는다. 쓰기 후 예외는 정확한 같은 payload 재조회로만 확정한다.
- 게임 진행·지급·장비 원장과 실제 사용자 파일은 테스트에서 열지 않았다. 테스트는 메모리 override와 아래 evidence 전용 디스크 경로만 사용했다.

## 실제 검증

Windows Unity6000.4.7f1 / D3D11 / CODE113 전용 사본 /1920×1080 및1280×720. 기존 CLI는 `unity commands`를 지원하지 않아 반환된 전용 사본의 유한 batch Play를 사용했다. 공유 Editor/APK/예약은 사용하지 않았다.

- `evidence/INT-097/code/native-v1/result.json`: **exit0·93검사**. 실제 Bakery 진입→도입 스킵→정지→100, 실제 트랙 pointer50, Home0, End100·IO 실패·resume/restart/close·같은 hub 소스 복귀를 확인했다.
- 실제27초100+27초50 자연 반복에서 음악2회/비4회 wrap, 반복을 풀어 계산한 두 채널 샘플 차0. 슬라이딩 중 sourceID2개/예약1회/시계 유지. seek나 강제 재생 위치 조절 없음.
- UI 단일 Slider만 존재하고 두 옛 컨트롤은 없다. 두 해상도에서 기판/viewport 안에 주요 버튼·값이 포함된다. 1920 PNG를 직접 열어 글자·조절 막대·버튼이 기판 안에 읽히는 것을 확인했다.
- `native-v1/sfx-result.json`: **exit0·24검사**. 등록 공격을 쓰는 별도 통제 Run에서 실제 흡수1회·재발송1회·명중음2회를 일으켰다. 기본공격의 적 HP976→964. master0과 source/gain/Listener 유지, 원래 Run 복원. 전체 장 전투 완주로 확대하지 않는다.
- `native-v1/actual-sfx-background0.wav`: 실제 cue 후 각각 대기해 AudioListener 출력에 녹음했다. 이전 미실행 보조 하네스를 이번 성공으로 복사한 것이 아니라 이번 Play에서 실행했다.
- 설정 API 실제 검사: 구 .32/.5 및 구0/0의 새100/readwrite0, schema2 .5/0 재조회, NaN 거부, unknown 보존, commit 후 예외 확인, 설정 IO 실패 시 비율 유지/원장 불변. `native-v1/disk-settings.json`에는 전용 디스크 CAS로 .37을 쓰고 새 store로 재조회했다.
- `process-reopen.json`: **별도 Unity 프로세스 exit0**, evidence 전용 파일에서 .37 유지 확인. 실사용자 경로로 테스트하지 않았다.

### 실제 출력 측정

`native-output-earshot.json`은 로컬 Earshot 측정이다. PCM은 AudioListener.OnAudioFilterRead에서 녹음했으며 스피커/물리 기기 청취로 주장하지 않는다.

| 상태 | 실제 출력 | 판정 |
| --- | --- | --- |
|100|27.008초, −36.4LUFS / −21.9dBTP|재즈1/비.2|
|50|27.008초, −42.2LUFS / −28.0dBTP|재즈.5/비.1|
|0|1.003초, PCM 무음|두 소스는 계속 loop|
|0+실제 기존 SFX|2.283초, −29.2LUFS / −12.2dBTP|흡수·재발송·명중 출력 유지|

전부 clipping0이다. 100/50은 **연속한 다른 위상**의 구간으로 평균 차5.8LU다. 정확히 동일 위상의 오프라인6.02dB 참조와 혼동하지 않는다. 두 AudioSource의 정확한 선형 게인은 실제 API로 따로 확인했다.

## 증거와 남은 경계

- `evidence/INT-097/code/acceptance.json`: 판정/7파일 전체 SHA/제품-사본 동일/원본 WAV·UI meta 보존.
- `before-ui/`, `core-before-state.json` 및 `core-static-result.json`: 담당 파일 변경 전과 정적 검사. 정적20개를 실제93개로 세지 않는다.
- `docs/reports/INT-097.html`: 실제 화면과 실제 출력 재생.
- 물리 기기·터치·OS 백그라운드 정책·하드웨어 출력·최종 사용자 취향은 미검증이다. 후속 INT-096에서 새 적 발사·압력·모터·기본1/2타 여섯 SFX도 배경음0에서 실제 콜백/AudioListener PCM으로 검증했다. `evidence/INT-096/code/enemy-play-v1/result.json`(116검사), `basic-v2/result.json`(54), `pressure-v1/result.json`(18), `native-audio-meters.json`을 참조한다. 신규 음원은 기존 경고/흡수/재발송 cue와 분리되며, 이번 작업이 기존 경고음을 새로 만든 것은 아니다. 4개 PCM 측정 모두 clipping0. 실제 스피커 청취는 미검증.
- 통합 담당이 공용 카드/작업표의 판정을 갱신한다. INT-095 환경과 INT-096 전투 연결은 각각의 완료 인계를 참조한다.
