# 승인 우체통 효과음 C/A 제품 연결

2026-11-23 · 통합 검토 대기. SFX 창구에서 전달한 사용자 선택(흡수C/새 재발송A)을 적용했다. 원본 음원 편집, 전투 판정·입력·모델·원장 변경, UI 클릭/재발송B 추가는 하지 않았다.

## 변경

- `Huntbound/Assets/Resources/Delivery/Audio/`의 두 WAV와 `MailboxCues.json`, 각각의 신규 meta. 원본 SHA256과48kHz mono16 PCM 검사는 `evidence/mailbox-sfx/import-source-check.json`에 기록했다. Unity 임포트의 샘플 수는 C20881(435.020833ms), A18000(375ms)로 확인했다.
- `DeliveryViewMailboxAudio.cs`: 두 독립2D AudioSource와 성공/발사별 중복 방지. C는 실제 흡수 성공을 기존 표시 분기가 처음 관찰한 프레임, A는 기존 AttackLaunched의 실제 IsResend 발사 이벤트에 PlayOneShot을 제출한다. 이미 보관 중인 공격을 재연결할 때 과거 소리를 재생하지 않는다.
- `DeliveryViewMailPresentation.cs`: 초기화/Run동기화/실제 새 성공/해제 경계만 연결. 기존 `Run.Absorbing && Run.StoredAttack != null` 및 새 SourceInstanceId 조건을 재사용했다.
- `DeliveryViewHitFeedback.cs`: 기존 OnDisable에서 오디오 구독 해제. DeliveryRun.cs/DeliveryView.cs는 수정하지 않았다. 처음 검토한 모델 typed흡수 이벤트 추가안은 채택하지 않았다.

## 실제 실행

전용 CODE113 복사본 Unity6000.4.7f1의 `MailboxAudioPlay.Run` exit0, **84검사 통과**. 실제 임포트된 AudioClip과 AudioSource, 현재 DeliveryView를 사용했다. 보라 돌진·봉인탄 성공별 C1회, 실제 재발송별 A1회, 빨강/빈입력/이른·늦은실패/적발사/연타/반복Render/애니메이션종료/재연결/세대재시작/퇴역Run 이벤트의 추가 소리0, 원래 메모리 원장5종 불변을 확인했다.

근거: `evidence/mailbox-sfx/play/result.json`(C4/A2 제출), `play.log`, 같은 폴더 실제1920 PNG, 검수 소스 `MailboxAudioPlay.cs`. 통제된 등록 공격과 모델 시간·합성 포인터 fixture를 사용했으며 자연 스테이지 완주와 구분한다. 사용자 실제 저장은 사용하지 않았다.

이는 **PlayOneShot 제출/이벤트·임포트 검증**이다. 실제 스피커 출력 녹음·사람의 청취·음량 혼합·물리 Android·APK는 미검증이다. C의 표시 관찰 시점과 A의 모델 발사 시점을 같은 이벤트라고 보고하지 않는다. 공유 Editor·자동화·APK 작업은 수행하지 않았다.

최종 파일·검증 연결: `docs/reports/asset-cleanup.html`. 통합 담당이 이 인계의 실제 범위를 검토하고 작업 ID와 완료 상태를 기록한다.
