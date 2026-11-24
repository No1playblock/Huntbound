# CODE-083 1등급 C 두 라운드 연속전 시제품

## 결과와 반환

전투시스템 Codex, 2026-11-20 KST. 기준 `D:/StealTheMove`, develop `587bd3e` 위 기존 미커밋 작업본. [CODE-083 카드](../tasks/CODE-083.md)와 [DES-065](DES-065.md)를 따라 독립 C# 시제품을 작성했다. 요청 상태: **통합 대기**, 담당 신규 파일 작성권 반환.

기존 `DeliveryRun`의 실제 결과를 읽는 TEST 전용 연속전이다. 정예 순찰기→감독기 두 라운드, 동일 전장, HP/미사용 보관 공격 유지, 준비시간, 실행 중 동작 정리, 최종 명시 완료1회를 제공한다. 지역/문 이동 세션·UI·제품 해금/지급/장착·사용자 저장·씬은 연결하지 않았다. 기존 제품 파일과 CODE-080/081/082는 수정하지 않았다. 공유 에디터·제품 게임 플레이·APK는 실행하지 않았다.

## 신규 파일

| 파일 | 역할 |
| --- | --- |
| `Huntbound/Assets/Scripts/Delivery/SealChallenge/DeliverySealChallenge.cs` 및 신규 파일/폴더 메타 | TEST 정의·라운드 토큰·독립 세션·최종 완료 결과. 제품 저장/Resource 로더/정산 API 없음 |
| `Huntbound/Assets/Editor/Delivery/DeliverySealChallengeVerify.cs` 및 메타 | 격리 batch 전용46검사. 전용 프로젝트 경로/증거 경로 외 실행 거절 |
| `evidence/CODE-083/test-definition.json` | TEST 수치·전체 두 Run 설정·준비시간·무제품보상 계약. 제품 Resources에 등록하지 않음 |
| `evidence/CODE-083/RulesProject/` | 원본 모델4개 복사본+신규2소스와 JSON 직렬화 모듈만 둔 별도 검사 프로젝트 |
| 이 인계서 | 결과/검증/한계/다음 연결 |

현재 TEST 정의는 ID `TEST-SEAL-C-V1`, 준비3초, R1 HP72/가드24·회수/첫 대기1.6초, R2 HP96/가드24·회수/첫 대기1.8초다. R2는 기존 `supervisor-pulse`/`supervisor-dash` 정의를 포함한다. 시제품은 같은 Config의 enemyRest를 첫 대기와 반복 회수에 사용하므로 DES-065의 별도 첫 대기/반복 회수 세분화는 후속이다. 렘 초기HP100·빈 보관, 전장/시작점/공격 데이터는 TEST JSON에 있다. 실제 모델 호출은 기존 Run을 사용하며 적 AI/피해/흡수 로직을 복제하지 않았다.

## 동작과 공개 경계

`new DeliverySealChallenge(definition)`은 정의를 방어 복사하고 TEST 마커·정확히2라운드·서로 다른 라운드ID·같은 최대HP·유효 준비시간·`TEST-NO-PRODUCT-REWARD`/수량0을 검사한다. 제품용 보상 수량을 넣으면 거절한다.

- `Token`은 RunId/라운드 번호다. `Command`, `ReleaseSpecial`, `Tick`, `TryResolve`, `TryConfirm`은 현재 토큰만 받는다. UI가 아닌 신뢰된 어댑터 경계이며 외부 사용자는 공개 `Battle`을 관찰용으로 사용해야 한다.
- `Command`는 현재 모델 시각의 기존 Run 입력을 사용한다. 실제 Down에 해당하는 Special은 Run의 held 계약을 사용하고 Up은 `ReleaseSpecial`로 전달한다. 준비 중 입력은 예약하지 않는다.
- `TryResolve(token, source, result)`는 현재 Run 참조·그 Run의 Result 참조·실제 Won·적전멸·생존을 검사한다. 외부에서 승리 bool/남은적 수를 넘겨 완료시키지 않는다. 다른 Run/옛 라운드/중복 결과는 거절한다. HP0/실패 결과는 최종 자격이 아니다.
- R1은 결과의 HP/StoredAttack 스냅샷을 채택하고 기존 Run을 닫아 동작/탄/사건을 제거한 뒤 Preparing으로 간다. 최종 완료 자격과 지급은 없다. 준비 중 Tick0은 정지한다. 준비 종료에 새 Run을 만들고 설정의 시작 위치로 복귀하되 HP/보관만 복원한다. 이전 Down·콤보·무적/진행동작은 새 Run으로 넘어가지 않는다.
- 준비와 전투는 세션 모델시간을 공유한다. 회피 재사용 시각은 세션에 보존하므로 새 Run 생성이 무료 회피권을 만들지 않는다. 준비 중 지난 모델시간만 대기를 줄인다. 남은 Tick이 라운드를 넘으면 이동은0으로 바꿔 이전 입력이 새 전투를 움직이지 않게 한다. UI가 일시정지하면 Tick0 또는 호출 중지로 처리한다.
- R2 실제 승리는 Eligible만 만든다. `TryConfirm` 한 번이 메모리 TEST 완료 결과를 만들고 이후 확인은 거절한다. 제품 영수증·재화·아이템 생성은 없다. `Completion.TestOnly`로 구분한다.
- `Restart`는 새 Guid·R1·최대HP·빈봉투·초기입력/완료기록으로 시작한다. `Close`는 실행/보관을 정리하고 미완료 출정을 종료한다. 실패/중도포기는 완료로 바뀌지 않는다.

## 실제 검증

Unity6000.4.7f1 **별도 규칙 프로젝트**, `-batchmode -nographics`, `DeliverySealChallengeVerify.Run`으로 실행했다. 공유 Editor/MCP·씬·게임 UI·사용자 진행 저장은 사용하지 않았다. 프로젝트 경로는 `evidence/CODE-083/RulesProject`이며 검증기에도 이 batch 경로 보호 조건이 있다.

| 실행 | 결과/근거 |
| --- | --- |
| 최초 제한 환경 실행 | 라이선스 초기화 대기, 검사 진입 없음. `first-run.log`. 전용 프로세스만 확인해 정리 |
| 초기 최소 프로젝트 컴파일 | JSON 모듈 누락·현행 Run에 없는 held setter 호출로 종료1. `compile-before-fix.log`, 수정 전 신규 소스 사본 |
| 모듈/API 보완 후 | **43 PASS·종료0**, `rules-after-compile-fix.log` |
| 격리 경로 보호·감독기 참조·실제 옛 결과 거절 | **45 PASS·종료0**, `rules-45.log` |
| 같은 전장 범위·유효 종결 상태 보완 후 최종 | **46 PASS·종료0**, [최종 로그](../../evidence/CODE-083/rules-final.log)·[결과](../../evidence/CODE-083/result.txt)·[종료 기록](../../evidence/CODE-083/verification-exits.txt) |

최종46검사는 실제 Run의 입력/기본 피해로 승리·실제 보라 돌진 흡수·R1 HP83/한 통 보관 유지·방어 복사·준비/입력잠금·새 Run 사건/동작 정리·보관 발송의 최종 승리·최종 명시 완료1회·대기중회피/시간정지·실제 Hurt 실패·재시작·옛 토큰/결과 거절·무효 정의를 포함한다. 최종 HP0/적0 동시 상태는 별도 fixture다.

**검사 조건의 한계:** 상태 경계를 빠르게 재현하려고 Fixture에서 적HP12/가드0·AI 대기1000초·근접 시작으로 조정한다. 피해/승리 자체는 기존 Run의 실제 Attack/Tick/Special로 처리하고 HP를 강제로0으로 만들어 승리를 만들지 않는다. 플레이어 피해17/100은 Hurt API로 주입한다. 마지막 HP0/적0 검사는 실패 우선 경계만 보기 위해 적HP0을 명시 설정한 fixture로 구분한다. TEST 기본72/96 전체 난도의 자연 AI 완주·실제 밸런스·3라운드·두 공략을 모두 검증한 것이 아니다.

기존 모델4개와 신규 소스2개의 원본/격리본 해시는 [원본 보존](../../evidence/CODE-083/protected-models-final.json)·[검증 소스](../../evidence/CODE-083/verified-files.json)에 있다. 원본4개가 시작/종료 시 일치했고 제품 모델을 수정하지 않았다. 신규 메타 GUID는 유지한다.

## 오류 수정과 AI 수행

초기 컴파일 실패의 원인은 최소 Packages에 `com.unity.modules.jsonserialize`가 빠진 것과 시제품의 `SetSpecialHeld` 오인이다. 격리 Packages만 JSON 모듈을 추가하고 신규 세션/검증기를 현행 `ReleaseSpecial`로 수정했다. 제품 패키지/Run은 변경하지 않았다. 동일 규칙 실행에서43건이 통과했고, 이후 경로 보호·결과/전장 경계를 보완한 최종46건이 통과했다. CLI 최신 버전 조회는 네트워크 DNS 실패였으며 프로젝트 지정 Unity 버전을 직접 사용했다.

AI Codex가 시제품·TEST 데이터·검증/기록을 작성하고 실행했다. 실제 모델/규칙 검증과 사용자 플레이·승인·제품 보상 성공을 구분한다. 사용자/통합 지시는 독립 시제품·모델 재사용·HP/보관·중간0/최종명시 완료이며 공개 API/토큰/무제품보상 마커는 AI 구현 선택이다. 모델 세부명은 미확인이다.

## 통합과 다음 작업

통합은 신규 세션과 Inspector/Resource 미연결 상태를 인수하고 `통합 대기`로 판정한다. 현재 프로젝트에 자동 시작·메뉴·제품 진입을 등록하지 않았다. 다음 카드는 실제 전장 렌더링/라운드 안내·마지막 피격 표시 뒤 다음 조작 개방·버튼 Up/포인터 정리·실시간 감속 시계와의 연결, DES-063의 유효 출정/정산을 분리 배정해야 한다. 시제품의 `TryConfirm`을 제품 지급 API로 사용하면 안 된다.

제품 해금/지급/저장 내구성·최종 영수증 재조회·일시정지 UI·실시간 전투/실제 준비 연출·자연 AI 난도·회수봉 최신 아트 접점·카메라/가림·Android/터치·APK는 미검증이다. 자격은 모델 종결 때 잡고 연출이 끝나면 확인을 여는 UI 단계는 아직 없다. 기존 소유·재료를 읽거나 쓰지 않으므로 보존을 제품 저장 실행으로 증명했다고 보고하지 않는다. GAME/TASKS·다른 카드/인계의 갱신은 통합 담당에게 남긴다.


