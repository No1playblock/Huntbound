# CODE-017 방어구 첫 강화 인계

- 요청 상태는 **통합 대기**다. 2026-11-15 KST, 로컬 코딩 대화에서 develop 587bd3e 위의 CODE-016 작업 트리에 적용했다.
- 야간 방호 장비 창고에서 조끼와 검표 장갑을 부위별로 한 번 강화한다. 현재·강화 후 효과와 보강재 2개 비용을 표시한다. 장비를 교체해도 그 부위의 +1을 유지하며 기존 저장은 +0으로 읽는다.
- HuntRunSurvival.cs와 HuntConfig.cs에 슬롯 단계와 능력치 계산을, HuntViewExpansion.cs에 구매·비교 UI를, Hunt.json에 수치와 문구를 추가했다. HuntBuild.VerifyArmorUpgrade에서 경계를 검증한다.

## 검증

- Unity 6000.4.7f1 격리 배치에서 210개 규칙 검사, 종료 코드 0. 구형 저장, 재화 부족, 중복 구매, 조끼 교체와 스탯, 속검 약 0.35초 준비와 제동의 가드 피해 13, 본선과 생존 회귀를 확인했다. [규칙 로그](../../evidence/CODE-017/verify.log)
- 1280×720 격리 Play Mode에서 임시 저장 키로 구매 전 체력 108 → 구매 후 110과 잔액 0 → 실제 출정 HP 110 및 저장의 +1 기록을 확인했다. 검사 3건과 종료 코드 0. 기존 Unity Search 시작 예외가 로그에 기록됐다. [Play Mode 로그](../../evidence/CODE-017/playmode.log) · [강화 전](../../evidence/CODE-017/armor-before.png) · [강화 후](../../evidence/CODE-017/armor-upgraded.png) · [출정](../../evidence/CODE-017/armor-battle.png)
- 수동 조작과 Android는 미검증이며 +2와 분해는 후속 범위다.
