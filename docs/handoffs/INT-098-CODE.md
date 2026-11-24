# INT-098 · 본편 최초·재완료 보상 제품 적용

**제품 적용·최신 합본 검증 완료 / 통합 인수 대기.** Unity6000.4.7f1의 전용 CODE-113 사본에서 검증했다. 현재 제품145개 C# 소스를 포함한335개 소스·데이터·메타·참조 에셋이 실행 사본과 일치한다. 공유 에디터·실사용자 저장·APK·자동화 예약은 조작하지 않았다. GAME/TASKS는 수정하지 않고 통합에 인수를 요청한다.

## 적용 결과

| 본편 | 최초 완료 총량 | 다른 새 출정 재완료 |
|---|---|---|
| 1-1 | 기존 회수봉1·정비 부품4 | 정비 부품1·장비0 |
| 1-2 | 기존 기록 전용 | 기존 별도 재배달 경로·재료3/2 유지 |
| 1-3 | 정비 부품2 | 정비 부품1 |
| 1-4 | 정비 부품2 | 정비 부품1 |
| 1-5 | 정비 부품3 | 정비 부품2 |
| 1-6 | 정비 부품4 | 정비 부품3 |

1-2 별도 재배달과 B의 신규 정식 장비는 별도 사용자 승인 강화 작업의 결과를 그대로 합쳤다. 이를 본편의 다른 지도나 신규 보상으로 대체하지 않는다. 과거 완료의 최초 보상 소급은0이다.

- 완료와 본편 부품 지급을 같은 CAS에 기록한다. 새 등록 때 버전·정책 해시·최초/반복을 동결한다. 원 영수증 조회·응답 유실 재확인은 같은 run을 사용해 추가 지급0이다.
- V1 첫 지급/정비 계약과 `materialBalance=4−3` 불변식은 유지하고, 새 반복 잔액은 같은 V1 완료 payload의 `repeatMaterialBalance`에 보관한다. 가방은 V1순잔액+V1반복+본편+기존 활동 순잔액을 한 번씩 합산하고, 합본 강화의 승인된 생산 원장 debit을 한 번 뺀다.
- 본편1-3~6 재완료는 같은 최신 Stage/방/도어/카메라 정의에서 새 run으로 시작한다. 1-2의 기존 별도 재배달은 유지한다. 과거 record-only 완료는 ‘기존 완료’와 소급 없음 안내, 실제 신규 최초 지급 증거만 ‘수령 완료’로 표시한다. 수령한 최초 품목 수량은 동결된 영수증을 읽는다.
- 가방·출정 상세·영수증의 정비 부품은 실제 가방의 톱니/볼트 자산으로 통일했다. 도장은 ‘최초 보상/재완료 보상’으로 줄였다. 긴 잠금 안내 아래 품목은 기존 문서 스크롤로 읽고 하단 캡처를 따로 남겼다.
- 선택 전 경로 전체/선택 후 오른쪽 의뢰서가 뜨는 구조를 유지했다. 문서·카드·안내 좌표는 바꾸지 않고 선택 중 ScrollView 영역만 제한해 native 스크롤 및 클릭 판정을 맞췄다.

## 실제 검증 — 각각 별도 범위, 고유 검사 합계 아님

| 묶음 | 판정 | 실제 조건 |
|---|---|---|
| 최신 합본 본편 | exit0 /599 | 실제 Product.Start·public 전투/AI·3방 도보·명시정산. 최초와 반복2회, pre/postcommit·stale·패배·포기·정비-3·동결 정책 재조회 |
| 최신 합본 회귀 | exit0 /109 | 별도 프로세스 실제 지급 payload 읽기, 진짜 CODE110 B/C/Eligible 재조회·원건 복구, 실제 재배달3/2+승인 정식 무기1, 중복 장비0·자동 장착0, 새 B/C 진입·포기·활성 중복 시작 거절 |
| 최종1920 UI | exit0 /669 | 4종 실제 저장 표본×본편6개·가방·실제 첫 완료2/다음 run 반복1. 실제 ScrollView.contentViewport에서 타일/수량/아이콘을 순차 확인. 합성 pooled pointer, 실제 공식 콜백 사용 |
| 소스·자산 보존 | 473통과 /0실패 | 현재 제품/clone335파일 일치, 기존 메타·73개 원본/GUID·36개 맵 JSON·기존 계약·first/repeat 경로 일치 |

원본 결과: [본편](../../evidence/INT-098/code/combined-reward-v1/result.json), [합본 회귀](../../evidence/INT-098/code/combined-regression-v1/result.json), [최종UI](../../evidence/INT-098/code/ui-final-v1/result.json), [보존](../../evidence/INT-098/code/source-protection.json), [최종소스](../../evidence/INT-098/code/final-source-manifest.json), [합본판정](../../evidence/INT-098/code/combined-validation.json). 변경·판정·캡처 모음은 [기술 보고서](../reports/INT-098-code.html)와 [검증표](../../evidence/INT-098/code/acceptance.json)에 있다.

최종UI 원본50장 중 root가 대표6장을 직접 열었다. 상세2/1·정상닫기X, 기존 완료/소급 없음, 스크롤한1-6의4/3, 실제 최초/반복 paper2/1, 실제 가방8의 같은 아이콘을 확인했다. 다음 반복 뒤 잔액9는 실제 원장/UI assertion 근거다. [직접 검토·6SHA](../../evidence/INT-098/code/root-visual-review.json). 한 화면에 모든 품목이 동시에 보인다고 주장하지 않는다. UX도 같은 최종 원본8장을 직접 검토해 추가 시각 차단 결함 없음을 확인했다. [UX 최종 인계](INT-098-UX.md), [8개 원본 SHA](../../evidence/INT-098/ux/final-capture-hashes.json). 실제 Unity 실행은 코딩 근거이며 UX 독립 실행으로 확대하지 않는다.

## 변경 파일과 연결

핵심 코드: `ChapterStages/DeliveryMainRewardPolicy.cs`, `ChapterCompletionWriter.cs`, `ChapterReadSources.cs`, `ChapterStageProduct.cs`, `Growth/DeliveryGrowthLedger.cs`, `DeliveryBakeryGrowthProduct.cs`, `Growth/DeliveryMaterialWallet.cs`, `DeliveryMaterialWalletProduct.cs`.

표시/연결: `HuntViewChapterDispatch.cs`, `HuntViewMaterialWallet.cs`, `DeliveryViewChapterStage.cs`, `DeliveryBakeryGrowthOverlay.cs`, `GrowthUI/DeliveryGrowthV3.cs`, `ChapterDispatchUI/ChapterDispatchData.cs`, `ChapterDispatchCards.cs`, `ChapterDispatchScreen.cs`. B/C/재배달 Reader에는 같은 V1 보상 정책을 전달했고 `SealProduct/DeliverySealProductEntry.cs`는 첫 해금 영수증을 계속 사용한다.

데이터/스타일: `Resources/Delivery/ChapterStages/MainRewards.json`, `Presentation.json`, `ChapterDispatchUI/Skin.json`, `Dispatch06.uss`. 새 정책과 새 C#에만 새 meta를 만들고 기존 meta는 보존했다. 기존 승인06문서/닫기PNG를 clone에 맞춘 것은 제품 원본 재제작이 아니다. 실제 source/meta 경로·SHA는 위 최종 manifest가 권위다.

공유 강화 변경과 겹친5개 파일은 소유 반환까지 덮어쓰지 않았다. 이전 실행141소스와 DLL은 `verified-before-combined/`, 충돌 당시 비교는 `shared-enhancement-conflict.json`에 보존했다. 강화의14종/+5/신규 B·재배달 장비·생산 debit은 별도 승인 결과이며 [강화 인계](mail-followup-upgrade.md)의 기능이다. 반환 후145소스 합본에서599/109/669를 검증했으므로 이전 고정 clone의 성공을 현재 제품과 혼동하지 않는다.

## 발견·수정·재검증

- 실제 회귀78검사 뒤, MAIN1-4 반복 완료가 여럿이면 C 입장의 SingleOrDefault가 예외였다. 최초 완료 fact와 같은 가장 이른 영수증을 선택하도록 수정하고 모든 profile/domain/contract/proof 검증을 유지했다. 같은 회귀92검사 후 최신 합본109검사 통과.
- 초기 UI의 제목 검사와 복귀 어댑터가 기존 제품 흐름을 잘못 기대했다. 제품을 그 기대에 맞추지 않고 실제 선택ID/표시 제목, 정산→스토리→허브 가방 콜백을 검사하도록 교정했다.
- 기존451/225의 clip 검사가 ScrollView 실제 viewport를 놓쳐 일부 하단 행을 보인다고 집계했다. 원본은 보존하고 최종 가시성 근거에서 제외했다. 실제 viewport+타일 전체 native ScrollTo+프레임 대기+하단PNG 기준으로 전체669검사를 다시 수행했다.
- 실제 PNG에서 긴 스탬프/다른 부품 그림을 발견했다. 가방을 권위로 삼아 변경했고, Skin 설정 위의 RewardTile 런타임 override까지 교정했다. 최종669는 실제 Image 참조와 PNG를 대조했다.

실패/교정의 상세 기록은 아래 접기에 보존한다. 성공만 남기려고 로그를 지우지 않았다.

## 한계·통합 요청

- 진짜 구 완료 저장 표본은1-3/1-4만 검증했다. 구 완료1-5/1-6 파일은 없었으며 이를 만든 것으로 보고하지 않는다. 신규 최초/반복 흐름은 네 스테이지 모두 실제 실행했다.
- public 명령과 AI를 사용한 제어된 모델/Play 검수이며 사람 자연 플레이·물리 단말/OS 입력·Android/APK·분산 프로세스 동시 live lease는 미검증이다. 새 보상 본편과 다른 전체 B/C 전투를 불필요하게 재완주하지 않았다.
- 사용자의 요구는 지급/반복 연결과 보존, 수량은 통합 확정 전달이다. AI가 코드·데이터·검수 코드를 작성하고 CLI Unity 실행·원본 확인을 수행했다. 재미/체감이나 사용자의 판단 이유를 추정하지 않는다.

통합에는 GAME/TASKS 상태 인수와 최종 결과 연결을 요청한다. 다음 우선순위는 실제 단말 터치 인수이며 새 기능을 확대하지 않는다.

<details><summary>작업 중 기록과 실패 보존 이력</summary>


상태: 고정 격리 사본 모델·회귀 통과, 1920 시각 재검수·공유 강화 변경 통합 대기. 코딩 대화 제품 단독 소유, 전용 CODE-113 사본의 검증은 순차 실행한다. 공용 에디터·실사용자 저장·APK·예약은 사용하지 않는다. 공용 GAME/TASKS는 수정하지 않는다.

## 사용자 요구와 선택

통합이 전달한 사용자 요청은 1-2를 제외한 본편의 최초·새 출정 재완료 보상을 실제 가방과 정산까지 연결하는 것이다. 최종 수량은 1-1 기존 회수봉1·부품4/재1, 1-3 부품2/재1, 1-4 부품2/재1, 1-5 부품3/재2, 1-6 부품4/재3이다. 과거 완료에 최초 보상을 소급하지 않는다. 이 수량은 통합 확정이며 AI 초안5/6/7/9는 채택하지 않았다.

AI는 원장·게임 진입·표시 코드를 작성하고 검증 하네스를 준비했다. 두 저장 파일을 순서대로 쓰는 대신, 기존 완료 CAS 안에서 보상과 영수증을 함께 확정하는 방식을 선택했다. 기존 지급/맵 계약의 직렬화 모양과 해시는 유지한다.

## 구현 경계

- `DeliveryMainRewardPolicy`와 `MainRewards.json`: 버전별 수량 데이터. 등록할 때 버전·해시를 동결하고 조회/확정 시 대조한다. 알려진 옛 버전을 수정하거나 삭제하면 안 된다.
- V1 첫 배달: 기존 `materialBalance=첫4−정비3`는 유지한다. 같은 완료 payload에 별도 `repeatMaterialBalance`와 반복 영수증 전후 수량을 검증한다. 등록 당시 옵션이 없는 구 run은 0으로 유지하고 새 보상으로 승격하지 않는다.
- 본편 Writer: 새 등록 스탬프에 버전·해시·최초/반복을 동결하고 완료 이벤트의 delta를 같은 CAS로 저장한다. 구 이벤트는 record-only0이다. 1-2의 중복 완료 제한을 유지하고 1-3~6만 새 run 재완료를 허용한다.
- 게이트는 첫 완료 fact 하나를 유지하며 모든 실제 run 영수증은 원장에 남긴다. FirstDeliveryReader는 원래 firstGrantRunId를 계속 사용한다.
- 가방은 V1 기존 순잔액+V1 반복 순잔액+본편 순잔액+재배달/B/C 기존 순잔액을 각 한 번만 합산한다. 정비 표시를 제품 호스트에서 공통 조회에 연결하되 기존 V1 승인·조건·단일 -3 차감은 바꾸지 않는다.
- UI는 최초 지급 증거가 있을 때만 ‘수령 완료’, 과거 record-only 완료에는 ‘기존 완료’와 소급 없음 안내를 표시한다. 반복의 목적지는 같은 본편 정의다. 1-2는 기존 별도 재배달 목적지를 사용한다.

## 진행 중 근거

원본/meta 백업은 `evidence/INT-098/code/before-source/`, 역할별 읽기 검토는 `static-preparation.md`, `integration-review.md` 및 `docs/handoffs/INT-098-GROWTH.md`를 참조한다. 원화/맵/방/도어/카메라 데이터는 이번 구현에서 수정하지 않았다.

전체 제품 141개 소스의 독립 Roslyn 컴파일 v2/v3/v4는 exit0이다. 최초 v1은 검증 rsp에 `UNITY_5_3_OR_NEWER`가 빠져 기존 Recovery 타입이 제외된 오류였다. 검증 define을 맞춰 재실행했고 제품 오류 수정으로 보고하지 않는다. 이는 Unity Play 또는 저장 실패 경계의 실행 결과가 아니다.

실제 public 전투·도어·명시정산·메모리 CAS·재조회와 1920 Play 화면 검수는 전용 하네스 준비 중이다. 실행 전에는 성공으로 집계하지 않는다. 구 실제 저장과 이번에 새로 만든 legacy 표본은 결과에서 구분한다.

## 이전 작업 보호

콤보의 실제 149/99/64/35 검사는 별도 `combo-end-window`에 마무리했다. INT-098 시작 직전 고정 소스 보호 359검사/73원본 SHA는 `evidence/combo-end-window/source-protection-before-int098.json`이다. 이 후속 변경을 이전 검증 사본과 무조건 동일하다고 주장하지 않는다. 원래 evidence는 덮어쓰지 않는다.


## 실제 실행 중간 결과와 수정

- `reward-play-v2/result.json`: exit0,599검사/46,709model steps/23개 행. 1-1 최초4와 서로 다른 재완료1씩2회, 1-3~6 최초2/2/3/4와 재완료1/1/2/3씩2회, 실제 AI 패배·포기0, pre/postcommit·stale·정비-3·원본 receipt 재조회. 전투/도어/완료 proof는 public 모델로 얻었고 HP/승리/evidence setter를 쓰지 않았다.
- `regression-v2/result.json`: exit0,92검사. 앞 프로세스가 저장한 실제 payload를 다른 Unity 프로세스가 읽기, 1-2 별도 재배달3/2 실제 전투·정산, 실제 CODE110 B/C 원문 복제 읽기와 C Eligible 원건 복구1회, 신규 B/C 엄격 진입/포기, 동일 Context의 활성 중복 시작 거절. B/C 전체 전투 재완주는 이번 범위에서 반복하지 않았다.
- 실제 `regression-v1`은78검사 뒤 C 입장 실패를 발견했다. MAIN1-4에 반복 완료 receipt가 여러 개 생기자 `DeliverySealProductEntry`의 SingleOrDefault가 예외였다. 원래 해금 fact와 같은 가장 이른 완료 receipt를 선택하도록 한 줄 수정하고 domain/profile/contract/proof 검증은 모두 유지했다. 동일 하네스 v2에서92검사 통과했다.
- Unity reward-v1 컴파일 실패는 clone의 기존 Presentation06 partial 의존성 누락이었다. 현재 제품의 기존 파일/meta만 clone에 동기화한 뒤 v2를 실행했다. 제품의 지급 버그 수정으로 집계하지 않는다.
- UI-v1의9검사 실패는 제품이 제목 접두사를 별도로 표시하는데 helper가 전체 제목 문자열을 기대한 오류였다. 실제 선택 ID+표시 제목을 함께 검증하도록 helper만 교정했다.
- UI-v2의47검사 실패에서 의뢰서가 카드 위에 뜨는 영역과 ScrollView 논리 영역의 차이를 확인했다. Main 선택 시 목록 viewport의 오른쪽을 문서 앞까지 좁히고, 미선택은 원래 전체 폭을 복원하는2줄 CSS를 독립 수정했다. 원래 문서/카드 위치·크기는 바꾸지 않았다. 기존 닫기→가로밀기→선택 방식과 겹침 구도는 통합 검토 기준이다.
- UI-v3는405검사와 실제 최초 정산 paper까지 진행했으나, 문서 복귀 콜백이 스토리를 여는 정상 흐름에서 helper가 즉시 허브 가방을 누르려 해 실패했다. 실제 스토리 닫기 후 가방으로 가는 어댑터를 교정 중이다. 이 실행을 최종 성공으로 쓰지 않는다.
- 직접 PNG에서 긴 도장 문구·서로 다른 부품 아이콘을 확인하고, 신규 Main paper의 문구를 ‘최초 보상/재완료 보상’, 아이콘을 승인 가방의 `item-maintenance-part`로 맞췄다. legacy 안내가 반복 품목을 아래로 밀지 않도록 해당 패널 여백/주석 글자만 줄였다. 재촬영 전 시각 합격으로 쓰지 않는다.
- UI clone의06 문서가 과거 close 클래스/보유재료 버튼을 갖고 있어 현재 제품의 승인06 Main/Unselected 문서+meta를 추가 동기화했다. 해당 기존 제품 문서를 root가 새로 제작/수정했다고 보고하지 않는다. 이전 clone 문서는 `clone-old-documents/`에 보존했다.

## 공유 강화 작업과 증거 분리

통합이 별도 강화 대화 `01a1d0a8-d9c4-7e60-be20-69a3d2fde6a0`의 동시 작성을 확인했다. 해당 Equipment/UIState와 5개 공유 파일을 덮어쓰지 않았고 전용 clone은 검증 소스로 고정했다. 5개 diff와 당시 실패 비교표는 `shared-enhancement-conflict.json`, `shared-diff-*.diff`, `source-protection-during-shared-enhancement.json`에 남겼다. 현재 공유본과 동결 clone의 차이를 숨겨 동일 소스 성공으로 쓰지 않는다. 통합은 강화 컴파일/이관18건을 별도로 확인했다고 전달했으며 최종 소유 반환 후 합본 검증을 진행한다.

고정 clone 보호는 `verified-clone-protection.json`을 참조한다. 최초179검사0실패 이후 C fix 등 소유 파일 추가와 동시에 공유 강화 변경5개가 비교에 잡혔다. 이 차이를 제품 버그 또는 보존 성공으로 바꿔 기록하지 않는다.

</details>
