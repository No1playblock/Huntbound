# INT-098-GROWTH · 본편 보상 원장 계약 읽기 검토

## 결과와 범위

- 2026-11-24 KST, 성장구현 Codex, `D:/StealTheMove`, `develop`, HEAD `587bd3e` 위 공유 변경 보존.
- 상태: **읽기 검토 완료·통합 대기**. 제품 구현 성공 판정이 아니라 코딩 담당에게 전달하는 계약·위험·인수 조건이다.
- 수정 소유: 이 인계와 `evidence/INT-098/GROWTH/`만. 제품/공용 문서/다른 작업/에디터/실제 저장은 수정하지 않았다. 자동화 생성·Unity 실행·APK 작업 없음.
- 사용자 요청은 본편 최초/재완료 보상 연결. 통합이 전달한 확정 수량을 아래에 사용한다. AI 수행은 소스·저장·실제 정비 호출 경로 읽기 대조와 인수 조건 제안이며 모델명 미확인이다.
- 근거: [입력 해시·실제 기존 계약](../../evidence/INT-098/GROWTH/review-inputs.json), [행 번호별 소스 발췌](../../evidence/INT-098/GROWTH/source-excerpts.md). 실행 결과 대신 정적 근거로 구분한다.

## 확정 보상과 기존 프로필 해석

| 본편 | 신규 최초 완료 지급 총량 | 다른 새 출정 재완료 | 기존 완료 프로필 |
| --- | --- | --- | --- |
| 1-1 | 기존 회수봉1 + 정비 부품4 | 정비 부품1, 장비0 | 첫 지급/장착/정비 이력 보존. 다음 새 완료는 반복1 |
| 1-2 | 현행 기록 전용 | 기존 별도 재배달 경로 유지 | 원래 품목·맵·게이트·기록 유지 |
| 1-3 | 정비 부품2 | 정비 부품1 | 최초2 소급 없음, 다음 새 완료는 반복1 |
| 1-4 | 정비 부품2 | 정비 부품1 | 최초2 소급 없음, 다음 새 완료는 반복1 |
| 1-5 | 정비 부품3 | 정비 부품2 | 최초3 소급 없음, 다음 새 완료는 반복2 |
| 1-6 | 정비 부품4 | 정비 부품3 | 최초4 소급 없음, 다음 새 완료는 반복3 |

수량은 최초 총량이며 최초+반복을 더해 지급하지 않는다. 카드 초기 임시 수급안5/6/7/9 등은 후속 확정2/2/3/4로 교체됐다. 1-1 최초4는 기존 V1 지급과 동일한 한 건이며 공통 원장에 다시4를 얹지 않는다. B/C 보상·강화 조건·새 소비처는 변경 범위가 아니다.

## 현재 소스에서 확인한 경계

| 실제 경로 | 현재 상태와 코딩 전달 사항 |
| --- | --- |
| `ChapterCompletionWriter.Read/Register/CanEnter/Confirm` | 동일 stage의 기존 receipt를 보고 재등록/완료를 거절한다. 새 run마다 반복 완료를 허용하려면 replay validation과 진입·확정 조건을 함께 바꿔야 한다. 동일 run 중복은 계속 한 건이어야 한다. |
| `ChapterStageProduct.Start` / `HuntViewChapterDispatch` offer 생성 | `status.completed` / `!stage.completed`로 완료 본편 시작을 막는다. Writer만 바꾸면 화면과 제품 진입은 여전히 막힌다. 다음 미완료 추천과 완료 본편 반복 가능 여부는 구분해야 한다. 1-2는 예외 유지. |
| `ChapterCompletionWriter.Append` | 같은 로그를 replay 검증한 뒤 단일 CompareExchange·readback을 한다. 이 원자적 경계에 완료 영수증과 보상 권리를 함께 넣는 방식이 적합하다. |
| `DeliveryGrowthLedger.Settle` | 1-1 첫 완료만 장비1·부품4, 이후 완료는 기존 materialDelta0. 첫 지급 포인터와 지급 계약 해시가 정비 및 `FirstDeliveryReader`의 근거다. 새 1-1 반복1에는 별도 명시 연결이 필요하다. |
| V1 `Validate` / `DeliveryGrowthSettings.PayoutContractJson` | 재료 잔액을 첫 지급4−정비3으로 검증하고, 정비 receipt의 before4/after1을 검증한다. `materialBalance`에 신규 본편 부품을 직접 더하거나 기존 계약 필드/순서를 바꾸면 과거 저장이 거절될 수 있다. |
| `DeliveryMaterialWalletProduct.Current` | 현재 contributor는 재배달/B/C 세 개와 V1 순잔액뿐이다. 새 본편 지급 원장의 순잔액/확정 권리를 한 번만 추가해야 한다. 같은 지급을 derived credit와 다른 material balance 양쪽에서 합산하면 안 된다. |
| `ChapterCompletionSource` → `StageAccessModel` → `ChapterActivityGateSource` | 현재 모든 receipt를 완료 fact로 투영하고 gate의 stage proof를 참조한다. 반복 완료는 보상 이력이며 새로운 선행 스테이지로 세지 않는다. 기존 최초 완료·frozen gate 참조를 삭제/교체하지 않는다. |

## 권장 저장·영수증 계약

1. **식별:** `(profileId, Product domain, stage/activityId, runId)`가 지급의 불변 식별이다. UI 클릭/재시도마다 지급용 GUID를 새로 만들지 않는다. 같은 run을 다른 stage/계약/프로필로 재사용하면 거절한다.
2. **최초 분류:** 해당 stage의 기존 완료 기록이 있으면 반복이다. 보상 원장에 새 최초 flag가 없다는 이유로 기존 완료를 최초로 취급하지 않는다. 신규 최초 건은 한 번만 first이며 모든 후속 새 완료는 repeat다.
3. **동결 데이터:** 보상 계약 ID/버전/hash 또는 계약 사본, canonical materialId, first/repeat, 실제 delta, 대상 run과 완료 영수증 참조를 durable 기록에 남긴다. 최초/반복 여부와 수량은 등록/승인에 동결하고 stale 동시 확정은 CAS로 거절 후 재조회한다. 단순 UI의 현재 표를 보고 과거 영수증 수량을 재계산하지 않는다.
4. **원자성:** 완료 receipt와 그 부품 권리/잔액은 **같은 CAS payload**에서 확정해야 한다. 예: 기존 로그 이벤트에 보상 데이터를 함께 저장하고 읽을 때 해당 확정 이벤트로 잔액을 검증/재구성하거나, 한 번의 atomic bundle에 둘을 포함한다. `완료 파일 저장 → 별도 지갑 파일 지급`의 순차 쓰기를 성공으로 처리하지 않는다. 복수 파일이 불가피하면 영속 복구·중복 방지·외부 조회 차단을 갖춘 명시 transaction 계약을 추가 검토해야 한다.
5. **1-1 특수 경계:** 최초는 기존 V1 장비/부품 지급 자체가 권위다. 반복1을 V1과 별도 본편 파일에 나누어 순차 저장하면 crash window가 생긴다. 기존 V1의 완료 CAS에 새 반복 지급 필드를 함께 보존하거나, 동일한 원자적 소유권을 갖는 명시 구조를 코딩이 선택해야 한다. 기존 `materialBalance`/정비 receipt의 불변식은 그대로 보존한다.
6. **구형 저장:** 새 보상 필드 없는 과거 완료는 `legacy 완료·소급0`으로 읽는다. 로드/목록 열기/상세 클릭에서 마이그레이션 지급을 하지 않는다. 기존 `ChapterContract`에 보상 필드를 추가하면 `Hash(contract)`가 바뀌므로 옛 계약 모양/hash를 유지하거나 명시 버전 호환 검증이 필요하다. 새 필드가 없는 것과 새 형식이 손상된 것은 구분하고 손상을0으로 보정하지 않는다.
7. **오류:** precommit 실패는 receipt/부품 모두 미변경이다. postcommit 응답 유실은 같은 run 재조회에서 둘 다 원래 값으로 복구하고 지급을 재실행하지 않는다. 다른 writer의 revision 충돌은 같은 run의 존재부터 확인한다. live pending을 자동 orphan 포기로 덮지 않는다.
8. **재시작:** durable 완료가 있으면 원래 receipt·부품을 읽는다. Running만 저장된 상태를 승리로 추정해서 지급하지 않는다. crash 전 승리/정산 자격까지 복구해야 한다면 그 자격과 원 요청을 별도로 영속 검증하는 계약이 필요하다. 기존 미완료 run의 새 보상 계약 적용 여부는 코딩/통합이 명시해야 하며 오래된 run을 최신 수량으로 자동 승격하지 않는다.

위는 권장 계약이며 제품의 확정 구현/API가 이미 만들어졌다는 뜻이 아니다. 동결·원자성·기존 지급 보존을 만족하는 구체적 직렬화 구조는 코딩 담당 소유다.

## 실제 부품 사용 API 대조

- 공통 가방: `HuntViewMaterialWallet.WithApprovedMaterialWallet` → `DeliveryMaterialWalletProduct.Current.Snapshot` → `Rows/Balance(REM_MAINTENANCE_PART)`. 재배달/B/C의 **net balance**를 더하며 earned receipt를 다시 더하지 않는다.
- **현재 정비 화면의 실제 조회**: `DeliveryGrowthV3.ReadMaintenanceBalance` → `DeliveryGrowthUIState.ReadMaintenanceBalance()` → `ledger.Snapshot.materialBalance`. 현재는 첫 지급 V1 지갑이다. 본편 contributor 추가만으로 정비 표시가 자동 공통 잔액으로 바뀌지 않는다.
- 실제 확정: `DeliveryGrowthUIState.Maintain`에서 명시 승인 → `ContextChanged`로 pending 보존 → `ExecutePending` → `DeliveryGrowthLedger.MaintainHand` → CAS 한 번에 V1 cost3 차감과 손+1 저장. IOException은 같은 pending을 유지한다. 이미 확정된 요청 ID는 원 영수증을 반환한다.
- 별도 공통 승인 어댑터 `DeliveryMaterialWallet.PrepareHandMaintenance/MaintainHand`도 존재하지만 현재 정비 UI의 실행 진입점은 위 V1 API다. 이 차이를 숨기거나 연결됐다고 보고하지 않는다.
- 현행 유효한 미정비 회수봉은 첫 지급4를 자체 V1에 보유하고 한 번만3을 쓴다. 새 본편 부품을 포함한 가방 잔액이 늘어도 추가 단계/후보 강화는 열리지 않는다. 공통 총량으로 정비 before/after를 보여 주려면 조회 경로를 명시 연결하고 실제 -3과 대조해야 한다. 기존 V1 source-local 영수증4→1을 공통 before/after로 표시하지 않는다.
- 같은 승인에서 공통 지갑을 한 번 차감하고 V1도 다시 차감하는 방식은 금지한다. 현재 원자적 V1 debit 한 번이면 전체 공통 합계도3 감소한다. 신규 소비 기능은 추가하지 않는다.

## 코딩·통합 인수 조건 — 아래는 미실행 기대 결과

| ID | 입력/재현 | 필수 결과 |
| --- | --- | --- |
| G01 | 신규 1-1 실제 최초 완료 | 회수봉1·부품4 한 번, first 포인터 유지, 다음 완료ID/해금 정상 |
| G02 | 신규 1-1 다른 run 두 번 완료 | 각각 부품1, 장비0. 최초4에 반복1을 같은 최초 건에서 더하지 않음 |
| G03 | 신규 1-3/4/5/6 각각 최초 완료 | 부품2/2/3/4 총량만. 해당 완료 receipt와 같은 commit |
| G04 | G03 같은 run 연타·재요청·receipt 재조회·뒤로 가기 | 추가 지급0, 동일 receipt/계약/수량 반환 |
| G05 | 각 stage 서로 다른 새 run 두 번 완료 | 각 run마다 반복1/1/2/3. stage당 repeat를 딱 한 번으로 잘못 제한하지 않음 |
| G06 | 기존 1-3~1-6 완료 저장을 새 버전 로드/재로드 | 최초 소급0·잔액 변화0, 같은 기존 완료/게이트/장비/정비 기록 유지 |
| G07 | G06에서 새 실제 run 완료 | 최초 지급이 아니라 반복1/1/2/3, 과거 최초 수급을 복원하지 않음 |
| G08 | 패배·명시 포기·등록만 있음·방 재진입 | 이번 지급0. 같은 출정의 적/보상 재생성 없음 |
| G09 | 확정 CompareExchange 직전 예외 | 완료 receipt/지급 둘 다 없음, 기존 가방/정비 상태 동일 |
| G10 | commit 뒤 응답 유실 → 같은 run 재확인 | 원래 완료·수량 한 번, 두 번째 credit 없음 |
| G11 | G10 별도 프로세스 재시작 → 같은 receipt 재조회 | ID·first/repeat·계약·delta·잔액 그대로. 원래 진행을 새 run 승리로 대체하지 않음 |
| G12 | stale revision·다른 writer·동일 run 다른 stage/프로필/계약 | 충돌/외부 오염 거절, 이중 first/중복 장비/다른 프로필 합산 없음 |
| G13 | 읽기 실패·checksum 손상·새 필드 일부 유실 | 새 저장으로 초기화/잔액0 보정/최초 재지급 없음 |
| G14 | 보상 표 수정 이후 과거 receipt 조회 | 옛 동결 수량 유지. 현재 테이블로 영수증을 재작성하지 않음 |
| G15 | 1-2 최초 완료와 기존 별도 재배달 | 기록 전용 최초 보존. 별도 재배달의 맵·게이트·부품3/합금2 계약을 임의로 본편 반복으로 대체하지 않음 |
| G16 | B/C 구 완료·실패·포기·중단/Eligible와 새 정산 | 보상·장비·frozen gate 참조·재확인 경계 유지. 본편 반복이 새 B/C 선행조건이 되지 않음 |
| G17 | 본편 지급 전후 가방 조회 | canonical 정비 부품 한 행, 확정 delta만 정확히 증가. 첫 지급4/다른 source 잔액 중복 합산 없음 |
| G18 | 미정비 회수봉 장착 → 정비 cost3 → 같은 승인 재시도 | V1 단계+1·V1 -3·공통 -3 한 번. 손 최대1/장비 출처 유지 |
| G19 | 이미 손+1인 기존 프로필에서 본편 부품 획득 | 재료는 보존되지만 새 정비 단계/소비 가능 버튼을 만들지 않음 |
| G20 | 완료 본편 목록 → 출정 상세 → 새 출정 → 명시 정산 | 같은 맵/적/도어/카메라 정의 경로, 새 run ID. 최초/재완료·기수령·이번 획득을 실제1920×1080에서 구분 |

G03의 네 최초를 모두 새로 완료하면 해당 신규 본편 지급 합계는11이다. 기존 완료 프로필이 네 stage를 한 번씩 재완료하면7이다. 1-1 최초4/반복1, V1 정비 debit3, B/C/재배달 순잔액은 이 기대 합계와 분리해서 더한다. 이 계산은 확정 표의 산술 대조이며 실제 플레이 검증은 아니다.

## 전달·남은 검증

코딩에 필요한 호출 경계와 위험을 통합 대화에 전달했다. 담당은 이 문서와17개 입력의 해시/발췌를 작성했으며 제품은 변경하지 않았다. 런타임/저장 실패 주입/다른 프로세스/모바일/대표 캡처는 코딩·통합에서 위 조건을 실제 실행해야 한다. 기존 CODE-116의112단언을 이번 INT-098의 성공으로 재사용하지 않는다.

다음 우선순위는 **코딩의 실제 원자적 저장 구조와 common contributor·정비 표시 연결을 대조하고 G09~G11/G18을 같은 저장 사본으로 검증**하는 것이다. 새로운 성장 기능이나 자동화는 추가하지 않는다. 문서 인수 이후 코드가 바뀌면 입력 해시가 달라지므로 최신 변경을 다시 읽어야 한다.
