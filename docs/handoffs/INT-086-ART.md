# INT-086 UI 아트 인계

2026-11-23 KST · 가로 1920×1080 · 진행 기준 브랜치 `develop`

## 01 인벤토리

[기준 목업](../../ArtLibrary/UI/Mockups/01-Inventory.png)의 픽셀 외곽과 [INT-085 UXML 및 Play 캡처](../reports/INT-085-comparison.html#screen-01)를 대조했다. 원본 PNG의 유효 알파(>32)와 목업에서 눈으로 읽은 외곽은 [측정표](../../AssetSources/Art/INT-086/inventory/measurements.json)에 기록했다. 목업의 발광부와 풍화된 경계는 수동으로 읽은 값이다.

| 대상 | 납품과 연결 |
| --- | --- |
| 상단·하단 장식 | 장비·재료 탭 아래 금속 레일, 화면에 걸친 가는 선, 좌우 제목선, 하단 선, 컴퍼스·소인을 독립 PNG로 제작했다. 제목, 탭 문구와 아이콘은 별개 레이어다. 탭 클릭 영역 340×74와 기존 상태 키를 유지한다. |
| 세 바탕판 | 청사진 641×735, 트레이 699×732, 행택 538×789. 기존 575×512/576×516 바탕판은 넓어서 목표 형태로 새로 제작했다. 기존 행택은 가로에 맞춰 균일 배율로 축소하면 고리와 높이를 동시에 맞출 수 없어 가로폭과 고리 위치를 맞춘 전용 행택을 제작했다. 좌표는 각각 [16,194], [665,200], [1370,140]이며 이 고정 크기에 기존 판의 슬라이스를 중복 적용할 필요가 없다. |
| 슬롯과 인벤토리 셀 | 슬롯판 160×212의 7상태는 동일 알파와 앵커다. 선택은 청록 외곽선, 누름은 밝기, 비활성은 채도를 구분했다. 빈 장비 실루엣, 아이템, 렘, 체크는 기존 원본을 비율 유지로 재사용한다. 트레이 6×4 셀은 기존 상태 PNG와 16px 모서리 슬라이스를 사용한다. |
| 오른쪽 상세 | 172×183 무기판, 206×58 장착 배지, 462×201 능력치 줄을 새로 제작했다. 무기·체크·능력치 아이콘은 기존 이미지다. 실제 장착 여부·수치·아이템 이름은 런타임이 표시한다. 장착 가능 후보가 있을 때만 장비 교체가 동작한다. |

ImageGen에 고정 목업과 기존 행택을 참조로 사용했다. 모델명은 미확인이다. 생성 원화에서 분리한 PNG는 알파 외곽을 캔버스에 맞췄고, 금속선과 프레임은 장식이 없는 직선 구간에서 목표 길이를 맞췄다. 황동 결, 종이 주름, 소인과 렘 실루엣은 목업과 차이가 있다. [목업과 무문자 조립 비교](../../evidence/INT-086/art/01-mockup-and-assembly.png)

- [파일·치수·알파·해시](../../AssetSources/Art/INT-086/inventory/manifest.json)
- [버튼 상태·클릭·패널 연결표](../../AssetSources/Art/INT-086/inventory/button-state-panel-map.json)
- [최신 ArtLibrary 합본 행](../../AssetSources/Art/INT-086/inventory/art-library-rows.csv)

23장과 상태 PNG의 치수, PNG 디코딩, 캔버스 알파 및 SHA-256을 검사했다. 1920×1080 조립은 아트 측 오프라인 결과다. 코딩 담당이 새 자산을 연결하고 Edit·Play 좌표 28개, 장착·해제, 화면 복귀와 해상도 전환을 별도로 확인했다. [Unity 검증과 캡처](INT-086-CODE.md)

## 03 재료 가방

[03 고정 목업](../../ArtLibrary/UI/Mockups/03-Materials.png)과 [기존 Edit·Play](../reports/INT-085-comparison.html#screen-03)를 대조했다. 목업의 보이는 외곽을 수동으로 읽고 기존 PNG의 알파(>32)를 계산했다. [측정표](../../AssetSources/Art/INT-086/materials/measurements.json)

| 대상 | 납품과 연결 |
| --- | --- |
| 상단 레일·제목선 | 01의 PNG 4장을 그대로 공유한다. 03에서는 레일을 831px 폭에 맞추고 리벳 양끝을 보호한다. 제목선은 각각 210·206px로 짧게 쓴다. 탭과 문구는 기존 상태와 바인딩을 사용한다. |
| 배경·서랍 | 기존 배경 해시는 01과 동일하다. 03의 어두운 청록 바탕과 우상단 비행선·공장 조명 전용 배경을 1920×1080으로 제작했다. 새 서랍은 1160×831, 보이는 좌상단 [76,149]다. 기존 알파 유효 비율 1.680과 목표 1.396의 차이를 줄이고 상단 서류와 오른쪽 봉, 하단 잠금판을 보존했다. 패널에 항목이나 격자는 합치지 않았다. |
| 행택 | 615×841, 좌상단 [1236,139]. 고리와 소인을 포함한 새 원화다. [201,123,338,509]는 판 기준 제목·사용처용 안전영역이다. 01 무기판을 재료 아이콘 뒤의 별도 프레임으로 재사용하고, INT-078 수량판에 실제 수량을 표시한다. |
| 획득처 버튼과 셀 | 457×82 CTA는 7상태, 새 03 전용 셀 후보는 112×107의 7상태다. 기존 셀 ID와 상태 연결을 유지하거나, 03에 한해 새 셀의 색과 잘린 모서리를 적용할 수 있다. 셀 상태에 글자, 아이콘, 수량을 굽지 않았다. |

18장을 확인했다. 좁아진 화면에서 상태를 바꾸면서 위치가 움직이지 않도록 각 상태군은 같은 크기와 앵커를 사용한다. 고리 각도, 서류의 접힌 위치와 광택, 배경 비행선의 세부는 목업과 차이가 있다. 화면 조립의 예시 재료 두 종류는 독립 아이콘 레이어다. 필터, 보유 한도, 고정 획득처 행은 현행 계약에 없으므로 추가하지 않았다. 획득처 버튼은 기존 실제 재료 ID와 `SourceLinked`를 사용한다. [목업과 무문자 조립 비교](../../evidence/INT-086/art/03-mockup-and-assembly.png)

- [파일·치수·알파·해시](../../AssetSources/Art/INT-086/materials/manifest.json)
- [버튼 상태·클릭·패널 연결표](../../AssetSources/Art/INT-086/materials/button-state-panel-map.json)
- [최신 ArtLibrary 합본 행](../../AssetSources/Art/INT-086/materials/art-library-rows.csv)

ArtLibrary의 화면별 폴더에 최신 열람용 PNG를 복사했다. 공용 목록에 병합할 정확한 행은 각 패키지 CSV에 있다. UXML/Unity 연결은 코딩 담당 범위다. 공유 ID를 쓰는 아트를 적용할 때는 01·03에서 먼저 확인하고 다른 화면의 표시까지 갱신되는지 대조한다.

## 05 거점

[05 목업](../../ArtLibrary/UI/Mockups/05-Hub.png)의 젖은 앞광장과 중거리 우편국 정면을 기준으로 배경을 다시 그렸다. INT-085의 배경은 우측 가까운 벽과 큰 입구가 화면을 채웠다. ImageGen으로 우편국 정면, 가로등, 전경 난간과 작은 비행선을 새 구도로 제작했다. 건물 자체의 돌 장식과 창 배열, 연기의 모양은 목업과 차이가 있다. [목업과 무문자 조립 비교](../../evidence/INT-086/art/05-mockup-and-assembly.png)

- [거점 배경 PNG](../../AssetSources/Art/INT-086/hub/png/hub-wallpaper.png)는 1920×1080이다. UXML `background`와 Play `titleBackdrop`이 쓰는 `int076-hub-wallpaper` 경로·GUID를 유지한다. 화면을 채우는 배경 1장에 UI나 문구를 포함하지 않았다.
- 카드 원본은 842×197, 목업의 보이는 크기는 약 839×200이다. 배지 90×90, 썸네일 358×166, 보조 버튼 343×78과 프레임의 비율도 가깝다. 기존 상태 PNG를 재사용한다. 월계수는 332×87 원본 비율로 제목을 감싸도록 배치한다. 우측 소인과 가는 제목선은 01 장식을 공유할 수 있다.
- 기존 메인 스토리, 반송품 회수, C 현재 콘텐츠 및 인벤토리·강화 연결을 유지한다. 잠금·입력·실제 표기는 제품의 바인딩이 결정한다. [파일 규격](../../AssetSources/Art/INT-086/hub/manifest.json) · [상태와 연결](../../AssetSources/Art/INT-086/hub/button-state-panel-map.json) · [ArtLibrary 합본 행](../../AssetSources/Art/INT-086/hub/art-library-rows.csv)

05의 새 배경과 기존 카드 레이어를 오프라인에서 조립했다. 제품의 새 Edit·Play 캡처는 코딩 담당 검증 범위다. [현재 패키지 QA](../../evidence/INT-086/art/package-qa.json)

## 06 메인 스토리 선택·미선택

[선택](../../ArtLibrary/UI/Mockups/06-Story.png)과 [미선택 기준 목업](../../ArtLibrary/UI/Mockups/06-Story/06d-story-unselected.png)을 각각 사용했다. 확정 배경 `int076-story-wall`, 카드·삽화·게임 시작·뒤로 상태 PNG를 재사용했다. 의뢰서의 기존 비율 0.723은 목업 0.722에 가깝다. 상단의 낮은 금속 고리와 소인, 겹친 종이 외곽을 맞추기 위해 해당 부분만 다시 제작했다. [측정표](../../AssetSources/Art/INT-086/story/measurements.json)

| 새 자산 | 규격과 배치 |
| --- | --- |
| 의뢰서 종이 | 539×747, 표시 좌표 [1366,171]. `chapterMissionPaper`에 연결하고 이미지 자체와 글자 안전영역은 고정한다. |
| 상단 금속 고리 | 193×156, 표시 좌표 약 [1369,155]. 부모 스크롤 콘텐츠 밖에 독립 장식으로 둔다. |
| 우측 붉은 소인 | 183×90, 표시 좌표 [1710,208]. 투명한 독립 잉크 레이어다. |
| 여정 챕터 명패 | 149×52, 표시 좌표 [235,233]. 메인 여정의 `chapterStoryProgress`에만 연결한다. 다른 화면에서 공유하는 진행판은 기존 원본을 사용한다. |

선택 시만 의뢰서 종이·고리·소인과 세로 레일을 표시한다. 미선택은 전체 여정과 기존 빠른 게임 시작 조건을 유지한다. 두 상태 모두 숨겨진 가로 스크롤바와 현재 배경 경로를 사용하고 상단 콘텐츠 탭을 추가하지 않는다. 01 제목선과 우편 소인, 05 우편 엠블럼을 공용으로 사용한다. [두 상태 조립 비교](../../evidence/INT-086/art/06-mockup-and-assembly.png)

4장의 PNG는 ImageGen으로 다시 그린 원화에서 분리했다. 금속 고리의 형태, 종이 질감과 우측 소인의 선 수는 목업과 차이가 있다. 라이브 제목·목표·준비 상태·최초 및 반복 보상 내용을 굽지 않았다. 실제 Unity 확인은 코딩 담당의 별도 검증이다. [규격·해시](../../AssetSources/Art/INT-086/story/manifest.json) · [상태와 연결](../../AssetSources/Art/INT-086/story/button-state-panel-map.json) · [ArtLibrary 합본 행](../../AssetSources/Art/INT-086/story/art-library-rows.csv)

## 02 강화와 12b 강화 확인

| 화면 | 재사용과 새 자산 |
| --- | --- |
| 02 강화 | 작업대 1040×746 원본의 유효 알파 비율 1.395와 목표 1044×750의 비율 1.392가 가깝다. 작업대·램프·대상 트레이·재료띠·스탯판은 재사용한다. 목업에서 빠져 있던 좌측 메모와 우측 황동 기어를 독립 부품으로 제작했다. 전후 장비판은 01의 새 무기판에서 165×155 한 쌍으로 정리했다. 전후 판 알파와 기준점은 동일하고 회수봉·레벨·화살표를 따로 올린다. [측정](../../AssetSources/Art/INT-086/upgrade/measurements.json) · [규격](../../AssetSources/Art/INT-086/upgrade/manifest.json) · [상태표](../../AssetSources/Art/INT-086/upgrade/button-state-panel-map.json) · [ArtLibrary 행](../../AssetSources/Art/INT-086/upgrade/art-library-rows.csv) |
| 12b 강화 확인 | 1095×1016 전용 낮은 덮개 봉투를 제작했다. 높은 삼각형인 기존 봉투는 다른 공유 상태에 남긴다. 기존 붉은 봉랍은 138×138 그대로 재사용하고 봉투 중심에 약 148×148로 표시한다. 새 투명 3행 선은 판 전체를 덮는 두꺼운 장식 없이 스탯과 증감 표시를 강조한다. 전후 판·화살표는 02와 공유한다. [측정](../../AssetSources/Art/INT-086/upgrade-confirm/measurements.json) · [규격](../../AssetSources/Art/INT-086/upgrade-confirm/manifest.json) · [상태표](../../AssetSources/Art/INT-086/upgrade-confirm/button-state-panel-map.json) · [ArtLibrary 행](../../AssetSources/Art/INT-086/upgrade-confirm/art-library-rows.csv) |

02 PNG 4장과 12b PNG 2장을 저장했다. 실제 강화 비용, 보유량, 능력치, 확정·취소 및 결과는 계속 제품 데이터와 입력 규칙을 사용한다. 청록 강조 버튼은 기존 상태 PNG를 쓴다. 더 넓은 버튼은 오프라인 가로 조립에서 모서리를 살렸다. 목업과 작업대의 프롭 세부, 종이 질감, 배경 원화는 차이가 남는다. [조립 비교](../../evidence/INT-086/art/02-12-mockup-and-assembly.png)

## 04 배달 완료·07 장비 비교

- **04 배달 완료**. 기존 1293×743 정산지는 목업 약 1256×729와 비율이 가깝고 우표 모양 절취, 하단 우편 줄무늬와 접힌 모서리를 이미 포함한다. 새 종이 후보도 대조한 뒤 기존판을 채택했다. 기존 클립 2개, 소인, 빵집 인장, 월계수, INT-078 보상판과 수량판을 독립 레이어로 올린 조립본을 제공한다. 실제 지급 상태와 현재 보상만 연결한다. [좌표](../../AssetSources/Art/INT-086/receipt/measurements.json) · [재사용 및 상태표](../../AssetSources/Art/INT-086/receipt/button-state-panel-map.json)
- **07 장비 비교**. 01의 청사진과 장착 슬롯을 가져왔다. 641×735 청사진을 620×652 목표에 맞추면서 판의 위쪽 테이프·아래 보호 모서리는 균일 비율로 두고 가운데 무늬만 조정했다. 07 트레이와 비교 행택, 기존 버튼 상태를 재사용한다. 후보 없는 상태에서는 후보 외곽을 중립으로 두고 버튼은 비활성이다. 비교 수치, 장착 가능 여부, 각 태그의 실제 이름과 아이콘은 플레이 상태를 사용한다. [규격·해시](../../AssetSources/Art/INT-086/comparison/manifest.json) · [상태표](../../AssetSources/Art/INT-086/comparison/button-state-panel-map.json)

[04·07 조립 비교](../../evidence/INT-086/art/04-07-mockup-and-assembly.png)

## 08 전투 HUD·09 도입

- **08 HUD**. 목업의 좌측 초상에 없던 황동 원형 테두리를 투명 독립 PNG로 제작했다. 공격·회피·흡수 장식, 스틱, 적 게이지와 INT-078 목표판은 기존 리소스를 사용한다. HP 값과 스킬 상태, 버튼 입력 범위는 기존 게임에 연결한다. [규격·해시](../../AssetSources/Art/INT-086/combat-hud/manifest.json) · [좌표와 상태표](../../AssetSources/Art/INT-086/combat-hud/button-state-panel-map.json)
- **09 도입**. 기존 1855×224 대사판에 가는 금속선과 우상단 접힌 모서리가 있어 재사용했다. 192×192 우표틀과 렘 초상을 함께 9° 기울이는 조립, 별도 이름판·소인·건너뛰기 배치를 기록했다. 열기·끌기·대사·입력 해제 대기 중의 기존 분기를 유지한다. 09의 INT-085 Play 캡처는 대사가 없던 순간이어서 새 비교는 실제 대사가 뜬 상태의 캡처가 필요하다. [재사용과 상태표](../../AssetSources/Art/INT-086/intro/button-state-panel-map.json)

08·09 조립 PNG는 월드가 없는 투명 UI 레이어다. 골목·캐릭터 월드 연출·전투 입력은 해당 담당 범위다. [08·09 조립 비교](../../evidence/INT-086/art/08-09-mockup-and-assembly.png)

## 10 경로 선택·11 일시정지

- **10 경로 선택**. 별도 1920×1080 야간 배경과 518×525 우편 절취 티켓 7상태를 새로 제작했다. 두 티켓은 같은 상태 리소스와 앵커를 쓰고 기존 안전·위험 삽화와 06 소인을 얹는다. 색·질감과 기존 삽화 자체는 목업과 차이가 있다. 치료량·보급·조건과 확정 버튼은 실제 규칙으로 유지한다. [규격·해시](../../AssetSources/Art/INT-086/route/manifest.json) · [좌표와 상태표](../../AssetSources/Art/INT-086/route/button-state-panel-map.json)
- **11 일시정지**. 기존 836×695 둥근 판의 밑 모서리와 상단 형태를 대체할 782×650 곡선판을 제작했다. 붉은 봉랍과 3개 버튼의 기존 상태를 재사용한다. 머리말, 안내문과 버튼 텍스트는 라이브다. 판 크기를 바꿀 때는 긴 한국어 문구와 메뉴 배치 높이를 함께 확인한다. 11b·11c·11d의 기존 흐름과 자산을 유지한다. [규격·해시](../../AssetSources/Art/INT-086/pause/manifest.json) · [좌표와 상태표](../../AssetSources/Art/INT-086/pause/button-state-panel-map.json)

[10·11 조립 비교](../../evidence/INT-086/art/10-11-mockup-and-assembly.png)

## 05 타이틀 공용 황동 카드 프레임

2026-11-23 KST. [현행 1920×1080 Play 화면](../../evidence/INT-086/code/title-screen-adjustment/runtime/1920x1080/05-title.png)의 메인 스토리 카드를 기준으로 ImageGen에서 빈 프레임을 새로 그렸다. 캡처의 카드 영역은 원화 참조에만 사용했다. 모델명은 미확인이다. 새 그림의 하단 테두리와 모서리는 상단 황동 레일을 반사해 같은 굵기와 밝기로 정규화했다. 세로 레일과 중앙 암청색 질감은 생성 원화를 사용했다.

- [기본 PNG](../../AssetSources/Art/INT-086/title-gold-card/png/hub-activity-card-normal.png)는 **842×197 RGBA**다. 유효 알파 경계는 LTRB `[4,4,838,193]`이고 바깥 여백은 네 방향 4px이다. 상·하 직선의 황동 구간 중앙값은 각각 11px이며, 네 모서리는 투명하다.
- 기본·포커스·눌림·잠김·비활성·선택 조합의 PNG 10장에 같은 픽셀 단위 알파와 앵커를 사용했다. 변형은 밝기만 달라진다. 지정한 청록 픽셀 검사에서는 10장 모두 0이었다.
- `chapterDispatchOpen`, `playerRecoveryOpen`, `playerSealOpen`의 기존 공용 그룹 `int076-hub-activity-card`에 연결할 수 있다. 842×197 버튼 Rect와 기존 일러스트 좌표 (20,15), 메달·월계수·문자·입력은 기존 레이어에서 사용한다. 기본·선택·눌림·잠김·비활성 USS 분기에도 이 황동 상태 PNG가 매칭되어야 한다.
- 1:1로 그림과 메달을 합성해 네 모서리와 아래 테두리가 모두 보이는지 확인했다. 이미지 검토는 오프라인으로 진행했다. 새 프레임의 Unity 적용은 코딩 담당 범위다.

[1:1 조립](../../evidence/INT-086/art/05-title-gold-card-assembly.png) · [알파 비교](../../evidence/INT-086/art/05-title-gold-card-alpha-review.png) · [치수와 해시](../../AssetSources/Art/INT-086/title-gold-card/manifest.json) · [상태표](../../AssetSources/Art/INT-086/title-gold-card/button-state-panel-map.json) · [ready.json](../../AssetSources/Art/INT-086/title-gold-card/ready.json) · [ArtLibrary 합본 행](../../AssetSources/Art/INT-086/title-gold-card/art-library-rows.csv)

## 기존 12개 화면군 패키지 검증

화면군 12개에 인계표와 1920×1080 조립을 저장했다. 신규 또는 재정규화 PNG 63장의 디코딩·알파·SHA-256과 상태군의 픽셀 단위 알파 일치를 확인했다. 04와 09는 기존 PNG를 재사용하는 패키지다. 화면별 `ready.json`이 최신 아트 패키지의 시작점이다. 최신 ArtLibrary 사진은 각 화면 폴더, 공용 목록에 합칠 행은 패키지별 CSV에 있다. 01의 Unity 적용·실행 근거와 03·05의 연결 기록은 코딩 인계에 있다. 남은 실제 렌더링과 입력 검증은 코딩·통합 담당이 기준 상태별로 확인한다. [패키지 QA](../../evidence/INT-086/art/package-qa.json) · [버튼 Markdown 인계](INT-086-button-states.md) · [Unity 코딩 인계](INT-086-CODE.md)

## 타이틀·출정 삽화 화풍 교정

2026-11-23 KST, `develop` 기준 `587bd3e`. 사용자가 UI 삽화의 극사실적인 인상이 본편과 다르다고 지적했다. [ART-059 화풍](ART-059.md)과 [실제 1-1 제빵소 골목 Play 캡처](../../evidence/INT-088/after/fresh/03-combat.png)를 참고해 얇고 어두운 윤곽선, 손으로 칠한 색면, 청회색 그림자와 작은 황동 조명으로 다시 그렸다. ImageGen을 사용했으며 모델명은 표시되지 않았다.

| 대상 | 수량과 선택한 소재 |
| --- | --- |
| 타이틀·메인 스토리 배경 | 1920×1080 2장. 타이틀은 우편국 정면과 오른쪽 난간, 메인 스토리는 우체통·가로등·철도교 구도를 이어 간다. 바닥의 반사광을 눌러 글자와 카드를 읽기 쉽게 했다. [배경 전후](../../evidence/INT-086/art/ui-scenery-style/backdrops-before-after.png) · [타이틀 오프라인 조립](../../evidence/INT-086/art/ui-scenery-style/title-assembly-1920.png) |
| 타이틀 왼쪽 카드 삽화 | 358×166 3장. 첫 배달은 실제 본편의 파란 차양, 반송품 회수는 소포 컨베이어, 반송국은 청회색 판과 황동 봉인문으로 구분했다. [카드 전후](../../evidence/INT-086/art/ui-scenery-style/hub-cards-before-after.png) |
| 스테이지·의뢰서 | 238×161 스테이지 6장과 446×224 1-2 상세 1장. 1-4~1-6은 실제 제목을 읽고 분류실·기록 검수실·창고 감독 설비로 소재를 바꿨다. 화면에 표시할 제목과 번호는 런타임이 그린다. [스테이지 전후](../../evidence/INT-086/art/ui-scenery-style/stages-before-after.png) · [1-2 상세 전후](../../evidence/INT-086/art/ui-scenery-style/mission-before-after.png) |
| 반송품·반송국 상세 좌측 | 920×488 2장. 자루 수레가 있는 창고와 봉인 압착기 장면을 같은 화풍으로 그렸다. [상세 전후](../../evidence/INT-086/art/ui-scenery-style/branches-before-after.png) |

14장 모두 PNG 디코딩, 제품 원본과 같은 치수 및 픽셀 단위 알파 마스크, SHA-256을 확인했다. 비교·조립은 오프라인으로 진행했다. 제품 PNG는 당시 해시와 일치했다. Unity 적용 시 매니페스트의 실제 참조 경로를 사용한다. 특히 타이틀은 05 UXML이 읽는 `hub-wallpaper-int086.png`이며, 동일 디렉터리의 구형 `hub-wallpaper.png`와 구분한다. 실게임에서의 글자 대비와 전환 상태는 적용 후 검증 항목이다. [매니페스트](../../AssetSources/Art/INT-086/ui-scenery-style/manifest.json) · [검증 기록](../../AssetSources/Art/INT-086/ui-scenery-style/verification.json) · [ready.json](../../AssetSources/Art/INT-086/ui-scenery-style/ready.json) · [ArtLibrary 병합 행](../../AssetSources/Art/INT-086/ui-scenery-style/art-library-rows.csv)

후속 사용자 요청으로 UI 화면 적용 코딩에 전달해 제품 PNG 14장을 교체했다. 제품 파일의 해시와 알파는 납품본과 일치하고 Unity 메타 파일의 해시는 교체 전과 같다. 격리 Unity Play에서 타이틀, 메인 스토리 미선택·1-2 선택, 반송품 회수·반송국 진압 상세를 1920×1080으로 같은 상태에서 비교했다. 전후 각각 검사 52개가 통과했다. [HTML 전후 비교](../reports/INT-086-ui-scenery-style.html) · [적용 파일·GUID 검증](../../evidence/INT-086/code/ui-scenery-style/applied-assets.json)

## 의뢰서 보상과 강화 재료 목업

2026-11-23 KST, 기준 `587bd3e`. 사용자 요청은 확정된 보상과 재료 표시 규칙을 두 화면의 새 디자인에 반영하는 것이다. 기존 게임 배경과 삽화를 사용했다. AI가 ImageGen으로 보상 종이판과 재료 받침판의 표면을 만들고, 기존 도형·아이콘·실제 문구를 합성했다. 모델명은 표시되지 않았다. 검토 후보 두 장을 ArtLibrary에 올렸다.

| 화면 | 목업에서 확인한 배치 | 구현 시 읽을 값과 상태 |
| --- | --- | --- |
| 06 메인 스토리 | 우측 의뢰서를 넓혀 임무 목표, 최초 완료 기록, 반복 보상 두 항목을 함께 노출 | 1-2 완료 상태 예시. 반복 지급은 정비 부품 3개와 소인 합금 2개. 최초 보상 물품·기록과 반복 보상 지급 여부는 스테이지 및 저장 상태에서 읽는다. [보상 계약](../../Huntbound/Assets/Resources/Delivery/Redelivery/Contract.json) |
| 02 강화 | 장비 전후 비교 아래에 재료판과 능력치 표를 나란히 배치. 재료 아이콘 중심선 아래에 `4 / 3`과 보유·필요를 묶음 | 재료 충분 예시. 부족 시 보유 수량을 강조하고 기존 안내와 버튼 비활성 상태를 사용한다. 강화 버튼은 기존 확인창을 연다. 좌측 4열 스크롤 동작은 코딩 인계의 기존 규칙을 따른다. [코딩 인계](INT-086-CODE.md) |

1920×1080 PNG 두 장과 HTML의 기존 캡처 두 장을 디코딩했다. 목업을 열어 보상과 재료 수량의 잘림 및 중첩을 살폈고, ArtLibrary 사본의 해시가 원본과 같은지 확인했다. 상태 전환과 Unity Play는 검토 후보의 후속 확인 항목이다. [HTML 비교](../../AssetSources/Art/INT-086/story-upgrade-mockups/compare.html) · [ArtLibrary 병합 행](../../AssetSources/Art/INT-086/story-upgrade-mockups/art-library-rows.csv)

### 승인 목업의 분리 판넬

사용자가 목업을 확인하고 최초 완료 보상, 반복 완료 보상, 강화 재료 판넬을 실제 UI에 적용하도록 요청했다. 승인 목업을 그릴 때 사용한 독립 ImageGen 원화에서 무문자 PNG 3장을 제작했다. PNG 디코딩, 4개 모서리 투명, 캔버스와 유효 알파 경계 사이 바깥 여백 0, 내부 불투명 영역, 해시를 확인했다. 검토본을 ArtLibrary에 복사했다. 제품 기준 위치·텍스트 여백·9-slice는 인계표에 기록했다. [패널 인계](../../AssetSources/Art/INT-086/story-upgrade-mockups/panel-handoff.md) · [알파 미리보기](../../evidence/INT-086/art/story-upgrade-panels/alpha-preview.png) · [ArtLibrary 병합 행](../../AssetSources/Art/INT-086/story-upgrade-mockups/panel-art-library-rows.csv)

UI 화면 적용 코딩 대화 `01a1fef4-7e5c-7612-a264-574aa1aa970a`에 사용자 요청으로 직접 납품했다. Unity 연결·실행의 확인 근거는 [코딩 인계](INT-086-CODE.md)에 기록한다.

코딩 대화가 세 판넬을 제품에 연결했다. 초기 Play 캡처에서 확인한 의뢰서·강화 효과 제목의 장식 겹침을 전달해 위치를 교정했다. 최신 1920×1080 Play 캡처 두 장과 HTML의 이미지 링크를 확인했다. 제목 여백을 포함한 격리 Play 최종 검사 61개가 통과했다. 재료 부족은 테스트 사본의 주입 잔액으로 확인했고 실제 기기와 최종 강화 거래는 검수 범위에서 제외했다. [Unity 적용 전후 비교](../reports/INT-086-story-upgrade-panels.html) · [최종 Play 결과](../../evidence/INT-086/code/story-upgrade-title-clearance/runtime/result.json)

### 의뢰서 닫기 버튼 형태 시안

2026-11-23 KST. 사용자 요청에 따라 메인 스토리에서 스테이지를 선택했을 때만 나타나는 `chapterCloseMission`의 시각 방향을 검토했다. 실제 1-2 Unity 캡처를 기준으로 기존 아트와 직접 그린 단순 도형을 합성해 황동 X, 종이 스탬프 X, 남청색 X+닫기 세 안을 1920×1080으로 제작했다. 황동 X를 추천안으로 표시했다. 비교판과 추천안 전체를 열어 의뢰서 모서리에서의 위치와 아이콘 대비를 확인했다. 가시 영역과 터치 영역 제안을 별도로 기록했다. Unity Play 및 모바일 터치는 승인 이후 검증 항목이다. [비교판](../../ArtLibrary/UI/Mockups/06-Story/CloseButton/close-button-comparison.png) · [배치표](../../AssetSources/Art/INT-086/story-close-button-mockup/button-state-panel-map.json) · [ArtLibrary 병합 행](../../AssetSources/Art/INT-086/story-close-button-mockup/art-library-rows.csv)

사용자가 황동 X 방향을 선택했다. 1920×1080 목업에서 버튼과 제안 터치 영역을 각각 14px 내렸다. 하단 오프셋 그림자를 제거하고 황동 바깥에 2px 갈색 외곽선을 둘렀다. 수정 전후 확대 이미지와 전체 PNG를 확인했다. [수정 전후](../../evidence/INT-086/art/story-close-button-mockup/brass-close-before-after.png) · [최신 전체 목업](../../ArtLibrary/UI/Mockups/06-Story/CloseButton/06-Story-Close-A.png)

승인된 외곽의 황동 X를 기본·누르는 중 RGBA PNG로 분리했다. 두 자산은 50×50이며 유효 알파 여백 0, 투명 모서리와 픽셀 단위 알파 일치를 확인했다. 비교 이미지에서 누름 상태의 안쪽 명도와 황동 반사광 차이를 확인했다. Unity 연결 전 아트 납품이다. [동작 인계표](../../AssetSources/Art/INT-086/story-close-button-mockup/button-handoff.md) · [상태 미리보기](../../evidence/INT-086/art/story-close-button-mockup/brass-close-button-states.png)

사용자 요청으로 UI 화면 적용 코딩 대화 `01a1fef4-7e5c-7612-a264-574aa1aa970a`에 직접 전달했다. 코딩 대화가 06 의뢰서에 연결했으며, 1920×1080 Edit 6개 및 격리 Play 30개 검사를 통과했다. 기본과 누름 상태 실제 캡처를 열어 같은 외곽과 위치를 확인했다. 밖에서 놓거나 취소하면 의뢰서가 열린 채 기본 그림으로 복귀하고, 정상 클릭이면 스테이지 카드로 돌아갔다. 실제 기기 검수는 미실행이다. [적용 화면 비교](../reports/INT-086-story-close-brass.html) · [Play 결과](../../evidence/INT-086/code/story-close-brass/runtime/result.json)

### 일시 정지와 스테이지 정산 목업

사용자가 일시 정지의 판과 버튼 모양, 정산 내부 요소와 스테이지 표시의 재설계를 요청했다. 일시 정지는 공방 자산에서 남청색 금속 질감을 사용하고 새 각진 판과 버튼을 그렸다. 계속하기를 한 줄 전체에, 다시 출정과 출정 포기를 그 아래에 배치했다. 정산은 제품의 배경과 종이 판을 사용해 큰 금속 받침판과 스테이지 명판을 추가했다. 1-2 재배달 지급 상태에서 정비 부품 ×3, 소인 합금 ×2, 기존 출정 지도 동선을 사용했다. 명판의 최종 구역 ‘구호품 인계 지점’은 실제 스테이지의 최종 방 이름이며 기존 정산 UI에 새로 표시하는 제안이다.

두 1920×1080 목업을 열어 표시 계층과 간격을 확인했다. 검토본을 ArtLibrary에 복사했다. Unity 연결과 버튼 상태 자산 제작은 목업 승인 이후 범위다. [비교 HTML](../../AssetSources/Art/INT-086/pause-settlement-mockups/compare.html) · [배치 및 동작표](../../AssetSources/Art/INT-086/pause-settlement-mockups/button-state-panel-map.json) · [ArtLibrary 병합 행](../../AssetSources/Art/INT-086/pause-settlement-mockups/art-library-rows.csv)

후속 작업에서 04 정산 받침판·명판·종이·보상 카드·출정 지도 버튼 3상태를 분리 제작해 연결했다. 1-2 재배달 Play 캡처와 검증은 [스테이지 정산 UI 인계](INT-086-settlement-button-states.md)에 기록했다.

### 렘 캐릭터 기준 전체 화면 화풍 시안

사용자가 회수봉을 든 렘 이미지를 기준으로 모든 UI 목업의 화풍을 변경하되 배치·크기를 고정하도록 요청했다. ArtLibrary의 1920×1080 목업 35장과 별도 타이틀 Play 기준 1장, 닫기 대안 2장을 사용했다. 상태별 원본과 최근 설계안은 갤러리에서 각각 선택할 수 있다. 정산 내역 보관 시안은 스타일 비교 자료다.

ImageGen으로 남청색 철판·황동·에나멜·종이의 색과 질감 견본을 제작했다. 모델명은 도구에서 제공되지 않았다. 견본 색을 기존 화면에 좌표가 고정된 래스터 스타일 변환으로 적용했다. 패널·버튼·배경을 이동하거나 자르지 않았으며 문자의 고대비 윤곽을 우선 보존했다. 비교 HTML은 원본과 시안 사이 같은 좌표를 좌우로 나눠 표시한다. 화면별 원본·출력 해시와 치수는 매니페스트에서 확인한다. Unity 및 분리 자산 적용 이전의 검토 시안이다. [38장 비교 갤러리](../../AssetSources/Art/INT-086/lem-style-ui/index.html) · [매니페스트](../../AssetSources/Art/INT-086/lem-style-ui/manifest.json) · [ArtLibrary 병합 행](../../AssetSources/Art/INT-086/lem-style-ui/art-library-rows.csv)

PNG 38장과 갤러리 전후 및 썸네일 링크, ArtLibrary 대표본 17장의 해시를 확인했다. 1/4 해상도 윤곽 정합 검사에서 전 화면이 이동량 0일 때 가장 높은 상관을 나타냈다. 타이틀·인벤토리·최근 스토리·정산·전투 HUD를 직접 열어 가독성과 색상 역할을 검토했다. [검수 결과](../../evidence/INT-086/art/lem-style-ui/qa.json)

### 렘의 굵은 외곽선 화풍 재시안

사용자 피드백에 따라 05 타이틀, 06 메인 스토리, 08 전투 HUD, 01 인벤토리, 02 강화 작업대만 ImageGen으로 다시 그렸다. 각 기존 화면은 배치 기준, 회수봉을 든 렘은 스타일 기준으로 입력했다. 자주빛 검은 외곽선, 면 단위의 황동과 붉은 에나멜 명암을 패널·버튼·아이콘에 적용했다. 생성본을 1920×1080로 정규화하고 화면별 주요 UI 사각형을 기준으로 등록했다. 생성 원화의 세부 윤곽과 글자에는 원본과 미세한 차이가 남을 수 있다. 다섯 장을 열어 UI 요소와 화면 구성을 대조했고 Unity와 분리 자산은 적용 전이다. [전후 비교](../../AssetSources/Art/INT-086/lem-ink-ui/index.html) · [등록 좌표와 해시](../../AssetSources/Art/INT-086/lem-ink-ui/manifest.json) · [ArtLibrary 병합 행](../../AssetSources/Art/INT-086/lem-ink-ui/art-library-rows.csv)
