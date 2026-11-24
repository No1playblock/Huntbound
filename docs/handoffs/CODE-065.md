# CODE-065 첫 배달 세 전투방 세션

## 결과

- 콘텐츠제작 Codex, 2026-11-20 KST. **통합 대기 요청**. 기준 `D:/StealTheMove`, `develop` `587bd3e` 위 미커밋 작업본이다. [카드](../tasks/CODE-065.md)의 신규 세션·독립 검증기·메타와 이 인계만 작성했다.
- [CODE-063 로더](CODE-063.md)의1기→2기→보스 데이터를 사용해 첫 전투방 생성, 실제 승리 결과 뒤 이동, 두 단방향 문, HP/보관 전달, 실패 후 새 출정, 보스 제압 뒤 명시 완료를 메모리 세션으로 구현했다.
- 기존 DeliveryRun·피해 이벤트·View/HuntView·창고/중앙·타이틀·씬·성장 원장·데이터·일정 설정은 수정하지 않았다. 공유 에디터·APK 작업은 없다.

## 신규 파일

| 파일 | 역할 |
| --- | --- |
| [DeliveryBakeryTutorialSession.cs](../../Huntbound/Assets/Scripts/Delivery/DeliveryBakeryTutorialSession.cs) 및 `.meta` | 전투/이동 Run 교체와 방·출정 토큰·제압/완료 상태 |
| [DeliveryBakeryTutorialSessionVerify.cs](../../Huntbound/Assets/Editor/Delivery/DeliveryBakeryTutorialSessionVerify.cs) 및 `.meta` | 데이터/규칙 fixture 기반 독립 검증 메뉴 |
| 이 인계 | API·UI 연결 경계·실제 확인/한계 |

메타 guid: 세션 `ea1627e9d0e78d448a2e3f0d66f0ab5a`, 검증기 `b61c58d98a504ba4844f89863d5348e1`. 신규 세션 메타가 이미 존재하는 것을 확인해 보존했고 검증기 메타를 작성했다. Assets 검색에서 각 파일만 일치한다.

## 제공 상태와 API

```csharp
var session = new DeliveryBakeryTutorialSession(DeliveryBakeryTutorialLoader.Load());
var token = session.CurrentToken;
session.Command(token, DeliveryAction.Attack, inputId, session.Run.Time, aim);
session.Step(token, modelDelta, movement);
// 전투를 마치고 실제 문 트리거에 도착한 뒤:
session.TryEnterDoor(session.CurrentToken, session.NextDoor.id, requestId);
// 보스 제압 후 구조/배달 확인의 별도 입력에서:
session.TryComplete(session.CurrentToken);
```

- 생성과 `RestartNewRun()`은 첫방에 적1기를 즉시 생성한다. `CreateEnemyConfig`의 HP/가드/최대HP·패턴과 데이터의 적별 위치/첫 대기를 적용한다. 방2는 같은 순찰기 설정의 적2기, 마지막은 감독기1기다. 첫 대기는 각 방 전투시각0 기준 `NextEvent`이며 웨이브 생성 지연이 아니다.
- 상태는 `Exploring/Failed/Completed/Closed`다. `EncounterActive`, `CurrentRoom`, `IsCleared`, `NextDoor`, `IsDoorOpen`, `AtNextDoor`, `CompletionEligible`을 제공한다. `NextDoor`는 후보 문이며 열림과 별개다.
- `CurrentToken`은 RunId/EntryId/RoomId를 묶는다. 새 방은EntryId 증가, 재출정은새RunId다. `Command/CommandBatch/Step/ReleaseSpecial/TryEnterDoor/TryComplete`에 캡처한 토큰을 전달한다. 오래된 방/출정 입력은 거절한다. `CommandBatch`의true는 전달 성공이며 개별 수락/같은시각 우선순위는 기존 Run이 결정한다.
- `Command`, `CommandBatch`, `Step` 후 실제 Run 종결을 읽는다. 패배는Failed, 승리만 현재방 제압이다. 타격·가드·흡수·피해 이벤트 계산은 복제하지 않는다. 외부에서 Run 상태/HP를 주입해 제품 흐름을 진행하는 API는 추가하지 않았다.
- 승리의 `DeliveryBattleResult.Health/StoredAttack`으로 이동 전용 Run을 새로 만든다. 위치/방향은 승리 시점 그대로며 HP/보관은 `TryRestoreEntry`로 복사한다. 이전 Run은Close하여 기본 예약·예고·탄·피격 이력/보관을 정리한다. 이동 Run은 적0기이며 공격을 받지 않는다.
- 문 전이는 현재방/필수방 모두 제압, 실제 플레이어 지면 위치의 문 트리거, 순방향 문ID·새 요청ID·현재 토큰이 모두 맞아야 한다. 도착은 데이터anchorB/sideB의 안쪽 방향이다. 실패한 원격 접근은 요청ID를 소비하지 않는다. 이미 성공한 요청ID는 같은 출정의 뒤 문에도 재사용할 수 없다.
- 최종 제압은 `CompletionEligible=true`의 이동/확인 대기다. 자동 완료하지 않는다. `TryComplete`는 명시 입력에서 한 번만Completed로 바꾸고 보관/이전 전투 결과·Run을 정리한다. 저장/보상 영수증은 만들지 않는다.
- `RestartNewRun`은Failed/Completed/진행중에서 첫방으로 새 출정한다. 최대HP·빈 보관·새 제압/문/요청 상태, 적1기를 복원하고 이전 토큰/Run을 무효화한다. `Close` 후에는재시작하지 않고 세션을 새로 생성한다.

## 기존 Run으로 가능한 범위와 제한

현재 각 방은 **같은 프로필**의 적으로 구성돼 기존 `DeliveryRun(config)`/`AddEnemy(position)`만으로 적별 초기/최대HP가 맞는다. 코드가 한 방의 profileId가 서로 다르면 명시적으로 거절한다. 기존 AddEnemy는 한 Config를 쓰고 MaxHealth가 생성 시readonly이므로, 혼합 프로필을 조용히 같은 HP로 만들지 않는다.

현재1/2/1에는 새 공개 API가 필요하지 않다. 이후 같은 방에서 다른 초기HP/가드/패턴의 적을 섞으려면 통합이 **개체별 HP/가드/프로필을 받는 생성 API** 또는 동등한 공식 확장을 배정해야 한다. 이 작업에서 Run의 공개 API를 수정하지 않았다.

## UI·피격 연출·완료 연결 주의

1. UI는 이동/전투/새 방/재시작에서 `session.Run` 참조 교체를 추적한다. 이전 Run의 피해 이벤트 구독·피드백 시계·포인터/예약 입력을 정리하고 현재 Run/토큰에 다시 연결한다. `Generation/EnemyId/AttackId`는 다른 Run에서 재사용될 수 있으므로 **Run 참조와 방 토큰을 함께** 사용한다.
2. `RuntimeEnemyId(contentEnemyId)`는 현재 전투 Run의 ID 대응만 반환하며 이동 중null이다. 적별 HP바는 현재 Run의MaxHealth를 읽는다. 실제 EnemyDamaged 이벤트는 기존 Run에서 그대로 발생한다.
3. 모델 감속/입력 시각은 CODE-061의 한 모델 시계를 사용한다. 세션은 받은modelDelta/Run.Time을 그대로 전달하며 자체Time.timeScale·UI 시계·음향을 추가하지 않는다. 특수 버튼Down과Up을 분리하고 `ReleaseSpecial`을 실제 해제에서 전달한다. 방/출정이 바뀌면 held를 새로운Down으로 자동 재합성하지 않는다.
4. 승리 막타 이벤트는 기존 Run에서 발생한 뒤 세션이 이동 Run으로 교체한다. 이 세션은 막타 표시를 새 Run에 복사하지 않는다. UI는 이벤트 순간의 불변 위치/HP값을 사용하되 새방/재시작으로 잔류시키지 않는 CODE-061 정책과 결합 검수해야 한다.
5. `TryComplete`는메모리 완료뿐이다. DES-059/060의 최초 지급·저장 재시도/복구는 별도 어댑터가 담당한다. 이bool을 영구 지급 영수증으로 취급하거나 실패한 저장을 재호출하면 새 보상이 생기게 연결하지 않는다. 구조장면/스킵도 같은 명시 완료 요청에 모은다.

## 실제 검증

| 검사 | 실제 결과·조건 |
| --- | --- |
| 신규 두 파일과 현행 의존 소스 컴파일 | .NET SDK9.0.314 Roslyn/C#9, Unity6000.4.7f1 Core/JSON/Editor DLL 참조. 현재 DeliveryRun/Config/Attack/DamageHit/감독기/지역정의/튜토리얼로더 소스를 **읽기 전용으로 함께 컴파일**, 최종 종료0. 오래된 Assembly-CSharp만으로 새 MaxHealth/피해API가 있다고 가정하지 않음 |
| 세션/Run 규칙 검증 | 최종 소스의 `DeliveryBakeryTutorialSessionVerify.Verify()`를 별도.NET9 하네스에서 실행, **30 PASS**. Unity Vector2/Mathf managed 타입과 실제 세션/Run 소스를 사용. Resources는JSON파일 읽기로,JsonUtility는System.Text.Json 직렬화로 대체 |
| 첫방/문/완료 | 첫 전투 즉시 생성·수치/최대HP/최초 예고, 적1/2/1·방2개별 위치/대기, 제압 전/부분 제압 잠금, 원격/중복/오래된 토큰 거절, 실제 이동 뒤 두 문 진입, 보스 전 완료불가/제압 후 별도1회완료 확인 |
| 상태 전달/정리 | 실제 흡수 후보/수락·보관 후 실제 Attack/Damage/Finished 결과로HP/봉투를 이동/다음 전투에 복사, 이전 참조 변경이 새 보관에 미반영. 예약/탄 정리·기존Run Closed, 실패 후 입구HP/빈 보관·새 토큰 복원 확인 |

검증기는 **규칙 fixture**다. HP전달을 위해Run.Hurt(7)를 호출하고, 흡수 후보를 만들 때 적 위치/지정 공격 시작을 조정한다. 승리 fixture는 적의 위치/HP1·가드0·다음행동을 조정한 뒤 실제 기본 공격으로 끝낸다. 부분 제압도 적HP를 fixture로설정한다. 따라서 **실제48/12·96/24 적을 원래 배치에서 공략한 난도/완주 검증이 아니다.** 초기 수치는 변경 전 체크와 별도로 확인한다.

하네스는호출 단위 임시 폴더에만 컴파일·대체 로딩 코드를 만들었고 추가 제품/evidence파일은 작성하지 않았다. 결과는도구 실행 출력의`Final session fixtures: 30 PASS; managed loading substitutes, no Unity Play.`다. 컴파일용 의존 소스와 제품 원본은 수정하지 않았다. 공유 Unity 인스턴스·씬·진입/저장 API는 조작하지 않았다.

## 통합 실행 방법과 남은 검증

소유 Unity에서컴파일 후 **Tools > Delivery > Verify Bakery Tutorial Session** 또는 `DeliveryBakeryTutorialSessionVerify.Verify()`를 실행하면 같은 규칙 fixture를 실제 Resources/JsonUtility 경로로 검수할 수 있다. 이메뉴 자체는 Play 진입·씬 변경·저장 함수를 호출하지 않는다. **이 대화에서는 메뉴를 실행하지 않았다.**

후속 카드에서 전용 UI/진입 어댑터를 연결하고 원래 배치·HP의평타/회피만/흡수 활용 공략을 실제로3방완주한다. 특히 승리 막타 피드백·입력 캡처·감속·문 접근/도착·보관 전달·보스 완료/저장 재시도의결합과 기존 창고/중앙/무저장 검수 회귀를 남긴다. 물리 터치·실기기·Player빌드·APK는 미검증이다.

AI가 카드 범위의 세션/검증기와 임시 독립하네스를 작성했다. 동일프로필제한과 토큰/승리결과 기반 Run교체는 기존 API를보존하기 위한 구현판단이며 사용자 난도승인을추정하지 않는다. 역할/AI_VERIFICATION_GUIDE를 작업 전·인계 시 읽었다. 다음 우선순위는 **실제 Unity 데이터/세션 검증→첫배달 View/입력 연결→원래 배치3방 플레이→최초 지급·강화**다. GAME/TASKS의인수·후속공유파일 배정은 통합담당에게 맡긴다.
