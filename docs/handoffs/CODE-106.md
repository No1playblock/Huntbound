# CODE-106 재배달 1차 제품 연결 · 검수 인계

## 결과와 상태

2026-11-20 KST, 성장구현 Codex. develop/587bd3e 위 기존 작업본을 보존했다. CODE-106 카드가 허용한 재배달 전용 소스/데이터와 공유3파일만 수정했다. **실제1-2 완료→별도 재배달3방→명시 정산→응답 유실 복구→두 번째 재배달→별도 프로세스 재조회 기능 검수 통과. 통합 대기 요청. 타이틀 UI 가독성 문제는 별도 해결 필요**이며 전체 제품 최종 완료로 판정하지 않는다.

도구는 PowerShell·Unity6000.4.7f1 CLI·이미지 뷰어다. 사용자의 확정은 가로2타 유지·배지 제거·강화 필수 출정 금지이며, 시범 보상 부품3/합금2 및 작성권은 CODE-106 배정에 따른다. AI가 제품 코드·검수기와 기록을 작성했다. 사용자 승인 이유를 추정하지 않는다.

## 변경 파일

| 실제 경로 | 변경 |
| --- | --- |
| `Huntbound/Assets/Scripts/Delivery/Redelivery/RedeliveryActivitySettlement.cs` 및 meta | CODE-105 정산 경계를 재배달 한 활동으로 제한해 제품화. 실행 등록 바인딩과 V2 원장을 한 저장으로 확정 |
| 같은 폴더 `RedeliverySession.cs` 및 meta | 기존 ChapterStageSession을 별도 실행으로 사용. 실제 방별 제압/생존 근거와 최종 명시 완료를 검증 |
| 같은 폴더 `RedeliveryProduct.cs` 및 meta | 현재 프로필/실제 완료 게이트, 별도 파일 원장, 등록/정산/실패·포기, 동일 출정 영수증 조회 |
| `Huntbound/Assets/Resources/Delivery/Redelivery/Stage.json`·`Contract.json`·`Presentation.json` 및 meta/폴더 meta | 기존1-2의3방을 독립 ID로 재사용. 외부 시범 보상과 전용 문구/저장 경로 |
| `Huntbound/Assets/Scripts/HuntViewChapterDispatch.cs` | 재배달 실제 출정, 별도 잔액/영수증 표시와 재조회. B/C Linked는 false 유지 |
| `Huntbound/Assets/Scripts/Delivery/DeliveryViewChapterStage.cs` | 메인/재배달 소유자 분기와 공용 방 러너 표시/입력 연결. 메일 표시가 읽는 Blocked를 공통 소유자에서 제공 |
| `Huntbound/Assets/Scripts/Delivery/DeliveryView.cs` | 재배달 진입 인자, 소유자별 저장 잠금/종료 분기 |
| `evidence/CODE-106/` | 전용 Unity 사본·실행 스크립트/검수기·로그·그림·테스트 저장·소스 감사 |

메인 완료 writer/첫 성장 writer·전투·환경·메일 표시 파일·기존 meta를 수정하지 않았다. 기존825개 소스/리소스 기준 변경은 허용 공유3파일뿐이다. 초기 백업은 `before/`, 해시는 `protected-baseline.json`/`source-audit.json`이다. 새로 생성된 타 담당 B/C 파일은 건드리지 않았다. 전체869개 복사 시 일치했고 실행 후 C 담당 `SealProduct/DeliverySealProductEntry.cs`만 동시 변경으로 사본과 달라졌다. 재배달 및 허용3파일의 검수 사본 일치는 유지한다.

## 상태·입출력·저장

- 실제 첫 배달/1-2 완료 기록을 읽어 출정 자격을 확인한다. 타이틀 선택/조회만으로 실행·보상을 만들지 않는다. 별도3방은 원래 Stage12 rooms와 JSON 값이 동일하다. 적 HP/가드·좌표·시차·문·환경·콤보/흡수 입력창은 그대로다.
- 매 출정의 profile/activity/tier1/run/generation/실행 정의 hash·계약 hash를 고정한다. 실제 방 전멸과 생존을 확인하고 마지막 명시 정산에서만 재료를 지급한다. 실패/포기는0, 장비 지급0이다.
- 재배달 저장은 `Application.persistentDataPath/DeliveryRedelivery/v1/<profile>.json`이다. 실행 바인딩과 V2 원장·잔액·종결 영수증을 한 backend CAS로 저장한다. 최초 배달 성장 파일과 메인 완료 파일을 쓰지 않는다.
- 재료는 전용 계약의 정비 부품3/소인 합금2. 기존 첫 정비 지갑과 합산/전환/소비하지 않는다. 타이틀에는 별도 displayId와 ‘재배달 보관분·사용 연결 전’을 표시한다. 시범 합금에 정비 recipe는 없다.
- 쓰기 결과 불명은 동일 출정을 고정하고 새 출정·닫기를 막는다. 동일 영수증 재조회/같은 완료 재시도로 복구하며 재지급하지 않는다. 프로세스 재실행 시 확정 영수증과 잔액을 읽는다. 진행 중 중단 실행은 안전하게 잠기며 전투 자체를 디스크에서 복원하는 기능은 이번에 만들지 않았다.

## 실제 검증

전용 사본은 `evidence/CODE-106/Huntbound`, 전용 프로필은 각 증거 폴더다. 숨김 batch D3D11, worker2로 실행했고 공유 Editor·실사용 저장·APK는 건드리지 않았다. 실제 UIDocument 버튼 callback을 호출하고 원래 적/AI의 전투 모델을 조작했다. Time.timeScale=0에서 실제 Unity Play loop와 별도의 .01초 전투/피격 시계를 진행했으며 물리 터치 검수가 아니다.

| 실행 | 결과와 근거 |
| --- | --- |
| 컴파일 | `compile-exit.json` 종료0, `compile.log` |
| 제품 Play 최종 | `product-final/report.json` **114통과**, 방 이동 보조21검사 별도. `product-final-exit.json` 종료0, PNG12장 |
| 별도 프로세스 | `reentry-final/result.txt` **10통과**, `reentry-final-exit.json` 종료0, PNG2장. 원래 파일을 읽고 전후 바이트 유지 |
| 기존 원장 보존 | 첫 장비1/손+1/부품1 fixture와 실제 메인1-2 확정 파일이 재배달 후 바이트 불변. 구 창고 Snapshot 불변 |
| 정산 | 첫 실패0, 성공2판 각3/2로 최종6/4. 실행/영수증3개 중 Failed1·Completed2. 메인 원장은 실제1-2 실행/영수증1개만 유지 |
| 오류 복구 | MarkEligible 다음 실제 지급 저장 후 응답 유실 주입. Stage ExplicitEnd·Blocked를 유지하고 같은 출정 재시도로 동일 영수증을 읽어 Completed. 완료 재호출/조회 추가 쓰기0 |

첫 배달 자체는 이 검수에서 전투하지 않았다. 실제 기존 V1 API로 첫 보상·장착·정비를 만든 **전용 fixture**다. 그 뒤1-2/성공 재배달2판의9개 전투방은 원래 적 수치로 실제 싸웠다. 실패1판은 플레이어 `Hurt(Health)` fixture를 사용했으며 자연 전투 사망으로 보고하지 않는다. 새 프로세스에서는 첫 fixture를 다시 지급하지 않았다.

최종 로그에 Unity SearchDatabase 인덱싱의 ArgumentOutOfRangeException과 초기 라이선스 handshake 경고가 있다. 검수 루프/컴파일을 차단하지 않았고 종료0이지만 Console 오류0이라고 보고하지 않는다.

## 버그와 화면 판정

1. 초기 `product-first`는1-2 확정 후 재배달 Open에서 실패했다. 진단 `product-diagnose.log`가 메일 표시의 `chapterProduct.Blocked` null 접근을 확인했다. 새 경로에 메인 컨텍스트만 있다는 기존 가정이 원인이다. 허용 `DeliveryViewChapterStage.cs` 안에 메인/재배달 소유자 상태를 두어 기존 메일 표시 파일을 수정하지 않고 정확한 Blocked를 제공했다. 같은 입력의 `product-final` 및 새 프로세스에서 재배달 진입/렌더가 통과했다. 실패 로그/저장은 보존했다.
2. **타이틀 모달 스타일 미적용처럼 보이는 가독성 문제를 이미지에서 발견했다.** `product-final/main12-ready-16x9.png`부터 버튼이 기본 회색·아이콘이 과대 표시되고 `redelivery-title-wallet-20x9.png`도 텍스트가 어두워 읽기 어렵다. 기존 MAIN1-2 선택 화면에서도 재현되므로 재배달 지급 자체와는 별도 현상이다. 원인은 미확인이다. `ChapterDispatchScreen.cs`·Screen.uss/uxml은 작성권 밖이며 수정하지 않았다. 기능 callback/원장 검사 통과를 이 모달의 화면 검수 통과로 간주하지 않는다. UI 담당의 스타일 적용/양 화면비 실입력 검수를 요청한다.
3. 직접 연 이미지: 위 두 모달, `redelivery-settled-16x9.png`, `redelivery-unknown-20x9.png`. 전투 결과의 지급3/2와 저장 재조회 문구/버튼은 읽혔다. 생성된 나머지 PNG 전체를 육안 검수했다고 보고하지 않는다.

## 통합 요청과 남은 범위

- 상태를 기능 검수 통과·통합 대기로 검토하고, 위 타이틀 가독성 문제는 UI 소유자에게 배정해 최종 인수 전 해결한다. GAME/TASKS는 직접 변경하지 않았다.
- 기존1-1 지급/정비·메인1-2~1-6 회귀와 B/C 담당의 최신 소스를 결합한 최종 Play는 통합 담당이 확인한다. 이번에는1-2 경로만 직접 플레이했다.
- B/C 실제 출정·지급, 재배달 지갑의 기존 정비 소비 연결·구→신 지갑 전환, 미완료 출정 프로세스 중단 복구, 실기기 터치·음성 청취·APK는 미구현/미검증 범위다.
- 배지 활성 기능을 다시 만들지 않는다. 기존 무료 택1/행동 도감 초안을 제품 기능으로 추가하지 않는다. 성격/인물 배경은 스토리 담당에게 남긴다.
- 1차 검수는 종료했다. 다음 우선순위는 **타이틀 가독성 해결 후 이 재배달 원장/동일 영수증을 실제 화면에서 확인**하는 것이다. 코드 작성권 추가 없이 UI 파일을 확장하지 않는다.

통합 채팅에 위 결과/타이틀 UI 문제/작성권 범위를 전달했다. 1차 검수 종료 후 기존 예약5-2만 삭제했으며 자동화 도구가 삭제 완료를 반환했다. 다른 역할/통합 예약은 변경하지 않았다.

