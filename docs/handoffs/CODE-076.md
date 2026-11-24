# CODE-076 공용 금속 패널 픽셀 매핑 수정

## 결과

- 코딩대화 Codex, 2026-11-20 KST. **통합 대기**. [카드](../tasks/CODE-076.md)의 공용 패널3스타일만 수정했다. 자동화 중지를 유지했다.
- 기준 `D:/StealTheMove`, `develop`, `587bd3eccf48a95ee826664cc9880160c06860ba` 위 CODE-073 최신 결합판. AGENTS·GAME/TASKS·코딩/RPG UI·AI_VERIFICATION_GUIDE와 UX-022 말미의 CODE-068/072/073 테두리 관찰을 읽었다. UI Toolkit/기존 자산 검수 절차를 적용했다.
- **원본 PNG256×96과 실제 로드된 Texture256×128의 세로 좌표 차이**를 확인했다. 상하 slice24가 금속선 일부를 중앙 늘림 영역에 포함하므로 선이 두껍고 흐려졌다. 현재 임포트 좌표에 맞춰 **상하 컷만24→32**로 보정했다.
- 제품 변경은 USS3파일의 숫자6개뿐이다. 원본 PNG·meta·C#·배율·레이아웃·버튼·거래/저장·씬·카메라·공유 에디터·APK는 변경하지 않았다.

## 측정과 원인

공용 원본/Resources 파일의 SHA256은 같은 `375DC51489F68BC73A8AB61A932373F6048725641BDC40C2ED8C3F22559CEEA1`다. 실제 임포터의 nPOTScale1과 **로드된256×128**을 읽었으며 원본 재생성/덧칠을 할 근거가 없었다.

`evidence/CODE-076/probe-v2/`는 같은1024×384 패널에 기본·slice없음·scale1·scale0.25·legacy stretch·size100%·contain·보정32의 조건을 한 항목씩 바꾼 독립 렌더다. 실제 resolvedStyle/배경 크기/Texture 치수는 각 JSON, 로드된 Texture의 GPU 복사본은 `imported-panel.png`다.

- 원본 중앙 금속선은 y18~19, 로드된 이미지에서는 y24~26 부근이다. 기존 상하24 컷이 금속선 시작을 잘라 선의 일부가 중앙 스트레치에 들어갔다.
- 원본 세로 컷24×실제높이128/원본높이96 = **32**다. 가로는256→256이므로 좌우32를 유지한다.
- 실제 slice32/24/32/24와 scale1이 이미 적용되고 있었다. scale1을 명시하거나 background-size100%/legacy stretch를 지정한 대조군은 기본과 픽셀 동일이었다. 따라서 ‘slice 전체 미적용’이나 배율 기본값 누락으로 단정하지 않았다.
- 보정 대조군은 상하32만 바꿨다. 같은 중앙 수직 샘플의 강한 금색 연속 구간은 **7→2물리픽셀**이 됐다. scale0.25만 바꾼 경우는8픽셀이라 원인 해결로 채택하지 않았다.

위 픽셀 조건은 R>90, R−G>12, G−B>12다. 제어 렌더는 x600/y120~183, 실제 화면은 패널 폭55% 지점에서 위쪽4~80UI단위 범위를 읽었다. 이는 정의한 금색 구간의 최대 연속 길이이며 전체 알파 테두리 폭/모든 장치의 선폭을2px라고 보증하는 수치가 아니다. `cause-measurement.json`, `panel-comparison.json`, 재현 스크립트 `compare-panels.py`에 값과 절차를 기록했다.

## 변경 파일

| 파일 | 최소 변경 |
|---|---|
| `Huntbound/Assets/Resources/Delivery/GrowthUI/GrowthStyles.uss` | `.growth-panel` 상하 slice24→32. 정산·인벤토리·정비 공용 |
| `Huntbound/Assets/Resources/Delivery/DeliveryCentralUI.uss` | `.central-panel` 상하 slice24→32 |
| `Huntbound/Assets/Resources/Delivery/DeliveryBadgeEquipmentUI.uss` | `.badge-equipment-panel` 상하 slice24→32 |
| `evidence/CODE-076/` | 시작 사본/해시·격리 프로젝트·측정/회귀 하네스·로그/종료코드·전후 캡처·4배 확대 비교·제품 해시 |

좌우32, scale1, 패널/버튼의 위치·크기·패딩·border·font·활성 규칙을 유지했다. `verified-product-hashes.csv`는 제품3파일과 실제 검증본 일치를 보인다. 시작 Assets 전체와 비교한 `existing-file-changes.csv`도 **위3파일만 변화**였고 PNG/meta/C# 변화가 없었다. GAME/TASKS/타 인계는 수정하지 않았다.

## 실제 검증

`evidence/CODE-076/Huntbound`에 작업 시작 당시 제품 Assets/Packages/ProjectSettings를 복제했다. Unity6000.4.7f1/D3D11 숨김 batchmode·worker2개다. 다른 실제 Editor가 있으면 실행하지 않는 가드로 ART-063 등의 검증과 겹치지 않게 순차 진행했다. 각 하네스는 evidence 안의 legacy/central/growth/UI 저장을 부팅 전에 설치했다. 제품 화면의1280×720·1600×720 캡처용 RT/읽기 Texture도 두 화면비별로 재사용했다.

| 검사 | 변경 전 | 변경 후 |
|---|---|---|
| CODE-073 실제 제품 흐름 복제 | `product-before.log` **158 PASS/종료0** | **`product-after.log`158 PASS/종료0**, PNG18장 |
| 장신구/미보유/명시 장착/모달 | `badge-before.log` **60 PASS/종료0** | **`badge-after.log`60 PASS/종료0**, PNG7장 |
| 타이틀·각 출정·중앙/배지 차단·포커스 | `title-before.log` **305 PASS/종료0** | **`title-after.log`305 PASS/종료0**, PNG12장 |
| 실제 전후 표시/입력 영역 비교 | 동일 이름의 JSON/PNG | **`panel-comparison.json`453조건 통과**, 확대 비교10쌍 |

최종 Unity 합계는 **523단언=158+60+305**, 캡처37장이다. 변경 전 반복을 더하지 않았고523판의 독립 완주가 아니다. 별도453조건은 실제 두 번의 렌더 측정 비교다.

제품 흐름은 원래 수치의 실제3방 완주→지급 영수증→장착/손 정비→새3방의 피해12→15→반복 보상0을 실행했다. 정산/인벤토리/정비16:9·20:9 캡처를 위해 evidence 하네스에 반대 화면비 캡처 시점만 추가했다. 컨트롤러의 합성 버튼/모델 시간 입력이며 물리 터치 검증은 아니다. 장신구의 보유 준비는 모델 fixture이며 비교/닫기는 읽기 전용, 명시 교체만 기존 승인으로 revision1 증가했다.

중앙 잠김/가능, 타이틀 첫 배달 진입과 창고/격자/중앙 분기, 중앙 모달의 배경 출정 차단·밖 클릭 타깃·직접 콜백 우회 차단, 상세 닫기의 호출 버튼 포커스 복원과 배지 모달 위 중앙 버튼의 숨김/disabled/focus 제외를 재확인했다.

453조건은 **모든 전후 캡처의 표시 패널 수/경계, 버튼 수·이름·문구·enabled·실제 hit rectangle이 같음**과, 실제 Texture256×128·좌우/scale 불변·상하32 적용을 확인했다. 실제 화면에서 같은 정의로 측정한 강한 금색 구간은 성장 화면16→2, 장신구15~16→2, 중앙10~12→2픽셀이었다. 원래 UI의 내용·거래 상태와 구분한 렌더 지표다.

## 직접 이미지 확인과 확대

- 제어 렌더의 `growth-default`, `no-slices`, `scale025`, `legacy-stretch`, `corrected-slices`를 직접 열어 비교했다.
- 실제 수정 후 `product-after/first-settlement-16x9.png`, `maintenance-success-20x9.png`를 직접 열어 영수증/문구와 얇아진 테두리를 확인했다.
- `enlargements/`에는 정산·인벤토리·정비·장신구·중앙의 **각16:9/20:9 전후10쌍**을4배 nearest로 확대한30PNG가 있다. 이들은 게임 에셋이 아닌 캡처 분석 산출물이다.
- 직접 연 비교 보드는 `product-first-settlement-20x9-comparison.png`, `product-title-inventory-20x9-comparison.png`, `product-maintenance-success-16x9-comparison.png`, `badge-compare-20x9-comparison.png`, `title-central-ready-20x9-comparison.png`다. 모든37장/30확대PNG를 육안 확인한 것은 아니며 자동 비교와 구분한다.

## AI 작업·실패/한계·인계

- 사용자가 정한 방향은 원인을 측정한 최소 USS 수정과 확대/버튼/포커스 회귀다. Codex가 원인 분리 측정·숫자6개 수정·evidence 하네스 복제·비교/이미지 판독·기록을 수행했다. 세부 모델명은 도구에서 미확인이다. 사용자의 미적 판단 이유를 추정하지 않았다.
- 초기 독립 probe는 원래 HUD를 제거해 단일 패널을 그리는 과정에서 기존 safeArea 콜백의 `safe.panel`이 비어 **HuntView.ApplySafeArea NullReferenceException**을 기록했다. 원인 분리용 하네스의 host 제거 부작용이며 로그를 보존했다. 제어 렌더/JSON은 생성됐고, 원래 host를 보존한 실제 세 회귀는 모두 완료/종료0이었다. 콘솔 오류0으로 보고하지 않는다. 기존 SearchDatabase 시작 예외도 제품 오류와 구분한다.
- 비교 스크립트 최초 실행은 Windows 기본 cp949로 한국어 JSON을 읽다가 중단됐다. 분석기만 UTF-8 명시로 고쳤고453조건/확대 자료 생성을 완료했다. 제품 코드는 바꾸지 않았다.
- 타이틀 메뉴와 미니맵도 같은 리소스를 사용하지만 이번 소유3스타일 밖이다. 필요 시 통합 변경 제안은 `Hunt.uss .title-content`, `Warehouse.uss .warehouse-minimap`의 **실제 로드128높이 기준 상하 컷 검토**다. 이 작업에서는 수정하지 않았다. 버튼/행의 다른 자산에 동일 수치를 일괄 적용하지 않는다.
- 현재 임포트된256×128과 렌더를 기준으로 한 수정이다. 향후 임포트 크기가 달라지면 실제 Texture 크기와 컷 대응을 다시 확인한다. 원본 파일을 재생성할 필요는 없다. Android/GLES Player·물리 입력·큰 글자/컷아웃·성능·중앙 전투 전달 모달의 직접 재완주는 미검증이다.
- 통합은3USS delta를 인수하고 최신 결합판에서 실제 손 조작/미적 판단을 확인해 GAME/TASKS 상태를 갱신한다. 공유 에디터·씬·APK·자동화 재개 없음.
