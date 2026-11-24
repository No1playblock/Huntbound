# 전투 HUD 정리 코딩 인계

## 결과
- 2026-11-23 / 코딩 담당 Codex. 상태: 통합 대기. 사용자 전투 HUD 후속 지시를 전투 대화에서 위임받아 구현했다. 별도 작업 ID 배정은 통합에 요청한다.
- 기준 작업 디렉터리 `D:/StealTheMove`, develop/현재 dirty 보존. 기준 커밋은 `evidence/combat-hud-cleanup/source-protection.json`에 기록했다. GAME/TASKS/타 작업 카드 미수정.
- 전투 상단 중복 보관/조준/흡수/위험 문구와 별도 보관판 공간 제거. 임무·진행·선택·라운드·오류·실패 UI 및 지면 예고 유지.
- 보관한 원 몹의 얼굴을 특수 버튼 안에 표시하고 실제 발사/소진/재출정에 기본 흡수 아이콘으로 복귀. 현재 승인 character-v1 원본의 얼굴 영역을 데이터 UV로 재사용한다. 독립된 최신 4종 초상 PNG가 기존 보관칸에 모두 있었다는 가정은 실제 감사와 달랐으므로 새 원화 없이 최신 원본 크롭을 채택했다. 원본 픽셀/GUID는 변경하지 않았다.
- 적 이름/HP의 최소 화면 크기와 대비를 유지하고 밀집 시 이름+바 전체를 가까운 빈 수직 공간으로 분리한다. HP/판정/가시성 조건 변경 없음.

## 소유와 변경 파일
UI 코딩 (1)/(2)의 현재 INT086/090 및 스토리06 닫기/잠금/재료 작업과 경계를 확인하고 HUD 전용 파일을 단독 작성했다. `DeliveryView.cs`는 실제 안전방→전투 재현 중 확인된 헤더 삽입 인덱스 한 줄만 수정하고 통합에 알렸다. 공용 Editor 미조작; 기존 전용 CODE-113 사본만 실행했다.

- `Huntbound/Assets/Scripts/Delivery/DeliveryViewCombatHud08.cs`
- `Huntbound/Assets/Scripts/Delivery/DeliveryViewApprovedUi.cs`
- `Huntbound/Assets/Scripts/Delivery/DeliveryViewHitFeedback.cs`
- `Huntbound/Assets/Scripts/Delivery/DeliveryHitFeedbackSettings.cs`
- `Huntbound/Assets/Scripts/Delivery/DeliveryView.cs`
- `Huntbound/Assets/Resources/Delivery/UiBuilderLayouts/08-CombatHUD.uxml`
- `Huntbound/Assets/Resources/Delivery/HitFeedback.json`
- `Huntbound/Assets/Resources/Delivery/CombatHudPortraits.json` (신규, `.meta` 포함)

기존 메타 7개 동일. 보호용 CombatHud08.uss/메타도 동일. 새 JSON 메타만 생성했다. 180도·사거리1.5, 고정 echo0.9 데이터와 전투 모델·메일 표시 코드는 제품/검증 사본 SHA로 보호한다. 표시는 `button-state-panel-map.json`의 실제 컨트롤/모델 대응표를 따른다.

## 실제 검증
Unity6000.4.7f1/D3D11 전용 사본 batch Play. 실제 렌더 PNG와 모델 상태·합성 포인터를 사용했다. 과거 완료/지급 fixture를 읽어 새 메모리 저장소로만 시험했으며 실제 사용자 저장을 읽거나 고치지 않았다. 아래 경로는 모두 `evidence/combat-hud-cleanup/` 기준이다.

| 검증 | 결과 | 근거와 범위 |
|---|---|---|
| 변경 전 재현 | exit0 / 28 | `before/result.json` — 기존 HUD 4종·소형 화면 |
| 흡수·보관·재발송·입력 | exit0 / 2116 | `play/result.json` — 1920/1280, 최종 HP 겹침 배치/B 문구/nav 수정 전 전체 회귀 |
| 최종 HP 집중 | exit0 / 138 | `health-final/result.json` — 1920/1280/960, 세 적 이름+HP 겹침 0 |
| 최종 실제 진입 1920 | exit0 / 202 | `entries/1920/result.json` — 6개 factory 및 B 선택/C 다음 라운드·오류 |
| 최종 실제 진입 1280 | exit0 / 202 | `entries/1280/result.json` — 동일 6개 factory, 실제 HP 표시 포함 |
| 최종 효과음 회귀 | exit0 / 84 | `audio-regression-result.json` — 흡수/재발송 호출, 실패·재시작; 청취 판정 아님 |

- 전체 회귀: 순찰/봉인/감독/압송 각각 실제 흡수→대기→버튼 놓기→준비→조준→실제 재발송→빈 아이콘→재출정, 텍스처/UV, 원본 크기, 지면 예고, 콤보·흡수/재발송·정지/멀티 입력·실제 HP 감소·실패 모달·5원장 무변경.
- 마지막 변경은 최종 HP 집중 검사와 두 해상도 6진입으로 재검증했다. 앞의 전체 2116개가 최종 수정 후 전부 재실행된 것으로 합치지 않는다.
- 실제 factory는 첫 배달/Main1-2/재배달/B/C/기존 창고. B 첫 전투 후 실제 선택과 C 첫 라운드 후 확인·다음 라운드, C 진입 오류와 재시도 상태 확인. 첫 지급 영수증/보유 장비/강화/잔액 보존, 등록·명시적 Leave는 메모리 저장만 기록. B/C 전체 자연 완주와 신규 정산 지급 검증으로 확대하지 않는다.
- 독립 코드/캡처 검토 `final-review.json/md`: 최신 네 원본 얼굴과 실제 준비/소진 캡처, HP 세 이름+바 겹침0을 별도 대조. 이후 nav 한 줄 수정은 최종 factory 실행에서 검증했다.

## 버그 수정·실패 보존
1. 첫 JSON 크롭을 Unity Rect로 읽어 0 크기가 되어 시작이 실패했다. 명시적 x/y/width/height DTO로 수정 후 전체 회귀 통과. `rejected-first-portrait-rect/` 보존.
2. 960 세 적 밀집에서 이름이 겹쳤다. 바만이 아닌 이름+HP 전체 사각형을 배치하도록 수정 후 3해상도 138검사/실제 PNG에서 분리 확인.
3. 기존 창고 실제 안전방 이동→전투에서 `hudHeader.Insert(2,status)`가 자식 수보다 큰 인덱스로 예외. `Add(status)` 한 줄로 수정. `rejected-entry-navigation-index/` 원본 실패, 최종 두 해상도 factory 통과.
4. 검수 도구 실패는 제품 실패와 구분: 포인터 Up 누락, defeat 모드 이름 오해, warehouse SyncRun 누락/방문 경로 역주행을 도구에서 수정했다. 대응 `rejected-*` 폴더/로그 보존.
5. disabled View 검수 도구가 리사이즈 후 렌더를 반복하지 않아 HP가 사라진 캡처가 생겼다. `rejected-*-stale-resize`, `rejected-entry-stale-layout-1920/1280`는 최종 채택 안 함. 매 프레임 실제 Render와 화면 안 적의 바/이름 visible 검사를 추가하고 최종 진입 각202개를 재실행했다. 게임 시뮬레이션 시간은 이 렌더로 추가 진행하지 않았다.

## AI 작업과 사용자 판단
사용자는 중복 상단 문구 제거·원 몹 얼굴을 재발송 위치에 표시·HP 가독성 개선을 확정했다. Codex가 소스/원화 감사, 크롭 데이터·표시 로직·검수 도구 작성, 실제 격리 Play 실행과 PNG 검토를 했다. 별도 감사 에이전트가 원본과 최종 캡처를 읽기전용 대조했다. 도구에 표시되지 않은 모델명은 미확인이다. 새 그림을 제작했다고 보고하지 않는다.

## 통합 담당이 할 일과 한계
- 연결은 제품 경로에 이미 반영됐다. `Delivery/CombatHudPortraits`와 기존 Texture 리소스를 함께 유지한다. HTML `docs/reports/combat-hud-cleanup.html`, 소스 보호 JSON과 state map을 읽고 통합 대기 반영 요청.
- 사용자 실제 단말/물리 멀티터치/safe area/APK/청취 미검증. 960은 HP 밀집/일부 표시 집중 검사이며 모든 factory는1920/1280에서 실행했다.
- 유한한 viewport에 임의 수의 적이 겹치면 항상 빈 영역이 있음을 보장할 수 없다. 이번 실제 세 적 밀집은 세 해상도에서 통과했다. 엄청난 군집의 범용 충돌 회피나 새 장식은 추가하지 않았다.
- 보관 얼굴 신규 원화는 없음. 최신 실제 원본 네 얼굴 크롭을 사용하며 새로운 지원 적은 동일 JSON 매핑으로 추가해야 한다. 모르는 source는 전신 그림을 임의 표시하지 않고 기본 흡수 아이콘으로 안전 복귀한다.
- 다음 우선순위: 통합 검토 및 사용자 실제 화면 확인. 추가 기능/자동화/APK 없음.
