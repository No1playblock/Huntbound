# VOICE-002 DEAD LETTER SHIFT 전투 효과음 인계

## 결과

- 음성 세션이 폐쇄 우편국 테마에 맞춰 공격, 회피, 피격에 사용하는 기존 Unity WAV 세 파일을 교체했다. 기준 브랜치는 `develop`, 기준 커밋은 `587bd3e`이며 작업 디렉터리는 `D:\StealTheMove`다.
- Node.js로 재단기의 짧은 절단·걸쇠와 봉인 도장의 타격·기계 복귀음을 합성했다. 회피는 earshot의 `swipe/paper` 레시피로 합성하고 FFmpeg로 16-bit PCM에 맞췄다.
- 요청 상태는 **통합 대기**다. 기존 WAV 경로·파일명과 Unity `.meta`를 보존했다.

## 변경 파일과 산출물

| 파일 | 재생 시점 | 길이 | 샘플 피크 | 트루 피크 |
| --- | --- | --- | --- | --- |
| [PlayerAttack.wav](../../Huntbound/Assets/Audio/VOICE-001/PlayerAttack.wav) | 기존 공격 이벤트 | 168 ms | −10.0 dBFS | −9.4 dBTP |
| [PlayerDodge.wav](../../Huntbound/Assets/Audio/VOICE-001/PlayerDodge.wav) | 기존 회피 이벤트 | 235 ms | −13.7 dBFS | −13.7 dBTP |
| [PlayerHit.wav](../../Huntbound/Assets/Audio/VOICE-001/PlayerHit.wav) | 기존 플레이어 피격 이벤트 | 204 ms | −8.0 dBFS | −8.0 dBTP |

## 검증과 인계

- FFprobe로 세 파일의 48 kHz·모노·16-bit PCM 및 길이를 확인했다. 변경 전후 `.meta` 파일 SHA-256이 세 파일 모두 일치했다.
- earshot의 피크 및 클리핑 측정에서 세 파일 모두 클리핑 0샘플이었다. 모델은 최종 회피 후보에 빠른 스침 태그를 부여했다. 재단기·종이·도장이라는 구체적 재질 태그는 강하게 확인되지 않았다.
- Unity의 파일 재임포트 후 기존 전투 이벤트에서 재생되는지 확인한다. 사람의 청취, Unity 실시간 재생 및 Android 확인은 이 작업에서 수행하지 않았다.
