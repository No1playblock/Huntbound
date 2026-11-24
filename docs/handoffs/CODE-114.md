# CODE-114 전투 HUD 조정 인계

- 기획·통합 위임에 따라 D:/StealTheMove develop의 제품 HUD를 수정했다. 사용자 결정은 UX-027 revision-09의 공격·회피·흡수 배치와 체력 초상, 적용 과정에서 재사용할 판·아이콘 선택은 작업자가 맡았다.
- 파일은 `Huntbound/Assets/Scripts/Delivery/DeliveryView.cs`, `Huntbound/Assets/Resources/Delivery/FirstRoom.uss`, `Huntbound/Assets/Resources/Delivery/ActionHud/`의 새 PNG와 고유 .meta 다섯 쌍이다.
- 제품 첫 배달, 장 스테이지·재배달, B 회수, C 봉인전에서 공격 154, 회피 94, 흡수 88 UI 단위를 쓴다. 공격 우하단, 회피 왼쪽, 흡수 위쪽이다. 공격 본체는 기존 회수봉 아이템 원화를 재사용한다. 새 원형 판·회피·흡수·렘 초상·체력 트랙을 실제 UI에 연결했다. 원본과 제품 PNG의 SHA-256이 일치한다. 기존 공격, 회피, 흡수 포인터와 재발송 처리는 기존 버튼에 유지했다.
- 별도 검수 전투와 기존 창고에는 기존 배치를 유지하는 선택 분기가 있다. 첫 배달 외 실제 제품 출정은 이번 검수에서 다시 완주하지 않았다.

## 검증 증거

- Unity 6000.4.7f1 전용 배치 사본과 메모리 저장소에서 실제 Hunt 씬→첫 배달→도입 건너뛰기→전투에 들어갔다. 수정 전 11개, 수정 후 29개 확인과 종료 코드 0을 기록했다. 1920×1080과 1280×720 전후 캡처를 저장했다.
- 새 위치에서 `panel.Pick`으로 세 버튼을 잡고 합성 포인터를 전달하는 실행 검수다. 새 공격은 실제 1타, 회피는 실제 회피 상태로 진행하고 흡수의 PointerDown/PointerUp은 기존 누름·캡처·해제를 확인했다. 보라 공격의 흡수 성공과 재발송, 물리 터치는 이번 실행 범위 밖이다.
- [전후 캡처와 결과 HTML](../reports/CODE-114.html) · [수정 전 로그](../../evidence/CODE-114/before.log) · [수정 후 로그](../../evidence/CODE-114/after.log) · [전용 검증 코드](../../evidence/CODE-114/HudPlayCheck.cs.txt)

## 발견과 수정

- 1920×1080 첫 시도에서 기존 ID 기반 USS가 새 공통 선택자보다 우선해 흡수 버튼이 화면 밖으로 넘었다. 제품 ID에 `left:auto`를 직접 붙여 우측 기준 배치를 적용했다. [첫 실패 로그](../../evidence/CODE-114/first-attempt-alignment.log)
- 같은 우선순위 때문에 기하 검수 통과 뒤 실제 캡처에서 기존 도장/아이콘과 새 아이콘이 겹쳤다. 제품 ID에 새 원형 판을 직접 연결하고 검사도 실제 텍스처 이름까지 대조하도록 수정했다. [수정 중간 캡처](../../evidence/CODE-114/intermediate-legacy-art/hud-1280x720.png)

## 남은 작업

- 미리보기의 중앙 보관함과 분리된 목표 카드, 상단 일시정지 버튼 전환은 이 작업의 첫 배치 검수 뒤 후속 표시 작업이다.
- 테스트 로그에 Unity Editor 검색 인덱스의 ArgumentOutOfRangeException이 남는다. 제품 HUD 검사 결과와 구분한다. 실제 모바일 손잡이·안전영역, Android APK는 미검증이다.
