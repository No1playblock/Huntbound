# CODE-057 중앙 반송국 검수판의 분류기 배치

## 결과

- 코딩대화 Codex, 2026-11-19 KST. 요청 상태 **통합 대기**.
- 기준: `D:/StealTheMove`, `develop`, `587bd3eccf48a95ee826664cc9880160c06860ba` 및 기존 미커밋 결합판. 카드·GAME/TASKS·코딩 역할·RPG 전투/코딩·AI_VERIFICATION_GUIDE·CODE-056·ART-060 batch06 인계를 읽었다.
- `RET_CONTROL`에만 ART-060 분류기를 월드 XY 수직 후경으로 연결했다. 바닥·수면·앞 단면은 기존 창고 자산을 재사용한다. 런타임 코드나 씬 수정 없이 기존 환경 로더로 적용된다.
- 격리 Unity 6000.4.7f1에서 중앙 검수 **469 PASS**, 기존 제품 회귀 **79 PASS**, 합계 **548 PASS**. 임포트 검사 1건은 별도다. 검수 경계의 진행 읽기/쓰기 시도는 각각 **0회**다.
- 자동화5-2는 일시중지를 유지한다. 공용 에디터·HuntView·전투/저장 코드·제품 타이틀·정산/보상·GAME/TASKS·다른 작업 문서는 수정하지 않았다. APK 추출·배포도 수행하지 않았다.

## 변경 파일과 연결

| 경로 | 변경 및 용도 |
|---|---|
| `Huntbound/Assets/Resources/Delivery/Environment/EnvironmentLayouts.json` | 기존 목록 끝에 `Delivery/Environment/CentralReturnControl` 추가. 기존 다섯 창고 및 단독 제빵소 참조 유지 |
| 같은 폴더 `CentralReturnControl.json`, `.meta` | `RET_CONTROL` 전용 환경 정의. 바닥·수면·앞 단면·분류기 총4개 |
| 같은 폴더 `central-sorter.png`, `.meta` | ART-060 원본 PNG 복사, PPU128·발 피벗·수직 Sprite 임포트 |
| `evidence/CODE-057/` | 변경 전 해시/목록, 격리 프로젝트, 검사 코드, 실행 로그, 캡처, 검수 원장 감시 근거 |

제품 파일은 기존 JSON1개 수정과 신규 PNG/JSON/메타4개다. 기존 `.meta` GUID는 바꾸지 않았다. 새 PNG GUID는 `5e58af2e55be44e5914621e58daadc3c`, 새 JSON GUID는 `a92493504f2e41e490890c3524c5370f`다. PNG SHA256은 `CC0436650E6DCC37ED685BF324C433EADF3F76D9BB6DE13F100069FC2AD4F450`로 ART-060 원본과 같다.

분류기는 `(-0.4,0,2.9)`, XY배율 `.28`, Z배율1, 원본1024×768, PPU128, 정규화 피벗 `(.5,32/768)`이다. 회전은 identity이며 billboard가 아니다. Bilinear/Clamp/무압축/밉맵 없음/FullRect/Texture2D Sprite로 임포트했다. 위치·크기·참조는 JSON만 고쳐 조정할 수 있다. 실제 분류기 정렬값은 `100-round(2.9×10)=71`이다. 정적 Sprite이며 새 공격 개체·Animator·충돌체는 없다.

기존 메뉴 `Tools > Delivery > Central Return Preview`에서, 실행 중인 Hunt 씬의 Editor Play 모드로 진입한다. `RET_ENTRY→RET_SORT→RET_CONTROL`에서 마지막 방에만 새 환경이 나온다. 첫 두 방의 임시 바닥은 유지되며 마지막 방에서 입구로 Restart하면 분류기 캐시가 숨겨지고 임시 바닥이 복원된다. 제품 타이틀에 중앙 출정을 등록하지 않았다.

## 실제 검증

검증본은 `evidence/CODE-057/Huntbound`다. 공용 프로젝트를 실행한 것이 아니며, 테스트 프로필과 출력은 이 작업의 evidence 아래에 둔다. `run-verification.ps1`에 실행 방법을 남겼다. 프레임 대기 뒤 1280×720(16:9), 1600×720(20:9) RenderTexture를 캡처했다. 모델 입력과 실제 UI 콜백을 사용했고 HP·위치·적 타이머를 주입하지 않았다. 물리 터치 검수는 아니다.

| 행동 | 결과 | 근거 |
|---|---|---|
| 원본 아트 임포트 및 C# 컴파일 | Sprite 로드, 픽셀 피벗 `(512,32)` 확인, 종료0 | `import.log`, `Code057Import.cs` |
| 3방 기본공격/회피, 흡수/재발송, 측면 봉인기 우선의 세 접근 | 원래 HP·적 구성으로 각각 완료, 별도 확인은 메모리에서 한 번만 처리 | `central-v2.log`, `Code057CentralPlay.cs` |
| 마지막 방의4개 렌더러·참조·위치·크기·바닥 XZ·소품 XY·정렬 | 데이터와 실제 컴포넌트 일치, 기존 감독기만 전투 개체로 존재 | 같은 로그의 환경 검사 |
| 빨간 원형 충격파와 보라 직선 돌진 | 실제 공격 ID와 표시 ID 일치, 두 화면비에서 렘·감독기·주요 예고/퇴로 판독 | `central-v2/red-pulse-*`, `purple-dash-*`, `basic-boss-arrival-*` |
| 분류기 근접 앞뒤 | 실제 보행으로 뒤 `(−.40,3.03)` 정렬70, 앞 `(−.40,2.25)` 정렬78; 분류기71과 순서 일치 | `sorter-near-behind-*`, `sorter-front-*` 두 비율 각1장 |
| 완료·재시작·실제 피격 패배·종료·재진입 | 완료 문구, 새로운 입구 출정, 원래 소유 화면 복원, 캐시 숨김/기존 바닥 복원 | `basic-completed-*`, `actual-failure-*`, `control-cache-restart-entry-20x9.png`와 로그 |
| 진행 저장 경계 | 장착/진행중/정산가능 원장 함정 및 파일 없는 프로필 양쪽에서 Read0/Write0, 기존 primary/backup/lock 파일 집합·해시·전체 snapshot 동일, 새 프로필 파일 생성0 | `central-v2.log` 최종469 PASS, `setup-fixture-*`, `existing-ledger/` |
| 기존 제품 출정/정산/비교/장착 | 실제 격자 전투와 완료로 두 배지를 지급, 명시적 장착 후 다음 출정 효과 확인,79 PASS/종료0 | `product-regression.log`, `Code057ProductRegression.cs`, `product-regression/` 캡처12장 |
| 기존 파일 보존/검증본 일치 | 시작 시108개 중 기존107개 그대로, 환경 catalog만 수정. 제품5파일이 검증본과 SHA256 일치 | `before/hashes.csv`, `baseline-changed-files.txt`, `verified-product-hashes.txt` |

중앙 검수 최종 로그는 `469 PASS CAMERA 10331 PROGRESS_READ_ATTEMPTS 0 WRITE_ATTEMPTS 0`, 종료0이며 PNG34장을 남겼다. 직접 연 캡처는 두 화면비의 감독기 도착·빨간 충격파·보라 돌진·근접 뒤, 16:9 근접 앞/완료, 20:9 측면 우선 완료/입구 재시작이다. 뒤에서는 모자와 얼굴 및 목 부분이 보이고 몸통과 하체는 분류기에 가려진다. 앞에서는 렘이 분류기 앞에 정상 표시된다. 분류기의 가로3배출구와 감독기의 큰 아치형 몸체는 구분된다. 캡처 조건의 분류기·주요 전투 예고가 HUD에 가려지지 않았으나 모든 카메라 위치의 가림0을 주장하지 않는다.

무저장 감시는 정상 앱 시작과 테스트 설정 후 전용 검수 Open부터 Close/Restart/완료까지다. 감시 Integration 생성자의 정상 사전 Read는 감시를 켜기 전에 끝내고 계수를 초기화했다. 파일 비교를 위한 감시 밖의 audit read 및 테스트 원장 준비는 있다. 앱 부팅 전체의 IO0이라는 뜻이 아니다. 제품 회귀는 별도 테스트 파일에 정상 지급/장착을 저장하는 검사이며 검수 Read0/Write0 계수에 포함하지 않는다. 제품의 본선 해금 선행조건은 모델 fixture이고 두 격자 보상은 실제 전투/UI 완료다.

## 실행 중 문제와 한계

첫 시도 `central-v1.log`는 C 드라이브 공간 부족이 관찰된 시기에 Play 검사 진입 전 D3D11 staging texture 생성 실패와 Thread assertion으로 중단됐다. 근본 원인을 단정하지 않는다. 기존 파일을 삭제하지 않았고 D의 작업 전용 TEMP/TMP로 재시도한 `central-v2.log`에서 동일 제품/검사 소스로 통과했다. 제품 배치값을 재시도 때문에 바꾸지는 않았다.

최종 로그에도 기존 UnityEditor.Search.SearchDatabase 초기화의 ArgumentOutOfRangeException 및 라이선스 진단이 있다. C# 컴파일 오류 없이 검사 완료와 프로세스 종료0을 확인했으며 콘솔 오류0으로 보고하지 않는다. 실제 Android 기기·손가락 터치·성능·Player 빌드·실제 사용자 원장·모든 경계/카메라 위치는 미검증이다. 앞뒤 근접 캡처는 감독기 제압 후 별도 완료 확인 전의 보행이다. 전투 중 해당 후방 위치에서의 모든 공격 조합을 전수 확인하지 않았다.

## 판단과 통합 요청

- 사용자가 지정한 범위: 기존 분류기 수직 후경, 기존 감독기/예고·무저장·화면비 검증. 사용자에게 별도 미적 판단이나 승인 이유를 귀속하지 않는다.
- AI 수행: 기존 환경 로더 검토, 데이터/메타 작성, 아트 복사, 격리 검증 설계/실행과 캡처 판독, 기록. 모델명 미확인. 검증 보조 에이전트는 이 작업 evidence 전용 검사 소스만 작성했다.
- AI 배치 판단: 기존 근접 가림 검증에서 사용한 낮은 수직 소품 크기를 참고해 XY `.28`로 두고, 실제 두 비율 캡처에서 얼굴 노출과 전투 구분을 확인했다. 그림을 새로 생성하거나 아티스트 원본을 수정하지 않았다.
- 통합 담당에게 CODE-057 **통합 대기** 전환과 제품5파일 인수를 요청한다. 기존 소유 에디터에서 메뉴 진입 후 실제 손 조작과 후방 퇴로를 확인하는 것이 다음 우선순위다. 중앙 정식 해금·완료 원장·보상은 별도 배정 전까지 확장하지 않는다. GAME/TASKS의 최종 판정/연결 갱신은 통합 담당이 수행한다.
