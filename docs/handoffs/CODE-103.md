# CODE-103 제빵소 첫 방 골목 환경 적용·검증

## 최신 결과 · 첫 방 필터와 제품 적용 완료

2026-11-20 KST. 통합이 추가한 `DeliveryViewEnvironment.cs` renderer/placement DTO 작성권으로 선택적 Bakery 방 필터를 구현했다. **격리 사전 검증 후 실제 제품 BakeryFirstRoom.json에 적용했으며, 새 프로세스의 최종 제품 검수도 통과했다. 통합 대기 요청·작성권 반환.** 아래 공용 연결 요청/미적용 기록은 승인 전의 재현 이력으로 보존한다.

### 실제 제품 변경과 정책

| 파일 | 변경·보존 |
| --- | --- |
| `Huntbound/Assets/Scripts/Delivery/DeliveryViewEnvironment.cs` | placement DTO에 선택적 `bakeryRoomIds`와 null/빈 배열의 기존 표시 정책 추가. null/공백/중복 항목이 들어간 공급 필터는 Validate에서 거절. 활성 root의 자식을 placement 생성 순서대로 **매 Render에서** 현재 Bakery 방과 대조하므로 cached root 재사용·재시작에도 갱신 |
| `Huntbound/Assets/Resources/Delivery/Environment/BakeryFirstRoom.json` | 원래4개 배치/arena/standalone/기본 바닥 정책 보존. 신규13개에만 `bakeryRoomIds:["BAK_T01"]`를 넣어 외곽 지면·큰 입면·전후경 연결. 먼 윤곽 정렬-150 포함 |
| `.../Environment/BakeryAlley103/` PNG10개·메타/폴더 메타 | 앞 회차의 실제 ART-072 임포트 유지. 원본 PNG/기존 meta 변경0 |
| [scoped/](../../evidence/CODE-103/scoped/) | 승인 전 코드/JSON 사본·변경 patch·필터 후보·현재 제품 복제·검수·520개 입력 대조 |

필터가 **없거나 빈 배열이면 기존처럼 표시**한다. 필터가 있으면 `Bakery.CurrentRoomId`의 대소문자 포함 정확한 일치만 허용한다. **Bakery가 없는 standalone 독립 진입에서는 scoped 신규13개를 숨기고 원래4개만 표시**한다. Warehouse/C/ChapterStage의 기존 별도 환경 등록·선택은 유지하며 그 필터 없는 배치는 그대로 보인다. 특정 `BAK_T01` ID는 renderer 코드에 하드코딩하지 않고 JSON에만 둔다. 필터와 신규 JSON을 함께 배포해야 하며, 필터를 모르는 이전 코드에 새 JSON만 연결하지 않는다.

기존 `DeliveryView.cs`, C/Chapter partial·원본 창고/적 설정·첫 보상/저장 writer·카메라/충돌/이동 경계는 수정하지 않았다. 필터는 scenery GameObject 활성만 바꾸며 배우·전투·문 판정을 변경하지 않는다. 기존 `BakeryFirstRoom.json.meta`와 환경 C# meta도 보존했다.

### 실행과 결과

전용 `evidence/CODE-103/scoped/evidence/CODE-093/Huntbound`에 그 시점 현재 제품을 새로 복제했다. C의 기존 격리 guard 접미사를 만족시키는 별도 경로이며 C guard나 메뉴를 수정하지 않았다. 공유 Editor/MCP·실사용 저장·APK를 사용하지 않았다. 현재 View는 CODE-102 훅이 포함된 SHA256 `983D97F9639C335D437466132F1285C21B1C5DC18D4D5831EB55C540F83C5537`로 최종 제품/사본이 일치한다.

| 실행 | 실제 결과 |
| --- | --- |
| 제품 JSON 적용 전 [preflight](../../evidence/CODE-103/scoped/preflight/result.json) | **189회 단언·54PNG·frame11705·프로세스22008 종료0·acceptance=true**. 이때 제품 JSON은 원본이었고 사본에만 필터 후보를 넣었다 |
| 제품 JSON 반영 후 새 프로세스 [final](../../evidence/CODE-103/scoped/final/result.json) | **189회 단언·54PNG·frame13720·프로세스18816 종료0·acceptance=true**. 실제 제품 파일을 사본에 다시 받아 검증 |
| [최종 입력 대조](../../evidence/CODE-103/scoped/final/verification.json) | 기록한 제품 C#/JSON/meta **520개가 현재 제품과 실행 사본에서 모두 일치**, 소유 레이아웃 이외의 동시 외부 변경0. 원래4개 placement 보존·신규13개 필터 정확·PNG 원본/제품/사본 일치 |

동일 조건 두 실행을 합산해378개의 독립 기능으로 표시하지 않는다. 반복 공격 버튼 검사가 포함된 단언 수다. [최종 로그](../../evidence/CODE-103/scoped/final.log), [종료0](../../evidence/CODE-103/scoped/final/exit.json), [events](../../evidence/CODE-103/scoped/final/events.txt)가 실제 근거다.

- **T01:** 새13개/기존4개 활성. 실제 Update의 정상 도입·스킵, 기본 수치 전투·제압 후 출구 통과 확인.
- **T02/T03:** 새13개 활성 수 **각0**, 기존4개는 유지. 실제 세 방 전투와 문 이동으로 확인했고 양 화면비 캡처를 남겼다.
- **같은 View 재시작:** T02에서 실제 재시작 버튼→T01·HP100·도입 생략·새13개 복구. 다시 T02 이동 시 새13개0으로 재평가됨.
- **standalone:** Bakery 세션 없음·새13개0·기존4개 유지.16:9/20:9 확인.
- **Warehouse/실제 MAIN_1_2/C:** 새 장식0, 각 원래 환경 유지. C는 별도 root1·기본 바닥 숨김·기존 자식 sprite 전체 활성. **C/창고는 진입·환경 회귀이며 전체 완주 검사는 아니다.**
- 필터 데이터의 null 원소/공백/중복은 실제 Validate 거절을 확인했다. 필터 전체 누락/빈 배열은 허용해 기존 데이터가 숨지 않는 정책을 확인했다.

### 전후·방 전환·재시작 증거

| 검수 위치/상태 |16:9 |20:9 |
| --- | --- | --- |
| 시작·같은 모델/카메라 전후 | [전](../../evidence/CODE-103/scoped/final/start-1280-before.png) · [후](../../evidence/CODE-103/scoped/final/start-1280-after.png) | [전](../../evidence/CODE-103/scoped/final/start-1600-before.png) · [후](../../evidence/CODE-103/scoped/final/start-1600-after.png) |
| 중앙·같은 모델/카메라 전후 | [전](../../evidence/CODE-103/scoped/final/middle-1280-before.png) · [후](../../evidence/CODE-103/scoped/final/middle-1280-after.png) | [전](../../evidence/CODE-103/scoped/final/middle-1600-before.png) · [후](../../evidence/CODE-103/scoped/final/middle-1600-after.png) |
| 출구 접근·같은 모델/카메라 전후 | [전](../../evidence/CODE-103/scoped/final/east-exit-1280-before.png) · [후](../../evidence/CODE-103/scoped/final/east-exit-1280-after.png) | [전](../../evidence/CODE-103/scoped/final/east-exit-1600-before.png) · [후](../../evidence/CODE-103/scoped/final/east-exit-1600-after.png) |
| T02 필터 적용 | [새 장식0](../../evidence/CODE-103/scoped/final/room2-filtered-1280.png) | [새 장식0](../../evidence/CODE-103/scoped/final/room2-filtered-1600.png) |
| T03 필터 적용 | [새 장식0](../../evidence/CODE-103/scoped/final/room3-filtered-1280.png) | [새 장식0](../../evidence/CODE-103/scoped/final/room3-filtered-1600.png) |
| 같은 View 재시작 | [T01 복구](../../evidence/CODE-103/scoped/final/restart-room1-1280-after.png) | [T01 복구](../../evidence/CODE-103/scoped/final/restart-room1-1600-after.png) |
| standalone 정책 | [기존4개](../../evidence/CODE-103/scoped/final/standalone-baseline-1280.png) | [기존4개](../../evidence/CODE-103/scoped/final/standalone-baseline-1600.png) |
| C 별도 전장 | [기존 C](../../evidence/CODE-103/scoped/final/c-dedicated-environment-1280.png) | [기존 C](../../evidence/CODE-103/scoped/final/c-dedicated-environment-1600.png) |

정상/스킵 종점·실제 빨강/보라 예고·남서/북동·제압 후 열린 출구도 final 폴더에 있다. 전후 촬영의 위치 고정 fixture와 제어된 모델 시간의 UI 전투라는 기존 검증 방식을 유지했다. 이를 실제 터치 주행/사람의 수동 완주로 보고하지 않는다. 도입 정상 재생은 실제 Update를 기다렸다. 제품 입력과 소유 파일/메타를 대조한 [Audit.ps1](../../evidence/CODE-103/scoped/Audit.ps1)은 재실행 가능하다.

### 인수·남은 한계

코드/제품 JSON은 이미 함께 적용되어 별도 수동 씬 연결이 필요 없다. 통합은 카드의 필터 정책/위 증거를 인수하고 GAME/TASKS를 갱신하면 된다. [renderer patch](../../evidence/CODE-103/scoped/renderer-change.patch), [layout patch](../../evidence/CODE-103/scoped/layout-change.patch), [실제 적용 기록](../../evidence/CODE-103/scoped/product-applied.json)을 남겼다. `preflight/`와 이전 누출 재현 100/150회 증거는 덮어쓰지 않았다.

큰 입면·원래 차양과 기존 HUD의 일부 겹침, 약91.01MiB의 Windows Editor 텍스처 메모리 합계·실제 모바일 압축 미검증, 기존 SearchDatabase 예외/빈 씬 AudioListener 경고는 아래 이력과 같다. 모든 픽셀/상황의 무가림·전체 C/창고 완주·물리 멀티터치·오디오·실기기·APK는 미검증이다. **필수였던 첫방 한정 연결과 누출 수정은 이번 회차에서 해결**했다. 다음 우선순위는 모바일 실제 입력/텍스처 압축·메모리 확인이며 새 기능을 추가하지 않는다. AI가 승인 범위의 필터·후보/제품 반영·검수·인계를 작성했고 사용자 승인 이유·사람 체감은 추정하지 않았다. 시작/인계 때 AI_VERIFICATION_GUIDE를 확인했다.

## 이전 인계 이력 · 선택 필터 승인 전

2026-11-20 KST, 콘텐츠제작 Codex. `D:/StealTheMove`, develop / `587bd3e` 위 기존 변경 보존. [CODE-103 카드](../tasks/CODE-103.md), [ART-072](ART-072.md)에 따라 실제 PNG10장과 신규 메타를 `Huntbound/Assets/Resources/Delivery/Environment/BakeryAlley103/`에 임포트했다. **원본 BakeryFirstRoom 제품 JSON은 유지하고, 후보의 격리 Unity 검수·가림 문제 재현을 마쳤다. 제품 첫방 전용 적용에는 공용 환경 선택 연결이 필요하다.** 공용 View/환경 partial·다른 방·사용자 저장·공유 Editor·APK는 수정하지 않았다.

## 먼저 인계하는 실제 재현과 필요한 소유권

현재 공용 `DeliveryViewEnvironment.cs`의 `PrepareEnvironment()`는 `Warehouse == null`이면 standaloneLayout 하나를 읽고, `RenderEnvironment()`는 동일 조건에서 `layout.standalone`만 검사한다. **Bakery.CurrentRoomId를 검사하지 않는다.** 따라서 BakeryFirstRoom JSON에 새 외곽을 추가하면 첫 배달의 세 방 전부에 나타난다. 데이터의 standalone 정의는 roomIds가 비어야 하므로 기존 roomIds만 바꿔 첫방으로 제한할 수도 없다.

실제 최신 제품 사본 `evidence/CODE-103/Huntbound`에서 **후보 BakeryFirstRoom**으로 첫 배달3방을 기존 수치·실제 입력/모델 시간·문 이동으로 완료했다. **BAK_T02와BAK_T03에 각각 새 장식13개가 활성**임을 재현했다. 첫 실행은 **100개 검수 단언·44PNG·frame13079·프로세스25220 종료0**이다. 종료0은 재현 절차가 끝났다는 뜻이며 **`acceptance=false`**다. [result.json](../../evidence/CODE-103/run/result.json), [events.txt](../../evidence/CODE-103/run/events.txt), [room2](../../evidence/CODE-103/run/room2-candidate-leak-1600.png), [room3](../../evidence/CODE-103/run/room3-candidate-leak-1600.png)가 근거다. 실제 창고·제품1-2에는 새 장식0이며 별도 stage 환경이 유지됐다.

공용 파일 소유자는 다음 중 최소 연결을 결정해야 한다. **추천은 placement별 선택적 Bakery room 필터**다. 기존4개 placement는 전 방에서 유지하고, 새 `art103-*`만 `BAK_T01`에서 활성화하는 외부 데이터 필드를 추가해 방 전환 Render에서도 다시 평가한다. 기본/누락 필드는 기존 동작을 유지해야 한다. 적용 지점은 `DeliveryViewEnvironment.cs`의 placement DTO 및 `RenderEnvironment()`의 root 생성/활성 갱신 부분이다. 새 모드·카메라·전투 경계 변경은 필요하지 않다. 이 담당은 해당 공용 필드/분기나 임시 런타임 우회 코드를 수정하지 않았다. **공용 필터가 승인/적용·검증되기 전에는 제품 BakeryFirstRoom 후보를 덮어쓰지 않는다.**

## 소유 산출물

- 신규 제품 PNG10장/메타 및 폴더 메타: `Huntbound/Assets/Resources/Delivery/Environment/BakeryAlley103/`. ART-072 원본 바이트를 그대로 복사. 기존 GUID/meta·원화 수정0.
- [before-layout.json](../../evidence/CODE-103/before-layout.json): 제품 BakeryFirstRoom 수정 전 원문. 원래4개 placement/arena(4.5,3)/standalone을 보존.
- [candidate-layout.json](../../evidence/CODE-103/candidate-layout.json): 실제 제품 환경 스키마 후보. 원본4개+새13개=17개 placement. **제품에 아직 미적용**. 기존 위치/스케일/바닥·입면·차양·모래주머니와 전투 범위 불변.
- [candidate-v1-layout.json](../../evidence/CODE-103/candidate-v1-layout.json): 첫 실행 후보. 최종 후보에서 먼 지붕의 sort만 보정해 후속 재검증.
- [import-manifest.json](../../evidence/CODE-103/import-manifest.json): 원화/제품 파일·바이트 해시·피벗·PPU.
- [Prepare.ps1](../../evidence/CODE-103/Prepare.ps1), [Code103AlleyPlay.cs](../../evidence/CODE-103/Code103AlleyPlay.cs), [Run-Play.ps1](../../evidence/CODE-103/Run-Play.ps1): 현재 runtime Assets/meta·설정의 별도 복제/검수. 공유 Editor를 건드리지 않고 빈 씬의 메모리 전용 저장으로 실행. 기존 baseline/성공 결과가 있으면 중단해 증거 덮어쓰기 방지.

## 임포트·배치 판단

`create-game-assets`의 기존 자산 검사/엔진 임포트 절차를 적용했고 ART-072 접촉판을 직접 열었다. 새 이미지 생성/편집은 하지 않았다. 기존 제빵소 TextureImporter를 참조해 PPU128, FullRect, Bilinear, mipmap 없음, sRGB·무압축 설정을 사용했다. 투명 입면/소품9종은 하단 중앙 피벗, 먼 지붕은(.5,.0416667), 외곽 포장은 중심 피벗/Repeat다. 원화 피벗을 임의 중앙으로 바꾸지 않았다.

큰 입면·먼 윤곽은 월드 수직XY이며 배우의60도 billboard 회전을 적용하지 않는다. 외곽 포장은XZ/y-.02/40×32이며 기존9×6 전투 바닥·황금 경계보다 뒤에 표시한다. 새 Collider/이동 범위/경계/출구는 없다. 신규 낮은 전경만 ART-072의 외곽 좌표와 depth 정렬을 사용한다. 사용하지 않은 원화를 기존 PNG 교체로 끼워 넣지 않았다.

첫 실제 렌더에서 먼 지붕 base sort-180에 z4.5의 depth 정렬-45가 더해져 최종-225가 됐고, 외곽 지면-200 뒤에 가려지는 문제가 확인됐다. **후보의 먼 지붕 base sort를-150(최종-195)**으로 바꿔 외곽 지면보다 앞·기존 전투 바닥보다 뒤에 놓았다. 후속 실제 렌더에서 먼 윤곽이 보이는 것을 직접 확인했다. 다른 위치/원본 PNG/공용 정렬 코드는 바꾸지 않았다.

## 실제 검증 방식·남은 범위

첫 실행에서 같은 모델 위치/시간/HP와 같은 카메라에서 기존4개 배치와 신규 후보를 교대로 렌더해 **16:9(1280×720)/20:9(1600×720)** 전후를 저장했다. 시작(-2.8,0)·중앙(0,0)·동쪽출구 접근(3.7,0), 남서/북동 표본, 실제 보라/빨간 돌진 예고, 도입·스킵 종점·제압 후 열린 출구를 포함한다. 촬영 중 View Update를 멈추고 위치를 fixture로 고정했으며 이것을 실제 터치 주행 영상으로 보고하지 않는다. 카메라는 실제 View.Render의 현재60도 추적식을 사용했다.

도입 정상 재생은 실제 Update/unscaled 시간으로 기다렸다. 전투/문 전이는 기존 공격/회피 UI 콜백과 실제 모델을 제어된 시간으로 진행했으며 적 HP/승리/타이머를 주입하지 않았다. 프로필·성장·legacy·새 장 완료는 모두 명시 주입한 **메모리 전용 store**다. 실제 사용자 저장이나 타이틀 기본 프로필은 읽지 않았다. 첫 배달 완료 영수증 뒤 실제 `OpenChapterStage(MAIN_1_2)`와 창고 진입을 실행했다. 실제 물리 터치·오디오·실기기·Android/APK는 미실행이다.

시작/출구·북동 후보 PNG를 직접 열어 확인했다. 원래 차양과 목표 HUD의 부분 겹침은 ART-072가 지적한 기존 상태이며, 새 입면 때문에 렘/자루/차양을 전부 덮는 문제는 해당 표본에서 보이지 않았다. 모든 위치/전조의 픽셀 단위 무가림이나 성능을 증명하지 않는다. Unity SearchDatabase 시작 예외는 남아 Console 오류0으로 보고하지 않는다.

공용 연결 후 실제 수락 조건은 `BAK_T01의새13개 활성`, `BAK_T02/03의새13개 비활성·원래4개 유지`, `창고/신규1-2 새13개 없음`, 정상/스킵·전투/출구·양 화면비 가림·경계 불변이다. 그 후 이 담당의 최종 candidate를 제품 BakeryFirstRoom에 반영하고 같은 검수로 재확인한다. 이번 기록은 아직 **CODE-103 최종 완료 요청이 아니다**. AI가 임포트·후보·검수·재현·인계를 작성했으며 사용자 체감/최종 승인을 추정하지 않는다. 작업 시작/인계 때 AI_VERIFICATION_GUIDE를 확인한다.

## 최종 후보·CODE-102 결합 v3의 실제 결과

Unity6000.4.7f1 / Windows / 숨김 batch D3D11 /worker2, 전용 프로젝트만 실행. **150회 단언 통과·frame13641·PNG44개·프로세스1980 종료0**. [최종 result](../../evidence/CODE-103/run-v3/result.json), [최종 events](../../evidence/CODE-103/run-v3/events.txt), [로그](../../evidence/CODE-103/play-v3.log), [종료](../../evidence/CODE-103/exit.json)를 참조한다. 첫100회와 합산해250개의 독립 기능이 통과했다고 표시하지 않는다. **수락은 여전히 false**이며 후속 두 방 누출13개씩 재현됐다. 공용 연결 없는 제품 적용의 실패 조건을 검사한 실행이다.

추가50회는 PNG10개의 실제 Unity 임포트 크기·PPU128·피벗·FullRect/Bilinear/no mipmap·포장 Repeat/기타 Clamp를 직접 검사했다. 새 GUID10개는 서로 다르며 PNG는 ART-072 원본과 바이트 일치다. 최종 후보와 실행 사본의 레이아웃이 같고 기존4개 placement도 전부 같다. [Audit.ps1](../../evidence/CODE-103/Audit.ps1), [final-verification.json](../../evidence/CODE-103/final-verification.json)이 근거다.

v2는 먼 지붕 보정 뒤150회/44PNG/프로세스17740 종료0으로 끝났고 `run-v2/`와 `play-v2.log`를 보존했다. 그 뒤 도착한 **CODE-102의6개 MailPresentation 호출 훅**을 공유 View에서 읽기 전용으로 받아 사본에만 반영해 위 v3를 실행했다. [readonly-view-overlay.json](../../evidence/CODE-103/readonly-view-overlay.json)과 [읽기 전용 훅 차이](../../evidence/CODE-103/concurrent-view-change.patch)가 근거다. 최종 시험 View SHA256은 `983D97F9639C335D437466132F1285C21B1C5DC18D4D5831EB55C540F83C5537`이며 검사 종료 시 공유 View와 같다. 이 환경 작업이 해당 훅을 제품에 작성/병합한 것은 아니다. 새 흡수/재발송 표시의 전체 상태 검수는 CODE-102가 맡으며, 이번 결합은 현재 환경·방 전이·일반 전투 경로다.

동일 위치의 전후 표본:

| 위치 |16:9 기존→후보 |20:9 기존→후보 |
| --- | --- | --- |
| 시작(-2.8,0) | [전](../../evidence/CODE-103/run-v3/start-1280-before.png) · [후](../../evidence/CODE-103/run-v3/start-1280-after.png) | [전](../../evidence/CODE-103/run-v3/start-1600-before.png) · [후](../../evidence/CODE-103/run-v3/start-1600-after.png) |
| 중앙(0,0) | [전](../../evidence/CODE-103/run-v3/middle-1280-before.png) · [후](../../evidence/CODE-103/run-v3/middle-1280-after.png) | [전](../../evidence/CODE-103/run-v3/middle-1600-before.png) · [후](../../evidence/CODE-103/run-v3/middle-1600-after.png) |
| 동쪽출구 접근(3.7,0) | [전](../../evidence/CODE-103/run-v3/east-exit-1280-before.png) · [후](../../evidence/CODE-103/run-v3/east-exit-1280-after.png) | [전](../../evidence/CODE-103/run-v3/east-exit-1600-before.png) · [후](../../evidence/CODE-103/run-v3/east-exit-1600-after.png) |

남서/북동, 도입 시작/스킵 종점, 실제 빨강/보라 예고, 제압 뒤 열린 출구도 같은 전후 세트에 있다.20개 카메라 기록 모두 pitch약60°/FOV48이며 시작/중앙/출구에서 실제 현재 View의 카메라가 렘의 고정 위치를 따른다. 렘/자루·차양과 [실제 보라 예고](../../evidence/CODE-103/run-v3/purple-warning-1280-after.png)를 직접 열어 가림을 확인했다. 적과 렘의 일반적인 전투 중첩·기존 HUD의 차양 일부 겹침은 남는다. 새 전경은 해당 표본에서 주요 발 위치/예고를 덮지 않았다. 모든 픽셀/모든 위치의 보장은 아니다.

[최종 BAK_T02 누출](../../evidence/CODE-103/run-v3/room2-candidate-leak-1600.png), [BAK_T03 누출](../../evidence/CODE-103/run-v3/room3-candidate-leak-1600.png)과 대조해 [창고](../../evidence/CODE-103/run-v3/warehouse-existing-environment-1600.png)/[실제1-2](../../evidence/CODE-103/run-v3/stage12-existing-environment-1600.png)는 새 외곽이 없는 것을 확인했다. 기존 실제3방 전투/문 이동/첫 완료 영수증을 거쳐 이1-2를 열었고, 테스트 저장은 메모리에만 존재한다. 새 원거리/ART-071 표현 검수는 이번 환경 검사로 대체하지 않는다.

### 보존과 제한

- 기록한 제품 C#/JSON108개 중106개가 작업 시작과 같다. 동시 외부 변경2개는 위 **CODE-102의 View 호출 훅**과 **`ChapterStages/Presentation.json`의 포맷 정리·MAIN_1_3 resource 연결**이다. 모두 원본을 보존했다. View만 사본의 읽기 전용 입력으로 갱신했고 Presentation 변경은 사본에 덮어쓰지 않았다. [Presentation 차이](../../evidence/CODE-103/concurrent-presentation-change.patch)에 보존했다. 실행 사본의 의도적 변경은 BakeryFirstRoom 후보와 위 View overlay뿐이며, 다른 기존 입력은 시작 snapshot과 같다. 따라서 이후1-3 연결 성공을 이번 결과로 주장하지 않는다. **공용 환경 코드·기존 제품 BakeryFirstRoom JSON은 시작 해시 유지**다.
- 새10개 텍스처의 `Profiler.GetRuntimeMemorySizeLong(texture)` 합계는 **95,429,456바이트(약91.01MiB)**다. 이 수치는 Windows Editor에서 보고한 텍스처 오브젝트 메모리 합계이며 Android 압축 크기/기기 VRAM이나 전체 게임 peak가 아니다. ART-072의 원본 RGBA46MiB와 같은 측정값으로 취급하지 않는다. 현재 무압축 임포트의 실제 모바일 메모리/압축 정책은 별도 검수해야 하며 APK는 만들지 않았다.
- 기존 Unity SearchDatabase 초기 예외와 빈 씬 AudioListener 경고가 남는다. CLI 최신 버전 조회는 DNS 실패였고 프로젝트 지정 설치 Editor를 사용했다. Console 오류0·소리 청취·실제 대상 플랫폼 성공으로 보고하지 않는다.
- 새 제품 레이아웃은 아직 연결하지 않았다. 통합은 공용 필터 소유권을 지정해 **BAK_T01 한정 데이터 계약**을 먼저 적용하고, 그 다음 candidate를 제품 JSON에 반영·누출0으로 재검증해야 한다. 이것이 남은 필수 작업1건이다. 기존 원본·타 담당 문서·공유 Editor·APK를 변경해 임시 우회하지 않는다.

