# CODE-028 제방 창고 출정·방 관리자

## 결과

2026-11-18 KST, 코딩 담당 Codex 작성. `D:/StealTheMove`, `develop`, 기준 `587bd3e` 위 기존 변경을 보존했다. [작업 카드](../tasks/CODE-028.md)의 신규 데이터·규칙·검사 구현을 마쳐 **통합 대기**를 요청한다. AGENTS, GAME/TASKS, 코딩/RPG 코딩 지침, AI_VERIFICATION_GUIDE, DES-051 최신 확정 절·콘텐츠 전달표와 CODE-027 인계를 읽었다.

사용자 확정인 **패배 후 입구에서 새 출정**과 살아 있는 출정의 HP·보관·방 진행 이월을 적용했다. 보급30%, 보스HP120/가드48은 통합의 초기 검수값으로 데이터에 넣었다. 소수 처리 미결값은 코드 담당 구현 선택으로 `floor`를 명시했다. AI가 규칙·데이터·검사 및 격리 실행을 수행했으며 사용자 플레이 결과나 판단 이유는 추정하지 않았다. 테스트는 독립 코딩 하위 담당에게 신규 파일로 배정했다.

## 변경 파일과 범위

| 신규 파일(Huntbound/Assets 기준) | 구현한 내용 |
| --- | --- |
| `Scripts/Delivery/DeliveryRegionDefinition.cs` + `.meta` | 지역/방/양방향 문 정의, JSON 로드·검증. ID·좌표 중복, 참조, 문 방향/직교 인접, 반대편 내부 앵커, 고립/순환 잠금, 보스 조건, 비유한 수치 등을 거절한다. |
| `Scripts/Delivery/DeliveryRegionRun.cs` + `.meta` | 출정 ID·방 진입 토큰, 방문/제압/발견/보급 상태, 2단계 문 전이, HP/보관 방어 복사, 조우 생성 자격, 보급 1회, 패배·새 출정, 지역 완료 자격과 읽기 전용 지도 snapshot. |
| `Resources/Delivery/WarehouseRegion.json` + `.meta` | WH_9방·D01~D09 9문, 북/남 경로, 검수실 보스 문 조건, 방별 조우 계약 ID/적 수, 로컬 앵커·입구·방 경계와 공급/보스 검수값. |
| `Editor/Delivery/DeliveryRegionVerify.cs` + `.meta` | 독립 정의 검증·18방향·양 갈래·전이·보급·보관·패배·재시작 검사. |

**기존 DeliveryRun·DeliveryView·FirstRoom·HuntView·씬·아트·Play Mode 검사 및 공유 GAME/TASKS는 수정하지 않았다.** 에디터 연결도 조작하지 않았다. 조우 ID는 후속 어댑터 연결용 계약이다. 원거리 적/보스 패턴·실제 배치·화면을 생성하지 않았다.

## 현재 동작과 데이터

- 새 출정은 새 Guid, WH_ENTRY 방문, HP=호출자가 넘긴 최대 HP, 빈 보관으로 시작한다. 격자 입구는 **(-1,0)**, 최초 플레이어 위치는 방 로컬 **(-3,0)**이며 서로 다른 좌표계다. arena=(6,4), 동/서 도착 앵커=(±5,0), 북/남=(0,±3), 도착 시선은 안쪽이다. 고정값은 JSON에 있다.
- 실제 연결은 명시한 9문뿐이다. 인접한 FORK–INSPECT는 벽이며, 양쪽 경로에서 INSPECT를 제압하면 BOSS와 D09를 함께 공개·개방한다. 첫 방문만으로 보스가 공개되지 않는다.
- 전투 방 최초 입장에만 `RequiresEncounter=true`, 조우 ID/적 수를 반환한다. 전투 중 출구는 잠기고, 남은 적0 보고를 한 번 수락하면 제압을 확정한다. 재방문에는 적 생성 자격을 주지 않는다. 실제 생존 적 수의 진위는 후속 전투 어댑터가 보장해야 한다.
- 살아 있는 전이에서 HP·미사용 보관·방/보급 상태를 유지한다. 보관 입력과 출력 모두 재발송 DTO를 복사해 외부 수정으로 내부 수치가 바뀌지 않는다.
- 보급은 명시적 사용으로 `floor(maxHP × supplyFraction)`만큼, 최대 HP까지 회복한다. 만피 또는 계산 회복량0이면 권리·요청을 소비하지 않는다. 예: 최대103이면 회복30, 현재99면 실제4만 회복하고 사용 처리한다. 새 출정에서 사용 권리는 초기화한다. 바닥값0인 매우 작은 최대HP에도 최소1을 임의로 지급하지 않는다.
- HP0 보고는 Failed로 종료한다. 이후 전이/전투/승리/보급 콜백은 거절한다. RestartNewRun은 입구·HP·보관·방문/제압/발견·보급·생성 수·보스 숨김을 초기화한다. 종료된 출정의 토큰은 새 출정에 적용할 수 없다.
- 보스 제압은 `CompletionEligible`만 만든다. 별도의 `TryCompleteRegion`이 한 번 성공하면 Completed가 된다. 영구 보상·인벤토리·저장·영수증 지급은 구현하지 않았다.

## 실제 검증

Unity **6000.4.7f1**, 격리 프로젝트 `evidence/CODE-028/Huntbound`에서 실행했다. 공유 원본을 에디터로 열지 않았다. 통합의 기존 파일 편집과 충돌하지 않도록 **검증된 CODE-027 격리 프로젝트의 Assets/Packages/ProjectSettings/Library를 기준으로 복사하고 이번 신규 8파일만 추가**했다. 따라서 이후 진행 중인 통합 아트/화면 변경에 대한 검증으로 확대 해석하지 않는다.

명령: Unity `-batchmode -nographics -quit -projectPath D:/StealTheMove/evidence/CODE-028/Huntbound -executeMethod DeliveryRegionVerify.Run -logFile D:/StealTheMove/evidence/CODE-028/region-rules.log`.

**종료 코드0, DELIVERY REGION VERIFY 202 PASS.** [실행 로그](../../evidence/CODE-028/region-rules.log), [검증 파일 SHA-256](../../evidence/CODE-028/verified-files.json), [하위 검사 기록](../../evidence/CODE-028/tests-notes.txt).

| 검증 | 실제 확인 결과 |
| --- | --- |
| 정의/그래프 | 9방·9문, 18방향의 벽·도착 앵커·시선과 데이터 fixture 일치. 참조/좌표/방향/수치/게이트 오류 및 고립 그래프 거절. FORK–INSPECT 문 없음. |
| 양 갈래/발견 | 북쪽→보급→검수실→보스와 남쪽 단독→검수실→보스 도달. 제압 전 보스/간선 숨김, 제압 뒤 공개·개방. 이전 snapshot은 이후 상태 변경으로 변하지 않음. |
| 전이 원자성 | 잘못된 문·멀리서 입력·NaN·빈 request 거절. 준비 중 원래 방 유지, 취소 시 방문/HP 유지, 중복 commit/cancel·요청 replay·이전 진입/출정 토큰 거절. 트리거 이탈 latch 확인. |
| 조우/완료 | 살아 있는 적1기/음수 보고는 제압 불가, 적0 제압 한 번, 제압 방 재방문 생성0. 보스 입장으로 완료 불가, 제압과 최종 완료 분리·한 번 확정. |
| HP/보관/보급/패배 | 실제 CODE-027 흡수로 만든 보관 기술을 이월하고 방어 복사 확인. 최대103의30% 내림/상한, 만피 미소비·중복 차단. 실패 후 늦은 승리 거절, 새 Guid/입구/초기 HP/빈 보관/모든 진행 초기화. |

신규 8파일의 원본과 검증 복사본 해시가 일치함을 확인했다. diff 공백 검사 통과. 이번 실행에서 컴파일 오류·검사 실패는 없었다. 구체 버그를 수정했다고 꾸미지 않는다. 새 규칙은 첫 실행202건 통과다. CODE-027의474/90은 이전 회차 근거이며 이번에 반복 실행하지 않았다.

## 통합 연결 순서와 API

1. `DeliveryRegionDefinition.Load()` 후 `new DeliveryRegionRun(definition, actualMaxHealth)`로 출정 상태를 만든다. 초기 위치/시선은 `ArrivalPosition/ArrivalFacing`이다. 방 ID와 로컬 좌표를 혼용하지 않는다.
2. 이동 어댑터는 현재 `CurrentToken`과 실제 플레이어 지면 위치로 `TryBeginDoor(token, doorId, position, uniqueRequestId, out entry)`를 호출한다. 이때는 예약만 하며 방 상태를 바꾸지 않는다. 목적지 리소스/어댑터를 준비한 뒤 `TryCommitDoor(entry)`가 성공한 경우에만 화면·전투 인스턴스를 교체한다. 준비 실패는 `TryCancelDoor(entry)`다. 취소한 request는 새 의도 입력에 새 ID로 재시도한다.
3. commit 직후 기존 공격·예약 입력·포인터 캡처를 폐기하고 새 `entry.Token`으로 콜백을 묶는다. 도착 앵커를 적용하고 실제 위치가 트리거 밖임을 관찰하면 `ReleaseDoorLatch(token, position)`을 호출한다. 단순히 이전 문 트리거 이벤트가 반복됐다고 자동 왕복시키지 않는다.
4. `entry.RequiresEncounter`일 때만 조우를 생성한다. 실제 전투의 HP·미사용 보관은 `TryUpdateCombat(token, hp, stored)`로 보고한다. HP0은 즉시 실패다. 승리는 검증한 잔여 적0으로 `TryCompleteEncounter(token, 0)`를 호출한다. 종료·이전 방의 토큰은 재사용하지 않는다.
5. UI는 `RoomState`와 `MapSnapshot().Rooms/Doors`를 읽는다. snapshot에는 발견된 방/허용된 간선만 있고, Door.Open은 잠김과 구별된다. 지도 렌더러/버튼은 아직 연결하지 않았다. 보급은 TryUseSupply, 보스 제압 후 최종 완료 버튼은 TryCompleteRegion, 실패 재시작은 RestartNewRun으로 연결한다.

## 후속 연결에서 먼저 해결할 경계

**기존 전투는 아직 지역 carry를 직접 복원할 API가 없다.** DeliveryRun의 Health/StoredAttack은 private setter이고 Restart는 기본 HP·빈 보관으로 시작한다. 또한 `DeliveryRun.End`는 **Won에서도 StoredAttack을 비운다**. 지역 관리자 자체의 이월은 검증했지만 기존 전투의 Won 이후 null을 무조건 TryUpdateCombat에 넘기면 미사용 보관을 잃는다. 후속 전투 어댑터 카드에서 다음을 함께 배정해야 한다.

- 지역용 전투 시작 시 HP·보관 snapshot을 주입하는 검증된 복원 API.
- 방 승리 시 미사용 보관을 지우기 전 결과를 원자적으로 전달하는 경계 또는 지역 전투의 Won 보관 정책. 프레임 직전 UI 캐시로 소비 여부를 추측하지 않는다.
- 완료된 첫 방·문 전이에서 원본 DeliveryRun의 진행 중 기술/입력 정리를 적용하고, 새 token을 가진 실제 조우 상태와 지도/문을 같은 commit에 연결하는 어댑터.

이 문제를 수정하려고 배정 밖 DeliveryRun·DeliveryView를 편집하지 않았다. 지역 JSON의 encounterId는 후속 조우 데이터 연결용이며, CODE-027의 dash만으로 아직 원거리/보스 충격파를 구현한 것은 아니다. 통합은 연결 카드에서 조우 정의와 실제 적 목록/문 충돌/화면 배치/위험 표시를 배정해야 한다.

미검증: 실제 씬 출입문·전투 어댑터·미니맵 렌더링·보급 버튼·보스 플레이·실기기 터치·영구 저장·대상 플랫폼 빌드. APK 추출/배포·자동화 변경 없음. 다음 우선순위는 **실제 지역 전투의 HP/보관 전달 경계를 먼저 연결한 뒤 LOWER 2기 제압→왕복 재생성0→보관 유지→패배 새 출정**을 플레이 검수하는 것이다. GAME/TASKS 갱신과 최종 완료 판정은 통합 담당에게 요청한다.
