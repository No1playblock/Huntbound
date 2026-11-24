# UX-029 재료 가방 분리 자산 · INT-070 03

## 현재 상태와 산출물

03-materials-v3 한 화면, 통합 교정 반영 후 검토 대기. 01/02 통합 승인 뒤03만 제작했고 **04정산은 시작하지 않았다.** 제품/Unity/사용자 저장/메타/공유 씬·설정·코드·USS/GAME/TASKS/다른 작업 카드 변경 없음.

- 검수: `D:/StealTheMove/docs/reports/UX-029-materials.html`
- 전용 납품: `D:/StealTheMove/AssetSources/Art/UX-029-materials/`
- 실제 PNG·크기·alpha·SHA·원본·slice/내용 여백: `manifest.json`
- 입력/누름/클릭뒤 상세/획득처/호출자 복귀: `button-state-panel-map.json`
- 주입 시각 예시와 큐/지급 구분: `query-fixtures.json`
- 독립 상태 구성과 글자 레이어: `state-compositions.json`
- 검사·측정: `validation.json`, `preview-measurements.json`
- 생성 도구·요청·원화: `generation-records.json`, `source/`

## 제작과 재사용

image_gen.imagegen으로 **빈 금속 재료 서랍·종이 상세 태그·소형 획득처 행3원본**을 생성했다. 모델명은 도구가 미표시해 미확인이다. 각 원본에 글자·숫자·아이템·캐릭터·필터·한도·제작 주석을 굽지 않았다. alpha>8경계+4px여유 크롭 후 비율 유지해1230×730/574×730/440×94로 정규화했다. 서랍/태그는 고정비율 contain, 행만 L28/T18/R28/B18의 오프라인 slice후보다. 큰기판을 동일 사각패널 하나로 대체하지 않았다.

01승인 컨트롤·배경31개는 바이트 재사용,02의 공통 부품1개와 실제 제품 원단/기존 출정 그림4개도 그대로 재사용했다. light paper용 잉크 기호2개는 기존 alpha보존 색 변형, 획득처 행7상태는 같은 base에서 파생했다. **export48개는 신규48그림이 아니며 신규 빈 그림3개를 포함한 복사/파생 파일수다.** 제품/meta/기존 승인PNG를 교체하지 않았다.

승인01/02의97개 PNG를 작업 전후 SHA로 보호했다. 동일 폴더 파일을 재생성하지 않았다. 새 행의 눌림은 밝은 종이를 충분히 어둡게 하되 alpha/모서리좌표를 보존했고 선택+포커스는 같은cyan을 공유한다. 모바일 hover는 없다.

## 실제 계약과 필드

`Growth/Materials.json`, `DeliveryGrowthV3.V3Materials/OpenMaterials`, `HuntViewMaterialWallet.ApprovedMaterialOffer`, `HuntViewApprovedNavigation.NavigateApprovedGrowth/RestoreApprovedGrowthNavigation`, ChapterStages Presentation을 읽었다. 게임 기준과 INT-070/AI검증 지침을 따랐다. 문서/코드를 읽은 것과 API/실제 플레이 실행은 구분한다.

보유 예시는 canonical **REM_MAINTENANCE_PART13 / REM_REINFORCEMENT_FABRIC4 각 한 행**이다. 가짜 활동별 중복 부품·소인합금0·전체필터·2/24한도 표시는 넣지 않았다. 빈칸32개는 현행 max(32,catalog.Count)의 표시 여백이지 용량32제한이 아니다. 1/1은 기존 단일 페이지 표시다.

0예시는 유효한 원단 ID를 catalog가 Quantity0으로 반환할 때만 보여주는 시각 fixture다. 실제 catalog에 해당 행이 없다면 새0행을 생성하지 않는다. 원단의 현재 연결된 사용처 없음도 재료 정의를 따르며 새 강화 소비처를 만들지 않았다. 보유량/설명/SourceLinked/행 제목/Allowed/Reason/잠금은 실제 제품 조회를 바인딩해야 한다.

`query-fixtures.json`은 **주입한 시각 예시**다. 실제 지갑 projection/C# getter/거래를 이번에 실행한 것으로 보고하지 않는다. 모든 query_grants_rewards=false이며 조회/선택/복귀가 지급이나 차감을 일으키지 않는다.

## 선택·획득처·복귀 상태

1280×720·1920×1080 각각 parts/fabric/zero/from-upgrade/returned/pressed/focus/prerequisite/source-open/source-locked/source-prerequisite11상태를 조립했다. 승인02의 done그림2장은 원래 강화 복귀 예시로 바이트 재사용했다. 승인 상태판2장/새 행 상태판2장/0·4·13·999 수량판2장도 연결했다. 출정 전체 목적지 그림은06범위이며 이번 source보기는03의 연결 의미를 확인하는 오프라인 재사용 조립이다. 새 출정 팝업을 만들거나06최종아트를 승인한 것이 아니다.

- 일반 인벤토리 진입: 강화복귀CTA없음. 장비보기는01장비탭, 뒤로는 실제 호출자.
- MaterialsReturnPage=Maintenance: 강화로돌아가기만 추가. 같은강화대상/단계/선택과 실제 재조회 보유량을 복원. 여기서는 완료+1/부품13의 승인02그림을 사용해13/4가 바뀌지 않는 시각 흐름을 보여준다. 실제 장부 불변 검증 실행은 아니다.
- 재료 셀은 상세만 갱신. 빈칸은 입력없음. SourceLinked=false만 획득처 행 비활성; 연결된 잠금 획득처 상세 관람은 가능하고 출정CTA만 실제조건에 따라 비활성.
- 실제 경로는 material:<canonical ID> → 공통 지갑 동적projection/ApprovedMaterialOffer → 현재 목적지/선행임무. B/C고정목록이나 강제 입장이 아니다.

## 통합 지적과 교정

1. 최초1280 수량13/4와 페이지표시가 기판 아래 윤곽에 가까웠다. `previews/rejected-quantity-page/parts-{1280,1920}.png`에 원본을 보존했다. 수량은셀좌표+72,+72의우하단앵커,14px안쪽안전영역으로 올리고 페이지y874→850으로 이동했다. 0/4/13/999실제표시크기판과글자상자포함검사를 추가했다. 마지막1280판에서 숫자전체가 모서리안쪽에 들어오는 것을 직접 열어 확인했다.
2. MAIN_1_2 선행 임무를 직접 부품 획득처럼 표시한 오류를 통합이 발견했다. 기존 `recordOnlyPreview`에 신규 장비·재료 지급 없음이 명시되어 있는데 시각 예시에 반영하지 못했다. 최종 source-prerequisite는 **선행임무 / 완료하면1-2메인재배달해금 / 이단계는완료기록만저장 / 신규장비·재료지급없음**으로 바꾸고 부품 그림을 제거했다. fixture에는 route_kind=unlock-prerequisite,completion_record_only=true,reward_grant_expected=false,query_grants_rewards=false,unlocks_offer_id=REDELIVERY_T1을 명시했다. 직접 지급 안내가 없는지 별도 검사했다.
3. 통합은 해금후 REDELIVERY_T1도 실제 NavigateApprovedGrowth가 `chapter.Text.stages[1].id`로 바꿔 MAIN_1_2카드를 선택함을 전달했다. 해당 코드와 `evidence/CODE-115/native/1920/19-redelivery-prerequisite-source.png`를 직접 열었다. source-open도 **메인1-2카드/반복완료보상/반복출정**으로 표시하고 actual_destination_id=MAIN_1_2/reward_section=repeat로 교정했다. 독립재배달팝업/즉시입장이 아니다. 전체 최초·반복 보상 품목과 수량은 실제 출정 상세 데이터가 결정한다.

## 검증 결과와 한계

PNG48개 읽기/크기/alpha·복사SHA, 승인97PNG전후불변,4가족×7상태28개의alpha/크기일치,조립영역/문구폭/수량14px여백/canonical중복/호출자별CTA조건/선행단계무지급표시/모든조회무지급/HTML로컬링크를 검사해실패0을저장했다. 자세한횟수는validation.json기준이다. 실제 원본/최신1280재료선택/0/잠금/선행/반복획득/강화호출과1920조립,수량판/행상태판을직접열어검토했다. 원화생성과후처리는성공했으며사용자파일/캐시삭제없음,TEMP/TMP는D전용경로다.

실제 Unity/기존저장 재열기/버튼클릭/거래/공통projection실행/Android48dp·safearea는미검증이다. 후처리 한 번은실행이sessionID로계속중인데PNG를일찍열어이전판/아직없는파일을읽은도구오류가있었다. 실행완료exit0을폴링한후최신판을다시열어분리했다. 이를성공UI검증으로앞당겨기록하지않았다.

03통합검토를요청하며승인/보완전04정산작업을시작하지않는다. 예약/상주루프/APK없음.

## 통합 승인 후속

2026-11-21 통합이 수정한1280수량/선행임무 분리,1920강화호출복귀/잠금보기와48에셋·30미리보기의 해시·치수·전환표 MAIN1-2반복출정연결을 독립 확인해 **03 재료가방 통과**를 전달했다. 이후 승인03 PNG와 제작 스크립트는 수정하지 않는다. 다음04정산 한 장 지시를 받았으며05허브는 대기다. 아트/오프라인 조립 승인과 실제 제품 연결 검증을 구분한다.
