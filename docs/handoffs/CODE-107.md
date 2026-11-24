# CODE-107 B 반송품 회수 제품 플레이 준비 인계

## 결과와 상태

2026-11-20 KST, 성장구현 Codex. **통합 대기 요청**이다. 기존 `RecoveryProductSession`/`RecoveryProductContent`·설정을 인수해 보존하고, 격리 Unity6000.4.7f1에서 안전·위험 경로·보급·실제 전투·자연 패배·새 출정·완료 자격 및 CODE-105 바인딩을 검증했다. 최종 실행 **98검사 통과·PNG10장·종료0**이다. 정식 B 메뉴/공유 View/저장/장비 지급이 연결된 결과로 보고하지 않는다.

위치는 `D:/StealTheMove`, develop/587bd3e 위 기존 작업본이다. AGENTS·GAME/TASKS·CODE-107 카드·코딩/RPG 지침·AI_VERIFICATION_GUIDE와 CODE-086/095/104/105/106을 대조했다. 이번 작성은 `evidence/CODE-107/`와 이 인계에 한정한다. 제품 B 소스·설정·meta를 수정하지 않았다. 공유 Editor·실사용 저장·씬/패키지 설정·APK는 조작하지 않았다.

## 변경 파일과 보존

| 경로 | 실제 작업 |
| --- | --- |
| `evidence/CODE-107/TemporaryRecoveryView.cs` | 기존 준비본을 보존한 뒤 입력 필드 오류와 전투/비전투 상태 전환 표시 캐시 수정. 정식 View로 등록하지 않음 |
| `evidence/CODE-107/Code107Play.cs` | 격리 Play 검수기와 CODE-105 제품 B 세션 바인딩 예시. 지급은 검수 전용 메모리 원장 |
| `evidence/CODE-107/Prepare-Clone.ps1` | 전체 제품 사본과 임시 View 훅 생성. 사본에서만 MCP 연결 패키지 제외 |
| `evidence/CODE-107/Run-Unity.ps1` | 숨김 batch D3D11/worker2, 명시 전용 증거/프로필 경로 |
| `evidence/CODE-107/before/` | 인수 시 Product C# 2개와 임시 View 원본 보존 |
| `evidence/CODE-107/fixtures/` | 실제 CODE-104 완료 파일 복사와 CODE-105 후보 카탈로그. 원본 파일 쓰기 없음 |
| `evidence/CODE-107/source-before.json`, `source-audit.json`, `fixture-provenance.json` | 제품 기준875파일, B 관련36파일 불변, 실제 게이트 검수 자료 출처/해시 |
| `evidence/CODE-107/play-verified/`와 `.log`/`-exit.json` | 최종 결과/검사명/후보 정산 스냅샷/그림/전용 복사 저장 |

제품의 `RecoveryExpedition` 관련36파일은 시작/종료 해시 차이0이다. 작업 중 공용 `DeliveryView.cs`, `ChapterDispatchScreen.cs`, `RedeliveryActivitySettlement.cs`, `ChapterDispatchUI/Screen.uxml`의 동시 변경을 관찰해 감사 파일에 남겼다. 이 담당은 해당 제품 파일을 쓰지 않았으며 되돌리지 않았다. 그러므로 최종 격리 사본을 그 이후 공유 결합본 전체의 검증으로 표현하지 않는다.

## 실제 1-3 기록과 CODE-105 경계

- 잠김 검수는 CODE-104 `final-qa/evidence/CODE-104/seed/chapter.json`의 실제1-2 기록을 읽었다. B factory 입장 거절을 확인했다.
- 개방 검수는 같은 검수의 **`checkpoint13/chapter.json`**을 복사해 사용했다. 해당 파일의 실제 이벤트는1-2/1-3뿐이며1-4 이후 기록은 없다. 같은 profile의 기존 첫 배달 기록과 합쳐 `RecoveryProductSession.CanEnter()`와 CODE-105 `ChapterActivityGateSource`가 B 자격을 확인했다. 새1-3 완료를 이 회차에 전투로 만들었다고 보고하지 않는다.
- `REM_B_T1`, `REM_B_T1_EXECUTION`, 실제 Product content ExecutionHash를 CODE-105의 Product 후보 계약에 고정했다. TEST route/카탈로그를 제품으로 바꾸지 않았다. CODE-105 코드는 격리 사본 Editor에 복사했으며 제품에 새 정산 writer를 설치하지 않았다.
- 동일 profile/run/activity/execution/hash의 **저장된 등록**을 읽어 `AcceptRegistration()` 후에만 전투를 시작했다. 등록 없음·다른 run·변경된 실행 hash는 거절되고 잘못된 등록의 원장 쓰기0을 확인했다.
- 최종 boss 실제 Won·생존은 Eligible일 뿐이다. 완료 의사 확인과 동일 출정 확정 영수증이 있어야 Closed다. 영수증 부재는 닫기 거절, 지급 저장 응답 유실은 같은 원래 출정으로 복구했다.
- 종료 콜백은 **닫기 전 RecoveryToken을 고정**해 보관한다. Closed 뒤 새 revision의 현재 Token으로 바꿔 재조회하면 멱등 종료가 거절된다. `Code107Play.Bridge.closing`은 CODE-105 기존 예시와 같은 고정 방식이다. 정식 연결 담당은 이를 유지해야 한다.

## 최종 검증 결과

실행은 `evidence/CODE-107/Huntbound`의 전용 사본이다. 실제 Unity Play loop에서 UIDocument 버튼 callback을 호출했고, Time.timeScale=0에서 피격 시계/전투를 .01초씩 진행했다. 원래 B 적 구성·좌표·HP/가드·예고 시차와 기존 60도 카메라를 사용했다. 전투 승리를 만들기 위한 적 HP·좌표·결과 주입은 없다. 첫 배달/1-3 파일은 위 실제 검수 자료의 복사본이다. 물리 터치 입력이나 Android 검수가 아니다.

| 조건 | 실제 결과 |
| --- | --- |
| 안전 경로 | 임시 강화 없이 진행, 앞 보급30%, 일반 전투/접근 전투/감독기까지 실제4전투 승리 |
| 위험 경로 | 제시된 최대HP +20% 선택으로100→120, 위험3기 전투 뒤 보급10%, 접근 전투/감독기까지 실제4전투 승리 |
| 보급 | 현재 최대HP 기준 정수 회복·상한 적용. 사용/지나가기와 이전 토큰 재사용 거절 |
| 실제 흡수 이월 | 첫 순찰기의 실제 돌진을 흡수한 한 통을 승리 결과→선택→보급→다음 전투로 보존. 전체 원본 메타데이터 JSON 동일 |
| 이전 입력/미등록 | 오래된 선택 토큰, 이전 출정 토큰의 새 출정 공격 거절. 미등록 세션 전투 시작 거절 |
| 자연 패배 | 입력 없이 적의 실제 피해로 HP0/Failed. 봉투/임시 효과 제거, 신규 지급0 |
| Restart | 임시 화면의 새 출정 callback으로 새 run·입구·최대HP·미보관·선택 없음. 이전 출정 ID/토큰 재사용0 |
| 명시 완료/영수증 | 안전·위험 둘 다 Eligible 전 영구 지급0. 최종 명시 확인과 같은 영수증으로 Closed. 닫힌 뒤 임시 효과/봉투0 |
| 응답 유실·중복 | 위험 경로에서 메모리 원장의 실제 지급 저장 후 IOException 주입. 영수증은 저장되고 local Eligible 유지, 같은 run 재확정으로 닫힘. 이미 확정된 조회는 추가 쓰기0 |
| 원본 보존 | 기존 첫 배달/장착/정비 파일과1-3 완료 복사 파일이 전후 바이트 동일. 출처 원본에도 쓰지 않음 |

최종 메모리 원장에는 완료2·실패1·포기1의 영수증4개가 있다. **CODE-105 후보량**으로 부품6·원단4·방어구2개이며 실제 사용자 보상/확정 제품 수급량이 아니다. 이전88검사/97검사 통과 시도와 최종98검사를 합산하지 않는다. 근거는 `play-verified/result.json`·`result.txt`, `play-verified-exit.json`(PID18968/ExitCode0)이다.

## 발견·수정과 증거

1. `play-second.log`: 인수한 임시 View가 `DeliveryInput.Action/Id`를 참조해 CS1061. 실제 공개 필드 `action/id/direction`으로 수정했다. 수정 범위는 evidence의 임시 View와 사본뿐이며 이후 컴파일/Play 통과했다.
2. 임시 View는 같은 방에서 Fighting→Eligible→Closed로 바뀔 때 방 ID만 캐시해 이전 전투/보관 표시를 남길 수 있었다. 현재 RecoveryState도 바인딩 키로 비교해 비전투 Run을 갱신했다. 최종 검사에서 방 종료의 실제 보관 정보와 QA Run 표시가 같고 Closed에서 봉투0임을 확인했다.
3. 검수기 초기 종료 콜백은 닫기 후 현재 Token을 재사용해 중복 종료가 거절됐다(`play-fifth.log`). 제품 세션 오류가 아닌 검수 composition의 토큰 고정 누락이다. 위 closing token으로 수정해 같은 영수증 중복 조회 쓰기0을 통과했다.
4. 초기 준비 실패도 보존했다. `play-first`는 사본 MCP Git 패키지 rename EPERM, `play-third`는 전용 프로필의 DELIVERY_PLAY_EVIDENCE 환경값 누락, `play-fourth`는60도 float 정확 비교 실패였다. 사본 패키지 제외/명시 환경값/각도 .01도 허용 오차로 검수 도구를 바로잡았다. 제품 수치를 바꿔 통과시키지 않았다.

이미지는 이전 통과본의 `safe-eligible-16x9`, `risk-supply-20x9`, `failed-20x9`와 최종본의 `safe-closed-16x9`, `risk-combat-20x9`를 직접 열었다. 실제 경로 지도·보급 전후HP·패배 새 출정·닫힌 뒤 보관 없음이 읽혔다. 최종PNG10장 모두를 육안 확인했다고 보고하지 않는다. 임시 View에는 raw 상태/ID와 줄바꿈이 남아 있어 정식 UI 승인물이 아니다.

최종 로그에는 Unity SearchDatabase 인덱싱 ArgumentOutOfRangeException이 있으나 검수/종료를 차단하지 않았다. Console 오류0으로 보고하지 않는다.

## 통합 연결과 다음 우선순위

- 이 결과는 B Product factory/session/content의 검수다. 정식 공유 View·타이틀·원장/보상 연결은 별도 작성권 배정 후 수행한다. 임시 View의5개 삽입 패치를 제품 파일에 그대로 복사하지 않는다.
- 정식 composition은 기존 첫 배달·메인·재배달과의 동시 출정/미확정 저장 차단, 고정 CODE-105 등록과 같은 run의 종료 token/영수증 복구를 소유해야 한다. 현재 factory는 같은 프로필 완료 자격과 실행만 책임진다.
- 위험 경로의 임시 최대HP·흡수 보관은 출정 종료에 정리한다. 장비 지급/정비가 콤보 단계나 흡수 창을 임의 변경하게 만들지 않는다. 배지/신규 인물 설정은 추가하지 않았다.
- 미검증: 제품 B 메뉴와 지급 파일, 디스크 기반 B 프로세스 중단/재진입, 실기기 터치·사람 청취, 아직 플레이하지 않은 다른 접근 배치와 다른 임시 강화 조합. CODE-105 기존 저장 검사와 이번 메모리 검사를 구분한다.
- 다음 우선순위는 **타이틀의1-3 자격→실제 B 메뉴/등록→완료 영수증/실제 지급→재진입**의 작은 연결 작업을 통합 담당이 배정하는 것이다. GAME/TASKS 및 타 작업 파일을 직접 수정하지 않았다.

## AI 작업과 사용자 판단

사용자의 기본2타/배지 제거/기존 작업 보존 지시와 통합의 CODE-107 작성권을 따랐다. AI가 기존 구현을 분석하고 격리 검수·임시 View 수정·이 기록을 작성했다. 새로운 수급량·강화 효과·세계관 채택 이유를 사용자 판단으로 추정하지 않았다. 이번 작업을 위한 새 예약/OS 루프는 만들지 않았다.

후속 예약 확인: CODE-107 격리 검수와 통합 전달이 끝난 상태를 확인해, 이번 작업용 예약 b-5만 삭제했다. 자동화 도구의 삭제 완료 응답을 확인했으며 검수를 반복 실행하지 않았다.

