# CODE-069 전투 조작 HUD 아트 적용

코딩대화 담당. UX-022 batch01의 액션 링을 공격·회피·흡수/재발송 조작 HUD에 적용한다. 현재 아이콘과 표시 이름, 입력 영역·크기·상태·맞춤 아트의 원본을 보존한다. 실제 기존 USS 상태가 있는 경우 연동하고 새로운 C# 입력 상태나 Lock 규칙은 추가하지 않는다. 흡수의 pointer release/capture를 유지한다.

소유 범위는 `Huntbound/Assets/Resources/Delivery/FirstRoom.uss`, 전용 신규 HUD 텍스처와 메타, `docs/handoffs/CODE-069.md`, `evidence/CODE-069/`다. 공유 DeliveryView·CODE-067 진입·HitFeedback·씬·APK는 범위 밖이다. 실제 16:9/20:9 HUD, 기존 공격·회피·흡수 조작과 입력 영역을 격리 Unity에서 확인하고 전후 캡처를 남긴다.
