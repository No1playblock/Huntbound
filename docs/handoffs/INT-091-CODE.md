# INT-091 1장 바닥·방 왕복 코딩 인계

## 결과
- Codex 코딩 담당 / 2026-11-23. 요청 상태: 통합 대기. 기준 `docs/tasks/INT-091.md`, `INT-090-rounded-chapter.html`, `floor-shapes/mockups/03-asym.png` 및 `INT-091-ART.md`.
- 작업 디렉터리 `D:/StealTheMove`, develop의 기존 dirty 보존. 기준 커밋/최종 파일 SHA·메타는 `evidence/INT-091/code/source-protection.json` 참조. 브랜치 전환/커밋/reset/clean 없음. GAME/TASKS/공용 카드/아트 원본 미수정.
- 1-1~1-6/18방에 울타리·연속 테두리 없는 바닥을 연결했다. 긴 골목/불룩한 하역장/비대칭 타원/둥근 작업대/서가 쪽 오목 바닥/원형 전장으로 구분했다. 승인 목업 한 장을 배경으로 사용하지 않았다.
- 도어의 같은 출구 데이터에서 통로·등·화면 표시·이동 경계를 파생한다. 실제 동↔서와1-5 R1북→R2남의 앞뒤 도보 왕복을 구현했다. 클리어 방은 적0의 탐색 Run으로 복귀하며 원래 승리 증명·HP·보관 공격·최종 완료 조건을 유지한다.
- 실제 Unity Play로 18방 정상 전투/진행과 왕복을 확인했고, 첫 지급/완료 기록의 재처리를 막는다. 아래 검수 범위와 한계를 함께 읽는다.

## 파일 소유와 변경
이 코딩대화가 제품 단독 작성자였다. 하위 소유는 graph(ChapterStage Definition/Session/Presentation 및기존Hash 한 메서드), bounds(Config/Run/Footprint), bakery(Tutorial Session/View/성장 factory), root(환경·메시·ChapterView·제품데이터·임포트·C호환)로 고정했다. 후속 B호환은 graph가 RecoveryProductContent만 맡았다. Unity는 root만 기존 전용 CODE113 사본을 실행했고 공유 Editor는 조작하지 않았다.

- `Huntbound/Assets/Scripts/Delivery/DeliveryConfig.cs`
- `Huntbound/Assets/Scripts/Delivery/DeliveryRun.cs`
- `Huntbound/Assets/Scripts/Delivery/DeliveryWalkFootprint.cs`
- `Huntbound/Assets/Scripts/Delivery/ChapterStages/ChapterStageDefinition.cs`
- `Huntbound/Assets/Scripts/Delivery/ChapterStages/ChapterStageSession.cs`
- `Huntbound/Assets/Scripts/Delivery/ChapterStages/ChapterStageProduct.cs`
- `Huntbound/Assets/Scripts/Delivery/Redelivery/RedeliveryActivitySettlement.cs`
- `Huntbound/Assets/Scripts/Delivery/DeliveryBakeryTraversalDefinition.cs`
- `Huntbound/Assets/Scripts/Delivery/DeliveryBakeryTutorialSession.cs`
- `Huntbound/Assets/Scripts/Delivery/DeliveryBakeryGrowthProduct.cs`
- `Huntbound/Assets/Scripts/Delivery/DeliveryViewBakeryTutorial.cs`
- `Huntbound/Assets/Scripts/Delivery/DeliveryViewEnvironment.cs`
- `Huntbound/Assets/Scripts/Delivery/DeliveryViewWalkFloor.cs`
- `Huntbound/Assets/Scripts/Delivery/DeliveryViewChapterStage.cs`
- `Huntbound/Assets/Scripts/Delivery/RecoveryExpedition/Product/RecoveryProductContent.cs`
- `Huntbound/Assets/Scripts/Delivery/SealProduct/DeliverySealProductCatalog.cs`

데이터/에셋:
- 수정: `ChapterStages/Presentation.json`, `EnemyMotion/Maps.json`의 본편 경로, `SealProduct/Catalog.json`의 검증용 과거 정의 참조. B recoveryResource 경로는 그대로다.
- 신규: `ChapterStages/INT091/` 아래 18환경+18외곽+5본편 variant+BakeryTraversal+FloorSurface shader. 기존 Stage12~16/INT077 변형/환경은 호환용으로 보존했다.
- 신규: `Environment/INT091/` 13PNG/메타. 원본은 `AssetSources/Art/INT-091/`와 SHA가 동일하다. 실제 Unity PPU128/피벗/NPOTNone/Repeat·Clamp/Texture·Sprite/GUID를 검수했다. 1-1/1-3은 적합한 기존 원화를 재사용하고 나머지는 신규 입면·소품을 연결했다.
- 신규: `RecoveryExpedition/Product/History/` 실제 CODE110 입력 10JSON+등록표, `SealProduct/History/CODE110-v1-definition.json` 정확한 과거 canonical 정의. 이 History는 저장 검증용이며 새 출정은 최신 정의를 사용한다.
- 기존메타 보존/새메타 목록은 source-protection에 수록했다. 실제 최종 제품 파일과 CODE113 검수 사본은 모두 바이트 동일하다.

## 표시·이동 계약
- `DeliveryConfig.walkFootprint`는 NonSerialized runtime 옵트인이다. 기존 JSON/실행 해시에 새 경계 필드를 넣지 않는다. 기존 B/C/별도 재배달은 null 경계의 원래 사각형 판정을 유지한다.
- 새 Footprint의 outline과 문 출구로 만든 passage 합집합을 `Run`과 `Mesh`가 공유한다. 오목 다각형/벽 미끄러짐/대시·투사체/큰Tick 최초 이탈을 처리한다. 기존처럼 발 지면 점을 제한하며 새로운 캡슐 반경은 도입하지 않았다.
- 통로의 authored 좌표를 따로 복제하지 않는다. `ForDoors`가 같은 exit, doorWidth와 데이터의 inset/length/extraWidth로 사각형을 파생하고, renderer가 그 실제 배열을 삼각분할한다. 등 위치와 통로 끝 fade도 이 배열에서 파생한다.
- Chapter는 StageDoor exit/arrival를 역방향에서 뒤집어 쓴다. Bakery는 별도 traversal의 같은 한 도어 endpoint를 양방향으로 읽으며 기존 지급용 TutorialDefinition은 바꾸지 않았다.
- 도착 latch는 시간 쿨다운이 아니라 도착 트리거를 실제 걸어서 벗어나야 해제된다. 정지/빠른 반대 입력으로 같은 문이 즉시 재전환되지 않는다. 새 전투 중 출입은 기존대로 잠기고 클리어 후 열린다.
- 1-5 첫 문은 (0,3.15)→다음 방(0,-3.15), 역방향은 아래→위다. 좌우 입면 모듈 사이를 비워 실제 북쪽 통로를 유지했다. 다른 동서 문 ID/방 ID는 그대로다.
- 기존 카메라60도/FOV48/거리9/플레이어 추적과 발 피벗, 기본180도/거리1.5, echo0.9를 유지했다. 기존1-3 R1의 표시0.5만 유지하며 다른 방은 기존 크기다.
- 본편의 저장 범위는 원래 출정 등록·완료 기록이다. 이번 구현이 새 중간 전투 재개 저장을 추가한 것은 아니다. 실행 중 세션은 시작 때 복사한 정의를 유지하고, 디스크의 기존 중단 처리도 유지한다.

## 실제 검증
근거 경로는 모두 `evidence/INT-091/code/` 기준이다. Unity6000.4.7f1/D3D11/1920×1080 전용 CODE113 사본, 합성 입력/공개 전투 명령과 실제 제품 Step/Render 경로를 사용했다. 검수 도구에서 도착 API/강제 피해/승리/좌표 setter로 진행을 건너뛰지 않았다. 과거 실제 기록은 envelope검증 후 **메모리 복사본**만 주입했다. 사용자 실제 저장을 읽거나 고치지 않았다.

| 검증 | 결과 | 원본/범위 |
|---|---|---|
| 변경 전 본편15방 | exit0 / 238 | `before/result.json` — 실제 순차 전투·도보·완료 |
| 변경 전 첫 배달 | exit0 / 113 | `bakery/before/result.json` — 새/기지급 프로필 실제 3방 |
| 최종 경계 모델 | exit0 / 243 | `bounds/model-result.json` — 실제 DeliveryRun 큰/작은 Tick·오목벽·도어·전투 |
| 최종 본편15방 | exit0 / 491 | `after/result.json` — 동서 및1-5남북 도보 왕복·클리어/HP/보관 유지·중복확정0 |
| 최종 첫 배달 | exit0 / 211 | `bakery/after/result.json` — 새/기지급 프로필 3방 왕복·보스 복귀·첫 지급1회 |
| 실제 메시·임포트 | exit0 / 563 | `mesh-import-result.json` — 18방/13PNG/77,526격자·오목3개 |
| 과거 기록 읽기 | exit0 / 141 | `compatibility/result.json` — 실제 CODE110 완료/B Exploring/C·재배달 Eligible 원본 복사 |
| 명시 복구·저장 실패 | exit0 / 48 | `recovery-result.json` — C 원래 지급1회·전/후 실패 재조회·B 포기/최신 재시작·미지해시 거부 |
| 기존 진입 회귀 | exit0 / 202 | `legacy-entry/1920/result.json` — 첫 배달/Main/재배달/B/C/창고 및 C 다음 라운드/오류 |

- Main 15방은 빈 chapter 원장과 실제 기지급 first fixture에서 1-2부터 순차 전투·명시 완료해 다음 임무를 적법 해금했다. 각 임무의 첫2방 클리어 후 뒤로/앞으로 도보 왕복, 마지막 방 정상 전투, 같은 완료 버튼 중복 요청을 검사했다. 새 원장 등록5개/영수증5개이며 반복확정 추가쓰기0, 기존 first/장비/강화 원문 동일.
- Bakery는 새 프로필과 기지급 프로필에서 각각3방을 실제로 진행했다. 2방→1방→2방, 보스방→2방→보스방 복귀 후 원래 첫 지급1회/이미 지급된 보상 추가0/동일영수증 재조회0을 확인했다.
- 실제 메시에 사용한 triangulation을 Reflection으로 검사했다. 18방, 오목3개,77,526 union격자에서 표시 영역과 Contains를 대조했다. 이는 Editor 메시·임포트 검사이며 자연 도보 검수와 분리한다. `.NET` Vector2 stub의36,848 수치 검사는 별도이며 Unity243에 합산하지 않는다.
- 최종 geometry 소스로 Main491/Bakery211를 실행했다. 이후의 B/C 역사 정의 보완은 과거읽기141/명시복구48/기존진입202로 재검증했다. 모든 테스트를 마지막 호환 수정 뒤 전부 재실행했다고 합치지 않는다.

## 과거 저장과 해시 보존
- 실제 CODE110 완료 원본과 진짜 `.bak` 시점 B Exploring/C·재배달 Eligible를 분리해 검수했다. 원본 파일 경로/SHA는 compatibility/result.json과 history manifest에 있다.
- B: 당시 Content/환경/정의 타입은 같았지만 FirstRoom·Sealer 문구가 달라 기존 arc120 기본 설정만으로는 해시를 재현할 수 없었다. 당시 원문 입력 전체를 동결하고 원래 계산식으로 `04a98785…`를 재계산했다. 값 대입/저장 해시 치환/Settlement 엄격 검증 완화 없음. 옛 Exploring은 기존 명시적 무보상 포기 경로이고, 포기 후 새 B는 최신 정의/180도로 시작함을 확인했다.
- C: 당시 입력과 V1 serializer에는 후속 표시 필드 resendInProgress가 없었다. 보존된 원본 소스의 정확한 필드 집합으로 재구성한 canonical JSON의 SHA가 실제 저장의 `6c51fd0a…`와 일치했다. 새 현재 C 정의를 과거 해시로 꾸미지 않았다.
- C의 기존 Exploring/Eligible **읽기**에만 검증된 역사 정의 원문의 SHA를 허용한다. profile/domain/contract/tier/gate/createdRevision/ledger 상태 검사는 유지하며 신규 Register/실행 Require는 여전히 현재 해시만 받는다. 알 수 없는 해시는 쓰기0으로 거부된다.
- C Eligible 읽기만으로 성공/지급하지 않는다. 같은 원래 run의 명시 복구에서만 원래 계약1회 지급, 저장 전 실패와 저장 후 응답 유실 재조회에서 같은 영수증으로 수렴, 재누름 추가쓰기0을 확인했다. B Exploring은 성공 전환/미확인 포기 거부 및 명시 포기 무보상 검사를 통과했다.

## 버그와 실패 보존
1. 큰Tick이 오목 모서리에서 접선 제약이 풀리는 vertex를 지나도 속도를 유지해 작은Tick 결과와 달랐다. MotionBoundary가 이탈뿐 아니라 제약 변화 시점도 분할하도록 수정했다. `bounds/rejected-frame-split/`에 실패103검사와 수정전 소스/로그 보존, 최종243 통과.
2. 새 Bakery 프로필에 과거 chapter 해금 기록을 섞은 검수 fixture가 정상 거부됐다. chapter빈Memory로 도구만 수정하고 재실행했다. `bakery/rejected-fresh-chapter-fixture/` 보존.
3. 과거 B/C pending 정의 불일치는 `rejected-pending-compatibility/`에 최초 실패123검사/로그를 보존하고 위 역사 정의로 보완했다. 최종 읽기141/복구48 통과.
4. 고정 출력 경로를 재사용한 root 실행 실수로 이전 HUD의 `entries/1920/` PNG13개와 JSON을 갱신했다. 과거1920 원본은 복원하지 못했다. 이번 실제202 회귀는 `legacy-entry/1920/`로 분리했고 기존 HUD 보고서에 버전 갱신 안내를 붙였다. 기존1280/standalone2116/HP138/원본백업은 건드리지 않았다. 상세 `evidence-path-correction.md` 참조. 이 문제를 과거 증거 보존 성공으로 보고하지 않는다.

## AI 작업과 사용자 판단
사용자가 다양한 무테 바닥/한 도어 데이터/실제 왕복/클리어·저장 보호를 확정했다. Codex가 모델·경계·렌더러·배치 데이터·임포트·검수 도구·호환 보완을 작성하고 root가 실제 Unity를 실행했다. 아트 대화는 새 원화13종과 기존 재사용 인계를 제공했으며 제품에는 쓰지 않았다. 읽기전용 독립 검토는 실제 전후15PNG/메타/7도어 표본을 대조했다(`visual-review.json/md`). 모델명이 도구에 표시되지 않은 경우 미확인으로 기록한다. 생성 목업·오프라인 수치·메시 probe와 실제 Play 캡처를 구분했다.

## 통합 담당이 할 일과 한계
- 제품 연결은 저장됐다. `docs/reports/INT-091-code.html`, acceptance/source-protection/visual-review를 대조해 공용 카드·TASKS에 통합 대기를 반영해 주세요. ArtLibrary에13PNG 실제 Unity 적용 경로와 이 보고서 연결을 제안한다.
- 이번 실제 Play 기준은1920×1080 합성 입력이다. 물리 단말/터치 제스처/APK/다른 해상도/모바일 성능은 미검증이다. 자동화 예약/상주 루프는 만들지 않았다.
- 원화의 모든 젖은돌·반사/edge잔해/깊은 단면을 재제작한 결과는 아니다. 메시 경계는 깨끗한 다각형이고 재질은 반복된다. 추적 카메라를 유지해 정지 목업처럼 전체 방이 항상 한 프레임에 들어오지 않는다.
- B/C 기존 진입·선택/라운드·오류와 새시작/과거읽기·명시복구를 검수했다. 이번에 B/C 전체 자연 완주를 모두 재실행했다고 주장하지 않는다. 본편18방과 Bakery 첫 지급은 실제 전체 진행했다.
- 과거 HUD1920 캡처 원본 손실은 위와 같이 기록했다. 실제 사용자 저장/코드/GUID를 삭제하거나 초기화한 것은 없다.
- 다음 우선순위는 통합·사용자 실제 화면 확인이다. 새 스테이지/추가 게임 규칙/APK로 범위를 확대하지 않았다.
