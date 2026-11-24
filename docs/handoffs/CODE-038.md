# CODE-038 창고 본선과 격자 검수 진입 분리

## 결과

- 코딩 대화, 2026-11-19. 기준 `D:/StealTheMove`, `develop`, `587bd3eccf48a95ee826664cc9880160c06860ba`와 기존 미커밋 작업본. 타 작업자의 변경은 유지했다.
- 카드 `docs/tasks/CODE-038.md`에 따라 안전 입구→하역 통로(근접)→검수실 앞(혼합)→검수실→감독기실의 본선 5방을 추가했다. 본선은 다음 방향만 허용하고, 전투 중 문을 잠그며, 최종 제압 후 별도 배달 확정을 사용한다.
- 기존 첫 배달과 창고 격자를 보존하고 타이틀에서 별도로 선택한다. 제품 해금·영구 보상·장신구 지급·옛 거점 교체는 구현하지 않았다.
- 요청 상태: **통합 대기**. 담당 소스/데이터 소유권을 반환한다. 통합이 카드 완료 조건을 최종 판정한다.

## 변경 파일과 연결

- `Huntbound/Assets/Scripts/HuntView.cs`: 데이터 기반 두 검수 진입과 검수용 안내, 세 버튼이 들어오는 타이틀 배치.
- `Huntbound/Assets/Scripts/Delivery/DeliveryView.cs`: `OpenRegion(owner, route, closed)`. 활성 다른 모드를 열면 예외로 거절하며 같은 모드는 기존 View를 반환한다. `OpenWarehouse`의 기본 진입은 기존 격자다.
- 같은 폴더 `DeliveryWarehouseSession.cs`: 모드별 맵/설정을 로드하고 공통 전투·HP·보관·재시작을 재사용한다. `ModeId`는 route.id다. `DeliveryEntryRoute`, `DeliveryEntryDefinition`도 이 소유 파일에 둔다.
- `DeliveryRegionDefinition.cs`, `DeliveryRegionRun.cs`: 선택적 `progression=linear`과 방향/목표/체인 검증, 현재 방이 문 a가 아니면 역행 거절. 기존 progression 미지정 맵은 기존 격자 규칙을 사용한다.
- `DeliveryViewWarehouse.cs`: 본선의 다음 문만 표시, 미니맵 생성 제외, 방 목표/최종 확인 표시. 기존 격자 지도·보급·왕복 로직은 유지한다.
- 신규 Resources JSON과 `.meta`: `Delivery/DeliveryEntry`, `Delivery/WarehouseMainRegion`, `Delivery/WarehouseMainEncounters`. 기존 GUID를 교체하지 않았다.
- Entry의 defaultRegionId는 **진입 ID** `accessory-grid`이며 맵 ID와 구별한다. main 진입 `warehouse-main` → 신규 본선 데이터, grid 진입 `accessory-grid` → 기존 WarehouseRegion/Encounters. 본선 조우는 기존 lower/upper/inspect/boss의 스폰·종류·시간을 재사용했다. 설정/목표는 신규 데이터에서 읽는다.

## 실제 검증

Unity 6000.4.7f1의 격리 `evidence/CODE-038/Huntbound`만 실행했다. 규칙은 batchmode/nographics, Play는 batchmode/D3D11·합성 방향/시간/게임 명령과 실제 UI 콜백이다. 공유 에디터·씬은 조작하지 않았다.

| 검사 | 결과 | 근거 |
|---|---|---|
| 기존 지역 규칙/전투 연결 + 신규 진입·단방향·상태 경계 | 202+56+72=330 PASS, exit0 | `evidence/CODE-038/rules.log`, `Code038Rules.cs` |
| 첫 배달 회귀(배치 수정 전) | 112 PASS, exit0 | `first-delivery.log` |
| 기존 격자 지도·보급·왕복·재시작·감독기 완료 | 162 PASS, exit0 | `warehouse.log` |
| 렘 고정 카메라와 실제 이동 거리 기반 걷기 | 1,465 PASS, exit0 | `walking.log`, `walking/` |
| 본선 실제 5방 전투·역행 시도·최종 확정·실패/재시작·두 모드 진입 | 73 PASS, 카메라 6,418샘플, exit0 | `main.log`, `main/`, `Code038MainPlay.cs` |
| 배치 수정 후 첫 배달 재검증 | 112 PASS, exit0 | `first-delivery-after-title-fix.log` |

최종 집계는 규칙330 + Play1,812 = **2,142 PASS**이며 배치 수정 전 첫 배달112 재실행을 중복 합산하지 않았다. 첫 배달/격자/걷기의 게임 로직은 타이틀 배치 수정으로 바뀌지 않았다. 본선 봇은 HP·가드·좌표·적 시간을 직접 바꾸지 않고 무보급으로 실제 전투 4개를 각각 8.080/6.960/10.250/8.420초 모델 시간에 제압했다. 이 수치는 합성 입력의 결과이며 난이도/사람 완주 시간 평가가 아니다. 별도 출정에서 실제 적 공격으로 HP0 패배, 새 RunId·입구·HP100·빈 보관·방 상태 초기화와 과거 토큰 거절을 확인했다.

`main/title-settled-16x9.png`, `title-settled-20x9.png`의 세 버튼 패널 내/비중첩 검사를 통과했다. 직접 연 이미지: 위 16:9 타이틀, `first-delivery-after-title-fix/lem-title-return.png`(20:9), `main/main-inspection-20x9.png`, `main/main-supervisor-cleared-confirmation.png`, `main/main-restarted-entry-20x9.png`, `walking/warehouse-upper-walking-20x9.png`. 목표·마지막 확인 버튼·입구 재시작과 본선 지도 미표시를 확인했다. 모든 캡처를 열었다고 주장하지 않는다.

Unity 시작 Search 인덱서의 `ArgumentOutOfRangeException`(main.log의 UnityEditor.Search.SearchDatabase 스택)과 라이선싱 진단은 남아 있으므로 콘솔 무오류를 주장하지 않는다. 전용 검사는 모두 끝까지 수행하고 exit0이었다. `verified-files.json`은 원본/격리 검증본 18파일 SHA256 일치를 기록한다. 기존 FirstRoom/WarehouseRegion/WarehouseEncounters JSON은 CODE-037 검증본과 해시가 같다.

신규 규칙의 zero-enemy/HP snapshot은 명시된 **모델 fixture**이며 실제 전투 완주 증거와 구별한다. 걷기 검사에도 reflection-bound 적/프로필 fixture가 포함된다. 저장 검사는 기존 키 읽기 전후 일치까지만 확인한다. 영구 지급 전체의 동적 검증을 주장하지 않는다.

원본 `Assets/Editor/Delivery/DeliveryPlayVerify.cs`의 타이틀 검사에는 버튼 2개가 고정돼 있다. 카드 범위 밖이므로 원본을 수정하지 않고 **격리 사본만** `1 + entries.Length`와 두 진입 존재 검사로 조정했다. 통합에서 테스트 소유권을 배정해 원본 계약도 갱신해 달라.

## 발견 및 수정

타이틀 복귀 20:9 캡처에서 새 검수 버튼이 화면 아래로 밀렸다. 원인은 기존 `.title-start`의 높이86/위여백52가 세 버튼에 누적된 배치였다. `title-before-layout-fix.png`에 수정 전을 보존했다. 담당 HuntView 안에서 타이틀 위 위치와 제목·버튼 높이/여백을 줄였다. 스타일시트는 수정하지 않았다. 수정 후 두 화면 비율의 패널 내/비중첩 검사와 첫 배달112 회귀가 통과했다.

## AI 작업과 사용자 판단

기획·통합이 카드에서 5방 순서와 검수 진입 분리를 채택했다. AI Codex(정확한 모델명 미확인)가 담당 소스/데이터·격리 테스트를 작성하고 실행했다. 하위 코딩 에이전트는 전용 규칙/본선 Play 테스트만 작성했다. 사용자 손 조작·체감 승인이나 사용자가 말하지 않은 판단 이유를 대신 기록하지 않는다.

## 통합과 남은 한계

GAME/TASKS/다른 작업 카드는 수정하지 않았다. 통합에서 최종 플레이와 상태 판정을 수행하고 본선 검수 경로를 공지한다. 기존 격자의 고정 카메라에서 미니맵이 오른쪽 적/사선을 일부 가리는 CODE-037 한계는 남아 있다. 본선은 미니맵을 만들지 않는다.

Android/APK·물리 터치·모든 안전영역·저사양 성능·영구 정산/해금은 미검증이다. C07 무기 머리의 실제 접촉 외형 승인은 별도이며 이번 모드 분리로 충족했다고 주장하지 않는다. 다음 우선순위는 본선 사용자 검수와 별도 카드의 제품 진입/영구 보상 경계다.
