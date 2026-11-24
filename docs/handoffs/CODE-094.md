# CODE-094 제품 타이틀·1장 출정 화면 연결 인계

- 작성: 코딩대화 Codex, 2026-11-20 KST. 기준 `D:/StealTheMove`, develop/587bd3e 위 현재 작업본. 요청 상태: **통합 대기**.
- 타이틀 우측 중앙 반송국 버튼 아래에 **1장 · 출정과 정산**을 추가했다. 기존 첫 배달·창고 본선/격자·중앙·첫 장비/정비 진입은 유지한다.
- 새 화면은 현재 기존 성장 저장을 읽고 **기존 첫 배달만 실행**한다. B/C·새 등급·다음 장·미연결 재료 획득처는 실행하지 않는다. 새 지급/정산 승인 버튼이나 writer를 만들지 않았다.
- 최종 격리 Unity6000.4.7f1 **314단언 PASS·36PNG**, 네 시나리오 모두 종료0.

## 변경 파일

| 파일 | 내용 |
|---|---|
| `Huntbound/Assets/Scripts/HuntView.cs` | 새 진입 등록, 새 모달 중 기존 출정/정비/복구 callback 차단, 첫 배달의 호출 위치별 복귀 포커스 |
| 신규 `Huntbound/Assets/Scripts/HuntViewChapterDispatch.cs` 및 meta | 기존 제품 프로필/저장의 읽기 전용 source와 기존 첫 배달/성장 화면으로의 내비게이션 |
| `Huntbound/Assets/Scripts/Delivery/ChapterDispatchUI/ChapterDispatchData.cs` | 표시 품목의 `SourceLinked` 선택 인자. 미연결 획득처를 UI와 callback 양쪽에서 구분 |
| 같은 폴더 `ChapterDispatchScreen.cs` | host의 실제 선행 임무 선택용 `SelectOffer`, 미연결 재료 획득처 비활성/우회 차단 |
| `Huntbound/Assets/Resources/Delivery/ChapterDispatchUI/Skin.json` | CODE-091의 회수봉 아이콘 Resources 매핑 추가 |
| 신규 같은 폴더 `Product.json`, `ProductEntry.uss` 및 meta | 제품 전용 안내·미연결 placeholder·새 타이틀 버튼 위치 |

총 소유10개 파일(신규 meta 포함). DeliveryView·회수봉 판정/입력·씬·기존 원장/성장 writer·HuntViewCentral은 수정하지 않았다. 기존 메타/참조를 유지하고 GAME/TASKS/타 카드는 직접 갱신하지 않았다. 공유 에디터·APK·예약도 사용하지 않았다.

## 제품 동작과 저장 경계

- 새 source는 `DeliveryBakeryGrowthProduct.Current.Ledger.Snapshot`, `Settings`, `ReadUIContext()` 및 기존 콘텐츠 정의를 **읽는다**. source의 Read에서는 RecoverStartup/확정 지급/장착/정비를 호출하지 않는다.
- 현재 회수봉 보유 수·손 정비 단계·부품 잔액을 원래 저장에서 표시한다. 새 소인 합금/보강 원단/봉인 잔재는 별도 잔액으로 합산하지 않고 `—`·연결 전으로 표시하며 획득처 버튼도 비활성이다.
- 기존 첫 배달은 새 등급 계약에 자동 승격하지 않는다. 장 표시는 화면 문맥이고 Tier는null로 주어 **등급 정보 없음**, 새 등급·다음 장 미연결 안내를 표시한다. 구 완료를 새 장 해금으로 인정하지 않는다.
- 메인의 실제 activityId는 기존 Settings에서 읽는다. 새 출정 callback은 다시 현재 상태를 확인한 뒤 모달을 닫고 원래 `BeginHunt`/`OpenBakeryTutorial` 경로로 전달한다. 새 UI가 자체 출정/보상 원장을 만들지 않는다.
- B/C는 제품 전용 placeholder ID이며 Allowed/Linked가 모두false다. 비활성 버튼 callback을 직접 호출해도 새 출정을 만들지 않는다. 필요 메인은 기존 첫 배달 상세 선택으로만 돌아간다.
- 최근 완료 기록의 **확정 Receipt**만 지급 행에 사용한다. 최근 영수증이 반복 완료0이면 이번 지급 없음이다. 기록에서 실제 장비/부품 증감·instance/slot을 읽고, 표시만으로 재지급하지 않는다.
- 확정 받은 장비 비교는 실제 receipt/instance/slot을 검증한 뒤 **기존 성장 UI의 해당 인스턴스**를 연다. 부품 획득처는 기존 재료 화면을 연다. 기존 UI의 내비게이션 문맥 저장은 원래 방식대로 수행될 수 있지만 새 화면이 성장 원장을 쓰거나 신규 승인을 만들지는 않는다.
- 기존 UI에 미확정 승인이 있으면 같은 requestId 또는 Complete의 원래 runId를 표시/전달한다. 새 UI는 완료 확인을 실행하지 않고 **기존 복구 UI**로만 이동한다. 승인 문맥 없는 Eligible는 지급 확인 중으로 표시하고 새 출정을 막는다. 기존 타이틀의 명시 복구 경로도 보존한다.
- 새 모달 중 원래 첫 배달·창고·성장·복구 callback을 차단한다. 중앙 런처는 원래 action을 유지하며 모달 gate만 감쌌다. 새 버튼은 중앙 모달보다 뒤에 배치해 중앙 화면 위로 튀어나오지 않는다.
- 새 화면의 뒤로는 `chapterDispatchOpen` 포커스를 복원한다. 새 화면을 통해 시작한 첫 방에서도 종료 후 그 버튼으로 복귀한다. 원래 첫 배달 버튼의 종료 포커스는 원래 `titleStart`다.

## 최종 직접 검증

전용 복제 `evidence/CODE-094/Huntbound`의 실제 제품 씬/타이틀에서 실행했다. 모든 저장은 전용 파일로 주입했다. 화면비는1280×720/1600×720이다.

| 시나리오 | 결과 | 근거 |
|---|---:|---|
| 새 전용 프로필 | 129PASS·13PNG | `fresh-final.log`, `fresh-final/result.txt` |
| CODE-091 실제 완료 저장 사본 | 137PASS·15PNG | `existing-final.log`, `existing-final/result.txt` |
| 최초 확정 영수증 fixture→기존 인벤토리 | 26PASS·4PNG | `receipt-final.log`, `receipt-final/result.txt` |
| 미지급 Eligible+원래 완료 승인 fixture→기존 복구 | 22PASS·4PNG | `eligible-approval-final.log`, `eligible-approval-final/result.txt` |

확인한 행동:

- 새/기존 모든 타이틀 버튼이 존재하고 선택 가능한 위치에 있다. 새 버튼과 중앙 버튼이 겹치지 않는다.
- 새 화면 열기·탭·B/C/미연결 재료 우회 callback·필요 메인·최근 영수증 조회·뒤로는 **성장 원장/UI 문맥/기존 창고/중앙 네 저장 파일을 바꾸지 않는다**. 시작 전/후 파일 hash 또는 부재 상태를 대조했다.
- 복사한 실제 저장은 현재 부품1을 표시하고 최근 실제 반복 영수증은 추가 지급 없음이다. 미연결 재료는0을 지어내지 않는다.
- 새 화면과 원래 버튼으로 각각 실제 BAK_T01 첫 방에 진입/종료했다. 중복 출정 callback에도 현재 Exploring 출정은1개다. 첫 방 포기 후 새 지급/재료 증가가 없다.
- 새 경로의 종료는 새 런처, 원래 경로의 종료는 원래 첫 배달 버튼에 포커스를 복원했다.
- 기존 성장 인벤토리/정비 진입을 두 화면비에서 확인했고, 창고 본선·격자·중앙의 실제 진입을 확인했다. 격자/중앙 해금 준비에는 별도 모델 본선 완료 fixture를 사용했다.
- 확정 최초 영수증은 실제 기존 원장 API로 준비한 모델 fixture다. 장비1/부품4를 표시하고 실제 받은 인스턴스를 기존 인벤토리로 전달했다. 비교/복구 라우팅 전후 성장 원장 **바이트 불변**을 확인했다.
- 미확정 fixture는 완료 지급 전 Eligible와 원래 Complete 승인 문맥을 저장했다. 기존 복구 화면에서 동일 승인이 Locked 상태로 남고, 장비0·부품0·손+0 및 원장 바이트가 유지됐다. 이 검수는 명시 복구 버튼을 눌러 지급하는 단계까지 실행한 것이 아니다. 두 화면비 표본 사이에는 검수기에서 기존 UI를 강제 teardown했으며 원래 승인 문맥을 보존했다. 제품에 강제 취소 기능을 추가하지 않았다.

입력은 실제 UI callback을 호출하는 합성 검수다. 실제 첫 방 생성/진입/종료를 확인했으며, 이번에는 전투3방 완주·실제 완료 지급·정비 거래를 다시 수행한 것으로 집계하지 않는다. 앞선 CODE-091 거래 검증과 이번 내비게이션 검증을 구분한다.

직접 연 대표 캡처: `fresh-final/title-16x9.png`, `fresh-final/main-20x9.png`, `fresh-final/first-room-16x9.png`, `existing-final/actual-receipt-16x9.png`. 기존 타이틀 보존·새 버튼·등급 미확인/실제 부품·실제 첫 방·반복 지급0을 확인했다. 모든36장의 개별 육안 승인을 주장하지 않는다. 본문/재료 열은 내부 스크롤을 허용한다.

## 수정/검증 이력

- 최초 `fresh.log`는 기존 타입을 잘못 참조한 컴파일 오류였다. 기존 API를 다시 읽어 `content.Definition.startRoomId`, `DeliveryGrowthRunRecord.Receipt`로 수정했다. writer/콘텐츠 타입을 변경해 맞춘 것이 아니다. 실패 로그를 보존했다.
- 제품 바인딩 검토에서 미연결 재료 획득처가 기존 메인으로 안내될 수 있는 경계를 보완했다. `SourceLinked=false`인 품목은 화면/직접 callback 모두 차단한다. 최종 새/기존 프로필 실행에 포함했다.
- 미확정 승인 표본을 이미 지급된 기록에서 **아직 미지급 Eligible**로 강화했다. 원래 승인의 확인 라우팅을 일반 Eligible 차단보다 먼저 처리해, 새 지급 없이 기존 복구 화면으로 전달하도록 보완했다. 이전 경로의 실행 재현이라고 주장하지 않으며, 최종 Eligible 표본22단언이 수정 후 직접 근거다.
- 이전 `fresh-fixed`, `existing`, `receipt`, `approval` 및 중간 `approval-final`은 보존했고 최종314합계에는 더하지 않았다.

## 재현·통합 담당에게

- `run-check.ps1 -Method Code094Play.Run -Name <새 출력>`: 새 프로필.
- 같은 method에 `-Legacy old`, `-Legacy claim`, `-Legacy pending`: 각각 실제 완료 저장 사본/모델 최초 영수증/모델 미지급 승인. 이전 증거를 덮어쓰지 않는다.
- `source/start-hashes.json`, 변경 전 `before/`, `verification-summary.json`, `verify.py`에 소유10개 파일의 원본/검증 복제 일치와 보호 파일 대조를 남겼다. 현재 DeliveryView.cs/FirstRoom/씬/성장 원장·제품 context writer/HuntViewCentral은 시작 hash 그대로다.
- 검증 중 CODE-093의 `DeliveryViewSealChallenge` 및 B/C 검수/연동 파일4개가 별도로 바뀐 차이를 기록했다. 수정/되돌리지 않았으며 현재 공용 전체 결합판 검증으로 확대하지 않는다.
- 제품 파일에는 새 진입/읽기 바인딩이 들어 있다. B/C·새 등급 해금·실제 새 재료 지갑·새 정비 공급이 연결된 것으로 표시하지 않는다. 통합 담당에게 새 접근 경로 인수와 CODE-094 완료 판정을 요청한다. GAME/TASKS는 직접 수정하지 않았다.

공유 에디터는 조작하지 않았다. 기존 Unity SearchDatabase 시작 예외가 로그에 있어 콘솔 오류0으로 보고하지 않는다. 물리 터치·실기기 컷아웃·실제 사용자 프로필·새 B/C 출정/지급·APK는 미검증이다.

## AI 작업과 판단

사용자/통합 지시에 따라 기존 첫 배달 경로를 유지한 채 새 진입과 읽기 어댑터를 추가했다. AI는 창고/중앙 버튼을 밀어내지 않는 우측 진입 위치, 미연결 잔액/획득처 차단, 기존 승인 문맥으로의 내비게이션을 선택하고 검증했다. 별도 새 지급·해금·정비 writer를 만들지 않았으며 사용자 판단 이유나 미적 승인을 추정하지 않았다.
