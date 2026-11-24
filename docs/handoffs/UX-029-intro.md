# UX-029 / INT-070 09 도입·대화

상태: **통합 검토 대기**. 09-intro-dialogue 한 장의도입/대화/입력대기/목표전환만작업했다.10/12패널제작·Unity제품변경없음.

통합후속: INT-070이09를통과로판정했다. 실제대사패널/중성대기안내/즉시Skip전환표와10에셋·최종28+참고1PNG를확인했다고전달했다. 이번승인은오프라인자산범위다. 다음배정은10출정선택한장,11/12는대기다.

## 산출물

- [HTML 검수](../reports/UX-029-intro.html), `AssetSources/Art/UX-029-intro/`
- source2새ImageGen원화: dialogue-body,portrait-stamp-frame. 프롬프트·원본경로·투명요청은generation-records.json,모델명미확인.
- export10독립PNG=새정규화2+승인01Skip4상태원본복사+기존렘초상/목표표식/08보관패널재사용3+장식이름표정규화1. 전부새10그림이라는뜻이아니다.
- 대사1460×280,우표176×176은외부transparent이고우표중앙창도transparent다. 대사body내부는opaque다. 고정비율contain/no9-slice. 초상은현행portrait-lem원본이며새캐릭터를그리지않았다.
- Skip512×80을승인9-slice44/16/44/16으로표시한다. normal/pressed/focus/disabled는동일크기/alpha다. disabled는상태표본이며실제도입종료/대기에서는Skip을숨긴다. 이름표180×50은같은승인버튼을장식용정규화한것으로클릭기능이없다.
- manifest/전환표/intro-fixtures/state-compositions/validation/final-review JSON과build_package.py. 실제숫자/대사/상태는UI구동레이어다.
- 최종전체화면13상태×2=26+Skip상태표2=28미리보기. proposal-skip-confirm-reference.png1은기존개념시안크롭으로분리해**폴더루트PNG29=최종28+제안참고1**이다. rejected-v1은별도과거검수보존.

## 실제 대사·동작 근거

DeliveryViewBakeryIntro.cs와BakeryIntro/Sequence.json을직접읽었다. 기존시퀀스는6.5초,포즈0/0.7/1.1/1.6/2.1/2.5/3.6/5.4초다. 이번사용대사는기존2.5초‘더 젖기 전에.’와3.6초‘파란 차양… 저기네.’그대로다. 화자는렘이다. 인물배경/스토리대사/시퀀스내용을수정하지않았다.

대사패널은picking-ignore이고자동timeline전환이다. **다음화살표CTA/터치해서넘기기없음.** 사용자가요청한목업의화살표도실제대화루트에넣지않았다.

건너뛰기는기존버튼→FinishBakeryIntro();Render()로곧바로끝점을설정한다. 현재별도확인봉투가없다. 정상6.5초끝과Skip은같은Finish계약이다. bakeryIntroPointers.Count나BakeryIntroHeld가남으면손떼기대기,없으면바로끝점이다. 대기문구는Sequence.waiting의두줄을그대로쓴다. 해제프레임도TickBakeryIntro가true로반환해그프레임이전입력을전투로보내지않고,다음프레임새조작부터받는다. ‘조작시작’확인버튼을만들지않았다.

도입Playing/Waiting/Suspended중기존controls는숨김/비활성,ApprovedCombatUi의vitals/objective/held/pause도BakeryIntroBlocked로숨김이다. 입·출력포커스/PointerUp/Cancel/CaptureOut/터치·마우스·키해제조건은기존계약만전환표에적었다. 실제동시터치/키해제/앱포커스재현은하지않았다.

끝점의목표는Sequence.objective‘파란 차양의 제빵소로 가기’,secondary‘길을 막는 회수 순찰기 제압’이다. post-HUD/normal-endpoint/skip-endpoint/release-frame은08승인오프라인HUD조립에서목표글자레이어만바꾼예시다. 새실제게임프레임이나캐릭터변위가아니다. 목표표식은기존icon-objective원본이다.

## 플레이 증거 합성의 범위

context7개는기존CODE096/intro-accepted의발견/손뻗기/당기기/두대사/순찰기진입/입력대기실제검증PNG를원본byte복사했다. 전투/애니메이션을새로실행하지않았다. 원본/사본SHA와크기는manifest에기록했다.20:9캡처는16:9조립에서균일contain/레터박스로두어비율을찌그러뜨리지않았다.

옛캡처의Skip/대사/대기UI는새UI합성으로덮었다.20:9Skip과대기좌상단옛HUD는검정여백안영역만배경단색으로UI덮개처리했다. 실제월드/캐릭터를복원하거나숨은맵아트를생성하지않았고덮개좌표를state-compositions에기록했다. 후반전투조립은이전INT058월드를사용한08시안의재사용으로,최신도입연속촬영과혼동하지않도록HTML에명시했다.

미래Skip확인봉투는기존09개념이미지의해당부분을참고크롭으로만분리했다. **현행Skip버튼전환표에연결하지않고새확인모달PNG자산/12화면을만들지않았다.** 제목/초상/우표/목표표식은장식이며독립터치대상이아니다.

## 검증과 교정

통합후속교정:1920대기판의청록외곽이누르는CTA처럼보인다는지적에따라 **wait-panel만원본밝기의72%무채색**으로파생했다. Skip/포커스의청록과분리한수동안내표현이며형상·치수·alpha·문구·좌표·입력해제계약은그대로다. 재사용집계는앞절의byte복사3중대기판1을이중성상태파생으로대체한것으로정정하며10에셋수는같다. 원래08대기판원본은변경하지않았다.

청록이전판은previews/rejected-wait-cyan/waiting-{1280,1920}.png에보존했다. 최신두해상도를직접열어무채색과문구가시성을확인했다. 독립검사에서변경PNG는wait-panel한개,최종미리보기변경은waiting-1280/waiting-1920두개뿐이며나머지에셋/미리보기SHA는모두동일하다. 원본alpha/크기완전동일과RGB각채널동일(무채색)을final-review.json에저장했다. 기존본문검사33영역/26문구·4Skipalpha/승인399불변/Sequence불변/링크누락0도생성기exit0으로다시확인했다. 이번에도실제입력/Unity를실행하지않았고10은대기다.

자체열람에서20:9옛Skip이새버튼아래중복으로남고옛대기그림자의상단이비치는것을확인했다. 검정여백UI덮개영역을확장하고새대기판의위치/높이를조정했다. 옛판은previews/rejected-v1에보존했다. 후반목표패널의이중외곽은기존08임무틀의문구영역만재조립해정리했다. 이는제품버그수정이아니다. 자체생성기의조건식공백오류는별도줄크기계산으로고친뒤exit0으로검증했다.

최신1280대사/대기/목표와1920두번째대사/Skip단일표시를직접열었다.10PNG해시·치수/4Skip동일alpha/33조립영역·26문구폭실패0,승인01~08의399PNG불변,Sequence원문SHA불변/실제대사/no-next/no-confirm/HTML누락0이다. final-review에서원본캡처7SHA/13상태CTA없음·대기HUD숨김/미리보기집계도별도대조했다. 검사수는실제도입재생/입력시험횟수가아니다.

미검증: UnityPlay/도입포즈타임라인실재생/Skip실클릭/해제프레임/Android동시입력·safearea/저장·전투·애니메이션. 기존CODE096실행근거와이번오프라인산출물을구분한다. 사용자파일/캐시삭제없고D담당tmp만사용했다. GAME/TASKS/제품C#/USS/UXML/시퀀스/씬/meta/설정/저장/APK변경없음. 재사용근거[UX027](UX-027.md),[UX028](UX-028.md),[GAME](../GAME.md). **09만검토요청,10은지시전대기**.
