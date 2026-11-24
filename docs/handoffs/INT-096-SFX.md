# INT-096 전투 효과음 인계

## 작업 상태

- 담당은 SFX 대화다. `D:/StealTheMove`의 `develop` `587bd3e`와 현재 작업 파일을 기준으로 2026-11-24에 기존 재생 경로를 확인했다.
- [전투 인계](INT-096-COMBAT.md) 1~3절의 투사체와 4~7절의 공격 발동 큐를 기준으로 WAV 6개를 납품했다. 신규 제작은 4개이며, 회수봉 2개는 사용자 선택본을 같은 바이트로 전달한다. **1·2차 통합 대기**다.

## 1차 납품 — 적 원거리 발사

| 제품 공격 ID | 납품 WAV | 길이 / 피크 | 이벤트 기준 |
| --- | --- | --- | --- |
| `sealer-shot`, `sealer-purple-shot` | [봉인탄 발사](../../AssetSources/Voice/INT-096/int096-sealer-launch.wav) | 145 ms / −12.45 dBFS | `AttackLaunched`, 적 탄이 실제로 생성되는 순간. 두 공격 ID가 같은 발사음을 공유한다. |
| `int077-pressure-shot` | [압송탄 발사](../../AssetSources/Voice/INT-096/int096-pressure-launch.wav) | 209 ms / −11.00 dBFS | 같은 실제 발사 이벤트. 압송 우편기 전용으로 저중역이 더 둥근 단발을 쓴다. |

- `IsResend == false`, `SourceKind == "projectile"`인 실제 발사에서 Run·Generation·launch ID별로 한 번 재생한다. 원본 공격 ID는 해당 발사에 속한 탄의 `Attack.Definition.id`로 판별한다. 경고, 포구 VFX 후속 프레임, 비행 시작과 소멸에 각각 소리를 붙이면 같은 발사를 두 번 들려주므로 발사 큐 하나만 사용한다.
- Audio Studio MCP / Stable Audio 3 `sm-sfx + same-s`. 3초 생성본에서 단발을 선택했고 앞뒤 트림, 모노 다운믹스, 짧은 페이드, 피크 정규화 후 48 kHz 모노 16-bit PCM으로 변환했다. 시드, 적용 게인, 컷 범위, SHA-256은 [큐 매핑 및 검증 데이터](../../AssetSources/Voice/INT-096/projectile-cues.json), 스테레오 생성본·시드 파일은 `AssetSources/Voice/INT-096/raw/`에 있다.
- 파일 시점 0을 실제 발사 이벤트에 맞춘다. 각 음원의 피크보다 25 dB 이내인 첫 샘플은 봉인탄 16.6 ms, 압송탄 21.1 ms다. FFmpeg 디코딩, WAV 포맷, 샘플 피크와 클리핑 0개를 확인했다.
- Earshot 자동 분석은 봉인탄에서 빠른 스침과 짧은 타격, 압송탄에서 둥근 노크 계열의 단발을 확인했다. 사람의 스피커 청취와 실제 Unity·기기 믹스 검증은 대기 중이다.

## 2차 납품 — 실제 공격·이동 발동

| 제품 큐 | 납품 WAV | 길이 / 피크 | 연결 시점 |
| --- | --- | --- | --- |
| `BasicImpact`, `Run.Step == 1` | [회수봉 1타 A](../../AssetSources/Voice/INT-096/int096-staff-swing-1.wav) | 170 ms / −12.44 dBFS | 1타 시작 후 162.5 ms. |
| `BasicImpact`, `Run.Step == 2` | [회수봉 2타 B](../../AssetSources/Voice/INT-096/int096-staff-swing-2.wav) | 310 ms / −14.14 dBFS | 2타 시작 후 118.75 ms. 콤보 시작 기준 418.75 ms. |
| `supervisor-pulse`, `int077-clamp-pulse`, `int077-rotor-pulse` | [압력 충격파](../../AssetSources/Voice/INT-096/int096-pulse-active.wav) | 187 ms / −10.50 dBFS | 각각 경고 시작 후 900/1000/900 ms, 실제 `ResolvePulse`의 공격 판정 시 한 번. |
| `patrol-marked`, `patrol-ordinary`, `supervisor-dash`, `int077-rotor-lateral` | [적 구동음](../../AssetSources/Voice/INT-096/int096-motor-active.wav) | 287 ms / −13.71 dBFS | 경고 시작 후 800/800/1100/700 ms, 실제 돌진 또는 횡이동 발동에 한 번. |

- 회수봉 A·B는 사용자가 각각 1타·2타로 선택했다. SHA-256을 대조해 원본과 일치한다. 전투 중 `BasicImpact`에서 바람 소리를 재생하므로 헛스윙에도 들리며, 기존 파괴 지형 소비자와 적 HP 명중음은 그대로 사용한다.
- 압력음은 플레이어가 범위 밖이거나 회피해도 실제 충격파가 발생한 순간에 낸다. 구동음은 충돌음과 분리되며 무피해인 회전기 횡이동에도 사용할 수 있다. 회전기의 후속 충격파는 첫 횡이동 경고 시작 기준 2200 ms에 별도 발동한다.
- 압력·구동은 현재 `AttackLaunched`에 발행되지 않는다. 코딩에서는 실제 모델 발동 이벤트를 사용한다. 50 ms 압력 발동을 한 틱이 지나쳐도 각 공격 인스턴스당 1회 전달되고 방 교체·재시작에서 과거 큐가 다시 재생되지 않는지 확인한다. 피격 여부 및 VFX 프레임 재생 횟수에 의존하지 않는다.
- 새 압력·구동음은 단발 트림, 짧은 페이드와 각각 피크 정규화를 적용했다. 파일 시점 0이 실제 발동 시점이며, 피크보다 25 dB 이내인 첫 샘플은 압력 3.0 ms, 구동 4.8 ms다. 네 파일의 디코딩과 포맷을 확인했고 클리핑은 0개다. [큐 매핑 및 검증 데이터](../../AssetSources/Voice/INT-096/attack-active-cues.json)

## 소스에서 확인한 기준

| 공격 ID | 소스에서 확인한 분류 | SFX 매핑 시 확인할 사항 |
| --- | --- | --- |
| `sealer-purple-shot` | `PurpleSealer.json`의 보라 봉인탄. 경고 0.9초, 흡수 가능 | 적 탄 생성 순간이 1차 후보 지점이다. 흡수 성공과 재발송에는 이미 선택한 C·A가 있다. |
| `sealer-shot` | `WarehouseSealer.json`의 빨간 봉인탄. 경고 0.9초, 회피 대상 | 적 탄 생성 순간에만 매핑한다. 경고 또는 같은 탄의 지속 VFX에서 반복 재생하지 않는다. |
| `int077-pressure-shot` | `EnemyMotion/Expansion.json`의 흡수 가능 압송탄. 경고 1.1초 | 봉인탄보다 묵직한 단발이 필요한지 실제 사용 경로와 아트 큐를 대조한다. |
| `seal-return` | 봉인탄·압송탄에 기록된 재발송 ID | 현행 재발송 A를 유지한다. 적 발사음과 별개다. |

- `DeliveryRun.LaunchProjectile`은 실제 투사체를 목록에 추가한 직후 `AttackLaunched`를 보내며, 이 경우 `IsResend`는 `false`다. 경고 시간은 발사 시점을 다시 계산하는 타이머로 쓰지 않는다.
- `DeliveryAttackLaunch.SourceKind`는 `projectile` 같은 계열값이다. 발사 이벤트에 공격 정의 ID 필드가 없으므로 봉인탄과 압송탄을 구별할 경우 `SourceInstanceId`와 실제 투사체의 `Attack.Definition.id`를 대조하는 방안을 코딩에서 확인한다.
- 현행 `DeliveryViewMailboxAudio`의 흡수 C·재발송 A, `DeliveryViewHitFeedback`의 적 명중음, 선택이 끝난 회수봉 1타 A·2타 B를 재사용 대상으로 기록한다. VFX가 여러 프레임 남아도 신규 발동 큐는 실제 발사 또는 공격 발동에 한 번만 낸다.

## 통합 검증과 남은 항목

- 제품 편입은 두 매핑 JSON의 납품 WAV 경로를 사용한다. `raw/`는 생성 근거이며 임포트 대상은 위 표의 6개다. 아트 큐와 표의 발동 경계를 통합 시 대조한다.
- 검증은 FFmpeg 디코딩·파형·Earshot 분석까지 수행했다. 실제 사람의 청취, 제품 Unity 실행, 기기 믹스는 코딩·통합 담당의 별도 검증이다. 렘 피격 후보는 사용자 선택이 진행 중이며, 이번 공격 발동 WAV에 섞지 않았다.
