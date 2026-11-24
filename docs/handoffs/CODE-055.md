# CODE-055 최근 지급 배지의 비교 바로가기

## 결과

- 코딩대화 Codex, 2026-11-19 KST. 요청 상태 **통합 대기**.
- 기준: `D:/StealTheMove`, `develop`, `587bd3eccf48a95ee826664cc9880160c06860ba`와 기존 미커밋 결합판. [CODE-055 카드](../tasks/CODE-055.md), [DES-055](DES-055.md), GAME/TASKS, 코딩·RPG UI/장착/저장 지침과 AI_VERIFICATION_GUIDE를 확인했다. 기존 UI Toolkit과 배지 비교 화면을 재사용했다.
- 타이틀의 최근 완료 영수증이 **정식 격자 출정의 실제 등록 배지 지급**이면 ‘받은 배지 비교’를 표시한다. 누르면 최신 보유량을 다시 읽어 받은 itemId를 기존 패널의 후보로 선택한다. 비교 열기·닫기는 저장하지 않고 명시적인 장착만 기존 승인 경로로 처리한다.
- 자동화5-2는 일시중지 유지. 일회성 배정만 수행했다. UX-020 소유의 DeliveryView/FirstRoom.uss, 지급·장착 모델/효과값·공유 씬·GAME/TASKS·타 인계는 수정하지 않았다. APK는 수행하지 않았다.

## 변경 파일

| 파일 | 변경과 이유 |
|---|---|
| `Huntbound/Assets/Scripts/Delivery/DeliveryProgressIntegration.cs` | 읽기 전용 `LastCompletedReceipt(snapshot)` 및 지급 배지 판별을 추가하고 `LastResult()`와 같은 조회/영수증을 공유한다. 기존 인자 없는 LastResult 호출도 유지한다. |
| `Huntbound/Assets/Scripts/HuntView.cs` | 최근 영수증에 비교 버튼 연결. 갱신·오류 때 이전 버튼을 제거한다. 기존 Refresh는 중단 출정 복구를 유지하고, 비교 오류의 재표시에는 복구를 실행하지 않는 읽기 전용 경로를 쓴다. |
| `Huntbound/Assets/Scripts/HuntViewDeliveryEquipment.cs` | 지급 품목 진입 시 최신 Snapshot/같은 프로필·run·item/미확정 여부/현재 보유를 재검사한다. 이전 선택을 해당 품목으로 교체하고 닫기 포커스를 진입 버튼으로 돌린다. 일반 장착 버튼의 기존 선택 정책·승인 제약은 유지한다. |
| `Huntbound/Assets/Resources/Delivery/DeliveryBadgeEquipmentUI.json` | `receivedCompare`, `receivedUnavailable` 표현 키만 추가. 수치·품목별 효과 문구를 복제하지 않는다. |
| `Huntbound/Assets/Resources/Delivery/DeliveryBadgeEquipmentUI.uss` | 기존 장비 전용 USS에 타이틀 비교 버튼의 최소 높이/여백/글자 크기만 추가. |
| `evidence/CODE-055/` | 변경 전 사본, 위5파일의 개별 diff·해시, 격리 프로젝트, 테스트/로그/캡처·전용 저장 기록. |

제품 수정은 위5파일이다. 새 영속 필드·저장 버전·보상 계약·장비 효과값·아이콘·씬은 추가하지 않았다. 큰 Git diff에 포함된 기존 변경은 `before/` 대비 개별 diff로 이번 변경과 구분한다.

## 구현 계약

- 최근 조회는 기존 LastResult와 동일하게 run 목록 뒤부터 **첫 Completed 영수증 하나**를 고른다. 그 영수증이 본선/Verification/지급 없음이면 오래된 배지를 찾아 더 거슬러 올라가지 않는다.
- 비교 표시에는 Completed + Product + productEligible + 격자 activity + 수량>0 + 등록 품목을 모두 요구한다. 미확정 Eligible 출정이나 읽기 실패가 있으면 버튼을 남기지 않는다.
- 클릭은 현재 프로필 Snapshot을 다시 읽고 같은 최근 영수증·보유량>0을 확인한다. 영수증 당시 ownedAfter를 현재 수량으로 복원하지 않는다. 대상이 바뀌거나 읽지 못하면 패널을 열지 않고 기존 타이틀의 안내/재시도 경로를 사용한다. 이 경로에서 지급·추첨·완료 확인·중단 출정 복구를 호출하지 않는다.
- 기존 패널/닫기/장착 승인·미확인 결과·재승인 제약을 사용한다. 비교만 닫으면 받은 배지 비교 버튼으로 포커스를 돌리고, 그 버튼이 이미 제거됐다면 일반 배지 장착 버튼으로 돌린다. 패널 뒤 출정 입력은 차단된다.
- 효과 표시는 기존 DeliveryBadgeEffects 원본을 사용한다. 장착한 품목은 다음 Product 출정에서만 기존 효과로 적용한다. 보유 개수에 따라 중첩하거나 획득 시 자동 장착하지 않는다.

## 실제 검증

Unity6000.4.7f1/D3D11, **`evidence/CODE-055/Huntbound` 복제 프로젝트만** 실행했다. 경로/출력 가드와 `DeliveryPlayTestProfile.Prepare/Release`를 적용하고 별도 GUID의 실제 파일 저장을 사용했다. 실제 사용자 저장에 연결하지 않았다.

| 검사 | 결과 | 근거 |
|---|---|---|
| 비교·오류·승인 충돌·포커스/새 출정 | **152 PASS**, 종료0. Model 지급 fixture와 계수/오류 주입 파일 저장 사용 | `receipt-settled-final.log`, `receipt-settled-final/`, `Code055ReceiptPlay.cs` |
| 실제 격자 지급→타이틀 비교→명시 장착→새 출정 | **79 PASS**, 종료0. 두 배지는 각각 실제 전투 제압·정산 UI에서 지급 | `actual-award-final.log`, `actual-award-final/`, `Code055AwardPlay.cs` |
| 변경 파일/결합 확인 | 담당5파일 root/clone5/5, UX-020 읽기 전용2파일 포함7/7 동일 | `verified-files.json`, `combined-verified-files.json`, `ux020-readonly-snapshot.json` |
| 보존 대조 | 시작 때 기록한130파일 중124개 동일. 차이는 이번 담당5개와 병행 UX-020의 FirstRoom.uss 하나 | `baseline-comparison.json`, `current-changes.json` |

최종 합계 **231 PASS = 152+79**. 중간109/141/151 및 실제 지급 초기64개 실행은 합계에서 제외한다. 카운트는 assertion 수이며 사람의 터치 횟수가 아니다.

### 실제 지급 경로와 fixture 구분

`Code055AwardPlay`는 새 전용 프로필의 **선행 본선 해금만 명시적인 모델 fixture**로 만든다. 이번 실행에서 본선 해금을 실제 완주했다고 주장하지 않는다. 이후 실제 `warehouseStart` Product UI 콜백으로 두 번 출정해 기존 하단 격자 경로의 세 전투와 감독기를 실제 모델 명령으로 제압하고 `warehouseComplete` UI 콜백으로 지급했다. 적 HP·위치·공격 스케줄을 주입하지 않았다. 격리 RNG만 제어해 두 등록 품목을 각각 확인했다.

- 첫 실제 지급은 봉인 배지1개다. 이전 화면의 완주 선택을 남겨 둔 상태에서도 받은 봉인이 선택됐다. 비교/닫기 전후 Snapshot이 같고 포커스가 복구됐다.
- 봉인을 명시적으로 장착한 다음 새 격자에서 기존 재발송 HP 보너스를 확인하고 실제 두 번째 지급으로 완주 배지1개를 받았다. 획득으로 봉인 장착이 바뀌지 않았고, 새 비교는 현재 봉인↔받은 완주를 표시했다.
- 완주를 명시 교체한 뒤 새 Product 본선에서 HP105와 재발송 보너스0을 기존 데이터와 대조했다. 봉인 새 출정도 기존 데이터 효과, 가드 피해와 흡수 lead 유지 여부를 검사했다.
- 마지막 실제 저장은 두 품목 보유 각1개, 장착 변경 영수증2개, 최종 장착 완주다. 두 실제 지급 영수증과 `actual-final-snapshot.json`을 보존했다. 끝의 효과 확인용 본선은 진입 후 귀환/포기로 종료했으며, 본선 완주로 표시하지 않았다.

`Code055ReceiptPlay`의 지급/장착 초기 상태·추가 수량·완료 미확정·외부 writer는 **trusted model fixture**다. 실제 격자 승리로 표현하지 않는다. 실제 파일 프록시의 CompareExchange 횟수와 저장 payload를 대조해 비교/닫기·관찰 구간의 쓰기0을 확인했다.

검사에는 두 배지의 양 방향 후보 선택, 이전 선택 교체, 중복 획득 현재 수량/이미 장착·중첩 없음, 최근 본선/Verification 완료, pending·빈 기록, 오래된 콜백·다른 프로필/미보유 거절, 읽기 실패·오래된 버튼 제거, 저장 실패 시 닫기 차단/같은 요청 재시도를 포함한다. 미보유 방어의 동적 표본은 다른 신규 프로필/미보유로 전환한 콜백이며 같은 프로필에서 정상 지급을 임의 삭제한 상태는 만들지 않았다.

별도 같은 파일의 외부 writer가 장착 revision을 바꾼 뒤 오래된 UI 승인은 쓰기 전에 거절됐다. 재시도는 최신 상태/충돌 안내를 표시하고 승인 상태를 해제했다. 자동 장착 없이 닫기·재진입 후 **새 명시 승인만1회 저장**되고 다음 출정에 효과가 반영됐다. 기존 CAS 계약은 변경하지 않았다.

## 화면과 캡처 검증

1280×720/1600×720에서 타이틀 지급 문구·비교 버튼, 현재/선택 효과, 읽기 오류·재시도 배치를 검사했다. 비교 패널 뒤 출정 입력 차단, 닫기 후 포커스 복귀도 확인했다. UI/카메라 갱신 뒤10 Editor프레임을 기다리는 최종 캡처를 사용한다. 시간은 정지하고 합성 UI 콜백/명령으로 진행하므로 실제 터치·실시간 반응 속도 검사와 구분한다.

직접 연 최종 자료는 `actual-award-final/seal-title-16x9.png`, `finish-title-20x9.png`, `seal-to-finish-16x9.png`, `receipt-settled-final/cas-conflict-latest-default-effects.png`, `finish-new-product-session.png`다. 중간 읽기 오류20/두 비교 이미지도 열었다. 하위 검토자는 실제 지급 타이틀16/20·봉인 비교16/20을 직접 열고, 버튼/수량/효과/긴 안내와 조작 버튼이 구분됨을 확인했다. 20:9 타이틀의 아래 여백이 작지만 화면 안이며 기존 출정 버튼과 겹치지 않는다. 일부 긴 안내의 단어 중간 줄바꿈은 남지만 내용 누락으로 판단하지 않았다.

### 검증 코드 수정 기록

일부 중간 CAS/새 출정 PNG가 상태 갱신 직후 캡처돼 이전 paint를 담았다. 모델/텍스트 assertion은 최신 값으로 통과했지만 이미지에는 이전 장착·저장 미확인·닫기 잠김이 남아 있었다. 제품 오류와 구분해 **검사 코드만** 상태 변경과 캡처/닫기를10프레임 간격으로 분리했다. 이전151개 사본은 `receipt-error-final/Code055ReceiptPlay.cs`, 중간 파일은 각 출력 폴더에 보존했다. 최종 `receipt-settled-final/`은 미장착 기본 효과·충돌 안내·닫기/새 승인 가능 상태와 HP105 새 출정이 실제 이미지에 반영됨을 직접 확인했다. 중간 PNG를 최종 판정 자료로 사용하지 않는다.

## 병행 작업·한계와 통합 요청

- UX-020 최신 인계를 읽었다. 담당 DeliveryView.cs는 이번 시작/검증본과 동일하고, FirstRoom.uss는 해당 담당이 병행 갱신했다. 본 코딩대화는 두 파일을 수정하지 않았다. 최신 읽기 전용 스냅샷을 복제 프로젝트에 복사한 후 최종 검사를 수행했고, 최종 root/clone7파일 해시도 일치한다. UX-020의 별도 포인터 검증을 이번231개에 합산하지 않는다.
- Unity 시작 로그에는 기존 SearchDatabase `ArgumentOutOfRangeException`과 라이선스 초기 handshake 진단이 있다. 최종 C# 컴파일·USS 파싱 오류는 발견하지 않았고 각 검사 완료/종료0으로 판정했다. 콘솔 오류0이라고 보고하지 않는다.
- 현재 두 배지의 지급·장착·효과 모델/데이터는 그대로다. 기존 세션에 외부 장비 변경 후 Restart로 재주입되지 않는 계약은 이번에 별도 재실행하지 않았다. 규칙 파일 보존 및 새 출정 효과 확인과 구분한다. 실기기 터치·컷아웃·큰 글자·저사양 성능·APK·실제 사용자 프로필 검증은 미실행이다.
- 통합 담당은 위5파일을 한 묶음으로 검토해 CODE-055 통합 대기 전환을 요청한다. 별도 씬 연결은 필요 없다. 다음 우선순위는 UX-020과 현재 타이틀/장비 화면의 결합 상태에서 실제 단말로 지급→비교→닫기/교체→출정을 조작하는 것이다. GAME/TASKS·최종 완료 판정은 통합 담당에게 맡기고, 코딩 자동화5-2는 일시중지 유지한다.
