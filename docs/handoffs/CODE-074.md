# CODE-074 장신구 비교·격자 미니맵 스킨

## 결과

- 코딩대화 Codex, 2026-11-20 KST. **통합 대기**. [작업 카드](../tasks/CODE-074.md)의 batch06/07 연결을 순차 수행했다. 자동화 중지는 유지한다.
- 기준 `D:/StealTheMove`, `develop`, `587bd3eccf48a95ee826664cc9880160c06860ba` 위 작업 시작 당시 결합본. AGENTS·GAME/TASKS·코딩/RPG UI/검수·AI_VERIFICATION_GUIDE·UX-022 납품/현재 코드를 확인했다. 기존 UI Toolkit·자산 정규화 절차를 따랐다.
- 장신구 패널/버튼/선택 행 스킨과20:9 닫기 크기를 연결했다. 기존 카탈로그·아이콘·표시 수치와 승인/모달 로직은 유지했다.
- 지도는 실제 MapSnapshot의 노드/문 상태를 그대로 표시하고 Current 링·SupplyUsed 모서리만 추가했다. 좌표·배치·크기·문 Gate·발견 규칙·보급 처리는 변경하지 않았다. **제품 C# 변경은 DrawWarehouseMap 안11줄뿐**이다.
- 공유 에디터·타이틀/튜토리얼/성장 로직·씬·APK를 수정/조작하지 않았다. 새 그림 생성이나 원본 리터칭도 하지 않았다.

## 제품 파일

기존3파일 + 신규23파일, 총26파일이다.

| 경로 | 실제 변경 |
|---|---|
| `Huntbound/Assets/Resources/Delivery/DeliveryBadgeEquipmentUI.uss` | 기존2열 비교판의 패널/버튼/선택·장착 상태 스킨, ScrollView min-height0, 닫기 최소192×72 |
| 같은 폴더 `Warehouse.uss` | 기존 지도 패널·노드·가로/세로 링크·Current/SupplyUsed 오버레이 스타일 |
| `Huntbound/Assets/Scripts/Delivery/DeliveryViewWarehouse.cs` | DrawWarehouseMap에 세로 링크 클래스와 Ignore 장식2종을 조건부 추가. 기존 prefix/다른 함수 동일 |
| `Assets/Resources/Delivery/Theme074.meta` | 신규 테마 폴더 GUID |
| `Theme074/row-normal.png`, `row-selected.png` 및 각각 `.meta` | batch06 행2종을 원본 바이트 그대로 복사 |
| 같은 폴더 `node-known/visited/cleared/current.png`, `supply-used.png`, `link-open/blocked.png` 및 각각 `.meta` | batch07 원본7종을 그대로 복사 |
| 같은 폴더 `link-open-vertical.png`, `link-blocked-vertical.png` 및 각각 `.meta` | 원본 가로 링크를 픽셀 손실 없는90도 전치로 정규화. 세로 문에서 대시가 가로로 뭉개지는 것을 방지 |
| `evidence/CODE-074/` | 시작 사본/해시, 격리 프로젝트·검사 소스·PNG·로그/종료코드, 원본/파생 manifest·정적 검사·제품26파일 해시 |

이미 등록된 GrowthUI/Art의 패널과 버튼4상태, 기존 배지2아이콘을 재사용했다. batch06의 이미 등록된 그림을 다시 복사하지 않았다. 새11PNG는 기존 Resources와 해시 중복이 없음을 시작 목록과 대조했다. `prepare-art.py`/`art-manifest.json`에 원본 경로·SHA256·바이트 복사9개/정확한 회전2개를 기록했다.

신규 PNG는 sRGB·Bilinear·Clamp·밉맵없음·무압축·Read/Write꺼짐·NPOT크기보존 Texture2D다. 기존 meta/GUID를 바꾸지 않았다. 행16px·패널32/24px와 노드12px의9-slice는 USS 한 경로를 사용한다. 노드는 작은 기존 크기에 맞춘 sliceScale0.3, 지도 패널은0.5다. 링크/오버레이는 전체 비율로 소비한다.

## 상태·소유권 보존

- 기존 장신구2열+하단 실제 효과 문구 구조를 유지했다. 납품 시안의3열로 바꾸는 C# 개편은 하지 않았다. 장착 중 텍스트/초록 왼쪽 경계와 선택 행 아트·포커스 경계를 분리했다. 수치·장착·수량을 PNG에 굽지 않는다.
- 닫기는 최소192×72, 줄바꿈 없음·축소 없음이다. 일반 버튼은64 이상이고 focus는 색/배경만 바꾸므로 별도 두께 증대를 추가하지 않았다. 결과 대기/오류/승인 조건은 기존 SetEnabled와 컨트롤러를 그대로 따른다.
- 지도는 기존 `(x-minX)*spacing`, `(maxY-y)*spacing`과 compact/normal 옵션을 유지한다. 전체 정의를 새 노드 목록으로 쓰지 않고 Snapshot.Rooms/Doors만 순회한다. 문 잠김의 `x`·기존 종류의 ‘보/끝’ 문자도 유지했다.
- Current 링과 SupplyUsed 모서리는 각각 **해당 Snapshot bool이 참일 때만** 생성하며 개별 PickingMode.Ignore다. SupplyUsed의 기존 revision 키가 다시 그리기를 담당한다. 회복·재사용·보급 접근 조건은 변경하지 않았다.

## 실제 격리 검증

프로젝트 **`evidence/CODE-074/Huntbound`**, Unity6000.4.7f1/D3D11 숨김 batchmode, worker2개. 각 실행 전에 실제 Editor/batch 프로세스를 확인해 비어 있을 때만 시작했다. Unity CLI의 MCP 연결 프로세스는 Editor 검증과 구분했다. CODE-075 Editor가 실행 중인 동안은 지도를 시작하지 않고 대기했다. 비교판과 지도는 같은 격리 프로젝트에서 **순차 실행**했다.

하네스는 각1280×720/1600×720에 대해 RenderTexture와 읽기용 Texture2D를 **한 쌍씩 생성해 재사용**, 종료 때 해제했다. 비교판/지도 모두 총RT2개라는 단언을 통과했다. actual 사용자 프로필은 연결하지 않았다. legacy/central과 최신 첫 배달용 growth 저장 모두 각 evidence 실행 폴더에 전용 설치했다.

| 최종/기준 검사 | 결과 |
|---|---|
| `badge-before.log` | 변경 전 **53 PASS/종료0** |
| **`badge-after-v2.log`** | 최종 비교판 **60 PASS/종료0**, PNG7장 |
| `map-before-v3.log` | 변경 전 지도 **160 PASS/종료0**, PNG9장 |
| **`map-after-v1.log`** | 최종 지도 **307 PASS/종료0**, PNG9장 |
| `static-validation.json`, `verify-art.py` | **34조건 통과**. 원본9개·정확한 회전2개·RGBA/알파/해시 및 C# 변경이 DrawWarehouseMap 안에만 있음 |
| `verified-product-hashes.csv` | 제품26파일 모두 최종 검증본 SHA256 일치 |

최종 Unity 합계는 **367단언=60+307**이다. 기준/실패 반복 실행을 더하지 않았고367회 독립 완주가 아니다. 최종 PNG는16장이다. 정적34조건은 별도이며 실제 입력34회로 표현하지 않는다.

### 비교판

두 화면비의 미장착/미보유·효과 조회·비교/닫기 읽기 전용, 선택/장착 상태 분리, 중앙 버튼 숨김·비활성·포커스 제외와 출정 차단을 확인했다. 보유 상태는 별도 모델 fixture로 본선 완료·격자 배지2종을 지급한 뒤 완주를 장착해 준비했다. 실제 이 검사에서 해당 출정들을 완주했다고 주장하지 않는다. UI의 명시 교체는 기존 승인으로 revision을 정확히1 증가시키고 봉인으로 바꾸며, 같은 배지 재장착은 비활성이다.

`badge-after-v2/empty-20x9.png`, `compare-20x9.png`, `equipped-20x9.png`를 직접 열어 닫기 글자·크림/어두운 상태 아트·기존 아이콘과 장착/선택 표식을 확인했다. 닫기 glyph 높이는 두 비율에서 자동 검사했다. 모든 오류/미확인 저장/경합 상태와 실제 터치·키보드 탐색을 새로 검증한 것은 아니다.

### 지도

기존 실제 격자 Play 검증을 현재 프로젝트에 맞춰 전용 하네스로 복제했다. 실제 입구→분기→하역 통로·남쪽 검수실의 전투/제압과 문 잠금/해제, 재출정 후 북쪽 방 전투·적 공격에 의한 HP 감소·보급 이동/버튼 사용을 실행했다. 적 HP/위치를 주입하지 않고 컨트롤러 입력과 모델 시간 Step으로 진행했다. 캡처 시점은 timeScale0의 명시적 정지이므로 실기기 연속 프레임 성능 검증이 아니다.

Snapshot과 실제 Region.MapSnapshot의 발견 목록 일치, 현재1개·방문/제압·감독기 노드/연결의 Gate 숨김, 열린/잠긴 가로·세로 링크 아트, 표식의 bool 일치, 지도 요소 전부 Ignore 및 실제 panel.Pick 통과를 확인했다. 보급은 실제 HP10→40 회복30, SupplyUsed 반영·두 번째 사용 거부와 버튼 비활성까지 통과했다. 본선과 CODE-067 첫 배달에서는 지도 자체가 생성되지 않았다.

`map-before-v3/supply-used-20x9.png`와 최종 `map-after-v1/warehouse-entry-16x9.png`, `south-inspection-boss-hidden.png`, `supply-used-20x9.png`, `supply-used-16x9.png`를 직접 열었다. 현재 링·작은 노드/링크·실제 보급 안내와 지도 표식 연결을 확인했다. 모든9장/모든 이동 위치의 가림 없음까지 주장하지 않는다.

## 실패·수정 기록

1. `badge-after-v1.log`는20:9 닫기 glyph가 가용 높이를 넘는 것을 검출했다. 제품 **USS만** 닫기 최소192×72·nowrap·flex-shrink0으로 수정했다. v2의 실제 glyph 검사60 PASS와20:9 직접 캡처로 수정 판정했다. 포커스 테두리 증대는 추가하지 않았다.
2. 최초 `map-before.log`/`map-before-v2.log`는 지도·보급 부분158단언 뒤, 마지막 첫 배달 진입에서 새 성장 모듈의 전용 저장 가드가 중단했다. 실제 저장으로 폴백하지 않았다. 전용 growth ledger/UI store를 하네스의 BeforeSceneLoad에 추가해 v3 전체160 PASS를 얻었다. v2 준비 중 inline Python 따옴표 오류로 첫 수정이 적용되지 않은 로그도 보존했다. 제품 가드를 완화하거나 성장 로직을 수정하지 않았다. 수정 전 하네스는 `before/map-harness-v1.cs.txt`다.
3. 다른 Editor가 실행 중인 가드 결과는 검사 실행/실패로 세지 않는다. 다른 프로세스를 강제 종료하지 않고 종료 후 재개했다.

## AI 작업·한계·통합 요청

- 사용자가 지정한 판단은 기존 승인/지도 상태를 유지하는 아트 연결과20:9 닫기 확인이다. Codex가 USS·지도 렌더 장식·메타·하네스/검사·직접 이미지 판독·기록을 수행했다. 모델명은 도구에서 확인되지 않아 미확인이다. 사용자 미적 선택 이유를 추정하지 않았다.
- 기존 레이아웃 제약을 보존했다. 비교판은2열과 하단 효과 문구이며, compact 지도208×140의 작은 범례/노드와 보급 모서리는 작게 보인다. 시안처럼3열로 개편하거나 지도/보급 동작을 새 기능으로 우회하지 않았다. 작은 실기기에서의 사용 표식 구분·큰 글자/컷아웃 가독성은 남아 있다.
- 시작 이후 `HuntView.cs`, `DeliveryBakeryGrowthOverlay.cs`, `DeliveryBakeryGrowthProduct.cs`, `DeliveryBakeryTutorialSession.cs`, `DeliveryViewBakeryTutorial.cs`의 동시 변화는 `existing-file-changes.csv`에 기록하고 보존했다. 이 작업에서는 해당5파일을 수정/복구하지 않았다. 검증은 시작 사본+이번26파일이며 이후 동시 변경까지 검증했다고 해석하지 않는다.
- 통합은26파일과 기존 GrowthUI/Art·배지 아이콘 참조를 함께 유지하고 최신 결합판에서 실제 손 조작/작은 지도 표식을 확인한다. GAME/TASKS·타 작업 문서는 통합이 갱신한다. 공유 에디터·Android/GLES Player·APK 추출/배포·물리 입력·성능 측정은 미검증이다. 기존 SearchDatabase 시작 예외 등이 있으므로 콘솔 오류0이 아니라 최종 하네스 완료/실제 종료0으로 보고한다.
