# CODE-069 전투 조작 HUD 액션 링

## 결과

- 코딩대화 Codex, 2026-11-20 KST. **통합 대기**. [작업 카드](../tasks/CODE-069.md)의 일회성 작업이며 자동화 중지를 유지했다.
- 기준 `D:/StealTheMove`, `develop`, `587bd3eccf48a95ee826664cc9880160c06860ba` 위 기존 변경. AGENTS·GAME/TASKS·코딩/RPG 전투/UI·AI_VERIFICATION_GUIDE·UX-022 batch01 인계를 확인했다. 기존 UI Toolkit과 `create-game-assets`의 자산 정규화 절차를 적용했다.
- UX-022의 실제 액션 링을 공격·회피·흡수/재발송 버튼에 연결했다. 기존 아이콘·문구·입력 영역과 크기104/96/116, 패딩·마진·위치를 유지했다. C# 입력·Lock 규칙을 추가하지 않았다.
- **공유 DeliveryView/HuntView·CODE-067·HitFeedback·씬·APK는 수정/실행하지 않았다.** 공유 에디터를 조작하지 않고 독립 evidence 프로젝트만 실행했다.

## 제품 파일과 연결

기존1파일과 신규7파일, 총8파일이다.

| 경로 | 변경 내용 |
|---|---|
| `Huntbound/Assets/Resources/Delivery/FirstRoom.uss` | 액션 버튼3개의 배경 참조를 전용 합성 텍스처로 변경. 전체 배경 크기100%와 중앙 정렬만 조정 |
| 같은 폴더 `ActionHud.meta` | 신규 폴더 GUID |
| `ActionHud/attack.png`, `.meta` | 링 + 기존 `hud-postmark.png` |
| `ActionHud/dodge.png`, `.meta` | 링 + 기존 `hud-dodge.png` |
| `ActionHud/special.png`, `.meta` | 링 + 기존 `hud-mail.png` |
| `evidence/CODE-069/` | 시작 사본/해시, 독립 Unity 프로젝트·검사 소스, 전후 캡처/측정, 패킹 스크립트·출처/해시 manifest·검증 로그 |

기존 Button은 배경 한 장에 아이콘을 그린다. 배정 범위가 USS/텍스처이므로 새 자식 Image나 런타임 C# 대신 **기존 링과 아이콘을 256×256 한 장으로 기계적으로 패킹**했다. 이미지 생성이나 원본 리터칭이 아니다. 글자는 PNG에 굽지 않고 기존 Button.text를 유지한다. 원본 링/아이콘/메타를 보존했다.

패킹은 `pack-hud.py`, 실제 원본·출력 SHA256과 아이콘 배치 좌표는 `hud-manifest.json`에 있다. 기존3px border 안쪽 영역을 기준으로 공격/회피 아이콘36, 특수40과 위쪽12의 비율을 맞췄다. 링 바깥 영역과 아이콘이 없는 픽셀은 원본 링 그대로이며 이 조건도 검사했다. 새 PNG는 sRGB·Bilinear·Clamp·무압축·밉맵없음·Read/Write꺼짐의 Texture2D다. 9-slice나 Sprite border를 쓰지 않는다. 세 텍스처와 메타, USS를 함께 인수하며 씬 변경은 필요 없다.

hover/active/focus/disabled 및 `delivery-first-ready/held/locked`의 기존 USS 배경색·테두리·tint·글자 색은 유지했다. 별도 상태 PNG를 강제로 적용하거나 신규 입력 상태를 추가하지 않았다. 같은 특수 봉투 아이콘을 유지하고 흡수/버튼 놓기/재발송의 기존 실제 문구가 상태를 설명한다. 배경 텍스처이므로 추가로 포인터를 받는 VisualElement가 없다.

## 실제 검증

프로젝트 **`evidence/CODE-069/Huntbound`**, Unity6000.4.7f1, 숨김 batchmode/D3D11. CODE-066 인수 검증본의 Assets/Packages/ProjectSettings를 복제하고 이번8파일만 반영했다. 작업 중인 CODE-067/성장 변경을 섞지 않았다. DeliveryPlayTestProfile 및 중앙 전용 factory가 evidence 안의 저장만 선택한다.

| 검사 | 실제 결과 |
|---|---|
| 변경 전 `baseline-v2.log` | **307 PASS/종료0**, PNG22장. 기존 입력 회귀와 HUD 측정 |
| 변경 후 **`hud-play-v3.log`** | **437 PASS/종료0**, PNG27장. `Code069HudImport.Run`으로3PNG 실제 임포트 후 Play 회귀 |
| `compare-hud.py` → `hud-comparison.json` | **606조건 통과**. 전후 동일18화면·54버튼의 경계/크기/패딩/글자크기·문구·클래스·enabled/pick 결과 동일. 원본 아이콘 해시 및 패킹 영역 밖 링 픽셀/알파 보존 |
| `verified-product-hashes.csv` | 제품8파일 모두 실제 격리 검증본과 SHA256 일치 |

307/437은 프레임·상태 단언 수이며 독립 플레이 완주 수가 아니다. 변경 전/후 중복을 합산하지 않는다. 606은 별도 이미지/측정 비교 조건이다.

기존 첫 배달의 기본1/2타·회피를 통한 실제 제압, 흡수·착지·놓기·새 입력 재발송, 보라/빨간 예고·다중 공격 후보, 재시작·타이틀 복귀·정상 활성 Update를 회귀했다. 일부 검사는 적 위치/타이머를 명시적으로 배치하는 기존 모델 fixture와 UI 콜백을 사용하므로 전체를 무수정 실기기 플레이라고 표현하지 않는다. 새 HUD 검사는 실제 UI Toolkit resolvedStyle과 panel.Pick으로 세 버튼의 크기·화면 내 배치·실제 입력 타깃·링 텍스처 연결을 확인했다. 완료 뒤 의도적으로 숨겨진 조작부는 크기 검사 대상에서 제외한다.

추가 포인터 검사는 실제 진행 시간으로 지정 돌진의 접촉 창까지 기다려 흡수한 뒤, 버튼을 계속 누른 채 착지시켰다. 두 화면비의 ‘버튼 놓기’를 캡처하고 다음을 확인했다.

- 기존 PointerUp 뒤 보관 유지·방향 미리보기·새 입력 재발송.
- 명시적 pooled PointerCancelEvent 뒤 보관 유지·release lock 해제.
- 실제 HasPointerCapture 상태 확인 후 ReleasePointer와 **명시적 pooled PointerCaptureOutEvent**를 전달해 기존 콜백의 lock 해제·보관 유지·새 입력 한 번 재발송.

**자동 운영체제 capture-out 전달을 검증한 것은 아니다.** headless에서 ReleasePointer만 호출한 v2는 이벤트 콜백 전달을 확인하지 못했다. 제품 콜백을 바꾸지 않고 최종 검사에서 이벤트 전달과 콜백 동작을 구분했다. 실기기의 실제 창/터치 capture 전환은 남아 있다.

변경 전 `baseline-v2/first-room-entry.png`와 변경 후 `hud-play-v3/first-room-entry.png`를 직접 열어 같은 버튼 위치에 실제 링이 추가됐음을 비교했다. v2의 `landing-release-required.png`, 최종 v3의 `first-room-wide.png`, `capture-held-before-cancel-16x9.png`, `capture-out-released-20x9.png`, `resend-after-capture-out-16x9.png`도 직접 확인했다. v2/v3 제품 파일은 동일하고 검사 이벤트 전달만 달라졌다. 링·기존 아이콘·‘흡수/버튼 놓기/재발송’ 문구가 읽히는 것을 확인했다. 모든27장/전체 방의 가림 없음까지 주장하지 않는다.

## 실패·수정 기록

1. 최초 `baseline-play.log`는 승리 후 숨겨진 조작부의 resolved 크기까지104/96/116으로 기대해 실패했다. 제품은 바꾸지 않고 하네스에서 실제 display:none 조상을 확인해 숨긴 컨트롤을 제외했다. baseline-v2 종료0.
2. `hud-play-v1.log`는 복제한 이전 검사와 새 임포트 검사 클래스의 이름 충돌로 컴파일 종료1이었다. 새 검사 클래스를 Code069HudImport로 바꿨고 v2/v3에서 컴파일·임포트가 진행됐다. 제품 C# 오류가 아니다.
3. `hud-play-v2.log`는 ReleasePointer 뒤 자동 CaptureOut 콜백까지 기대한 검사에 실패했다. 수정 전 하네스는 `before/harness-v2.cs.txt`다. 제품을 수정하지 않고 v3에서 명시적 이벤트 콜백 회귀로 검증 수준을 구분했고437 PASS였다.

## AI 작업·판단·통합 요청

- 사용자는 실제 UX-022 링 적용·기존 입력/아이콘 보존·격리 두 화면비 확인을 지시했다. 미적 선택 이유나 실행하지 않은 사용자 검수를 추정하지 않았다.
- Codex가 단일 배경 제약에 맞춘 패킹 방식·USS 연결·임포트·검사/비교·이미지 판독·인계를 수행했다. 도구에 세부 모델명이 표시되지 않아 모델명 미확인이다. 새 ImageGen 생성 결과로 보고하지 않는다.
- 이번 제품 변경은 위8파일뿐이다. 시작 Assets 해시와 현재 변화는 `existing-file-changes.csv`에 기록했고 다른 담당의 파일은 복구/수정하지 않았다. 공용 GAME/TASKS와 타 작업 문서를 수정하지 않았다.
- 통합 담당은 이번8파일을 함께 인수하고 **최신 CODE-067 결합판**에서 실제 터치·취소/capture-out·새3방의 HUD를 확인해 상태를 갱신한다. 이번 독립 검사는 진행 중인 CODE-067 최신 C#까지 통합 검증한 결과가 아니다.
- Android 터치/컷아웃, OS capture 전환, 실제 기기 성능·가독성은 미검증이다. 기존 Unity 시작 SearchDatabase/라이선스 진단이 있어 콘솔 오류0으로 보고하지 않으며 최종 검사 완료/종료0을 근거로 한다. 공유 에디터·APK·자동화 재개 없음.
