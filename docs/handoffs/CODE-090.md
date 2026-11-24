# CODE-090 봉인 해제전 C Unity 플레이 검수 진입

## 결과·범위

- 콘텐츠제작 Codex, 2026-11-20 KST. [작업 카드](../tasks/CODE-090.md)에 대한 **통합 대기** 요청, 신규 파일 작성권 반환. 다음 제품 연결은 별도 배정을 기다린다.
- 기준 `D:/StealTheMove`, `develop`, HEAD `587bd3eccf48a95ee826664cc9880160c06860ba` 위 기존 미커밋 작업본을 보존했다. 기존 전투·CODE-083·CODE-086·View/타이틀/입력·회수봉·씬·사용자 저장은 수정하지 않았다. 공유 Editor/MCP와 APK는 사용하지 않았다.
- CODE-083 `DeliverySealChallenge`를 독립 UI Toolkit **EditorWindow**로 조작한다. 같은 평면 전장 안에서 정예→준비3초→감독기→명시 완료를 표시한다. 실제 모델의 피해·생존·흡수·재발송을 사용하며 HP/적 전멸/종료 상태를 주입하지 않았다. 제품 Game View, 해금·지급·성장 저장은 미연결이다.

## 신규 산출물·실행 방법

| 위치 | 내용 |
| --- | --- |
| `Huntbound/Assets/Editor/Delivery/SealChallengePreview/SealPreviewWindow.cs` | 전용 창·Play 시계·키/포인터·라운드 상태/준비 안내·완료/재도전 |
| 같은 폴더 `SealPreview.uxml`, `SealPreview.uss`, `SealPreviewText.json` | UI 구조·스타일·문구·키 설정 |
| 같은 폴더 `challenge.json` | C 전용 TEST 정의. 원본 CODE-083 정의는 미수정 |
| 같은 폴더 `SealPreviewPlayVerify.cs` | 실제 Play의 합성 UI 검증과 모델/입력 추적 |
| 위 파일·폴더의 `.meta` | 신규 GUID 유지 |
| `evidence/CODE-090/Prepare.ps1`, `Run-Play.ps1`, `Open-Preview.ps1` | 격리 준비·자동 검수·실제 조작용 진입 |
| `evidence/CODE-090/PlayProject/` | 기존 모델5개·신규 검수 파일·기존 그래픽50개만 복사한 전용 Unity 프로젝트 |
| `play-final.log`, `play-result.json`, `events.txt`, `exit.json`, `final-verification.json`, `protected-before.json` | 최종 실행·결과·읽기 전용 보존/사본 해시 |
| `native-observation.md`, `interactive.log`, `manual-process.json`, `manual-close.txt` | 실제 창 선택과 OS 입력의 관찰 범위 |

저장소 루트에서 `./evidence/CODE-090/Prepare.ps1` 후 `./evidence/CODE-090/Open-Preview.ps1`을 실행한다. 별도 PlayProject가 Play Mode와 검수 창을 연다. 메뉴는 별도 프로젝트의 `Tools > Delivery > Seal C isolated preview`다. 공유 제품 프로젝트에서는 경로 보호 조건으로 실행을 거절한다.

WASD 이동·J 공격·K 회피·L 누름/놓음으로 흡수/재발송, 전장 클릭 조준, 하단 방향/행동 포인터 버튼을 제공한다. 상단에 처음부터 재도전·일시정지/재개·도전 포기가 있다. 준비 중 전투 버튼은 비활성이고 남은 초·HP/보관 유지 안내를 표시한다. 두 라운드 제압 뒤 ‘도전 완료 확인·지급 없음’을 명시 클릭한다. 반복 자동 검수는 `./evidence/CODE-090/Run-Play.ps1 -LogName play-review.log`다.

CODE-086의 입력/표시 패턴과 USS를 읽기 전용 복사해 재사용했다. B 파일의 공용화/변경은 하지 않았다. 향후 검수 창 공통 표시·입력 분리는 별도 소유권을 정해 수행할 후보이며 이번에 공유 기반을 확장하지 않았다.

## 실제 검증

Unity6000.4.7f1, 전용 PlayProject, 합성 KeyDown/KeyUp/ClickEvent를 실제 UI에 보내 모델이 진행하도록 했다. 최종 실행은 **프로세스28336·종료0·PASS**, `play-final.log`/`exit.json`이다.

| 검증 | 실제 결과·근거 |
| --- | --- |
| 실제 Play 진행 | frame1→46362, 창 업데이트46351, UI 행동22. `play-result.json` |
| 자연 피해→흡수→첫 승리 | 자연 적 공격으로 HP100→82→64, 보라 돌진의 실제 흡수 후 기본 공격으로 정예 제압. 강제 Hurt/HP 변경 없음. `events.txt` |
| 준비·HP/보관 연속성 | 첫 승리 HP64, 보관 source ID3. 준비 중 전투 입력 차단·일시정지의 시계/카운트다운 유지 확인. R2가 HP64와 같은 source ID3을 복원하고 자동 발송하지 않음 |
| 감독기·완료 | R2의 실제 재발송 HP피해24로 제압, Eligible에서 명시 UI 확인 후 TEST Completed. 자동 지급 없음 |
| 실패·재도전 | 새 판에서 무입력으로 자연 공격을 받아 HP0/Failed. 새 runId·R1·HP100·빈 보관·완료 없음으로 재시작한 뒤 두 라운드를 실제 기본 공격으로 다시 완료 |
| 최종 집계 | 두 판 완료, 자연 실패1회, 기본 HP피해 합계48·재발송 HP피해24. `play-result.json` |
| 실제 OS 입력/화면 | Computer Use에서 전용 PlayProject 창과 C utility만 선택. 재도전 클릭+실제 `j`로 첫 적을 제압하고 HP100·준비1.5초·전투 버튼 비활성 표시, 이후 같은 전장의2/2 감독기 라운드를 관찰. `native-observation.md`와 CUA 출력 |
| 읽기 전용 보존 | 기존 모델5개와 B 검수 파일/메타14개 SHA256이 작업 전과 일치. 모델/신규 프리뷰의 최종 검증 사본도 일치. `final-verification.json` |
| 제품 난도·사람 수동 완주·모바일/실기기·제품 카메라·저장/지급·APK | **미검증/미연결** |

자동 완주·흡수/보관/재발송·실패·재도전은 **실제 Play의 합성 UI 이벤트** 검사다. Computer Use는 에이전트가 실제 포인터/키로 일부 흐름을 확인한 별도 검사이며 사람 플레이테스터가 참여하지 않았다. R2에서 보낸 후속 native `j`는 이미 돌진해 멀어진 적에게 빗나갔다. OS 입력만으로 전체 완주나 흡수를 검증했다고 보고하지 않는다. CUA 화면은 도구 출력에서 확인했으며 로컬 PNG를 주장하지 않는다.

## TEST 조건·표시 한계

- CODE-083의 기존 공격/애니메이션 정의를 사용하되 C 검수 데이터만 R1 적HP12·R2 적HP24·가드0·AI 대기2.5초·근접 시작으로 구성했다. 시작 HP100, 준비3초, 보상 계약은 기존 TEST/no-product/수량0이다. 원본72/96 정예/감독기 난도 완주가 아니다.
- 실제 모델은 라운드별 새 Run을 만들고 HP/미사용 보관을 유지한다. 위 검증에서 봉투 상세 source ID와 R2 entry를 대조했다. UI가 임의로 HP나 완료를 보정하지 않는다.
- 평면 검수 표시이며 기존 그림과 기본/흡수 프레임·간단 예고/탄 표시만 제공한다. 제품60도 카메라·정확한 돌진 사선/충격파 표시·피격/완료 연출·음향·최신 회수봉 도달/접촉은 확인하지 않았다. 멀리 이동한 적의 이름표가 전장 가장자리에서 잘릴 수 있다.
- 창 포커스 손실/라운드 전환에서 입력을 비우고, 포기·창 닫기·Play 종료에서 세션을 정리한다. 저장/진행 원장은 호출하지 않는다. `TryConfirm`은 기존 모델의 메모리 TEST 완료이며 제품 영수증이 아니다.

## 오류 수정·AI 수행

- Codex가 신규 창/TEST 데이터·검증기·스크립트·기록을 작성하고 실행했다. 세부 모델 식별자는 미확인이다. 사용자의 판단 이유와 사람 플레이 결과는 추정하지 않았다. UI Toolkit·Unity CLI·Computer Use의 기존 검수 절차를 적용했다.
- 첫 두 실행은 흡수 전에 자연 사망해 종료1이었다. 두 번째 추적에서 흡수 후보가 있었지만 합성 키 입력 전후 UI 행동 수가0→0인 것을 확인했다. 합성 이벤트 대상을 프리뷰 root로 명시하고 시작 버튼을 거쳐 전장에 포커스를 주도록 수정했다. 원본 전투/C 모델은 변경하지 않았다. `play-v1.log`, `play-v2.log`, `failure-v1.txt`, `failure-v2.txt`, `events-v2.txt`, `verify-before-diagnostic.cs.txt` 보존. 수정 후 `play-v3.log` 통과, 최종에도 동일 조건 통과.
- native 화면 확인에서 R2 그림이 CODE-083 시험 정의의 순찰기 참조로 남은 것을 발견했다. C 전용 데이터의 R2 sprite/scale/name을 기존 WarehouseSupervisor 리소스로 수정했다. 최종 Play는 R2마다 `warehouse-supervisor-idle` 로드와 모델 실행을 확인했다. 수정 후 그림을 Computer Use로 다시 눈검수한 것은 아니다.
- 전용 GUI 종료 전 명령줄 경로 검사가 슬래시 차이로 불일치해 아무 프로세스도 종료하지 않았고, 이어 중복 실행이 프로젝트 잠금으로 종료1이었다(`play-project-lock.log`, `exit-project-lock.json`). 경로 구분자를 정규화해 **직접 연 프로세스1784의 CODE-090 프로젝트 일치만 확인 후 종료**했다. 그 뒤 최종 프로세스28336이 통과했다. 공유 Editor는 선택/종료하지 않았다.
- CLI 업데이트 조회는 CDN DNS 실패였다. 지정된 설치 Editor를 사용했다. 최종 로그의 기존 Unity Search 초기화 `ArgumentOutOfRangeException`, 최소 모듈의 Animation/AudioListener 삭제 경고와 종료 JobTempAlloc 경고는 별도 남아 있다. 신규 코드 컴파일·Play 조건·종료0을 확인했으나 Editor 전체 무오류로 보고하지 않는다.

## 통합 요청·다음 우선순위

이번 결과는 독립 개발 검수 창으로 인수 요청한다. GAME/TASKS·다른 작업 문서의 변경/상태 판정은 통합 담당에게 남긴다. 정식 난도와 배치·정확한 예고/카메라·최신 회수봉/터치·실제 제품 진입·완료 연출/저장·보상 원장 연결은 별도 카드가 필요하다. TEST 정의/완료 버튼을 제품 지급으로 연결하지 않는다.
