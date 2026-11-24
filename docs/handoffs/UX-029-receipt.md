# UX-029 배달 정산·영수증 분리 자산 · INT-070 04

## 현재 상태와 범위

04-receipt-v2 한 장을 제작·교정하고 통합 검토 대기. 승인01~03은 보존했고 **05허브는 시작하지 않았다.** Unity/제품코드·USS·메타·씬·설정/사용자저장/GAME/TASKS/다른작업카드 변경 없음. APK·자동화·상주루프 없음.

- HTML: `D:/StealTheMove/docs/reports/UX-029-receipt.html`
- 전용 폴더: `D:/StealTheMove/AssetSources/Art/UX-029-receipt/`
- 원본/분리 PNG/미리보기: `source/`, `export/`, `previews/`
- 경로·크기·alpha·원본SHA·slice·내용 여백: `manifest.json`
- 실제ID/확정품목/동결출처: `receipt-fixtures.json`
- 입력/누름/실제클릭/제안구분/같은발급건복귀: `button-state-panel-map.json`
- 개별상태·글자레이어: `state-compositions.json`
- 검사: `validation.json`, `preview-measurements.json`
- 실제 생성요청: `generation-records.json`

## 제작과 재사용

image_gen.imagegen으로 절취 옆선 종이, 별도 황동 클립, 다음 행동판, 영수증 목록틀, **빈 도장 테두리5원본**을 그렸다. 도구 모델명은 미표시라 미확인이다. 도장 안/밖과 기판 외곽은 native alpha다. 글자·숫자·품목·스탬프 단어·제작 주석은 새 그림에 굽지 않았다.

크롭은alpha>8경계+4px여유,비율유지정규화다. 종이1100×730/클립90×120/행동판480×730/목록틀1100×730/빈도장380×110. 본 기판/클립/도장은9-slice로 늘이지 않고 contain한다. 도장 중심alpha0도 검사했다.

승인01의 컨트롤/회수봉/배경24,03행7은 바이트 그대로 재사용했다. 추가원본4는02공통부품과제품합금/스피너/경고다. 도장 색 변형2는 같은 alpha를 보존한다. **export42는 신규42그림이 아니라 신규빈원본5+복사/파생을 포함한 파일수다.** 버튼/행slice는 승인후보 그대로이며 실제UITK slice는 미검증이다.

## 임의 보상 대신 읽은 실제 검증용 영수증

아래자료는 기존검증에서 보존한 동결사본이며 사용자실제저장을실행/재지급하지 않았다. wrapper payload를 JSON으로 읽기만 했고 각 원본SHA를 전후 보호했다.

- `evidence/CODE-116/fixtures/growth.json`: 실제firstGrant receipt `6de88694-fcfb-4bc2-871d-5eafc4315215`, 회수봉1/정비부품4, 실제instanceId도유지.
- 같은파일의첫활동반복receipt `5bf213f8-e433-4252-9cea-73d036945347`: equipment0/material0, 추가지급없음. 이것을 재배달보상과혼동하지않았다.
- `evidence/CODE-116/fixtures/repeat.json`: receipt `042ff1d0-64c8-4696-9fea-3210205f4800`, 확정 정비부품3/소인합금2, 장비없음. 이번합금2는실제확정품목이며가짜미보유합금0이아니다.
- `evidence/CODE-115/native-receipts/1920/receipt-text-measure.json`: 실제13개history ID/ListTitle을읽어그대로유지했다. 기술GUID는제품그림에출력하지않았다. 1-6의실제ID는 `399b246e-6c77-467b-8728-dae245acdeca`다.

목록우측원문은현재 `HuntViewChapterReceipts`의동일provider식(해당Presentation.stage.title + completionStored)으로재구성했다. 원문필드raw_title은유지하고줄바꿈만변경했다. 제목/ID만있고품목payload를확보하지않은다른history행은미상으로표시모델에기록하고확정품목을합성하지않았다. 실제모든행클릭실행을했다고주장하지않는다.

## 화면 상태와 실제 버튼

1280×720·1920×1080 각각first/repeat/repeat-zero/record/eligible/pending/reopened/list-first/list-long/list-repeat/pressed/focus12상태를조립했다. 장비/공통부품클릭후보기4PNG는승인01/03그림그대로재사용,같은발급건으로복귀할문맥을전환표에명시했다. 보유수량과이번지급수량을혼동하지않았다.

- first:실제1/4를한목록에한번표시. 큰장비그림없음,소형공통아이콘.
- repeat:동결영수증의3/2만표시,회수봉반복지급없음.
- repeat-zero:확정되었어도이번추가지급없음.
- record:MAIN1-2~1-6의해당Chapter완료기록은 **기록확정·지급없음**,품목없음. 실제domain/Items를기준으로연결하며제목문자열만보고제품로직을추가하지않는다.
- eligible:receipt확정전현재run Eligible일때만 **배달완료확정**. 미리확정품목/paid도장을보여주지않는다. 여기서실제새run/receipt는생성하지않았다.
- pending/unknown 의미:확정영수증이이미기록됐을가능성도있다. **같은정산의지급결과를확인하고있습니다**로표시하며지급전/미지급/이미지급을단정하지않는다. confirmed여부null/품목payload미상으로기록하고버튼비활성·중복요청차단을유지한다. 공통확인12는연결만하고새12아트는제작하지않았다.
- history:좌측ListTitle+상태,선택키실제Receipt.Id,우측Title전문. 네행을온전히보이고스크롤바없이위아래로밀기단서를제공한다. 스크롤/선택/복귀는CODE115계약이다.

현행Growth V3Settlement의실제버튼은장비있을때인벤토리확인/확정후강화/출정지도/정산내역,Eligible에서확정이다. Chapter의기록전용상세는기존출정상세(ShowDispatch)를사용하며임의강화버튼을붙이지않았다. 품목클릭은Growth의실제instanceId/materialId선택또는Chapter의Compare/MaterialDetail에ActiveReceipt.Id를보존한다. 뒤로같은발급건으로돌아오며조회는지급명령이아니다.

**다음배달/거점으로돌아가기**는목업의직접연결미정CTA다. 실제버튼과섞지않고 `proposal-cta-only.png`와전환표의미연결제안으로만분리했다. 실제기능을만들었다고보고하지않는다.

## 발견·교정

첫직접열람에서행동판제목이황동명패아래에걸리고,목록상태둘째줄/다섯째행이기판윤곽을침범하는것을확인했다. 통합도같은결함을지적했다. `previews/rejected-layout-v1/`에초기first/list-long을보존했다. 명패제목y281→248로옮겨내부중앙에맞췄다. 목록4행/각100높이/상태문구안쪽18px기준으로배치하고기판아래밀기안내를추가했다. 글자상자는별도행안쪽검사를통과했다.

긴제목끝없음이없/음으로갈라져말단위줄바꿈으로수정하고,최종은가운데점의의미단락에서개행했다. 원문필드는자르지않았다. 마지막1280목록에서네행/둘째줄/제목의없음을직접확인했다.

통합은초기Pending의지급완료전문구가이미커밋됐을수있는상황을단정한다고지적했다. 이전판을 `rejected-layout-v1/pending-result-assumption.png`에보존하고결과미상문구와null payload로교정했다. 기존 `ChapterDispatchUI/Skin.json`에도비슷한지급완료전문구가있으므로실제제품연결시교정제안으로전달한다. 이자산작업에서공용텍스트리소스를편집하지않았다.

## 검증과 한계

통합 INT-070이 04를 통과로 판정했다. 통합은 1280 긴 목록·확인 중·결과 재확인과1920 재배달을 직접 확인하고42에셋/35미리보기 파일·해시·치수를 대조했다고 전달했다. 이 승인은 오프라인 자산 검수이며 제품 연결 승인을 의미하지 않는다. 다음 배정은05허브 한 장이며06은 대기다.

### 통합 후속 교정: 영수증 도메인과 Unknown

통합이 REDELIVERY_T1 확정 영수증은 Growth V3가 아닌 ChapterDispatchReceipt라는 동작 혼용을 발견했다. 실제 ChapterDispatchScreen.DrawReceipt/Send를 다시 읽고 재배달 화면의 강화·출정 지도·정산 내역을 제거했다. 재배달은 실제 품목 행 클릭과 출정 상세(ShowDispatch)만 남겼고, 첫 배달 내부 반복 0/0의 V3 버튼은 유지했다.

Pending에는 비활성 재확인과 출정 상세를, Unknown에는 !Busy && !latched 조건의 기존 RetryReceipt와 출정 상세를 구분했다. `unknown`, `unknown-pressed`, `unknown-result`를 양해상도에 추가했다. 결과 예시는 같은 동결 재배달 ID가 확인된 경우만 보여주며 실제 재확인 호출·새 거래·결과 보장을 뜻하지 않는다. Pending/Unknown은 items/confirmed=null이며 확정·미지급 어느 쪽도 단정하지 않는다. Unknown 도장은 ‘결과 미확인’으로 분리했다. 공통12 패널은 제작하지 않았다.

최종 미리보기는 35PNG이며, 자산42PNG는 그대로다. 재배달의 actual_actions=ShowDispatch, Unknown=RetryReceipt/ShowDispatch, Pending=ShowDispatch 및 재확인 결과 예시 동일 receipt ID를 스크립트에서 추가 검사했다. 최신1280 Unknown 눌림과1920 재배달을 직접 열어 버튼 구성과 문구를 확인했다. 승인145PNG와 동결 근거는 불변이다.

PNG42개읽기/크기/alpha/재사용SHA,승인145PNG전후불변,동결사본4개원본불변,3가족×7=21상태의크기/alpha동일,영역/문구폭/행안쪽패딩,최초1/4/반복무기없음/기록품목없음/Pending미상/Eligible전용확정/재열기같은ID/긴원문미잘림/13ID중복없음/HTML누락0을검사했다. 자세한수는validation.json기준이다. 원화5개와최신1280최초/반복/목록/Eligible/Pending,1920최초·목록등을직접열어검토했다.

자체조립스크립트최초실행의for변수구문오류는수정후exit0으로재검증했다. 이것은제품코드/게임실행오류가아니다. 새생성5개와D전용TEMP/TMP후처리는완료,사용자파일/캐시삭제없음.

실제Unity/사용자저장재생/새지급·차감/API/전후클릭실행/Android48dp·safearea·터치입수는미검증이다. 같은ID와재지급없음의실제게임회귀는기존CODE115/116근거와구분했다. **04만통합검토를요청하며05는승인전대기**다.
