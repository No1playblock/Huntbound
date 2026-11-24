# INT-099 렘 좌우 달리기·대기 Unity 연결

## 결과

- 2026-11-24 코딩 담당. 확정된 좌우 달리기 각 10컷과 적용 요청에 포함된 최신 좌우 대기 각 4컷을 Unity 표시 경로에 연결했다.
- 작업 기준은 [작업 카드](../tasks/INT-099.md), [이전 걷기·공격 연결](lem-approved-unity.md), [아트 인계](lem-approved-motion-followup.md)다.

## 연결 범위

- `Huntbound/Assets/Resources/Delivery/LemApproved/`의 새 `run-left`, `run-right`, `idle-left`, `idle-right`에 원본 PNG와 새 meta를 등록했다. 원본 896×640, 좌상단 발 피벗 (427,566), Unity 발 피벗 (427,74), PPU100이며 좌향과 우향에 각 원본을 사용한다.
- `Clips.json`에 440ms 달리기, 1120ms 대기 및 기존 최고 이동 속도의 0.90 경계를 기록했다. `DeliveryView.cs`와 `DeliveryViewApprovedLem.cs`가 실제 변위와 경과시간을 읽어 수평 방향에서만 Run을 선택한다. 부분 입력은 기존 Walk, 벽이나 입력 해제에서 변위가 멈추면 마지막 방향의 Idle을 재생한다. 기존의 사선 표시를 보존한다.
- 모델·입력 바인딩·피해 판정·이동 속도·기존 공격 및 걷기 에셋 GUID는 유지했다. 대기와 달리기 시간표는 원본 프레임의 hold를 그대로 사용한다.
- 제품 검수는 별도 Unity 6000.4.7f1 프로젝트 사본에서 한다. 공유 Unity 인스턴스와 APK는 작업 대상에 포함되지 않는다.

## 근거

- [원본·등록 대조](../../evidence/INT-099/code/art-source-audit.json)
- [검증 하네스](../../evidence/INT-099/code/LemRunIdlePlay.cs)

## 실제 검증

| 검증 | 결과 | 근거 |
|---|---|---|
| Unity 6000.4.7f1 격리 Play | 프로세스 exit 0, 361개 검증 통과 | [Play 결과](../../evidence/INT-099/code/native-v4/result.json), [로그](../../evidence/INT-099/code/native-v4.log) |
| 좌우 대기·걷기·달리기 | 실제 UI Toolkit 조이스틱 누름·끌기·떼기에서 가득 밀면 달리기, 반쯤 밀면 걷기, 떼거나 벽에 막히면 대기. 양방향 원본과 모델 발 위치 대조. 물리 키 대신 키보드와 같은 정규화 ±1 벡터를 모델에 입력해 확인 | [달리기 GIF](../../evidence/INT-099/code/playback/run-native-both.gif), [대기 GIF](../../evidence/INT-099/code/playback/idle-native-both.gif), [실제 화면 비교](../../evidence/INT-099/code/playback/native-contact.png) |
| 에셋 등록 | 신규 28 PNG SHA·GUID·896×640·PPU100·발 피벗 검증. 기존 걷기 및 공격 38 PNG/GUID와 기존 카탈로그 항목 보존 확인. 격리 실행 사본과 제품 원본 SHA 동일 | [실제 임포트](../../evidence/INT-099/code/native-v4/imported28.json), [검증 요약](../../evidence/INT-099/code/verification.json) |
| 기존 공격·회피·흡수·재발송 | 양방향 첫 타격 162.5ms, 현행 설정의 콤보 연결 537.5ms 및 연결 후 두 번째 타격 118.75ms, 사선 4개, 회피 취소, 흡수·재발송 및 900ms 잔상 검증 | [Play 결과](../../evidence/INT-099/code/native-v4/result.json) |

GIF는 실제 1920×1080 Play를 모델 시각 기준으로 샘플링한 컷에서 화면을 잘라 좌우로 배치했다. 단계별 전체 장면은 같은 실행 폴더의 원본 PNG에서 볼 수 있다. 능동 입력은 실제 UI 이벤트를 사용했으며, 재현 가능한 비교를 위해 테스트 적과 체력을 모델 생성 전에 설정했다. 자연 캠페인, 물리 키보드·터치, Android 기기 및 빌드는 미검증이다.

초기 격리 실행은 라이선스 IPC에서 지연되어 중단했다. 이어 테스트 하네스의 미사용 참조를 제거했다. 세 번째 시도는 이전 테스트의 고정 공격 연결 시간이 현행 콤보 버퍼와 달라 해당 검증만 실패했다. 제품 공격 경로를 수정하지 않고 하네스가 현행 모델의 유효 연결 시간과 입력 창을 읽게 고친 뒤 최종 361개를 통과했다.

통합 담당에게 아트 목록의 Unity 적용 상태 반영과 카드 완료 전환을 요청한다.
