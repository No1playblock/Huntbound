# INT-086 버튼 상태와 화면 연결

아트 규격과 파일은 화면별 JSON을 기준으로 한다. [01 인벤토리 상태표](../../AssetSources/Art/INT-086/inventory/button-state-panel-map.json) · [03 재료 상태표](../../AssetSources/Art/INT-086/materials/button-state-panel-map.json) · [05 거점 상태표](../../AssetSources/Art/INT-086/hub/button-state-panel-map.json) · [06 메인 스토리 상태표](../../AssetSources/Art/INT-086/story/button-state-panel-map.json)

| Unity 요소 | 표시와 동작 |
| --- | --- |
| `growthGearTab`, `growthMaterialTab` | 현재 탭은 선택 PNG를 쓰고 같은 탭을 누르면 선택+눌림으로 표시한다. 놓으면 각 탭의 기존 이동을 수행한다. 01의 기존 클릭 범위 340×74를 보존한다. 03의 레일은 장식 레이어다. |
| `growthHandSocket`, `growthGear-<instanceId>` | 손 슬롯은 새 7상태를 사용한다. 보유 셀의 선택은 테두리, 실제 장착은 체크와 라이브 강화 수치로 분리한다. 나머지 세 부위와 빈 셀은 현재 동작 계약에 따라 비활성 또는 비입력으로 표시한다. |
| `growthEquip`, `growthUnequip`, `growthPrimary` | 기존 장착·해제·강화 진입을 사용한다. 우측 이름·아이콘·수치와 장착 배지는 실제 선택·장착 상태를 따른다. |
| `growthSwap` | 현재 장착품과 다른 유효한 후보가 있을 때만 활성. 유효한 놓기에서 해당 후보 비교를 연다. |
| `growthMaterial-<id>` | 실제 재료의 선택·툴팁을 연결한다. 빈 칸은 기타 상태와 동일한 캔버스를 쓰고 입력을 받지 않는다. |
| `growthMaterialSourceAction` | 새 03 CTA 7상태의 외곽을 공유한다. `SourceLinked`와 선택한 재료를 기준으로 실제 획득처를 열고, 돌아올 때 호출 화면과 이전 문맥을 사용한다. 화살표·라벨은 별도 레이어다. |
| `growthBack` | 각 화면의 기존 호출자 복귀를 유지한다. |
| `chapterDispatchOpen`, `playerRecoveryOpen`, `playerSealOpen` | 동일한 활동 카드 상태군을 쓰고 세 활동의 삽화·배지·잠금 아이콘을 별도 레이어로 유지한다. 유효한 놓기에서 기존 각 활동을 연다. |
| `deliveryGrowthOpen`, `playerUpgradeOpen` | 공용 보조 버튼 상태군을 쓰고 인벤토리 또는 강화 화면을 연다. |
| `chapterOffer-<id>`, `chapterCloseMission` | 기존 스테이지 상태 이미지를 사용한다. 선택에서만 종이·고리·소인 및 세로 스크롤을 열고, 닫으면 선택을 해제해 기존 포커스 규칙으로 복귀한다. |
| `chapterDispatch` | 기존 상태군과 실제 게임 시작 경로를 사용한다. 미선택에서도 유효한 빠른 시작이나 결과 조회의 기존 조건을 사용한다. |
| `growthPrimary`, `growthConfirmCancel`, `growthConfirmApply` | 02·12b 기존 버튼 PNG와 상태 이름을 유지한다. 강화는 확정의 유효한 놓기 이후 실제 제한·비용 검사를 거친다. 취소는 강화 전에 원래 화면과 선택을 복구한다. |
| `weaponReward`, `partReward`, `showUpgrade`, `receiptClose` | 지급 물품과 누를 수 있는 행동을 실제 결과로 결정한다. 새 정산 목록을 추가하지 않는다. |
| `growthComparisonCurrent`, `growthComparisonCandidate`, `growthEquip` | 장착과 선택을 독립 표시한다. 후보가 다를 때만 적용 가능 표시를 하며 같은 장비와 빈 후보에는 중립 판을 쓴다. |
| `deliveryStick`, `deliveryAttack`, `deliverySpecial`, `deliveryPause` | 기존 HUD 상태와 조작 수명을 사용한다. 새 초상 테두리는 비입력 장식이다. |
| `bakeryIntroSkip` | 기존 기본·눌림·포커스·비활성 PNG로 동작한다. 대사가 있는 상태에서만 판, 초상틀과 이름판을 표시한다. |
| `bProductSafe`, `bProductRisk`, `bProductRouteConfirm` | 앞 두 버튼은 7상태 티켓을 공유한다. 마지막 버튼은 기존 유효한 선택을 확인한 뒤 확정한다. |
| `approvedResume`, `approvedRestart`, `approvedAbandon` | 기존 일시정지 버튼 상태군을 재사용한다. 이어하기는 현재 출정을 재개하고, 재시작과 포기는 기존 동작 또는 확인으로 연결한다. |

우선순위는 비활성 → 선택+눌림 또는 눌림 → 선택+포커스 또는 포커스 → 선택 → 기본이다. 터치를 바깥에서 놓거나 취소하면 눌림을 해제한다. 판과 장식은 입력을 받지 않고, 텍스트와 수치는 Unity에서 표시한다.

[02 강화](../../AssetSources/Art/INT-086/upgrade/button-state-panel-map.json) · [12b 확인](../../AssetSources/Art/INT-086/upgrade-confirm/button-state-panel-map.json) · [04 지급](../../AssetSources/Art/INT-086/receipt/button-state-panel-map.json) · [07 비교](../../AssetSources/Art/INT-086/comparison/button-state-panel-map.json) · [08 HUD](../../AssetSources/Art/INT-086/combat-hud/button-state-panel-map.json) · [09 도입](../../AssetSources/Art/INT-086/intro/button-state-panel-map.json) · [10 경로](../../AssetSources/Art/INT-086/route/button-state-panel-map.json) · [11 정지](../../AssetSources/Art/INT-086/pause/button-state-panel-map.json)

05 타이틀의 세 활동 카드는 842×197 공용 황동 상태 PNG로 교체할 수 있다. 기본·선택 및 잠김 조합의 분기에 대응하는 파일은 [타이틀 황동 프레임 상태표](../../AssetSources/Art/INT-086/title-gold-card/button-state-panel-map.json)에 있다.
