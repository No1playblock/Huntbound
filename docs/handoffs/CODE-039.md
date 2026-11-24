# CODE-039 원본 타이틀 진입 회귀 검사 갱신

## 결과

- 요청 상태: **통합 대기**, 검사 파일 소유권 반환. 코딩 대화, 2026-11-19 KST.
- 기준: `D:/StealTheMove`, develop / `587bd3eccf48a95ee826664cc9880160c06860ba`의 기존 미커밋 작업본과 CODE-038 통합 이후 데이터. 다른 작업자의 변경은 보존했다.
- CODE-039 카드에 따라 원본 `Huntbound/Assets/Editor/Delivery/DeliveryPlayVerify.cs`의 `VerifyLemTitle`만 갱신했다. 게임 코드·JSON·기존 메타·공유 씬/에디터·GAME/TASKS·다른 인계서는 수정하지 않았다.

## 재현과 수정

1. 현재 Assets/Packages/ProjectSettings를 `evidence/CODE-039/Huntbound`로 복사했다. 원본 검사 수정 전 사본은 `before/DeliveryPlayVerify.cs`다. 이전 작업의 격리 테스트 보정본은 사용하지 않았다.
2. 최신 타이틀에는 첫 배달과 DeliveryEntry의 두 진입이 있어 버튼이 세 개다. 원본은 `buttons.Count == 2`와 warehouseStart 하나를 검사해 최초 타이틀 검사에서 `PLAY FAIL Lem title preserves the first delivery and a separate warehouse verification entry without legacy hub routes.`로 실패했다. 제품 동작 오류가 아니라 이전 검사 계약의 누락이다.
3. 고정 개수를 `1 + DeliveryEntryDefinition.Load().entries.Length`로 바꾸고 전체 버튼 수를 제한했다. 첫 배달 ID는 정확히 한 개·첫 위치·설정 문구 일치를 검사한다. 각 데이터 진입은 buttonName으로 전체 목록을 찾아 정확히 한 개와 label 일치를 검사한다. 따라서 단일 Q 조회가 놓칠 수 있는 같은 ID 중복과 누락·잘못된 문구·예상 밖 버튼을 거절한다. 폐기된 deliveryStart 부재와 기존 제목/부제·옛 전투 비활성 검사도 유지했다.

## 실제 실행 결과

Unity 6000.4.7f1의 위 격리 프로젝트에 `-batchmode -force-d3d11 -executeMethod DeliveryPlayVerify.Run`을 실행했다. 증거 경로는 각 실행에 `DELIVERY_PLAY_EVIDENCE=D:/StealTheMove/evidence/CODE-039/before-play` 또는 `after-play`로 지정했다. 숨김 별도 프로세스만 실행했고 공유 에디터/MCP는 조작하지 않았다.

| 조건 | 실제 결과 | 증거 |
|---|---|---|
| 수정 전 원본 + 최신 데이터 | 최초 타이틀 검사 실패, 프로세스 exit1 | `evidence/CODE-039/before-play.log` |
| 수정 후 원본 전체 Play 검사 + 같은 데이터 | **121 PASS, exit0** | `evidence/CODE-039/after-play.log`, `after-play/` |
| 검증 파일/메타·핵심 제품 소스·진입 데이터 원본과 격리본 비교 | 7파일 SHA256 일치 | `evidence/CODE-039/verified-files.json` |

종료 코드는 `verification-exits.txt`, 변경은 `changes.patch`에 남겼다. 이전 전체112검사에서 타이틀 검사 1개를 4개로 나눠 세 호출 지점에서 9개가 늘었다. 전체 첫 배달 공격·흡수·재발송·재시작·완료·타이틀 복귀 검사를 건너뛰지 않았다. 이 기존 하네스에는 적 위치/시간 등 명시적인 fixture 설정과 합성 UI 콜백이 포함되므로 사람 손 조작 완주를 뜻하지 않는다.

두 화면비의 타이틀 패널 내/비중첩 검증은 카드에서 허용한 CODE-038의 `main.log`, `main/title-settled-16x9.png`, `main/title-settled-20x9.png`를 기준으로 한다. 이번 작업에서 해당 본선 전용 검사나 전체 격자 경로를 다시 실행하지 않았다. 새 캡처를 전부 열어 시각 검수했다고 주장하지 않는다.

Unity 시작 시 Search 인덱서의 `ArgumentOutOfRangeException` 진단이 로그에 남았다. 스택은 UnityEditor.Search.SearchDatabase/IndexationOnStartup이며, 전용 검사는 이후 끝까지 수행해 exit0이었다. 콘솔 무오류를 주장하지 않는다. Android·APK·물리 터치·모든 화면비·저장/영구 보상은 이번 검증 범위 밖이다.

## AI 작업과 판단, 통합 요청

기획·통합이 기존 검사 갱신과 수정 전후 재실행을 CODE-039로 배정했다. AI Codex(정확한 모델명 미확인)가 재현·검사 코드 작성·실행·인계를 수행했다. 사용자 체감 승인이나 사용자가 말하지 않은 채택 이유는 추정하지 않았다. AI_VERIFICATION_GUIDE와 코딩 지침을 읽고 전후 로그를 보존했다.

통합은 원본 Editor 검사 변경을 인수하고 TASKS 완료를 판정하면 된다. 추가 제품 연결은 필요 없다. 향후 DeliveryEntry에 진입을 추가하면 개수를 다시 하드코딩하지 않고 데이터 항목과 실제 타이틀이 일치해야 한다. 다음 우선순위는 통합의 최신 검수판 사용자 확인과 별도 카드의 제품 진입/영구 보상 경계다.
