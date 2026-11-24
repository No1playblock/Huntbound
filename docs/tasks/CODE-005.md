# CODE-005 UI Toolkit 전투 버튼 배치와 상태 표시

- 담당은 로컬 코딩 대화다. 기준은 현재 `develop` 작업 트리, [UX-001 설계 인계](../handoffs/UX-001.md), [DES-007 검수 계획](../handoffs/DES-007.md), [CODE-004 인계](../handoffs/CODE-004.md)다. 공통·코딩 지침과 검증 가이드를 확인한다.
- 단독 수정 범위는 `Huntbound/Assets/Scripts/HuntView.cs`, `Huntbound/Assets/UI/Hunt.uss`, `Huntbound/Assets/Data/Hunt.json`, `docs/handoffs/CODE-005.md`다. 이 작업에는 공용 씬·패키지·설정과 전투 규칙 파일의 수정이 필요하지 않다.
- 오른손 버튼을 위쪽 Break·Downward Slash, 아래쪽 Dodge·Attack으로 배치한다. UX-001의 패널 단위 치수를 초깃값으로 쓰고 안전 영역과 기존 스틱 포인터 캡처를 유지한다. 해금 전에는 내려베기 슬롯을 보이지 않고 입력도 받지 않게 하면서 나머지 세 버튼의 위치를 고정한다.
- 기존 `CanSlash`, `SlashPreparing`, `FirstClear`로 사용 가능·준비·첫 습득 상태를 구분한다. 밤 타격 순번은 같은 자리에 유지한다. 일반 경직에도 `Remaining strikes cancelled`가 표시되는 현행 문구는 범용 가드 붕괴 문구로 바꾼다. 정확한 타격 취소 전용 문구와 실시간 시간 막대는 규칙층 표시 데이터가 필요한 후속 후보로 둔다. 표시 문구와 수치는 JSON과 USS에서 조정할 수 있게 한다.
- 기존 Unity 에디터가 다른 작업에 사용 중이면 별도 프로젝트 복사본에서 컴파일과 기존 규칙 검사를 실행한다. 16:9·20:9에서 배치와 해금 전후 위치를 확인할 수 있으면 실제 조건을 기록한다. 설치·동시 터치·Play Mode를 실행하지 않았다면 미검증으로 남긴다. APK 배포는 이번 카드의 범위 밖이다.
