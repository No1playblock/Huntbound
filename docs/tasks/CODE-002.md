# CODE-002 공격·피격 피드백

- 코딩 세션 단독 작성. [게임 기준](../GAME.md), [코딩 지침](../roles/code.md), [검증 가이드](../AI_VERIFICATION_GUIDE.md)를 읽는다.
- 범위는 `Huntbound/Assets/Scripts/HuntView.cs`, `Huntbound/Assets/Scripts/Rules/`, `Huntbound/Assets/Data/Hunt.json`, `Huntbound/Assets/UI/Hunt.uss`, `docs/handoffs/CODE-002.md`다. 공유 Unity 편집기와 씬은 통합 담당이 조작한다.
- Attack과 Break의 성공·실패 조건을 감사하고, 빗나감·가드·쿨다운·피격을 플레이어가 구분하게 한다. 전투 수치와 기존 규칙은 유지하며 새 문구와 조정값은 데이터에서 읽는다.
- 공통 신호 API는 전역 enum `HuntCombatCue`와 `HuntView`의 `public event System.Action<HuntCombatCue> CombatCue`다. 신호는 `PlayerAttack`(스윙 시작, 빗나감 포함), `PlayerDodge`, `PlayerHit`, `EnemyHit`(실제 피해), `EnemyWindup`, `EnemyAttack`(타격 발동), `GuardHit`, `GuardBroken`을 포함한다.
- 완료 조건은 기존 피해·가드·회피를 유지하면서 성공, 사거리 밖, 가드, 피격을 구분해 표시하고 공통 이벤트를 실제 상태 전환에 맞춰 전달하는 것이다. 코드·정적 확인 및 알려진 문제를 인계한다.
