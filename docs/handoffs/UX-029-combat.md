# UX-029 / INT-070 08 전투 HUD

상태: **통합 검토 대기**. 08-combat 한 장의 패널/컨트롤/보관 상태만 제작했다.09/11 자체 패널·맵·캐릭터·애니메이션·Unity제품은 변경하지 않았다.

통합후속: INT-070이08을통과로판정했다.1280혼합경고/적HP와1920봉인탄준비를직접확인하고51에셋/폴더35PNG를대조했다고전달했다. **최종manifest34=전체화면32+컨트롤2,폴더35번째warning-detail.png는초기확대검수ROI이며최종상태그림이아니다.** rejected-v1은별도하위보존이다. 추가독립검사최초실행에서회피버튼/위험라벨의메타ID충돌로KeyError가나서위험라벨을warning-dodge-label로분리하고생성기와독립검사를다시실행해51SHA/96좌표/18문구판/HPalpha255 결과를저장했다. 앞전인계의독립검사성공표현은이최종재실행결과로정정한다. 픽셀/게임동작변경은없다. 다음배정은09도입·대화한장이며10은대기다.

## 산출물과 출처

- [검수 HTML](../reports/UX-029-combat.html), `AssetSources/Art/UX-029-combat/`
- `export/`51독립PNG, `previews/`16상태×2해상도32전체화면+컨트롤표2=34최종미리보기. 별도warning-detail ROI와rejected-v1은최종미리보기수에포함하지않는다.
- manifest/전환표/state-compositions/combat-fixtures/validation/final-review JSON과build_package.py를저장했다. 글자·HP·미션·피해·상태값은UI구동레이어이며그림에굽지않았다.
- 새ImageGen원화0. 실제전용HUD패널과초상/아이콘이기존승인제품에있어23개원본을그대로재사용했다. 파생은action/stick-base/stick-thumb각4상태12개,pause독립90×90base1+4상태,specialsemantic3,enemyHPtint2,단순기하6개=51이다. 새51장을그렸다고보고하지않는다.
- 새기하는보라▽원형/빨간///삼각,재발송화살표봉투,적이름판/HP받침/경고문구판이다. 명령형아이콘·단순UI도형이므로코드네이티브PNG로저장했다.
- 배경은 `evidence/INT-058/after/visibility-debug-resend-right-30ms-fx-off-world.png`를byte복사한context-reference.png다. SHA3365b36e6adef0e679211b5fe521a45145ee57263385f24fcabf14f5925b1084. **이전실제월드캡처이며최신맵이라고보고하지않는다.** 기존빨간예고도그대로남아있다. 렘/순찰기이미지를새로그리지않았다.
- 이캡처위상태는주입fixture이며해당순간의실제Run샘플이아니다.1280/1920조립비교용이다.

## 자산과 연결

현행DeliveryViewApprovedUi/FirstRoom를직접읽었다. HP/vitals,임무,보관함패널은각기다른전용PNG다. portrait-lem은현재제품초상이며편집기아이콘이아니다. hp-track/fill은원본색,enemy-hp-frame/fill은원본alpha를보존한색파생이다. hp-track원본의alpha는(4,22)-(508,41)로캔버스보다얇으므로실제구동때여백을고려한다. HPfillwidth는Run/Session health/max로계산하며정적그림의100/100/72나손상예시64/100·18/72를하드코딩하지않는다.

적이름과HP는월드밝기와독립된받침판을사용한다. enemy-nameplate250×44,enemy-hp-underlay195×28,warning-label-plate300×44는내부불투명이다. fill/빈부분을구별하며텍스트에는외곽도있다. **미리보기에서쓴적좌표는게임좌표가아니고바인딩상수가아니다.** 실제적월드좌표/머리높이→UI좌표,화면경계충돌과우선경고는개발구동레이어에서처리한다. 빈HP가안보이는문제를불투명받침으로교정했다.

조작조립: 공격270×270을우하단(1580,770),회피180×180을왼쪽(1350,850),특수170×170을위(1690,555),스틱240×240/손잡이96×96을좌하단,일시정지90×90을우상단으로둔다. 이는1920디자인기준좌표이며스케일/safearea는통합시연결한다. 숫자1/2를공격버튼에넣지않았다. 각컨트롤의기본/눌림/포커스/비활성은같은basealpha·크기·좌표다. 손잡이의실제이동offset은런타임transform이며표본은고정했다. 작은문구가필요한특수버튼은icon+현재행동텍스트로보인다.

## 상태와 다음 입력

1. empty/emptied:보관함비어있음. 같은순간에적의일반공격이있을수있고빈보관함이무위험을뜻하지않는다.
2. mixed-warning:실제SourceKind예시dash후보. 보라▽ring/가로채기가능과빨간///삼각/회피만·흡수불가를동시에구분한다. 중앙일반위험가이드는현행위험우선표현을따른다. 실제후보우선순위·거리판정은시험하지않았다.
3. absorbing-dash:Run.Absorbing의확보중. 현행special.SetEnabled는Battle기준이므로잠김색표현이곧SetEnabled(false)라고안내하지않는다. 입력수락은실제Run규칙이다.
4. release-dash/projectile:Envelope && !Absorbing && (!CanSpecial || specialPressed). 보관함은‘한통보관·입력대기’,중앙은버튼놓고새로누르기,버튼은‘버튼놓기’. 버튼아래의중복놓기안내를삭제했다.
5. ready-dash/projectile:Envelope && CanSpecial && !specialPressed && !Absorbing && !Resending. 실제돌진/봉인탄보관아이콘+readyring,중앙다시누르기/버튼재발송을구분한다. 별도icon-resend는봉투+오른쪽화살표UI제안이며기존게임행동을바꾸지않는다. 현행ApprovedCombatUi는특수아이콘을정적으로icon-absorb로생성하므로실제연결시상태별시각변경을통합이맡는다.
6. resending→emptied:한통을발송하고보관함을비우는표시. 실제진행률/쿨다운값이나애니메이션을새로만들지않았다.
7. controls-disabled/각눌림/focus:표현만. 실제disabled는회피CanDodge/모달ApprovedInputBlocked 등현행구동조건에연결한다.

일시정지의기존ShowApprovedModal(pause)/ClearApprovedInput/controls.SetEnabled(false),복귀시approvedResumeGuard를전환표에기록했다. 클릭뒤11개념시안은참고링크만연결했고11실제자산이나확정/포기모달을이번에제작하지않았다. hover없음. 패널/적이름/링은picking-ignore이고캐릭터나공격판정을가로막는새기능이아니다.

## 교정과 검증

첫자체열람에서큰빨간표식이렘머리를가려적위로축소이동했다. 통합은적이름/HP가밝은벽·경광등에묻힘과놓기중복을발견했다. 불투명독립이름판/HP받침/경고판을추가하고HP감소샘플양해상도2개를더해채움/빈부분도확인했다. 이전저대비/중복/가림판은previews/rejected-v1에보존했다. 이는제품동작버그수정이아니다.

자체생성기의조건식공백·봉투아이콘경로별칭오류는수정후exit0으로검증했다. 사용자파일/캐시삭제없고D담당tmp만후처리에사용했다.

최신1280혼합경고/손상HP,1920놓기화면을직접열어이름·HP·독립문구판과중복정리를확인했다. 최초빈보관/돌진·봉인탄준비등도직접열었다. 최종51PNG읽기·해시·치수,4컨트롤가족×4=16동일alpha+3semantic동일alpha,364조립영역/138글자폭실패0,승인01~07의348PNG불변,기존월드원본SHA불변,HTML링크누락0이다. final-review는모든컨트롤96좌표고정·이름/경고문구18상자안쪽·HP받침불투명도를독립대조했다. 검사수를실제게임터치/플레이횟수로해석하지않는다.

미검증: UnityPlay/현재Run이벤트/동시터치/회피·흡수타이밍/HP바인딩/가림판정/Android컷아웃/safearea/입력해제/저장·거래/APK. 배경과UI상태가합성된정적자료임을HTML과JSON에명시했다. GAME/TASKS/제품C#/USS/UXML/설정/씬/meta/저장을변경하지않았다. 근거[UX027](UX-027.md),[UX028](UX-028.md),[GAME](../GAME.md). **08만검토요청,09는통합지시전대기**.
