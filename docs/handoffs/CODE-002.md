# CODE-002 공격·피격 피드백 인계

## 결과

- 코딩 세션이 Android v1.1 빌드 2의 전투 코드를 기준으로 입력 결과 문구와 피격 색상, 애니메이션·효과음용 전투 신호를 구현했다. 사용자는 Attack과 Break가 동작하지 않는 것 같다고 보고했다. 요청 상태는 `통합 대기`다.
- `HuntView.CombatCue`가 스윙 시작, 실제 명중·피격, 회피, 적의 예고·공격 발동, 가드 감소·붕괴를 전달한다. `HuntView.IsBossActive`로 현재 적이 보스인지 확인할 수 있다. [작업 기준](../tasks/CODE-002.md)

## 변경 파일

| 경로 | 결과 |
| --- | --- |
| [HuntRun.cs](../../Huntbound/Assets/Scripts/Rules/HuntRun.cs) | 기존 입력 판정에 성공·실패 사유와 전투 신호를 추가했다. |
| [HuntView.cs](../../Huntbound/Assets/Scripts/HuntView.cs), [Hunt.uss](../../Huntbound/Assets/UI/Hunt.uss) | 전투 화면에 결과 문구와 잠깐의 피격 색상을 표시한다. 흐린 버튼도 탭을 전달해 실패 이유를 보여준다. |
| [HuntConfig.cs](../../Huntbound/Assets/Scripts/Rules/HuntConfig.cs), [Hunt.json](../../Huntbound/Assets/Data/Hunt.json) | 표시 문구·색상·지속 시간을 데이터로 분리하고 누락을 검증한다. |

## 버그 수정 기록

- 기존 Attack은 사거리 1.45 밖이거나 가드가 남아 있으면 HP를 줄이지 않고 0.38초 쿨다운을 시작했다. 회피 중에는 스윙을 시작하지 않았다. Break는 사거리 2.8 안에서 가드가 남은 적에게 적용되며 쿨다운은 2.4초다. 일반 적은 가드가 0이라 기존 화면에서 Break가 비활성화됐다. 기존 APK에서는 이런 조건을 표시하지 않아 탭이 무반응처럼 보일 수 있었다.
- 기본 Break는 보스 가드 60에서 20씩 줄인다. 세 번째 명중 시 경직 1.8초 안에 사거리 1.45까지 붙어 Attack을 써야 한다. 가드가 돌아오면 다시 Break가 필요하다. Companion 강화 1회 후 Break 한 번의 가드 피해는 32다. 적용 규칙과 수치는 기존 데이터대로 유지했다. [전투 수치](../../Huntbound/Assets/Data/Hunt.json)
- 변경 후에는 사거리 밖, 가드에 막힘, 남은 쿨다운, 회피 중 공격 잠금, 가드 없음, 가드 감소·붕괴, 실제 피해가 구분된다. 물리적 Android 터치 이벤트 누락 여부는 이번 코드 검증으로 판정할 수 없다.

## 실제 검증

- 설치된 Unity 6000.4.7f1의 관리 DLL을 참조해 변경한 C# 세 파일을 Roslyn으로 컴파일했다. 컴파일 오류는 없었으며 외부 컴파일러는 Unity 직렬화로 설정되는 기존 필드에 CS0649를 표시했다.
- 같은 Hunt.json을 읽는 임시 .NET 실행으로 규칙을 직접 구동했다. 사거리 밖 스윙과 쿨다운, 일반 적 명중 세 번과 보스 전환, 보스 가드 차단, Break의 거리·쿨다운·가드 차감, 가드 붕괴 순서, 경직 중 HP 피해, 적 예고·발동·실피격 및 회피 중 공격 잠금을 포함해 18개 검사를 통과했다.
- 실제 Unity 화면, USS 스타일 적용, Android 설치·두 손가락 동시 입력은 통합 세션에서 확인한다.

## 통합 담당이 할 일

1. 애니메이션·효과음은 `HuntView.CombatCue`를 구독하고 `OnDisable`에서 구독을 해제한다. `PlayerAttack`은 빗나가거나 가드에 막혀도 발생하며 `EnemyHit`은 실제 HP 감소에만 발생한다. 마지막 유효 Break는 `GuardHit` 뒤에 `GuardBroken`을 보낸다.
2. `HuntView`는 프레임마다 적의 기본 스프라이트와 크기를 설정한다. 연결한 애니메이션은 `LateUpdate`에서 최종 프레임을 적용하고, 피격 색상을 유지하도록 `SpriteRenderer.color`를 덮어쓰지 않는다.
3. Unity Play Mode에서 Normal Hunt 버튼으로 출정한 뒤 사거리 밖·가드·쿨다운 문구 및 실제 피격 색상을 확인한다. 실기기에서는 이동 스틱을 잡은 상태에서도 Attack과 Break 입력이 전달되는지 확인한다.
