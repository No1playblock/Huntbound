# UX-029 / INT-070 07 장비 비교

결과: **통합 검토 대기**. 기준07-comparison-v2의비교구성을현행CompactInventory의손장비한개계약에맞췄다.08전투HUD는시작하지않았다.

통합 후속: INT-070이07을통과로판정했다. 통합은태그/영수증발장착상태교정·회수봉한개/손강화구분을확인하고54에셋/28미리보기파일·치수를대조했다고전달했다. final-review의실제제목상자포함검사는22개다(아래초기기록20을정정). 다음배정은08HUD한장이며09는대기다.

## 산출물

- [HTML 검수](../reports/UX-029-comparison.html)
- `AssetSources/Art/UX-029-comparison/`: source/export/previews/build_package.py 및 manifest/전환표/state-compositions/fixtures/validation/final-review JSON.
- 신규ImageGen원화2: comparison-paper,comparison-equipment-tag. 프롬프트·원본경로·투명요청은generation-records.json. 모델명미확인.
- export54PNG=신규정규화2+승인01원본복사42+태그상태파생7+증감칩색상파생3. 새로54장을그렸다는뜻이아니다.
- 비교종이700×740/태그280×132 RGBA,외부transparent/내부opaque. 고정비율contain으로9-slice하지않는다. 글자·수치·아이콘은별도UI레이어다.
- 버튼512×80/slice44·16·44·16,탭640×80/slice64·18·64·18,작은장비셀은승인01원본재사용. 청사진장착판/금속가방/렘/회수봉/meta를편집하지않았다. 별도meta생성없음.
- 13상태×2=26전체화면+컨트롤비교2=28PNG,1280×720/1920×1080. 컨트롤시트는전체게임화면이아니다.

## 실제 계약과 수치

직접읽은근거: HuntViewChapterDispatch.Compare, DeliveryGrowthCompactInventory.cs, DeliveryBakeryGrowthOverlay.cs, Growth/InitialContract.json, FirstRoom.json. Compare는완료된실제영수증의instanceId/slotId를검증해같은Inventory에서해당손장비를Select한다. 별도신규비교씬을만들지않았다. 초기영수증fixture의실제instanceId를04읽기전용자료에서그대로재사용했다. 기술ID는제품그림에출력하지않는다.

slotBonus는handMaintenanceLevel==0이면0,아니면firstMaintenanceHpBonus3이다. 현재피해는장착품없으면12/있으면12+slotBonus,선택장착후는12+slotBonus다. 가드12/재발송24는같다. 실제전투preview는Overlay가FirstRoom의attackDamage/guardDamage/resends[0].damage로전달한다.

- unequipped:미장착손+0,12→12.
- unequipped-slot1:손+1저장후해제된상태에서재장착미리보기,12→15.
- same-equipped/equipped-after:같은실제인스턴스장착손+1,15→15/모두동일. 장착중버튼은비활성이고장착해제·강화는기존행동이다.
- unequipped-after:해제후현재피해12,같은후보다시장착후15. 슬롯정비단계+1은남는다.
- empty:보유없음,장착/강화버튼없음/뒤로만. 초기목업에있던비활성두버튼도현행CompactInventory에맞게제거했다.
- unsupported:현재손부위만지원/다른부위외형준비중이라는정보디자인. 실제로미지원슬롯클릭후새화면을여는기능이아니다. 비활성컨트롤표본만제시한다.
- receipt-entry/receipt-equipped:첫영수증의동일수령품,손+0/12→12. Back은기존approvedReceiptCaller로같은영수증에돌아간다.04같은발급건그림을HTML에참조했다.

**회수봉한개만보유한다.** +0/+1두회수봉을대체후보로함께그리지않았다. 각태그는현재장착과동일선택품의역할비교이며동일ID다. 슬롯정비단계는태그아래‘손부위강화+0/+1’로명시하고장착셀에만기존단계배지를보인다. 유효복수인스턴스가없는대체장비·교체완료는미제작/향후조건부로전환표에보류했다.

증가/동일/감소칩은승인버튼의같은alpha에서색상을파생하고부호/문구를UI에따로쓴다. 감소칩은현재장착비교에적용할유효감소후보가없어컨트롤시각표본‘−’만있다. 가상수치나새장비를만들지않았다. 장착해제의실제효과15→12는결과예시에만명시했다.

## 클릭과 외형 제약

셀State.Select는미리보기만,장착State.Equip(false)/해제State.Equip(true)가기존확정행동이다. 수치변경과단계유지는위규칙식으로오프라인재구성했다. 강화는기존State.Navigate(Maintenance)이며02그림을연결한다. 장비/재료탭은기존Inventory flag로01/03,뒤로는기존Back/호출이력과04영수증ID를따른다. 조회·미리보기에지급·재료차감없다. 모든전환은button-state-panel-map에명시했다.

렘은01에서확인한실제고정초상원본이다. 손슬롯해제여부와초상의회수봉은동기화되지않으며그림에도‘캐릭터는고정초상’이라고명시한다. 신규무기없는캐릭터를제작하거나외형토글을활성화하지않았다. 장식태그/수치칩/제목띠는클릭대상이아니다. 모바일hover없음.

## 교정·검증과 한계

직접1920receipt-equipped에서영수증호출안내와장착결과가겹치는것을확인했고통합도같은증상을전달했다. 한줄결과‘장착상태확인·정산수령품’으로합쳤다. 이전판은previews/rejected-v1/receipt-result-overlap.png에보존했다. 통합이지적한태그제목의얇은상단띠겹침은승인버튼을장식제목띠240×40으로별도올려중앙정렬했다. 아이템명/손슬롯도안쪽으로옮겼다. 가방페이지는832→806으로올렸다.

교정중생성기의조건식else공백누락은수정후exit0으로재검증했다. 제품오류가아니다. 최종receipt-equipped1280/1920을직접열어한줄결과와명패중앙을확인했고,미장착slot1/같은장착/빈가방1280도직접열었다.

최종54PNG읽기·SHA·치수,태그/버튼/셀21상태동일alpha,713조립영역/562문구폭실패0,승인01~06의294PNG불변,12→15/15→15/고정12·24/동일instance와receipt ID/HTML링크누락0이다. final-review.json에서제목글자20개가제목띠안쪽여백에포함되는것과결과한줄을별도검사했다. 검사수를게임플레이횟수로해석하지않는다.

실제Unity/런타임장착·해제/거래·저장/영수증왕복/Android터치·safearea/키보드포커스는미검증이다. 상태결과는주입데이터와오프라인그림이며거래성공을보고하는것이아니다. GAME/TASKS/제품C#/USS/UXML/씬/설정/meta/저장/APK변경없음. 승인키트[UX027](UX-027.md)/[UX028](UX-028.md),[게임규칙](../GAME.md)참조. **07만검토요청,08은통합지시전대기**.
