# INT-041 렘 기본 시작과 이전 화면 진입 정리

## 결과

2026-11-18 KST 코딩 담당 Codex 작성. `D:/StealTheMove`, `develop`, 기준 커밋 `587bd3e` 위 기존 미커밋 변경을 보존했다. [작업 카드](../tasks/INT-041.md)에 따른 코드 작업은 **통합 대기**를 요청한다. GAME/TASKS, 공용 씬·프리팹·에셋, 기존 인계서는 수정하지 않았다. 사용자 판단은 윤·리아 폐역판의 활성 진입을 정리하고 렘의 가로 2단·흡수·공중제비·재발송을 유지하는 것이다. AI가 진입 추적, 코드 수정, 격리 Unity 검증과 캡처 검토를 수행했다. 사용자의 추가 플레이나 채택 이유를 추정하지 않았다.

5분 예약 `5-2`는 현재 저장된 `PAUSED` 상태를 재확인했다. 앞선 일시중지 지시를 유지하며 새 예약이나 OS 상주 작업을 만들지 않았다.

## 변경 파일

| 파일 | 실제 변경 |
| --- | --- |
| `Huntbound/Assets/Scripts/HuntView.cs` | 시작에서 기존 Hunt 설정 파싱·타이틀 누락 시 구 전투 진입을 제거했다. 타이틀은 Delivery 데이터만 읽고, `titleStart` 하나로 첫 배달을 연다. 별도 `deliveryStart`와 폐역 배경 로드를 제거했다. `BeginHunt`는 구 진행 로드·HUD·거점·확장 화면 초기화를 하지 않는다. 기존 네 SpriteRenderer를 숨기고 HuntCombatMedia를 비활성화한다. 귀환 콜백으로 시작 버튼 포커스를 복원한다. |
| `Huntbound/Assets/Scripts/Delivery/DeliveryConfig.cs` | 타이틀용 `titleHeading`, `titleSubtitle`, `startLabel` 데이터 필드 추가. 전투 규칙과 흡수 입력 처리 변경 없음. |
| `Huntbound/Assets/Resources/Delivery/FirstRoom.json` | 미배달국 / DEAD LETTER SHIFT / 첫 배달 시작을 위 필드에 등록했다. 게임 기준 및 스토리 인계의 타이틀 표현과 일치한다. |
| `Huntbound/Assets/Editor/Delivery/DeliveryPlayVerify.cs` | 구 거점 진입 성공 기대값을 렘 단일 시작·반복 귀환·새 전투 기대값으로 교체했다. 실제 패널 picking 및 합성 PointerDown/Up 검사와 최신 흡수 아트 검사를 보존했다. 증거 경로를 INT-041-code로 구분했다. |

기존 거점·토벌·인벤토리·강화·연습장 함수는 소스에 남지만, 이를 구성하던 `BeginHunt` 초기화를 제거해 기본 씬의 화면 트리에 생성되지 않는다. 다른 HuntView partial에서 별도 Start/Awake/OnEnable/OnGUI 진입은 찾지 못했다. 구 HuntRun은 생성되지 않으며 Update도 구 전투 Tick을 호출하지 않는다. 구 저장은 읽거나 삭제하지 않는다. 저장이 있는 실제 사용자 환경을 별도로 조작하는 검증은 수행하지 않았다.

## 재현과 검증

변경 전에는 `Hunt.json.titleScreen`의 막차 이후 타이틀에서 `titleStart → BeginHunt → 구 Hub`, `deliveryStart → 첫 배달`로 분기했다. 이전 기대값은 INT-040 검증 소스와 [수정 전 회차 로그](../../evidence/INT-040/after.log)에 남아 있다. 현재는 `titleStart → DeliveryView.Open`만 연결된다.

Unity **6000.4.7f1**, 격리 프로젝트 `evidence/INT-041-code/Huntbound`, 기본 씬 `Assets/Scenes/Hunt.unity`에서 실행했다. 실제 프로젝트의 Assets/Packages/ProjectSettings를 복사하고 CODE-026 Library 캐시를 복사했다. 공유 에디터는 조작하지 않았다. 규칙 실행용 DeliveryRegression은 격리 프로젝트에만 복사했다.

| 실행 | 실제 결과와 증거 |
| --- | --- |
| `-batchmode -nographics -quit -executeMethod DeliveryRegression.Run` | 종료 코드 0. 규칙 PASS **420건**, 그중 Delivery **166건**. [rules.log](../../evidence/INT-041-code/rules.log) |
| `-batchmode -force-d3d11 -executeMethod DeliveryPlayVerify.Run` | 종료 코드 0. **DELIVERY PLAY 80 PASS**. [playmode.log](../../evidence/INT-041-code/playmode.log) |
| 기본 시작·귀환·재진입 | 시작 버튼은 1개이며 구/테스트 진입 버튼 없음. 렘 제목과 문구 데이터 일치, 두 차례 귀환 후에도 HuntRun=null, 구 미디어 비활성, 새 첫 방 시간=0. [귀환 타이틀](../../evidence/INT-041-code/lem-title-return.png) |
| 가로 2단·좌우 방향·재시작 | 130ms 1타와 335ms 2타 프레임, 좌우 피벗과 재시작 상태 통과. [1타](../../evidence/INT-041-code/impact-1-130ms.png), [2타](../../evidence/INT-041-code/impact-2-335ms-right.png) |
| 흡수·착지·입력 해제·재발송 | 보이는 특수 버튼 중앙 picking 후 합성 포인터 누름/뗌 사용. 이른 실패 후 새 입력, 공중 추가 입력, 착지까지 유지한 입력의 자동 발송 차단, 손을 뗀 뒤 1회 재발송, 벽 후퇴·흡수 아트 검사를 유지해 통과. [착지와 해제 안내](../../evidence/INT-041-code/landing-release-required.png) |
| 두 공략·완료·화면 비율 | 기본 공격/회피 및 흡수/재발송으로 각각 제압. 실제 계속 버튼으로 Delivered 전환. 1280×720·1600×720 조작 영역과 HUD 비중첩, Time.timeScale=1에서 실제 Update 진행 통과. [첫 방](../../evidence/INT-041-code/first-room-entry.png), [가로 화면](../../evidence/INT-041-code/first-room-wide.png) |

타이틀 귀환, 첫 방, 착지 해제 안내 PNG를 직접 열어 미배달국 제목·단일 시작 버튼·전투 HUD를 확인했다. 첫 방 적은 여전히 구 순찰원 임시 그림이다. 플레이 로그 시작 시 UnityEditor.Search.SearchDatabase의 ArgumentOutOfRangeException이 1회 기록됐다(게임 코드 스택 없음). INT-040 after.log에도 같은 편집기 검색 초기화 예외가 있다. 이후 게임 검사 80건은 완료됐으나 콘솔 무오류로 보고하지 않는다.

## 통합 요청과 남은 참조

1. **다음 우선순위는 순찰기 대체 아트 연결**이다. `FirstRoom.json: enemySprite=HuntExpansion/Art/SignalRoom/patrol` → `DeliveryView.Initialize`의 LoadSprite → `enemySprite`가 실제 첫 방 적을 그린다. 아트 담당 후보를 채택해 통합 담당이 경로·임포트·그림 크기를 교체하고 HUD 및 타격 접촉을 다시 확인한다. 코딩 담당이 임의 대체 자산을 생성하거나 연결하지 않았다.
2. `HuntExpansion/Fonts/NanumGothic-Regular`는 타이틀과 첫 방의 한글 폰트로 계속 사용된다. 이전 폴더를 통째로 삭제하면 한글 표시가 달라진다. `Assets/UI/Hunt.uss`, UIDocument의 PanelSettings, 기존 카메라도 현재 타이틀과 귀환이 사용한다.
3. Hunt 씬의 HuntView에는 구 `configuration`, 적·배경 Sprite 등의 직렬화 필드가 남아 있다. 현재 시작에서 구 설정을 읽지 않고 기존 네 렌더러와 HuntCombatMedia를 비활성화했다. `HuntCombatMedia`의 구 플레이어·적·동료·음성 참조는 비활성 컴포넌트에 남아 있으므로 통합 담당이 씬 및 Editor/HuntBuild의 이전 씬 생성 의존성을 확인한 뒤 순차 정리한다. 코드만 보고 에셋·meta를 삭제하지 않는다.
4. 구 HuntBuild 규칙 검사는 이력 보존용으로 계속 존재한다. **HuntBuild의 구 씬 생성 명령을 현재 기본 씬에 다시 실행하면 이전 직렬화 연결을 재생성할 수 있다.** 구 기능 소스와 데이터의 최종 삭제는 현재 카드의 화면 진입 수정과 별도 검토한다.
5. 스토리 인계의 도입·구조·수령증과 UI 인계의 결과 안내 문구는 제안 상태다. 이번에는 새 이야기 화면이나 우편국·성장·저장을 추가하지 않았다. 기존 FirstRoom.entry의 테스트 문구는 활성 타이틀에서 더 이상 읽지 않는다.

자동화는 일시중지 유지. Android 실기기·멀티터치·실제 손 입력·대상 플랫폼 빌드는 미검증이고 APK 추출/배포는 수행하지 않았다. 새 에셋 연결 전에는 ‘렘 외 이전 그림이 모두 제거됨’으로 완료 판정하지 말아 달라. 통합 담당에게 GAME/TASKS의 기본 시작 경로·검증 근거 갱신과 코드 작업 통합 대기를 제안한다.
