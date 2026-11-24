# CODE-027 공격 정의·개별 실행·다중 적 흡수

## 결과

2026-11-18 KST 코딩 담당 Codex 작성. 기준 `D:/StealTheMove`, `develop`, `587bd3e` 위 현재 변경이다. [CODE-027 카드](../tasks/CODE-027.md)의 코드 구현은 **통합 대기**를 요청한다. AGENTS, 코딩/RPG 코딩 지침, GAME/TASKS, AI_VERIFICATION_GUIDE, DES-051 확정 절과 INT-041 인계를 읽고 기존 파일을 보존했다. 공용 HuntView·씬·에셋 교체·GAME/TASKS는 수정하지 않았다. 신규 규칙 검사는 코딩 하위 담당에게 독립 파일로 배정했다. [하위 검증 인계](CODE-027-tests.md)

사용자 확정은 패배 시 입구부터 새 출정, 살아 있는 출정의 HP·미사용 보관·방 진행 이월이다. 보급30% 및 보스120/48은 통합의 초기 검수값이다. 이번 카드는 전투 계약과 다중 적 검수까지만 구현하므로 지역 재시작·보급·보스 수치·문·미니맵을 구현했다고 보고하지 않는다. AI가 코드, 검사, 격리 실행과 캡처 검토를 수행했으며 사용자의 실제 플레이 판단을 추정하지 않았다.

## 실제 변경 파일

| 경로(Huntbound/Assets 기준) | 실제 변경 |
| --- | --- |
| `Scripts/Delivery/DeliveryAttack.cs` + `.meta` | 공격/재발송 정의, 실행 ID·소유 적·세대·취소/완료 상태, 보관 기술 모델 추가. 실행은 정의와 재발송의 스냅샷을 가지며 보관함은 원본 실행 ID와 독립 재발송 데이터를 보관한다. |
| `Scripts/Delivery/DeliveryConfig.cs` | `attacks`, `resends`, `enemyPattern` 로드·참조 검증. 기존 전역 적 돌진/재발송 수치를 제거해 정의 하나에서 읽는다. 중복/빈 ID·잘못된 참조·미지원 종류·비유한/비양수 기하·보라/빨강 스타일 불일치를 거절한다. |
| `Scripts/Delivery/DeliveryRun.cs` | BeginEnemyAttack으로 실행 생성, 패턴 목록으로 예고/발동. 접촉 계산·적 피해·재발송이 실행 데이터 사용. AbsorbCandidate를 공개해 같은 후보를 UI와 입력이 읽는다. 후보는 가장 빠른 접촉, 동률은 기존 안정 적 ID 기준. 선택 실행만 취소/저장한다. 방 경계에서는 이전 실행을 무효화하고 미사용 보관은 유지한다. |
| `Scripts/Delivery/DeliveryView.cs` | ID별 적/그림자/위험 범위/기호를 생성·갱신·제거한다. Warning과 Charge 모두 해당 실행을 표시한다. 보라 [봉투], 빨강 /// [위험], 선택 후보 > < 및 렘 옆 순간 신호를 데이터로 연결한다. 보관 중/공중제비 중에도 다른 공격의 종류 색은 바뀌지 않는다. 선택 후보가 있을 때만 버튼에 ‘지금 흡수’. |
| `Resources/Delivery/FirstRoom.json`, `FirstRoom.uss` | 기존 수치 그대로 지정/일반 돌진과 재발송을 등록. 지정 돌진은 보라색으로 변경. 신호 문구/기호/스타일 추가. 기본 첫 방은 기존 한 기로 유지한다. |
| `Editor/Delivery/DeliveryVerify.cs` | 기존 166검사의 fixture를 새 데이터/API로 이행. 임의 Marked 플래그 대신 실제 공격 실행을 만든다. 기존 콤보/흡수/보관/재발송 기대값 유지. |
| `Editor/Delivery/DeliveryAttackVerify.cs` + `.meta` | 신규 54검사. 등록 오류, 보라2+빨강1, 동률/사망/패턴 교체, 스냅샷, 원본 없는 보관, 한 번 소비/피해, 179/180/181ms와 프레임률. |
| `Editor/Delivery/DeliveryPlayVerify.cs` | 기존 타이틀/포인터/흡수 아트 회귀를 유지하고 실제 패널 포인터로 다중 적 고정 검수방을 실행. 화면 안 후보 신호 검사와 캡처 추가. |

전투 입력에서 기본 Clickable을 제거한 INT-040 수정과 특수 포인터 누름/해제/취소 처리를 유지했다. 가로 2단 프레임·190ms 흡수 창·재시도0ms·다른 공격 보호180ms·공중제비420ms·착지/해제 뒤 새 입력 규칙은 유지한다. 재발송 지속시간도 기존 **0.28초**다. 투사체 등 검증되지 않은 종류는 현재 등록할 수 없다(`kind=dash`만 허용).

## 검증 조건과 실제 결과

공유 Unity는 조작하지 않았다. Unity **6000.4.7f1**, 격리 프로젝트 `evidence/CODE-027/Huntbound`, 실제 기본 씬 Hunt.unity를 사용했다. 원본 Assets/Packages/ProjectSettings와 INT-041 Library 캐시를 복사했다. DeliveryRegression wrapper는 격리 프로젝트에만 둔다. [수정 전 소스/데이터](../../evidence/CODE-027/before/)를 보존했다.

| 실행/행동 | 실제 결과 |
| --- | --- |
| `-batchmode -nographics -quit -executeMethod DeliveryRegression.Run` | 종료0, **규칙474 PASS = 기존 Delivery166 + 신규 공격54 + 기존 Hunt 회귀254**. [rules.log](../../evidence/CODE-027/rules.log) |
| `-batchmode -force-d3d11 -executeMethod DeliveryPlayVerify.Run` | 최종 종료0, **DELIVERY PLAY90 PASS**. 기존 첫 방 포인터 회귀, 가로 2단 좌우 프레임, 흡수 아트, 착지 해제, 두 공략, 완료/재시작/타이틀 귀환/재진입과 다중 적 검수. [playmode.log](../../evidence/CODE-027/playmode.log) |
| 다중 적 고정 fixture | 기본 시작 후 검증 코드만 렘을 원점에 두고 보라 2기와 빨강 1기를 추가한다. 공유 씬이나 기본 출정 구성에는 추가하지 않는다. 가장 빠른 보라 실행 ID가 화면 후보와 동일하고 패널 포인터 누름으로 그 실행만 취소·보관된다. [흡수 전](../../evidence/CODE-027/multi-purple-red-before.png) |
| 다른 공격 피해·발송 | 빨간 돌진이 보호 종료 후 실제 접촉해 HP100→82. 보관 유지, 피격으로 공중제비 그림/이동 중단, 원래 착지 잠금 유지. 새 탭으로 슬롯 한 번 소비, 같은 대상의 가드를 한 번만 차감. [빨강 피해](../../evidence/CODE-027/multi-red-damage.png), [재발송 후](../../evidence/CODE-027/multi-resend-complete.png) |
| 회귀·정적 확인 | 신규 규칙은 30/60/120Hz와200ms delta에서 같은 후보·취소·보관 결과. `git diff --check` 통과. 원본 HuntView는 이번 카드에서 편집하지 않았다. |

위 다중 적/피해 캡처와 가로2타 캡처를 직접 열어 확인했다. 특수 입력은 UI Toolkit 패널 picking 후 합성 PointerDown/Up이다. 실제 손·Android 입력의 실행 근거가 아니다.

## 발견·수정과 재검증

- 신규 D09의 180ms 기대식에서 double .180과 float .180000007 비교로 보호 중이라고 잘못 기대했다. 실제 로그는 정확히 해당 경계에서 HP82였다. 검사에 규칙과 같은 0.1μs 오차를 적용한 뒤 54건 통과. [첫 시도 실패 기록](../../evidence/CODE-027/rules-first-attempt.log). 게임의 보호 시간을 늘리거나 피해를 숨기는 수정은 하지 않았다.
- 새 공격 기호를 RenderTexture에 표시할 때 화면 좌표 투영이 어긋난 것을 캡처 검토로 확인했다. UIDocument 루트는 높이가0일 수 있어 그 크기도 기준으로 쓰지 않고, 카메라 viewport와 실제 panel.visualTree의 크기·root 로컬 변환을 사용했다. 최종 캡처에서 세 공격 기호와 선택 신호를 확인했고 가시 영역 검사도 추가해 Play90 통과. 중간 실행 로그는 `playmode-before-marker-projection.log`, `playmode-panel-root-zero.log`다. 현재 제공 PNG는 최종 수정 후 결과다.
- 최종 로그 시작에 UnityEditor.Search.SearchDatabase의 ArgumentOutOfRangeException이1회 있다. INT-040/041에도 있던 편집기 검색 초기화 스택이며 게임 코드 스택은 아니다. 이후 검사는 모두 종료0으로 완료됐지만 ‘콘솔 무오류’로 보고하지 않는다.

## 파일 반환과 다음 연결

**FirstRoom.json과 DeliveryView.cs를 포함한 이 카드의 파일을 통합에 반환한다.** 이 인계 이후 INT-041 순찰기 아트 교체는 통합 담당이 진행할 수 있다. 현재 JSON의 `enemySprite=HuntExpansion/Art/SignalRoom/patrol`은 그대로다. 다중 적은 모두 같은 참조로 렌더링하므로 경로·임포트·그림 크기/피벗을 바꾸면 1기/3기 양쪽을 다시 확인한다. 새 `.meta`는 해당 파일과 함께 유지한다.

후속 코드의 공격 진입은 `BeginEnemyAttack(enemy, definitionId, warning)`를 사용한다. `Marked`는 읽기 전용이며 실행 스냅샷에서 파생한다. 예고 시작 때 ID와 경로를 만들고, 실제 접촉/판정은 같은 실행 데이터로 처리한다. 후보 조회는 상태를 변경하지 않는다. UI는 `AbsorbCandidate`, `RenderedCandidateId`로 동일 실행을 대조할 수 있다. 개별 적의 공개 위치/Phase 필드는 기존 fixture 호환을 위해 남아 있으나 후속 런타임에서 임의 플래그로 실행 생명주기를 우회하지 않는다.

다음 우선순위는 통합의 아트 교체 뒤 **새 지역 실행·문/방 상태 카드 배정**이다. 현재 ChangeRoom은 오래된 공격을 중단하는 경계 API이며 적 구성·방 상태·HP 이월·맵 저장을 담당하는 지역 관리자가 아니다. 단일 방 Won을 최종 지역 완료로 연결하지 않는다. WH_ 방 ID, NewRun 결정, 보급30%와 보스120/48은 후속 지역 데이터에서 적용한다.

미검증/남은 한계: 실제 Android·멀티터치·대상 플랫폼 빌드, 문 이동·미니맵·보급·보스 플레이는 미검증이다. 현재 신호는 데이터에 연결한 **검수용 텍스트 기호와 색 면**이다. 아트 인계의 열린 봉투 아이콘·바닥 빨강 사선·경계 합성/겹침 가독성을 완성한 결과가 아니므로 아트/통합 후속 검수가 필요하다. 런타임의 실제 한 프레임 UI 갱신 간격과 저사양 장치에서190ms 가독성도 별도 확인한다. APK 추출/배포·자동화 변경은 수행하지 않았다. GAME/TASKS 상태 변경과 최종 완료 판정은 통합 담당에게 요청한다.
