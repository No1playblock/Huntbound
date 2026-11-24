# CODE-072 타이틀·출정 스킨

## 결과와 기준

- 코딩대화 Codex, 2026-11-20 KST. **통합 대기**. [작업 카드](../tasks/CODE-072.md)의 일회성 작업이다. 자동화 중지 상태를 유지했다.
- 기준 `D:/StealTheMove`, `develop`, `587bd3eccf48a95ee826664cc9880160c06860ba` 위 현재 미커밋 결합본. AGENTS·GAME/TASKS·코딩/RPG UI·AI_VERIFICATION_GUIDE·CODE-067·UX-022 batch05의 실제 납품 명세를 확인했다. 기존 UI Toolkit 및 자산 정규화 절차를 따랐다.
- UX-022의 제빵소 배경과 출정 normal/selected/locked/focus 아트를 실제 타이틀·중앙 상세에 연결했다. 이미 등록된 금속 패널·버튼4상태는 GrowthUI/Art를 재사용했다. 원본 PNG를 바꾸거나 중복 임포트하지 않았다.
- 기존 컨트롤러의 첫 배달3방 진입·창고/격자/중앙 분기·해금·등록·모달/포커스 차단을 유지했다. **제품 C#·씬·실제 카메라 배경·공유 에디터·APK는 변경/조작하지 않았다.**

## 제품 변경

기존 USS2파일과 신규11파일, 총13파일이다.

| 경로 | 연결 |
|---|---|
| `Huntbound/Assets/UI/Hunt.uss` | 타이틀 배경 cover, 메뉴 패널·기존 문구 대비, 첫 배달/출정 버튼 상태와 포커스 스킨 |
| `Huntbound/Assets/Resources/Delivery/DeliveryCentralUI.uss` | 중앙 패널/버튼/상세 진입 상태 스킨, 실제 긴 문구에 맞춘 버튼 크기/여백 |
| 같은 폴더 `TitleArt.meta` | 신규 폴더 GUID |
| `TitleArt/title-bakery.png`, `.meta` | batch05의1920×1080 배경, 바이트 동일 복사 |
| `TitleArt/route-normal/selected/locked/focus.png` 및 각각 `.meta` | batch05의256×96 출정 상태4개, 바이트 동일 복사 |
| `evidence/CODE-072/` | 시작 사본/전체 Assets 해시, 격리 Unity 프로젝트·검사 코드·전후 PNG/측정·로그·종료코드·제품 해시 |

새 PNG만 sRGB·Bilinear·Clamp·무압축·밉맵없음·Read/Write꺼짐·NPOT크기보존으로 임포트했다. 배경은 alpha255 원본의 불투명 환경 그림이며 새 인물/텍스트를 생성하지 않았다. 출정 상태는 원본16px 9-slice를 USS 한 경로로 적용한다. 금속 패널은 기존32/24px, 기존 버튼은16px slice를 재사용한다. 새 Sprite border/PPU를 추가하지 않았다. 배경에는9-slice를 사용하지 않는다.

기존 C#의 메뉴 위치·문구·분기는 그대로 읽는다. USS에서 메뉴 안쪽14px와 최대 높이88%, 어두운 패널/크림 글자, 비활성도 opacity1의 회색 문구를 적용했다. 중앙 버튼은 최종 최소260×72와 padding12/16이다. focus는 폭이 달라지는 테두리 증대 대신 기존2px 경계와 focus 이미지를 사용한다. 장식 배경은 새 VisualElement가 없어 입력 타깃을 추가하지 않는다. 미구현 보상이나 새3방 안내 문구를 하드코딩하지 않았다.

## 실제 검증

**`evidence/CODE-072/Huntbound`**에 작업 시작 당시 제품 Assets/Packages/ProjectSettings를 복제했다. CODE-067의 제품 첫 배달3방 진입이 포함된 실제 결합본이다. Unity6000.4.7f1 숨김 batchmode/D3D11, RenderTexture1280×720 및1600×720을 사용했다. 부팅 전 전용 legacy/central factory를 설치해 모든 프로필은 각 실행의 evidence 폴더에만 저장했다.

| 실행 | 실제 결과 |
|---|---|
| `baseline-play.log`, `baseline-play/` | 변경 전 **199 PASS, 종료0**, 전후 비교 캡처12장 |
| **`skin-play-v4.log`**, `skin-play-v4/` | 최종 **275 PASS, 종료0**, 캡처12장. 새5PNG 실제 임포트/치수도 확인 |
| `skin-play-v4.pid`, `.exit` | 실제 실행 PID와 종료코드0 기록 |
| `verified-product-hashes.csv` | 제품13파일 모두 실제 최종 격리본과 SHA256 일치. 새5PNG는 batch05 원본과 동일 |

199/275는 UI/상태 단언 수이며 독립 완주 수가 아니다. 변경 전/실패/중간 실행을 최종275에 더하지 않는다.

### 확인한 흐름

- 새 프로필의 창고 격자 잠김, 중앙 상세 조회 가능/출정 비활성·실제 잠김 이유.
- 두 화면비의 기존 타이틀 버튼·한국어 문구·첫 배달 focus·정상 입력 타깃. 실제 측정 텍스트 높이와 화면 경계를 검사했다.
- 두 화면비에서 일반 titleStart가 **Bakery 세션/BAK_T01/적1기**를 연다. 닫으면 사용 가능한 타이틀로 돌아온다. 종전 단일 첫방 검수 API로 대체하지 않았다. 이번 검사는3방 전체 재완주가 아니라 CODE-067 제품 진입 회귀다.
- 준비 상태는 **별도 모델 fixture**로 창고 본선 완료를 확정해 만들었다. 실제 본선을 이 검사에서 제압했다고 주장하지 않는다. 이때 격자가 열리고 중앙 상세의 실제 출정 버튼이 활성화된다.
- 중앙 모달이 열리면 배경 타이틀/배지 버튼이 비활성이며, 화면 바깥쪽 pointer pick도 중앙 overlay 안에 머문다. 비활성 첫 배달의 콜백을 고의로 직접 호출해도 뷰/새 출정이 생기지 않는다.
- 상세 닫기는 중앙 진입 버튼에 실제 포커스를 복원한다. 배지 모달 위 중앙 진입은 display:none·disabled·focus 제외 상태를 유지한다.
- 실제 창고 본선·격자 버튼 콜백으로 기존 region 뷰가 각각 열리며 Bakery로 잘못 진입하지 않는다. 각 뷰를 닫은 뒤 실제 중앙 출정 등록을 누르면 타이틀이 즉시 차단되고 중앙 Run이 정확히1개 등록되어 중앙 region 뷰가 열린다.

입력은 실제 UI Toolkit 뷰/컨트롤러의 콜백과 panel.Pick을 사용한 자동화다. 물리 터치/키보드 탭 탐색 전체나 중앙 전투 완주·전달 재확정·저장 실패 복구까지 다시 검증한 결과는 아니다. 중앙 등록 이후 전투 카메라는 이번 스킨 변경 대상이 아니다.

### 직접 확인한 이미지

- 변경 전 `baseline-play/ready-16x9.png`를 직접 열어 단색 배경과 기존 버튼을 확인했다.
- 초기 `skin-play-v1/fresh-16x9.png`/`central-locked-16x9.png`, 수정 후 v2의 `fresh-20x9.png`/`ready-16x9.png`/`central-ready-20x9.png`를 직접 확인했다.
- 최종 v4의 `fresh-20x9.png`, `central-locked-20x9.png`, `central-ready-20x9.png`를 직접 열어 배경/잠김 문구/한 줄로 들어간 중앙 버튼을 확인했다. 모든12장과 모든 가능한 큰 글자·컷아웃 환경을 육안 확인했다고 표현하지 않는다.

## 실패·수정·재검증

1. `skin-play-v1.log`는20:9 중앙 출정 버튼에서 실제 텍스트 높이가 가용 높이를 넘는 것을 발견했다. 기존 최소200×60과 좌우 여백만으로 긴 문구가 줄바꿈됐다. **DeliveryCentralUI.uss만** 최소260×72·padding12/16·flex-shrink0으로 고쳤다. v2에서 해당 중앙 두 화면비 검사는 통과했고, v4의 동일 조건 전체 검사/최종 캡처로 수정 판정했다.
2. `skin-play-v2.log`는 이번 범위 밖인 배지 모달 내부 `badgeEquipmentClose`의20:9 glyph 높이 검사에서 실패했다. 배지 C#/USS를 수정하지 않고 최종 하네스에서 **이번 스킨 대상인 타이틀/중앙만 glyph 높이 검사**하도록 구분했다. 배지 모달의 중앙 버튼 숨김·입력/포커스 차단 검사는 계속 수행했다. 배지 내부 글꼴 높이의 원인은 미확인이고 배지 UI 담당에게 별도 확인을 제안한다. 수정 전 검사 소스는 `before/harness-v2.cs.txt`다.
3. `skin-play-v3.log`는 검사 시작 전 Unity의 **System out of memory**로 비정상 종료했다. 완료 검사나 제품 오류로 판정하지 않았다. 로그와 crash 경로 안내를 보존했다. 이후 실행 Unity가 없음을 확인하고 `-job-worker-count 2`로 제한한 v4에서275 PASS 및 실제 종료0을 얻었다. 메모리 부족의 구체 원인/성능 개선을 주장하지 않는다.

## AI 작업·판단과 통합 요청

- 사용자는 batch05 스킨 연결·기존 분기/차단 유지·20:9 잘림 수정과 재검수를 지시했다. Codex가 자산 선별/USS·신규 메타 연결·격리 검사·이미지 판독·기록을 수행했다. 세부 모델명은 도구에 표시되지 않아 미확인이다. 사용자 미적 판단 이유나 실기기 검수를 추정하지 않았다.
- 타이틀/중앙 스킨에는 필요한5PNG만 신규 복사하고 이미 등록된5개 패널/버튼은 재사용했다. 원본 메타/이미지와 공용 GAME/TASKS·타 작업 문서를 수정하지 않았다.
- 시작 이후 다른 담당의 성장 브리지/검증기·GrowthStyles/GrowthText/DeliveryGrowthScreen 변화가 `existing-file-changes.csv`에 함께 관찰됐다. 이 작업에서는 해당6파일을 수정/복구하지 않았다. 최종 검증은 시작 사본 + 이번13파일이며 그 뒤 동시 작업 변경까지 검증한 것은 아니다.
- 통합은13파일을 함께 인수하고 기존 GrowthUI/Art 참조를 유지한다. 다음 우선순위는 **최신 결합판에서 물리 터치/포커스·큰 글자와 배지 닫기 높이**를 확인하는 것이다. 실제 Android·컷아웃·전체 저장 복구·성능/메모리는 미검증이다. 공유 에디터·APK 추출/배포·자동화 재개 없음.
