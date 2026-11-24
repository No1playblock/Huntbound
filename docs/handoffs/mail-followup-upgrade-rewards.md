# 무기·방어구 정식 획득 연결 인계

## 결과와 범위

- 2026-11-24 KST, Codex 보상 연결 코딩 담당. 사용자의 “이 설계대로 … 실제 게임에 적용 … 기존 장비와 저장 데이터 유지” 승인과 루트의 파일 분담에 따라 구현했다. 기준은 `develop / 587bd3e`의 기존 공유 변경 위다. GAME/TASKS·씬·패키지·사용자 저장·APK는 변경하지 않았다.
- **통합 대기:** 재배달에서 무기6종 중1개, B에서 조끼4/장갑4 중1개를 확정 지급하는 새 획득 경로를 연결했다. 품목은 균등, 희귀도는 정식 장비 카탈로그의 `dropWeight`(8000/1800/200)를 읽는다. C·메인 자격·2/3등급 출정은 열지 않았다.
- AI가 코드·보상 데이터·검수 하네스와 이 인계를 작성했다. 개별 게임 실행 판정은 루트의 별도 격리 Unity 결과로 보완한다. 상세 모델명은 미확인이다.

## 변경 파일

- `Huntbound/Assets/Scripts/Delivery/ProductionRewards/DeliveryProductionRewards.cs` 및 새 파일/폴더 meta.
- `Huntbound/Assets/Resources/Delivery/ProductionRewards/Rewards.json` 및 새 파일/폴더 meta.
- `Huntbound/Assets/Scripts/Delivery/Redelivery/RedeliveryProduct.cs`.
- `Huntbound/Assets/Scripts/Delivery/RecoveryExpedition/Product/RecoveryProductSettlement.cs`.
- `evidence/mail-followup-upgrade/UpgradeRewardChecks.cs`, `rewards-before.json`, 이 인계.

수정 전 두 제품 소스는 `evidence/mail-followup-upgrade/before/<원래 상대 경로>`에 보존했고 SHA256을 `rewards-before.json`에 기록했다. 기존 파일과 meta를 삭제하거나 재생성하지 않았다.

## 획득·복구 계약

1. 새 출정의 기존 `Settlement.Register`가 성공한 뒤, 전투가 시작하기 전에 새 예약 원장에 실제 run/profile/activity/등급·source catalog·원래 계약 hash·정식 보상 requestId·추첨 결과를 CAS로 고정한다. 실제 source snapshot이 동일한 Exploring 등록을 포함해야 한다. 기존 완료/Eligible 기록에서 새 예약을 만들지 않는다.
2. 기본 재료 정산은 기존 계약/영수증 그대로 저장한다. 새 예약이 있는 Completed·rewardGranted 영수증만 원래 source run/contractJson/hash와 대조한 뒤 `Equipment.GrantProduction`에 고정 request/source/품목을 전달한다.
3. 실패·포기·중간 Eligible는 정식 장비 지급0. 과거 완료 기록은 예약이 없으므로 조회해도 추가0. 예약 결과의 재추첨0, 자동 장착0.
4. 예약 저장 후 응답 유실은 같은 등록에서 원래 예약을 재조회한다. 정식 장비 지급 후 응답 유실은 같은 request/source로 기존 장비 영수증을 읽는다. 제품 Confirm의 pending은 전체 후속 정식 지급이 성공할 때까지 유지된다. 별도 앱 실행에서는 제품 컨텍스트 생성·결과 재조회가 실제 저장 영수증을 확인해 미완료 지급을 복구한다.
5. **기존 재료 정산과 신규 정식 장비 지급은 복구 가능한 두 단계**다. 두 파일을 동시에 원자 교체했다고 주장하지 않는다. 원래 보상 권리는 기존 durable 영수증에 있고, 새 품목 결정/동일 지급 권리는 예약 원장에 남는다.

신규 예약 파일은 `Application.persistentDataPath/DeliveryProductionRewards/v1/<profile>.json`이다. 파일 부재만 빈 상태로 읽고 손상/미지 스키마/다른 프로필·설정 hash는 오류다. 과거 첫 지급·시험8종·활동별 재료 저장에는 이 코드가 쓰지 않는다.

## B 몸통 역사 기록

기존 B의 `REM_BODY_ARMOR_T1_STANDARD / REM_BODY`를 새 조끼로 치환하지 않았다. 기존 B 계약/원장 검증을 유지하기 때문에 그 고정 BODY 행은 새 판에도 기존 정산의 호환 기록으로 남는다. **실제 정식 Equipment 인벤토리에 연결하는 품목은 신규8종 중1개**이며 결과 표시는 새 예약이 있는 판에서 그 정식 장비1개를 사용한다. 기존 BODY 행을 두 번째 실제 장착품으로 등록하지 않는다. 과거 B 결과는 그대로 역사 BODY 문구를 읽는다. 루트는 결과 화면과 가방에서 정식품1개·추가 효과1회임을 확인해야 한다.

## 검증과 남은 작업

- 정적 대조: 실제 재배달/B 원본 계약의 부품3+전용2 및 source contract와 기존 BODY 지급 규칙을 읽었다. 두 계약 JSON·기존 지급 원장·기존8종 카탈로그를 수정하지 않았다.
- `UpgradeRewardChecks.Run`을 전용 Editor에 넣어 실행하도록 루트에 전달했다. 6/8개 모든 품목, 희귀도 경계6개, 구 완료 무예약0, 실패/포기0, 예약/정식지급 저장 후 응답 유실, 재구성/중복 지급0, foreign/hash/terminal 거절, 첫 원장·기존 시험 장비 바이트 보존을 검사한다.
- 이 하위 담당은 Unity를 조작하거나 검수를 실행하지 않았다. 실제 컴파일/게임/하네스 통과 결과는 루트가 확인한 `rewards-result.json` 및 통합 인계로 판정한다. 실기기/자연 전투 완주/APK는 미실행이다.
- 전용 프로젝트에서 보상 hook은 `DeliveryProductionRewardProduct.OverrideForTests(dedicatedStore, optionalDraw)`를 명시해야 활성화된다. 미지정이면 이전 격리 하네스는 신규 보상을 켜지 않고 기존 동작을 유지한다. 실제 게임에서는 자동으로 명시 profile 저장을 사용한다.
- 다음 우선순위: 루트 격리 Unity에서 `UpgradeRewardChecks.Run` 후 실제 재배달/B 완료→정식 장비 선택/장착→원단/합금 정비를 한 흐름으로 확인한다. 신규 UI나 새로운 콘텐츠를 추가하지 않는다.

AI_VERIFICATION_GUIDE를 시작 시 읽었고 인계 전에 다시 확인했다. 사용자의 실제 승인 범위와 AI가 작성한 구현을 구분했으며 실행하지 않은 검증은 성공으로 적지 않았다.
