# CODE-075 네이티브 JsonUtility 손상 원장 검사 판정

## 결과

- 강화시스템 Codex, 2026-11-20 KST. [CODE-075 카드](../tasks/CODE-075.md)에 따른 **통합 대기 · 조사/격리 검증 완료**다. 기준은 `D:/StealTheMove`, develop / HEAD `587bd3e` 위 현재 작업본이다.
- **CODE-073의 실패는 검증 fixture 문제다. 이번 재현 범위에서 원장이 실제 거래/잔액 손상을 허용하는 제품 결함은 확인되지 않았다.** 기존 15번째 손상 fixture인 `equipmentChanges = null`이 Unity6000.4.7f1의 ToJson에서 `"equipmentChanges":[]`로 바뀐다. 이때 장착 이력은 원래 비어 있으므로 원장에 유효한 상태가 전달된다.
- 같은 네이티브 JsonUtility로 원본 실패를 재현한 뒤 **25개 입력을 메모리와 실제 파일 저장에서 각각 조사**했다. 의미 있는 손상21개는 양쪽 모두 거절했고, 빈 선택 이력의 null/누락 정규화4개는 양쪽 모두 허용했다. 조회는 모든 사례에서 원본 payload를 변경하지 않았다.
- 제품 validator는 그대로 두고 격리본의 fixture 한 줄만 바꾼 회귀에서 **원장111 PASS + 정비84 PASS**, 별도 null→빈목록 확인1 PASS를 얻었다. 제품 원본 검증기의 수정/최종 인수는 통합 담당에게 제안한다.
- 소유 범위인 `evidence/CODE-075/`와 이 문서만 작성했다. 원장·기존 검사·CODE-073의 소스/리소스·공유 에디터·APK는 변경/조작하지 않았다. [검사 전 해시](../../evidence/CODE-075/protected-before.json)와 [검사 후 해시](../../evidence/CODE-075/protected-after.json)의 보호 대상8개 모두 일치한다.

## 최소 재현과 확정 원인

원래 [CODE-073 실패 로그](../../evidence/CODE-073/compile-v1.log)는 `DeliveryGrowthLedgerVerify.VerifyValidation()`의 공통 문구 `corrupt ledger rejected`에서 종료된다. 공통 문구만으로 어느 손상인지 알 수 없으므로 각 lambda를 동일 순서로 나눴다.

```csharp
// first grant만 완료: materialBalance4, 손단계0, 미장착, 장착이력0개
var copy = JsonUtility.FromJson<DeliveryGrowthSnapshot>(validPayload);
copy.equipmentChanges = null;              // 객체 단계에서는 실제 null
var raw = JsonUtility.ToJson(copy);         // 네이티브 결과: equipmentChanges:[]
var decoded = JsonUtility.FromJson<DeliveryGrowthSnapshot>(raw);
// decoded.equipmentChanges != null && Count == 0
// 유효한 빈 장착 이력이므로 새 DeliveryGrowthLedger는 정상 생성된다.
```

실제 [15번째 fixture JSON](../../evidence/CODE-075/baseline-results/fixture-14-null-equipment-changes.json)의 끝은 `"equipmentChanges":[],"maintenanceTransactions":[]`다. [상세 보고서](../../evidence/CODE-075/baseline-results/report.json)는 objectListNull=true, decodedListNull=false, inputInformationLost=true와 메모리/파일 모두 rejected=false를 기록한다. null을 직접 product validator에 전달해 수락한 검사가 아니다.

별도로 **직접 raw JSON을 수정**해 파일 저장소에 넣었다. `"equipmentChanges":null` 또는 해당 빈 필드 누락도 이력0·손 미장착일 때 네이티브 읽기에서 빈 목록으로 정규화돼 수락된다. 이 표현 수락 자체는 거래 손실이 아니다. 반면 장착/해제/정비가 실제 발생한 원장에서 해당 목록을 null로 지우면 손 슬롯·단계·잔액·revision 이력 검증이 거절한다.

따라서 정규화 허용과 데이터 손실을 구분해야 한다. 지금 규격은 null 문자열 자체를 금지하는 별도 raw-JSON 스키마가 아니라 역직렬화한 원장의 거래 불변 조건을 검증한다. 빈 선택 목록의 null/누락도 반드시 어휘적으로 거절해야 한다는 요구가 생긴다면 별도 저장 형식 정책이며, 이번 실패를 고치기 위해 제품 검증을 느슨하게 할 이유는 없다.

## 사례별 결과

번호는 원래 배열 순서의0-based 번호다. 아래 ‘거절’은 **메모리 payload와 실제 DeliveryProgressStore 파일 양쪽** 결과다. 파일은 주입 payload를 새 checksum 봉투로 감싸므로 단순 checksum 오류만 검사한 것이 아니다.

| 사례 | 직렬화/읽기와 결과 |
| --- | --- |
| fixture00 schemaVersion99 | 손상 유지, 거절 |
| fixture01 잔액+1 | 손상 유지, 거절 |
| fixture02 최초지급runId 제거 | 손상 유지, 거절 |
| fixture03 장비 목록 비움 | 손상 유지, 거절 |
| fixture04 장비 중복 | 손상 유지, 거절 |
| fixture05 장비recipeVersion 변경 | 손상 유지, 거절 |
| fixture06 승인 없이 장착ID만 설정 | 손상 유지, 거절 |
| fixture07 거래 없이 손단계1 | 손상 유지, 거절 |
| fixture08 빈 정비영수증 추가 | 불완전 거래 유지, 거절 |
| fixture09 첫 재료delta 변경 | 손상 유지, 거절 |
| fixture10 최초지급flag 제거 | 손상 유지, 거절 |
| fixture11 종결영수증 중복 | 손상 유지, 거절 |
| fixture12 자격revision 순서 변경 | 손상 유지, 거절 |
| fixture13 설명되지 않은revision 추가 | 손상 유지, 거절 |
| fixture14 빈 equipmentChanges를null로 설정 | ToJson에서[]가 돼 원래 유효 상태, 수락. 원본 실패 지점 |
| raw-null-empty-equip-history | 직접null 입력도 빈 이력으로 정규화, 수락 |
| raw-omitted-empty-equip-history | 빈 이력 필드 누락을 기본 빈 목록으로 복원, 수락 |
| raw-null-unspent-maintenance | 정비 전 빈 거래목록null을 빈 목록으로 복원, 수락 |
| raw-null-nonempty-runs | 실제 출정 이력 삭제, 거절 |
| raw-null-nonempty-equipment | 실제 지급 장비 삭제, 거절 |
| raw-null-equipped-history | 실제 장착 승인 삭제, 슬롯/revision 불일치로 거절 |
| raw-null-equip-unequip-history | 현재 빈 슬롯이어도 과거 두 승인 삭제를revision 이력에서 거절 |
| raw-null-spent-maintenance | 정비 후 거래 삭제, 단계/이력 불일치로 거절 |
| raw-null-maintenance-element | 정비 거래를[null]로 대체, 거절 |
| raw-null-root | 원장 루트null, 거절 |

25개 원시 JSON, 실제 파일 payload/envelope와 각 exception은 [baseline-results](../../evidence/CODE-075/baseline-results/report.json)에 보존했다. 조사 프로그램의 `decodedListNull`은 fixture00~14에만 채운 값이며 raw 추가 사례의 기본false를 별도 객체 관찰값으로 해석하지 않는다.

## 좁은 수정 제안과 재검증

**제품 원장 수정 제안 없음.** 통합이 기존 검증기 소유권을 배정하면 아래 마지막 fixture만 교체하고, null 정규화 자체는 별도 확인으로 남기는 것을 추천한다.

```diff
- s => s.equipmentChanges = null
+ s => s.equipmentChanges.Add(new DeliveryGrowthEquipmentReceipt())
```

잘못된 승인 레코드의 비어 있는 requestId/revision/소유 문맥은 ToJson/FromJson 뒤에도 유효해지지 않는다. 이는 실제 원장 손상 거절 검사이며 null 정규화에 의존하지 않는다. [격리 수정 전 사본](../../evidence/CODE-075/DeliveryGrowthLedgerVerify.before.cs.txt)과 [수정 후 사본](../../evidence/CODE-075/DeliveryGrowthLedgerVerify.after.cs.txt)은 이 한 줄 차이다. 원래 제품 검사 파일에는 적용하지 않았다.

| 실행 | 실제 결과/증거 |
| --- | --- |
| NativeProbe · 원본 검사+개별probe | Unity6000.4.7f1, batchmode/nographics. 원본 corrupt ledger rejected 재현, 정비84 PASS,25개 probe 종료0. [로그](../../evidence/CODE-075/native-v2.log) · [보고서](../../evidence/CODE-075/baseline-results/report.json) |
| NativeProbe · fixture 한 줄 교체 | 같은 제품 원장·설정에서 원장111 PASS·정비84 PASS·null 정규화1 PASS. [로그](../../evidence/CODE-075/native-patched.log) · [결과](../../evidence/CODE-075/patched-result.json) |
| 원본/CODE-073 보존 | settings/ledger/store/기존검증2개/실제리소스/CODE-073로그·검증사본 총8개 해시 동일. protected-after의Unchanged 모두true |

실행 진입점은 격리 프로젝트 `evidence/CODE-075/NativeProbe`의 `Code075JsonProbe.Run`(수정 전 보고서), `Code075FixturePatch.Run`(좁은 fixture 수정 뒤 회귀)다. 조사 소스도 격리 Assets/Editor 안에만 있다. 결과는 Play/빌드/실기기 성공이 아니라 **네이티브 직렬화 및 원장 규칙/파일 I/O 검사**다.

재실행 예:

```powershell
unity run D:/StealTheMove/evidence/CODE-075/NativeProbe --editor-path D:/UnityHub/6000.4.7f1/Editor/Unity.exe --timeout 240 --format json -- -nographics -logFile D:/StealTheMove/evidence/CODE-075/native-patched-repeat.log -executeMethod Code075FixturePatch.Run
```

현재 NativeProbe의 원장 검증기 사본에는 위 fixture 패치가 적용돼 있다. 원본 실패를 다시 재현하려면 **이 격리 사본만** before 사본으로 교체한 뒤 Code075JsonProbe를 실행한다. 제품 원본이나 CODE-073 사본은 바꾸지 않는다.

## 도구/환경 한계와 인계

`unity:unity-cli` 스킬을 읽고 로컬CLI의 self-update 확인을 시도했으나 CDN DNS 조회 실패로 업데이트 확인이 불가했다. 설치된CLI는 새 `--log-file` 옵션을 지원하지 않아 실제 help에 있는 `-- -logFile` 전달을 사용했다. 첫 sandbox JsonProbe는 하드웨어 조회 권한 때문에 라이선스 초기화가 멈췄다([native-v1.log](../../evidence/CODE-075/native-v1.log)). 승인된 별도 NativeProbe batch 실행으로 네이티브 검사를 완료했다. 멈춘 CODE-075/JsonProbe 경로를 명령줄에서 확인해 그 경로에 해당하는 두 프로세스만 종료했으며 공유/다른 작업 Unity에는 명령을 보내지 않았다.

AI가 읽기 조사·격리프로젝트/진단기·fixture 수정 사본·실행·인계를 수행했다. 프로젝트 코딩/RPG 검수와 AI_VERIFICATION_GUIDE를 시작/인계 시 읽었다. 사용자의 판단 이유나 실플레이 승인을 추정하지 않았다.

다음 우선순위는 통합이 **기존 검증기의 마지막 fixture 한 줄과 별도 정규화 검사**를 인수한 뒤 CODE-073의 원래 격리 Unity 회귀를 재실행하는 것이다. 본 결과를 근거로 제품 validator를 완화하거나 CODE-073 완료를 대신 판정하지 않는다. GAME/TASKS·제품 소스는 변경하지 않았고 공유 에디터·APK·실사용자 저장·OS 전원 차단은 미검증이다.
