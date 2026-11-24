# CODE-045 타이틀 출정과 장비 메뉴 회귀 검사 분리

## 결과와 기준

- 작성: 2026-11-19 KST, Huntbound UI/UX Codex. `D:/StealTheMove`, develop `587bd3eccf48a95ee826664cc9880160c06860ba` 위 기존 변경을 유지했다.
- [CODE-045 카드](../tasks/CODE-045.md)에 따라 원본 `DeliveryPlayVerify.cs`만 수정했다. [UX-013](UX-013.md) 인계/작성권 반환을 먼저 완료했다.
- 상태: **통합 대기**, 원본 Editor 검사 작성권을 반환한다. 제품 코드·공유 에디터·씬·사용자 저장은 수정하지 않았다.

## 재현과 수정

수정 전 원본 전체 `DeliveryPlayVerify.Run`을 격리 실행해 `VerifyLemTitle`의 첫 개수 검사에서 실패/exit1을 재현했다. 실제 타이틀의 전체 Button은11개이고, 출정 ID `titleStart`/`warehouseMainStart`/`warehouseStart`는 각1개다. UX-013의 장비 실행/모달 버튼을 출정으로 함께 센 것이 원인이다. 첫 배달 플레이를 수행하기 전에 실패한 것이므로 수정 전 실행이 전체 플레이를 끝낸 것으로 기록하지 않는다.

변경은 출정 컨테이너 `.title-content`의 정확한 개수를 검사하고, 각 출정 ID가 컨테이너 안과 전체 문서에서 각각1개임을 확인하는 것이다. 기존 문구·첫 배달 우선순서·폐기 `deliveryStart` 경로 없음·옛 hunt/media 비활성 검사도 유지했다. 전체 문서에서 추가 허용하는 버튼은 유일한 장비 실행 버튼과 장비 overlay 하위로 제한해 무관한 타이틀 경로가 섞이지 않게 한다.

장비는 별도 `VerifyBadgeEquipmentMenu`에서 표시 JSON의 열기/닫기 문구·유일한 실행 버튼·초기 닫힘 상태를 확인한다. 실제 콜백으로 열 때 배경 출정이 비활성화되고 닫을 때 각각의 기존 enabled 상태로 돌아오는지, 전후 Snapshot이 같은지 검사한다. 장착·소유·정산을 메뉴 열기/닫기만으로 변경하지 않는다는 계약이다. 기존 첫 배달 전투 검사를 삭제/완화하지 않았다.

## 실제 검증

Unity6000.4.7f1 격리 `evidence/CODE-045/Huntbound`에서 전후 동일 원본 진입점을 사용한다. UX-013 최종 검증본의 Assets/Packages/Settings와 PackageCache를 기준으로 구성하고 현재 작성 중인 CODE-044 제품 코드를 섞지 않았다. 신규 전용 파일 프로필을 설치하며 사용자 기본 저장을 사용하지 않는다.

| 같은 원본 전체 진입점 | 결과 | 근거 |
| --- | --- | --- |
| 수정 전 `DeliveryPlayVerify.Run` | 타이틀 개수 조건 실패, exit1 | [before.log](../../evidence/CODE-045/before.log), `before-exit.txt` |
| 수정 후 동일 원본 전체 검사 | **142 PASS, exit0** | [after.log](../../evidence/CODE-045/after.log), `after-exit.txt` |

전후 모두 실제 전체 버튼11개/출정 ID3개이며 제품 버튼을 숨기거나 활동 수를 바꿔 통과시키지 않았다. [전후 실행 요약](../../evidence/CODE-045/results.md), `before/title-buttons.txt`, `after/title-buttons.txt`와 각 타이틀 캡처가 근거다. 기존 첫 배달121검사의 동작을 유지하고 타이틀3회 검수마다 전용 컨테이너1·장비 메뉴6항목을 추가해 최종142가 됐다. 수정 전 실패나 반복 실행을 합산하지 않는다.

첫 배달 전체의 기본2타·흡수/재발송·피격/회피·완료·재시작/타이틀 복귀·다중 공격·두 비율 검사 경로를 그대로 실행했다. 기존 검사의 합성 적/시간/공격 fixture와 실제 콜백을 사용하며 물리 터치 완주로 보고하지 않는다. 설정 단계에서 전후 각각 새 GUID 파일 프로필에 본선 완료/해금 **모델 fixture**를 생성했다. 실제 본선 완주나 사용자 저장 변경이 아니다. 파일은 각각 `before/profiles/`, `after/profiles/` 아래에만 생성됐다.

별도 `Code045Setup.Run`은 격리 경로를 확인하고 명시 전용 프로필/관찰 캡처를 설치한 뒤 원본 `DeliveryPlayVerify.Run`을 호출한다. 관찰 타깃은 원본 검사 시작 전 타이틀에 연결하고 원본 Bind가 자기 전투 타깃으로 교체한다. 원본 제품 씬은 변경하지 않았다.

직접 연 이미지는 수정 전 `before/title-before-full-play-check.png`, 수정 후 `after/lem-title-return.png`와 `after/multi-purple-red-20x9.png`다. 세 출정·별도 배지 버튼과 전투/타이틀 복귀 캡처를 확인했다. 모든 캡처를 육안 승인했다고 주장하지 않는다. Unity Search 시작 인덱서의 기존 `ArgumentOutOfRangeException`은 남아 있으므로 콘솔 무오류를 주장하지 않는다.

[원본 Editor/검증본 해시](../../evidence/CODE-045/editor-files.json)가 일치하고, [UX-013의7파일](../../evidence/CODE-045/ux013-files.json)은 기존 검증본/현재 원본/이번 검증본이 모두 같다. [코어10항목](../../evidence/CODE-045/core-files.json)은 UX-013 기준과 이번 검증본이 같으며, 작성 중인 CODE-044의 현재 원본 차이는 별도 열로 기록했다. 신규 Effects는 기준/검증본 모두 없음을 확인했다. 원본 Editor의 `.meta`는 교체하지 않았다.

실행한 `run_checks.ps1 -Stage before|after`와 `verify_files.py`, 시작 사본/해시, [원본 검사 변경 diff](../../evidence/CODE-045/editor-changes.patch)를 남겼다. before는 예상 재현 실패이므로 실행 도구도 종료1을 반환한다. CODE-044 결합·물리 입력·모든 안전 영역·Android/APK는 미검증이다.

## AI 작업과 통합

기획·통합이 기존 원본 검사 충돌의 재현/수정을 배정했다. AI Codex가 검사 분리 코드를 작성하고 검증 하위 에이전트가 전용 증거 폴더에서 격리 전후 실행을 담당한다. 게임 기능 오류나 실제 손 조작을 재현했다고 확대하지 않는다. GAME/TASKS·다른 작업 카드는 수정하지 않는다.

통합은 배정된 `DeliveryPlayVerify.cs`만 인수하면 된다. 기존 타이틀/전투 제품 파일의 변경은 없다. 원본 검사 개수 충돌 요청은 이 카드에서 해소됐으며 최종 TASKS 완료 판정은 통합이 수행한다. 다음 우선순위는 CODE-044 인수 뒤 같은 원본 전체 검사와 UX-013 출정 진입 결합을 확인하는 것이다.
