# CODE-008 복수 적 전투

- 범위는 HuntRun.cs, HuntRunExpansion.cs, HuntExpansion.cs, HuntView.cs, HuntViewExpansion.cs, HuntCombatMedia.cs와 필요 신규 런타임 파일이다. 수치·배치는 CODE-009에서 맡는다.
- 기존 순차 방식은 기존 설정과 테스트에서 유지한다. 스테이지의 선택형 `encounterSizes` 배열로 연속 적 정의를 동시 등장 묶음으로 나눈다. 각 적의 위치·체력·예고·타격·사망, 공격/부적 대상 선택과 웨이브 완료를 연결한다.
- `secondaryWindupDelay`는 스테이지별 초기 타격 시점 분산에 사용한다. 검격은 유효 범위 내 가장 가까운 적을, 부적은 가드가 남은 유효 대상 중 가장 가까운 적을 선택한다. 기존 입력과 정산은 유지한다.
- Unity 에디터는 통합 담당이 조작한다. 결과와 재현·제약은 CODE-008 인계에 기록한다.
