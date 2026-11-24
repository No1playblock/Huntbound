# UX-029 / INT-070 11 일시정지·패배·중단 기록

작성: UI/UX AI, 2026-11-21. 상태: **통합 대기**. 작업 디렉터리 D:/StealTheMove, 공유 develop. 기존 미커밋 변경과 Unity 제품 파일 보존. INT-070의 10 승인 후 11 한 화면만 제작했다.

통합 판정: 2026-11-21 INT-070에서 11 통과. 우편 봉랍·취소/포기·일시정지·패배·B 동일 건 및 39개 에셋/62개 미리보기 대조 승인. 후속 12 한 화면 배정.

## 결과와 산출물

- `AssetSources/Art/UX-029-pause-recovery/`: PNG 39개, 미리보기 62개(30개 상태 × 1280/1920 + 버튼/행 비교판 2개). `manifest.json`에 실제 경로·치수·알파·SHA·원본·재사용·슬라이스 기록.
- ImageGen 새 원화 5개: 일시정지 명패, 출정 포기 봉투, 실패 리본, B 기록철, 우편 봉랍. 투명 외곽과 독립 PNG, 글자/수치 없음. 도구 image_gen.imagegen, 모델명 미확인. `generation-records.json`, `source/` 보존.
- 승인 01 버튼의 강한 눌림/포커스/비활성과 04 행/도장/아이콘, 09 중성 대기판, 실제 제품 아이콘 재사용. 단색 차광은 코드 기반 UI 텍스처. 새 명패·봉투·리본·기록철·봉랍은 고정 비율, 버튼만 44/16/44/16 9-slice.
- `docs/reports/UX-029-pause-recovery.html`: 전체 보기, 양 해상도, 버튼 상태, 자산과 전환 링크. `button-state-panel-map.json`, `state-compositions.json`, `recovery-fixtures.json`, `validation.json`, `final-review.json`으로 구현 연결.
- 기준: `UX-029-screen-mockups/11-pause-failure-recovery-v2.png`, `docs/GAME.md`, `docs/tasks/INT-070.md`, `docs/handoffs/UX-027.md`, `UX-028.md`, 승인 01~10 인계. GAME/TASKS 갱신은 통합 담당.

## 현재 코드 기준

`DeliveryViewApprovedUi.ShowApprovedModal` 및 `ApprovedEscape`, `DeliveryView.Restart/Close`, `RecoveryExpedition/Product/HuntViewRecoveryRecords`, `RecoveryProductSettlement`를 읽었다. 문구는 `ApprovedCombatUi.json`, `RecoveryRecordText.json`, `SettlementPresentation.json`을 근거로 했다.

| 상태 | 허용 행동과 복귀 |
|---|---|
| 일시정지 | 계속하기/다시 출정/출정 포기. ESC는 재개. 도입 중 ESC는 처리하지 않음. |
| 포기 확인 | 돌아가기·ESC → 같은 일시정지, 확정 → Close. Dispose되면 기존 onClose 목적지, 종료 저장이 막혀 Dispose되지 않으면 기존 save 상태. 새 공통 12 패널은 제작하지 않음. |
| 저장 잠금 | 일시정지는 계속하기만, 포기 확인은 취소만. 실제 pending 분기의 버튼 제한 그대로. |
| 재개 | CloseApprovedModal이 이전 입력과 특수 입력을 버리고 approvedResumeGuard. 손을 놓은 프레임도 반환하고 그다음 새 입력부터 재개. 중성 대기 안내는 이번 UX 표현이며 기존 코드에 이 문구 패널이 이미 있다는 뜻은 아님. |
| 다시 출정 | 활동별 Restart 경로, 첫 입구. 제빵소는 ResetBakeryIntro 포함. 방 중간 복원 아님. |
| 패배 | 다시 출정/출정 화면으로. 확정 보유품·강화 유지, 미확정 보상 표시 없음. HP0은 오프라인 구동 숫자 예시이며 기존 승인08 참조 위 숫자 영역만 교정. 새 렘 패배 포즈 없음. |
| B Exploring | 현재 review 하나에 같은 기록 다시 조회/이 출정 포기 검토. 확인 단계에서 포기 취소·기록 유지 또는 보상 없이 포기 확정. |
| B Eligible | 같은 기록 조회/같은 출정 정산 재개. 전투 재개 버튼 없음. |
| B Pending/Blocked | 같은 출정 다시 확인만. 조회·포기·정산 재개·새 출정 버튼 없음. 실제 코드의 동일 Blocked 분기를 두 조건 예시로 표시. |
| 확정 영수증 | 기존 내역/04로 연결. Exploring·Eligible·확정 영수증 3행이 동시에 활성인 화면을 만들지 않음. |

포기 승인은 run ID·state·revision 검증이며 상태가 바뀌면 확인이 해제된다. 기록 다시 조회 결과를 무조건 성공/지급이라고 그리지 않는다. 재조회 후 Eligible 예시는 조건부 결과 fixture다. B 포기 확정 후 자동 새 출정하지 않는다.

## 출처와 검수

- 전투 배경/렘/HUD는 승인08 `previews/empty-1920.png`를 그대로 참조. 출정 상세 복귀는 승인06 B-open 참조. 실제 재시작/복귀 직후 새 플레이 캡처가 아니며 원래 활동별 실제 목적지는 콜백이 결정한다.
- B 출정 번호는 기존 `evidence/CODE-111/seed-final/result.json`의 Exploring/Eligible ID를 읽었다. 상태 그림은 `state_override_example=true`인 조립 fixture이며 이 회차에서 저장을 실행/변경하지 않았다. 번호는 이미지 자산에 굽지 않고 실제 `review.Token.stamp.runId`에 바인딩한다.
- 생성/조립 exit0: 39개 에셋, 62개 미리보기, 형상 상태14검사 실패0, 화면 영역133검사 실패0, 텍스트 폭178검사 실패0, HTML 누락 링크0. 기존 승인01~10 PNG455개 해시 보존, 제품 문구 JSON 불변.
- 독립 대조 exit0: 39개 PNG 해시·치수, 62개 미리보기 치수, 현재 상태별 허용 버튼, 저장 잠금, 취소 후 동일 일시정지/동일 Exploring 좌표, 패배 HP0 확인. `final-review.json`.
- 직접 열어 확인한 대표: pause-1280, pause-save-blocked-1280, abandon-1280/1920, defeat-1280, record-abandon-review-1280, record-eligible-1280, record-pending-1920, resume-release-wait-1920. 나머지는 정적 상태표·영역 검증 범위이며 전부 실제 플레이로 확인한 것이 아니다.

## 교정 이력

AI 첫 자체 이미지 검토에서 패배에 참조 HUD의 HP100이 남은 점을 발견해 0으로 교정했다. 단일 기록의 행 제목 세로 중앙과 출정 번호를 보완했다.

통합은 포기 봉투의 빈 빨간 사각 도장이 누락 텍스트 자리처럼 보인다고 지적했다. 영수증용 빈 도장을 제거하고, 작은 봉투 문양의 붉은 봉랍을 독립 PNG로 생성해 교체했다. 지급 완료 문구/도장과 구분. 반려 봉투는 `previews/rejected-v1/empty-stamp-abandon-*` 보존. 교정 후 양 해상도 봉투를 직접 열어 확인했다.

## 통합과 남은 확인

숫자·문구·기록 ID·상태와 입력 차단은 실제 모델/UI Toolkit 레이어 소유. 모달 차광은 배경 클릭을 막고 버튼 포커스/취소 복귀를 실제 연결한다. 기존 PNG/GUID 보존하여 임포트하며 카메라나 캐릭터를 새로 만들 필요 없음.

실제 Unity 입력/ESC/눌림·동시터치·재시작·저장 오류/재조회·포기/정산·장비 유지와 Android 실기기 검증은 미실행이다. API/저장/보상/코드·씬·스타일 제품 변경, 공유 에디터 조작, 자동화와 APK 없음. **11 통합 검토 후 12 별도 배정 대기.**
