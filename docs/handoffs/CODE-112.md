# CODE-112 미배달국 타이틀 정리

- 결과: 제품 적용, **통합 대기**. 사용자 보고서와 전후 캡처는 [CODE-112 HTML](../reports/CODE-112.html). 2026-11-20, D:/StealTheMove, develop / 587bd3eccf48a95ee826664cc9880160c06860ba 및 작업 시작 당시 공유 변경을 보존했다.
- 사용자가 요청한 범위: 플레이어용 메인 스토리·별도 콘텐츠·인벤토리 구분, 이전 검수 메뉴 숨김, titleStart와 저장/테스트 접근 보존. AI가 전용 partial·USS·문구 데이터를 작성했다. 모델명 미확인. 사용자 체감 또는 선택 이유는 추측하지 않았다.

## 변경 파일과 연결

- `Huntbound/Assets/Scripts/HuntView.cs`: 기존 파일에 BuildPlayerTitle 1곳과 복구 표시 갱신 2곳만 추가. 시작 상태를 복사한 `evidence/CODE-112/before/HuntView.cs`와 비교한 `product.diff`에 정확한 3줄 변경을 보존했다.
- `Huntbound/Assets/Scripts/HuntViewPlayerTitle.cs`와 신규 meta: 기존 titleContent 안에 숨긴 검수 컨테이너를 유지하고, 기존 chapterLaunch와 인벤토리 버튼을 플레이어 영역으로 이동한다. 메인 스토리는 현재 진입 가능한 다음 본선, 별도 콘텐츠는 REDELIVERY_T1/B_T1/C_T1 상세를 각각 선택한다. 공개 ChapterDispatchScreen.SelectOffer를 사용한다. 기존 ChapterProductSource의 요청/정산 콜백을 그대로 사용한다.
- `Huntbound/Assets/Resources/Delivery/PlayerTitle.meta`, `PlayerTitle/Presentation.json`, `PlayerTitle/PlayerTitle.uss`와 신규 meta: 문구와 전용 스타일. 신규 씬 참조 등록 없이 Resources 로드. 타이틀 배경은 기존 자산 사용.
- `titleStart`는 기존 이름과 BeginHunt 콜백을 가진 채 숨김 컨테이너에 남는다. 창고·중앙 검수 버튼도 제거하지 않았다. 기존 pending 재시도 버튼이 초기부터 존재할 때에는 숨김 영역에서 다시 꺼내며, 이후 갱신에서 만들어지는 재시도 버튼도 기존 경로에 유지한다. 중앙 저장 문제가 있는 경우에는 별도 복구 래퍼를 표시한다.
- GAME/TASKS/카드, UX-027 소유 파일, HuntViewChapterDispatch.cs, HuntViewCentral.cs, 기존 Hunt.uss, 씬·저장·전투·모션·기존 meta는 수정하지 않았다. 현재 소스/격리 사본 일치 및 보호 파일 비교 14개 PASS: `evidence/CODE-112/source-verification.json`.
- 검수 도중 UX 담당이 제품 어댑터의 본선 표시에 storyLocked 인수를 추가했다. 이를 되돌리지 않고 최신 어댑터·지도 사본을 격리 프로젝트에 다시 복사하여 최종 결합 검사를 재실행했다. 이 파일의 시작 대비 해시 변경은 동시 작업이며 CODE-112의 작성 변경이 아니다. 검증 스크립트는 이를 보호 파일 불변 검사와 구분하고 현재 사본 일치를 검사한다.

## 실제 검증

- Unity 6000.4.7f1 / D3D11, 전용 `evidence/CODE-112/Huntbound`의 batch Play. 공유 Editor/MCP는 조작하지 않았다. 시작 전 회사·제품 이름을 CODE112Verification으로 바꾼 격리 사본이며, legacy/성장/화면 문맥/1장/재배달/B/C/중앙 저장은 전부 명시적인 메모리 저장소를 주입했다. 실제 사용자 저장을 사용하지 않았다.
- 변경 전 실제 타이틀 캡처 exit 0. 최종 변경 후 **37개 검사 PASS, exit 0, PNG 8장**. `after-play/result.json`, `after.log`, `after.exit`; 기존 테스트를 이번 통과 수에 합산하지 않았다.
- 1280×720 및 960×540에서 주요 5개 버튼 모두 패널 안, 실제 패널 기준 높이 48 이상. 전후 1280 캡처와 변경 후 960 캡처 직접 확인. 한국어 줄 잘림·메뉴 겹침 없이 세 구분이 보인다.
- 메인 버튼에서 실제 지도 화면 열림, 별도 버튼에서 각 활동 상세 선택, 신규 프로필에서 세 활동 모두 실제 출정 버튼 잠김 유지. 인벤토리 열기/닫기 및 기존 저장 콜백 복귀, 인벤토리 중 메인 버튼 콜백 재호출 시 중복 화면 열리지 않음. 조회 전후 성장 원장 직렬화 내용 동일.
- 숨긴 titleStart의 실제 콜백으로 기존 첫 배달 View/Bakery가 생성됨. 테스트에서 사용한 callback reflection은 evidence 하네스에만 있다. 전체 순서 중 메모리 쓰기 3회는 화면 문맥과 첫 배달 진입 등 기존 콜백의 결과이며, 무저장 검사로 보고하지 않는다. 신규 지급·해금·저장 형식을 추가하지 않았다.
- 테스트 코드·런처·재현: `evidence/CODE-112/Code112Play.cs`, `run-play.ps1`, `prepare.py`, `verify.py`. 최종 재실행은 소스 partial 및 최신 UX 지도 사본을 동기화한 뒤 `powershell -NoProfile -ExecutionPolicy Bypass -File evidence/CODE-112/run-play.ps1 -Phase after`.

## 발견한 문제와 수정·범위 밖 제안

- 초기 결합 실행은 버튼 검사 32개를 통과했지만, 지도 선택 뒤 기존 `HuntViewChapterDispatch.cs:62`의 ScrollTo가 스크롤 컨테이너 밖 지도 지점을 대상으로 하여 ArgumentException을 냈다. `evidence/CODE-112/initial-play/after.log` 보존. 따라서 초기 결과를 정상 결합 성공으로 채택하지 않았다.
- CODE-112의 새 진입은 기존 버튼 콜백을 전용 OpenPlayerChapter로 바인딩하고 같은 ChapterProductSource와 생성자/가드를 유지하면서 공개 SelectOffer를 직접 호출하도록 수정했다. 최종 타이틀→메인 및 세 활동에서는 이 ScrollTo 예외가 재발하지 않았다.
- **통합/UX-027 담당 제안:** 기존 ShowChapterOffer의 예약 콜백은 다른 화면의 재진입/선행 조건/획득처 이동에서도 호출된다. 해당 소유자에게 `if (list != null && row != null && list.contentContainer.Contains(row)) list.ScrollTo(row);`처럼 실제 목록 자손인지 확인하도록 요청한다. 이 파일은 수정하지 않았다. 타이틀 진입 외 모든 선행 조건·획득처 경로는 이번 회차 미검증이다.
- 최종 로그의 UnityEditor.Search.SearchDatabase 시작 인덱싱 ArgumentOutOfRangeException은 기존 변경 전 실행에도 있다. 제품 타이틀 예외 없음과 Console 전체 오류 0을 구분한다.

## 미검증·다음 우선순위

- 실제 기기 터치, 디스크 오류/이전 미확정 기록 복구 주입, 모든 기존 출정 종료 후 복귀 경로는 미검증. APK 빌드·추출·배포, 자동화 생성/삭제 없음.
- 통합 담당에게 통합 대기 전환을 요청한다. 다음은 위 ShowChapterOffer 자손 가드 반영과 UX-027 최종 지도에서 실제 출정→복귀/선행 조건 선택 결합 검수다. UX 지도 자체 완료 여부를 CODE-112 완료로 대신 판정하지 않는다.

## 자동화 종료 점검

- 2026-11-20 23:36 KST, 예약 automation-2. 이미 제품 적용 및 최종 검증·인계를 마쳐 중복 구현을 반복하지 않는다. 이번 회차에는 제품 파일을 변경하거나 Play를 재실행하지 않고 기존 37개 검사 결과와 캡처 존재를 확인했다. HTML의 자동화 종료 기록에 변경 범위·화면·증거·미검증 항목 및 종료 이유를 보존한 후 해당 예약 삭제를 진행한다. 통합 대기 상태와 후속 소유권은 유지한다.
- 삭제 결과: 자동화 관리 도구가 automation-2의 `deleteStatus=deleted`를 반환했다. 다른 예약은 변경하지 않았다.
