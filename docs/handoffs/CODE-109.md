# CODE-109 C 봉인 해제전 실제 메뉴·정산 연결

2026-11-20 KST · 전투시스템 Codex · **구현·격리 검수 완료, 통합 대기 요청**. [카드](../tasks/CODE-109.md)에 따라 `D:/StealTheMove`, `develop` / `587bd3e` 위 기존 변경을 유지했다. 실제 제품 타이틀의 C 도전에서 1-4 확정 자격→두 라운드→명시 정산→출정 목록 복귀를 연결했다. 공유 Editor·실제 사용자 저장·APK는 사용하지 않았다. 기존 5분 예약은 변경하지 않았다.

## 변경 경로와 계약

| 제품 경로 | 변경 |
| --- | --- |
| `Huntbound/Assets/Scripts/HuntViewChapterDispatch.cs` | 실제 C 선택·자격·출정·별도 지갑·원래 영수증 재조회·복귀 연결. C 진행/미확정 중 다른 출정 차단 |
| `Huntbound/Assets/Scripts/Delivery/DeliveryView.cs` | CODE-108의 검증된 C 선택적 host·초기화·입력·시계·표시·완료·종료 훅20묶음을 최신 일치 입력에 병합. C Leave 실패 시 Close 차단 |
| `Huntbound/Assets/Scripts/Delivery/DeliveryViewSealProduct.cs` | 고정 정산 Context를 사용. 실패 관찰/미확정 입력·진행·재시작·종료 잠금/같은 출정 재확인/확정 영수증 표시 |
| `Huntbound/Assets/Scripts/Delivery/Redelivery/RedeliveryActivitySettlement.cs` | 기존5인자 생성자는 재배달 한 활동만 허용. 추가6인자에서 C 계약을 명시해야 C 허용, B는 허용하지 않음. C에만 별도 runtimeExecutionHash를 동결 등록 |
| `Huntbound/Assets/Scripts/Delivery/SealProduct/DeliverySealProductSettlement.cs`, `DeliverySealProductExecution.cs` 및 meta | C 전용 제품 저장 Context·실제 두 라운드 전투 증거와 명시 종료·지급 영수증 연결 |
| `Huntbound/Assets/Resources/Delivery/SealProduct/Settlement.json` 및 meta, 기존 `Presentation.json` | 시범 보상·장비·별도 지갑/정산/재시도 문구를 외부 데이터로 제공 |

제품5파일 수정·신규6파일이며 기존 meta는 보존했다. `ChapterDispatchScreen.cs`, UXML/USS, B 모듈, 재배달 카탈로그/Stage/Presentation/Product/Session·생성 스크립트는 수정하지 않았다. UI/UX 담당의 가독성 변경을 유지했다. GAME/TASKS/다른 작업 문서도 수정하지 않았다.

- C 저장은 `Application.persistentDataPath/DeliverySealProduct/v1/<profile>.json`이다. 실행 바인딩과 V2 원장·보상 영수증을 같은 backend CAS에 저장한다. 재배달의 `DeliveryRedelivery/v1` 및 기존 첫 배달/장비 지갑과 분리하며 합산하지 않는다.
- 외부 시범 보상은 **정비 부품3·봉인 잔재2·1등급 일반 장신구 후보1**이다. 후보는 `REM_SEAL_COMMON_ACCESSORY`, 슬롯 `REM_ACCESSORY`, 희귀도 `REM_COMMON`, tier1이며 실제 인스턴스가 정산 영수증에 포함된다. 자동 장착·정비 소비 연결은 추가하지 않았다. 화면에도 별도 보관/연결 전 상태를 표시한다.
- 현재 MAIN_1_4 확정 자격과 프로필을 검증한 기존 Entry를 사용한다. 두 라운드의 실제 lethal damage·Won·생존 증거가 모두 있어야 명시 정산한다. 직접 HP0/승리 상태 주입만으로 정산하지 않도록 실제 로스터·세대·대상별 사망 사건을 묶는다.
- 카탈로그의 기본 전장 해시와 출정 장착 효과가 적용된 runtime 해시를 구분한다. C의 runtime 해시는 실행 stamp·원자적 등록 바인딩에 보존된다. 기존 재배달 stamp는 새 필드가 없는 null 상태도 그대로 읽는다. 기존 생성 규칙·보상값·파일은 유지했다.
- 저장 응답이 불명확하면 동일 출정·증거·토큰을 고정하고 `sealProductRetry`만 허용한다. 저장 확인 뒤 같은 출정 영수증으로 완료를 표시한다. 장신구의 내부 GUID를 플레이 문구에 노출하지 않으며 ID는 저장/검수 데이터에 보존한다.

## 실제 검증

Unity6000.4.7f1 Windows / 별도 `evidence/CODE-109/Huntbound` / D3D11 숨김 batch / worker2. 실제 Hunt 씬·타이틀·UITK callback과 합성 Pointer 스틱/특수 입력을 사용했다. 실제1-3/1-4는 CODE-104 최종 checkpoint의 원본 envelope를 전용 파일로 복제했다. 성장·문맥·본선·legacy·중앙·재배달·C 저장을 모두 전용 파일 또는 메모리로 override했다. **사람/Android 물리 터치 검수가 아니다.** 양성 전투에서 적 HP/가드·위치·AI·패턴·시계·승리 상태를 주입하지 않았다.

최종 실제 Play는 **56개 통과·PNG17장·프로세스 종료0**이다. [Play 결과](../../evidence/CODE-109/play/result.json), [최종 로그](../../evidence/CODE-109/play-v3.log), [종료 코드](../../evidence/CODE-109/play-v3.exit). 새 프로세스 재조회는 **25개 통과·종료0**이다. [재조회 결과](../../evidence/CODE-109/readback/result.txt), [로그](../../evidence/CODE-109/readback-v2.log), [종료 코드](../../evidence/CODE-109/readback-v2.exit). 기존 CODE-106/108 수치나 중간 실행을 더해 새 통과 수로 쓰지 않는다.

| 경로 | 확인한 결과 |
| --- | --- |
| 실제 타이틀 자격 | 실제1-3의 C 출정 불가·진입 요청 거절, 실제1-4 확정 저장에서 C 도전 탭 선택·출정 가능. 선택/조회만으로 보상0 |
| 실행 등록·실패·재시작 | 출정에서 별도 C 실행1개 등록. 실제 적 공격으로 HP0·실패 영수증 무보상. 실제 재시작은 새 실행ID·R1/HP100/빈 보관, 이전 토큰 거절 |
| 두 라운드 | HP72/96·가드24 유지. 자연 피해 후 흡수·기본 제압으로 R1 완료, HP64·동일 보관 공격이 준비3초 뒤 R2 승계. 실제 빨간 충격파 HP손실0·보라 예고·재발송 실제 HP피해24 |
| 응답 유실·동일 정산 | 완료 CAS가 실제 파일에 기록된 직후 IOException을1회 주입. 저장상태는 완료1건이지만 UI는 미확정 잠금. 종료/새 출정 없이 같은 출정 재확인 버튼으로 원래 영수증 복구 |
| 실제 지급·중복 | C 전용 지갑 부품3·잔재2, 1등급 일반 후보1개. 중복 확정/재조회 뒤 파일 바이트·쓰기 횟수·인스턴스 동일. 원래 성장·본선·문맥 파일 바이트 유지 |
| 최신 메뉴 복귀 | C 종료 후 원래 C 영수증 표시·출정 가능. 실제 타이틀에서 재배달 출정, 기존3방 정의/해시·실제 Update 진행 확인. 중도 종료는 무보상 포기, C 파일 불변 |
| 새 프로세스 | C 실패1건/완료1건·3/2·후보1개·동일 영수증 복원, 되살아난 출정/미확정 상태0. 메뉴/재조회가 전용 저장 바이트를 바꾸지 않음 |
| 기존 재배달·TEST | 기존5인자 정산 생성자는 C 거절. 명시 C TEST 카탈로그도 제품 도메인 선행 기록을 소비하지 못함. CODE-106 실제 완료 파일의 전용 복제본에서 두 지급 영수증·부품6/합금4·전체 영수증3개를 그대로 재조회, 바이트 변경0 |

타이틀 [C 선택](../../evidence/CODE-109/play/title-c14-selected.png), [응답 유실 잠금](../../evidence/CODE-109/play/settlement-response-lost.png), [16:9 정산](../../evidence/CODE-109/play/completed-16x9.png), [20:9 정산](../../evidence/CODE-109/play/completed-20x9.png)을 직접 열어 상태·세 품목과 수량·재확인 버튼을 대조했다. 스타일은 이 작업에서 고치지 않았다. UX-026 소유 화면/스타일4파일이 현재 제품과 검수 사본에서 동일함을 확인했다.

## 검수기 수정과 보존 근거

초기 실행은 전용 `DELIVERY_PLAY_EVIDENCE` 환경변수 누락으로 Play 전 안전 거절/종료1이었다. 다음 검수는 기본 Main 탭에서 C 행을 찾는 검사 순서 오류로4검사 뒤 종료1이었다. C Challenge 탭·재배달 Main 탭을 실제 선택하도록 검수기만 수정했다. 원본 envelope 대신 decoded payload를 쓰지 않도록 실행 전 검수기를 보완했다. 최종 양성 검수에 사용한 것은 원본 envelope 복제본이다.

첫 별도 재조회는 C 저장/TEST 경계를 통과한 뒤 CODE-106의 원래 미생성 `context.json`을 File.Copy하려다 실패했다. 선택 파일이 실제 null인지 `DeliveryProgressStore.Read()`로 확인한 후 복제 경로도 없는 상태를 유지하도록 **검수기만** 수정했다. 손상/백업 경고는 무시하지 않는다. 제품 버그를 고친 것으로 기록하지 않는다. 이전 로그는 보존했다.

AI가 모듈·연결·검수기·기록을 작성하고 실행했다. 사용자 수동 완주/난도 평가나 말하지 않은 판단 이유를 추정하지 않았다. 로그에 Unity SearchDatabase 시작 인덱싱 예외가 있으며 정상 종료까지 검수가 완료됐지만 Console 오류0으로 보고하지 않는다.

[소스 감사](../../evidence/CODE-109/source-audit.json)에 소유11파일의 실제 검수 사본 일치와 재배달 나머지 파일의 보존을 기록했다. 공용 정산의 수정 전 사본은 CODE-108 검수 사본의 기존 CODE-106 파일에서 보완했고, 에이전트 착수 뒤 처음 관찰한 파일도 따로 보존했다. [실행 사본 소스 해시](../../evidence/CODE-109/compiled-source-manifest.json)를 참조한다.

전체 현재 runtime854파일 비교에서 차이가 남은8경로는 동시 작업 중인 **B Product 전용 코드·설정·화면**이다. 해당 파일을 수정/덮어쓰거나 B 완료로 보고하지 않았다. C 소유 파일과 UX-026 최종4파일은 사본과 일치한다. 따라서 최신 B를 합친 전체 제품 검수는 통합 담당의 후속이다.

## 다음 연결과 미검증

통합에는 CODE-109 인수와 GAME/TASKS 갱신을 요청한다. 다음 우선순위는 진행 중 CODE-107 B 모듈을 병합한 전체 타이틀·출정·정산 회귀다. C 전용 지갑/후보를 기존 인벤토리에 합치거나 자동 장착하지 않는다. 저장 카탈로그/전장 계약을 바꿀 때는 현재 저장을 임의 초기화하지 않고 버전·이관 방침을 먼저 정한다.

Android 실기기/물리 터치·APK·오디오 청취, 모든 위치의 가림/균형, 완주 뒤 두 번째 C 보상 실행, 등록/포기 CAS의 별도 응답 유실, 강제 프로세스 종료 중 미확정 출정의 재개/포기 UX는 미검증이다. 이번 응답 유실 근거는 **최종 지급 CAS 직후** 사례다.
