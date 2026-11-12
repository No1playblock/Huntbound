# CODE-001 토벌·성장 구현 인계

- 사용자 결정과 범위는 [기획 인계](DES-001.md)와 [구현 카드](../tasks/CODE-001.md)에 있다.
- Codex가 `Huntbound/Assets/Scripts/Rules/`에 출정, 일반 적·보스 전투, 승패, 재도전, 재료 정산, 무기·동료 강화와 상위 난도 해금을 구현했다. 전투 수치·난도·보상은 [Hunt.json](../../Huntbound/Assets/Data/Hunt.json)에서 읽고 필수 설정의 유효성을 검사한다.
- Unity 6000.4.7f1 배치 실행에서 실제 규칙 클래스에 이동·공격·동료 스킬 입력을 공급했다. 일반과 상위 난도 클리어, 보상 중복 방지, 강화 비용과 효과, 패배 후 초기화 등 13개 검사가 통과했다. [실행 로그](../../evidence/INT-001/mobile/android-build-final.log)
- Unity 씬과 모바일 HUD는 INT-001에서 연결했다. 실제 기기에서의 터치 검증은 통합 인계에 기록한다.
