# CODE-041 실제 출정의 해금·배지 정산 연결

## 결과

- 요청 상태: **통합 대기**, 담당 파일 소유권 반환. 코딩 대화, 2026-11-19 KST. 기준 `D:/StealTheMove`, develop / `587bd3eccf48a95ee826664cc9880160c06860ba` 위 기존 미커밋 작업본이다.
- 타이틀은 첫 배달·창고 본선·장신구 격자 세 활동을 유지한다. 본선은 처음부터 가능하고 격자는 본선 완료 **저장** 전 비활성화하며 이유를 표시한다. 본선 감독기 제압만으로 해금하지 않는다.
- 정식 본선/격자의 감독기 제압은 자격만 저장한다. 명시적 완료 확인의 저장 성공 후 지역 완료와 실제 영수증을 표시한다. 격자 영수증은 데이터의 배지 이름·지급량·당시 보유량 전후를 표시한다. 실패/포기/직접 검수에는 배지0이다.
- 같은 출정의 저장 오류 중에는 플레이를 막고 재시도를 제공한다. 완료 응답이 불명인 동안 타이틀 복귀/재시작으로 다른 종결을 쓰거나 새 출정을 만들지 않는다. 재시도로 먼저 같은 종결을 해결한다.
- 기존 저장·공유 에디터/씬·GAME/TASKS·다른 카드·CODE-040 핵심 규칙/저장·UX-011 USS는 수정하지 않았다. 장착/효과/정비·APK는 범위 밖이다.

## 변경 파일과 API

| 파일 | 연결 |
| --- | --- |
| `Huntbound/Assets/Scripts/HuntView.cs` | 정식 타이틀 진입, 잠김 이유, 최근 실제 영수증, 미확정 완료의 명시적 재개·저장 읽기 재시도 |
| `Huntbound/Assets/Scripts/Delivery/DeliveryView.cs` | Product/Verification 진입 분리, 다른 문맥 중복 Open 거절, 저장을 해결한 뒤 Close |
| `DeliveryViewWarehouse.cs` | 실제 영수증/오류 표시, `warehouseProgressRetry`, 미확정 중 컨트롤 차단. 기존 문 라벨 배치 함수는 유지 |
| `DeliveryWarehouseSession.cs` | 출정 등록→실제 보스 자격→완료/실패/포기 저장, 재시작 시 기존 종결 후 새 runId 등록 |
| 신규 `DeliveryProgressIntegration.cs`와 `.meta` | 프로필/라우트 바인딩, 실제 결과 문구, 중단 출정 복구, 로컬 미확정 의도와 재시도 |
| `Resources/Delivery/DeliveryEntry.json` | 로컬 신규 프로필 ID와 잠김·오류·영수증·재시도 문구 |

`DeliveryProgression.json`과 CODE-040의 `DeliveryProgress.cs/DeliveryProgressStore.cs`는 변경하지 않았다. 표시 데이터는 DeliveryEntry에 두어 기존 저장의 계약 해시를 바꾸지 않았다. 맵/활동/버전은 기존 warehouse-main→warehouse-main, accessory-grid→warehouse/version1을 검증한다. 신규 프로필 ID는 DeliveryEntry.profileId의 `862ebd4d-52e4-4e6f-b939-230880ed3634`이며 로컬 단일 프로필 설정이다. 경로는 CODE-040의 persistentDataPath/DeliveryProgress/v1 아래다. 기존 저장을 이름만 바꿔 읽거나 이전하지 않는다.

- 정식 진입: `DeliveryView.OpenProductRegion(owner, route, closed)`; 타이틀 콜백이 사용한다.
- 직접 검수: `OpenVerificationRegion(owner, route, closed)`. 기존 `OpenRegion`은 이 API의 호환 별칭이며 `OpenWarehouse`도 Verification이다. 사용자 타이틀에 별도 검수 활동 카드를 추가하지 않았다. 검수 화면은 `직접 검수 · 지급 없음`을 표시한다.
- 세션: `ProgressBinding.Token/Registered/EligibilityReady/Pending/Error/Receipt`, `ProgressReceipt`, `EntryKind`; `Complete()`, `RetryProgress()`, `Restart()`, `Close()`(성공 여부 bool). 이전 호출부의 반환값 무시는 컴파일 가능하며 실제 View는 실패 시 닫지 않는다.
- 검사 seam: `DeliveryProgressIntegration(profileId, IDeliveryProgressStore, draw)`와 `OverrideForTests`. Override는 Editor이며 evidence 경로 프로젝트일 때만 허용한다. 모든 전용 검사는 HuntView.Start 전에 새 파일 프로필을 설치했다.

## 저장과 재로딩의 순서

출정 등록이 실패하면 해당 지역의 같은 runId로 등록을 재시도할 때까지 진행하지 않는다. 등록이 실제 반영된 뒤 응답만 실패해도 같은 ID/활동/종류로 등록하므로 재추첨하지 않는다.

실제 Region의 감독기 제압·생존 결과에서 CODE-040 MarkSupervisorDefeated를 호출한다. 자격 저장이 실패하면 재시도로 자격만 확정하며, 완료 확인 없이 지급하지 않는다. 완료 버튼은 같은 토큰의 ConfirmCompletion 성공을 확인한 뒤 Region.TryCompleteRegion을 호출한다. 지급/소유·영수증은 CODE-040의 원자적 스냅샷에 함께 남는다. 확정 전 UI에 추첨 결과나 소유 증가를 선반영하지 않는다.

저장 오류의 로컬 종결 의도는 고정한다. 완료 요청 중 Close/Restart를 눌러도 같은 완료부터 재시도하며, 오류가 이어지면 현재 화면·runId를 유지한다. 실패/포기는 각각0지급 종결을 저장한다. 재시도 후 화면을 떠나거나 재출정하는 조작은 다시 선택할 수 있다.

타이틀 재로딩에서는 중단된 Exploring을 포기로 저장한다(전투 재개/HP 복원 아님). Eligible은 지급하지 않고 `이전 출정 완료 확인`을 보여 주며 새 본선/격자를 잠시 막는다. 사용자가 확인하면 같은 ID의 정산을 재개한다. 이미 Committed인 기록은 최근 영수증으로 읽기만 한다. 상태를 읽을 수 없으면 활동을 비활성화하고 다시 읽기 동작을 제공하며 저장을 초기화하지 않는다.

## 실제 검증

Unity 6000.4.7f1, 격리 `evidence/CODE-041/Huntbound`. Play는 batchmode/D3D11, 규칙은 batchmode/nographics다. 모든 프로필 파일은 CODE-041 증거 폴더 아래 새 GUID 경로다. 실제 사용자 프로필/옛 PlayerPrefs를 편집하거나 공유 에디터를 조작하지 않았다.

| 검사 | 최종 결과 | 근거 |
| --- | --- | --- |
| 실제 본선5방 완주→해금→격자 하부/검수실/감독기 완주·배지1, 저장 오류/연타/재로드, 실제 패배·포기·Verification0지급 | **160 PASS**, 카메라15,867표본, exit0 | `progress-play.log`, `Code041ProgressPlay.cs`, `progress-play/` |
| 등록/자격/완료 저장 전 실패·반영 후 응답 오류·같은 의도 재시도 모델 경계 | 24 PASS, exit0 | `binding-rules-final.log`, `Code041BindingRules.cs` |
| 실제 완주 파일을 **다른 Unity 프로세스**에서 재로드, 동일 영수증 재요청·보유1 유지·저장 payload 불변 | 8 PASS, exit0 | `cross-process-reload.log`, `Code041ReloadRules.cs` |
| 원본 첫 배달 전체 검사 | 121 PASS, exit0 | `first-delivery-final.log` |
| 기존 격자 지도·왕복·보급·재출정·완료 | 162 PASS, exit0 | `warehouse.log` |
| 렘 중심 카메라·실제 거리 기반 걷기 | 1,465 PASS, exit0 | `walking.log` |
| UX-011 두 비율·문 여백/컨트롤 비중첩·문 전이 | 32 PASS, 배치 실패0, 카메라1,955표본, exit0 | `ux011.log`, `ux011/bounds.txt` |

중복 재실행을 합산하지 않은 최종 합계는 **Play1,940 + 규칙32 = 1,972 PASS**다. 카메라 표본 수는 검사 합계에 더하지 않았다. 초기 컴파일 exit0은 `compile.log`, 프로세스 종료 코드는 `verification-exits.txt`에 남겼다. Unity Search 시작 인덱서의 ArgumentOutOfRangeException 진단은 로그에 남아 있으므로 콘솔 무오류를 주장하지 않는다.

최종 실제 플레이 파일은 `progress-play/io/5e8ea4f4c33f443fa6ffa25f765acb03/product.json`이다. 완료 후 응답 오류를 주입했을 때 디스크에는 배지1이 있어도 UI는 미확정/오류를 유지하고, 명시적 재시도 후 같은 영수증·보유0→1을 표시했다. 완료 중 Exit/Restart의 쓰기 실패도 주입해 runId 유지와 종결 바꾸기 거절을 확인했다. 실제 디스크 쓰기를 감싼 Before/AfterFailure seam이며 OS 전원 차단 검사는 아니다.

전용 Play의 실제 전투/이동은 합성 방향·시간·UI 콜백이다. 실제 완주 구간에 HP/가드/좌표를 직접 바꾸는 치트는 없다. 마지막 타이틀 재개 검사는 별도 recovery 파일의 **trusted eligibility fixture**이며 실제 전투/앱 강제 종료로 만든 상태라고 주장하지 않는다. 새 프로세스 검사는 실제 product 파일을 사용했다.

기존 격자/걷기/UX-011 회귀는 `Code041RegressionSetup`이 별도 파일 프로필의 **모델 본선 해금 fixture**를 먼저 만든 뒤 실행했다. 기존 경로 회귀를 위한 조건 설정이며 실제 본선 제압 근거로 합산하지 않는다. 원본 첫 배달 검사에도 합성 적/시간 fixture가 있고 걷기에는 reflection-bound 프로필 fixture가 있다. 원본 Editor 검사 파일은 변경하지 않았다. 새 프로필에서 기존 격자 하네스만 직접 실행하면 의도된 제품 잠금에 막힐 수 있으므로, 통합에 정식 테스트 프로필 setup을 원본 검사에 배정하는 후속을 제안한다.

직접 열어 확인한 캡처는 `progress-play/locked-title-16x9.png`, `grid-after-write-response-error.png`, `grid-confirmed-badge-result.png`, `verification-complete-no-award.png`, `reloaded-pending-title-fixture.png`, `first-delivery/lem-title-return.png`, `ux011/grid-north-16x9.png`다. 잠김 이유·미확정 오류·실제 봉인 배지×1/보유0→1·검수0지급·명시적 재개 버튼과 문/조작 영역 분리를 확인했다. 전체 캡처를 전부 육안 검수했다고 주장하지 않는다.

## 검사 도구 보완과 보존 근거

최초 전용 검사(exit1)는 새 격자 문서의 스타일/레이아웃이 정착하기 전 라벨 bounds를 읽었다. View.Update를 꺼서 합성 시간만 진행시키는 하네스가 이후 프레임 Render를 생략한 원인이었다. 렌더를 유지한 기존 UX-011 회귀는 이미32건/여백 실패0이었다. 처음에는 정착 프레임을 추가해160건을 통과했으나, 캡처 검토에서 새 Verification 문서의 라벨도 첫 렌더 배치가 남은 것을 확인했다.

기준을 느슨하게 바꾸거나 제품 UX-011 함수를 수정하지 않고, 전용 하네스가 매 에디터 프레임 View.Render를 계속 호출하도록 보완했다(모델 시간은 여전히 명시적 Step만 사용). 최종160건 재통과 및 Verification 라벨의 정상 배치 캡처를 확인했다. 실패/중간 로그·소스와 `verification-before-continuous-render.png`는 같은 증거 폴더에 보존했다. 이것은 검사 도구 수정이며 제품 문 배치 버그 수정이라고 기록하지 않는다.

`changes.patch`, `before/`에 담당 소스 변경 전후를 남겼다. `verified-files.json`은 수정/신규 소스·Entry/메타12파일 원본-격리본 SHA256 일치다. `protected-files.json`의 CORE040 규칙/저장·Progression JSON·Warehouse USS·RegionRun·원본 PlayVerify도 일치했다. PositionWarehouseDoorLabel부터 이어지는 기존 배치 구현은 변경 전 사본과 정규화 비교에서 동일했다. 장애 회귀 전후에 카메라/걷기와 맵·문 전이를 재검증했다.

## AI 작업·통합과 남은 한계

기획·통합이 CODE-041에서 잠금과 실제 지급 연결을 배정했다. AI Codex(정확한 모델명 미확인)가 구현·실행·캡처 검토·인계를 수행했고 하위 코딩 에이전트가 전용 Play 검사 초안을 작성했다. AI_VERIFICATION_GUIDE·코딩/RPG·UI Toolkit 지침을 읽었다. 사용자 손 조작/체감 승인이나 사용자가 말하지 않은 판단 이유를 추정하지 않았다.

통합은 담당 소스/데이터를 인수하고 실제 타이틀에서 새 프로필 잠금→본선 저장→격자 영수증을 확인한 뒤 TASKS 완료를 판정한다. `.meta`의 GUID를 유지하며 별도 씬/패키지 연결은 필요 없다. 검수 진입에는 명시적 Verification API를 사용한다.

Android/APK·물리 멀티터치·저사양 성능·OS 중단/전원 손실·동일 프로필 다중 앱/클라우드 동기화·모든 화면/안전영역은 미검증이다. 최초 저장 읽기 오류의 타이틀 다시 읽기 버튼은 정적 확인이며 별도 UI 오류 주입은 미실행이다. CODE-040의 백업 수동 복구/스키마 마이그레이션·ledger 장기 보관 한계, C07 봉 헤드 접촉 외형 승인과 기존 지도 차폐 한계도 유지한다. 다음 우선순위는 사용자 실제 조작 검수와 독립 카드의 장착/효과/정비 연결이다.
