# UX-029 / INT-070 06 메인 스토리·B/C

결과: **통합 승인**. 통합이1280 최초/반복·현재말풍선·장완료·B상세,1920 C잠금의 큰 판/안쪽조건을 확인하고63PNG/44미리보기와탭고정검사를 대조했다고 전달했다. 승인 후 인계 마무리에 기존 계약의 재료펼침/복귀4PNG와 컨트롤상태표2PNG를 추가해 최종50미리보기다. 보상/출정 규칙이나 승인된44조립의 레이아웃을 확장하지 않았다. 추가6개의 범위는 아래에 구분한다. 다음 배정은07비교 한 장이다.

## 경로와 변경

- [HTML](../reports/UX-029-story.html), 작업폴더 `AssetSources/Art/UX-029-story/`
- 원화3: `source/story-backdrop.png`, `story-mission-paper.png`, `story-card-frame.png`.
- 내보내기63PNG: 원화 정규화3+같은 카드원본의 큰 정규화1+코드네이티브기하4+상태/승인/제품재사용55. 전부새그림이라는뜻이아니다.
- `export/activity-board.png`880×820은220×205카드를확대한것이아니라 같은큰ImageGen원본에서직접정규화했다.
- `manifest.json`: 실제PNG경로·치수·alpha·SHA·원본·9-slice. `generation-records.json`: 실제ImageGen프롬프트·원본경로·투명요청,모델명미확인.
- `button-state-panel-map.json`, `state-compositions.json`, `story-fixtures.json`, `validation.json`: 전환/배치/주입데이터/정적검사.

## 모양과 상태

우측의뢰서560×800, 스테이지카드220×205는 비율보존contain이며9-slice하지않는다. 큰B/C판도같은원본비율을유지하며본그림을안쪽28px에서contain한다. 본문/숫자/지급량은분리된UI글자다. 배경1920×1080은opaque다.

노선248×28,위쪽분기100×205,노드42×42,검정말풍선174×80은 단순기하이므로 코드네이티브독립PNG로제작했다. 말풍선문자는굽지않았다. 분기는1-3→B/1-4→C로위쪽을향한다. 분기선보다말풍선을마지막에합성해글자와검정외곽을가리지않는다. 청록카드외곽=선택,검정말풍선=저장현재진행으로별개다.

01승인tab512가아닌640×80을9-slice64/18/64/18,button512×80을44/16/44/16으로재사용했다. 세탭의조립좌표는454/802/1150,y102,348×66으로고정이다. 상태별동일base/alpha검사21개가통과했다. 실제C#/UXML탭인스턴스를편집하지않았다.

지도본문extent1460/viewport1220/range240으로작은카드를압축하지않고가로로이동한다. 1~6각선택미리보기에서선택카드는완전히보인다. source아트는contain해서자를필요가없으며스크롤뷰경계의부분카드만가려진다. 좌우밀기안내가있고보이는스크롤바는없다. `main-restored`는1-6선택/offset240복귀의오프라인예시다. 실제터치/마우스스크롤검사는이작업에서실행하지않았다.

## 보상과 실제 출정 계약

- `stage-first`:1-1최초회수봉1/정비부품4. Settings/WithStoryRewardPresentation근거. `stage-first-received`:동일역사보상을표시하되수령완료·다시완료해도동일지급없음. 두회수봉이나가상반복보상을만들지않는다.
- `stage-record`:1-2첫완료는기록만/물품없음. 반복정보는별도영역이지만최초완료전에는반복출정이활성화되지않는다.
- `stage-repeat`:완료된1-2카드의다시출정. `Send`가실제RepeatId=REDELIVERY_T1로바꿔OpenRedelivery한다. 부품3/소인합금2는04가읽은CODE116실제동결영수증예시며현재제품데이터가최종수량을정한다. 두시안은같은크롭이아닌별도상태전체화면이다.
- 1-3~6는완료기록전용이며`chapter-complete`에서1장완료/6·6,잠금문구없음/현재진행말풍선없음이다.
- B보상은RecoveryProductSettlement.Preview의현재계약을읽어정비부품3/보강원단2/1등급일반방어구후보1로재구성했다. C는DeliverySealProductSettlement.Preview의부품3/봉인잔재2/1등급일반장신구후보1,목표는정예순찰기·감독기두라운드다. **실제런타임projection은호출하지않았다.** 잠금에서도‘미리보기·실제지급은정산확인’이며수령/장착확정으로보이지않는다. 후보장비의장착연결을만들지않았다.

출정은현행Allowed&&Linked&&!Blocked를통과해야한다.1-1→BeginHunt,1-2~6→OpenChapterStage,B→TryHandleRecoveryProductRequest/OpenRecoveryProduct,C→OpenSealProduct다. 기존콜백의목록/다음가능카드복귀를전환표에명시했다. 이번에08/10/11게임진입그림이나새모달을제작하지않았다. 잠금카드선택은상세조회만하고필요메인보기는실제missing.FirstOrDefault로연결한다.

## 목록·재료·복귀와 추가6미리보기

현재보유재료버튼은`materialsExpanded/ApplyWallet`로같은화면지갑을펼친다.03재료가방으로바로이동한다고안내하지않는다. `materials-open/return`양해상도4개는같은1-2선택/offset0,공통부품13/원단4주입예시다. 실제보유량은원장/projection이며여기서지급·차감없다. 각canonical ID한행이다. 획득처는SourceLinked/ApprovedMaterialOffer의실제선행또는활동으로연결하며고정B/C로강제이동하지않는다.

컨트롤상태표2개는카드/탭/CTA의기본·눌림·포커스·비활성·선택·선택눌림·선택포커스를보여준다. 이6개는승인44개이후전환과상태인계를위해추가한오프라인자료다.

정산목록은실제Receipt나Receipts.Count>0에서만제공한다. 초기영수증없는예시에는버튼이없다.04승인목록과기존CODE115실제1-2상세를HTML에참조하며이번실제클릭증거가아니다. 뒤로는Chapter Return/Close에서허브또는ApprovedGrowthNavigation의원래성장caller/장비선택/재료/페이지/trail을복원한다. 이미지/말풍선/배경은장식이며모바일hover는없다.

## 교정과 검증

자체첫열람과통합이분기선의말풍선횡단,B/C어두운본문,잠금조건의하단봉제선접촉,작은카드확대의흐림을확인했다. 말풍선최상층,밝은왼쪽종이판+중복보조문구삭제,조건y939→915/보상설명y879,원본에서큰판직접정규화로교정했다. 초기B판/말풍선예시는`previews/rejected-v1/`에보존했다. 제품버그를고쳤다는뜻은아니다.

최신1280stage-repeat(현재1-3),stage-4(현재1-4),B/C-open,최초/장완료와1920C잠금판/조건을직접열었다. 보충1280재료펼침도직접열었다. 최종생성exit0,63PNG,50미리보기,21alpha/325영역/514글자폭실패0,승인01~05의231PNG불변,세탭고정/1~6선택카드완전가시성/HTML누락0이다. 검사수는게임플레이횟수가아니다.

실제UnityPlay/런타임projection/영수증생성/지급차감/사용자저장재생/버튼왕복/Android터치·safearea·키보드포커스실행은미검증이다. CODE115/116실제증거와이번정적조립을구분했다. GAME/TASKS/제품C#/USS/UXML/씬/설정/meta/저장/APK변경없음. 승인키트근거[UX027](UX-027.md),[UX028](UX-028.md),[GAME](../GAME.md). 통합이실제연결시각탭좌표·가로이동·지급상태·왕복을다시확인한다.
