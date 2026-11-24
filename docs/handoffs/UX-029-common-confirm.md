# UX-029 / INT-070 12 공통 확인·안내 인계

작성: UI/UX AI, 2026-11-21. 상태: **통합 대기**. D:/StealTheMove, 공유 develop의 기존 작업 보존. INT-070의 11 승인 후 마지막 12 한 화면만 제작했다. 제품/승인01~11 읽기 전용, 자신의 패키지·인계·보고서만 작성했다.

## 산출물

- `AssetSources/Art/UX-029-common-confirm/`: 독립 PNG **41개**, 미리보기 **56개**(27상태 × 1280/1920 + 버튼/슬롯 상태 비교판2).
- 새 ImageGen 원화2: 중성 저장/안내판1080×600, 아이템 툴팁 본체640×440. 투명 외곽/고정비율, 숫자·문구·아이콘 별도. 도구 image_gen.imagegen, 모델명 미확인. source와 generation-records 보존.
- 확인 봉투·봉랍·차광은 승인11 원본 그대로, 안내/대기는 승인09, 버튼/슬롯7상태 및 primary3은 승인01, 재료 아이콘/상세틀은 승인03, 스피너·경고는 승인04/제품 원본 재사용. 좌우 툴팁 꼬리·비대화형 표식 바탕은 단순 코드 기반 UI 도형. 화살표·체크는 같은 알파의 진한 잉크 파생.
- manifest에 경로·원본·치수·알파·SHA·재사용·슬라이스. 버튼은 44/16/44/16 9-slice로 다양한 폭에서 조립, 슬롯/봉투/안내판/툴팁은 고정비율. 승인 원본에 새 slice나 형상 변경하지 않음.
- `docs/reports/UX-029-common-confirm.html`: 상태별 실제 PNG·양해상도·전환표·에셋. `button-state-panel-map.json`, `state-compositions.json`, `common-fixtures.json`, `validation.json`, `final-review.json`.
- 기준: UX-029 `12-common-confirm-v2.png`, `docs/GAME.md`, `docs/tasks/INT-070.md`, 승인 `docs/handoffs/UX-027.md`, `UX-028.md`, 01~11 개별 인계.

## 현행과 제안 구분

| 문맥 | 표시/버튼과 클릭 뒤 |
|---|---|
| 강화 확인 봉투 | **시각 제안만**. +0→+1은 같은 손 슬롯의 전후이며 회수봉2개 소지가 아님. 기본 HP 피해12→15, 가드12/재발송24 고정, 부품16/3/13은 기존 검수 예시. 취소/강화 표시는 참조02에 연결하는 조립 설명이며 새 제품 클릭 단계/새 차감 핸들러 없음. 현행 `growthPrimary → ApproveMaintenance`가 Confirm 이동과 Maintain을 한 핸들러에서 실행함. |
| V3 Pending/Unknown | `V3Pending` 본문은 정보판. **Render의 기존 전역 growthRecover**를 유지. `State.Recover()`는 Locked이면 원래 approval의 requestId/runId/expectedRevision 등으로 ExecutePending, 아니면 Refresh. 새 승인·request ID를 만들지 않음. Chapter Pending의 비활성 규칙을 V3에 복사하지 않음. |
| V3 ReadFailed | 별도 경고판. 기존 전역 growthRecover는 ‘다시 읽기’. State.Recover의 실제 분기는 잠금 여부가 결정. 재료 catalog catch의 별도 growthMaterialReadRetry→Render와도 구분. 임의 ‘확인 실패’ 버튼 없음. |
| ApprovedSaveBlocked | 기존 approvedReadResult → ReadApprovedPending. Recovery/Seal/Chapter/Bakery 소유자별 같은 작업 Retry, 잠금 해제 때 CloseApprovedModal. 임의 완료/영수증을 생성하지 않음. |
| Chapter Pending | 같은 결과를 확인 중인 중립 문구와 스피너. chapterRetry 비활성, 출정 상세는 기존 ShowDispatch. unresolved receipt는 새 출정을 계속 막음. |
| Chapter Unknown/ReadError | `RetryReceipt`는 !Busy&&!latched&&State!=Pending일 때만. 같은 ActiveReceipt.Id/실행 건을 유지하며 결과는 실제 재조회에 따름. Busy 예시 비활성. 확정되었을 때만 기존04 실제 영수증 참조. |
| 재료 탭 선택 | 현재03의 selectedMaterialId 갱신과 인라인 상세·동적 획득처. 조회/선택으로 지급·차감 없음. 13/4는 예시, 실제 공통 원장. |
| 좌우 툴팁 | **클릭 기반 배치 시각 제안만**. hover/새 팝업/현재 제품 callback을 만들지 않음. 닫기는 같은 선택 유지라는 제안, 획득처는 현재03 경로 참조. 잠금 선행 MAIN_1_2는 직접 재료 지급이 아닌 반복 출정 해금 기록, 해금 후도 메인1-2 카드에서 반복 출정. |
| 지급·장착 표식 | 문구/체크가 따로 올라가는 비대화형 바탕. 버튼 모서리·빛나는 테두리·눌림/포커스 없음. picking 무시, 실제 확정/장착 모델일 때만 표시. 선택 셀·입력 포커스와 각각 구분. |

소스: `GrowthUI/DeliveryGrowthV3.cs`, `DeliveryGrowthScreen.cs`, `DeliveryGrowthUIState.cs`, `ChapterDispatchUI/ChapterDispatchScreen.cs`, `DeliveryViewApprovedUi.cs`. 문구는 GrowthText/ApprovedCombatUi/Skin을 읽었다. Skin의 옛 Pending ‘지급 완료 전’ 단정 문구는 제품을 수정하지 않고 시안에서 결과 미확정 중립 문구로 교정 제안했다.

## 교정과 판단 기록

- AI는 처음 V3Pending 내부만 보고 버튼이 없다고 설명했다. Render 공통 분기에서 기존 growthRecover를 확인한 뒤 설명·그림·전환표를 정정하고 통합에 전달했다. 현재 패키지는 그 기존 버튼을 반영했다. 실제 제품 기능을 변경한 것이 아니다.
- 첫 조립에서 재료 참조 파일명 inventory가 없어 스크립트가 중단됐다. 실제 승인 parts 경로로 수정해 재실행했다. 승인 파일 변경 없음.
- AI 자체 검토로 봉투의 작은 강화 숫자 여백/종이 위 화살표·표식 체크 대비를 보완했다.
- 통합은 저장 제목의 상단 금선 접촉과 봉투 제목의 접힘선/버튼의 줄무늬 접촉을 지적했다. 저장판 모든 제목을 내부 중앙 y326으로, 봉투 제목y380·버튼y690/높이64로 조립만 교정. 제목은 접힘선 아래, 버튼은 테두리 위에 여백 확보. 반려본 `previews/rejected-v1/` 보존.

## 실제 검증

- 최종 조립 exit0: PNG41, 미리보기56, 상태 외곽/알파14검사 실패0, 화면 영역150검사 실패0, 텍스트 폭113검사 실패0, HTML 누락 링크0. 제품 문구 JSON 원본 불변.
- 승인01~11 PNG **494개 해시 보존**. 별도 독립 검사 exit0: 41개 해시·치수/56개 치수, V3 기존 전역 복구 버튼, Chapter Pending/Busy 비활성·Unknown 허용, 제안 표기, 비대화형 표식에 행동 없음, 저장판 전 제목의 띠 내부 포함, 봉투 제목/버튼 여백 확인. `final-review.json`.
- 직접 이미지 확인: 제안 봉투1280/1920, V3-pending1280/1920, ApprovedSaveBlocked1920, ChapterPending1280/Unknown1280, 좌/우 툴팁1280, 선택/포커스 비교1280, 지급 표식1280. 나머지는 상태표·정적 검사 범위이며 모두 실제 플레이로 확인했다고 하지 않는다.
- 버튼/슬롯 상태 비교판은 1920×1240/1280×826, 나머지 전 화면은1920×1080/1280×720.

## 통합과 남은 검증

이 자료는 오프라인 PNG 조립이며 Unity 플레이/터치/포커스/스피너 애니메이션·저장/실행 ID 중복 방지·차감/지급을 실행하지 않았다. 데이터·문구·수치·IDs와 버튼 활성은 실제 모델에서 바인딩하고 그림에 굽지 않는다. 모달 표시·좌우 꼬리 배치는 배치 제안과 실제 화면을 구분해 적용 여부를 판단한다.

제품 C#/USS/UXML/.meta/씬/저장, GAME/TASKS, 다른 담당 문서는 수정하지 않음. 일괄 Unity 임포트·APK·자동화 없음. 12 통합 검수 후 마지막 화면 승인 판정을 요청한다. 후속 제품 적용은 통합이 별도 배정한다.
