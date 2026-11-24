# CODE-030 제방 창고 화면·문 이동·미니맵 연결

## 결과

2026-11-18 KST, 코딩 담당 Codex 작성. `D:/StealTheMove`, `develop`, 기준 `587bd3e` 위 기존 변경을 보존했다. [작업 카드](../tasks/CODE-030.md), CODE-028/029, INT-042, DES-051 확정 절, GAME/TASKS, 코딩/RPG 지침과 AI_VERIFICATION_GUIDE를 읽었다. Unity UI/UI Toolkit 스킬을 적용하고 기존 UI Toolkit 화면을 확장했다. **구현·격리 검증을 마쳐 통합 대기와 파일 반환을 요청한다.** 공유 씬·아트 원본·GAME/TASKS·자동화는 수정하지 않았다.

사용자가 요청한 별도 창고 출정과 실제 문 이동·양 갈래·보급·재방문·패배 새 출정·미니맵을 연결했다. AI가 코드/조우 설정/검사와 격리 Unity 실행·캡처 검토를 수행했다. 사용자의 직접 플레이나 외형 승인으로 보고하지 않는다. 전용 원거리·보스 패턴은 **미연결**이며 모든 전투는 현재 순찰기 dash를 재사용하는 검수용 임시 조우다. 화면에도 이를 명시한다.

## 실제 변경

| 파일(Huntbound/Assets 기준) | 변경 |
| --- | --- |
| `Scripts/HuntView.cs` | 기존 첫 배달을 유지하고 `warehouseStart`라는 별도 창고 검수 출정 버튼 추가. 두 출정 모두 렘 타이틀로 돌아온다. |
| `Scripts/Delivery/DeliveryRun.cs` | 기본값 false인 NavigationOnly 옵션 추가. 안전/제압 방에서 적 없이 이동하며 빈 적 목록으로 잘못 승리하지 않는다. 이 상태의 공격/흡수/회피는 수락하지 않는다. 기존 전투 생성 경로는 유지. |
| `Scripts/Delivery/DeliveryWarehouseSession.cs` + `.meta` | 지역·전투 어댑터·현재 이동/전투 Run을 운영한다. 실제 지면 위치로 문 트리거 검사→전이 준비/구 전투 정리/commit→도착 배치/최초 조우 생성. 보급·완료·재시작 연결. |
| `Scripts/Delivery/DeliveryView.cs` | 기존 표식/아트/포인터 렌더링을 재사용해 OpenWarehouse 모드 연결. 입력 큐에 수집 당시 방 토큰을 붙이고 전투 전환 시 포인터 캡처·예약·이동을 초기화한다. |
| `Scripts/Delivery/DeliveryViewWarehouse.cs` + `.meta` | 지역 HUD, 실제 문 위치의 지상 띠·안내, 보급 위치/버튼, 별도 완료 버튼, 우측 하단 미니맵. 기존 View의 partial 파일로 분리. |
| `Resources/Delivery/WarehouseEncounters.json` + `.meta` | 방별 임시 적 위치·초기 예고 지연과 지역 UI 문구/미니맵 간격·보급 근거리 반경. 스폰 수/좌표/참조 검사. |
| `Resources/Delivery/Warehouse.uss` + `.meta` | 지역 전용 미니맵·문 안내·보급 버튼 스타일. 기존 FirstRoom USS는 유지. |
| `Editor/Delivery/DeliveryWarehousePlayVerify.cs` + `.meta` | 신규 지역 Play 검사. 독립 하위 코딩 담당이 초안을 작성했고 부모가 지도 배치/완료 검사를 보완했다. |
| `Editor/Delivery/DeliveryPlayVerify.cs` | INT-042의112검사와 아이콘/포인터 검사를 보존하고 타이틀 기대값만 기본 첫 배달+별도 창고 두 버튼으로 갱신. |

INT-042의 DeliveryConfig·FirstRoom JSON/USS·PNG·meta는 변경하지 않았다. WarehouseRegion.json의 9방/9문과 확정 수치도 그대로 사용한다. [수정 전 파일](../../evidence/CODE-030/before/), [검증본 해시14건](../../evidence/CODE-030/verified-files.json).

## 플레이 연결

1. 기본 Hunt 씬에서 **제방 창고 · 검수 출정**을 선택한다. 기존 **첫 배달 시작**은 그대로다. 창고는 입구에서 시작하고 방 경계의 문 띠/방향·목적지 안내까지 걸어가면 자동 통과한다. 미니맵 탭으로 이동하지 않는다.
2. 분기점에서 북쪽은 UPPER→SHELF→INSPECT, 남쪽은 LOWER→YARD→INSPECT다. SHELF 북쪽에서 SUPPLY를 왕복할 수 있다. FORK–INSPECT 인접 벽에 문은 없다. 전투 중 문은 잠기며 전원 제압 후 열린다.
3. 안전/제압 방은 이동만 가능하다. 최초 전투 방에서는 기존 소인봉2타·회피·화면 흡수/착지 해제/재발송을 사용한다. 제압 후 새 이동 Run으로 바꾸고 HP/미사용 보관은 지역 관리자에서 복원한다. 제압 방 재방문에는 적을 만들지 않는다.
4. 보급실 중앙 표시 가까이에서 보급 버튼을 사용한다. 최대HP30% 내림, 최대HP 상한, 출정당1회다. 만피·먼 거리·사용 후에는 소비하지 않는다. 실제 사용 뒤 현재 이동 Run의 HP도 갱신한다.
5. 검수실 제압 때만 보스 칸/통로가 공개·개방된다. 마지막 방은 HP120/가드48을 가진 **임시 순찰기1기**다. 제압하면 별도 **검수 출정 마치기**로 완료한다. 완료/실패 상태에는 이동/전투를 닫고 타이틀 또는 입구부터 새 출정으로 이어진다. 보상은 지급하지 않는다.
6. 미니맵은 실제 MapSnapshot의 발견 방·명시 간선만 그린다. 현재 테두리, 방문 채움, 제압 색, 보급/끝방 기호, 잠김x를 구별한다. 컨테이너/노드/간선/범례는 PickingMode.Ignore다. 실제 위험 범위나 문 위치를 지도 배치에 맞춰 이동시키지 않는다.

## 실제 검증

Unity **6000.4.7f1**, 격리 `evidence/CODE-030/Huntbound`. 원본의 최신 Assets/Packages/ProjectSettings를 복사해 CODE-029 코어와 INT-042 아트를 함께 검증했다. Library는 기존 프로젝트 캐시를 통째로 이식하지 않고 INT-042의 PackageCache만 복사해 새로 임포트했다. 공유 Unity/원본 Library는 조작하지 않았다.

모든 Play 프로세스에 DELIVERY_PLAY_EVIDENCE를 **CODE-030 하위 경로로 명시**했다. 첫 배달은 `first-delivery/`, 지역은 `warehouse/`로 분리했다. 이전 작업 캡처를 저장 대상으로 사용하지 않았다.

| 명령/검사 | 최종 실제 결과 |
| --- | --- |
| `-batchmode -nographics -quit -executeMethod WarehouseRegression.Run` | 종료0, **478 PASS**: 전투166+공격54+지역202+연결56. wrapper는 격리 프로젝트에만 존재. [rules.log](../../evidence/CODE-030/rules.log) |
| `-batchmode -force-d3d11 -executeMethod DeliveryWarehousePlayVerify.Run` | 종료0, **DELIVERY WAREHOUSE PLAY162 PASS**. [warehouse-play.log](../../evidence/CODE-030/warehouse-play.log) |
| `-batchmode -force-d3d11 -executeMethod DeliveryPlayVerify.Run` | 종료0, **DELIVERY PLAY112 PASS**. 최신 표식/순찰기와 단독 첫 배달·화면 흡수·해제·재발송·완료·귀환 회귀. [first-delivery-play.log](../../evidence/CODE-030/first-delivery-play.log) |
| 실제 경로/문 | 이동 Tick의 방향 벡터로 문까지 걸어 입구→분기점→LOWER→왕복→YARD→INSPECT, 새 출정의 UPPER→SHELF→SUPPLY 왕복→INSPECT→끝방을 진행. 도착 앵커·잠금·제압·재생성0·HP/보관 유지 검사. 텔레포트/적HP0 대입 없이 현재 규칙으로 처치. |
| 보급/완료/실패 | 실제 공격으로 HP 감소 후 근거리 보급 버튼1회. 임시 끝방을 실제 제압하고 완료 버튼1회. 별도 새 출정에서 실제 적 피격으로 실패 후 입구 새 Guid/초기 HP/빈 보관/방·보급 초기화, 이전 토큰 거절. |
| UI/비율 | 1280×720·1600×720에서 snapshot과 노드/간선 일치, 보스 숨김/공개, picking Ignore, 지도 칸이 범례와 겹치지 않고 패널 안에 있음, 행동 버튼과 간격 확인. |

이동 검수는 세션의 실제 이동 경로에 방향을 입력하며, 조이스틱의 실제 손 입력 검수는 아니다. 지역 타이틀/보급/완료/재시작 버튼은 화면의 Button에 연결된 실제 클릭 콜백을 호출했다. 기존 특수 검사는 패널 picking과 합성 PointerDown/Up이다. 지역 전투 봇은 현재 거리/접촉 예측과 정상 공격·회피·흡수·재발송 입력만 사용하며 플레이어/적 HP·위치·공격 시각을 직접 바꿔 승리시키지 않았다. [상세 검사 기록](../../evidence/CODE-030/tests-notes.txt)

직접 연 캡처: [입구16:9](../../evidence/CODE-030/warehouse/warehouse-entry-16x9.png), [보급 사용20:9](../../evidence/CODE-030/warehouse/supply-used-20x9.png), [임시 끝방](../../evidence/CODE-030/warehouse/temporary-final-encounter.png), [검수 출정 완료](../../evidence/CODE-030/warehouse/warehouse-completed.png). [실패 뒤 입구](../../evidence/CODE-030/warehouse/failed-run-restarted-at-entry.png)와 첫 배달 증거는 해당 하위 폴더에 있다. 원본14파일과 실행 복사본 해시가 일치하고 diff 공백 검사를 통과했다.

## 발견·수정

- 첫 지역145검사는 통과했으나 캡처에서 미니맵 하단 칸/범례 겹침과 남쪽 문 안내 잘림을 발견했다. 고정 그리드가 flex 축소된 것이 원인이었다. 지도 높이와 grid flex-shrink를 조정하고 안내 문자만 화면 안/미니맵 밖으로 보정했다. 실제 문/위험 좌표는 유지했다. [수정 전 캡처](../../evidence/CODE-030/before-layout/), [당시 로그](../../evidence/CODE-030/warehouse-before-map-layout.log).
- 안정된 UI 프레임에서 칸 경계·범례 비중첩·행동 버튼 간격 검사를 추가해153건을 통과했다. 이후 임시 끝방 제압/완료 및 완료 후 새 출정·실패 흐름까지 보완한 최종162건도 통과했다. 검사 실패를 숨기기 위해 게임 수치를 낮추지 않았다.
- Play 로그 시작에 기존 UnityEditor.Search.SearchDatabase 초기화 ArgumentOutOfRangeException1회가 있다. 게임 코드 스택은 아니며 이후 모든 검사와 종료0을 확인했다. 콘솔 무오류로 보고하지 않는다. USS 파싱/컴파일 오류 및 검사 실패는 최종 로그에 없다.

## 반환·남은 작업

이 카드의 런타임/설정/검사 파일을 반환한다. 통합은 CODE-030과 INT-042 결합 결과로 기본 씬의 두 진입을 확인하고 GAME/TASKS 상태를 갱신할 수 있다. 자동 전이는 모든 리소스·조우 설정이 미리 유효한 동기 방식이다. 추후 비동기 씬 로딩을 붙이면 CODE-028 준비/취소 경계를 유지해야 한다.

**전용 원거리·보스 패턴, 방 내부 선반/장애물·전용 배경, 본선 보상·성장·영구 저장은 후속이다.** 현재 조우는 전 구역 순찰기이며 감독기 고유 아트나 충격파를 완성한 것이 아니다. 공급/보스 수치는 초기 검수값으로만 사용했다. 경로 완주 봇의 성공을 수동 플레이 난도·가독성 승인으로 해석하지 않는다. 실제 Android·손 입력·멀티터치·성능·대상 빌드는 미검증이고 APK 추출/배포는 하지 않았다.

다음 우선순위는 **수동 플레이로 문 접근/맵/다중 위협을 확인한 뒤 전용 원거리1종 또는 보스 패턴1종을 별도 카드로 배정**하는 것이다. 규칙·화면 골격이 연결됐으므로 새 기능을 무한 확대하지 않고 제출용 필수 범위를 통합이 결정한다.
