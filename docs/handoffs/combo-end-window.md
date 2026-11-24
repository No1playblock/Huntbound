# 콤보 1타 종료 연결 입력 인계

## 결과·판단

- 상태: **통합 대기**. 2026-11-24. 사용자 최종 입력감 승인은 별개다.
- 사용자는 1타 끝나기 전 n초에 다시 입력하면 **1타 전체를 끝낸 뒤** 2타를 재생하도록 요청했다. 초기 n=0.3초는 전투 담당 제안에서 채택한 데이터값이며 사용자가 직접 확정한 숫자로 쓰지 않는다.
- root가 제품·격리 Unity 구현/실행, 독립 agent가 B/C 경계 조사·구정의 원문/해시 보호·독립 helper·이 보고서를 작성했다. 모델명 미확인. 과거 INT096/승인38 성공을 이번 변경 성공으로 승계하지 않았다.
- 작업 제품 경로는 `D:/StealTheMove/Huntbound`. 공유 GAME/TASKS/다른 작업문서는 갱신하지 않았다. 실사용자 저장·공유 Editor·APK 미조작.

## 변경 파일·적용

- `Assets/Scripts/Delivery/DeliveryConfig.cs`: optional `comboBufferSeconds`. 0/누락은 legacy followFrom/followUntil/linkAt, 양수는 모델초 마지막n초와 첫 전체종료의 EffectiveComboLinkAt. 기존 linkAt<duration 검증은 legacy분기에 유지.
- `DeliveryRun.cs`: 새 Press 예약을 첫 전체끝에1회 소비. Attack/NextEvent/AttackEnd/ResolveEvents가 같은 유효 경계를 사용. 피해·거리1.5·180도·공격당대상1회는 유지.
- `DeliveryViewApprovedLem.cs`: 승인38원본의 첫 타 pose warp를 EffectiveComboLinkAt에 맞춤. 원본 PNG 변경 없음.
- `DeliveryView.cs`, 새 `DeliveryViewAttackPress.cs`, 관련 `DeliveryViewApprovedUi.cs` 연결: 공격 버튼은 release Clickable 대신 fresh Down에1회 Command, capture 동안 repeatedDown/hold 억제. Up/Cancel/capture loss·정지/종료에 소유권 정리. 이미Down에시작한공격을영역밖Up으로소급취소하지 않는다. J GetKeyDown 유지는 정적검토.
- `Assets/Resources/Delivery/FirstRoom.json`: 새 `comboBufferSeconds:0.3`만 의미변경. 기존 follow/link값·피해·거리/각도·원화·소리를 바꾸지 않았다.
- B `RecoveryExpedition/Product/History/BeforeEndWindow/`11정확원문 및 기존 History/Catalog에 새entry. C `SealProduct/History/BeforeEndWindow-v1-definition`과 Catalog.historicalDefinitions 새항목. 기존 CODE110/arc120·원영수증·저장hash를 덮거나 엄격 Register/Require를 완화하지 않았다. 제품등록은 root만 수행.

## 시간·입력 계약

| 사건 | 현재 데이터 모델시간(반올림) |
|---|---:|
| 1타 타격 |162.5ms|
| 예약창 시작 |237.5ms|
| 1타 전체끝·2타 시작 |537.5ms|
| 2타 타격 |656.25ms|
| 2타 전체끝 |1031.25ms|

n=0.3은 애니메이션초가 아닌 모델 시뮬레이션초다. speedScale로 두번 나누지 않으며 감속·일시정지 중 wall-clock과 구분한다. 100~237.5ms의 이른 두번째 Press는 거부하고 hold를 나중에 예약으로 승격하지 않는다.

정확끝도 처리순서를 구분한다. 첫타가활성인채 `Command(at=end)`가 들어오면 종료이벤트전입력으로2타연결한다. 예약없는1타종료를 `Tick`이 먼저 소비한뒤 입력하면 새1타다. 숨은추가유예가아니다. Core149에서 양순서·창시작/끝전후·큰Tick·중복ID·다른공속·단독/콤보·회피/Hurt(1)/특수/방전환/재시작정리를 검사했다.

## 실제 검증

| 묶음 | 결과 | 조건과 한계 | 원본 |
|---|---|---|---|
| Core | exit 0 / 149 | 격리 Unity Play의 실제 public 모델·피해·1920/1280. 생성 전 HP/스폰 제어, Hurt(1) 명시 표본 | `native-v1/result.json` |
| Pointer | exit 0 / 99 | 실제 UITK pooled 이벤트·Pick/capture·pause/resume. 합성 touch1이며 물리/OS 입력 아님 | `pointer-native-v2/result.json` |
| B 호환 | exit 0 / 64 | 동기식 원모델/원장4전투·1727step. 진짜CODE110와 새생성old계약fixture 분리 | `b-compat-v1/result.json` |
| C 호환 | exit 0 / 35 | headless 실제 원장. 진짜CODE110 Eligible 복구와 새old-base Exploring 분리, 2라운드 재전투 없음 | `c-compat-v1/result.json` |

서로 중복한경계가있으므로 고유검사합계로 합치지 않는다. Core는 실제25조건/149assertion이며 생성전HP/스폰제어·public Hurt(1) 표본이다. Pointer는 실제UITK pooled mouse0/합성touch1·panel.Pick·capture·FlushInput·pause/resume검사다. OS/물리터치가 아니며 동일ID 검사는 별도직접모델호출로 구분했다. B/C는 headless/동기식실제모델/원장검사이며 Play캡처라 부르지 않는다.

root가 Pointer02/05/06 및 before-after300ms 원본을 직접열람했다. 독립 문서담당도 300ms비교판과 Pointer02를직접열어확인했다. `before-after300ms.jpg`는 별도제어표본의동일300ms 원본을0.5배병치한열람판이며 생성원화/실시간자연플레이가 아니다. HP1000은 검수표본이다.

## B/C 저장 경계와 원본 보호

- B native probe-v2의 privateconstructor/settingsJson과byte동결11원문·9환경발생순·원LF구분자를Python으로재조합해정확일치. old `4f07914a616ca6ffc2162b202ff6969190a27ea9ae796d9314f76edf26f40429`, new `2c4de8b3acf20f1940a1641a5fbf50cb06b1c55a39f89b36fcf8a2c40731058c`.
- 최초 수제Python canonical은기존CODE110 기준과달라반려했고최종값은 nativecanonical만사용했다. fakehash/저장stamp치환없음.
- B64: 진짜CODE110 b.json/bak의완료/Exploring읽기와이번새생성old계약 Exploring/Eligible를분리. 실제정상4전투 뒤public MarkEligible커밋직후테스트IO중단→원건복구1회·반복추가지급0·신규최신Start0.3/180확인. 생성fixture를진짜과거사용자저장으로부르지 않는다.
- C는새필드0의재직렬화도2round canonical을바꾼다. 정확이전fieldset에서새항목2개만제거한nativeprojection rawSHA `cc2e361910aa84abcab4be302b1b2568de74754b5522da300a43444d0814e68a`, 현재base `39517deb2f6e93ad90da23a3c84ee4ce7f5adb87fec7d923f99678182d1d5c96`. Python원문SHA일치/새allowlist등록확인.
- 기존 CODE110 C는 Snapshot검증 뒤원asset.text SHA를비교하므로현재field0재직렬화로기존허용을깨뜨리지않았다. C35는진짜CODE110 Eligible의명시동일건복구·반복쓰기0, 별도새old-base Exploring의읽기/retry0·명시무보상정리·최신Start0.3/180·unknownhash거부를확인했다. 직전최신C Eligible나두라운드전투재완주로확대해석하지 않는다.

## 고정 소스 근거와 실패 기록

- 최종 소스 근거는 `evidence/combo-end-window/source-protection-before-int098.json`. **2026-11-24T03:47:18.427979+00:00 UTC / 2026-11-24 12:47:18 KST**, INT-098 제품작업시작전고정본이다. 이후제품변경을콤보회귀로혼동하지않기위해현재제품에재감사하지않았다.
- 정적359PASS/실패0·73에셋SHA(승인38PNG+INT09629PNG/6WAV). Unity행동검사359개가아니며실행된모든바이트의완전증명도아니다. 과거GUID대조근거는6WAV만; 다른에셋은원PNG불변·현재유효GUID·clone메타대조다.
- 직전358PASS/1FAIL(총359) `source-protection-before-keyset-fix.json` 보존. CSealCatalog.json/meta 백업2개추가를엄격키집합비교가실패로표시했다. 기존값변경은없었고검사helper를old키값보존·added/missing/changed목록으로교정했다. 제품/clone수정으로통과시킨것이아니다.
- 최초B nativeprobe는clone ApprovedUi/RecoveryView 의존혼합으로compile실패. 기존의존1파일을clone에만동기화해probe-v2통과. 로그/diff보존.
- compiler/Package/ILPP 시작대기3~15분. Pointer-v1은15분로그정지/테스트미실행으로root소유process만중단했고 `pointer-startup-stall.json` 보존. 이후v2 actual99통과.
- C지연진단 `c-ilpp-crash-diagnostic.json`: root소유ping77608의WerFault자식(-p77608)을관찰했고해당ping/오류보고자식만종료한뒤Unity가진행하여Cprocess exit0/35. 근본크래시원인은미확인이고공유process는유지했다.

## 산출물·다음 인수

- `docs/reports/combo-end-window.html`: 실제비교·포인터상태원본과각결과링크.
- `evidence/combo-end-window/acceptance.json`:4묶음실제판정·한계·고정소스근거.
- `b-compat-review.md`, B/C archive proposal 및 nativeprobe는정의/해시추적근거. 수제canonical반려와검사실패원본도보존.
- 물리단말/OS입력·자연캠페인·메모리성능·Android/APK·사용자최종입력감은미검증. 실제사용자저장·공유Editor·GAMES/TASKS/타작업문서미수정.
- 통합담당이완료판정/공유상태를갱신한다. 본인계작성담당은최종3파일을저장후소유권을root에반환한다.
