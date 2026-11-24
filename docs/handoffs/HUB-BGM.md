# 미배달국 허브 BGM 후보 인계

## 결과

- 작업 식별자 `HUB-BGM`은 정식 작업 카드 확인 전 사용하는 임시 ID다. 사용자 요청으로 BGM 전용 대화에서 2026-11-22에 제작했다. 기준 작업 디렉터리는 `D:/StealTheMove`, `develop`의 `587bd3e`다.
- 사용자가 지정한 방향은 디젤펑크 우편 판타지, 장시간 허브 체류용 반복 재생, 후보 두 곡이다. 아래 편곡 방향, 생성 길이 및 음량 기준은 AI가 제작용으로 선택했다. 사용자의 후보 선택은 대기 중이다.
- 요청 상태 `통합 대기`. 승인 뒤 실제 화면 연결과 검수를 통합 담당에게 요청한다.

## 변경 파일과 산출물

| 파일 | 편곡 방향 | 길이 | 시드 |
|---|---|---:|---:|
| [A. 황동 등불 아래 분류실](../../AssetSources/Voice/HUB-BGM/DLS-Hub-A-Brass-Lamp-Sorting-Room-Loop.wav) | 펠트 피아노와 브러시 드럼을 중심으로 요청한 따뜻한 소편성 재즈 | 40.298초 | 41672 |
| [B. 제방의 마지막 우편](../../AssetSources/Voice/HUB-BGM/DLS-Hub-B-Last-Mail-at-the-Levee-Loop.wav) | 리드 오르간과 짧게 뜯는 현을 중심으로 요청한 차분한 저녁 풍경 | 41.169초 | 41676 |

- Audio Studio의 로컬 Stable Audio 3로 생성했다. 서버의 모델 표기는 `sm-sfx + same-s`다. 60초 WAV 원본과 생성 프롬프트·시드·설정은 `AssetSources/Voice/HUB-BGM/Originals/`에 있다. 루프 WAV와 후처리 JSON은 그 상위 폴더에 있다.
- 원본의 박과 어택 위치를 비교해 경계를 잡고 140 ms 크로스페이드를 적용했다. A는 원본 7.760~48.198초, B는 2.001~43.310초를 사용했다. 두 후보는 48 kHz 24비트 스테레오 PCM WAV, 목표 -18 LUFS로 내보냈다.

## 실제 검증

| 항목 | A | B |
|---|---:|---:|
| 전체 PCM 디코딩 | 성공 | 성공 |
| 통합 음량 | -18.0 LUFS | -18.0 LUFS |
| 트루 피크 | -4.5 dBTP | -5.6 dBTP |
| 클리핑 샘플 수 | 0 | 0 |
| 마지막 샘플에서 첫 샘플로의 최대 변화량 / 주변 99백분위 변화량 | 0.0459 / 0.0466 | 0.0067 / 0.0181 |

- FFmpeg 전체 디코딩과 샘플 경계 분석 결과는 [측정 로그](../../evidence/HUB-BGM/loop-check.json)에 있다. 음량과 트루 피크는 Earshot으로 측정했다.
- Earshot의 원본 8~24초 자동 분류에서 A는 재즈와 따뜻한 분위기, B는 피아노 계열 음색이 두드러졌다. 위 악기 설명은 생성 지시다. 사람의 루프 반복 청취 및 Unity·모바일 재생은 미실행이다.

## 통합 담당이 할 일

1. 사용자가 고른 `*-Loop.wav`를 승인본으로 사용한다.
2. 허브 진입에서 재생을 시작하고 반복을 켠다. 인벤토리와 강화 화면을 오갈 때 곡이 매번 처음부터 재생되는지 확인한다.
3. 허브에서 두 번 이상 연속으로 반복해 이음새를 듣고, 메뉴 효과음과 함께 음량을 확인한다. B는 스테레오 상관도가 -0.205로 측정됐으므로 모바일 스피커에서 음색도 확인한다.

## 2026-11-23 디젤펑크 파생 후보

사용자가 A보다 B를 선호하며 더 어둡고 축축한 디젤펑크 색채를 요청했다. B 루프를 바탕으로 멜로디, 템포, 구조 및 루프 길이를 유지하고, 고역을 낮춰 공간 반사를 보탰다. Audio Studio 도구가 이 대화에서 빠졌고 설치된 로컬 모델도 추가 결과를 반환하지 않아, 공간 음원은 NumPy로 합성하고 FFmpeg로 음량을 측정했다. B의 음악 원본은 기존 Stable Audio 3 테이크다.

| 추가 후보 | 공간과 질감 | 통합 음량 | 트루 피크 |
|---|---|---:|---:|
| [B1. 분류실 지붕의 비](../../AssetSources/Voice/HUB-BGM/Dieselpunk/DLS-Hub-B1-Rain-on-the-Sorting-Hall-Loop.wav) | 철판을 두드리는 잔빗방울과 가까운 실내 반사. 기존 B에 가장 가까운 편곡 | -18.0 LUFS | -5.63 dBTP |
| [B2. 야간 분류기](../../AssetSources/Voice/HUB-BGM/Dieselpunk/DLS-Hub-B2-Night-Shift-Relay-Loop.wav) | 벽 너머로 들리는 벨트 구동음과 간헐적인 릴레이 소리 | -18.0 LUFS | -5.32 dBTP |
| [B3. 안개 밑 제방](../../AssetSources/Voice/HUB-BGM/Dieselpunk/DLS-Hub-B3-Fog-below-the-Levee-Loop.wav) | 먼 디젤 발전기 저음, 수로 바람과 물결. 세 곡 중 고역을 가장 많이 내린 편곡 | -18.0 LUFS | -5.94 dBTP |

- 산출물 세 곡 모두 41.169초, 48 kHz·24비트 스테레오 WAV다. 공간 음원을 1.35초 크로스페이드했고, 음악의 필터와 반사는 루프 경계를 가로질러 처리했다.
- 파일을 전부 디코딩했다. 클리핑은 0샘플이고, 마지막과 첫 샘플 사이의 변화량은 세 곡 모두 주변 변화량의 99백분위 이하였다. [측정 로그](../../evidence/HUB-BGM/dieselpunk-loop-check.json)
- 사용자 후보 선택, 사람의 반복 청취, Unity 허브 재생과 모바일 스피커 검수는 대기 중이다.

## 2026-11-23 잔잔한 신규 작곡 후보

사용자는 이전 후보가 너무 웅장하게 들린다고 했고, 어둡고 축축한 분위기에서 더 잔잔한 신규 BGM 세 곡을 요청했다. 멜로디와 화성을 곡마다 새로 작성하고 NumPy로 악기 음색과 낮은 실내 배경음을 합성했다. 드럼 없이 두 음색 이내로 구성하고, 낮은 음역은 화성에 필요한 짧은 음만 사용했다. 음량은 비교 기준으로 이전 후보보다 약 3 LU 낮춘 -21 LUFS로 잡았다.

| 후보 | 편곡 | 길이 | 통합 음량 | 트루 피크 |
|---|---|---:|---:|---:|
| [C1. 비가 그친 분류실](../../AssetSources/Voice/HUB-BGM/Quiet/DLS-Hub-C1-After-the-Rain-Loop.wav) | 펠트 피아노 독주. 음 사이를 길게 두고 낮은 빗물 배경을 깔았다. | 60.000초 | -21.00 LUFS | -7.38 dBTP |
| [C2. 릴레이가 잠든 밤](../../AssetSources/Voice/HUB-BGM/Quiet/DLS-Hub-C2-Relay-at-Rest-Loop.wav) | 숨이 짧고 여린 리드와 가는 금속 현. 3박자로 천천히 이어진다. | 42.985초 | -21.01 LUFS | -12.01 dBTP |
| [C3. 수로의 등불](../../AssetSources/Voice/HUB-BGM/Quiet/DLS-Hub-C3-Canal-Lantern-Loop.wav) | 부드럽게 튕기는 현과 낮게 받쳐 주는 펠트 피아노. | 54.857초 | -20.99 LUFS | -8.42 dBTP |

- 모두 16마디, 48 kHz·24비트 스테레오 WAV다. 악기 잔향과 공간음이 루프 경계를 이어가도록 합성했다.
- FFmpeg와 SoundFile로 전체 파일 디코딩, 음량, 트루 피크, 루프 경계 샘플을 확인했다. 세 곡 모두 클리핑 0샘플이며 경계의 샘플 변화량은 주변의 99백분위 변화량 이하였다. [측정 로그](../../evidence/HUB-BGM/quiet-loop-check.json)
- 후보 선택과 실제 허브에서의 반복 청취는 대기 중이다.

## Audio Studio로 다시 생성한 잔잔한 허브 후보

사용자는 C 후보의 제작 도구를 확인한 뒤 Audio Studio로 다시 생성해 달라고 요청했다. 설치된 Audio Studio 1.2.0의 로컬 생성 엔진을 직접 실행해 Stable Audio 3 `sm-sfx + same-s`로 52초 원본 세 곡을 각각 생성했다. 생성 시드와 프롬프트는 `AssetSources/Voice/HUB-BGM/Originals/AudioStudio-Quiet/`의 WAV 옆 JSON에 있다.

| 후보 | 생성 방향 | 길이 | 시드 |
|---|---|---:|---:|
| [D1. 비 갠 분류대](../../AssetSources/Voice/HUB-BGM/AudioStudio-Quiet/DLS-Hub-D1-Sorting-Desk-after-Rain-Loop.wav) | 가까운 펠트 피아노, 젖은 창가, 간결하고 쓸쓸한 선율 | 36.80초 | 732641 |
| [D2. 릴레이실의 마지막 불빛](../../AssetSources/Voice/HUB-BGM/AudioStudio-Quiet/DLS-Hub-D2-Last-Light-in-the-Relay-Room-Loop.wav) | 축축한 벽돌 방의 낮은 울림, 여린 리드와 짧은 현 | 35.68초 | 732642 |
| [D3. 야간 수로의 창](../../AssetSources/Voice/HUB-BGM/AudioStudio-Quiet/DLS-Hub-D3-Canal-Window-by-Night-Loop.wav) | 젖은 수로의 밤에 어울리는 피아노와 짧은 현의 주고받음 | 36.88초 | 732643 |

- 원본에서 화성 및 음량이 유사한 구간을 골라 340ms 크로스페이드로 연결했다. 후처리에서 대역과 음량을 정리했고 D2의 큰 음량 변화에는 추가로 완만한 레벨 보정을 적용했다. 세 파일은 약 -21 LUFS, 48 kHz·24비트 스테레오 PCM WAV다.
- Earshot으로 원본의 구간을 분석하고, 완성 파일은 전체 디코딩, 트루 피크, 클리핑, 반복 경계 샘플을 확인했다. Unity 허브에서 반복 청취하는 검수는 대기 중이다. [측정 로그](../../evidence/HUB-BGM/audiostudio-quiet-loop-check.json)

## D1 허브 채택 및 전투 후보

- 사용자가 D1 「비 갠 분류대」를 최종 허브 곡으로 선택했다. [Unity용 Ogg](../../Huntbound/Assets/Music/Hub-D1.ogg)를 시작 씬 `Assets/Scenes/Hunt.unity`의 `Hunt` 오브젝트에 연결했다. Vorbis 48 kHz 스테레오로 36.80초다. [HuntHubMusic](../../Huntbound/Assets/Scripts/HuntHubMusic.cs)은 2D AudioSource 하나로 반복 재생하고, 배달 화면에서 허브 문서가 가려지면 재생을 멈추도록 구성했다. 씬 인스펙터의 시작 볼륨은 0.8이다.
- 전투 후보 [분류선의 긴장](../../AssetSources/Voice/HUB-BGM/AudioStudio-Battle/DLS-Battle-Pressure-in-the-Sorting-Line-Loop.wav)은 Audio Studio Stable Audio 3 `sm-sfx + same-s`로 신규 생성했다. 시드는 `732701`, 프롬프트 템포는 86 BPM이다. D1과 어울리는 펠트 피아노와 짧은 현악 리듬으로 요청했고, 타격음 아래에 깔 수 있도록 저역을 덜고 -25 LUFS로 맞췄다. 원본과 생성 설정은 `AssetSources/Voice/HUB-BGM/Originals/AudioStudio-Battle/`에 있다. 이 전투곡은 검토용 후보다.
- 전투 후보 WAV는 39.36초, 48 kHz·24비트 스테레오 PCM이다. FFmpeg에서 전체 디코딩, 트루 피크 -12.17 dBTP, 클리핑 0, 반복 경계의 샘플 변화가 주변 99백분위보다 작은 것을 확인했다. [측정 로그](../../evidence/HUB-BGM/audiostudio-battle-loop-check.json)
- Unity 6000.4.7f1의 현재 Play 세션에서 Hunt 씬의 연결, 36.8초 클립 임포트, 루프 설정과 소스 볼륨을 확인했다. 에디터가 비활성 창이어서 두 확인 사이 프레임과 클립 위치가 같은 값이었다. 별도의 배치 에디터도 라이선스 연결을 마치지 못했으므로, 출정 전후 실제 재생과 청취는 미검증이다. [라이브 에디터 기록](../../evidence/HUB-BGM/unity-hub-live-probe.json) · [격리 에디터 로그](../../evidence/HUB-BGM/unity-hub-smoke.log)

## 전투 구역 환경음 후보

- 사용자는 전투곡이 긴장감을 크게 유발한다고 했고, 젖은 디젤펑크 우편 도시의 조용한 거리 소리로 방향을 전환했다. Audio Studio Stable Audio 3 `sm-sfx + same-s`의 환경음 유형으로 새로 생성했다. 첫 테이크는 32초 루프의 음량 범위가 23.8 LU로 컸으므로 시청본에서 제외했다. 후속 두 테이크에서는 처마 아래의 잔비, 젖은 돌길, 배수로와 먼 도시의 기척을 중심으로 요청했다.
- [우편국 앞 젖은 골목](../../AssetSources/Voice/HUB-BGM/Ambience/DLS-Ambience-Quiet-Postal-Street-Loop.wav)은 시드 `732712`의 3.75~17.50초 구간에 1.25초 크로스페이드를 적용한 12.50초 루프다. 원본과 생성 JSON은 `AssetSources/Voice/HUB-BGM/Originals/Ambience/`에 있다.
- 48 kHz·24비트 스테레오 WAV를 전체 디코딩했다. -29.0 LUFS, -17.06 dBTP, 음량 범위 1.8 LU, 클리핑 0샘플을 확인했다. 반복 경계의 최대 샘플 변화는 주변 99백분위 변화량 이하였다. 실제 전투 효과음과의 밸런스는 Unity 청취 대기다. [측정 로그](../../evidence/HUB-BGM/postal-street-ambience-check.json)

### 재제작 · 우편국 골목의 잔비

- 사용자는 이전 환경음에서 특정 소리만 두드러진다고 평가해 처음부터 다시 만드는 방향을 요청했다. Audio Studio Stable Audio 3 `sm-sfx + same-s`로 젖은 길의 비와 먼 거리 소리를 따로 새로 생성했다. Earshot에서 비로 분류된 시드 `732720`과 조용한 밤·먼 통행음으로 분류된 시드 `732723`을 선택했다. 거리 소리는 비보다 RMS 기준 12 dB 낮게 섞었다. 반복적으로 울리는 좁은 주파수 성분은 후처리에서 감쇠했다.
- [우편국 골목의 잔비](../../AssetSources/Voice/HUB-BGM/Ambience/DLS-Ambience-Rain-on-the-Postal-Lane-Loop.wav)는 12.00초, -29.01 LUFS, 48 kHz·24비트 스테레오 PCM WAV다. 각 레이어를 1초 크로스페이드로 연결했다. 전체 디코딩, 클리핑 0샘플, 루프 경계와 0.3 LU의 음량 범위를 확인했다. Unity에서 전투 효과음과 함께 재생하는 검수는 대기 중이다. [측정 로그](../../evidence/HUB-BGM/postal-lane-redo-check.json)

### 빗소리와 조용한 재즈를 따로 제작

- 사용자는 골목 버전에서 빗소리는 들리지만 음질이 깨진다고 평가했다. 빗소리 단독 파일과 그 밑에 아주 작게 둘 잔잔한 재즈를 별도로 요청했다. Audio Studio Stable Audio 3 `sm-sfx + same-s`에서 빗소리는 환경음, 재즈는 기악으로 각각 생성했다. 원본과 시드, 프롬프트는 `AssetSources/Voice/HUB-BGM/Originals/Rain-and-Jazz/`에 있다.
- [빗소리 단독](../../AssetSources/Voice/HUB-BGM/Rain-and-Jazz/DLS-Ambience-Rain-Only-Loop.wav)은 시드 `732731`, 16.20초, -27.01 LUFS다. [조용한 재즈](../../AssetSources/Voice/HUB-BGM/Rain-and-Jazz/DLS-Ambience-Quiet-Jazz-Loop.wav)는 시드 `732733`, 31.898초, -37.01 LUFS다. 재즈를 빗소리보다 10 LU 낮게 맞췄다. 두 파일 모두 Audio Studio의 원본 샘플레이트인 44.1 kHz를 유지했고, 반복용 크로스페이드와 음량 조정 후 24비트 스테레오 PCM WAV로 내보냈다.
- 두 파일 모두 FFmpeg로 전체 디코딩, 클리핑 0샘플, 반복 경계의 샘플 변화가 주변 99백분위보다 작은 것을 확인했다. 믹스와 Unity 재생 검수는 별도다. [측정 로그](../../evidence/HUB-BGM/rain-jazz-separate-check.json)

### 부드러운 빗소리와 어두운 재즈

- 사용자는 이전 빗소리에서 찢어지는 듯한 소리와 지속적인 고역 잡음을 들었고, 재즈는 더 어둡게 해 달라고 요청했다. Audio Studio Stable Audio 3로 얕은 물에 떨어지는 비와 단조 재즈 피아노를 새로 생성했다. 빗소리의 높은 대역을 3.8 kHz 저역 통과 필터로 줄이고, 튀는 물방울 피크는 짧은 게인 조정으로 낮췄다. 이전 빗소리와 거의 같은 음량에서 트루 피크가 -8.85에서 -12.62 dBTP로 낮아졌다.
- [부드러운 빗소리](../../AssetSources/Voice/HUB-BGM/Rain-and-Jazz/DLS-Ambience-Soft-Rain-Loop.wav)는 시드 `732740`, 12.60초, -27.01 LUFS다. [어두운 밤의 재즈](../../AssetSources/Voice/HUB-BGM/Rain-and-Jazz/DLS-Ambience-Dark-Noir-Jazz-Loop.wav)는 시드 `732742`, 25.815초, -36.99 LUFS다. 두 파일을 44.1 kHz·24비트 스테레오 PCM WAV로 각각 내보냈다.
- 전체 디코딩, 클리핑 0샘플, 루프 경계의 변화가 인접 샘플 99백분위 아래임을 확인했다. 원본과 프롬프트는 `AssetSources/Voice/HUB-BGM/Originals/Rain-and-Jazz/`에 있다. 게임 내 청취는 대기 중이다. [측정 로그](../../evidence/HUB-BGM/rain-dark-jazz-check.json)

### 빗소리 비교 후보 다섯 가지

사용자는 재즈는 괜찮지만 빗소리에 이질감이 남는다고 평가했다. 비가 닿는 표면과 청취 거리를 바꿔 Audio Studio Stable Audio 3에서 환경음만 새로 생성했다. 초기 R3·R4는 Earshot에서 발소리 계열 태그가 강해 제외했고, 후속 테이크에서 빗소리 태그가 강한 파일을 선택했다. 원본과 프롬프트는 `AssetSources/Voice/HUB-BGM/Originals/Rain-Variants/`에 있다.

- [R1. 젖은 벽돌길](../../AssetSources/Voice/HUB-BGM/Rain-Variants/DLS-Rain-R1-Brick-Paving-Loop.wav) · 시드 `732750`
- [R2. 창문 너머](../../AssetSources/Voice/HUB-BGM/Rain-Variants/DLS-Rain-R2-Beyond-the-Window-Loop.wav) · 시드 `732751`
- [R3. 안뜰의 잎사귀](../../AssetSources/Voice/HUB-BGM/Rain-Variants/DLS-Rain-R3-Leaves-in-the-Courtyard-Loop.wav) · 시드 `732755`
- [R4. 얕은 물웅덩이](../../AssetSources/Voice/HUB-BGM/Rain-Variants/DLS-Rain-R4-Shallow-Puddles-Loop.wav) · 시드 `732758`
- [R5. 골목 건너편](../../AssetSources/Voice/HUB-BGM/Rain-Variants/DLS-Rain-R5-Across-the-Lane-Loop.wav) · 시드 `732754`

- 각 파일은 12초, 약 -27.5 LUFS, 44.1 kHz·24비트 스테레오 PCM WAV다. 높은 대역과 튀는 피크를 조정하고 1.2초 크로스페이드를 적용했다. 전체 디코딩, 클리핑과 반복 경계를 확인했다. 게임 내 청취는 대기 중이다. [측정 로그](../../evidence/HUB-BGM/rain-variants-check.json)

### 강도를 줄인 잔비 다섯 가지

사용자가 앞선 다섯 후보에서 비가 너무 많이 내리는 것 같다고 평가했다. 같은 장소 다섯 곳에 대해 빗방울 사이에 여백이 있는 소리를 Audio Studio Stable Audio 3에서 새로 생성했다. 짧은 피크를 낮추고, 이전 장소별 빗소리는 여과해 새 테이크보다 5~8 dB 낮은 RMS로 깔았다. 다섯 최종 파일의 통합 음량은 약 -29 LUFS다.

- [R6. 벽돌길](../../AssetSources/Voice/HUB-BGM/Drizzle-Variants/DLS-Rain-R6-Light-Brick-Paving-Loop.wav) · 시드 `732760`
- [R7. 창문 너머](../../AssetSources/Voice/HUB-BGM/Drizzle-Variants/DLS-Rain-R7-Light-Beyond-the-Window-Loop.wav) · 시드 `732761`
- [R8. 안뜰](../../AssetSources/Voice/HUB-BGM/Drizzle-Variants/DLS-Rain-R8-Light-Courtyard-Leaves-Loop.wav) · 시드 `732762`
- [R9. 물웅덩이](../../AssetSources/Voice/HUB-BGM/Drizzle-Variants/DLS-Rain-R9-Light-Shallow-Puddles-Loop.wav) · 시드 `732763`
- [R10. 골목 건너편](../../AssetSources/Voice/HUB-BGM/Drizzle-Variants/DLS-Rain-R10-Light-Across-the-Lane-Loop.wav) · 시드 `732764`

- 모두 12초, 44.1 kHz·24비트 스테레오 PCM WAV다. FFmpeg 전체 디코딩과 클리핑 0샘플, 경계 샘플 변화가 인접 구간 99백분위 이하인 것을 확인했다. 원본과 프롬프트는 `AssetSources/Voice/HUB-BGM/Originals/Drizzle-Variants/`에 있다. 게임 내 청취는 대기 중이다. [측정 로그](../../evidence/HUB-BGM/light-drizzle-variants-check.json)

### 2026-11-24 전투 적용 승인 및 코딩 인계

- 사용자가 [어두운 밤의 재즈](../../AssetSources/Voice/HUB-BGM/Rain-and-Jazz/DLS-Ambience-Dark-Noir-Jazz-Loop.wav)와 [R7 창문 너머](../../AssetSources/Voice/HUB-BGM/Drizzle-Variants/DLS-Rain-R7-Light-Beyond-the-Window-Loop.wav)를 전투용으로 선택했다.
- 코딩대화에 두 트랙의 동시 반복, 게임 내 개별 음량 조절, 허브 D1과의 전환을 구현하도록 전달했다. 기본 믹스에서는 재즈를 빗소리 아래에 두고 타격음과 경고음이 묻히지 않도록 요청했다. Unity 적용과 실제 플레이 검증은 코딩 작업 결과를 기다린다.
