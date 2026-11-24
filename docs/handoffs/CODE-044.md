# CODE-044 정식 창고 출정의 장착 배지 효과

## 결과와 반환

- 요청 상태: **통합 대기**, 담당 전투/세션 파일 작성권 반환. 코딩 대화, 2026-11-19 KST. 기준 `D:/StealTheMove`, develop / `587bd3eccf48a95ee826664cc9880160c06860ba`의 기존 미커밋 작업본이다.
- 정식 창고 본선/격자 세션 진입 시 확인된 소유·장착을 읽어 봉인 배지 재발송 HP 피해+2, 완주 배지 최대 HP+5를 적용했다. 미장착·직접 Verification·첫 배달은 기본이다. 지급/장착 저장과 전투 효과 적용을 분리했다.
- 수정 파일은 `Huntbound/Assets/Scripts/Delivery/DeliveryRun.cs`, `DeliveryConfig.cs`, `DeliveryWarehouseSession.cs`, `DeliveryView.cs`, 신규 `DeliveryBadgeEffects.cs` 및 `Resources/Delivery/DeliveryBadgeEffects.json`과 메타다. 이 인계와 `evidence/CODE-044/` 외 파일은 작성하지 않았다. UX-013 HuntView/장착 화면, CODE-043 장착 모델, 지급표/활동/저장 계약, 공유 에디터/씬은 수정하지 않았다.

## 적용 계약

- 편집 데이터 `Delivery/DeliveryBadgeEffects`는 등록된 배지 각각의 itemId/maxHealthBonus/resendHpBonus를 가진다. 현재 REM_BADGE_SEAL=(0,2), REM_BADGE_FINISH=(5,0)다. 등록 누락/중복/미등록/음수 효과는 거절한다. 수치를 지급 계약 JSON에 넣거나 계약 해시를 바꾸지 않았다.
- Product 세션에는 확인 가능한 DeliveryProgressIntegration이 필요하다. 기존 프로필 검증을 통과한 단일 Snapshot의 장착/소유와 revision을 읽고 `Session.BadgeLoadout`에 ItemId/EquipmentRevision/MaxHealthBonus/ResendHpBonus를 고정한다. EquipmentRevision은 **진입 때 읽은 전체 진행 스냅샷 revision**이며 마지막 장착 영수증 revision과 구분한다.
- 적용 기준은 타이틀에서 생성하는 새 세션이다. 같은 View의 방 이동·보급·패배 후 입구 재출정은 고정된 장착과 수치를 재사용한다. 전투 중 외부 모델이 장착을 바꿔도 현재 View에 소급하지 않으며, 닫고 새 세션으로 진입하면 최신 장착을 다시 읽는다. 실제 장착 UI는 타이틀/거점에서만 승인하므로 현재 View에서 장착을 바꾸는 동작은 없다.
- 완주 배지는 복제된 세션 전투 설정에 최대 HP를 한 번 더한다. Region.MaxHealth, 탐험/전투/감독기 설정, HP 이월/보급/재출정이 같은 값을 사용한다. 원본 DeliveryConfig를 변경하거나 방/재시작마다+5를 누적하지 않는다.
- 봉인 배지는 `DeliveryConfig.resendHpBonus`에 보너스를 고정한다. 실제 발송 시작에 보관한 Resend 정의를 복사하고 **그 복사본 HP damage에 한 번만** 더한다. 원본 보관/등록 공격, guardDamage/거리/폭/지속은 바꾸지 않는다. 기존 공격별·표적별 명중 집합을 그대로 사용한다. 보관 이월·재흡수에서도 원본24→유효26이며26→28로 누적하지 않는다. 유효 피해 오버플로인 복원 보관은 거절한다.
- 기본 가드 피해24, 기본 콤보, 흡수190ms/재시도0ms, 이동/카메라/걷기/미니맵/문은 기존 규칙이다. 방어구/정비/추가 재화·효과는 도입하지 않았다.

## 격리 검증 기준

UX-013이 HuntView를 병렬 작성하므로 Unity 검증은 **CODE-043에서 검증된 안정 프로젝트 복제본**에 이번 담당 전투 소스/효과 데이터만 반영했다. 기존 제목/화면을 사용했고 최신 UX-013과의 결합 QA 완료라고 보고하지 않는다. `ui-basis.json`에 검사본/현재 루트 UI 해시와 병렬 소유 구분을 남겼다. 루트 UI 파일을 되돌리거나 수정하지 않았다.

Unity 6000.4.7f1의 `evidence/CODE-044/Huntbound`만 실행했다. 규칙은 batchmode/nographics, Play는 batchmode/D3D11이다. 모든 프로필은 증거 폴더의 새 경로이며 실제 사용자 저장을 사용하지 않았다.

| 검증 | 실제 결과 | 근거 |
| --- | --- | --- |
| 파일 소유/장착→Product/Verification/solo/해제·고정 장착·새 세션, HP/보급/재출정, 원본 불변·큰 delta·3표적/보관 이월 | **70 PASS, exit0** | `effects-rules.log`, `Code044EffectsRules.cs` |
| 기존 전투166·공격54·지역202·지역전투56·보스70·봉인기42·정산141·장착54 | **785 PASS, exit0** | `rules-regression.log`, `Code044Regressions.cs` 및 전용 경로 사본 |
| 완주 배지 실제 창고 경로·지도/왕복/피격/보급/재출정/완료 | **163 PASS, exit0** | `finish-warehouse.log`, `Code044FinishWarehousePlay.cs` |
| 봉인 배지 실제 보스의 일반/재발송 전략 비교·유효 HP/가드 피해 | **71 PASS, exit0** | `seal-boss.log`, `Code044SealBossPlay.cs` |
| 미장착 기본 보스/봉인기 원본 Play | **62+48 PASS, 각각 exit0** | `base-boss.log`, `base-sealer.log` |
| 첫 배달 원본 전체 Play | **121 PASS, exit0** | `first-delivery.log` |
| 렘 중심 카메라·걷기 회귀 | **1,465 PASS, exit0** | `walking.log`, 전용 경로 사본 |

최종 합계는 **규칙855 + Play1,930 = 2,785 PASS**다. 봉인기 카메라4,713표본은 검사 수에 더하지 않았다. 최초 컴파일도 exit0이며 최종 검사들이 수정된 보관 오버플로 거절까지 포함해 다시 컴파일했다. `verification-exits.txt`에 실제 종료 코드를 남겼다.

규칙 검사의 HP/적 위치/체력/가드 조정은 명시적인 수치 fixture다. 실제 장착 API·파일 저장은 사용했지만 이를 장착 UI/사람 플레이로 주장하지 않는다. 실제 Play 두 종류는 CODE-042 helper의 **모델 본선 해금과 배지 소유 지급 fixture** 후 실제 EquipBadge를 저장하고 시작했다. 따라서 실제 획득 공략/장착 UI 검증은 아니며 이후 이동·전투·피격·보급에는 HP/적 체력을 직접 바꾸는 치트를 쓰지 않았다. `prepare_play.ps1`의 변경은 격리 helper/하네스에만 적용했다. 원본 Editor 검사는 수정하지 않았다.

실제 완주 배지 보급 캡처에서 HP15/105→46/105, 실제 회복31을 확인했다. 봉인 보스에서는 가드24 감소 두 번, 가드가 깨진 뒤 **HP26 감소 네 번과 마지막 남은 HP 상한 피해**를 기록했다. 이 구간은 기본 공격을 쓰지 않는 재발송 공략으로 분리해 피해 원인을 확인했다. 같은 출정 프로필의 일반 공격 공략도 별도로 유지했다. 직접 연 캡처는 `finish-warehouse/warehouse-entry-16x9.png`, `supply-used-20x9.png`이며 HP105와 실제 보급31을 확인했다. 첫 입구 문 라벨은 일시정지 원본 하네스의 초기 배치가 남은 캡처여서 전체 문 배치 승인으로 사용하지 않는다.

## 검사 도구 오류와 보존

첫 봉인 보스 전용 봇은 재발송 피해를 분리하려고 특수 전략의 기본 공격을 껐는데, 그 제한을 보스방 밖 검수실에도 적용했다. 검수실의 봉인기를 제압하지 못해 HP0/exit1이었다. 기본 공격 금지를 WH_BOSS에만 한정하고 같은 전투·장착 데이터로 재실행해71검사가 통과했다. 실패 로그/소스를 `seal-boss-before-bot-scope-fix.log`, `Code044SealBossPlay-before-bot-scope-fix.cs`에 보존했다. 제품 전투 수치/난이도를 낮춰 통과한 것이 아니다.

`verified-files.json`에 담당 소스·데이터/메타12파일의 원본/격리 실행본 SHA256 일치를 기록했다. `protected-files.json`의 진행 저장·지급 JSON·지역 규칙도 유지했다. `before/`, `changes.patch`는 변경 근거다. 기존 메타/GUID를 보존했다. 로그에 Unity Search 시작 인덱서 진단이 남아 있어 콘솔 무오류를 주장하지 않는다.

## AI 작업·통합과 남은 한계

기획·통합이 CODE-044에서 두 효과와 수치를 배정했다. AI Codex(정확한 모델명 미확인)가 구현·실행·캡처 검토·인계를 수행했고 하위 코딩 에이전트가 전용 규칙 검사를 작성했다. 코딩/RPG 전투·강화/AI_VERIFICATION_GUIDE를 읽었다. 사용자 손 조작/체감 승인과 말하지 않은 판단 이유는 추정하지 않았다.

통합은 담당 전투 소스/효과 JSON과 신규 메타를 인수하고, UX-013 반환 뒤 실제 장착 UI→새 정식 출정에서 HP/재발송 효과를 결합 검수한다. 자산 등록 외 새 씬/패키지 조작은 필요 없다. 원본 검사에 장착 fixture가 자동 추가된 것은 아니며 전용 검사만 사용했다.

Android/APK·실제 터치/패드·저사양 성능·OS 중단·최신 UX-013과의 결합은 미검증이다. C07 봉 헤드 실제 접촉 외형과 기존 지도 차폐, 저장소 복구/오래된 writer 혼용 한계는 유지한다. 다음 우선순위는 통합의 장착 화면 결합 검수와 사용자 실제 조작 확인이다.
