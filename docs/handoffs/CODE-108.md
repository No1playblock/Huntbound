# CODE-108 C 봉인 해제전 제품 플레이 준비

2026-11-20 KST, 전투시스템 Codex. [작업 카드](../tasks/CODE-108.md)의 C 전용 제품 정의·진입·두 라운드 검수 범위다. `D:/StealTheMove`, `develop` / `587bd3e` 위 다른 작업의 미커밋 변경을 유지했다. **제품 메뉴·정산 연결 전 통합 대기**이며 실제 지급·저장은 작성하지 않았다. 기존 전투 후속 5분 예약 설정은 이번 배정에서 변경하지 않았다.

## 구현과 작성 범위

- 신규 `Huntbound/Assets/Scripts/Delivery/SealProduct/`의 Definition, Catalog, Session, Entry 및 meta. 신규 `DeliveryViewSealProduct.cs`와 meta, `Resources/Delivery/SealProduct/Catalog.json`, `Presentation.json`과 폴더/meta. 총16개 제품 파일이다. 증거·검수기·사본은 `evidence/CODE-108/`에만 추가했다.
- 제품 ID `REM_SEAL_PRODUCT_T1_V1`, 활동 `C_T1`, 선행 `MAIN_1_4`. 카탈로그 기본값은 정예 HP72·가드24 → 감독기 HP96·가드24, 준비3초, 초기 대기2.5초, 렘(-3,0)/적(.8,0)/우향이다. 현재 FirstRoom과 Supervisor 정의를 읽으며 기존 C 창고 환경7배치를 재사용한다. 수치는 JSON에서 조정한다. 두 라운드의 최대HP·arena 일치를 검증한다.
- 출정·재출정 시 현재 장착의 `CaptureNextLoadout().BasicHpBonus`만 기본 HP 피해에 더한 뒤 스냅샷·해시를 고정한다. 가드/재발송은 유지한다. 검수 프로필의 손+1은 기본 HP15·가드12이며, 카탈로그 원본 기본 HP12는 변하지 않았다.
- `DeliverySealChallenge`의 TEST 전용 Snapshot/완료/진입 제한은 그대로다. 제품 세션은 기존 두 라운드 조정 구조와 `DeliveryRun`, 토큰·상태·보관 복사를 재사용한 별도 타입이다. TEST 완료를 제품 자격으로 변환하지 않는다.

## 제품 경계와 인계 API

`DeliverySealProductEntry.Start()`는 실제 `ChapterStageProduct.Current`의 Ready 접근 보고서와 C_T1 해제뿐 아니라 **현재 제품 도메인의 MAIN_1_4 확정 영수증**을 검증한다. profile/catalog/계약 ID·버전·해시/completion/revision 및 new-main 출처 증명을 대조한다. 진행 중 본선·성장 출정/미처리 승인/저장 작업과 중복 C 출정을 거절한다. 호출자가 잠금 해제 bool이나 TEST 결과를 제공하는 API는 없다.

`Restart(oldSession)`는 현재 출처를 재조회하고 기존 세션·owner·profile·receipt·catalog 일치를 확인한 뒤 새 ID·1라운드·최대HP·빈 보관으로 출정한다. `TryConfirm(session, token, out eligibility)`도 현재 자격을 다시 읽는다. 세션의 직접 확정은 internal이다. 실제 두 번 승리하고 생존한 Eligible 상태에서 명시 확인해야 `DeliverySealProductEligibility`가 생성된다. 여기에는 RunId, ProfileId, SourceCatalogId, DefinitionHash, MAIN_1_4 영수증 ID, 완료 라운드와 HP가 들어간다. **현 메모리의 플레이 완료 자격이며 지급 영수증·정산 등록·재실행 복원이 아니다.** 후속 지급 담당은 별도 실행 등록과 중복 방지 계약에 연결해야 한다.

UI API는 `DeliveryView.OpenSealProduct(owner, closed)`, 상태는 `view.SealProduct`다. 신규 partial은 공용 host가 미통합이면 거절하며 기본 첫 방으로 빠지지 않는다. 공유 파일의 작성권을 피하려고 선택적 partial host 선언만 제품에 두었다. **현재 제품 타이틀에서 C를 열 수 있다고 보고하지 않는다.**

통합용 훅은 [patch-view.py](../../evidence/CODE-108/patch-view.py)와 [차이 파일](../../evidence/CODE-108/view-hook.patch)에 있다. 스크립트는 명시된 CODE-108 하위 Huntbound 검수 사본만 허용하고 모든 anchor가 맞을 때만 쓴다. OpenMode/초기화/Run 선택/입력/시계·Tick/Render/완료/재시작/Dispose의20개 연결 묶음이며 기존 Stage·재배달·TEST 분기를 유지한다. **실제 공용 View를 이 스크립트로 수정하지 않는다.** 통합 담당이 CODE-106/107의 최신 변경과 함께 작성권을 조율해 병합해야 한다.

## 실제 검증

공유 에디터 대신 `evidence/CODE-108/Huntbound`에 runtime Assets·Packages·ProjectSettings 및 패키지 캐시를 복제했다. 관계없는 Editor 검사/시작 콜백과 MCP 연결 패키지는 사본에서 제외했다. Unity6000.4.7f1 Windows 배치로 실행했다. 제품 공용 View를 패치하기 전 새 C 소스 컴파일은 **종료0**, [로그](../../evidence/CODE-108/compile-unpatched.log)에 남겼다. C 훅은 이후 사본에만 적용했다.

자격 입력은 CODE-104 최종 검수의 실제 `checkpoint13`/`checkpoint14` 파일을 `DeliveryProgressStore.Read()`로 읽어 메모리 저장소에 설치했다. source 파일·실제 사용자 저장에 쓰지 않았다. 성장·문맥·legacy·chapter·중앙 저장을 모두 격리했다. 전투 양성 경로는 **적HP/가드/위치/패턴/시계/승리 상태를 주입하지 않았다.** 실제 View Update 진행과 UITK 스틱 PointerDown/Move/Up, 버튼 Submit·특수 Pointer 입력으로 검수했다. 입력은 자동 합성이며 사람/Android 터치 검수는 아니다.

| 항목 | 실제 관찰 |
| --- | --- |
| 진입 | 실제1-3 저장은 C 잠김·진입 거절, 실제1-4 확정 저장은 진입. 세션에 그 영수증과 프로필 고정. |
| 안전 경계 | 확정 전 최종 자격 없음, 중복 C 시작·외부 토큰·NaN delta·외부 battle/빈 결과 거절. 기존 TEST 정의의 제품 ID 거절. |
| 자연 실패·새 출정 | 실제 적 공격으로 HP0 실패, 자격/보관 없음. 실제 재시작 버튼으로 새 ID·R1·HP100·빈 보관, 이전 토큰 거절. |
| 라운드 승계 | 자연 피해 후 보라 돌진 흡수, 기본 공격으로 R1 제압. **HP64와 동일 공격 출처 한 통**이 준비3초를 거쳐 R2에 유지. 준비 중 공격·1회 클리어 확정 거절. |
| 감독기 | HP96/가드24 그대로 시작. 실제 빨간 원형 예고에서 회피·이탈하여 HP감소0, 보라 지정 돌진 예고 표시. 보관 공격 재발송의 실제 HP 피해24. |
| 완료 | 실제 두 번 승리 후에도 명시 확인 전 Completion 없음. 완료 버튼 뒤 영수증·프로필·정의 해시에 묶인 두 라운드 자격1개. 중복 확인 및 출처 변경 뒤 확인/재시작 거절. |
| 환경 | 두 라운드에서 창고 root1·기본 바닥 숨김. 제품 C가 TEST/Bakery/Warehouse 진행 코디네이터를 생성하지 않음. |

최종 v3는 **38개 검사 통과·PNG11장·실제 프로세스 종료0**이다. 개별 판정과 캡처는 [결과](../../evidence/CODE-108/play/result.json), [최종 Play 로그](../../evidence/CODE-108/play-v3.log), [종료 코드](../../evidence/CODE-108/play-v3.exit)를 참조한다. 진입/장비 캡처를 포함한 저장 쓰기0과 원래 CODE-093 전용 TEST View 진입 거절도 통과했다. 과거 CODE-097이나 중간 실행과 합산하지 않는다.

[R2 보관 승계](../../evidence/CODE-108/play/r2-carried.png), [실제 빨간 원형 예고](../../evidence/CODE-108/play/red-pulse-dodge.png), [완료 후 화면](../../evidence/CODE-108/play/completed.png)을 직접 열어 창고·HP64·보관 상태·완료 문구를 대조했다. 완료 화면은 명시 확인 후 실제 후속 프레임을 기다려 캡처했다. 예고와 렘의 일부 전투 중첩은 보이며 모든 위치의 무가림을 증명한 것은 아니다. 로그에는 기존 검수에서도 관찰된 UnityEditor.Search.SearchDatabase의 시작 인덱싱 예외가 있다. 검수는 이후 끝까지 통과했으며 콘솔 오류0으로 보고하지 않는다.

## 검수기 수정과 한계

첫 Play는 자연 실패까지 확인한 뒤 검사기가 숨긴 원래 owner UI에서 재시작 버튼을 찾으며 종료1이었다. 활성 View의 UIDocument를 참조하도록 **검수기만** 수정했다. 수동 Camera.Render로 UI 합성 결과를 덮던 캡처도 마지막 실제 RenderTexture를 읽도록 수정했다. 이전 로그와 `play-v1/` 증거를 보존했다. 두 번째 실행은36개·PNG11장·명시 정상 종료 요청까지 완료했다. 최종 검수는 완료 화면의 후속 렌더를 기다리고, 진입 단계 무저장/기존 TEST 진입 제한을 추가했다. 제품 동작 오류를 발견해 고친 것으로 기록하지 않는다.

AI가 전용 모듈·검수기를 작성하고 실행·기록했다. 모델 세부 식별자는 미확인이다. 사용자의 실제 수동 완주·난도 평가·판단 이유를 추정하지 않았다. C72/96은 원래 CODE-097에서 미검증이던 수치의 검수이며 균형이 좋다는 사용자 평가가 아니다.

미검증: 제품 메뉴·실제 실행 등록/정산 지급/재접속 복원, Android·20:9·사람 수동 입력·오디오 청취, 모든 모서리와 가림, 최신 CODE-106/107 공용 변경 병합 후 회귀. APK는 만들지 않았다. 검수 중 공용 `DeliveryViewChapterStage.cs`에 다른 담당의 동시 변경1개가 있어 그대로 보존했고 사본에 덮어쓰지 않았다. 신규16파일은 사본과 일치하며 나머지 기존941개 기준 파일 중 해당1개를 제외한940개 해시가 유지됐다. [보존 대조](../../evidence/CODE-108/source-integrity.json).

다음 우선순위는 통합 담당의 공용 훅·실제 메뉴·별도 정산 연결 배정과 병합판 회귀다. 이번 준비 모듈을 반복 제작하거나 새 C 기능을 늘리지 않는다. GAME/TASKS 상태 갱신은 통합 담당에게 요청한다.
