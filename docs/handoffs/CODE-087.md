# CODE-087 1장 출정·정산 UI 모듈 인계

- 작성: 코딩대화 Codex, 2026-11-20 KST. 요청 상태: **통합 대기**.
- 기준: `D:/StealTheMove`, develop/587bd3e 위 현재 작업본. UX-023·ART-067 인계를 읽고 새 UI Toolkit 모듈/Resources만 추가했다.
- 결과: 메인/B/C, 장·등급, 잠김/미연결 상세, 현재 재료, 확정/확인 중/결과 불명 정산을 **주입 데이터로 표시**한다. 제품 타이틀/실제 출정/보상 원장에는 연결하지 않았다.
- 최종 격리 Unity6000.4.7f1 **264단언 PASS·20 PNG·종료0**. 1280×720/1600×720, callback 우회·중복 요청 차단, 포커스·스크롤 복귀, 영수증 표시, 공용 패널 슬라이스를 확인했다.

## 산출물과 수정 범위

| 경로 | 내용 |
|---|---|
| `Huntbound/Assets/Scripts/Delivery/ChapterDispatchUI/ChapterDispatchData.cs` | immutable 표시 snapshot/출정·재료·영수증 DTO와 `IChapterDispatchSource`/요청 문맥 |
| `Huntbound/Assets/Scripts/Delivery/ChapterDispatchUI/ChapterDispatchScreen.cs` | 독립 화면·선택·정산·모달 배경 차단·포커스/스크롤·요청 latch |
| `Huntbound/Assets/Resources/Delivery/ChapterDispatchUI/Screen.uxml`, `Screen.uss` | 상단 모드 탭, 왼쪽 임무 목록, 중앙 상세/정산, 오른쪽 현재 재료, 고정 상태/행동 영역 |
| 같은 Resources의 `Skin.json` | 문구·아이콘 Resources 참조·원본 패널 슬라이스 기준. 게임 보상/비용/확률 없음 |
| 같은 Resources의 `Icons/` | ART-067 재료3종 PNG와 새 meta |
| `evidence/CODE-087/Code087Play.cs` | 전용 격리 Editor Play 검수기. 제품 Editor 창/타이틀에 자동 등록하지 않음 |
| `evidence/CODE-087/ui-scroll-fixed/`, `.log`, `.exit` | 최종20캡처·264단언·종료0 |
| `evidence/CODE-087/verification-summary.json` | 파일/아트 해시·스냅샷 차이·판정 |

신규 제품 파일은 폴더 meta 포함19개다. 기존 메타·공유 View/씬·FirstRoom·기존 원장·B 검수 창을 이 작업에서 수정하지 않았다. GAME/TASKS/타 카드·공유 에디터·APK·자동화도 변경하지 않았다.

## 아트 연결

- `material-postmark-alloy.png`, `material-reinforcement-fabric.png`, `material-seal-residue.png`를 ART-067 export에서 **바이트 동일 복사**했다. `source/art-hashes.json`에 manifest 대조 해시가 있다. 각256×256 RGBA, 알파0~255, Bilinear/Clamp/mipmap 없음/NPOT0/투명 처리로 임포트했다.
- 공용 부품·패널·버튼4상태·탭3상태·한글 폰트는 기존 Resources를 그대로 참조한다. 신작 패널/무기/방어구/장신구 그림이나 배지 아이콘을 추가하지 않았다.
- 패널은 원본256×96의 좌우32/상하24를 실제 Texture 크기에 비례 환산한다. 실제 로드256×128에서 좌우32/상하32, sliceScale1을 Unity에서 확인했다. 반투명 중앙 아래 어두운 단색 바탕이 있다.
- 직접 연 표본: 초기 `ui/main-16x9.png`, `ui/settlement-20x9.png` 및 최종 `ui-scroll-fixed/materials-bottom-16x9.png`. 마지막 표본에서 스크롤로 보강 원단/봉인 잔재를 확인했다. 최종20장을 모두 개별 육안 승인한 것으로 주장하지 않는다.

## 데이터·동작 계약과 후속 연결 방법

```csharp
var screen = new ChapterDispatchScreen(parent, injectedSource, invokingButton);
// 원장/계약 조회가 실제로 바뀐 뒤:
screen.Refresh();
screen.ShowSettlement();
// 화면을 닫고 호출 버튼/배경 상태 복원:
screen.Dispose();
```

`IChapterDispatchSource`는 특정 프로필에 바인딩한 `Read()`와 `Request(ChapterDispatchRequest)`를 구현한다. 이 모듈은 원장/PlayerPrefs/저장 파일/전투 진입을 직접 읽거나 쓰지 않는다. 후속 어댑터가 실제 프로필·활동 계약·승인된 지급 영수증을 조회하고 요청을 재검증해야 한다.

- Snapshot/목록은 입력 배열을 복사해 읽기 전용으로 보관한다. 출정 `Id`는 snapshot 안에서 고유해야 한다. 품목 `Id`는 화면 행을 안정적으로 찾는 고유 ID로 공급한다. 같은 종류의 장비 여러 개를 표시할 때도 행 ID를 구분하고 실제 `InstanceId`/`SlotId`를 각각 공급한다. 자료에서 없는 등급은 null로 주어 `등급 정보 없음`, 미확인 보유 수량은 null로 주어 `—`를 표시한다. 실제0만0으로 표시한다.
- `Chapter`/`Tier`는 둘 다 제공하면 같은 양의 값이어야 한다. UI가 구 장비를1등급으로 추정하거나 등급/희귀도/정비를 합쳐 계산하지 않는다. 모든 목표·보상 미리보기·잠김 이유·수량은 주입 값이다. 방어구/장신구 수치, 비용, 효율, 공급량을 제품 상수로 만들지 않았다.
- `Allowed && Linked`여야 출정 가능이다. 미연결 B/C·상위 지역은 상세/필요 메인 요청만 허용한다. 비활성 버튼 callback을 직접 호출해도 출정 요청을 만들지 않는다. 검수에서 `Linked=true` B를 쓴 것은 버튼 상태/요청 문맥 표본이며 제품 B를 연 것이 아니다.
- Snapshot `Revision`은 같은 읽기에는 안정적으로 유지하고 실제 조회/요청 상태가 바뀔 때 갱신한다. 출정/같은 영수증 재조회는 수락 직후 latch로 중복 요청을 막는다. 같은 revision Refresh는 이를 해제하지 않는다. 후속 writer는 자기 승인/멱등성 계약을 별도로 유지해야 한다.
- 영수증은 ID와 상태를 주입한다. **Confirmed만 실제 지급 행을 표시**하고, 확정 빈 목록은 이번 지급 없음이다. Pending/Unknown/ReadError는 미리보기 행을 실제 지급으로 선표시하지 않는다. 확정 지급 수량이 없는 영수증은 생성 단계에서 거부한다. 현재 보유와 이번 증감은 별도 영역이다.
- 비교 요청은 확정 영수증 안의 실제 품목/instance/slot로만 만든다. 비교/정비 자체 구현이나 지급은 하지 않는다. 재료 획득처·필요 메인·복귀도 요청 문맥만 전달한다. 필요 메인 명칭/완료ID 및 실제 출정 연결은 후속 어댑터 책임이다.
- 읽기 실패는 재조회/닫기를 유지한다. 요청 결과 불명은 새 출정 재실행을 막고, 새 확인 revision 이후에만 latch를 푼다. 닫기는 writer 상태를 초기화하는 명령이 아니다. host가 이미 수락한 거래의 문맥을 계속 보존해야 한다.
- 모달은 호출 시 기존 sibling의 enabled 상태를 보관/차단하고 Dispose에서 정확히 복원한다. Tab을 모달 버튼 안에 유지하고, 닫으면 호출 요소에 포커스를 돌려준다. 본문 왕복은 선택 활동·본문 스크롤과 복귀 포커스를 유지한다.

**제품 후속 연결은 미구현**이다. 제품 타이틀/회수봉 View/공유 씬을 이 모듈에 연결하지 않았다. B/C·상위 지역·다재료 정비 writer가 준비되지 않았으면 Linked를false로 유지한다. 영수증의 Confirmed도 실제 commit 조회 결과에서만 만든다. UI의 텍스트나 callback 기록이 실제 지급/장착 성공을 증명하지 않는다.

## 직접 검증

빈 격리 씬의 새 UIDocument/복제 PanelSettings에서 실행했다. 제품 씬/프로필은 열지 않았다. `Code087Play` 안의 소스는 메모리 fixture이며 보유19/지급4 등 숫자와 장비 ID는 검수 데이터다. 실제 게임 보유량·B/C 지급량으로 채택한 값이 아니다.

- 두 화면비의 메인 가능, 상위 잠김, B 잠김·조건만 가능/미연결·검수용 연결, C 잠김을 확인했다.
- 비활성 출정의 직접 callback 우회0, 중복 callback당 출정 요청1, 동일 revision의 latch 유지, 같은 영수증 ID 재조회 요청1을 확인했다.
- 현재19/이번+4, 미확인`—`/실제0, 실제 instance·slot 비교 문맥, Unknown/Pending에서 지급 행 없음, Confirmed 빈 영수증의 지급 없음 표시를 확인했다.
- 고정 행동 버튼의 영역·최소 높이·한글 문구 높이·실제 panel picking, 배경 입력 차단, Tab 모달 내부 유지, 닫기 후 caller 포커스 및 원래 비활성 요소 보존을 확인했다.
- 재료 내부 스크롤로 마지막 아이콘 행에 도달하고, 정산→상세→정산의 스크롤 위치를 복원했다.
- 읽기 오류의 같은 revision 재조회와 요청 예외의 새 확인 revision 이후 버튼 복구를 확인했다.

최종 기준은 `ui-scroll-fixed/result.txt`: **264PASS·20PNG·종료0**이다. 앞선 `ui`232PASS, `ui-final`242PASS는 이전 단계 자료이며 최종 합계에 더하지 않는다.

### 재현·수정한 스크롤 문제

`ui-scroll.log`에서 정산을40px 내린 뒤 상세 왕복 시 위치가0으로 돌아오는 검사가 실패했다. 수정 전 캡처/로그는 같은 폴더에 보존했다. 레이아웃 범위를 계산하기 전 scheduled callback에서 scrollOffset을 복원하던 경로를 새 content GeometryChanged 이후 복원으로 바꾸고, 이전 화면의 지연 callback이 새 화면을 덮지 않도록 layout version을 대조했다. 같은 검사에서 스크롤 복원과 기존264검사가 통과했다. `ui-scroll-fixed.log`가 수정 후 근거다.

## 스냅샷·통합 검토와 한계

- `run-check.ps1 -Method Code087Play.Run -Name <새 출력명>`으로 격리 `evidence/CODE-087/Huntbound`에서 재현한다. 검수기는 전용 경로를 확인하며 실제 프로필/출정/원장 접근이 없다. 이전 증거는 덮어쓰지 않는다.
- 최종 신규19개 파일과 GUID는 원본/검증 복제가 같고, 재사용 공용 아트/폰트는 시작 해시 그대로다. 검증 도중 공용 `FirstRoom.json`·렘 모션/PNG/meta·B 검수 창이 다른 작업 흐름에서 바뀐 차이를 발견해 `verification-summary.json`의 동시 차이로 남겼다. 이를 되돌리거나 복제에 일괄 덮어쓰지 않았다. **현재 공용 전체 결합판이 검증됐다고 확대하지 않는다.**
- Unity SearchDatabase의 기존 시작 예외 및 프로젝트의 CS0618 경고가 로그에 있다. 이 모듈의 Tab 처리도 기존 프로젝트 방식의 `PreventDefault()` 사용으로 CS0618 경고가 있으나 검증은 통과했다. 콘솔 오류/경고0이라고 보고하지 않는다.
- Android 물리 터치·컷아웃·패드·실제 프로필·실제 원장 binding·실제 B/C 출정/지급·APK는 미검증이다. 전체 UX-023의 비교/정비/획득처 writer를 구현한 작업이 아니다.
- 통합 담당에게 신규 모듈/아이콘 인수 및 CODE-087 상태 판정을 요청한다. GAME/TASKS 변경 제안은 독립 모듈 준비/실제 바인딩 후속 표시이며 직접 수정하지 않았다. 다음 우선순위는 승인된 콘텐츠/성장 카탈로그와 완료 영수증의 실제 source adapter·호출 위치 배정이다.

## AI 작업과 판단

사용자/통합은 UX-023·ART-067의 신규 모듈 연결과 격리 검수를 지시했다. AI는 기존 스킨 재사용·세 아이콘 임포트·읽기 전용 표시 모델·요청 경계와 모달 상태를 작성하고 검수했다. 실제 숫자/개별 아이콘 미감에 대한 사용자 승인을 추정하지 않았다. 기존 성장/회수봉 구현을 건드리지 않고 writer/제품 연결을 후속으로 남겼다. 적용 skill은 `unity:ui-uitk`; 최종 확인은 실제 Unity import/Play와 위에 명시한 이미지 표본이다.
