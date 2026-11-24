# 무기 6종·방어구 8종 및 +5 강화 backend 인계

2026-11-24 KST, Codex backend 하위 에이전트. 사용자 승인 “이 설계대로 … 실제 게임에 적용 … 기존 장비와 저장 데이터는 유지”와 [수치 설계](mail-followup-upgrade.md)를 구현했다. `D:/StealTheMove`, `develop / 587bd3e`의 공유 변경을 보존했다. 공용 문서/타 카드/씬/프로젝트 설정/사용자 저장/APK는 수정하지 않았다. 최종 통합 판정은 상위 담당에게 요청한다.

## 변경과 연결

- `Assets/Resources/Delivery/Equipment/ProductionEquipmentCatalog.json`: 14종 정식 정의, 1~3등급·희귀도 배율/드롭 가중치, +1~+5 비용과 슬롯별 보너스. 기존 `EquipmentTestCatalog.json` 및 `InitialContract.json`은 변경하지 않았다. 무기/조끼/장갑 아이콘은 기존 종류 아이콘을 재사용하며 신규 원화 제작을 주장하지 않는다.
- `Equipment/DeliveryProductionEquipment.cs`: 별도 production-v1 이벤트 원장. 정식 소유·재료 debit·강화 단계·동일 요청 영수증을 검증한다. 새 강화 한 번은 **동일 CAS에 두 재료 비용+단계+영수증**을 저장한다. 인라인 null DTO는 Unity 정규화 문제를 피하도록 count0/1 리스트로 직렬화한다.
- `Equipment/DeliveryEquipmentMaintenance.cs`: 기존 Context에 정식 품목/등급·희귀도 계산, `MaintenanceLevel/CostFor/MaintenanceBonus/PrepareMaintenance/Maintain/MaintenanceReceipt/GrantProduction`을 연결한다. 기존 공개 장착/비교/Stats 경로를 유지한다. 실제 Product의 Stats에는 전체 슬롯 정비가 포함되며, production 카탈로그를 주입하지 않은 과거 독립 Context는 기존 품목 자체 추가값 계약을 유지한다.
- 기존 `DeliveryEquipmentContext.cs`: 정식 소유와 기존 시험 소유를 합쳐 읽고, 기존 장착 이벤트 writer에서 정식 소유도 검증한다. 최초 무기 및 시험 장비 8종의 정의·기존 catalogHash를 보존한다. 새 품목 획득만으로 기존 장착을 바꾸거나 14종을 자동 지급하지 않는다.
- `DeliveryEquipmentProduct.cs`: 기존 장비 파일 옆 `DeliveryEquipment/production-v1/<profile>.json`을 연결한다. 테스트 override는 별도 생산 원장을 명시 주입하거나 메모리 원장으로 격리한다.
- `Growth/DeliveryMaterialWallet.cs`, `DeliveryMaterialWalletProduct.cs`: 기존 **V1 순잔액/반복 순잔액+Chapter+활동 V2 순잔액**의 계산을 보존한 뒤 새 sidecar debit을 한 번 뺀다. 과거 지급 영수증을 다시 더하거나 기존 활동 잔액을 순차 차감하지 않는다. W0도 pooled 순잔액을 검증한다.
- `DeliveryEquipmentWriteLock.cs`: 같은 프로필의 신규 강화/W0/장착/지급과 읽기 경계를 named Mutex로 직렬화한다. CAS와 source fingerprint/리비전 재검증도 유지한다. 실제 Product는 확정 lock 안에서 wallet을 새로 조회한다. 오래된 별도 실행 파일이 이 잠금을 무시하고 직접 구 writer를 쓰는 동시 쓰기는 지원하지 않는다.
- `DeliveryEquipmentCombatLoadout.cs`: 출정 시작에서 같은 잠금과 장비/생산 리비전 검사로 스탯을 캡처한다. Stats에 포함된 손 정비를 다시 더하지 않고, 이미 기본 loadout에 들어간 legacy 보너스만 차감하여 새 추가값을 한 번 적용한다.

원본 5개 변경 파일 사본은 `evidence/mail-followup-upgrade/before/`의 동일 상대경로, SHA256은 `backend-before-manifest.json`에 저장했다. 새 파일에는 새 `.meta`만 만들었다.

## 보존과 소비 경계

기존 최초 회수봉의 0→1은 기존 W0 recipe/hash/API·부품3·합금0·피해+3이다. 새 레시피로 이를 우회하지 못한다. 기존 단계+1은 새 손 강화의 출발점이며, 상위 단계는 새 sidecar에만 쓴다. 각 부위 단계는 교체 후 유지하고 비어 있으면 효과0이다. 조끼/장갑·정식 및 시험 무기를 모두 같은 슬롯 규칙으로 계산한다. 상위 등급·희귀도 배율은 정비 보너스에 곱하지 않는다.

W0 승인도 wallet의 `PrepareHandMaintenance/MaintainHand`를 사용한다. 과거 durable UI 승인에는 `MaintainHandLegacy`가 원래 request/recipe/revision을 보존하며 현재 net 부품과 활동 상태를 재검증한다. 이미 확정한 요청은 원래 영수증을 반환한다. 부품4를 조끼 강화에3 쓴 뒤 원본 ledger에4가 남아 있어도 공통 잔액1이므로 W0는 거절한다. 새 승인에는 profile/장착 instance/슬롯/예상 단계·장비/생산/legacy 리비전·재료 fingerprint·두 비용·recipe hash가 들어간다.

저장 전 오류는 변경0, 저장 후 응답 유실은 같은 승인으로 조회한다. 결과 재진입은 재소비0이다. 파일 부재만 초기 상태로 읽으며 손상/다른 프로필/미지 버전/현재 카탈로그 계약 불일치는 오류다. 기존 소유를 새 tier/rarity로 자동 채우지 않는다.

## 검증과 남은 통합

검수 코드 `evidence/mail-followup-upgrade/UpgradeBackendChecks.cs`의 `Run`/`Restart`를 상위 담당이 별도 Unity 6000.4.7f1 프로젝트에 복사해 실행한다. 규칙 검수는 실제 fixture의 기존 first ledger를 읽고 합성 검증 재료 provider를 사용한다. 검수 대상은 14개 정의·756 조합, 시험 장비8 유지·자동지급0, 중복/변조 지급, 세 슬롯+5, 부품/전용 한 항목 부족, 저장 전/후 fault, 오래된 예상 단계, 빈손/재장착/시험품 승계, 공통 재료 debit, W0 4−3=1 및 조끼 소비 후 W0 이중 소비 거절, 별도 프로세스 재실행이다.

최종 실행 파일을 직접 읽어 확인했다. `evidence/mail-followup-upgrade/backend-checks.json`은 **992 검사 통과**, `backend-restart.json`은 별도 프로세스 **7 검사 통과**다. 최신 `verification-summary.json`의 통합 집계는 UI/보상/제품/호환을 포함해 1,354 검사 통과, 원본 사용자 JSON8개·기존 meta10개·동결 계약4개 전후 동일, 제품30개 파일의 격리 검수 사본 일치다. backend의 756 조합은 위 992 검사 안에 포함되며 별도 실행 수로 중복 합산하지 않는다. 이 하위 에이전트는 공유 Unity/사용자 저장을 직접 조작하지 않았다. 실행자는 상위 담당이며, UI Play는 합성 포인터와 fixture 재료를 사용한 검수다. 자연 전체 전투 완주·물리 터치·대상 플랫폼 실행·APK는 미실행이다.

AI가 코드·데이터·검수 코드를 작성했다. 사용자는 종류/강화 설계의 게임 적용과 기존 데이터 유지를 요청했다. 실제 게임 밸런스의 재미·완주 시간이나 사용자의 별도 수치 선택 이유는 추정하지 않았다. 인계 시 AI_VERIFICATION_GUIDE를 다시 대조했다.

다음 우선순위는 통합 담당의 최종 수용과 실제 모바일 터치 인수다. 타 카드/GAME/TASKS 갱신은 통합 담당에게 남긴다. 제품/하네스 소스는 최종 검수 시점에 동결했다.
