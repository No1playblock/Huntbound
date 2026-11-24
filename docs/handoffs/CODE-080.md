# CODE-080 배지 활성 기능 철수·구 저장 호환 인계

- 작성: 코딩대화 Codex, 2026-11-20 KST. 기준 작업공간 `D:/StealTheMove`, develop/587bd3e 위 기존 미커밋 상태.
- 요청 상태: **통합 대기**. 제품에 변경 적용. 최종 완료/공유 결합 판정은 통합 담당에게 요청한다.
- 배지 신규 지급·비교/장착 UI·창고 전투 보정을 철수했다. **구 지급표·구 동결 계약·영수증·보유/장착 이력·프로필 ID는 보존**한다. 새 장신구/B/C 지급으로 전환하지 않았다.
- 직접 검증: 격리 Unity6000.4.7f1 **1,137개 통과 단언**, 저장 별도 프로세스 재조회 통과, 최종 성공 프로세스6개 모두 종료0. PNG57장. 실패했던 구 출정 종료 UI 시도2개는 별도 보존했으며 통과 합계에 포함하지 않는다.

## 변경 범위

프로젝트 기준 아래 기존9개 수정, 신규2개 추가다. 모든 기존 meta와 CODE-079 `FirstRoom.json`, 성장 V2/공유 씬/패키지/프로필 선택자는 변경하지 않았다.

| 실제 파일 | 변경 |
|---|---|
| `Huntbound/Assets/Scripts/HuntView.cs` | 배지 진입/받은 배지 비교 생성 제거. 구 미확정 배지 출정을 명시적으로 지급 없이 닫는 안내/버튼. 종료·저장 재시도 버튼 높이/여백 보완 |
| `Huntbound/Assets/Scripts/HuntViewDeliveryEquipment.cs` | 배지 UI 구현을 철수한 빈 partial/설명만 유지. 기존 meta/GUID 유지 |
| `Huntbound/Assets/Scripts/HuntViewCentral.cs` | 배지 모달/런처와의 연동 제거, 중앙 자체 입력/포커스 상태 유지 |
| `Huntbound/Assets/Scripts/Delivery/DeliveryViewWarehouse.cs` | 배지 정산 아이콘/로더/표시 연결 제거. 기존 완료/실패·저장 재시도 메시지는 유지 |
| `Huntbound/Assets/Scripts/Delivery/DeliveryProgress.cs` | 활성/역사적 계약 구분, 두 계약을 검증하는 혼합 이력 읽기, 신규 무지급 격자, 구 요청 영수증 멱등 조회, 신규 배지 장착 변경 거부 |
| `Huntbound/Assets/Scripts/Delivery/DeliveryProgressIntegration.cs` | 제품 진입은 신규 활성 계약 사용. 구 기록 표시, 구 Eligible 배지 출정의 명시적 무지급 종료 |
| `Huntbound/Assets/Resources/Delivery/DeliveryEntry.json` | 신규 격자 activity 연결·지급 없음 안내·구 출정 종료 안내. 기존 profileId 유지 |
| `Huntbound/Assets/Resources/Delivery/DeliveryBadgeEffects.json` | 역사적 두 배지 ID/카탈로그는 보존하고 HP/재발송 보정 모두0 |
| `Huntbound/Assets/Resources/Delivery/DeliveryCentralUI.json` | 현재 정책을 기본 능력으로 표시 |
| `Huntbound/Assets/Resources/Delivery/DeliveryProgressionActive.json` 및 `.meta` | 신규 무지급 계약. 기존 지급표를 덮어쓰지 않음 |

`DeliveryWarehouseSession.cs:139~145`가 실제 배지 로드아웃/전투 보정 읽기 호출부임을 확인했다. 해당 파일은 소유 범위 밖이므로 수정하지 않았다. 기존 호환 로더/보유 ID를 유지하면서 소유 범위의 배지 효과 설정을 모두0으로 만들었고, 두 구 배지를 장착한 실제 창고/격자 진입에서 HP/재발송 보정0을 확인했다. 향후 그 호환 호출 자체를 삭제하려면 해당 파일의 소유권 배정 후 별도 변경이 필요하다. 현재0을 확인한 결과를 호출 코드 삭제로 표현하지 않는다.

## 계약·저장 처리

| 항목 | 구 기록 | 신규 제품 출정 |
|---|---|---|
| 데이터 버전 | `warehouse-badges-v1` 원본 그대로 | `warehouse-no-badges-v2` |
| 격자 activity | `accessory-grid` | `warehouse-grid` |
| 보상표 버전 | 1, 두 배지 카탈로그 보존 | 2, 빈 보상표 |
| 신규 생성 | 기존 runId의 조회/재시도만 허용 | 신규 runId에 이 계약을 동결 |
| 완료 지급 | 확정된 구 영수증을 읽고 중복 지급/쓰기 없음 | 품목 없음·수량0·랜덤 추첨 없음 |
| 장착 | 기존 장착 ID/승인 영수증을 보존 | 신규 장착/해제 변경을 거부 |

- `DeliveryProgression.Load()`와 원래 `DeliveryProgression.json`은 **역사적 계약/효과 카탈로그 호환용**으로 남겼다. 실제 `DeliveryProgressIntegration`은 `LoadActive()`를 사용한다. 원래 JSON 바이트는 그대로이며 저장 경로와 프로필을 새로 만들거나 초기화하지 않는다.
- 기존 모델의 계약 구조에 직렬화 필드를 추가하지 않았다. 구 계약의 정규 직렬화 해시를 그대로 검증하고 현재 계약 해시와 구 계약 해시만 허용한다. 임의 계약·외부 프로필·변조 영수증은 계속 거부한다.
- 구 snapshot의 root contractHash와 과거 run.configJson/contractHash/영수증을 그대로 보존한 채 신규 계약의 run을 같은 이력에 추가한다. 읽기만으로 저장하지 않는다. 구 장착 승인 requestId 재조회는 과거 영수증만 반환하고 현재 선택을 재적용하지 않는다.
- **미확정 구 배지 Eligible 출정**은 자동 지급/자동 삭제하지 않는다. 기본 완료 호출은 새 배지 지급을 거부한다. 타이틀에 `지급 없이 출정 닫기`를 제공하고 사용자의 명시적 클릭에서 원 계약 해시를 가진 Abandoned·수량0 영수증으로 종료한다. 완료된 구 영수증을 바꾸는 동작이 아니다.
- 창고 본선 완료/격자 해금은 유지한다. 구 본선 완료가 있는 프로필은 중앙의 기존 prerequisite/완료 영수증을 계속 읽는다. 신규 중앙 반복 완료도 확인했다.

## 실제 검증과 근거

| 실행 | 결과 | 증거 |
|---|---:|---|
| 실제 Unity JsonUtility·전용 파일 저장을 쓴 구/신규 계약 검사 | 40 PASS | `evidence/CODE-080/product/retirement-rules.txt`, `product.log`, `Code080RetirementVerify.cs` |
| 첫 배달3방→정산→소인봉 장착→손 정비→다음 출정3방 | 213 PASS | `product.log`, `product/result.json`, `product/*.png` |
| 새 프로필 타이틀/창고/격자/중앙 진입·두 화면비 | 265 PASS | `title-fresh.log`, `title-fresh/` |
| 봉인 배지 장착 구 프로필의 같은 진입/효과/화면 회귀 | 271 PASS | `title-legacy-seal.log`, `title-legacy-seal/` |
| 완주 배지 장착 구 프로필의 같은 회귀 | 271 PASS | `title-legacy-finish.log`, `title-legacy-finish/` |
| 구 Eligible 출정의 실제 UI 명시적 무지급 종료 | 77 PASS | `title-retired-pending-final.log`, `title-retired-pending-final/` |
| 별도 프로세스에서 구/신규 혼합 저장·중앙·첫 정비 재조회 | 종료0, 파일 내용 불변 | `readback.log`, `product/legacy-readback.txt`, `product/readback.json` |

핵심 관찰:

- 구 봉인/완주 보유량 각1·장착 ID·장착 승인 영수증·구 지급 영수증은 읽기 전후 JSON 내용/저장 payload가 같다. 구 완료 재시도도 새 지급/쓰기0.
- 구 프로필마다 신규 무지급 격자 완료를 두 번 기록해도 배지 보유량은 증가하지 않는다. 새 프로필은 본선 완료→격자 완료 후에도 배지 보유0·장착 빈 값이다. 빈 지급표에서 난수 호출이 없음을 예외를 던지는 draw 주입으로 검사했다.
- 구 미확정 배지의 직접 Confirm은 거부되며 payload 불변. 실제 타이틀 버튼으로 닫은 후 원 계약 Abandoned·수량0, 보유/장착은 보존된다.
- 실제 창고/격자 출정의 `BadgeLoadout.MaxHealthBonus`, `BadgeLoadout.ResendHpBonus`, `Run.Config.resendHpBonus`가0이고 최대 HP는 기본 설정과 같다. 배지 정산 아이콘도 생성되지 않는다. 중앙은 별도 출정/완료 저장을 유지한다.
- 배지 런처·오버레이·받은 배지 비교가 실제 VisualElement 트리에 없다. 기록 전용 문구는 남을 수 있으며 장착/지급 진입이 아니다.
- 첫 배달은 기본 HP 피해12→정비 후15, 기존 가드/재발송 설정을 유지한다. 자연 첫 방 흡수→놓기→새 입력 재발송에서 강화 전후 모두 실제 HP48→24, 숫자24/점멸/음향 요청1을 확인했다. 손 정비 부품4→1, 장비1, 반복 지급0을 보존한다.
- 별도 프로세스에서 구/신규 혼합 두 프로필의 배지 총보유2/장착 승인1/출정5, 중앙 완료 출정2씩을 다시 읽었다. 성장 저장도 장비1·부품1·손+1·완료 출정2로 유지됐다.

실행은 **격리 Editor Play 및 결정적 모델 시간/합성 callback·pooled pointer 입력**이다. 구 프로필은 현재 역사적 계약 모델로 전용 파일에 만든 fixture이며 실사용자 파일을 복사하거나 수정하지 않았다. 창고 본선의 해금은 모델 완료 fixture로 준비했고, 창고·격자·중앙의 실제 검수 범위는 진입/전투 설정/UI다. 전체 창고·중앙 플레이 완주를 새로 검증한 것으로 보고하지 않는다. 중앙 완료/신규 격자 지급0의 거래 검증은 실제 규칙 모델과 파일 저장에서 실행했다.

## 발견·수정한 UI 문제

- 새 구 출정 종료 경로의 최초16:9 실행에서 `deliveryProgressResume` 문구 높이가 contentRect를 넘어 검사 실패했다. `title-retired-pending.log` 보존. 문구만 줄인 두 번째 시도도 동일 검사 실패했으며 `title-retired-pending-fixed.log`를 보존했다.
- 짧고 명시적인 문구, 버튼64px 높이·상하4px 여백·단일행으로 보완하고 안내도 줄였다. `title-retired-pending-final.log`에서 두 화면비 텍스트 높이·버튼 picking·실제 닫기·보유 기록 보존을 포함해77PASS/종료0. 문구 길이 하나만이 원인이었다고 단정하지 않는다.
- 직접 연 최종 대표 화면: `title-fresh/ready-16x9.png`, `title-retired-pending-final/retired-pending-16x9.png`. 신규 격자 지급 없음과 구 기록/지급 없이 닫기 버튼을 확인했다. 57장 전체를 개별 육안 승인한 것으로 주장하지 않는다.

## 기준 스냅샷·재현

- 전용 복제: `evidence/CODE-080/Huntbound`. 변경 전 제품 파일은 `before/`, 시작 해시는 `source/baseline-hashes.json`, 검증한 복제 해시는 `source/verified-clone-hashes.json`, 현재 공용 파일 대조는 `source/final-product-hashes.json`이다. 요약/범위 검사는 `verification-summary.json`, `verify.py`.
- `run-check.ps1 -Method Code080ProductPlay.Run -Name product`
- `run-check.ps1 -Method Code080TitlePlay.Run -Name title-fresh`
- 같은 method로 `-Legacy REM_BADGE_SEAL`, `-Legacy REM_BADGE_FINISH`, `-Legacy pending` 실행. 각각 별도 `-Name` 사용. 마지막은 `run-readback.ps1`.
- 기존 증거를 보존하려면 재현 시 새 출력 이름/전용 복제를 쓰고 readback의 명시 경로도 맞춘다. `backup.py`/`apply-ui.py`는 이번 변경 생성 이력이며 제품 재적용/복구 자동화로 사용하지 않는다.
- 검증 중 다른 담당이 성장 V2·RecoveryExpedition·SealChallenge/검증 파일을 추가했다. 기준 이후 추가26개를 요약에 **동시 작업**으로 구분했고 수정하지 않았다. 그 중 일부는 이 격리 복제에 없으므로 **최신 공용 전체 결합판 컴파일/Play 통과**로 확대하지 않는다. CODE-080 소유11개는 최종 원본/검증 복제가 일치하고, 기존 기준 파일의 범위 밖 수정은 없다.
- `FirstRoom.json` SHA256 `c8babc568d5515a8a1db4d1c4f5cf335f1f1f39a27a7c1710f0a8546218dadb4` 유지. 원 지급표 `DeliveryProgression.json` SHA256 `daa08f26bc20502c120674771959a1fe31ade17d76e2a89ec3a6f5f6a82f89e3` 유지. 기존 meta 변경0.

## 통합 담당이 할 일·한계

1. 현재 제품의 새 활성 계약 JSON/meta와 소유 파일 변경을 인수한다. 공용 씬/새 프로필/저장 초기화/ID 일괄 변환이 필요하지 않다. 구 지급표는 삭제하거나 신규 지급표로 덮어쓰지 않는다.
2. 동시 진행된 성장 V2·회수/봉인 작업을 합친 최신 공용 결합판을 별도 검수한다. CODE-079/ART-065 사거리·새 무기 연결은 이 작업에서 변경하지 않았다.
3. GAME/TASKS에 배지 활성 기능 철수·신규 격자 지급 없음·구 기록 보존을 반영하고 CODE-080 최종 완료 여부를 판정한다. 해당 문서/타 작업 카드는 직접 수정하지 않았다.
4. 원래 역사적 배지 UI/지급/효과를 전제로 한 검증기는 이제 현행 완료 기준이 아니다. 역사적 모델 fixture와 현재 활성 진입을 구분해 유지할지 통합에서 판단한다. 새 장신구/B/C 보상은 이 작업에서 추가하지 않았다.

공유 에디터는 제어/중지하지 않았다. 시작 시 기존 Unity SearchDatabase 인덱서 `ArgumentOutOfRangeException`이 로그에 남으므로 콘솔 오류0이라고 보고하지 않는다. 물리 터치·실제 음향 청취·APK·실사용자 저장 파일 검증은 미실행이다.

## AI 작업과 사용자 판단

사용자/통합의 배지 철수·구 기록 보존 결정을 구현했다. AI는 실제 호출부 조사, 별도 활성 계약/호환 검증과 UI 제거·설정0·전용 Unity 검증을 작성했다. 구 Eligible은 새 지급을 막고 명시적으로 종료하도록 설계했으며, 이 종료 정책과20% 감속 유지가 사용자에게 별도 미적/체감 승인을 받았다는 뜻은 아니다. 실제 관찰·모델 fixture·미검증을 구분했고 사용자 판단 이유를 추가로 추정하지 않았다.
