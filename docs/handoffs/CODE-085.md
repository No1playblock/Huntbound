# CODE-085 B 경로와 실제 방 전투 연결 시제품

## 결과

- 콘텐츠제작 Codex, 2026-11-20 KST. [작업 카드](../tasks/CODE-085.md)에 대한 **통합 대기** 요청. 신규 파일 작성권을 반환하며 다음 제품 연결은 별도 배정을 기다린다.
- 기준 `D:/StealTheMove`, `develop` / `587bd3eccf48a95ee826664cc9880160c06860ba` 위 기존 미커밋 변경. CODE-082 핵심·기존 전투·제품 UI/원장·공유 씬·설정은 수정하지 않았다. 공유 에디터/MCP와 APK는 사용하지 않았다.
- CODE-082 경로를 소유하는 TEST 전용 어댑터를 작성했다. 기존 `DeliveryRun`의 실제 공격 피해·흡수·전멸·생존 결과를 방 토큰에 연결하며, 외부 승리 bool/HP를 받는 어댑터 완료 API는 없다. 제품 출정·지급·영구 저장은 미연결이다.

## 신규 산출물

| 경로 | 용도 |
| --- | --- |
| `Huntbound/Assets/Scripts/Delivery/RecoveryExpedition/RecoveryBattleDefinition.cs` 및 `.meta` | TEST 조우별 전투 설정·적 프로필/시작점, 원본 방어 복사와 경로 매핑 검증 |
| 같은 폴더 `RecoveryBattleAdapter.cs` 및 `.meta` | 실제 방 전투 진입·입력·종료 결과 검증, HP/보관/임시 효과 경계 |
| `Huntbound/Assets/Editor/Delivery/DeliveryRecoveryBattleVerify.cs` 및 `.meta` | 전용 격리 batch 규칙 검사 |
| `evidence/CODE-085/Prepare.ps1`, `Run-Native.ps1` | 검수 데이터 및 최소 프로젝트 준비·실행·종료 코드 기록 |
| `evidence/CODE-085/test-route.json`, `test-battles.json` | 검수 전용 경로/조우 데이터. Resources 미등록 |
| `evidence/CODE-085/RulesProject/` | 기존 모델 4개·B 핵심 3개와 신규 어댑터/검증기만 복사한 Unity 프로젝트 |
| `evidence/CODE-085/native-v1.log`, `native-final.log`, `result.txt`, `exit.json`, `final-verification.json`, `protected-before.json` | 실제 실행과 원본 보존/검증 사본 해시 |

## 연결 계약

생성: `new RecoveryBattleAdapter(routeDefinition, identity, battleDefinition)`. 내부에서 `RecoveryRun`을 생성해 소유한다. `TryStart(Token)`으로 현재 전투방만 열고, 입력은 `TryCommand`, `TryTick`, `ReleaseSpecial`로 전달한다. 방 사이에는 `ChooseBuff`, `ChooseBranch`, `Advance`, `ResolveSupply`를 사용한다. 이 API는 TEST 전용이고 제품 메뉴/자동 시작에 등록하지 않았다.

- 조우 ID는 경로 노드의 encounter와 정확히 매핑한다. 공급방은 전투 매핑이 없으며, 누락·중복·사용하지 않는 매핑·비유한 시작점을 거절한다. 적 수/프로필/좌표는 외부 TEST 데이터에서 받는다.
- 매 방 새 `DeliveryRun`에 해당 판의 최대 HP·기본 HP피해·기본 가드피해를 적용하고 `TryRestoreEntry`로 마지막 확정 HP와 미사용 보관 공격을 복원한다. 위치·행동·입력 held·탄·피격 사건은 이전 Run에서 가져오지 않는다.
- 보관 공격은 원래 재발송 정의와 source ID를 복사한다. 임시 재발송 피해는 기본값과의 차이를 `resendHpBonus`에 넣어 **실제 재발송 실행 때 한 번** 더한다. 봉투 자체 피해를 증폭해 다음 방에 저장하지 않는다. 실행해 소모한 봉투는 결과와 다음 방에서도 비어 있다.
- 검수 시제품은 모든 재발송 정의가 같은 기본 HP/가드 피해를 가지며 route loadout과 일치할 때만 허용한다. 서로 다른 피해를 가진 재발송 카탈로그는 임의 환산하지 않고 거절한다. 이번 TEST는 24/24를 외부 데이터에 둔다.
- `TryResolve(token, source, result)`는 현재 토큰·Run 참조·Run의 Result 참조·세대·종결 상태·HP와 등록된 적 객체 목록을 대조한다. 승리는 적 전멸·생존뿐 아니라 등록 적 각각의 **실제 모델 피해 사건에서 HP가 0이 된 기록**을 요구한다. 다른 Run·과거 결과·직접 적 HP만 0으로 만든 결과·중복 결과는 진행에 쓰지 않는다.
- 실제 실패는 HP0/Failed 결과만 경로에 전달한다. 실패·포기에서 보관 공격과 임시 강화를 비운다. 보스 방 도착은 자격이 아니며 마지막 실제 승리에서만 `CompletionEligible`이 된다. **지급/정산 확정 API는 없다.**
- `Battle`은 기존 공개 모델의 신뢰된 관찰/렌더링 연결용이다. 기존 모델에는 공개 가변 Config/적/전투 API가 있으므로 이 검증을 악의적 호출자에 대한 보안 인증으로 주장하지 않는다. 제품 입력이 직접 모델을 수정하도록 연결하면 안 된다.

## 실제 검증

| 검증 | 결과·근거 |
| --- | --- |
| 첫 격리 Unity 실행 | **161조건 PASS**, `native-v1.log`. 이후 검사 추가 전 결과 |
| 최종 Unity 6000.4.7f1 독립 batch 규칙 실행 | **196조건 PASS·종료 코드 0**, `native-final.log`, `result.txt`, `exit.json` |
| CODE-082 순수 .NET 회귀 | `evidence/CODE-082/Run-Headless.ps1` 실행 **170조건 PASS·명령 종료0**, 기존 `net-v1/verification.log`와 `result.json`. Unity 의존 신규 두 파일은 `UNITY_5_3_OR_NEWER` 조건으로 분리해 기존 엔진 독립 검사 유지 |
| 보존·검증 대상 대조 | 전투 모델 4개와 B 핵심 3개가 작업 전 SHA256과 일치. 원본과 격리 사본의 해시 일치. 신규 소스 3개도 실제 검사 사본과 일치. `protected-before.json`, `final-verification.json` |
| Play Mode·제품 UI·실제 지급·사용자 저장·Android·APK | **미실행/미연결**. 이번 결과는 모델 규칙 실행 수준 |

최종 196조건은 안전/위험 경로에서 각각 실제 전투 4회+보급1회, 정확한 적 수/프로필, 중간 HP와 봉투 source ID 유지, 보급 회복, 옛 토큰/옛 Run/옛 Result/중복 거절, 실제 기본 피해/가드·재발송/최대 HP 효과, 봉투 소비 후 다음 방 비움, 실패/포기/새 판 초기화, 최종 보스 자격을 포함한다. 32개 시드는 runId가 달라도 같은 접근 조우/선택 후보를 내며 세 접근 조우가 모두 나오는지 검사했다. 신규 어댑터를 .NET에서 실행한 것으로 보고하지 않는다.

### 시험 조건과 한계

- TEST 데이터는 기존 FirstRoom·WarehouseSealer·WarehouseSupervisor의 공격/프로필을 읽어 작성하되, 적 HP12·가드0·AI 대기1000초·근접 시작·플레이어 HP100으로 경계를 빠르게 검사한다. 순찰/봉인/감독 프로필과 해당 공격 정의를 재사용했다. **자연 AI 난도/정식 적 수치 완주 검증이 아니다.**
- 승리는 적 HP를 강제로 0으로 만들지 않고 기존 Attack/Tick 또는 흡수 후 Special/Tick의 피해로 발생시켰다. HP83 확인은 기존 모델의 `Hurt(17)`, 실패 확인은 `Hurt(현재HP)`를 명시 주입했다. 적의 자연 명중으로 피해/실패를 재현한 것으로 주장하지 않는다.
- 기본 피해/가드 효과 측정에서는 비종결 적 fixture의 HP/가드를100으로 조정해 실제 한 타의14/15 피해를 확인했다. 직접 HP0 조작은 거절 검사에만 사용했다.
- `Health`와 `Capture()`의 HP는 **마지막 확정 방 경계**다. 실시간 HP는 `Battle.Health`를 읽는다. Capture에는 전투 중 적·타이머·봉투 상세가 없으며 어댑터의 실행 중 저장/재시작 복구 API도 없다. CODE-082/DES-063의 중단 포기 정책과 후속 저장 소유자의 연결이 필요하다.
- 방마다 새 전투 모델을 만들기 때문에 진행 중 콤보/회피/흡수·재발송 동작과 모델 재사용 대기는 재개하지 않는다. 방 사이 회피 쿨다운의 별도 연속 시계 정책은 이번 카드에서 구현/검증하지 않았다.

## 오류·AI 수행 기록

- Codex가 신규 어댑터·외부 TEST 데이터·검증기·스크립트·인계를 작성하고 실행했다. 세부 모델 식별자는 미확인이다. 통합 지시는 기존 모델 재사용·실제 결과·토큰·HP/보관/임시 효과·제품 미연결이고, 등록 적의 피해 사건 대조와 공통 재발송 기본값 검증은 AI 구현 선택이다. 사용자 플레이/채택 이유는 추정하지 않는다.
- 최초 `Prepare.ps1`에서 원본 JSON에 없는 projectile 필드를 PowerShell 속성 대입으로 추가하려 해 준비가 중단됐다. 신규 스크립트의 해당 필드 추가를 `Add-Member -Force`로 바꾸고 준비를 재실행했다. 제품 JSON을 수정하지 않았다. 이후 네이티브161조건과 최종196조건이 통과했다.
- Unity CLI 스킬을 적용했다. CLI 업데이트 조회는 `public-cdn.cloud.unity3d.com` DNS 실패였으며 성공으로 기록하지 않는다. 설치된 프로젝트 지정 Editor 6000.4.7f1로 전용 RulesProject만 실행했다.

## 통합 및 다음 우선순위

1. 신규 파일/검증/한계를 검토하고 통합 담당이 카드 상태를 판정한다. GAME/TASKS/타 카드·기존 인계는 변경하지 않았다.
2. 다음 제품 연결 전에 실제 조우별 능력치·적 수/좌표·회복/임시 효과 수치와 기본 재발송 값이 정식 카탈로그에 맞는지 결정해야 한다. 재발송별 서로 다른 기본 피해가 필요하면 CODE-082의 단일 resend stat과 적용 정책을 별도 카드에서 조정해야 한다.
3. 제품 렌더링/입력·동작 정리·전투 종료 연출·중단 처리와 CODE-081의 자격/지급 원장은 별도 배정한다. Eligible을 실제 지급으로 간주하거나 TEST 정의를 제품 출정에 등록하지 않는다.
4. 현재 공개 API로 이 카드의 독립 연결 범위는 수행했다. 원본 모델/핵심 API 변경은 요청하지 않았으며 추가 제품 개발은 착수하지 않았다.
