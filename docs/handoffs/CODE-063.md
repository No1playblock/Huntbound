# CODE-063 첫 배달 전용 DTO·로더

## 결과

- 콘텐츠제작 Codex, 2026-11-20 KST. **통합 대기 요청**. 기준 `D:/StealTheMove`, `develop` `587bd3e` 위 기존 미커밋 작업본이다. [카드](../tasks/CODE-063.md)와 [DES-062 계약](DES-062.md)을 따라 신규 파일만 작성했다.
- 전투 시작방을 허용하는 독립 DTO/검증기, JSON 리소스 로더, 역할별 복제 전투 설정과 방/순방향 문 조회를 제공한다. 기존 Region/Run/View/HuntView·씬·데이터·진입/저장·일정 설정은 수정하지 않았다.
- 첫 전투방 실행·문 잠금/전환·재시작·완료/지급은 후속 런타임 어댑터 소유다. 이 로더는 게임 세션을 실행하거나 영구 진행에 접근하지 않는다.

## 신규 파일

| 파일 | 역할 |
| --- | --- |
| [DeliveryBakeryTutorialDefinition.cs](../../Huntbound/Assets/Scripts/Delivery/DeliveryBakeryTutorialDefinition.cs) 및 `.meta` | 직렬화 DTO, 구조 검증, 독립 로더, 복사본만 공개하는 로드 결과 |
| [DeliveryBakeryTutorialDefinitionVerify.cs](../../Huntbound/Assets/Editor/Delivery/DeliveryBakeryTutorialDefinitionVerify.cs) 및 `.meta` | 읽기 전용 에디터 메뉴/검증 함수. 정상·오류·참조·복사 독립성 검사 |
| 이 인계서 | API/실제 확인/남은 연결 |

메타 guid: 런타임 `d4dabb8fff53459c9e7c801387f62999`, 에디터 `0c1576110ca64737a9753b45a46d44f4`. 기존 형식을 사용했고 현재 Assets 검색에서 각 신규 파일만 일치했다. 기존 메타는 변경하지 않았다.

## 제공 API와 적용 순서

```csharp
var content = DeliveryBakeryTutorialLoader.Load();
// 기본 리소스: Delivery/BakeryTutorialRegion
var definition = content.Definition; // 매번 독립 DTO 복사본
var firstRoom = content.Room(definition.startRoomId);
foreach (var enemy in firstRoom.encounter.enemies)
{
    var config = content.CreateEnemyConfig(firstRoom.id, enemy.id);
    // 후속 어댑터: config로 적/전투를 생성하고,
    // enemy.initialDelaySeconds를 방 전투시각 0 기준 NextEvent에 적용한다.
}
var next = content.NextDoor(firstRoom.id); // 최종 방은 null
```

- `DeliveryBakeryTutorialDefinition.Validate()`는 구조만 검사한다. 리소스 참조·실제 전투 설정까지 확인하려면 `Load()` 또는 `Parse(json, readResource)`를 사용한다. 콜백은 리소스 경로의 JSON 문자열을 반환하며 누락 시 `ArgumentException`을 발생시키는 계약이다.
- `Load`는 Resources의 TextAsset만 읽는다. `combatResource`를 `DeliveryConfig.Parse`로 확인하고, 각 profile의 JSON을 읽는다. `DeliveryConfig` 타입은 현재 계약상 combatResource와 같은 리소스여야 한다. 다른 기반 플레이어 설정을 끼우지 않도록 거절한다.
- `DeliverySupervisorConfig` 타입은 기반 설정 복제에 기존 `ApplyTo`로 병합한다. 각 프로필 health/guard를 enemyHealth/enemyGuard에 적용하고 기존 `DeliveryConfig.Parse`/공격 참조 검증을 다시 수행한다. HP48/가드12·보스96/24와 공격/리소스 ID는 JSON에서 읽으며 C#에 복제하지 않았다.
- `CreateEnemyConfig(roomId, enemyId)`는 역할별 설정의 새 복제본에 현재 arena·방 도착 위치/방향·해당 적 위치를 적용한다. 첫방은 startPosition/startFacing, 이후 방은 들어오는 문의 anchorB/sideB를 사용한다. **최초 대기를 enemyRest에 덮어쓰지 않는다.** 어댑터는 `Room(...).encounter.enemies`의 initialDelaySeconds를 명시 적용해야 한다.
- `NextDoor`는 구조상의 앞으로 문이다. 아직 전투 중인지, 적 전멸/문 잠금·트리거/중복 전환 요청인지 판단하지 않는다. 어댑터가 requiresClear·현재방 적 전멸·바닥 문 트리거를 확인한 뒤 전이한다.
- 로드 결과는 원본 DTO/Resources JSON/프로필 전투 설정을 내부 문자열 스냅샷으로 보존한다. `Definition`, `Room`, `NextDoor`, `CreateEnemyConfig`는 모두 독립 복사본이다. 호출자가 배열·공격·좌표·문을 바꿔도 다음 조회나 다른 적 설정에 반영되지 않도록 구성했다. 이 독립성의 Unity 실행 검증은 아래 메뉴에 포함돼 있으나 이번 회차에는 미실행이다.

## 검사하는 데이터 경계

schema1/양수 버전·식별자, linear/NewRun, 유한 지면·시작/방향·문 폭/깊이, 프로필 type/HP/가드·ID, 3개 전투방과 보스1개·목표, 중복 격자좌표/조우/전체 적ID, 프로필 참조·경계 안 적 위치/양수 대기, 인접 문·반대 side·트리거 밖 도착앵커, 선행방 제압 조건과 보스 gate, 각 방의 진입/출구 차수·순방향 전 방 도달·1/2/1 수를 검사한다.

임의 새 원거리 프로필 타입이나 미등록 리소스는 허용하지 않는다. 원본 공격 패턴·재발송 ID의 유효성은 기존 전투 설정 검증기를 호출한다. Sprite의 실제 화면 가독성/동작·루트 환경/진입/저장은 이 데이터 로더의 검증 범위가 아니다.

## 실제 수행한 검증

| 확인 | 실제 결과·한계 |
| --- | --- |
| 신규 두 C# 파일 독립 컴파일 | .NET SDK9.0.314 Roslyn/C#9, Unity6000.4.7f1 Core/JSON/Editor 어셈블리와 현 Library/ScriptAssemblies/Assembly-CSharp.dll 참조. 최종 파일 두 개 컴파일 종료0. Unity 프로젝트 전체 컴파일/임포트와 구분 |
| 실제 DTO `Validate()` 실행 | 별도 .NET9 임시 하네스에서 System.Text.Json IncludeFields로 현 JSON을 DTO에 채운 뒤 실제 C# Validate 호출. **29 PASS=정상1+잘못된 데이터28**. Unity JsonUtility/Resources 로더 실행은 아님 |
| 오류 표본 | 잘못된 schema/HP/가드/type, 중복 방·격자·프로필·조우·적·문, 누락 시작/목표/프로필/목적지, null 적/방, 경계·NaN 스폰/0·무한 대기, 역방향 side·순환/잘못된 clear·문 트리거 안 앵커·0방향·0지면·과대 문폭을 거절 |
| 정적 메타 확인 | 두 guid 형식과 각 파일 단독 일치 확인 |

독립 하네스 첫 실행은 UnityEngine.SharedInternalsModule 참조가 빠져 DTO 역직렬화 단계에서 중단됐다. 제품 로더 결함으로 보고하지 않는다. 임시 검증 출력에 필요한 Unity managed 의존 DLL을 함께 복사한 재실행에서 **동일 제품 소스의 Validate29건**이 통과했다. 임시 경로의 빌드 출력만 사용했으며 공유 Unity 인스턴스·씬·프로필은 조작하지 않았다. 소유 범위 밖의 evidence/프로젝트 파일은 작성하지 않았다.

## 에디터 검증 실행 방법 · 아직 미실행

통합이 소유한 Unity에서 컴파일 후 **Tools > Delivery > Verify Bakery Tutorial Data** 또는 `DeliveryBakeryTutorialDefinitionVerify.Verify()`를 실행한다. Play 진입/씬 변경/저장 API 호출은 없다. 완료 시 실제 동적 검사 수를 로그에 출력한다.

이 검증기는 실제 Resources/JsonUtility 경로와 주입 로더 결과 일치,4개 적의 프로필 수치/도착/스폰, 적 설정의 공격/클립 배열 독립성, 방/정의/문 복사본 독립성·소스 불변, 중복·누락 참조·경계·방향/잠금 오류 거절을 확인한다. 메뉴 파일이 컴파일됐다고 이 전체 검증이 실행됐다고 보고하지 않는다. Resources 누락/프로젝트 임포트 오류는 통합 실행에서 확인한다.

## 후속 어댑터와 통합 요청

1. 신규 로더를 통해 튜토리얼 content를 세션에 고정하고, 시작 전투방의 적1기를 한 번 생성한다. 기존 RegionDefinition/Run은 안전 시작방을 전제로 하므로 본 Definition을 그대로 넘기지 않는다.
2. 두 전투방의 적 설정·최초 대기를 적용하고 현재 HP/미사용 보관·적별 런타임ID/콘텐츠ID 대응을 유지한다. 현재 두 잡몹은 같은 프로필이다. 설정 반환만으로 기존 다중 적 생성기가 적별 HP를 자동 적용한다고 가정하지 않는다.
3. 문 제압/방향/도착·중복 입력을 확인하고 전환 시 예고·기본 예약/피격 표시를 정리한다. 재시작은 첫방·기본HP·빈보관·새 출정, 기존창고/중앙 안전 입구는 종전대로 유지한다.
4. 최종 보스 제압과 별도 구조/배달 완료 확인을 나누고 DES-059/060의 최초 지급·강화 계약을 연결한다. 로더에는 보상/저장·배지 효과 경로를 넣지 않았다.
5. 먼저 에디터 데이터 검증→실제 첫방/재시작 생성→보상 없는3방 완주→최초 지급/강화 결합 순으로 확인한다. 기존 첫 배달·창고/격자·중앙/무저장 검수는 후속 회귀 대상이다.

## AI 기록·남은 한계

카드가 지정한 기존 API/역할별 설정과 DES-062 데이터를 AI가 읽고 독립 DTO·로더·검증 메뉴를 작성했다. 가변 DTO를 외부에 직접 보관시키지 않고 조회마다 복제하는 방식은 AI 구현 판단이다. 사용자 난도/플레이 승인은 기록하지 않았다.

작업 전과 인계 시 역할/RPG 코딩·AI_VERIFICATION_GUIDE를 읽었다. 실제 확인은 신규 C# 독립 컴파일·구조 검증 실행·소스/메타 대조다. **Unity Resources/JsonUtility 실제 실행, 설정 독립성 메뉴 실행, 플레이·최초 지급/종료 복구·모바일/실기기/빌드·APK는 미실행**이다. 다음 우선순위는 통합의 읽기 전용 에디터 검증 실행 후 첫 전투방 어댑터 구현이다. GAME/TASKS·최종 판정은 통합 담당이 갱신한다.
