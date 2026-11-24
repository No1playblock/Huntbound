# CODE-104 1-3~1-6 실제 Play·해금 재조회 최종 QA

## 결과·검수 범위

2026-11-20 KST, 콘텐츠제작/통합 검수 Codex. [CODE-104 카드](../tasks/CODE-104.md)와 기획·통합의 후속 QA 배정에 따라 **기존 구현과 초기229회 증거를 인수·보존하고 현재 제품을 새 사본에서 검증**했다. **최종 QA 납품·통합 대기 요청**이다. 이 담당은 제품 코드를 작성/수정하지 않았으며 완료된 런타임 구현은 이전 코딩 담당의 산출물이다.

`D:/StealTheMove`, develop / `587bd3e` 위 기존 변경을 보존했다. AGENTS·GAME/TASKS·담당 카드·통합/코딩·RPG 공통/콘텐츠·AI_VERIFICATION_GUIDE, DES-069·CODE-099/100/101/102/103 및 실제 제품 파일을 대조했다. 수정 범위는 **`evidence/CODE-104/final-qa/`와 이 인계뿐**이다. 제품 C#/JSON/meta·공유 씬/Editor·실사용 저장·GAME/TASKS·다른 인계·APK는 변경하지 않았다. 중지된 코딩 자동화도 재개하지 않았다.

**최종 결과:** 실제 Unity Play의1-3~1-6 **234회 단언/32PNG**, 완료 지점별 **별도 프로세스 재조회3회 각11단언/3PNG**, 네 프로세스 모두 종료0. 초기229회나 반복 재조회를 합쳐 독립 기능 수로 표시하지 않는다. 재조회는 **1-3 B만 →1-4 C 추가 →1-6 1장 완료·다음 장 미등록/출정 불가**를 확인했다.

## 현재 구현·이전 증거와의 대조

- 현재 실제 데이터는 `Huntbound/Assets/Resources/Delivery/ChapterStages/Stage13.json`~`Stage16.json` 및 각 `Environment-D66_*.json`이다. 네 스테이지의12방/적22개 역할·좌표·HP/가드·첫 시차·문8개와 환경 placement를 DES-069 후보에 대조해 일치했다. 역할은 `patrol`/`purple`/`red`/`supervisor`이며 보라는 CODE-101의 별도 `Delivery/PurpleSealer`/`purple-sealer` 프로필이다. 정확한 경로/대조는 아래 final-verification.json의 dataMapping에 있다.
- 현재 `DeliveryViewChapterStage.cs`와 `ChapterStages/`의 실제 session/완료 writer/정식 catalog를 사용했다. 완료 전 문/명시 종료·생존·방 증거·선행 재검증은 실제 제품 경로다. 기존1-1은 첫 배달 영수증으로 읽고1-2~1-6 완료 writer 영수증은5개다.
- 초기 사본과 다른 현재 C#/JSON 입력은 **6개**다: `DeliveryView.cs`, `DeliveryViewEnvironment.cs`, `DeliveryViewMailPresentation.cs`, `DeliveryMailPresentationSettings.cs`, `MailPresentation.json`, `Environment/BakeryFirstRoom.json`. 즉 CODE-102 표시 훅/설정과 CODE-103 첫방 필터/레이아웃이 포함된 조합을 새로 검증했다. 이전229회만 현재 결합의 근거로 재사용하지 않았다.
- 기존 `chapter1-initial/result.json`의229회·종료0 및 이전 두 stage13 실행을 포함한 **증거110개 파일**의 바이트 해시는 그대로다. 기존 `evidence/CODE-104/Huntbound`도 조작하지 않았다.

## 새 QA 환경과 입력

[final-qa/prepared.json](../../evidence/CODE-104/final-qa/prepared.json)의 별도 프로젝트 `evidence/CODE-104/final-qa/evidence/CODE-104/Huntbound`에서 Unity6000.4.7f1 / Windows / 숨김 batch D3D11 /worker2로 실행했다. 기존 격리 프로필 helper와 검수기 guard가 요구하는 `evidence/CODE-104/Huntbound` 계층을 **새 final-qa 아래**에 유지했으며 guard/제품을 넓히지 않았다. runtime Assets/meta·Packages·ProjectSettings를 새로 복제하고 MCP 패키지 및 관련 없는 Editor 검수 코드만 사본에서 제외했다. 실제 Hunt 씬·타이틀/출정 UI를 사용했다.

입력은 **CODE-099의 실제 product-final에서 확정된1-2 완료 프로필의 복사본**이다. 회수봉 장착/손+1·기본 피해15 상태를 보존하고1-1/1-2만 완료, B/C 잠김임을 출정 전에 검사했다. 원본 QA 저장3개를 읽기 전용 입력으로 동결해 final-qa의 seed와 play/saves에 복사했다. [seed-proof.json](../../evidence/CODE-104/final-qa/seed-proof.json)에 원본/사본 해시가 있다. 실제 사용자 persistentDataPath 파일은 읽거나 쓰지 않았다.

기존 Editor helper가 만드는 구 창고 격자 해금 기록은 **별도 검수 프로필의 모델 fixture**다. 이것을 실제 구 창고 완주로 주장하지 않으며, 새 B/C 자격은 이 기록으로 열리지 않음을 seed의 B/C 잠김 검사와 실제 메인 완료로 확인했다.

현재 코드의1-3~1-6에서는 실제 UI callback과 session/DeliveryRun을 **제어된 모델 시간**으로 진행한다. 촬영/검수의 `Time.timeScale=0`, `StepChapterStage`와 피격 clock의 명시적 delta를 사용한 기존 하네스를 재사용했다. **적 HP·즉시 승리·방 클리어·완료 영수증을 주입하지 않았다.** 일반 전투는 기본 공격/회피/흡수로 제압하고, 실제 문 위치까지 이동해 방을 바꾸며, 마지막 확인 버튼에서 저장했다. 물리 터치·사람 수동 완주·순수 실시간 난도/ART-071 애니메이션 타이밍 시험과 구분한다.

## 실제 실행 결과·주요 근거

모든 새 출력 루트는 `evidence/CODE-104/final-qa/evidence/CODE-104/`다.

| 실행 | 관찰 결과 | 근거 |
| --- | --- | --- |
| **최신 제품 Play · PID11252** | **234 PASS /32PNG /종료0**.1-3~1-6의12방과 원래 수치/명시 완료·해금 | [결과](../../evidence/CODE-104/final-qa/evidence/CODE-104/play/result.json) · [로그](../../evidence/CODE-104/final-qa/play.log) · [종료](../../evidence/CODE-104/final-qa/evidence/CODE-104/play/exit.json) |
| **1-3 새 프로세스 · PID28196** | **11 PASS /3PNG /종료0**.1-1~1-3만 완료, writer 영수증2개, B만 자격·C 잠김·1-4 접근 | [결과](../../evidence/CODE-104/final-qa/evidence/CODE-104/readback13/result.json) · [실제 access](../../evidence/CODE-104/final-qa/evidence/CODE-104/readback13/access.json) |
| **1-4 새 프로세스 · PID21800** | **11 PASS /3PNG /종료0**.1-1~1-4만 완료, 영수증3개, B/C 자격·1-5 접근 | [결과](../../evidence/CODE-104/final-qa/evidence/CODE-104/readback14/result.json) · [실제 access](../../evidence/CODE-104/final-qa/evidence/CODE-104/readback14/access.json) |
| **1-6 새 프로세스 · PID18980** | **11 PASS /3PNG /종료0**.6단계 완료·영수증5개·1등급 자격3개. 다음 장/상위 등급 목록·실행 경로 생성0 | [결과](../../evidence/CODE-104/final-qa/evidence/CODE-104/readback16/result.json) · [실제 access](../../evidence/CODE-104/final-qa/evidence/CODE-104/readback16/access.json) |

### Play에서 확인한 흐름

1. **1-3:** 첫 방 P2의 한 기만 제압하면 문/완료 잠김. 실제3방 제압/단일 문·동쪽 출구 이동으로 HP·보관 공격의 SourceKind/원 적/인스턴스/실루엣/재발송 ID가 정확히 이월된다. 마지막 막타만으로 B/C는 잠김. 같은 run의 명시 확인 영수증 뒤 B만 열리고1-4는 B 미완주 상태에서 진입된다.
2. **1-4:** 실제 보라/기존 빨강 프로필이 같이 있는 마지막 방까지 완료한다. 전멸만으로 C는 잠김, 명시 확인 뒤 C와1-5 접근 자격을 얻는다. B/C 출정·장비/재료 지급은 요구하거나 실행하지 않는다.
3. **1-5:** 두 번째/세 번째 방의3기 배치를 실제 제압한다. 마지막 방 승리만으로1-6은 잠김, 확인/저장 뒤 열린다.
4. **1-6 안전방:** 검증 전용 `BeforeOnceStore`의 **등록 쓰기 전 IOException 1회**를 계획적으로 주입했다. 등록 미확정이면 문/안전방 증거0, 직접 runner Tick/EnterDoor 시도도 시간·위치 변화 없이 거절된다. 실제 ‘같은 출정의 기록 다시 확인’ 버튼으로 **같은 run** 등록을 재시도한다. 정상 안전방은 적0·실제 Won 결과 없음·전투 증거0/안전 입장 증거1이며5초 모델 대기에도 피해/회복/공격/보관/완료가 없다.
5. **1-6 혼합→감독기:** 실제 원거리 보라 탄을 흡수해 **projectile 한 통**을 보관한 채 기본 공격으로 혼합방을 제압했다. 정확한 HP/원 공격 출처를 다음 문으로 유지했다. 단독 감독기의 **HP120/가드48·원형/돌진** 설정을 확인했고 이월한 원거리 재발송 한 발이 가드24를 정확히1회 깎아 HP120/가드24가 되는 실제 DamageHit를 확인했다.
6. **1장 종료:** 안전1+전투2의 실제 증거3개와 생존 상태에서도 명시 확인 전에는1-6 미완료다. 명시 확인 뒤 같은 run 영수증과 화면의 ‘1장 완료’를 확인했다. 중복 Confirm/Receipt 조회는 chapter 파일을 변경하지 않는다. 새 main 영수증은1-2~1-6의5개이며 B/C/재배달 run 없이 도달했다. 기존 성장/문맥 파일 바이트와 소유/정비·잔액은 유지됐다.

### 별도 프로세스 재조회 방식

Play 중1-3/1-4/1-6의 확정 완료 직후 파일을 그대로 **checkpoint13/14/16**에 복사했다. reader가 같은 실행의 전역 캐시를 보는 것을 피하기 위해 Unity 프로세스를 완전히 종료하고 checkpoint마다 새 Editor/Play를 시작했다. 각 프로세스는 checkpoint의 실제 파일을 읽어 출정 UI·완료/계약/접근 모델을 다시 구성한다.

각 checkpoint의 원 파일/백업·보고서 등 **입력6개가 재조회 전후 전부 동일**하며 새 checkpoint 파일 생성0이다. readback의 helper setup/출력은 별도 readback 폴더에만 둔다. 각 input-files-before.json과 최종 감사의 readInput이 근거다. 자격이 열린 B/C도 `chapterDispatch`는 비활성인 **미연결 콘텐츠**로 유지된다. 이번 결과는 B/C 실제 플레이나 장비 지급이 완료됐다는 뜻이 아니다.

**‘다음 장 잠김’의 구체적 의미:** 현재 실제 메인 목록/접근은6개뿐이고 전부 완료이며, `MAIN_2_1` 등2장 목록과 출정 경로가 없다. 접근 자격도 `_T1` 3개뿐으로 상위 등급을 만들지 않는다. 아직 존재하지 않는2장 버튼을 눌러 잠금 거절을 검사한 것은 아니다. [1장 완료 화면](../../evidence/CODE-104/final-qa/evidence/CODE-104/play/chapter1-completed.png)에도 다음 장·등급 미연결/신규 지급 없음을 표시한다.

## 파일·자산과 증거 보존

[최종 감사](../../evidence/CODE-104/final-qa/final-verification.json) 결과:

- 기록한 제품 runtime Assets/meta·Packages·ProjectSettings **997개 원본 해시 변경0**.
- runtime/설정은 실행 사본과 불일치0. Packages의 MCP 제외/UPM lock 재해석만 명시적 clone 전용 예외다. 제품 패키지 설정은 수정하지 않았다.
- 기존 CODE-104 증거110개 변경0, CODE-099 seed 원본3개/동결 사본 변경0.
- DES-069의4스테이지/12방·적/문·실제 환경 placement 매핑 모두 일치.
- 실제 테스트 코드/시드/실행·저장·모든 캡처는 final-qa 안에만 있다. 현재 공유 View는 CODE-102 훅 포함 SHA256 `983D97F9639C335D437466132F1285C21B1C5DC18D4D5831EB55C540F83C5537`, 환경 renderer는 CODE-103 필터 SHA256 `4B80358BCF47042CF86560547684606D47E82047A9885D78FBC56BE27F9C8B59`로 실행 사본과 같다.

재현/검토 파일: [Prepare.ps1](../../evidence/CODE-104/final-qa/Prepare.ps1), [Code104FinalPlay.cs](../../evidence/CODE-104/final-qa/Code104FinalPlay.cs), [Run.ps1](../../evidence/CODE-104/final-qa/Run.ps1), [Audit.ps1](../../evidence/CODE-104/final-qa/Audit.ps1). 준비는 기존 clone을, 실행은 같은 이름의 result를 발견하면 중단해 기존 증거를 덮어쓰지 않는다. `Run.ps1 -Method ReentryAll -Name <새출력> -Source checkpoint13 -Expected 3`처럼 명시된 완료 checkpoint를 새 프로세스로 읽을 수 있다. 원래 실행/스크립트나 사용자 프로필을 정리하지 않는다.

## 화면 확인·발견 사항·미검증

[1-4 마지막 A/S 방](../../evidence/CODE-104/final-qa/evidence/CODE-104/play/14-room3-purple-red.png), [1-6 등록 차단](../../evidence/CODE-104/final-qa/evidence/CODE-104/play/16-safe-registration-blocked.png), [1장 완료](../../evidence/CODE-104/final-qa/evidence/CODE-104/play/chapter1-completed.png)를 직접 열어 실제 상태 표시를 확인했다. 재조회 화면은 [B 자격](../../evidence/CODE-104/final-qa/evidence/CODE-104/readback13/reentry-B-qualified-unlinked.png), [C 자격](../../evidence/CODE-104/final-qa/evidence/CODE-104/readback14/reentry-C-qualified-unlinked.png), [6단계 완료](../../evidence/CODE-104/final-qa/evidence/CODE-104/readback16/reentry-stage6-16x9.png)에 있다.

- **기능 단언 실패/제품 코드 수정0.**1-6 등록 전 실패는 의도한 저장 장애 fixture이며 실제 사용자 디스크 장애나 새 제품 버그로 기록하지 않는다.
- **시각 간섭 관찰:**1-4 마지막 방 도착 직후1600×720 표본에서 아래쪽 봉인기의 일부가 우하단 특수 버튼/HUD와 겹친다. 같은 위 스크린샷에서 보인다. 재현은1-4 R2 문→R3 서쪽 도착(-5,0), 적 A(2.7,1.3)/S(3,-1.3), 현재 추적 카메라/기본 HUD다. 실제 예고 시점의 가림 범위/터치 사용성은 추가 측정하지 않았으며 정확한 해결 원인은 확정하지 않았다. **UI/카메라 가독성 후속 검토**로 전달하며 제품을 임의 이동/축소하지 않았다.
- 각 프로세스 로그의 기존 Unity SearchDatabase `ArgumentOutOfRangeException`은 남는다. Console 오류0으로 보고하지 않는다. 기본 UI callback 호출과 모델 시간 제어를 실제 물리 멀티터치·순수 실시간 난도/입력 지연·기기 프레임 성능으로 일반화하지 않는다.
- 실제 앱 중단/강제 종료 뒤 Running 세션 복구 UI, 모든 저장 오류/동시 writer·클라우드 충돌, 실제 Android/20:9 safeArea·오디오 청취·메모리/압축·APK는 미검증이다. CODE-099가 기록한 미해결 Running 복구 정책은 별도 후속 범위다.
- B/C/재배달의 실제 런타임·새 장비/재료 지급·상위 장/등급은 이번 제품 연결/검수 범위 밖이다. 새로운 성장/확률 수치를 만들지 않았다.

## 통합 요청·다음 우선순위

통합은 기존 코딩 담당의1-3~1-6 제품 연결과 이번 **최신 결합 Play·완료별 재조회** 근거를 함께 인수하고 카드 상태를 판정하면 된다. 이 QA로 수정할 기능 결함은 발견하지 않았다. 다음 구체적 우선순위는 위1-4 R3 HUD 겹침의 실제 터치/예고 가독성 검토와 Running 복구 정책의 별도 배정이다. 신규 콘텐츠/제품 코드를 이 QA에서 늘리지 않는다.

AI가 현재 파일/초기 증거 대조, 검증 코드의 별도 파생·checkpoint/프로세스 재조회 추가, 격리 실행·이미지 확인·해시 감사와 이 인계를 작성했다. 사용자는 최종 QA 인수·기존 증거 보존·코드/자동화/실사용 저장/APK 미변경을 요청했다. 사용자 선택 이유나 사람 플레이 성공을 추정하지 않았다. 시작과 인계 때 AI_VERIFICATION_GUIDE를 확인했다.
