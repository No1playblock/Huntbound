# CODE-004 타격 시점의 회피·거리 판정 수정

- 담당은 로컬 코딩 대화다. 시작 기준은 `develop`의 `587bd3e`다. 공통 지침, 코딩 지침, 검증 가이드와 CODE-003 인계를 읽는다.
- 허용 수정은 `Huntbound/Assets/Scripts/Rules/HuntRun.cs`, `Huntbound/Assets/Editor/HuntBuild.cs`, `docs/handoffs/CODE-004.md`다. 공용 씬과 에셋은 그대로 둔다.
- 한 프레임 안에서 회피가 끝난 뒤 보스 공격이 발생할 때 시작 시점 무적이 적용되는지 수정 전 재현한다. 동일한 프레임의 이동 중에는 타격 순간의 위치와 남은 회피 시간으로 판정한다. 같은 문제가 내려베기 적중 거리에도 해당하는지 확인한다.
- 기존 Unity `HuntBuild.Verify`에 경계 재현을 추가하고 정상 토벌·경직·연타 취소·보상 검사를 실행한다. 로그는 `evidence/CODE-004/`에 남긴다. 기존 에디터가 실행 중이면 프로젝트 복사본에서 배치 검증한다.
