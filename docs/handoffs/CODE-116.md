# CODE-116 정비 부품·보강 원단 공통 조회와 소비

## 결과

- 2026-11-21 KST, 성장구현 담당 Codex. `D:/StealTheMove`, `develop`, 기준 HEAD `587bd3e` 위 공유 미커밋 작업 보존.
- 요청 상태: **통합 대기**. 공통 재료 API·기존 저장 호환·원자적 정비 차감 검증 완료. CODE-115 소유 화면 연결·모바일 터치 인수는 별도다.
- 사용자 결정: 활동명이 붙은 정비 부품을 한 종류로 통합하고 중복 원단 행 제거. 배지는 성장에서 제외. 신규 성장 단계·소비처를 추가하지 않았다.
- AI 수행: 순잔액 projection, canonical 이름/클릭 ID/획득처 매핑, 승인 어댑터, terminal 저장 조회 경계 수정, 격리 검증과 보고서 작성. 모델명은 도구에서 확인하지 못했다.
- [HTML 보고서](../reports/CODE-116.html), [112개 Unity 검증 요약](../../evidence/CODE-116/verification-summary.json).

## 변경 파일

| 파일 | 변경 |
| --- | --- |
| `Huntbound/Assets/Scripts/Delivery/Growth/DeliveryMaterialWallet.cs` 및 새 `.meta` | canonical 재료 projection·직렬화 가능한 명시 정비 승인 |
| `Huntbound/Assets/Scripts/Delivery/Growth/DeliveryMaterialWalletProduct.cs` 및 새 `.meta` | 실제 첫 배달/재배달/B/C 제품 원장 provider 연결 |
| `Huntbound/Assets/Resources/Delivery/Growth/Materials.json` 및 새 `.meta` | 이름·아이콘·설명·구 표시 ID 별칭·실제 출정 offer ID |
| `Huntbound/Assets/Scripts/Delivery/RecoveryExpedition/Product/RecoveryActivitySettlement.cs` | 배정이 추가된 B terminal 호환 경계 |
| `Huntbound/Assets/Scripts/Delivery/Redelivery/RedeliveryActivitySettlement.cs` | 배정이 추가된 C terminal 호환 경계. 재배달 strict 유지 |
| `evidence/CODE-116/` | 재현 스크립트·저장 사본·로그·결과·해시·격리 프로젝트 |
| 이 인계, `docs/reports/CODE-116.html`, 담당 `mail-followup-growth.md` | 결과와 통합 호출 계약 |

공유 `DeliveryGrowthV3.cs`, `HuntViewChapterDispatch.cs`, GAME/TASKS, 타 작업 카드/인계, 공유 씬·설정은 수정하지 않았다. 통합이 별도로 수정한 세 활동 Presentation JSON도 이 담당 변경이 아니다.

## 상태·입출력·저장 계약

| 상태/행동 | 입력 → 출력 | 저장 |
| --- | --- | --- |
| 가방/정비 조회 | 검증된 V1 및 재배달/B/C V2 snapshot → canonical ID당 한 행·순잔액 | 읽기 전용, 파일 생성·이관·지급 재생 없음 |
| 이름/클릭 해석 | canonical ID 또는 구 `*_WALLET_*` 표시 ID → `Definition(id)` | `Materials.json`에서 이름·아이콘·설명·획득처 조회 |
| 정비 검토 | 장착된 첫 회수봉 +0, 활동/저장 확인 대기 없음, 새 GUID → `PrepareHandMaintenance` 승인 | 아직 차감 없음. 승인에는 같은 GUID·레시피·단계·V1 revision·전체 원장 fingerprint·공통 before/cost/after 저장 가능 |
| 정비 확정 | 동일 승인 → `MaintainHand` | 기존 V1 CAS 한 번으로 비용과 손 +1을 함께 저장. 별도 공통 지갑 파일 없음 |
| 다른 상태/잔액 변경 | 확정 직전 fingerprint/활동 상태 불일치 | 차감 없이 재검토 요구 |
| 처리 결과 불명 | 같은 직렬화 승인 재호출 | V1 동일 요청 영수증부터 조회. 이미 확정됐으면 원본 반환, 재차감 없음 |
| pending 승인 | 새 검토는 모든 pending 차단. 실행은 같은 Maintain 요청 ID만 허용 | PersistPending→ExecutePending의 자기 차단 방지. 다른 pending 차단 |
| 원장 오류 | 손상/타 프로필/중복 contributor/미등록 재료/읽기 실패 | 0으로 보정하거나 초기화하지 않고 오류 전달 |

잔액은 **V1 순잔액 + 각 활동 V2 순잔액**이다. earned 영수증 합계와 balances를 동시에 더하지 않는다. 원장 복제·import·추가 debit 원장을 만들지 않아 재실행 중복 이관이 없다. 원단은 canonical `REM_REINFORCEMENT_FABRIC` 한 행만 생성한다. 구 표시 별칭은 조회/클릭용이며 추가 수량이 아니다. 원장 지급·정산 확정 상태는 각 기존 원장이 계속 소유한다.

현행 정비 불변식은 코드에서 검사한다. 유일한 정비 대상은 첫 배달의 회수봉 인스턴스이며 첫 재료4·비용3·최대1단이다. 유효한 미정비 회수봉 원장은 자체 잔액4를 반드시 갖는다. 따라서 기존 V1에 3개 debit을 원자적으로 기록하면 공통 잔액도 정확히3 줄어든다. B/C 장비 후보는 이 손 정비의 대상이 아니다. **활동 재료만으로 다른 신규 정비를 소비하는 기능은 추가하지 않았다.** 향후 단계/비용/레시피 확장은 별도의 원자적 소비 계약이 필요하며 이 어댑터를 다중 원장 순차 차감으로 확장하면 안 된다.

## 화면 담당 연결 방법

```csharp
var wallet = DeliveryMaterialWalletProduct.Current;
var snapshot = wallet.Snapshot; // 화면 갱신마다 한 번 캡처
foreach (var row in snapshot.Rows) {
    var item = wallet.Definition(row.Id); // id, name, icon, detail, offerIds
    // 한 canonical 행만 표시. 클릭 시 item.id로 재료 상세를 연다.
}
long parts = snapshot.Balance(DeliveryMaterialWallet.MaintenancePart);
var material = wallet.Definition(receiptMaterial.itemId); // 정산/출정 보상/구 표시 별칭 공용
```

- 기존 4개 부품 행과 중복 원단 placeholder를 위 행으로 교체한다. 새 행에 기존 활동 `Balance`를 다시 더하지 않는다.
- 정비 보유/부족/차감 후 표시는 같은 snapshot의 common balance를 사용하고, 확정 뒤 재조회한다.
- 현재 `DeliveryGrowthUIState`의 기존 영속 pending 및 `Ledger.MaintainHand` 실행을 유지해도 common balance가 정확히3 줄어든다. 신규 어댑터를 선택하면 `DeliveryMaterialMaintenanceApproval` 전체를 `JsonUtility`로 저장하고 같은 객체를 복원해 재시도한다. 새 GUID로 바꾸지 않는다.
- 원본 V1 영수증의 `materialBefore=4, materialAfter=1`은 **출처 원장** 값이다. 공통 16→13 미리보기에는 승인 `MaterialBefore/After`를 쓰고 실제 결과는 `wallet.Snapshot`으로 읽는다.
- `Definition("REM_B_WALLET_PART")`, 재배달/C 부품 별칭은 모두 `REM_MAINTENANCE_PART`/정비 부품으로 연결된다. B 원단 별칭도 canonical 원단으로 연결된다. 원본 영수증 JSON은 고치지 않는다.
- `offerIds`는 실제 `REDELIVERY_T1`, `B_T1`, `C_T1`이다. 자격/잠금/상세/시작은 기존 dispatch offer를 조회해 연결한다. 재료 해금이나 강화 여부를 출정 필수 조건으로 추가하지 않는다.

## 버그 수정: 콘텐츠 갱신 후 과거 B/C 지급 저장 조회 실패

- 재현: CODE-110 실제 지급 사본으로 현재 제품 B/C 컨텍스트를 생성하면 `Execution/contract/activity/tier mismatch`로 로드가 거절됐다. B 확인 후 C에서도 동일 증상을 확인했다.
- 원인: `Stamp`가 이미 끝난 출정에도 **현재 콘텐츠 executionHash**를 요구한다. B 해시에는 전투·맵 리소스 문자열도 포함돼 이후 콘텐츠 편집으로 달라졌다.
- 수정: 통합이 카드에 추가 배정한 두 정산 파일에서 B/C의 Completed/Failed/Abandoned **조회**에 한해 현재 콘텐츠 해시 비교를 완화한다. frozen execution/runtime hash 64hex, 프로필·도메인·계약·실행 ID·게이트·원래 영수증은 계속 검증한다. 새 등록·실행 토큰·Exploring·Eligible는 strict이며, 재배달은 terminal도 strict다.
- 검증: 실제 구 지급 B6/원단4/장비2, C3/잔재2/장신구1 로드 성공. 구 B 완료/실패/포기 복원은 쓰기0. 잘못된 hash/runtime/계약/실행ID/게이트/프로필 거절. 구 Exploring/Eligible의 해시 불일치 거절. 과거 영수증을 신규 지급으로 바꾸지 않는다.
- 근거: `legacy-load-failed.log`, `legacy-C-load-failed.log`, `legacy-source-summary.json`, `boundary-checks.json`.

## 실제 검증

Unity 6000.4.7f1, 전용 `evidence/CODE-116/Huntbound`, 명시적 전용 저장. 최초 제품 소스 1,538개를 복사했고 최종 담당 코드/데이터5개와 검증 복사본의 SHA256 일치를 확인했다. 공유 에디터와 실제 사용자 저장은 사용하지 않았다.

| 실행 | 결과 | 근거 |
| --- | --- | --- |
| 초기 저장/소비 검증 | **38 통과**, 실제 common13=기존 debit 반영1+3+6+3, fabric4 한 행. 새 검토16→13·단계+1, precommit 실패 보존, postcommit 응답 유실·같은 요청 재시도/연타 무중복 | `seed-final-v2.log`, `seed-checks.json` |
| 별도 Unity 프로세스 | **24 통과**, 직렬화 승인 복원·공통13·손+1·동일 fingerprint·추가 차감0 | `restart-final-v2.log`, `restart-checks.json` |
| terminal 조회 경계 | **18 통과**, 위 구 저장·손상·미정산 strict·재배달 strict | `boundary-checks.json` |
| Native Play | **32 통과**, 빈 씬 실제8프레임 진행. 신규/완료 first/repeat/B/C profile 일치, 신규 조회 파일 생성0, 실제 B 신규 등록→4전투의 실제 피해·생존→명시 정산, old6/4 위 new3/2로 common16/6, 재정산 추가 지급0, same/different pending·기존 UI PersistPending→ExecutePending | `play-final-v3.log`, `play-checks.json`, `play/new-paid-b.json` |
| 신규 정산 후 기존 기록 구조 비교 | 4개 비교 통과: 과거 run4·receipt4·equipment2의 모든 필드 동일, Completed 한 건만 추가 | `Check-Preserved.ps1`, `historical-preservation.json` |

Play는 실제 세션/전투 모델에 합성 명령과 `.01` 시간 입력을 넣은 API 검증이다. 모바일 물리 터치, 가방 렌더링·목록 개수의 실제 캡처, 신규 APK/빌드 성공을 주장하지 않는다. 해당 화면은 CODE-115/통합 소유다. Unity 로그에는 기존 obsolete 경고·라이선스 토큰 갱신 경고가 있어 Console 0을 주장하지 않는다.

초기 검증 보조 코드의 델리게이트/B Confirm 이름 오류와 이미 시작된 전투·만체력 보급 처리 가정 오류는 보조 코드에서 수정한 뒤 재실행했다. 실패 로그도 보존했다. 제품 코드를 테스트 통과용으로 우회 패치하지 않았다. Unity CLI 업데이트 확인은 CDN DNS 오류, 신형 `commands` 검색은 설치 CLI 미지원, Pipeline 검색은 도달 서버 없음이었다. CLI/native 모두 같은 전용 복사본만 대상으로 했으며 이후 직접 숨김 batch 실행으로 검증했다. 읽은 Unity skill 참조: `unity-cli.md`, `references/integration-advanced.md`, `references/common-workflows.md`.

재현: `Prepare.ps1`로 신규 복사본 준비 → `Run.ps1 -Method Code116Checks.Seed` → 다른 프로세스로 `Code116Checks.Restart` → `Code116Play.Run`. 준비 스크립트는 기존 결과 저장을 지우지 않는다. 같은 작업 결과에서 Seed/Play를 재실행하려면 먼저 `saved`/`play`를 CODE-116 내부의 별도 백업 폴더로 옮겨 보존해야 한다. Restart는 기존 `saved`를 그대로 읽는다.

## 통합 담당 확인과 다음 우선순위

1. CODE-115에서 위 공통 Rows/Definition/Balance를 가방·정비·정산/보상 클릭에 연결한다. 타 화면 파일은 이 담당이 수정하지 않았다.
2. 실제 가로 터치로 부품 한 행·원단 한 행, 같은 상세 복귀, 잠긴 실제 획득처, common balance 정비 전후 일치를 확인한다.
3. 대상 플랫폼 검수·전체 인수 완료 여부와 GAME/TASKS 갱신은 통합 담당이 판정한다. APK는 요청/실행하지 않았다.
4. 배지·새 레시피·추가 콤보·가로채기 창 변경 없이 현재 통합 연결을 우선한다.

원래 요청한 5분 후속 개선은 기존 같은 목적 예약이 남아 있지 않음을 확인하고 heartbeat `5`를 생성했다. 도구 응답 ACTIVE와 실제 `automation.toml`의 `FREQ=MINUTELY;INTERVAL=5`, 현재 채팅 ID 저장을 대조했다. 유한 작업 완료 감시용이 아니라 담당 성장 범위의 주기적 개선 요청이며 OS 예약/상주 루프는 만들지 않았다.

### 추가 생성 예약 종료 · 2026-11-21

후속 통합 지시에 따라 이번 INT-069의 현재 수정·캡처 범위를 넘어 새로 만든 heartbeat `5`만 종료한다. 위 생성 기록은 과거 상태다. 종료 전 예약 사본과 타 예약 해시를 `evidence/CODE-116/automation-shutdown/`에 저장했고, 이 담당 HTML 보고서에 종료 이유·기존 적용/검증 범위·캡처 한계를 먼저 기록했다. CODE-116은 화면 파일을 수정하지 않았고 자체 변경 후 캡처는 없다. 통합 제공 `evidence/INT-069/before/1280/03-materials.png`는 직접 열어 부품4·원단2 아이콘을 확인했으며 HTML에 **작업 전 참고**로 첨부했다. 별도 예약 실행 회차가 만든 변경을 확인한 것은 아니고 기존112검증은 현재 대화에서 직접 실행했다. 삭제 결과는 같은 종료 JSON/HTML에 기록한다. 기존 제품 산출물과 검증 증거는 유지한다.

삭제 도구는 `automationId=5`, `deleteStatus=deleted`를 반환했다. 이후 해당 `automation.toml` 부재와 대상 외6개 예약 설정의 전후 SHA256 일치를 확인했다. 자동화 종료 완료이며 제품 재검증이나 새 작업은 시작하지 않았다.
