# CODE-056 저장 없는 중앙 반송국 검수 출정

## 결과

- 코딩대화 Codex, 2026-11-19 KST. 요청 상태 **통합 대기**.
- 기준: `D:/StealTheMove`, `develop`, `587bd3eccf48a95ee826664cc9880160c06860ba`와 CODE-055/UX-020 인수 뒤 미커밋 결합판. [CODE-056 카드](../tasks/CODE-056.md), DES-056/057, GAME/TASKS, 코딩·RPG 콘텐츠/저장 지침·AI_VERIFICATION_GUIDE를 확인했다.
- 중앙 반송국의 **RET_ENTRY→RET_SORT→RET_CONTROL**을 기존 전투/지역 룰로 실행하는 에디터 전용 진입을 연결했다. 진행 바인딩 없이 기본 능력·임시 바닥·기존 적을 사용한다. 제품 타이틀·활동 원장·보상·기존 Verification 의미는 유지했다.
- 코딩 자동화5-2는 일시중지 유지. 공유 에디터·씬·제품 타이틀·진행 모델/보상 설정·DES-057 JSON·GAME/TASKS·타 인계는 수정하지 않았다. APK는 수행하지 않았다.

## 변경 파일과 사용 방법

| 파일 | 변경 |
|---|---|
| `Huntbound/Assets/Scripts/Delivery/DeliveryView.cs` | 에디터 전용 `OpenUnboundVerificationRegion(owner, route)` 추가. 기존 private 진입/초기화에 진행 연결 여부를 전달하고 바인딩 종류까지 기존 뷰 재사용 조건에 포함한다. 무바인딩 검수에서는 축약 HUD를 사용하지 않아 데이터의 무저장 표시를 계속 노출한다. |
| `Huntbound/Assets/Editor/Delivery/CentralReturnPreviewWindow.cs`, `.meta` | 별도 UI Toolkit 검수창과 중앙 route 생성/진입. 제품 목록에 등록하지 않는다. |
| `evidence/CODE-056/` | 변경 전 사본·diff·격리 프로젝트·검사 코드·로그·캡처·원장 감시/해시 |

제품은 View 한 파일 수정과 신규 에디터 파일/메타2개다. `DeliveryViewWarehouse.cs`의 기존 null 바인딩 완료 UI가 데이터 문구/버튼을 정상 처리하므로 수정할 필요가 없었다. 기존 View 메타는 보존했고 새 에디터 메타 GUID는 `3f21fe9a4d5e44e0b32630c5baf7cc4d`다.

사용은 **이미 실행 중인 Hunt 씬의 Editor Play 모드**에서 `Tools > Delivery > Central Return Preview`를 열고 검수 시작을 누른다. 검수창은 Play를 자동 시작하거나 씬을 저장하지 않는다. Play 밖에서는 시작을 막는다. 게임 내 기존 종료 버튼 또는 창의 검수 종료로 뷰를 닫으면 소유 화면을 원래 표시 상태로 복원하고 검수창을 다시 사용할 수 있다. 검수창 자체를 닫아도 활성 검수 뷰를 정리한다.

일반 Hunt 씬의 초기 부팅/타이틀 복구는 기존 제품 동작이다. **이번 무저장 경계는 정상 소유 화면 준비와 테스트 설정 이후, 전용 검수 시작부터 종료·복귀까지**다. 검수 진입/복귀가 제품 타이틀 Refresh/RecoverInterruptedRuns를 호출하지 않도록 했다. 앱 부팅 전체의 저장 동작을 없앤 것으로 표현하지 않는다.

## 분리 계약

- 새 공개 진입은 `#if UNITY_EDITOR` 안에 있고 검수창 파일도 Editor 폴더에만 있다. 전달되는 kind는 Verification, progress는 명시적 null이다. 초기화의 `DeliveryProgressIntegration.Current` 접근은 연결된 기존 경로에서만 평가한다.
- 무바인딩 진입에는 지역이 필수이고 Product는 허용하지 않는다. 같은 modeId라도 연결/무바인딩 종류가 다르면 기존 뷰를 재사용하지 않는다. 기존 제품/Verification 래퍼는 기본값으로 종전 진행 연결을 유지한다.
- 전용 진입은 제품 복귀 Action을 받지 않으며 내부 종료 콜백도 null이다. 완료/실패/Restart/Close는 기존 세션의 null ProgressBinding 분기로 메모리 상태만 처리한다. 새 프로필·중앙 영수증·보상 계약을 만들지 않는다.
- route는 `central-return-main`, `Delivery/CentralReturnRegion`, `Delivery/CentralReturnEncounters`, showMinimap=false다. 제품 DeliveryEntry/Progression에 추가하지 않는다. 기존 임시 감독기·봉인기·순찰기만 사용하고 분류기 환경 아트는 연결하지 않는다.
- 검수 표시는 Settings.title/objective/failed/completed 등 DES-057 표현을 그대로 사용한다. 완료는 별도 ‘기록 전달 확인’ 동작이며 영수증/획득으로 표시하지 않는다. 기본 HP/공격·빈 보관으로 시작하고 소유/장착 배지 효과는 적용하지 않는다.

## 실제 검증

Unity6000.4.7f1/D3D11, **`evidence/CODE-056/Huntbound` 복제 프로젝트만** 실행했다. 정상 앱 시작을 위한 전용 테스트 프로필을 먼저 설치하고, 검수 측정 경계 전에 별도의 저장 감시 프로필로 바꿨다. 실제 사용자 저장을 연결하지 않았다.

| 검사 | 실제 결과 | 근거 |
|---|---|---|
| 실제 C# 지역/조우 로더·제품 미등록·에디터 API | 3 PASS, 컴파일/실행 종료0 | `evidence/CODE-056/compile.log`, `Code056Compile.cs` |
| 중앙 3접근 완주·실패/재시작/복귀·기존/없는 저장 감시 | **201 PASS**, 카메라 기준점10,233회, PNG29장, 종료0. 진행 읽기 시도0/쓰기 시도0 | `central-v2.log`, `central-v2/`, `Code056CentralPlay.cs` |
| 실제 에디터 검수창 버튼·창 닫기 | **15 PASS**, 종료0. 진행 읽기 시도0/쓰기 시도0 | `window-v1.log`, `window-v1/store-proof.txt`, `Code056WindowPlay.cs` |
| 기존 Product 격자 지급·비교·장착·새 출정 회귀 | **79 PASS**, 종료0 | `product-regression.log`, `product-regression/`, `Code056ProductRegression.cs` |
| 파일 보존/결합 | 시작134파일 중 View만 변경/133개 동일. View·새 에디터·중앙 데이터/메타·진행/제품 설정 등17파일 root/clone17/17 동일 | `baseline-comparison.json`, `verified-files.json` |

Play 합계 **295 PASS = 201+15+79**이며 C# 로더3개는 별도다. 실패한 감시 설정 실행은 합계에서 제외했다. assertion 수이며 사람이 터치한 횟수가 아니다.

### 중앙 실제 전투

- 같은 기본 HP100 안전 입구에서 흡수 없는 평타/회피, 흡수·재발송, 측면 봉인기 우선의 세 접근을 실행했다. 실제 모델 이동으로 RET_D01→접수실 제압→RET_D02→임시 감독기 제압→기록 전달 확인을 진행했다. HP·적 위치·공격 시각·피해를 주입하지 않았다.
- 기본 접근의 접수실/감독기는 Special0으로 제압했다. 측면 우선 접근은 접수실의 첫 제압 대상이 실제 sealer였음을 확인했다. 흡수 접근은 실제 후보에서 저장/착지/새 입력 재발송을 사용했다. 세 접근의 제압/방 전이/마지막 별도 완료가 통과했고, 완료 재확정은 실패하며 ProgressReceipt는 없다.
- 순찰기 보라 예고와 봉인기 두 빨간 사선은 원래 시차 때문에 별도 시점에서 두 화면비로 캡처했다. 보스의 보라 돌진/빨간 충격파, 완료·실제 피격 HP0 실패·실패 후 Restart·입구 포기·재진입도 확인했다. Restart는 새 runId/입구/기본 HP/빈 보관으로 돌아갔다.
- 정상 Update를 켜고 Time.timeScale=0에서 명시적 모델 Step/합성 입력과 UI 콜백을 사용했다. 화면비·상태 변경 후10 Editor프레임을 기다린다. 실제 손 조작이나 실시간 난도 승인으로 표현하지 않는다.

### 쓰기0 감시와 원장 보존

기존 원장 표본은 유효한 실제 파일 저장에 모델 fixture로 본선 해금·배지 지급/장착·Exploring·Eligible 기록을 넣어 만들었다. 설정 이후에는 Current의 저장 프록시를 **Read/CompareExchange를 시도하면 계수 후 즉시 예외를 던지는 상태**로 고정했다. 중앙 검수 전 구간에서 두 시도 모두0이었다.

원본 JSON·bak·lock의 파일 목록/바이트 해시가 전후 같고 별도 읽기 전용 audit의 revision/영수증/보유/장착/Exploring·Eligible Snapshot도 같았다. audit는 Current 프록시를 우회해 검사 파일만 읽으며 저장하지 않는다. 없는 프로필 표본도 같은 감시를 걸고 완주 외 실패/Restart/포기/재진입 후 신규 파일0을 확인했다. 검수창 표본은 완주 배지가 장착된 별도 fixture로 기본 HP/효과 미적용도 확인했다.

테스트 설정용 프로필 초기화·fixture 생성/별도 audit 읽기와 검수 접근0을 구분한다. Product 회귀는 자기 전용 파일에 실제 지급/장착을 쓰는 정상 경로이며, 그 쓰기를 검수0회 수치에 섞지 않는다. Product 회귀의 선행 본선 해금만 모델 fixture이고 두 격자 지급은 실제 전투·UI 완료였다.

에디터 창 검사는 CreateGUI로 생성된 실제 시작/종료 버튼의 합성 콜백, 활성 중 중복 시작 금지, 정지 후 재진입, 창 닫기의 뷰 정리를 실행했다. UI 상태 갱신 함수도 명시 호출했으며 물리 마우스/창 포커스 체감을 검증한 것으로 표현하지 않는다.

## AI 작업·실패 기록·한계

사용자/통합이 무바인딩 검수 범위와 파일 소유권을 지정했다. 코딩 AI가 진입/에디터창·로더/버튼/제품 회귀 검사와 격리 실행을 작성했고 하위 코딩 에이전트가 중앙 전투/저장 감시 검사 작성 및 읽기 전용 경계·이미지 검토를 맡았다. DES-057 데이터/밸런스는 그대로 사용했다. 사용자의 플레이 성공이나 난도 채택 이유를 추측하지 않았다.

첫 `central-v1.log`는 검수 시작 전, 감시용 DeliveryProgress를 구성하는 생성자의 정상 사전 Read까지 차단해 설정 단계에서 종료1이었다. 제품 검수 진입의 저장 접근이 아니다. 생성자 검증 후 프록시 계수를 초기화하고 감시를 켜도록 **검사 코드만** 고쳤다. 수정 전 소스는 `central-v1/Code056CentralPlay.cs`에 보존했다. 같은 코드/데이터의 v2는201 PASS와 검수 경계 Read0/Write0으로 종료0이다.

직접 연 `central-v2`의 입구16·두 사선20·빨간 충격파16·완료20에서 무저장 안내·렘/기존 적·출구/예고/완료 문구가 보였다. 하위 검토자는 입구16·두 사선20·완료20·실패20도 직접 확인했다. 긴 사선의 한 끝이 HUD 뒤로 이어지는 부분은 남으므로 예고 전체의 HUD 교차0을 주장하지 않는다. 임시 바닥/기존 감독기는 의도된 검수 상태이며 완성 중앙 구역 아트가 아니다.

Unity SearchDatabase 초기화의 기존 ArgumentOutOfRangeException과 라이선스 handshake 진단이 로그에 있다. 최종 C# 오류는 없고 각 검사 완료/종료0으로 판정했다. 콘솔 오류0으로 보고하지 않는다. Player 빌드·물리 터치/실기기·저사양 성능·실제 사용자 원장·완성 아트/난도 승인은 미검증이다.

## 통합 담당에게

1. View 변경과 에디터 파일/메타를 검토해 CODE-056 통합 대기 전환을 요청한다. DES-057 JSON은 변경하지 않고 현재 파일을 사용한다.
2. 통합 담당의 소유 에디터에서 위 메뉴 경로로 별도 검수창과 실제 손 조작을 확인한다. 자동 Play 진입/제품 목록 등록은 하지 않았다.
3. 다음 우선순위는 3접근의 사람 판독/퇴로·체감 검수와 필요한 후경 아트 배치다. 중앙 정식 해금·완료 원장·보상은 별도 배정 전까지 추가하지 않는다. GAME/TASKS의 최종 판정은 통합 담당에게 맡기고 코딩 자동화5-2는 일시중지를 유지한다.
