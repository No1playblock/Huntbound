# 전투 음악·빗소리 연결 인계

2026-11-24 KST. 사용자 선택 음원 및 독립 음량 조절의 수동 구현. 임시 작업명 `combat-audio`; 통합에 파일 소유와 작업 카드 등록을 요청했으며 공용 GAME/TASKS/타 카드는 수정하지 않았다. 코드 작성 담당은 이 코딩 대화다. 공유 Editor는 조작하지 않았다.

## 확정 요구와 판단

- 사용자는 HUB-BGM 인계의 「어두운 밤의 재즈」와 「R7 창문 너머」를 전투에 동시에 반복하고 각각 음량을 조절하도록 선택했다.
- AI는 기존 설정 저장이 없음을 확인해 진행 원장과 별개인 `DeliveryAudio/v1/settings.json`을 만들었다. 음악 32%, 비 50%는 원본 측정 −36.8/−29.1 LUFS에 근거한 초기안이다. 음악이 비보다 약 11.6dB 작다. 사용자가 이 수치를 청취 승인한 것으로 간주하지 않는다.
- 일시정지 중에는 두 배경음을 계속 재생해 조절 결과를 확인할 수 있다. 전투 View가 실제로 닫힐 때 정지한다. 저장 실패로 닫기가 거부되면 유지한다. 정산 표시도 View를 닫기 전까지 같은 배경음이다.

## 제품 변경

경로 기준 `D:/StealTheMove/Huntbound/`.

기존 파일 4개:

- `Assets/Scripts/HuntHubMusic.cs`: 전투 소유권 티켓으로 D1을 먼저 정지하고, 마지막 소유권 해제 및 허브 실제 표시 시 기존 소스 하나를 재사용한다.
- `Assets/Scripts/Delivery/DeliveryView.cs`: 오디오 초기화와 실제 Dispose/OnDestroy 해제 3곳.
- `Assets/Scripts/Delivery/DeliveryViewCombatModal11.cs`: 기존 일시정지 버튼을 유지하며 음량 바인딩 연결 1곳.
- `Assets/Resources/Delivery/UiBuilderLayouts/11-Pause.uxml`: 기존 기판 코너·상단을 9-slice로 보존하며 높이 확장, 두 Slider와 상태 문구. 버튼 ID/콜백 유지.

신규 파일 및 새 meta:

- `Assets/Scripts/Delivery/DeliveryCombatAudioSettings.cs`
- `Assets/Scripts/Delivery/DeliveryCombatAmbience.cs`
- `Assets/Scripts/Delivery/DeliveryAudioPreferences.cs`
- `Assets/Scripts/Delivery/DeliveryViewCombatAudio.cs`
- `Assets/Resources/Delivery/Audio/CombatAudioControls.uss`
- `Assets/Resources/Delivery/Audio/CombatLoops.json`
- `Assets/Resources/Delivery/Audio/Music/dark-noir-jazz.wav`
- `Assets/Resources/Delivery/Audio/Ambience/r7-light-rain.wav`

원본 WAV는 변경 없이 복사했다. SHA/샘플/새 GUID는 `evidence/combat-audio/core-assets.json`. 재즈 1,138,425샘플/25.81462585초, 비 529,200샘플/12초, 원본 모두 44.1kHz·스테레오·24bit PCM. 기존 meta는 변경하지 않았다. 오디오 데이터의 리소스·기본 음량·라벨·저장 경로·시작 여유시간은 JSON에서 조절한다.

## 동작과 보호 경계

- 전투별 전용 소스 두 개만 생성. 두 clip 로딩 후 같은 DSP 시점에 PlayScheduled, 각 원본 길이로 독립 loop. 음량 0도 source를 정지/재생하거나 시간을 되돌리지 않는다.
- 기존 타격·흡수 C·재발송 A 소스 및 설정, AudioListener/Master 볼륨·pause를 변경하지 않는다.
- 음량 저장은 채널별 값/존재 플래그를 사용해 0을 보존. CAS/확정 쓰기 재조회, 다른 채널 병합, IO 실패 시 실행 중 값 유지와 짧은 UI 안내. 게임 지급/장착/강화 원장과 분리.
- Dispose는 소유 소스만 정리하고 공유 AudioClip을 Destroy/Unload하지 않는다. AudioSource/설정 오류는 배경음만 실패시키며 전투 진입을 차단하지 않는다.
- 새 기본값을 바꾸려면 CombatLoops.json의 두 default 값을 수정한다. 이미 저장된 사용자 조절값은 다음 실행에서도 우선한다.

## 실제 실행 결과

Unity 6000.4.7f1 / Built-in / Windows D3D11 / 격리 Editor Play. 사용자 저장 대신 메모리 fixture를 BeforeSceneLoad에 설치했다.

- `evidence/combat-audio/native-v3/result.json`: exit0, **81검사**. 55초 실제 DSP 관찰 550점에서 음악 **2회**, 비 **4회** 자연 반복. 재생 위치 강제 설정 없음. 두 채널의 반복을 풀어 계산한 최대 샘플 시간차 **0** (`natural-wraps.json`). 소스 생성/예약은 한 번.
- 실제 pause 버튼→Slider Home/End로 한쪽씩 0, 둘 다 0, 다시 조절. 슬라이더 때문에 게임 원장 쓰기 없음, 기존 SFX gain 및 AudioListener 불변.
- 1920×1080/1280×720에서 실제 기판·viewport 내부 포함. PNG를 직접 열어 글자·막대·기존 버튼과 기판 모서리의 겹침이 없음을 확인했다.
- 실제 resume/restart/close, 같은 허브 소스 복귀, 새 View 설정 재조회, 직접 GameObject 파괴 시 오디오 자원/티켓 해제, Bakery 공용 진입/닫기 확인. 직접 Destroy의 기존 허브 문서 복원 문제는 오디오 검증과 분리해 fixture에서 문서를 복원했다. 직접 Destroy로 UI 복귀까지 검증했다고 쓰지 않는다.
- `preferences-result.json`: exit0, **20사례·76검사**. 메모리 store로 0·재조회·CAS·읽기/쓰기 실패·커밋 후 예외 확인·채널 병합·잘못된 설정과 비차단 오디오 실패를 실제 API로 검사했다. 물리 디스크/프로세스 재시작 검증으로 확대하지 않는다.
- `native-v3/unity-*.wav`: AudioListener의 OnAudioFilterRead에서 실제 Unity 출력 PCM을 녹음했다. `native-output-earshot.json`: 기본 55.019초 −34.9 LUFS / peak−21.1dBTP / clipping0, 비만 −34.5LUFS, 음악만(100%) −36.0LUFS, 둘 모두 0은 digital silence. 하드웨어 스피커 출력 청취와는 구분한다. 로컬 Earshot의 자동 음색 태깅은 약하고 서로 다른 해석도 내므로 사용자 선택 음원/취향의 승인 근거로 사용하지 않았다.

추가 실제 SFX 명령/저장 거부 종료 경계와 독립 디스크/프로세스 재조회는 **이번 미실행**이다. 보조 하네스는 준비했으나 아래의 초기화 정체 때문에 실행 진입하지 못했다. 기본81검사의 SFX gain/Listener 불변과 새 View의 메모리 설정 재조회는 통과했지만, 이 보조 명령·실제 디스크 재시작까지 성공했다고 확대하지 않는다. 따라서 이번에는 배경음을 끈 상태에서 실제 흡수/재발송/타격을 다시 녹음한 증거는 없다. 이전 SFX 검사를 이번 성공으로 승계하지 않는다.

## 실패와 수정 기록

1. native-v1: 격리 사본에 최신 Hunt scene/Hub-D1/HuntHubMusic meta가 없어 fixture에서 hub가 null. 제품은 그대로 두고 격리 사본만 최신 참조로 맞췄다.
2. native-v2: OwnSource의 `GetComponent<AudioSource>() ?? AddComponent`가 Unity fake-null 객체를 받아 MissingComponentException. 명시적 `source == null` 비교 후 AddComponent로 고쳤다. 오류 시에도 View 생성은 이어졌으나 음악이 재생되지 않아 성공으로 간주하지 않았다. native-v3에서 실제 두 소스와 출력/반복 통과.
3. 후속 native-sfx/r2는 C# ILPP 초기 ping에서 멈췄다. 소유 프로젝트 경로와 PID/부모를 확인한 해당 프로세스만 중지했다. 공유 Editor/다른 Unity는 유지. 원 사본의 임시 이름 변경은 파일 사용 중으로 실패했으며 실제 경로는 유지됐다. 이어 캐시가 없는 `evidence/combat-audio/retry/Huntbound` 사본으로 분리했지만 native-sfx-r3도 약4분간 `Application.AssetDatabase Initial Refresh Start`에서 진행이 없었고 실행 결과 파일이 없었다. 이 프로세스도 경로 확인 후 중지했다. 전역 Unity/OS/패키지 설정을 바꾸거나 다른 편집기를 종료하지 않았다. 멈춘 실행 로그와 보조 하네스는 보존하며 보조 검증은 미실행 판정이다. 원인 자체는 확정하지 않았다.

## 보존 및 인수

- `source-protection.json`: 작업 전 3,244개 파일 SHA 기준 기존 변경은 INT093의 4개와 이번 오디오의 4개, 기존 파일 삭제0/meta 변경0. 직전 INT093 최종 소유 파일 SHA 전부 유지, Scene/ProjectSettings/Packages 유지.
- `docs/reports/combat-audio.html`: 실제 pause/오류 화면과 출력 재생 링크, 결과와 한계.
- 새 작업 예약·APK·빌드·배포·사용자 게임 저장 변경 없음.
- 물리 단말/터치/앱 백그라운드 오디오·하드웨어 출력, 음소거 중 실제 SFX 재발동 녹음, 저장 거부 close와 실제 디스크/프로세스 재시작, 사용자 최종 밸런스 취향은 미검증. 공유 Editor 인수는 통합 담당이 한다. 제품 연결과 핵심 실제81/설정76 결과를 통합 대기로 전달하며 추가 미실행 경계도 함께 인수 요청한다.
