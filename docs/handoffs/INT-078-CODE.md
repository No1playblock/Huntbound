# INT-078 UI 에셋 비율과 타이포그래피 교정 인계

2026-11-22 KST. 제품 `D:/StealTheMove/Huntbound`, Unity 6000.4.7f1, `develop` 기준 `587bd3e`. [작업 카드](../tasks/INT-078.md) · [기존 30상태 비교](../reports/INT-076-comparison.html)

## 화면 비율

| 화면 | 1920×1080 기준 원인과 교정 |
|---|---|
| 01 인벤토리 | 공용 테두리 1614×644가 1920×1080에 축별로 늘어나 모서리가 변형됐다. 외곽 44/46/44/40px를 보호했다. 83×85 원본이 100×125에 그려지는 6×4 셀은 16px씩 보호했다. 02·03 및 07의 공용 셀은 같은 설정으로 덮지 않았다. 렘과 회수봉은 이미 비율 유지였다. [전](../../evidence/INT-078/code/before/01/1920/equipment.png) · [후](../../evidence/INT-078/code/after/01/1920/equipment.png) |
| 02·02b 강화 | 준비와 결과 CTA의 179×58 테두리를 469×83 클릭 영역에 표시할 때 모서리를 보호했다. 완료 화면에는 확정 영수증의 전후 단계와 기존 회수봉·화살표를 연결했다. 하단 안내는 종이 테두리 위쪽으로 올렸다. [전](../../evidence/INT-078/code/before/02/1920/completed.png) · [후](../../evidence/INT-078/code/after/02/1920/completed.png) |
| 03 재료 | 1212×726 서랍 외곽과 436×71 획득처 버튼을 슬라이스로 보호했다. 숫자 뒤에 소인이 겹치던 기존 잔액판을 199×44 납품본으로 교체했다. 잔액판의 제품 경로와 GUID를 유지했다. [전](../../evidence/INT-078/code/before/03/1920/03-material-selected-touch.png) · [후](../../evidence/INT-078/code/after/03/1920/03-material-selected-touch.png) |
| 04·04b·04c 정산 | 보상판은 343×78에서 508×228에 축별로 늘어나던 원본을 검수한 508×228 납품본으로 교체했다. 178×56 전용 수량판을 연결해 수량 오른쪽 정렬 공간에서 소인을 제거했다. 우편 엠블럼, 클립, 삽화와 장식은 원본 비율로 표시한다. 가변 챕터 명판과 내역 행에 슬라이스를 지정했다. 보상판 GUID와 보상 조회·터치 영역을 유지했다. [전](../../evidence/INT-078/code/before/04/1920/04a-first-grant.png) · [후](../../evidence/INT-078/code/after/04/1920/04a-first-grant.png) |
| 05 거점 | 주 카드, 그림, 공용 보조 버튼은 목표 면적과 일치했다. 확인한 요소의 비율과 현재 배치를 채택했다. |
| 06 메인·B/C | 진행판 143×47을 285×50에 사용하는 곳과 B·C 출정 버튼의 모서리를 슬라이스로 보호했다. B 980×762 및 C 811×710 프레임과 15×514 세로 트랙, 15×72 손잡이 납품본을 네 해시와 크기를 대조한 뒤 연결했다. C 전용 ID만 추가했다. 삽화 크롭, 스크롤 동작과 출정 영역을 유지했다. [아트 인계](../../AssetSources/Art/INT-078/unit02-art-map.json) |
| 07 비교 | 494×76 증감 배지가 96×33 안에서 크게 압축됐다. 모서리 슬라이스에 0.43 균일 배율을 적용하고 중앙을 맞췄다. 머리말과 안내의 공용 판도 양끝을 보존했다. 비교의 장착 버튼 배경은 원본 비율로 중앙에 표시한다. 터치 영역은 326×86을 사용한다. |
| 08 HUD | 적 HP 외곽 504×19→188×22에 18/6/18/6 슬라이스, 경고판 300×44→647×58에 16/9/16/9 슬라이스를 적용했다. 가변 높이 목표판을 470×88 납품본으로 교체하고 62×45 목표 표식을 독립 자식으로 배치했다. HP 30px, 목표 28px에 맞춰 줄 상자를 넓혔다. [HP 전](../../evidence/INT-078/code/before/hud/1920/08-attack-held.png) · [후](../../evidence/INT-078/code/after/hud/1920/08-attack-held.png) |
| 09 도입 | 입력 해제 대기판 472×65→491×199에 24/24/24/24 슬라이스를 적용했다. [전](../../evidence/INT-078/code/before/intro/1920/09-release-pending.png) · [후](../../evidence/INT-078/code/after/intro/1920/09-release-pending.png) |
| 10 출정 | 7종 효과판에 55/60/55/58 슬라이스를 적용하고 효과명 32px, 실제 효과 설명 28px을 따로 표시한다. 10d 배지 521×221을 542×180 슬롯 안에서 원본 비율과 중앙 정렬로 표시한다. [전](../../evidence/INT-078/code/before/run-choice/1920/10d-round.png) · [후](../../evidence/INT-078/code/after/run-choice/1920/10d-round.png) |
| 11 중단·포기 | 11 버튼 518×92을 각 버튼 영역에 맞추고 둥근 끝을 54/37/54/37 슬라이스로 유지했다. 11b는 924×599 전용 가로 봉투를 쓰며 밀랍은 기존 132×132 슬롯을 쓴다. 11d 기록철에 215/145/535/55 슬라이스를 적용했다. [포기 전](../../evidence/INT-078/code/before/modal/1920/11b-abandon.png) · [포기 후](../../evidence/INT-078/code/after/modal/1920/11b-abandon.png) |
| 12 공통 상태 | 실제 저장 상태에 따라 확인 중·재확인·읽기 실패 제목을 표시한다. 12b 스탯 판은 별도 슬라이스로 처리하고 기존 봉투를 쓴다. 12c 말풍선 비율과 꼬리 방향을 유지하며 최대 폭을 340px로 늘려 28px 제목, 24px 수량, 56px 높이의 획득처 버튼을 넣었다. [툴팁 전](../../evidence/INT-078/code/before/12c-tooltip/1920/material-tooltip.png) · [툴팁 후](../../evidence/INT-078/code/after/12c-tooltip/1920/material-tooltip.png) |

12개 화면군 30상태의 1920×1080 캡처·계측 경로를 기존 비교 ID에 맞췄다. 잠긴 B·C의 수정 전 두 장은 INT-076 초기 저장 캡처를 썼다. 다른 28상태는 INT-078에서 확보한 기준 캡처가 있다. 측정 파일은 원본 PNG 알파 경계와 출력 위치 추정을 각각 기록한다. 새 납품 PNG 10장의 SHA-256과 크기를 대조했으며, 교체 자산의 .meta를 유지했다. [30상태 증거 목록](../../evidence/INT-078/code/measurements/screen-pairs.json) · [측정 방법](../../evidence/INT-078/code/measurements/README.md) · [아트 인계](INT-078-ART.md)

01 청사진·장비판·상세 태그와 04b 폴더·종이는 기존 원본의 지정 모서리·상단 장식·접힌 영역을 출력 가로 폭에 맞는 균일 배율로 보호하고 가운데 질감만 확장했다. 03 보유판의 30px 문구는 300px 폭과 양쪽 슬라이스로 수용한다. 03 재료 설명에는 어절 묶음, B·C 의뢰서에는 상단 탭에 명패와 잠금 설명판 리벳 안쪽의 여백을 적용했다. 보급 전후는 28px 라벨과 실제 HP 값을 쓴다.

## 폰트와 텍스트 Material

- [UI/UX 표](INT-078-UX.md)의 글자 위계를 실제 화면에 적용했다. 대표 변경은 01 타이틀 54px와 스탯 좌측 30px·수치 우측 34px, 02 작업대 44px와 강화·확정 34px, 03 본문 28px 및 보유 30px, 04 품목·수량 36px 및 수량 중앙 정렬이다. 05~12는 메인 카드, 의뢰 본문, HUD, 도입 대사, 효과 설명, 기록·상태 제목을 각 패널 안에서 조정했다. 종이는 진한 잉크, 01·02의 어두운 제목은 USS 외곽선을 적용했다.
- 현재 제품의 성장·출정 UI는 NanumGothic-Regular를 직접 또는 USS 상속으로 받는다. HuntPanel의 프로젝트 전용 Panel Text Settings 참조는 비어 있다. U+2212 수학용 마이너스는 레거시 조회가 참을 반환했지만 TextCore 직접 아틀라스 추가에는 포함되지 않았다. Windows 에디터의 실제 비교에서 기호가 보였고 제품 수치 형식은 일반 하이픈을 사용한다. 플랫폼별 대체 글꼴의 선택은 별도 확인 대상이다. [설치된 엔진 감사](../../evidence/INT-078/code/measurements/textcore-6000.4.7f1.json) · [직접 글리프 생성](../../evidence/INT-078/code/measurements/fontasset-direct-glyphs.json)
- Unity 6000.4.7f1에서 실제 Hunt 패널 설정을 복제해 제품 TTF 상속, `unityFontDefinition`에 연결한 임시 동적 TextCore SDF, Windows Arial을 임시 fallback으로 설정한 SDF의 한글·숫자·굵기·외곽선·그림자를 비교했다. 임시 SDF의 아틀라스와 `Hidden/TextCore/Distance Field SSD` Material을 확인했다. 제품 UI는 기존 NanumGothic과 USS 조합을 사용한다. [렌더 비교](../../evidence/INT-078/code/after/font-render/font-render-1920.png) · [바인딩 확인](../../evidence/INT-078/code/measurements/fontasset-binding-probe.json) · [Unity 6.4 텍스트 스타일](https://docs.unity3d.com/6000.4/Documentation/Manual/UIB-styling-ui-text.html)

## 제품과 격리 에디터에서 확인한 범위

- 01 인벤토리 332개, 02 작업대·완료·12b 확인 34개, 03 재료와 04 정산·내역 282개 검사 통과. 확인 취소, 실제 1회 강화, 획득처 왕복, 영수증 조회와 실제 지급량을 기존 포인터 경로에서 확인했다. [검수 로그와 캡처](../../evidence/INT-078/code/after/) · [제품 에디터의 PNG·GUID 확인](../../evidence/INT-078/code/measurements/product-editor-unit01.json)
- 05·06은 66개, 07은 압축 배지와 선택 누름·해제를 포함해 105개 검사 통과. 폴더에 같은 해상도의 실제 화면 전후와 계산된 텍스트·표시 영역이 있다. [05 전](../../evidence/INT-078/code/before/05/1920/) · [06 후](../../evidence/INT-078/code/after/06/1920/) · [07 후](../../evidence/INT-078/code/after/07/1920/)
- 08~11은 격리 Hunt 씬의 1920×1080 전후 다섯 배치가 각각 종료 코드 0을 반환했다. 수정 후 HUD·도입 140개, 발사체 34개, 출정 선택·보급·다음 라운드 289개, 일시정지·포기·실패 78개, 중단 기록 150개 통과. 실제 누름·해제, 멈춤 상태의 전투 입력 차단, 보급·재시도 경로를 검사했다. [수정 후 검사 기록](../../evidence/INT-078/code/after/)
- 12 저장 대기·재시도 19개, 터치 툴팁 17개 검사를 통과했다. 처리 중 상태는 동일 요청의 저장 콜백에서 대기 표시와 버튼 잠금을 검사했다. 응답 유실과 복구는 실제 1920×1080으로 기록했다. 12b 및 12d 확인·누름은 02와 함께 검증했다. [저장 응답 유실](../../evidence/INT-078/code/after/12a-wait/1920/acknowledgement-lost.png) · [12d 강화 버튼 누름](../../evidence/INT-078/code/after/02/1920/primary-held.png)
- 초기 저장의 잠긴 B·C 54개와 1280×720 거점·출정 66개를 검사했다. 잠긴 C의 의뢰서를 휠로 내려 실제 보상을 확인하고 출정 버튼의 고정 위치를 검증했다. 인벤토리를 연 채 1280×720 → 1600×720 → 1280×720으로 바꿔 선택 상태, 버튼 부모·좌표, 실제 포인터 입력 등 318개 검사를 통과했다. 최종 15개 기록의 통과 1,984개, 실패 0개다. 초기 자산 가져오기는 공유 제품 에디터에서, 플레이 검수는 최신 제품 파일을 복제한 격리 Hunt 씬에서 실행했다. 운영체제별 fallback과 Android 실기기 렌더는 검증 범위 밖이다. [C 의뢰서 스크롤](../../evidence/INT-078/code/after/06/fresh/1920/06b-seal-rewards-scroll.png) · [열린 화면 해상도 전환](../../evidence/INT-078/code/after/01-resize/audit.txt)

## 재현과 수정

한글 확대 직후 03 보유·설명, 04b 두 줄 이력, 08 HP, 11 두 줄 설명·기록 버튼에서 필요 글자 높이가 내용 영역을 초과했다. 같은 저장 상태로 화면을 다시 열어 재현했고, 글자 크기를 유지한 채 해당 부모 안의 사용 가능한 폭·높이와 패딩을 조정했다. 수정 전후 캡처와 각 상태별 새 계측이 위 목록에 있다. 툴팁 검증기에서는 재료 탭의 닫기 ID를 잘못 사용한 마지막 단계를 장비 탭을 경유하는 실제 흐름으로 고쳐 재검증했다.

30개 상태의 적용·검수가 끝나 INT-078 Unity UI 반복 점검의 종료 조건을 충족했다. [전후 캡처와 종료 보고](../reports/INT-078-CODE-automation-end.html)
