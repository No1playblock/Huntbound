# CODE-035 첫 배달 재시작의 이동 캡처 취소

## 결과와 반환

- 2026-11-19 KST, 코딩대화 Codex. 기준은 `D:/StealTheMove`, `develop` / `587bd3eccf48a95ee826664cc9880160c06860ba` 위 기존 작업본이다. [카드](../tasks/CODE-035.md)·[정적 검토 제안](mail-followup-code.md#2026-11-18-추가-회차--첫-방-재시작의-이동-캡처-경계)·코딩/AI 검증 지침을 읽고 수행했다.
- 수정 전 **두 포인터 합성 UI 이벤트와 정상 Update 경로에서 재현**한 뒤 `DeliveryView.cs`의 첫 배달 Restart만 수정했다. 요청 상태는 **통합 대기**다. **해당 파일의 작성권을 통합에 반환하며 활성 편집은 없다.** GAME/TASKS·다른 원본 스크립트·공유 Editor/씬·기존 meta는 변경하지 않았다.
- 수정 후 포인터19·첫 배달112·창고162 = **Play293 PASS**, 각 종료0. 방향키를 물리적으로 눌러 이동하는 검증과 실기기 멀티터치는 미실행이며 아래에서 별도로 구분한다.

## 재현과 확인된 원인

Unity6000.4.7f1 격리 프로젝트 `D:/StealTheMove/evidence/CODE-035/Huntbound`에서 변경 전 다음을 실행했다.

1. 첫 배달 진입 후 A(id1, touch, primary)의 PointerDown을 가상 스틱 오른쪽에 보냈다. 실제 panel picking과 캡처·포인터ID를 확인하고 정상 `DeliveryView.Update` 프레임으로 이동했다.
2. A를 유지한 채 B(id2, touch, non-primary)의 PointerDown/Up을 실제 재시작 버튼에 보냈다. UI Toolkit Button/Clickable을 통해 Run의 시간0·초기 위치 복귀를 확인했다. 재현 harness에서 Restart 메서드나 클릭 콜백을 직접 호출한 것이 아니다.
3. 재시작 뒤 A의 캡처·이동 ID가 남았고, C(id3)의 새 Down이 거절됐다. 지연 A Move 뒤 정상 프레임에서 새 판의 위치가 변했다. A Up을 보낸 뒤에야 입력이 풀렸다. [변경 전 로그](../../evidence/CODE-035/before-play.log)의 **REPRO16 PASS**는 이 버그와 기존 입력 동작을 관찰했다는 뜻이며, 정상 제품 동작 통과를 뜻하지 않는다.

원인은 첫 방 `Restart`가 예약/특수 입력과 이동 벡터만 초기화하고 스틱의 포인터 캡처·ID를 유지한 것이다. PointerMove의 ID 일치 검사에서 이전 A가 계속 유효해졌고, PointerDown의 기존 ID 검사에서 새 C를 막았다. 기존 창고 재시작의 `ClearWarehouseInput`에는 캡처/ID 해제가 있어 해당 분기를 변경하지 않았다.

## 실제 수정

원본 변경은 `Huntbound/Assets/Scripts/Delivery/DeliveryView.cs` **한 파일**이다. 첫 방 Restart에서 스틱을 찾고, 보유 중인 이동 포인터 캡처가 있으면 해제한 다음 `pointer = null`로 초기화한다. 기존 이동 벡터0·Run 재시작과 특수 포인터/보관 취소는 유지한다. 공용 PointerMove/Up 콜백·공격/저장·창고 이동 규칙은 바꾸지 않았다.

[수정 전 파일](../../evidence/CODE-035/before/DeliveryView.cs)·[세 줄 변경 diff](../../evidence/CODE-035/changes.patch)·[검증본 대조2건](../../evidence/CODE-035/verified-files.json)을 보존했다. 현재 View SHA-256은 `025ABFC06837E4481AEBC1D1D38E36462466601EBDAE211A90215AC9CCE7767E`이며 격리 검증본과 일치하고 기존 meta도 일치한다. Unity 리소스/설정 연결은 추가로 필요하지 않다.

## 실행과 검증 결과

Assets/Packages/ProjectSettings와 패키지 캐시를 새 CODE-035 격리본으로 복사했다. [전용 검사 소스](../../evidence/CODE-035/Code035PointerPlay.cs)는 격리본 Editor에만 추가했다. 원본 Editor 검사는 수정하지 않았다. 각 Play의 `DELIVERY_PLAY_EVIDENCE`는 CODE-035 전용 폴더이며 이전 작업의 PNG를 덮어쓰지 않았다.

공통 명령은 `Unity.exe -batchmode -force-d3d11 -projectPath D:/StealTheMove/evidence/CODE-035/Huntbound -executeMethod <표의 메서드> -logFile <CODE-035 전용 로그>`다. 전용 검사는 변경 전 `CODE035_EXPECT_BUG=1`, 변경 후0을 사용한다. [프로세스 종료 기록](../../evidence/CODE-035/verification-exits.txt).

| 검사 | 결과 |
|---|---|
| 수정 전 `Code035PointerPlay.Run` | **REPRO16 PASS·종료0**. 이전 A 캡처 잔류·새 C 거절·지연 A 이동을 실제 UI 이벤트 경로/정상 프레임에서 관찰. |
| 수정 후 같은 핵심 순서 + 특수 입력 회귀 | **FIXED19 PASS·종료0**. [after-play.log](../../evidence/CODE-035/after-play.log). B 클릭 뒤 A 캡처와 ID 제거, A Up 전 새 C 수락, 지연 A Move의 위치 변화가 허용 오차0.001 이내, 늦은 A Move/Up이 현재 C를 취소하지 않음, C Down/Move 이동·Up 정지. 특수 버튼 A hold→B 재시작의 캡처/pressed/봉투 초기화도 확인. |
| `DeliveryPlayVerify.Run` | **112 PASS·종료0**. [first-delivery.log](../../evidence/CODE-035/first-delivery.log). 기존2단/회피·흡수/보관/착지 후 해제/새 발송·패널 포인터·재시작·귀환 회귀. |
| `DeliveryWarehousePlayVerify.Run` | **162 PASS·종료0**. [warehouse.log](../../evidence/CODE-035/warehouse.log). 실제 방 이동·전투·보급·왕복·완료·패배/새 출정·이전 토큰 거절 등 기존 창고 재시작 회귀. CODE-034가 연결된 최신 원본의 복사본이다. |

수정 전후 [A 지연 이동 캡처 전](../../evidence/CODE-035/before-play/old-A-move-after-restart.png)·[후](../../evidence/CODE-035/after-play/old-A-move-after-restart.png)를 직접 열어 첫 방 화면을 확인했다. 카메라가 플레이어를 따라가므로 이동/차단 판정의 주 근거는 스크린샷의 렘 위치가 아닌 **로그의 캡처/ID·위치 검사와 정상 Update 결과**다. 두 실행의 실제 프레임 delta가 다르므로 이동 속도·성능 비교로 쓰지 않는다.

## 합성 입력과 미검증 경계

- 전용 이벤트는 Unity의 pooled PointerDown/Move/Up 이벤트에 서로 다른 touch ID/primary 속성을 설정해 **실제 panel에서 picking한 요소로 SendEvent**했다. 이벤트 객체 설정에는 reflection을 썼다. 스틱/재시작 로직의 private 입력 필드를 직접 바꾸거나 Restart를 직접 불러 재현하지 않았다. private 포인터는 읽기 관찰만 했다.
- 전용 검사의 첫 타이틀 진입은 기존 Clickable 콜백을 호출했다. 핵심 재시작은 두 포인터 이벤트다. `Time.timeScale`을 단계별로0/1로 바꾸되 실제 MonoBehaviour.Update를 활성화해 이동을 검사했다. 직접 Run.Tick으로 이동을 대신하거나 HP/위치/적 상태를 조작하지 않았다.
- 새 포인터 Up 뒤 ID/캡처가 비고 정상 프레임에서 정지하여 `if (!pointer.HasValue)` 키보드 polling 분기의 잔류 차단이 제거됨을 확인했다. **물리 방향키의 nonzero 축 입력과 그에 따른 이동은 직접 실행하지 않았다.** 키보드 이동 전체를 통과로 올리지 않는다. 이는 통합의 실제 입력 검수 항목이다.
- Android 물리 멀티터치·손 조작 경로 완주·실기기 안전영역·포커스 상실/OS 취소의 모든 조합·플랫폼 빌드·영구 저장은 미검증이다. 기존 Unity Search 인덱싱/라이선싱 진단은 로그에 있어 콘솔 무오류로 보고하지 않는다. APK 추출·배포는 하지 않았다.

## 통합 담당 확인

View 한 파일을 인수하고 재시작의 이동 캡처 취소를 유지한다. 기존 정적 제안의 재현/수정은 이번 실행 근거로 갱신할 수 있다. GAME/TASKS와 타 인계는 직접 수정하지 않았다. 다음 우선순위는 실제 모바일 두 손가락으로 스틱 유지→재시작→이전 손가락 Move/Up→새 입력과, 지원 PC의 방향키 이동을 확인하는 것이다. 사용자 실입력 승인 칸은 **미확인**이다.
