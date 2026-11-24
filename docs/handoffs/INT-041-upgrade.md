# INT-041 이전 장비 정비 노출과 렘 대체 인계

## 결과·소유권

2026-11-18 KST, 강화시스템 대화 Codex 작성. [INT-041 카드](../tasks/INT-041.md)의 정비 조사 산출물로 **통합 대기**를 요청한다. 단독 변경은 이 문서다. 기준은 `develop`의 현재 작업 트리이며 코딩 담당이 `HuntView.cs`를 수정 중인 상태를 읽었다. 게임 코드·데이터·씬·에셋·기존 저장은 변경하지 않았다. 자동화는 재개하지 않았다.

사용자 확정은 렘 첫 배달과 세계관만 보이도록 이전 콘텐츠를 정리하는 것이다. 아래 대체 수치와 저장 분리는 [기존 정비안](mail-followup-upgrade.md)과 [흡수·재발송 정비안](DES-050-upgrade.md)을 적용할 때의 제안이다. 이번 카드에서 성장 화면을 새로 구현하거나 첫 배달 보상을 지급한 것으로 취급하지 않는다.

## 정적으로 확인한 노출 경로

| 화면·데이터 | 확인한 연결 | 담당 조치 제안 |
| --- | --- | --- |
| 시작 씬 설정 | `Assets/Scenes/Hunt.unity`의 configuration GUID `9c0ad989653ef104ea391c28b38bfd51`은 `Assets/Data/Hunt.json.meta`와 일치 | 현재 첫 배달 진입에서 이전 설정을 어디까지 읽는지 코딩 담당이 확인한다. 설정 파일의 일괄 삭제는 이 조사로 승인하지 않는다. |
| 이전 거점 정비 | 조사 시점 `HuntView.cs` 661~678행은 hubInfo와 weaponName/companionName으로 잔액·단계·미리보기·확정 버튼을 만든다 | 이전 거점 진입을 제거하고 완료·귀환에서 재호출되지 않게 확인한다. |
| 혼재한 상위 명칭 | `Hunt.json`의 weaponName=`렘의 절단기`, companionName=`모아의 펄스`, hubInfo=`봉랍 조각 {0} / 절단기 +{1} / 모아 +{2}` | 렘·모아 표기도 현재 소인봉과 무동료 첫 배달에 맞지 않는다. 윤·리아 검색만으로 정리 완료라 판정하지 않는다. |
| 장비 탭·상세 | `HuntViewInventory.cs`의 장비 슬롯 라벨은 Circuit.swordName/sealName과 InventoryLabels.probeSlot을 읽는다. `Hunt.json`에는 `윤의 타격봉`, `리아의 회선 점검기`, `리아의 점검기`가 남아 있다 | 손 슬롯은 우편 소인봉으로 대체한다. 동료 점검기 슬롯을 재발송 슬롯으로 이름만 바꿔 연결하지 않는다. |
| 방어구 비교·강화 | JSON의 `YB`/`YG`와 armor 항목은 `윤의 조끼`, `윤의 검표 장갑`, `검표 조끼/장갑`을 사용한다. `BuildInventoryArmorUpgrade`는 `armorMaterials`, armorUpgradeCost, PreviewArmorLoadout, UpgradeArmor를 읽는다 | 첫 렘 성장 범위는 손·상의다. 상의는 기본 배송복/방수 재킷 후보로 별도 정의하고, 장갑·옛 부위 ID 이관은 별도 결정한다. |
| 재료 보유·부족 표시 | `HuntViewInventoryMaterials.cs`는 Wax→Progress.material, Insulation→fiber, Seal→stone, Reinforcement→armorMaterials를 읽고 이름은 Text.iron/fiber/stone/armorMaterialName에서 얻는다 | 렘 정비 부품은 독립 잔액으로 연결한다. 과거 봉랍 조각·절연지·반송 인장·근무 장비 보강재를 합산하거나 이름만 부품으로 바꿔 표시하지 않는다. |
| 정산·재료 상세 | JSON resultInfo와 text.inventory가 옛 보유량을 표시하며 materialCatalog.items는 wax/insulation/seal/reinforcement와 아이콘 경로를 제공한다 | 첫 배달 결과에 이 정산 포맷이나 획득처를 재연결하지 않는다. 렘 보상 미구현이면 실제 지급·보유량을 만든 것처럼 보여주지 않는다. |

현재 읽은 `HuntView.BeginHunt()`는 `DeliveryView.Open`으로 연결된다. 이는 코딩 담당의 진행 중 변경이며 최종 화면 접근 차단은 Unity에서 확인하지 않았다. 파일에 남은 이전 문자열과 실제 플레이 노출 가능 여부는 구분한다.

## 렘 대체와 계산 재사용 판단

| 항목 | 렘 연결 제안 | 재사용 판단 |
| --- | --- | --- |
| 소인봉 | 기본 공격 12, 보강형 고유 +2, 손 정비 +1당 HP 피해 +1. 두 가로 타격에 각각 적용 | 현재 Delivery attackDamage와 reinforcedBonus는 사용 가능. 기존 HuntRun의 weaponBonus=6·Progress.weapon 계산을 직접 연결하지 않는다. |
| 방수 재킷 | 기준 최대 HP100 + 고유10 + 상의 +1 정비5 =115 후보 | 기존 ArmorEffects는 비율 HP·특정 공격 감소와 결합돼 있다. 정수 최대 HP 가산으로 별도 계산하고, 최종값 비교 UI 형식만 참고한다. |
| 동료 강화 | 렘 첫 배달에 동료 장비·동료 강화 버튼 없음 | HuntRun의 companionBonus=12·BreakDamage는 재발송 가드 피해와 다른 계약이다. 기존 companion 단계를 흡수나 재발송에 이관하지 않는다. |
| 재발송 | 현재 FirstRoom의 HP24/가드24 유지. 손 정비와 흡수 타이밍 독립 | Delivery의 행동별 피해 분리를 유지. 배지 HP 성장은 후속 채택 후보이며 이번 정리의 필수 구현이 아니다. |
| 정비 부품 | 첫 배달 완료 지급4 → 손 또는 상의 +1 소비3 → 잔량1 | `보유 / 필요 / 부족분`, 전후 비교, 같은 부위 교체 시 단계 유지, 돌아오기 동선은 UI 패턴으로 재사용 가능하다. 기존 지갑·비용 데이터·저장 콜백은 교체해야 한다. |

기존 `HuntRun.Upgrade(bool)`는 거점·잔액 확인 뒤 material을 차감하고 weapon/companion을 올린다. `UpgradeArmor`는 armorMaterials를 차감하고 upgradedArmorSlots에 부위를 기록한다. 부위 귀속이라는 원칙은 참고하되, 이 함수들은 기존 Progress와 화면 상태에 의존하므로 렘 공용 계산기로 그대로 호출하지 않는다. 중복 탭·저장 불명 상태까지 보장하는 거래 구현이라고 판정하지 않았다.

`HuntView.Save()`는 config.saveKey에 HuntProgress JSON을 PlayerPrefs로 저장한다. 렘 성장 저장 채택 시 별도 버전/진행 블록과 지급·정비 요청 ID를 정의하고, 과거 저장값의 존재가 첫 무료 장비나 정비 단계를 결정하지 않게 한다. 기존 저장 삭제·덮어쓰기는 이번 조사에서 수행하지 않는다. 무료 선택은 부품 소비0이며 선택 보류와 정비 생략으로 첫 배달·흡수 사용을 막지 않는다.

## 사용 중인 에셋 참조와 통합 순서

materialCatalog는 `HuntExpansion/Art/Inventory/wax`, `insulation`, `seal`, `reinforcement`, 방어구 슬롯은 같은 Inventory의 vest/gloves를 참조한다. JSON에 참조가 존재함을 확인했으며 이 조사에서 실제 그림이나 Resources 로드 성공을 확인하지 않았다. 렘 아이콘으로 채택 여부를 판단한 결과도 아니다. 통합은 최종 화면 경로와 씬 참조를 확인한 뒤 대체·삭제 여부를 정한다. `.meta`와 GUID를 유지하며 이 문서에서는 자산을 삭제하지 않는다.

이번 INT-041의 코딩 담당은 기본 시작·완료·재시작·귀환에서 이전 거점/정비/재료 화면으로 가는 모든 진입을 먼저 차단한다. 렘 정비를 연결할 별도 카드가 필요하면 `Delivery` 전용 장비·잔액 데이터, 계산과 저장 코드, 비교/비용 UI, 해당 규칙·Play Mode 검증 파일의 단독 소유권을 배정한다. 첫 배달에서 정비 진입 버튼을 반드시 새로 만들라는 요청은 아니다.

## 검증 결과와 다음 우선순위

- **실제 수행:** PowerShell/rg로 카드·역할/RPG 지침·AI_VERIFICATION_GUIDE·GAME·TASKS·INT-040과 위 코드·JSON을 정적으로 대조했다. 씬의 configuration과 JSON `.meta` GUID 일치를 확인했다. 표시 문구의 데이터 출처, 과거 강화 +6/+12와 Delivery 기본12/+2·재발송24/24의 분리를 확인했다. AI가 조사·문서 작성했으며 사용자 확정 범위를 넘어선 채택 판단은 추정하지 않았다.
- **미검증:** Unity 시작·첫 배달·결과·귀환에서 이전 UI가 실제로 보이지 않는지, 오래된 저장을 가진 재실행, 자산 로드·아이콘 적합성, 새 정비·지급 저장. INT-040의 71건은 흡수 포인터 입력에 대한 담당 실행 기록이며 이번 화면 정리의 통과 건수가 아니다. APK 작업은 수행하지 않았다.
- **통합 검수 제안:** 기존 저장이 있는 경우와 신규 상태에서 실제 시작 씬 → 첫 배달 → 완료 → 재시작 → 타이틀 귀환을 각각 열어 `윤/리아/모아/절단기/점검기/봉랍/절연지/반송 인장/보강재` 및 이전 단계·잔액이 표시되지 않는지 확인한다. 화면 검색과 함께 클릭 가능한 경로도 검사한다. 렘 콤보·흡수·재발송은 INT-040 이후 회귀 조건을 유지한다.
- **다음 한 건:** 코딩 담당의 최종 진입 차단 인계와 실행 증거를 받아 완료·귀환에서 이전 정비 화면이 다시 열리는 경로가 없는지 먼저 대조한다. 이후 렘 정비 구현 카드가 생기면 `4−3=1`, 손 단계 교체 유지, 무료 선택 독립성을 검수한다.
