# CODE-006 연화 Break 연출 인계

## 결과

- 요청 상태는 **통합 대기**다. 로컬 코딩 대화의 Codex가 2026-11-13 KST에 작성했다. 모델 세부명은 미확인이다. 작업 기준은 `D:\StealTheMove`의 `develop` `587bd3e`와 CODE-004·005 수정이 포함된 작업 트리다.
- 사용자가 요청한 부적술사 등장과 공격 연출을 [CODE-006 작업 카드](../tasks/CODE-006.md)에 따라 구현했다. 재생 시간과 위치 오프셋의 초깃값은 Codex가 정했다.

## 변경 파일

| 파일 | 변경 |
| --- | --- |
| `Huntbound/Assets/Scripts/Rules/HuntRun.cs` | 유효한 Break에 `CompanionBreak`를 한 번 발행한다. 이어서 같은 호출에서 가드 피해·붕괴와 연타 취소를 처리한다. |
| `Huntbound/Assets/Scripts/Presentation/HuntCombatMedia.cs` | 등장, 부적 투척과 이동, 명중, 회수 후 숨김을 재생한다. 발동 순간의 적 위치를 투사체와 명중 효과가 공유한다. 전투 종료나 컴포넌트 비활성화에서 재생을 정리한다. |
| `Huntbound/Assets/Editor/HuntBuild.cs` | Break 이벤트 순서, 검격과 거절 입력의 제외, 즉시 가드 붕괴와 2타 취소를 검사하는 항목 7개를 추가했다. |

## 통합 담당 연결 순서

1. 기존 `HuntCombatMedia`의 **Companion Break**에서 `companion`, `talisman`, `breakImpact`에 각기 별도 SpriteRenderer를 연결한다. 전투장의 좌표와 기존 스프라이트 정렬 순서를 기준으로 크기·레이어를 맞춘다.
2. [ART-003](../tasks/ART-003.md) 결과를 `companionAppear` → `companionThrow` → `companionRecover` 순으로 연결하고, 독립 부적과 명중 스프라이트를 `talismanSprite`, `breakImpactSprite`에 연결한다. 렌더러나 해당 스프라이트가 비어 있는 구간은 생략한다. 기본 오른쪽 방향으로 연결하면 발동 시 적 방향에 맞춰 포즈와 투척 위치가 반전된다.
3. Inspector에서 등장 0.10초 → 이동 0.14초 → 명중 0.16초 → 회수 0.15초와 각 위치 오프셋을 실제 에셋에 맞춘다. 가드 수치·피드백과 연타 취소는 Break 수락 즉시 적용되며, 시각 명중 효과는 기본값 기준 투척 비행이 끝나는 0.24초 지점에 표시된다.

## 실제 검증

| 검증 | 결과 | 근거 |
| --- | --- | --- |
| Unity 6000.4.7f1 배치 컴파일과 `HuntBuild.Verify` | PASS 59행. 유효 Break는 전용 큐 1회 → 가드 적중 → 가드 붕괴 순서였다. 검격, 사거리 밖, 가드 없음, 쿨다운은 전용 큐를 내지 않았다. 2타 취소와 경직이 즉시 반영됐다. | [검증 로그](../../evidence/CODE-006/verify.log) |
| 검증용 복사본의 임시 SpriteRenderer·스프라이트 검사 | MEDIA PASS 10행. 빈 참조, 가드 큐만 받은 경우, 등장, 투척, 원래 적 위치에서 명중, 회수, 종료, 재발동, 전투 종료와 다음 전투 초기화를 확인했다. 전체 배치 종료 코드 0. | [검증 스크립트](../../evidence/CODE-006/Huntbound/Assets/Editor/Code006MediaCheck.cs) · [검증 로그](../../evidence/CODE-006/verify.log) |
| `git diff --check` | 배정된 C# 파일 통과. | 로컬 Git 확인 |

임시 렌더러 검사는 Unity 배치에서 콜백과 재생 시간을 직접 구동했다. 최종 ART-003 자산의 프레이밍·가독성, 실제 Play Mode에서의 HUD와 명중 효과 타이밍, Android 실기기는 미검증이다.
