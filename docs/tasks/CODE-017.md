# CODE-017 방어구 첫 강화 구현

- 담당은 코딩대화다. 로컬 develop `587bd3e` 위의 CODE-016 작업 트리가 기준이다. 기존 변경을 보존한다.
- 창고에서 착용한 윤 조끼·장갑의 부위를 +1로 확정 강화한다. 근무 장비 보강재 2개를 소비하고 DES-026과 DES-031의 현재·강화 후 효과를 보여준다. 같은 부위 장비 교체 시 단계가 따라가며, 이전 저장은 신규 부위 +0으로 읽는다.
- 변경 범위는 `Huntbound/Assets/Scripts/Rules/`, `Huntbound/Assets/Scripts/HuntView*.cs`, `Huntbound/Assets/Data/Hunt.json`, `Huntbound/Assets/UI/Hunt.uss`, `Huntbound/Assets/Editor/HuntBuild.cs`의 관련 파일, 인계·증거다. 수치와 화면 문구는 기존 설정 방식으로 분리한다. 작업 순서는 CODE-017 검증 후 CODE-018이다.
- 충분·부족 재화, 연타·재진입 중복 차감, 교체, 이전 저장, 재시작과 실제 전투 옵션을 검증한다. [효과 대조표](../handoffs/DES-034.md)와 [UI 검수안](../handoffs/UX-004.md)을 참고해 Unity 규칙 검사와 출정으로 이어지는 화면 동작 결과를 기록한다. +2 이상과 분해는 별도 후속이다.
