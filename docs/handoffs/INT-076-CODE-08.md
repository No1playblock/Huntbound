# INT-076 08 전투 HUD Unity 적용 인계

## 결과

- 2026-11-22, `D:/StealTheMove/Huntbound`, Unity 6000.4.7f1, `develop` 기준 `587bd3e`. 실제 Hunt 씬의 전투 HUD에 08 분리 아트를 적용했다.
- 체력·임무·보관함과 전투 조작을 UI Toolkit의 안전 영역 아래에 넣었다. 임무 문구는 왼쪽 정렬이며 조작 글자와 아이콘은 각 버튼을 부모로 둔다. 적별 체력·이름·공격 경고와 플레이어 후보 표시는 실제 월드 투영을 사용한다.
- 빈 보관함 전체를 숨긴다. 후보와 저장 아이콘, 발동 준비는 실제 `DeliveryRun`의 상태에서 읽는다. 발동을 시작하면 보관함은 숨고 특수 버튼에 재발송 아이콘이 남는다. 후보 안내가 저장 전 `비어 있음`으로 보이던 문제를 수정했다.
- `deliveryAttack`, `deliveryDodge`, `deliverySpecial`, `deliveryStick`, `deliveryPause`의 기존 입력 계약을 사용한다. 도입 및 입력 해제 대기 중에는 HUD와 월드 체력 표시를 숨긴다. 정지와 복귀에는 기존 입력 가드가 적용된다.

## 변경 파일

| 경로 | 용도 |
|---|---|
| `Assets/Scripts/Delivery/DeliveryViewCombatHud08.cs` | safe area 맞춤, 실제 보관·재발송·스틱 상태 표시 |
| `Assets/Scripts/Delivery/DeliveryViewApprovedUi.cs`, `DeliveryView.cs` | 기존 버튼 ID와 이벤트 연결, 공격 경고의 투영 |
| `Assets/Scripts/Delivery/DeliveryViewHitFeedback.cs`, `Assets/Resources/Delivery/HitFeedback.json` | 적 체력 프레임과 이름표·게이지의 위치와 상태 |
| `Assets/Resources/Delivery/CombatHud08.uss` | 조작 버튼 경계, 아이콘과 문구 상대 배치, 상태 아트 |
| `Assets/Resources/Delivery/UiKitV3/UX029/Combat08/`, `Catalogs/Combat08.json` | PNG 44개와 새 Unity 메타, 공용 정확 일치 리소스 재사용 |

## 실제 검증

- 69개 납품 SHA-256과 가져온 PNG 44개의 해시 및 새 GUID를 확인했다. [정적 확인](../../evidence/INT-076/08/hud-static-verification.json)
- 변경 전 Unity에서 실제 첫 배달 도입과 대기, 후보, 보관, 재발송, 입력 차단을 확인했다. 기준 화면에는 빈 보관함이 보였고 후보에서 기존 보관 문구가 남았다. [변경 전 감사 로그](../../evidence/INT-076/08/before/audit.txt)
- 첫 적용에서는 체력 프레임 이미지가 붉은 잔량을 덮었고 임무판의 자체 표식 위에 기존 아이콘이 겹쳤다. 체력 채움을 프레임 위로 옮겼으며 임무 텍스트의 시작 위치를 내장 표식 오른쪽에 맞췄다. 보관함 제목 줄 높이도 게임 화면에서 측정한 글자 높이에 맞췄다.
- 1920×1080과 1280×720 격리 Play Mode에서 08·09 합계 258개 검사를 통과했다. 실제 첫 배달 출정, 돌진 후보 표시, 흡수, 놓기, 재발송 준비, 발동 즉시 보관함 닫힘, 스틱 움직임·취소와 일시정지 입력 차단을 확인했다. 검증 코드가 실제 전투 및 도입 시계를 가속했다. [최종 감사 로그](../../evidence/INT-076/08/after/audit.txt) · [1280×720 재발송 준비](../../evidence/INT-076/08/after/1280/08-resend-ready.png) · [1920×1080 후보](../../evidence/INT-076/08/after/1920/08-candidate.png)
- 1-2 재배달 첫 방의 실제 보라 봉인탄으로 추가 검사 60개를 통과했다. 후보 아이콘, 터치로 흡수한 발사체의 원본 ID, 손을 뗀 뒤 준비 상태, 새 터치로 같은 원본을 재발송하는 동작을 두 해상도에서 확인했다. [투사체 감사 로그](../../evidence/INT-076/08/projectile/audit.txt) · [1920×1080 봉인탄 준비](../../evidence/INT-076/08/projectile/1920/08-projectile-ready.png)
- 열린 화면을 1600×720으로 바꾼 추가 검수에서 08·09 합계 139개를 통과했다. 모서리 조작 버튼을 안전 영역 기준으로 배치하고, 아이콘과 문구의 부모 경계를 확인했다. [와이드 Play Mode 감사 로그](../../evidence/INT-076/08/wide/audit.txt)
- 실제 제품 에디터에서 스타일, 카탈로그 리소스와 메서드 연결이 로드됐고 콘솔 오류가 0건이었다. [제품 에디터 확인](../../evidence/INT-076/08/product-editor-verification.json)
- 격리 에디터는 변경 전과 후 모두 Play Mode를 끝낸 뒤 Unity 검색 인덱싱에서 `ArgumentOutOfRangeException`을 남겼다. 각 검수의 게임 씬 실행, 캡처, 검사 결과와 종료 코드는 정상이다. [격리 에디터 로그](../../evidence/INT-076/08/after.log)
- Android 기기 입력과 APK는 실행 범위에서 제외했다.
