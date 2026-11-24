# CODE-073 첫 배달 보상·장착·정비 제품 연결

## 현재 결과

2026-11-20 KST, 콘텐츠제작 Codex. 기준 `D:/StealTheMove`, develop `587bd3eccf48a95ee826664cc9880160c06860ba` 위 기존 작업본이다. **통합 대기 요청 · 격리 제품 Play 완료**. [작업 카드](../tasks/CODE-073.md)의 배정 범위에서 구현하고 아래 실행으로 검증했다. GAME/TASKS 상태는 직접 수정하지 않았다.

CODE-067 세 방을 CODE-071 브리지·CODE-068 화면에 연결했다. 출정 등록→보스 생존 제압 자격 저장→명시 배달 확인의 원자 지급→메모리 완료→정산 순서다. 중간 방은 지급하지 않는다. 화면의 직접 완료 지급 API는 호출하지 않고 확정 영수증을 화면에 전달한다.

## 변경 파일

| 파일 | 변경과 목적 |
| --- | --- |
| `Assets/Scripts/HuntView.cs` | 타이틀 성장 인벤토리/정비·이전 완료 확인 진입, 저장 미확인 출정 차단 |
| `Assets/Scripts/Delivery/DeliveryView.cs`, `DeliveryViewBakeryTutorial.cs` | 제품 팩토리 생성, 브리지 관찰/완료/재시도, 정산 모달·종료/재출정 연결 |
| `Assets/Scripts/Delivery/DeliveryBakeryTutorialSession.cs` | 출정 손 보너스 고정, 각 방의 기본 설정 복제에 한 번 적용. 승리 Run을 표시용으로 보존하면서 실제 완료 자격은 즉시 채택 |
| `Assets/Scripts/Delivery/DeliveryBakeryGrowthProduct.cs` + meta | 기존 DeliveryEntry profileId 기반 성장 원장·브리지 소유. 격리 프로젝트는 독립 저장 주입 필수 |
| `Assets/Scripts/Delivery/DeliveryBakeryGrowthOverlay.cs` + meta | 기존 CODE-068 화면 호스트, 정확한 승인 문맥 저장 후 거래 제출. 문맥 저장 실패 시 잠금과 같은 요청 재시도 |
| `Assets/Resources/Delivery/Growth/InitialContract.json` + meta | 기존 Scripts/Delivery/Growth 원본을 메타와 함께 이동. GUID `1f2ea363d8c3483da7ff79b17026dd25` 유지 |
| `Assets/Editor/Delivery/DeliveryBakeryGrowthProductVerify.cs` + meta | 네이티브 제품 연결 규칙·저장 실패/중복/스냅샷 검증 |

위 Assets는 모두 `Huntbound/Assets` 기준이다. 원장/정비/브리지/UI 검증기와 기존 headless/CODE-071/CODE-068 실행 스크립트는 단일 JSON의 변경 경로 참조만 동기화했다. 추가 예외는 통합이 명시 승인한 CODE-075 손상 fixture 한 줄이며 아래 설명한다. Resources/Growth 폴더 메타를 추가했다. 기존 UI 화면·USS·모션·HitFeedback·씬·설정은 소유권 밖이므로 수정하지 않았다. 다른 작업자의 변경은 유지했다.

## 저장·복구·전투 적용

- 첫 입력 전 등록 실패는 같은 Session/RunId를 고정하고 조작을 차단한다. 저장 응답 불명은 브리지의 같은 pending 작업으로 재시도한다.
- 최종 승리 채택과 자격 저장을 피격 숫자 만료까지 미루지 않는다. 마지막 실제 승리 Run을 별도 보존해 기존 숫자/점멸 수명은 유지하고, 표시 종료 후 이동 Run으로 화면을 바꾼다.
- 지급 저장 성공 뒤만 완료 이벤트·정산을 연다. 같은 run의 재확인은 기존 영수증, 새 run 반복은 장비0·부품0이다. Eligible 재실행은 타이틀의 명시 이전 배달 확인을 사용한다.
- 성장 원장은 기존 `DeliveryGrowth/v1/<profile>.json`, 승인 문맥은 별도 `DeliveryGrowthUI/v1/<profile>.json`이다. 문맥에 잔액/단계를 복제하지 않는다. 프로필·계약·저장 승인을 검증하고 손상은 새 저장으로 초기화하지 않는다.
- 원장에 장착된 손 보너스를 새 첫 배달 시작에 고정한다. 같은 출정의 방 이동마다 +3을 누적하지 않으며 정비 전 시작한 출정에는 소급 적용하지 않는다. 첫 계약은 장비1·부품4, 손 정비비3·최대+1·기본HP피해+3이다. 가드/재발송 피해는 그대로다.
- 실패·포기/재시작은 브리지의 종결을 저장한 후 새 출정을 만든다. 미확인 저장을 종료나 새 ID로 우회하지 않는다. 보스 완료 자격 뒤에는 먼저 완료 확인하도록 안내한다.

## 실제 검증

검증은 전용 `evidence/CODE-073/Huntbound` 복제에서만 수행한다. 공유 Editor/MCP·실사용자 프로필·APK에는 접근하지 않았다. Unity6000.4.7f1, 네이티브 JsonUtility/Resources를 사용했다.

| 실행 | 실제 결과와 근거 |
| --- | --- |
| 최초 .NET headless | 원장111·정비84·브리지80 통과. [실행 로그](../../evidence/CODE-073/run-ba799b28bf23427fa0748acddd20b62c/verification.log). Unity 직렬화/Play 결과와 구별 |
| 최초 네이티브 원장 | `corrupt ledger rejected` 실패 재현. [원본 로그](../../evidence/CODE-073/compile-v1.log), [개별 진단](../../evidence/CODE-073/native-diagnostic.log) |
| 제품 규칙 초기 | 21 PASS, 실제 기본설정과 메모리 저장 실패 fixture. [로그](../../evidence/CODE-073/product-rules-v1.log). 적HP를 낮춘 규칙 fixture이며 원래 적 완주가 아님 |
| CODE-075 반영 후 네이티브 | **원장111 + 정비84 + 브리지80 + 제품22 PASS**, 정상 batch 종료. [로그](../../evidence/CODE-073/native-regression-v2.log), [진입 소스](../../evidence/CODE-073/Code073NativeRegression.cs) |
| 원래 적 수치 제품 Play | **158 PASS**. 타이틀→3방 완주→실제 지급→장착/정비 버튼→새3방 완주→반복0. [로그](../../evidence/CODE-073/play-v1.log), [결과](../../evidence/CODE-073/play-v1/result.json), [검증기](../../evidence/CODE-073/Code073ProductPlay.cs) |
| 별도 프로세스 파일 재조회 | 새 Unity 프로세스에서 장비1·부품1·손+1·완료2·정비거래1, 원장파일 변경0 확인. [로그](../../evidence/CODE-073/readback-v1.log), [복원 스냅샷](../../evidence/CODE-073/play-v1/readback.json) |

Play는 첫 완주·두 번째 완주의 순찰기48/12·보스96/24를 그대로 사용했다. 적HP/위치/행동시각을 검수용으로 낮추지 않았으며 평타·회피로 두 번 완료했다. 첫방에서 기본 실제 HP12 표기4건, 정비 뒤 같은 첫방에서 HP15 표기3건을 `DeliveryDamageHit.ActualHpDamage`와 실제 Label.text로 대조했다. 마지막 HP 잔량보다 큰 피해 표기는 실제 감소량을 따른다. 새 출정의 가드12/재발송HP24·가드24 설정 유지, 방2·보스에도 기본15 유지와 기존 완료 출정12 비소급을 확인했다. **actualGuard12=4492는 같은 이력을 반복 조회한 수치라 고유 타격 수로 보고하지 않는다. actualResend=0이며 실제 재발송 피해 사건 비교는 이 Play 범위 밖**이다.

UI Toolkit의 실제 버튼 콜백·정상 Update와 명시 모델시간 Step을 합성 입력으로 실행했고 Time.timeScale=0에서 피격 시계를 명시 진행했다. 사람의 반응속도·실시간 난도 검증으로 해석하지 않는다. 카메라 RenderTexture를 재연결해16:9/20:9 캡처16장을 저장했다. [타이틀](../../evidence/CODE-073/play-v1/title-16x9.png)·[최초 정산](../../evidence/CODE-073/play-v1/first-settlement-16x9.png)·[정비 성공](../../evidence/CODE-073/play-v1/maintenance-success-20x9.png)·[새 첫방](../../evidence/CODE-073/play-v1/upgraded-room1-16x9.png)을 직접 열어 실제 화면을 확인했다. 타이틀 시작/성장 버튼은 패널 내부 bounds 검사를 통과했다. 정비 화면 본문은 스크롤이며 하단 영수증·닫기 동작을 확인했다.

Play 부팅 중 `UnityEditor.Search.SearchDatabase.EnumerateAll`에서 IndexOutOfRange가 한 번 기록됐다. 스택은 에디터 시작 인덱싱이며 제품 호출 스택이 아니다. 이후158건과 프로세스 종료0·별도 재조회가 완료됐다. 이를 제품 오류0 로그로 보고하지 않으며 공유 인덱스/에디터 설정을 수정하지 않았다.

창고/배지 진행 스냅샷은 전체 흐름 전후 동일했다. 기존 창고/중앙의 새 완주를 이번 검사에서 수행한 것은 아니다. 테스트한 복제와 현재 원본의 핵심 코드/설정17파일은 [해시 대조](../../evidence/CODE-073/tested-source-comparison.json)에서 모두 일치했다. 이는 수정 전후 보호 대상 불변 증거가 아니라 실행본과 인계본 일치 확인이다.

제품22건은 등록 전 실패/같은 ID 재시도, 중간 방 무지급, 자격/지급 후 응답 오류·메모리 완료 지연, 최초/중복/반복0, 정비4→1·기존12/새15·방 이동 비누적, 실패·재시작·포기, 승인 문맥 프로필 격리 등을 검사한다. 숫자는 서로 다른 검사 수준을 합쳐 Play 건수로 표현하지 않는다.

### 네이티브 fixture 실패 원인과 수정

[CODE-075](CODE-075.md)가 확인한 대로 기존 `equipmentChanges=null` fixture는 ToJson에서 유효한 빈 목록으로 바뀐다. 통합의 명시 요청에 따라 기존 검증기 마지막 fixture만 `equipmentChanges.Add(new DeliveryGrowthEquipmentReceipt())`로 교체했다. 제품 validator는 완화하지 않았다. 제품 규칙 검증기에 null→빈 목록 정규화를 별도1건 추가했다. 같은 네이티브 원장111·정비84를 재실행해 통과했다. 처음 실패 로그와 수정 전 경로 사본은 보존한다.

## AI 작업과 판단·남은 검증

사용자가 첫 보상→인벤토리→정비→실제 피해 차이를 요청했고 통합이 소유 범위·단일 설정·브리지 완료 순서를 배정했다. Codex가 코드·격리 검증과 이 인계 초안을 작성했다. 프로젝트 기획/코딩/RPG 검수 지침과 AI_VERIFICATION_GUIDE를 읽었다. Unity CLI 스킬을 적용했으며 초기 self-update 확인은 DNS 실패로 완료하지 못했다. sandbox의 라이선스 하드웨어 조회 제한 때문에 승인된 별도 batch 프로세스로 전용 복제만 실행했다. 사용자의 실플레이 판단·동기를 추측해 기록하지 않는다.

실제 원래 수치 적의 세 방 완주·화면 버튼·장착/정비·새 출정 피해, 별도 프로세스 재조회와 위 캡처 검토를 완료했다. Android 실기기·손 터치·OS 전원 차단·실제 재발송 피해 전후 비교는 미검증이다. GAME/TASKS 상태 갱신과 최종 인수는 통합 담당에게 요청한다. 다음 우선순위는 기존 창고/중앙/배지 결합 회귀와 실제 터치에서 저장 오류 복구·모달 입력 차단 확인이며 새 지역이나 추가 정비 단계는 늘리지 않는다.

## 실행 재현

전용 복제의 Editor 폴더에 위 두 evidence 검증기 사본이 있다. 실행 소스는 원본에서 복제했고 독립 프로필은 BeforeSceneLoad에서 주입했다. 예시의 새 출력 디렉터리는 CODE-073 내부·Huntbound 외부에 둔다.

```powershell
$env:DELIVERY_PLAY_EVIDENCE='D:/StealTheMove/evidence/CODE-073/play-new'
# 새 디렉터리를 만든 뒤 hidden 별도 프로세스 실행. 비동기 Play이므로 -quit를 붙이지 않음.
& D:/UnityHub/6000.4.7f1/Editor/Unity.exe -batchmode -projectPath D:/StealTheMove/evidence/CODE-073/Huntbound -executeMethod Code073ProductPlay.Run -logFile D:/StealTheMove/evidence/CODE-073/play-new.log
# 종료 후 같은 출력 경로를 유지하고 별도 프로세스로 조회
& D:/UnityHub/6000.4.7f1/Editor/Unity.exe -batchmode -nographics -quit -projectPath D:/StealTheMove/evidence/CODE-073/Huntbound -executeMethod Code073ProductPlay.ReadBack -logFile D:/StealTheMove/evidence/CODE-073/readback-new.log
```
