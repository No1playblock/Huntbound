# CODE-097 C 창고 감독기실 전장 검수

> **최신 결과:** 아래 고정 View 80회 기록을 보존하고, 문서 끝의 **CODE-096 완료 후 최종 결합 검수**에서 현재 공유 View·사거리1.5 조합을 별도 사본으로 검증했다. 최종 결합은121회 단언·PNG29개·종료0이며, 앞 회차의 ‘CODE-096 조합 미검증’은 당시 상태다.

## 결과·범위

- 콘텐츠제작 Codex, 2026-11-20 KST. [작업 카드](../tasks/CODE-097.md)에 대한 **통합 대기** 요청. C 전용 partial/설정·검사 파일 작성권 반환. 결과는 이 인계와 증거 파일을 기준으로 확인한다.
- `D:/StealTheMove`, `develop`, 기준 HEAD `587bd3eccf48a95ee826664cc9880160c06860ba` 위 기존 미커밋 변경을 보존했다. 공유 `DeliveryView.cs`는 CODE-096 소유로 수정하지 않았다. 공용 환경 partial/카탈로그·원본 창고/제빵소·FirstRoom/LemMotion·타이틀·원장은 수정하지 않았다. 공유 Editor/MCP·APK도 사용하지 않았다.
- C의 제빵소 임시 배경을 기존 `Delivery/Environment/WarehouseBoss`의 **바닥·물·앞 단면·수문·난간·계류기둥** 배치로 교체했다. 원본7개 placement의 리소스/좌표/스케일/정렬은 그대로 복제했다. 새 그림 제작이나 기존 창고 변경은 없다.
- DES-065의 **XZ±6/±4 전장, 렘(-3,0), 적(0.8,0), 전방(1,0)**을 C 전용 설정에 반영했다. 최소2라운드와 CODE-093의 TEST 적 수치/보상 없음은 유지한다.

## 변경 파일

| 경로 | 내용 |
| --- | --- |
| `Huntbound/Assets/Scripts/Delivery/DeliveryViewSealChallenge.cs` | C 설정의 환경 리소스 필드·초기화/등록 호출만 추가 |
| 신규 `Huntbound/Assets/Scripts/Delivery/DeliveryViewSealEnvironment.cs` 및 메타 | C 환경 검증·전장 크기 적용·첫 렌더 전 C 전용 배치 등록·검수용 상태 조회 |
| 신규 `Huntbound/Assets/Resources/Delivery/SealChallenge/Environment.json` 및 메타 | 원본 WarehouseBoss placement 복제. C standalone 문맥/고유 root 이름/기본 바닥 비표시만 설정 |
| `Huntbound/Assets/Editor/Delivery/SealGamePreview/Catalog.json` | 기존 TEST-CODE093 카탈로그의 환경 참조·시작점만 갱신. 새 route/mode 생성 없음 |
| 신규 같은 폴더 `DeliverySealWarehouseVerify.cs` 및 메타 | 기존093 검사를 읽기 전용 재사용해 환경·예고/회피·가장자리·원래 배경 검사 추가 |
| `evidence/CODE-097/Prepare.ps1`, `Run-Play.ps1` |093 검증 사본에 C 전용 변경을 덧씌우고 결과는097에 기록 |
| `play-final.log`, `result.json`, `events.txt`, `exit.json`, `final-verification.json`, PNG22개 | 최종 실행·원본 보존·검증 사본·화면 증거 |

공용 호출 지점 변경은 필요하지 않았다. 기존 C의 `InitializeSealChallenge`에서 환경을 읽어 C 정의의 arena를 맞추고, 기존 `BuildSealChallenge`에서 첫 `RenderEnvironment` 전에 해당 View 인스턴스의 배치 목록을 C 정의로 바꾼다. 공용 렌더러/카탈로그는 그대로 사용한다. 아직 환경 root가 만들어지지 않은 시점만 허용하고 C 기본 바닥도 비표시하므로 제빵소/C 배치를 함께 만들지 않는다. 시작점의 단일 원본은 기존 C TEST Catalog이며 환경 JSON에 중복 저장하지 않는다.

`DeliverySealViewSettings.environmentResource`는 새 필수 필드다. 현재 C 진입 호출은 같은 Editor Catalog를 사용한다. 신규 partial·환경 JSON·C Catalog를 함께 반영해야 한다. 누락/잘못된 환경은 조용히 제빵소로 대체하지 않고 거절한다.

## 검증 기준 버전·실행

**공유 View가 CODE-096 작성 중이므로 통과했던 CODE-093 제품 복제의 View를 고정해 검증했다.** 경계는 기존 `evidence/CODE-093/Huntbound`와 기존 TEST-CODE093 진입을 유지한다. 고정 View SHA256은 `B0E5F0CC2C1739704F31F61AB8C919B111AFA5ACA009B55481A73ECE16F9C6E8`이다. CODE-096 최종 도입과 합친 Play 검증은 미실행이다.

작업 중 원본 FirstRoom에서 사거리1.2→1.5의 외부 변경을 발견했다. 원본은 보존하고 읽기 전용 입력으로 clone에만 복사해 **최종 사거리1.5**로 재검증했다. 변경 대조는 `FirstRoom-readonly-input-change.patch`, 입력 해시는 `prepared.json`과 `final-verification.json`에 있다. 다른 읽기 전용 보호 파일7개는 작업 전과 일치한다.

재현: `./evidence/CODE-097/Prepare.ps1` → `./evidence/CODE-097/Run-Play.ps1 -LogName review.log`. 전용 clone의 고정 View가 바뀌면 준비 단계가 중단된다. 별도 프로젝트/새 route를 만들어 guard를 넓히지 않는다. 기존093 수동 열기와 메뉴도 동일 C Catalog/환경을 읽는다. 이번 회차의 OS 수동 완주/메뉴 조작은 미실행이다.

## 실제 검증

Unity6000.4.7f1, 실제 DeliveryView/카메라/기존 피격 HUD의 Play, 합성 UITK 스틱·포인터·버튼 입력이다. HP/적 전멸/종료 상태를 주입하지 않았다. **최종80회 assertion 통과(반복 버튼 검사 포함), 프로세스6176 종료0, frame1→81487**. `play-final.log`, `result.json`, `exit.json`이 최종 기준이다.

| 검증 | 실제 결과·증거 |
| --- | --- |
| C 전장/시작 | arena6×4 반경·지정 시작점, 활성 환경 root1·기본 바닥 숨김·제빵소 root 없음. `c-entry.png`, `restart-warehouse.png` |
| 두 라운드/재시작 | 실제 렌더의 배치 fingerprint가 R1→R2·가장자리 이동·실패 후 재시작에서 동일. 새 환경 중복 생성 없음 |
| 빨강 원형 | 실제 감독기 원형 예고, UI 회피/이동 후 반경 밖 이탈·HP감소 없음. `boss-red-pulse.png`, `boss-pulse-evaded.png` |
| 보라 예고·흡수 | 정예와 감독기의 실제 돌진 예고 표시. R1 자연 공격을 흡수해 source ID3/HP64를 R2로 유지, 실제 재발송 피해24. `r1-purple-warning.png`, `boss-purple-dash.png`, `supervisor-entry-held.png` |
| 전투/HUD/실패 | 기본 피해60, 재발송24, 숫자 최대2·섬광1·HP바1. 자연 사망1·재시작·명시 완료1 확인. C 동안 전용 저장 spy의 추가 쓰기0 |
| 가독성 표본 | 네 모서리(-5.4/5.4, -3.4/3.4)와 후방 난간(2.9,3.6)·수문(-1.6,3.6)까지 실제 스틱 이동 후 촬영. `corner-0.png`~`corner-5.png` |
| 원래 배경 회귀 | 단독 첫 방·실제 제빵소 첫 배달은 제빵소, 창고 입구는 기존 입구 배치를 유지하고 C 소품 root 없음. `regression-first-room.png`, `regression-bakery.png`, `regression-warehouse.png` |
| 보존/검증 사본 | 원본 WarehouseBoss placement7개 내용과 C 복제 placement가 일치. 소유 파일/메타는 최종 검증 사본과 일치. 공용 환경·원본 배경·모델·LemMotion 해시 보존. `final-verification.json` |

카메라+UIDocument의1280×720 RenderTexture PNG를 열어 빨간 원형·보라 돌진, 후방 두 지점, 재시작과 기존 제빵소/창고 화면을 확인했다. 확인한 표본에서 환경 소품이 렘/적을 완전히 덮거나 예고의 주요 윤곽을 가리는 문제는 보이지 않았다. 후방에서는 가까운 적과 렘이 겹치는 일반 전투 중첩은 있으며, 모든 위치/패턴의 픽셀 단위 무가림을 증명한 것은 아니다. 감독기 보라 돌진은 **예고 가독성**을 확인했고 그 돌진의 접촉 회피 성공을 별도로 판정한 것은 아니다.

## 오류 수정·AI 작업

- Codex가 C 전용 설정/partial·검수기·스크립트·인계를 작성하고 실행했다. B/첫 배달/스토리·성장 기능은 추가하지 않았다. 세부 모델 식별자는 미확인이다. 사용자의 판단 이유와 사람 플레이 결과를 추정하지 않는다.
- 첫 실행은 C 두 라운드·모서리·재시작을 통과했으나 마지막 창고 배경 이름 검사에서 종료1이었다. 원본 WarehouseEntry는 `rootName`을 생략하며 공용 렌더러가 `Delivery environment`라는 기본 이름을 쓴다. 검수기가 이 기본값을 반영하지 않은 원인이었다. 원본/공용 코드는 유지하고 **검수기**의 대조를 같은 기본값 처리로 수정했다. `play-v1.log`, `failure-v1.txt`, `v1/`에 보존했다.
- 후방 소품 두 지점과 원래 제빵소 배경 대조를 추가한 v2는83회 assertion/종료0이었다(`play-v2.log`, `v2/`). 이후 읽기 전용 사거리1.5 입력을 반영한 최종80회가 통과했다. 횟수 차이는 반복 버튼 가용성 검사 수가 달라진 것이며 독립 기능83개/80개로 해석하지 않는다.
- 원본7개 placement는 재배치하지 않아도 표본에서 읽을 수 있어 추가 C 소품 이동/새 그림 생성은 하지 않았다. 배경은 시각 배치이며 지형 충돌/장치/문을 새로 만들지 않았다.

## 한계·통합 요청

인수 대상은 C 전용 환경 연결과 TEST 검수다. **CODE-096 최종 공유 View와의 조합, 정식 난도72/96·가드24, 모바일/20:9·실기기·사람 수동 완주·오디오 청취·제품 지급/해금/저장·APK는 미검증**이다. 기존093의 빈 씬 오디오 리스너/Unity Search 초기화 등 경고도 전체 무오류로 주장하지 않는다. 기존 진입 회귀는 입구/배경 수준이며 본선 전체 완주/정산 회귀가 아니다.

통합은 C 전용 파일/필수 환경 참조를 함께 반영하고 CODE-096 작성 종료 후 공통 View 조합을 확인한다. 공용 환경 호출/자산 수정 요청은 없다. GAME/TASKS·타 작업 문서를 변경하지 않았으며 최종 상태 판정은 통합 담당에게 남긴다. 제품 타이틀/출정·보상에는 등록하지 않는다.

## CODE-096 완료 후 최종 결합 검수

2026-11-20 KST. 통합의 추가 배정에 따라 **현재 공유 View와 FirstRoom 사거리1.5를 읽기 전용 입력으로 새 사본에 복제**했다. 이번 추가 회차는 `evidence/CODE-097/combined/`의 검증 코드·실행 증거와 이 인계만 작성했다. 공유 제품 C#/JSON·타이틀·사용자 저장·기존 통과 사본은 수정하지 않았다. CODE-096 제품 코드의 추가 수정 없이 통과했다. 시작·인계 때 AI_VERIFICATION_GUIDE를 확인했다.

### 기준과 검증 방식

- 새 프로젝트: `evidence/CODE-097/combined/evidence/CODE-093/Huntbound`. 현재 제품의 runtime Assets/meta와 ProjectSettings를 복제했다. 기존 C의 격리 경로 guard가 검사하는 `/evidence/CODE-093/Huntbound/Assets` 접미사를 유지한 별도 경로이며, **guard·route·런타임을 넓히지 않았다**. 기존 `evidence/CODE-093/Huntbound`와097의80회 통과 파일은 유지한다.
- 현재 공유 View SHA256: `DB0FCFD3A9C74B9EC4AE69EA81411302B4F7AB53B09B2EE73D76C28BF7429C67`. FirstRoom SHA256: `C2396D3FC9621A9D48920E039ED5CEA162DBD5E2D08D5A0535F9BDEBAF478713`. [입력 기록](../../evidence/CODE-097/combined/prepared.json)과 [보존 대조](../../evidence/CODE-097/combined/final-verification.json)를 참조한다.
- 기존097 검수기를 파생한 `combined/DeliverySealCombinedVerify.cs`만 새 사본 Editor 폴더에 추가했다. 제빵소 정상 도입은 **실제 Update/unscaled 시간**으로 기다리고, 새 View의 스킵은 **실제 Skip Button hit test와 합성 PointerDown/Up**으로 수행한다. 도입 완료 함수를 직접 호출하거나 모델 시간·HP·승리 상태를 주입하지 않았다. private 도입 상태는 검증 코드의 reflection으로 읽기만 했다.
- 첫 전투 입력은 정상 종료/스킵 해제 뒤 보낸다. 기존 UITK 이동 스틱·공격 버튼으로 실제 적 HP 감소까지 확인한다. 성장·문맥·legacy 저장은 메모리 SpyStore로 주입하며 사용자 파일을 사용하지 않는다. 새 사본에서도 MCP 패키지와 관계없는 Editor 검수 코드는 제외했고 빈 씬에서 검수한다.

### 실제 실행 결과

Unity6000.4.7f1 / Windows / 숨김 batch D3D11 / worker2 /1280×720. **121회 단언 통과(반복 버튼 가용성 검사 포함), frame1→90814, 프로세스18720 종료0, PNG29개**. 기존80회와 합산해 독립 기능201개로 표시하지 않는다. 최종 실행은 [play-v3.log](../../evidence/CODE-097/combined/play-v3.log), [result.json](../../evidence/CODE-097/combined/result.json), [events.txt](../../evidence/CODE-097/combined/events.txt), [exit.json](../../evidence/CODE-097/combined/exit.json)이다.

| 검증 경로 | 관찰 결과 |
| --- | --- |
| C 진입·두 라운드 | 도입 UI/입력 잠금 없음. 사거리1.5, 창고 root1·기본 바닥 숨김. R1→R2 HP64·보관 공격 source3 유지. 빨강 원형 회피 HP감소0·보라 지정 예고 표시·보관 공격 재발송24·실제 승리/명시 TEST완료 확인 |
| C 실패·재시작·가장자리 | 자연 공격으로 HP0 실패1회, 재시작 R1/HP100/보관 없음/새 ID. 모서리4곳과 후방2곳 이동, 두 라운드/재시작 fingerprint 동일. C 동안 전용 저장 Spy 쓰기0 |
| C 종료→단독 첫 방 | 기존 제빵소 배경/HUD·전투 진입. Bakery 도입은 없음 |
| 첫 배달 정상 도입→전투 | 도입 중 전투 시간0·HP100·공격 없음. 실제 시간 **6.518초** 뒤1회 정상 종료·렘/조작 복귀. 새 스틱/공격 입력으로 순찰기 가드 소진 후 HP48→36, 피해12·명중 숫자/점멸 확인 |
| 같은 첫 배달 View 재시작 | 도입 재생 없음·HP100 초기화. 재시작 뒤 새 View를 열면 도입은 다시 시작 |
| 새 첫 배달 스킵→전투 | 실제 표시된 Skip Button의 hit test/Down/Up으로6.5초 전 종료1회. 해제 뒤 새 입력만으로 같은 순찰기 HP48→36·피해12 확인. 도입 중의 공격 예약은 없음 |
| 첫 배달 종료→창고 입구 | 기존 창고 입구/카메라/미니맵·원래 환경 유지. C 소품과 Bakery 도입 없음 |
| 창고 종료→C 재진입 | 도입 없이 전투 시간이 즉시 진행. 원래 C 환경 fingerprint/root1/기본 바닥 숨김 유지, 새 C 진입의 전용 저장 쓰기0 |

실제 PNG 중 빨강 예고/R2 보관 진입, 제빵소 정상 도입/종점, 스킵 뒤 실제 피해, 창고 입구, C 왕복 재진입을 열어 확인했다. 예: [정상 도입](../../evidence/CODE-097/combined/bakery-normal-intro.png), [정상 종점](../../evidence/CODE-097/combined/bakery-normal-endpoint.png), [스킵 뒤 피해12](../../evidence/CODE-097/combined/bakery-skip-combat-hit.png), [기존 창고 입구](../../evidence/CODE-097/combined/regression-warehouse.png), [C 재진입](../../evidence/CODE-097/combined/c-return-after-bakery-warehouse.png). 현재 표본에서 C에 제빵소 배경/도입이 섞이는 문제는 관찰하지 않았다.

### 보존·실행 환경 문제와 한계

`Validate.ps1`로 대조한 원본 runtime C#/JSON·ProjectSettings **132개 모두 작업 전 해시 유지**, 사본도 입력과132개 일치, 기록한 기존097 루트 증거와093 고정 View의 변경0이다. C Editor Entry/Catalog도 공유 입력과 사본이 같다. 상세 대조는 `combined/final-verification.json`에 있다. 기존80회 결과는 그대로 남으며, 새 결과 덮어쓰기를 막기 위해 준비 스크립트는 기존 사본을, 실행 스크립트는 이미 성공한 result를 발견하면 중단한다.

초기 `play-v1.log`는 제한 실행의 라이선스 IPC/WMI 접근에서 멈췄다. `play-v2.log`는 같은 사본 프로세스가 남은 상태여서 종료1이었다. 해당 프로젝트 경로·PID26072를 확인해 **그 검수 프로세스만** 종료하고 권한 있는 동일 검수를 실행한 `play-v3.log`가 종료0이다. 두 초기 시도를 제품 결함/검사 통과로 집계하지 않는다. CLI 업데이트 조회는 DNS 오류로 실패했고, 프로젝트 지정 설치 Editor6000.4.7f1을 사용했다.

Unity Search.SearchDatabase 초기 ArgumentOutOfRangeException과 빈 씬 AudioListener 부재 경고가 남아 **Console 오류0/오디오 정상으로 보고하지 않는다**. 이번 결합 경로에서 새 제품 버그는 발견하지 않았다. 회귀 범위는 C 두 라운드 전체와 첫 배달 도입/첫방 실제 피해·재시작·창고 **입구 진입**이다. 제빵소3방 전체 정산/강화·창고 본선 전체 완주를 이번121회 검수로 대신하지 않는다. 그 기존 검증은 CODE-096/078을 참조한다. 모바일 실기기·20:9·물리 멀티터치/OS중단·사람 수동 완주·정식 난도/보상·오디오·APK는 미실행이다.

Codex가 검증 코드·복제/실행·해시 대조·이미지 확인·인계를 수행했다. 사용자/통합의 판단은 현재 공유 View 조합 검수와 기존 증거 보존 배정이며 채택 이유를 추정하지 않는다. **통합 대기 요청**: 현재 CODE-096 View와 C 전용 환경을 함께 인수할 결합 근거가 준비됐다. 공용 파일 추가 수정 요청은 없다. 다음 우선순위는 통합 담당의 모바일 실제 입력/가독성 확인이며 이 회차에서 제품 쓰기 범위·콘텐츠·APK를 확대하지 않는다.
