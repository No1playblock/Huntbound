# CODE-111 중단된 B 출정 기록의 복구·명시 포기

## 결과

2026-11-20 KST, 성장구현 Codex. **제품 적용·검수 완료, 통합 대기 요청**이다. 앱 종료 뒤 View/session이 없어도 출정 메뉴의 B 전용 안내에서 원래 출정 번호를 확인하고 조회·정산 재개·명시 포기를 선택할 수 있다. 공용 타이틀 파일을 수정할 필요는 없었으며 기존 B 타이틀 partial의 호출 지점을 사용했다.

최종 격리 Unity6000.4.7f1의 실제 파일 생성 **24검사/종료0**, 별도 프로세스 복구 **72검사·합성 포인터9제스처/종료0**이다. 앞선69검사 시도를 최종72개에 더하지 않는다. 새 프로세스가 실제 등록/실제4전투 뒤 저장된 파일을 직접 읽어 처리했다. 전투 위치를 복원하거나 완료되지 않은 전투를 성공으로 만들지 않는다.

`D:/StealTheMove`, develop/587bd3e 위 기존 변경을 보존했다. AGENTS·GAME/TASKS·CODE-111·CODE-110 인계·코딩/RPG·AI_VERIFICATION_GUIDE와 기존 UI Toolkit 기준을 확인했다. 실사용 저장·공유 Editor·APK·GAME/TASKS·C/재배달 원장과 구현은 변경하지 않았다.

## 변경 파일

| B 전용 경로 | 변경 |
| --- | --- |
| `Huntbound/Assets/Scripts/Delivery/RecoveryExpedition/Product/RecoveryActivitySettlement.cs` | 불변 `RecoveryRecordApproval`, 원래 등록/계약의 조회와 지속 상태별 처리. 기존 B 원자 bundle/V2 저장 사용 |
| 같은 폴더 `RecoveryProductSettlement.cs` | session 없는 복구/포기 요청과 동일 요청 재시도. 실행 전 승인 유효성 확인으로 잘못된 요청이 pending을 남기지 않게 함 |
| 같은 폴더 `HuntViewRecoveryProduct.cs` | B 기록 안내 갱신 예약. 저장 응답 유실 뒤에도 원래 pending run ID를 영수증에 표시 |
| 같은 폴더 `HuntViewRecoveryRecords.cs` 및 meta | 중단 기록의 번호/상태·조회·정산 재개·포기 검토/확정/취소·오류 재시도 UI |
| `Huntbound/Assets/Resources/Delivery/RecoveryExpedition/Product/RecoveryRecordPanel.uxml`·`RecoveryRecordStyles.uss`·`RecoveryRecordText.json` 및 meta | B 전용 표시 구조/스타일/문구. UXML과 USS의 리소스 이름을 구분 |
| `evidence/CODE-111/` | 제품 무패치 사본·검수기·실제 저장 파일·전후 백업·로그/그림·출처/해시 |

기존 B 파일3개 수정·새4개 및 meta8개 추가다. 공용 `HuntViewChapterDispatch.cs`/`DeliveryView.cs`/공용 정산·기존 meta는 그대로다. 제품 Assets/Packages/ProjectSettings **1,178파일이 현재 제품/준비 시 해시/검수 사본과 모두 일치**, 사본의 제품 실행/패키지 패치0이다. 근거 `source-audit.json`, `protected-before.json`, `product-source-manifest.json`.

## 상태·입출력·저장 계약

| 읽은 실제 원장 상태 | 허용 입력과 결과 |
| --- | --- |
| 확정 영수증 있음 | 같은 run의 원래 영수증만 반환. 추가 지급/장비 생성/원장 쓰기0 |
| 지속 Eligible, 영수증 없음 | 최종 명시 완료 검증 뒤 이미 저장된 자격만 사용. 현재 등록된 동일 profile/run/활동/tier/contract/version/hash/generation/runtime hash의 원래 V2 token으로 `Complete` 1회 |
| Exploring | 조회·취소는 쓰기0. 완료/보상 복구 거절. 포기 검토→경고 읽기→`보상 없이 이 출정 포기 확정`을 눌렀을 때만 같은 run을 Abandoned로 종결. 기존 보유량 유지 |
| 저장 전/후 오류 | 같은 승인/token과 처리 의도를 유지하고 출정을 잠금. 재시도는 먼저 동일 run 영수증을 읽어 이미 저장된 결과를 반환 |
| 오래된/다른 승인 | 원래 등록의 token 전체와 읽은 상태/revision을 다시 확인. 다른 profile/run/계약 및 비종결 상태가 바뀐 승인은 쓰기 시작 전에 거절하고 재검토 요구 |

`RecoveryRecordApproval.Token`은 복사본을 반환한다. UI가 들고 있던 Exploring 확인 중 기록이 Eligible로 바뀌면 포기 승인을 재사용하지 않는다. 확정 영수증은 상태/revision 변화보다 먼저 동일 계약 여부를 확인해 읽기만 하므로, 저장 응답 유실 후 재시도도 중복 지급하지 않는다.

Eligible은 임의 UI bool이 아니다. 기존 `RecoveryProductExecution`의 실제 마지막 제압·생존·명시 완료 뒤 원자 원장에 저장된 MarkEligible 기록이다. 그 기록 없이 Exploring을 Eligible로 올리는 API는 추가하지 않았다. 계약이 현재 등록과 다르면 새 계약/새 run으로 우회하지 않고 거절한다.

저장 경로/스키마는 기존 `DeliveryRecoveryProduct/v1/<profile>.json` 그대로다. 원본 삭제·초기화·별도 해금 값·새 성장 재료·다른 지갑 병합·마이그레이션을 만들지 않았다. 포기는 같은 기존 원장에 무보상 종결/영수증을 남기며, 이후 새 출정만 새로운 run을 받는다.

## 실제 재현과 검증

숨김 batch D3D11/worker2, 전용 프로젝트 `evidence/CODE-111/Huntbound`와 전용 검수 프로필을 사용했다. 제품 전체를 그대로 복사하고 Editor 검수기만 추가했다. 패키지도 동일하며 cache만 복사, MCP batch 자동 시작은 허용하지 않았다. 공유 Editor를 조작하지 않았다.

### 실제 파일을 만든 프로세스

`seed-final`(PID30244/ExitCode0)은 실제 CODE-104 1-4 완료/첫 성장 복사본에서 B factory를 사용했다. Exploring은 등록 후 전투를 시작한 실제 파일이고, Eligible은 **기본 강화 선택 없이 안전 경로4전투를 실제 모델/버튼 입력으로 완료하고 정산을 명시**한 뒤 보상 저장 직전 오류를 주입해 만들었다. 적 HP/결과/자격을 수동으로 설정하지 않았다. 시간은 .01초 전투/피격 시계로 제어했으며 물리 터치 검수가 아니다.

같은 Eligible run의 등록 직후 `eligible-before-clear.json`도 실제 파일 그대로 보존했다. 지급 완료 사례는 CODE-110 최종 실제 두 지급 파일의 복사본을 사용했고, 다른 profile/계약 사례는 별도로 변조한 **거절 검수용 fixture**로 분리했다. 이 두 변조 파일을 정상 제품 기록으로 사용하지 않는다.

### 새 프로세스에서의 처리

`recover-final`(PID35956/ExitCode0)은 producer의 실제 파일을 직접 읽어 처리했다. 입력 전 Exploring/Eligible 원본은 `recover-final/before/`에 복사해 보존했다. 따라서 처리 후 `seed-final/exploring.json`/`eligible.json`은 각각 실제 포기/정산된 최종 상태이며 처음 상태는 before 백업과 seed 로그를 참조한다.

| 재현 | 실제 결과 |
| --- | --- |
| Exploring 조회·복구 시도·포기 미확정 | session 없이 원래 run 표시. 보상 복구/미확정 포기 거절. 조회·검토·취소 뒤 파일/잔액/쓰기0 |
| 포기 저장 전 오류 | 확인한 원래 요청을 pending으로 유지. 파일/지급 변화0, 다른 출정 잠금 유지 |
| 포기 저장 후 응답 유실 | 같은 run의 Abandoned 영수증, 지급/장비0. 다음 재시도는 저장을 추가하지 않고 같은 영수증으로 잠금 해제 |
| 포기 반복/출정 재개 | 동일 요청2회 추가 쓰기0. 기존 재배달/C offer도 다시 열림. 실제 새 B 메뉴에서 다른 run으로 등록/출정 후 무보상 종료 가능 |
| Eligible 새 프로세스 읽기 | live Battle 없이 실제 지속 Eligible만 확인. Exploring 방식의 포기는 거절 |
| 과거 Exploring 승인→현재 Eligible | 동일 run의 실제 등록 직후 파일에서 받은 옛 승인을 지속 Eligible 원장에 제출하면 쓰기/pending 시작 전에 거절 |
| Eligible 저장 후 응답 유실 | 원계약의 부품3·원단2·일반 방어구1을 실제 파일에1회 확정. 다음 재시도는 같은 영수증/개별 instance를 반환 |
| 반복 복구·재조회 | 지급/파일/쓰기 횟수/장비 instance 불변 |
| 이미 지급된 run | 원래 CODE-110 영수증만 읽고 쓰기0. 기존6/4/2 그대로. 포기로 바꾸지 않음 |
| 다른 run·profile·계약 | 알 수 없는 run, 다른 파일의 승인, 변조된 계약 승인 및 두 변조 파일 거절. 기존 유효 owner는 pending으로 오염되지 않고 정상 상태 유지 |
| 보존 | 성장·메인·기존 지급 B·재배달·C·두 거절 fixture·등록 직후 파일 총8개 전후 바이트 불변 |

합성 포인터9제스처는 실제 `panel.Pick` 대상에 PointerDown/Up을 보냈다. 명시 포기 경고/취소/확정, 오류 재시도와 Eligible 재정산 버튼을 확인했다. 전투 위치/탄/임시 강화의 중간 상태 복원은 하지 않는다.

## 근거·화면·한계

- 최종 결과: `verification-summary.json`, `seed-final/result.json`·`result.txt`, `recover-final/result.json`·`result.txt`, 각각 `*-exit.json`과 `.log`. 생성 프로세스 PNG1장, 복구 PNG7장이다.
- 직접 연 이미지: 1차 복구의 `recover-v1/abandon-confirmation-16x9.png`·`eligible-response-lost-20x9.png`, 최종의 `recover-final/abandon-confirmation-16x9.png`·`recovered-eligible-receipt-20x9.png`. 원 run 번호·무보상 경고·확정/취소·저장 재시도와 지급 완료 표시를 확인했다. 전체PNG를 모두 육안 확인했다고 보고하지 않는다.
- 복구 안내가 표시되는 동안 기존 상세/소지품 열의 세로 공간은 줄어든다. 복구 핵심 문구와 버튼은 두 화면비에서 읽혔고 실제 포인터 도달도 통과했다. 긴 상세/지급 행은 기존 스크롤을 사용한다.
- 최종 로그의 Unity SearchDatabase 초기 인덱싱 ArgumentOutOfRangeException은 검수를 막지 않았으나 Console 오류0으로 보고하지 않는다.
- 미검증: Android 실기기/물리 터치·음성 청취·APK, 여러 앱 프로세스가 동시에 쓰는 실환경, 전투 위치 복원. 기존 C/재배달의 전체 전투를 이번 회차에 재실행하지 않았으며 파일/소스 불변 및 재개 가능한 offer를 확인했다. CODE-110의 별도 실제 플레이 증거와 구분한다.

## AI 작업과 판단·통합 요청

CODE-110에서 재현한 실제 잠금을 기준으로 AI가 B 전용 기록 처리/불변 승인/UI/외부 문구/검수기를 작성했다. 사용자·통합의 판단은 지급 완료 조회만, 지속 Eligible의 원계약 재정산, Exploring의 명시 무보상 포기라는 범위다. 그 외 수량·인물/스토리·새 능력의 승인을 추정하지 않았다. 기존 첫 지급·장착·정비·가로2타/흡수 입력창은 변경하지 않았다.

통합은 CODE-111의 실제 결과를 인수하고 공용 작업표/게임 안내에서 중단 B 기록을 메뉴에서 처리할 수 있음을 갱신하면 된다. 공용 타이틀 작성권 추가 요청은 필요하지 않았다. 다음 우선순위는 최종 인수이며, 전투 위치 복원이나 성장 기능 확장을 이어서 만들지 않는다.


예약 종료: 기존 b-5가 이 채팅의 CODE-111 목적·5분 간격 예약임을 확인했다. 실제 검수와 인계 준비가 끝나 해당 예약만 삭제했고 도구의 삭제 완료 응답을 확인했다. 통합 예약1-5는 변경하지 않았다.

