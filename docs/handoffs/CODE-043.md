# CODE-043 배지 슬롯 장착 규칙과 저장

## 결과

- 요청 상태: **통합 대기**, 모델 파일 소유권 반환. 코딩 대화, 2026-11-19 KST. 기준 `D:/StealTheMove`, develop / `587bd3eccf48a95ee826664cc9880160c06860ba`의 기존 미커밋 작업본이다.
- 소유하고 데이터에 등록된 배지 하나의 명시 장착/교체/해제를 구현했다. 지급은 자동 장착하지 않으며 장착은 소유 수량을 소비하지 않는다. 미소유·미등록·빈 장착 ID는 거절한다.
- 수정은 `Huntbound/Assets/Scripts/Delivery/DeliveryProgress.cs`, 신규 `DeliveryBadgeEquipment.cs`와 `.meta`, 이 인계 및 `evidence/CODE-043/`뿐이다. UX-012의 표시 소스/아이콘은 수정하지 않았다. 화면·승인 버튼·전투 효과·정비·기존 사용자 저장·공유 에디터/씬은 범위 밖이다.

## 공개 계약과 후속 연결

```csharp
var view = progress.Snapshot; // 승인 직전 최신 상태
var requestId = Guid.NewGuid(); // 한 번의 명시 승인에서 발급하고 응답 확인까지 유지
var receipt = progress.EquipBadge(requestId, itemId, view.revision);
// 해제는 EquipBadge의 빈/null ID가 아니라 별도 명시 API:
var removed = progress.UnequipBadge(otherRequestId, progress.Snapshot.revision);
// 읽기 전용 조회:
string equipped = progress.EquippedBadgeId; // ""이면 미장착
var previous = progress.BadgeEquipmentReceipt(requestId); // 유효한 미등록 요청 GUID면 null
```

- `DeliveryBadgeEquipmentReceipt`: requestId/profileId/beforeItemId/itemId/expectedRevision/committedRevision, `Changed`. 장착품은 기존 DeliveryProgression.rewards의 ID로 확인하며 별도 품목표나 지급 규칙을 만들지 않았다.
- 한 슬롯을 교체하므로 두 배지가 동시에 장착되지 않는다. 동일 배지 재장착/이미 빈 슬롯 해제도 Changed=false의 승인 영수증을 저장한다. 자원 변화는0이며, 요청을 나중에 다시 보내도 다른 후속 선택을 되돌리지 않도록 요청 ID를 남긴다.
- 같은 확정 요청 ID·대상·expectedRevision 재호출은 당시 영수증을 반환하고 쓰기/장착 재적용을 하지 않는다. 이후 다른 장착/해제/정산이 있어도 역사 영수증 조회로 현재 슬롯을 덮지 않는다. 확정 요청 ID를 다른 대상/리비전으로 재사용하면 거절한다.
- 신규 요청의 expectedRevision은 현재 스냅샷 리비전과 같아야 한다. 선택/조회/비교에는 쓰기가 없으며, 승인 뒤 CAS가 경쟁에 지면 예외가 발생한다. 최신 상태를 읽고 사용자가 다시 승인할 때 새 요청 ID와 최신 리비전을 사용한다. 오래된 승인을 자동으로 새 리비전에 적용하지 않는다.
- 저장 전 실패/저장 후 응답 불명에는 성공을 먼저 표시하지 말고 같은 ID·대상·expectedRevision으로 재조회/재시도한다. 실제 반영됐다면 같은 영수증을 읽고, 다른 요청이 먼저 확정되어 해당 요청이 없으면 오래된 리비전으로 거절한다. DTO와 Snapshot은 방어 복사이며 외부 편집은 저장을 변경하지 않는다.
- **후속 화면 어댑터가 승인 시점을 타이틀/거점으로 제한해야 한다.** 이번 모델 API는 화면/출정 상태를 신뢰·조회하지 않으며 전투 스탯을 적용하지 않는다. 장착 영수증을 드롭/지급 영수증으로 표시하거나 Changed=false를 신규 획득으로 처리하지 않는다.

## 기존 저장 호환과 동시 처리

기존 schemaVersion1과 지급 계약/활동/보상 버전·해시는 유지했다. DeliveryProgression 클래스와 JSON, DeliveryProgressStore는 변경하지 않았다. Snapshot에 `equippedBadgeId`와 `badgeEquipmentChanges` 목록만 추가했다. CODE-041 저장에 이 필드가 없으면 읽을 때 메모리에서 빈 슬롯/빈 목록으로 정규화하며 로드만으로 파일을 다시 쓰지 않는다. 과거 출정 영수증·보유량·해금은 그대로 유지한다.

장착 슬롯과 승인 영수증은 기존의 단일 스냅샷 저장에서 함께 확정된다. 승인의 프로필·요청 GUID·등록/소유·리비전 순서·슬롯 전후 연결을 검증한다. 다른 장착이나 정산이 저장 경쟁에서 먼저 확정되면 오래된 스냅샷의 CAS가 실패해 승자의 슬롯/소유/영수증을 덮지 않는다. 이후 정산도 장착 필드를 보존하며 중복 배지 수량만 정상 증가한다.

## 실제 검증

Unity 6000.4.7f1, 격리 `evidence/CODE-043/Huntbound`, batchmode/nographics로 실행했다. 모든 쓰기는 CODE-043/io의 새 전용 경로다. 전투/화면/Android Play는 실행하지 않았다.

| 검사 | 실제 결과 | 근거 |
| --- | --- | --- |
| 장착/교체/해제·동일 선택·무효/미소유 ID·중복 수량 유지·역사 영수증 재요청·DTO 보호·저장 전/후 실패·CAS/정산 경쟁 | **54 PASS, exit0** | `equipment-rules.log`, `Code043EquipmentRules.cs` |
| 기존 지급·해금·실패/포기·저장 규칙 회귀 | **141 PASS, exit0** | `payout-regression.log`, 격리 `Code043PayoutRegression.cs` |
| 별도 새 Unity 프로세스에서 최종 장착/승인 영수증 재로드·동일 요청 재전송·저장 payload 불변 | **4 PASS, exit0** | `equipment-cross-process.log`, `Code043ReloadRules.cs` |

합계 **199 규칙 검사**다. 지급 회귀는 기존 CODE-040 검사의 실행 경로/클래스 이름만 CODE-043 격리본으로 맞춘 사본이며 실제 제품 Editor 테스트를 수정하지 않았다. 저장 오류는 명시적 Before/AfterFailure 주입, 경쟁은 두 서비스 인스턴스의 CAS 시점 교차 실행이며 OS 전원 차단/멀티프로세스 스트레스 시험과 구별한다.

실제 CODE-041 완주 파일 `evidence/CODE-041/progress-play/io/5e8ea4f4c33f443fa6ffa25f765acb03/product.json`을 **읽기 전용 원본**으로 사용하고 `CODE-043/io/c08fe8713e8941868653d72aabbf5905/legacy-copy/product.json`에 복사했다. 원본 SHA256 전후 일치, 누락 필드의 읽기 정규화 중 payload 불변, 기존 모든 영수증/수량/계약 유지, 복사본 장착→두 번째 배지의 정상 정산→교체→해제→최종 장착을 확인했다. 최종 슬롯은 REM_BADGE_FINISH이고 요청 리비전16→17이다. `equipment-reload.json`은 별도 프로세스 검증용 전용 파일 위치/요청 메타데이터이며 사용자 저장 위치 설정이 아니다.

`verified-files.json`에 수정/신규 모델 소스·메타4파일의 원본/격리 실행본 SHA256 일치를, `protected-files.json`에 지급 JSON·기존 저장/연결/진입 소스 보존을 기록했다. UX-012 병렬 소유 파일은 보존 검사와 구분해 `parallel-ux012-state.json`에 관찰 해시만 남겼고 수정하지 않았다. `before/`, `changes.patch`, `verification-exits.txt`가 변경 전 기준·변경·종료 근거다. 이번 실행에서 새 버그 실패/수정 재검증 사례를 만들지는 않았다.

## AI 작업과 통합·남은 한계

기획·통합이 CODE-043에서 순수 모델과 호환 저장을 배정했다. AI Codex(정확한 모델명 미확인)가 구현·검증·인계를 수행하고 하위 코딩 에이전트가 전용 규칙 검사 초안을 작성했다. AI_VERIFICATION_GUIDE·코딩/RPG/강화 지침을 읽었으며 사용자 손 조작 승인이나 말하지 않은 판단 이유를 추정하지 않았다.

통합은 두 모델 소스와 신규 메타를 인수하고 TASKS 완료를 판정한다. UI/효과 연결은 별도 카드로 승인하며 타이틀/거점의 명시 선택만 위 API에 전달한다. 새 프로필이나 추가 지급은 장착 연결의 선행 조건이 아니다.

구형 CODE-041 **읽기 호환**을 검증했으며 신형 장착 데이터를 모르는 과거 바이너리의 재저장은 지원하지 않는다. 새 필드를 버리는 구형 쓰기 프로세스와 혼용하지 않는다. 장착 승인 ledger의 장기 압축/복구, 기존 저장소의 전원 차단/백업 복구 한계도 후속이다. 실제 화면·터치·전투 효과/정비·모든 플랫폼·APK는 미검증이다. 다음 우선순위는 장착 UI의 승인 문맥과 오류/재승인 표시 연결이다.
