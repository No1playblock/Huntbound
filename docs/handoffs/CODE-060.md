# CODE-060 배지 비교 위 중앙 상세 버튼 가림 수정

## 결과

- 코딩대화 Codex, 2026-11-19 KST. 요청 상태 **통합 대기**.
- 기준 `D:/StealTheMove`, `develop`, `587bd3eccf48a95ee826664cc9880160c06860ba` 위 INT-050 인수 제품. 카드·GAME/TASKS·INT-050·코딩/RPG UI 지침·AI_VERIFICATION_GUIDE를 확인했다.
- 일반/받은 배지 비교가 열리면 중앙 상세 버튼을 **숨김·비활성·포커스 제외**하고 닫을 때 기존 중앙 화면/처리 조건에 맞춰 복원한다. 기존 배지 호출 버튼으로의 포커스 복귀는 유지했다.
- 제품 수정은 지정 partial2개뿐이다. 격리 Unity 최종 검사 **411 PASS/종료0**, 기존/중앙 원장 쓰기0회. 다른 기존 Assets666개 및 기존 메타·저장/장착·중앙 전투·설정·아트·씬은 그대로다. GAME/TASKS/타 인계는 수정하지 않았다. 자동화 일시중지 유지, 공유 에디터/APK 작업 없음.

## 변경 파일

| 파일 | 변경 |
|---|---|
| `Huntbound/Assets/Scripts/HuntViewCentral.cs` | `SyncCentralBadgeModal()` 한 곳에서 배지 모달에 따른 중앙 버튼의 display/focusable/enabled를 관리한다. 기존 중앙 gate 갱신에서도 같은 함수를 호출하며 중앙 시트/처리 중 비활성 조건을 유지한다. |
| 같은 폴더 `HuntViewDeliveryEquipment.cs` | 공통 `ShowDeliveryEquipment()`와 닫기에서 위 함수를 호출한다. 일반/받은 배지 경로가 같은 연결을 사용하며 저장·선택/장착 승인 코드는 바꾸지 않는다. |
| `evidence/CODE-060/` | 시작 사본/해시, 수정 전 격리본·재현, 최종 검증본·UI 검사·로그·PNG·실제 완료 파일·diff·재현 스크립트 |

기존 meta 변경/신규 제품 파일은 없다. 시작 Assets668개 중2개만 바뀌었다. `verified-product-hashes.txt`에서 두 제품 파일과 최종 검증본의 SHA256 일치를 확인했다. 이 작업의 diff는 `HuntViewCentral.cs.diff`, `HuntViewDeliveryEquipment.cs.diff`이며 기존 미커밋 전체 diff와 구분한다.

## 재현과 최소 수정 판단

INT-050과 같은 완료 프로필을 `evidence/CODE-060/fixture/`에 복제했다. 프로필 `0da64ddb-df0d-4b18-85fd-f409209bdaf9`, 기존 revision7·중앙 revision3, 중앙 첫 완료 run `e994e7f1-0c33-4433-b433-030542f154fb`. 창고/중앙 완료는 CODE-059 실제 전투의 산출물이고 봉인 배지 지급/장착만 그때의 명시적 모델 fixture다. 이번 작업에서 새 출정/완료/지급을 생성하지 않았다.

수정 전 새 Unity 프로세스에서 같은 파일로 부팅→받은 배지 비교 또는 일반 배지 장착→닫기/중앙 상세/재열기를16:9와20:9에서 실행했다. 중앙 버튼이 배지 모달 위에 보이고 enabled/focusable로 남는 것을8개 표시 구간(4조건×재열기)에서 재현했다. `before-repro.log`는 재현 조건251개를 확인해 종료0이며 **수정 성공 검사와 합산하지 않는다**. 수정 전 PNG12장과 `before/`의 두 제품 소스를 보존했다.

원인은 중앙 진입이 배지 overlay보다 나중 `safe` 형제로 추가되지만 배지 열기/닫기에서 중앙 진입을 제어하지 않기 때문이다. 표시 순서만 바꾸면 숨은 버튼의 포커스/입력 상태가 남을 수 있어, 공통 배지 열기/닫기 훅에서 중앙 진입 자체를 숨기고 enabled/focusable도 함께 바꿨다. 화면·저장 구조를 재편하지 않았다. 선택/장착 상태나 기존 복귀 포커스를 덮어쓰지 않았다.

## 실제 검증

- Unity6000.4.7f1, `evidence/CODE-060/Huntbound`, 별도 숨김 `-batchmode -force-d3d11` 프로세스. 완료 파일을 HuntView.Start 전에 테스트 경로로 주입하고 정상 타이틀 부팅을 실행한다. 사용자 실제 저장은 사용하지 않는다.
- `Code060ModalPlay.cs`는 INT-050의 정상 부팅/원장 감시를 재사용한 검사, `Code060ModalChecks.cs`는 이번 모달 검증이다. 저장 프록시는 호출 계수만 세고 실제 파일 저장소로 위임하므로 쓰기를 차단해 보존 성공처럼 보이게 하지 않는다.
- 두 진입 경로×1280×720/1600×720, 각각 최초 열기와 재열기를 실행했다. 화면/리사이즈/닫기 뒤10 Editor frame을 기다린다. 중앙 출정/장착/해제/전투는 실행하지 않았다.

| 확인 항목 | 실제 결과/근거 |
|---|---|
| 배지 모달 표시 | 중앙 버튼 display=None, enabledInHierarchy=false, focusable=false. 설명 위 중앙 버튼 가림 제거 |
| 모달 밖 포인터 | 열기 전 중앙 버튼의 실제 좌표에서 panel.Pick 결과가 배지 모달 내부. 숨은 버튼의 직접 Focus 요청도 중앙으로 이동하지 않음 |
| Tab에 해당하는 이동 | Unity `NavigationMoveEvent.Next/Previous`를8회씩 보내고 다음 frame의 실제 focusController를 검사. 총128회 이동이 모두 배지 모달 안에 머물고 최소2개 컨트롤 사이 이동도 확인 |
| 오래된 중앙 콜백 | 배지 모달 중 캐시한 중앙 버튼 콜백을 호출해도 중앙 상세가 열리지 않음. 기존 가드 유지 |
| 닫기·복원·재열기 | 일반은 `badgeEquipmentOpen`, 받은 배지는 `deliveryReceivedBadgeCompare`에 포커스 복귀. 중앙 버튼 표시/활성/포커스 대상 복원 후 중앙 상세의 완료/출정 가능 표시 및 다시 닫기/배지 재열기 정상 |
| 기존 상태/저장 | 기존/중앙 쓰기 각각0회. primary/backup/lock6파일 집합·바이트/SHA256 동일, 전체 snapshot·revision7/3·봉인 배지 소유/장착·중앙 최초 완료 동일 |

최종 `after-settled.log`의 **`CODE060 MODAL FIXED 411 PASS legacyWrites=0 centralWrites=0`**, 프로세스51824/종료0. `after-settled/boot-report.json`, snapshot2개, `modal-observations.txt`, PNG12장에 결과를 남겼다. 수정 전후 같은 프로필/두 화면비/두 모달 경로를 사용했다. `run-verification.ps1`로 최종 검증을 재실행할 수 있다.

직접 본 수정 전 이미지는 `before-repro/received-20x9.png`, `general-16x9.png`이며 중앙 버튼이 설명을 가렸다. 수정 후 같은 `after-settled/received-20x9.png`, `general-16x9.png`에서 설명 전체가 드러났고 `general-20x9-central-restored.png`에서 완료 이력/출정 가능한 중앙 상세가 다시 열렸다. 나머지 PNG는 실제 캡처와 자동 상태 검사이며 모두 육안 확인했다고 주장하지 않는다.

## 검사 코드에서 바로잡은 점과 한계

- 초기 `after-verify.log`/`after-v2.log`는 합성 KeyDown Tab을 보냈으나 배치 패널에서 실제 포커스 이동이 관찰되지 않아33/34검사 뒤 중단됐다. 이를 Tab 검증 성공으로 보고하지 않았다. Unity 로컬 API 문서의 Next/Previous 내비게이션 이벤트로 바꾸고, 다음 frame의 포커스 이동을 확인했다. **실제 OS 키보드 Tab/Shift+Tab 또는 물리 터치가 검증됐다는 뜻은 아니다.**
- `after-final.log`는 배지 닫기와 같은 frame에 이전 computed style/worldBound를 읽어37검사 뒤 복원 검사에서 중단됐다. 제품은 바꾸지 않고 닫기 후10frame을 기다리도록 검사 시점을 보완했다. 최종411검사는 실제 갱신 후 표시/입력/포커스 복원을 판정했다. 실패 로그/중간 검사 소스는 같은 evidence 아래에 보존했다.
- 첫 제품 수정 이후 위 반복은 검사 이벤트/관찰 시점만 보완했다. 새 저장·게임 기능·기기 범위로 확장하지 않았다. 최종 메타·기존666개 에셋·원장6파일은 그대로다.
- Unity SearchDatabase 시작 예외/라이선스 진단이 로그에 있으나 최종 C# 오류 없이 검사 완료/종료0으로 판정했다. 콘솔 오류0으로 표현하지 않는다. Android/실기기 컷아웃·물리 입력·Player/APK·중앙 전투 전체 회귀는 이번 범위에서 미실행이다.

## 통합 요청

AI가 원인 분석·두 partial 최소 수정·검사/캡처 판독·기록을 수행했다. 표시 모델명은 미확인이다. 사용자가 정한 판단은 모달 표시/입력/포커스 최소 수정과 저장/중앙 전투 보존이며 별도 미적 승인 이유는 추정하지 않는다.

통합 담당에게 두 파일 인수와 **통합 대기** 전환을 요청한다. 다음 우선순위는 소유 에디터 또는 실기기에서 일반/받은 배지 비교를 각각 열고 닫아 중앙 진입 복원과 물리 Tab/터치를 확인하는 일이다. GAME/TASKS 및 최종 완료 판정은 통합 담당이 갱신한다.
