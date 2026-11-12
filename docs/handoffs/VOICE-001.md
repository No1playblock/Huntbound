# VOICE-001 전투 효과음 인계

## 결과

- 2026년 11월 12일 음성 세션이 [작업 카드](../tasks/VOICE-001.md)의 플레이어 공격·회피·피격 효과음 3종을 합성했다. 사용자 요청에 따라 세 이벤트를 각각 구분했고, 대사는 사용하지 않았다.
- earshot의 합성 레시피 `swish/blade`와 `whoosh_fast/tight`로 공격·회피음을 만들고 FFmpeg로 PCM을 변환했다. 피격음은 Node.js로 빠른 저역 충격을 합성했다.
- 산출물은 모두 48 kHz, 모노, 16-bit PCM WAV다. 이 규격은 작업 카드가 지정한 WAV 안에서 음성 세션이 정한 초기값이다.
- 작업표의 요청 상태는 **통합 대기**다.

## 산출물과 검증

| 파일 | 게임 이벤트 | 길이 | 샘플 피크 | 트루 피크 |
| --- | --- | --- | --- | --- |
| [PlayerAttack.wav](../../AssetSources/Voice/VOICE-001/PlayerAttack.wav) | `PlayerAttack` 스윙 발동 | 185 ms | −10.1 dBFS | −10.1 dBTP |
| [PlayerDodge.wav](../../AssetSources/Voice/VOICE-001/PlayerDodge.wav) | `PlayerDodge` 회피 발동 | 235 ms | −13.0 dBFS | −13.0 dBTP |
| [PlayerHit.wav](../../AssetSources/Voice/VOICE-001/PlayerHit.wav) | `PlayerHit` 플레이어 HP 감소 | 218 ms | −8.0 dBFS | −7.6 dBTP |

- FFprobe로 최종 세 파일의 PCM 형식과 길이를 읽었다. earshot `measure`의 클리핑 측정은 세 파일 모두 0샘플이었다.
- 공격·회피의 첫 합성안은 earshot에서 드럼 타격과 유사하게 분류되어 레시피 후보를 같은 길이와 피크로 비교했다. 공격의 금속 스윙 유사도는 z +0.4에서 +2.9로 바뀌었고, 회피의 최종 후보는 빠른 바람 소리에서 z +4.4였다. 피격은 무거운 충격에 z +2.4로 분류됐다. 사람 청취와 Unity·Android 재생 검증은 대기다.
- 최종 SHA-256은 Attack `FD4FD71DC2EA16141E9316F21930D62CABC85E5E18DF9348CAE9F45F08072246`, Dodge `0D02DFB35F41CDCAC8564DAD54E3354658E08D67405C2E8E095DA36FB17108E7`, Hit `AFDBBF805FD4E694ACAA5B50886B777DE58C338106539491007B8B9298B14692`다.

## 통합 담당에게

- 세 파일을 게임 오디오 에셋 경로에 등록하고 각각의 이벤트에서 한 번 재생한다. Attack 파일은 빗나간 스윙에도 사용할 수 있도록 만들었으므로 적 HP가 감소한 `EnemyHit`에 같은 파일을 중복 재생하면 안 된다.
- 실제 전투에서 공격·회피가 연속 발동할 때 음량과 겹침을 확인하고, 피격음은 플레이어 HP가 실제로 줄어드는 순간과 맞는지 확인한다.
