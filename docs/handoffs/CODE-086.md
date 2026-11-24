# CODE-086 반송품 회수 B Unity 플레이 검수 진입

## 결과·기준

- 콘텐츠제작 Codex, 2026-11-20 KST. [작업 카드](../tasks/CODE-086.md)에 대한 **통합 대기** 요청. 신규 검수 파일 작성권 반환. 다음 제품 개발은 별도 배정을 기다린다.
- 기준 `D:/StealTheMove`, `develop`, HEAD `587bd3eccf48a95ee826664cc9880160c06860ba` 위 기존 미커밋 작업본. 기존 전투·CODE-082/085·View·타이틀·제품 입력·회수봉 설정·원장·공유 씬을 수정하지 않았다. APK는 실행/추출/배포하지 않았다.
- UI Toolkit의 독립 **EditorWindow**를 실제 Unity Play Mode에서 조작하는 개발 검수 진입이다. Game View/제품 카메라 화면이 아니다. 공유 Editor에서 실행하면 경로 보호 조건으로 거절하고 `evidence/CODE-086/PlayProject`에서만 실행한다.
- 기존 `DeliveryRun`과 CODE-085 어댑터의 실제 피해·전멸·생존을 사용한다. 상태/HP/적 전멸/최종 자격을 주입하지 않고 UI 입력으로 두 경로를 완주했다. 제품 출정 목록·성장 보상·사용자 저장에는 연결하지 않았다.

## 신규 파일

| 위치 | 내용 |
| --- | --- |
| `Huntbound/Assets/Editor/Delivery/RecoveryPreview/RecoveryPreviewWindow.cs` | 독립 창, Play 시계, 키/포인터 조작, 상태별 선택, 기존 스프라이트 표시 |
| 같은 폴더 `RecoveryPreview.uxml`, `RecoveryPreview.uss`, `RecoveryPreviewText.json` | UI 구조·스타일·문구·키 설정·강화 표시 |
| 같은 폴더 `route.json`, `battles.json` | CODE-085 기반 TEST 경로/조우. 기존 원본은 미수정 |
| 같은 폴더 `RecoveryPreviewPlayVerify.cs` | 실제 Play Mode의 합성 UI 입력 검증기. EditorApplication.update와 실제 frameCount 진행 대조 |
| 위 신규 파일·폴더의 `.meta` | 신규 GUID 유지 |
| `evidence/CODE-086/Prepare.ps1`, `Run-Play.ps1`, `Open-Preview.ps1` | 격리 프로젝트 준비·자동 검수·사람이 열 수 있는 전용 진입 |
| `evidence/CODE-086/PlayProject/` | 기존 전투4+B핵심/어댑터5와 신규 검수 파일, 참조한 기존 그래픽51개의 복사본만 둔 검수 프로젝트 |
| `play-final.log`, `play-result.json`, `events.txt`, `exit.json`, `final-verification.json`, `protected-before.json` | 최종 실행·상태 전환·해시 증거 |
| `manual-observation.md`, `manual-preview.log`, `manual-close.txt`, `capture-correction.txt` | 컴퓨터 사용 도구의 실제 창 관찰/입력과 잘못된 화면 캡처 제외 기록 |

## 여는 방법·조작

1. 저장소 루트 PowerShell에서 `./evidence/CODE-086/Prepare.ps1`을 실행한다. 원본 모델/그래픽을 읽고 전용 프로젝트만 준비한다. 공유 Unity 설정이나 제품 Resources 등록을 변경하지 않는다.
2. `./evidence/CODE-086/Open-Preview.ps1`로 **별도 PlayProject**를 연다. 이 스크립트는 검수자가 조작할 전용 창을 보이게 연다. 또는 별도 프로젝트에서 메뉴 `Tools > Delivery > Recovery B isolated preview`를 선택한다.
3. WASD 이동, J 공격, K 회피, L 누름/놓음으로 흡수·재발송한다. 전장 클릭으로 조준하고 하단 포인터 버튼도 사용할 수 있다. 새 판 시작·일시정지/재개·포기는 상단에 있다.
4. 첫 실제 승리 후 임시 강화 선택→안전/위험 경로→다음 방/보급을 명시 클릭한다. 최종 승리에는 ‘검수 종료·지급 없음’을 표시한다. 시드를 바꾸고 새 판을 시작할 수 있다.
5. 자동 회귀는 `./evidence/CODE-086/Run-Play.ps1 -LogName play-review.log`다. 합성 UI 이벤트로 안전/위험을 완주하고 해당 전용 프로세스를 종료한다. `-Interactive`는 GUI 모드에서 같은 합성 검사를 실행하는 옵션이며 사람의 수동 플레이를 뜻하지 않는다.

검수 데이터는 적 HP12·가드0, AI 대기2.5초, 시작 HP100이다. CODE-085의 대기1000초를 검수 데이터에서만 줄여 실제 자연 공격과 흡수를 체험하게 했다. 강화 수치·보급량·전투 난도는 확정 밸런스가 아니다. 회수봉 최신 설정 담당 파일은 변경하지 않았으며, 참조한 그래픽은 준비 시점 기존 소인봉/렘 프레임이다.

## 실제 검증

| 확인 수준 | 실행·결과·증거 |
| --- | --- |
| Unity6000.4.7f1 컴파일·UXML/USS 임포트 | 격리 프로젝트에서 신규 소스 컴파일 후 실제 Play 진입. `play-final.log` |
| 최종 실제 Play + 합성 UI 입력 | **PASS·프로세스18740 종료0**. frame1→14535, 창 업데이트14526, UI행동38. `play-result.json`, `exit.json` |
| 실제 모델 피해 | 기본 HP피해 합계144·재발송 HP피해12. 자연 적 공격으로 HP감소 후 실제 흡수·재발송. 적 HP/피격/승리 API 직접 주입 없음. `events.txt`, `play-result.json` |
| 선택/경로/보급/최종 자격 | 강화 선택2·경로 선택2·보급 사용1. 안전 경로 보급으로 HP64→94, 이후 감독기까지 실제 승리. 위험 경로는 전투3명→만피 보급 건너뛰기→접근 전투→감독기 승리. 두 판 모두 실제 최종 자격, 지급 없음 |
| 이동·회피·시계 | 합성 WASD/K로 실제 위치/회피 상태 확인. UI 일시정지 동안 모델 시계 정지, Unity 프레임은 진행 |
| 독립 창의 시각/네이티브 입력 | Computer Use에서 반환된 **PlayProject** 창만 선택. 한국어 UI·렘/순찰기 그림·선택 버튼을 관찰하고 실제 포인터와 J 입력으로 첫 적 제압→강화→안전→보급 HP64→94 확인. `manual-observation.md`와 CUA 도구 출력 |
| 보존/사본 일치 | 전투4+B핵심/어댑터5의 시작/종료 SHA256 불변. 신규 프리뷰 파일/메타와 최종 검사 사본도 일치. `final-verification.json` |
| 사람 수동 완주·모바일 터치·제품 Game View·정식 난도·저장/지급·APK | **미검증/미연결** |

전체 두 경로 완주는 **UI Toolkit의 KeyDown/KeyUp/ClickEvent 합성**이다. 별도의 Computer Use 단계는 실제 OS 포인터/키로 일부 흐름을 확인했지만, 사람 플레이테스터는 참여하지 않았다. 사람 수동 완주나 모바일 지원 완료로 보고하지 않는다. 초기 batch와 GUI 합성 검사의 별도 결과는 `play-result-batch-v1.json`, `play-result-gui-v2.json`에 보존했다. 최종 상태는 `play-result.json`/프로세스18740을 기준으로 한다.

## 오류·한계와 AI 작업

- Codex가 신규 창·UI·TEST 데이터·자동 입력 검증·격리 스크립트·기록을 작성하고 실행했다. 모델 세부명은 미확인이다. 사용자의 판단/이유는 추정하지 않는다. 적용한 Unity UI/UI Toolkit·Unity CLI 및 Computer Use 지침에 따라 제품 연결 대신 독립 검수 창을 사용했다.
- 초기 화면 증거 생성에서 `ReadScreenPixel`이 숨겨진 검수 창 대신 다른 보이는 창의 데스크톱 영역을 담았다. 해당 PNG들은 검수 증거에서 제외하고 삭제했다. 최종 검증기는 데스크톱 캡처를 호출하지 않는다. **로컬 PNG를 검수 화면 증거로 주장하지 않으며**, 창을 정확히 선택한 Computer Use 도구 출력에서 실제 화면을 확인했다.
- 네이티브 로그에 기존 Unity Search 초기화의 `SearchDatabase.EnumerateAll` `ArgumentOutOfRangeException`과 최소 모듈 프로젝트의 Animation/AudioListener 삭제 경고, 종료 시 JobTempAlloc 경고가 있다. 최종 전투/UI 조건과 종료0은 확인했으나 Editor 전체 무오류라고 주장하지 않는다. 이 엔진 초기화/종료 경고 원인 수정은 범위 밖이다.
- 평면 검수 필드에 기존 캐릭터 프레임·적 프로필·간단 예고/탄 표시만 제공한다. 제품의60도 카메라·바닥/가림·정확한 돌진 사선/원형 판정 연출·최신 회수봉 도달/접촉·음향을 검증한 것이 아니다. 적이 가까우면 이름표가 겹칠 수 있고 기본 TEST 시작점도 겹친다. 다음 제품 표시 작업에서 조정해야 한다.
- 창은 방 경계 전환 때 입력 held를 비우고, 창 포커스 손실/닫기/Play 종료에서 입력과 출정을 정리한다. 실패는 새 판으로, 최종 자격은 검수 종료로 표시한다. 영구 정비/장비/재료·완료 영수증·사용자 저장 API를 호출하지 않는다.
- 실제 키/포인터 일부 확인 후 직접 연 **전용 프로세스23952**만 명령줄의 PlayProject 경로를 확인해 종료했다. 공유 Huntbound Editor는 선택/제어하지 않았다.

## 통합 요청·다음 우선순위

이 카드는 개발 검수 진입으로 인수 요청한다. GAME/TASKS·타 카드/인계의 상태 변경은 통합 담당에게 남긴다. 제품 UI/렌더러 연결, 실제 맵 배치·난도·정식 임시효과, 최신 회수봉 시각 접점, 터치·제품 Game View·CODE-081 원장 연결은 각각 별도 배정이 필요하다. 검수 창을 제품 출정으로 등록하거나 최종 제압 자격을 지급 성공으로 취급하지 않는다.
