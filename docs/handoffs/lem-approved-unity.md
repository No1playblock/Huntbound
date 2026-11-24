# 승인 렘 38원본 Unity 적용 인계

## 결과

- 상태: **통합 대기 — 최종 native-v1 exit 0 / 261 통과**. 2026-11-24.
- 사용자 승인 원화 기준은 `evidence/lem-left-hand-walk-bidirectional/approved-combat-and-walk.json` 및 `docs/handoffs/lem-left-hand-walk-bidirectional.md`. 원화 승인과 실제 게임 재생 승인을 구분한다.
- 제품·격리 Unity 실행은 root 단독 소유. 본 agent는 독립 정적 읽기와 이 인계/HTML/acceptance.json만 작성했다. 모델명 미확인. 이전 INT-096 성공을 새 38개 원본의 Play 성공으로 승계하지 않았다.

## 변경과 연결

새 `DeliveryViewApprovedLem.cs` 및 `Resources/Delivery/LemApproved/Clips.json`과 좌우 공격 각 8장·걷기 각 11장(38PNG)을 연결한다. 기존 `DeliveryView.cs`, `DeliveryViewLemMotion.cs`, `DeliveryViewCombatPresentation96.cs`, `CombatVfx/INT096Catalog.json`의 표시 경로를 연결한다. 실제 발/렌더 크기·모델·입력·피해 판정을 바꾸는 작업이 아니다.

- 896×640, 원본 좌상단 피벗 (427,566), PPU100. importer 제안/디스크 기록과 실제 Unity importer 확인은 구분한다.
- 좌향은 별도 raw left 원본이며 flipX=false. 기존 사선 Matches를 우선해 원래 사선 모션을 보존한다. 수평은 절댓값 22.5도 미만이며 정확 22.5도는 기존 사선 Matches가 우선이다. 4개 사선 실제 재생은 확인했고 정확 경계 인접 수치 표본은 별도 미확인이다.
- 공격 1의 4포즈는 기존 linkAt까지 펼치고 이후 기존 단독 종료까지 마지막 포즈를 hold한다. 공격 2는 기존 두 번째 모델 duration에 맞춘다. pose2/6의 강조 시작을 기존 ImpactTime에 맞춰 준비/회복을 따로 정규화하며, 원화 preview 550ms를 모델 시간으로 복사하지 않는다.
- 걷기는 이동 누적거리 / 현재 speed를 0.88초 위상으로 읽는다. 모델 이동속도는 바꾸지 않는다.
- foreground는 같은 contact PNG texture/rect/pivot의 런타임 geometry-only crop이며 원본 PNG를 다시 그리거나 고치지 않는다. 4개 새 horizontal-left/right 앵커는 수동 관찰 grip/hook ±3px, crop edge ±2px 제안이다. 실제 Unity 가림/정합 판정과 별개다.

## 독립 정적 검증

`evidence/lem-approved-unity/acceptance.json`에 직접 계산한 SHA를 보존했다.

- 승인 원본과 새 제품 PNG 38개 모두 기록 SHA 일치, meta 38개 존재. 기존 파일을 이번 감사 agent가 수정하지 않았다.
- INT-096 보호 C# 9개 중 Run/Attack/Mail 및 기존 이벤트/효과/오디오 등 7개 동일. View와 CombatPresentation96는 새 표시 연결의 예상 변경. LemMotion은 추가 연결 파일이다.
- INT-096 정적 보호표의 FirstRoom/봉인/보라/감독기 설정과 INT-095 보호 코드·Maps 8개 현재 SHA 동일. 판정 원본 보존 확인이다.
- INT096Catalog 기존 bodyAnchor 6개는 후보 기준과 모든 필드 동일하고 기존 reference PNG SHA도 일치. 새 좌우 앵커 4개 PNG SHA 일치.
- 현재 검토에서 타격 시점/판정 모델 변경은 발견하지 않았다. 이는 정적 대조이며 실제 타이밍·시각 성공을 뜻하지 않는다.

## 실제 검증

| 항목 | 판정 | 근거 |
|---|---|---|
| native-v1 새 38개 importer·재생·실제 타격 | exit 0 / 261 | `native-v1/result.json` |
| 좌/우 공격·11걷기·4사선·회피취소·콤보/흡수/재발송 | native-v1 통과 | 제어된 생성 전 고체력/빗나감 표본, 자연 캠페인 아님 |
| 4개 수평 contact foreground | 실제 metadata에서 count1, 새 Approved Lem hook | 좌 첫타·우 둘째타 원본 PNG 직접 열람 |

## 남은 한계와 통합

native-v1은 실제 importer PPU100/발 피벗(427,74)·38GUID·좌우11걷기·정지/경계 무보행·기존162.5ms/118.75ms impact·회피취소·사선/흡수/재발송·echo890ms가시/900ms만료·1280을 통과했다. 생성 전 HP1000 표본이며 모델 HP/위치/결과 setter나 자연 캠페인을 주장하지 않는다. 최종 채택은 native-v1이다. 선택 추가 촬영 v2는 ILPP compile 부근 로그 정지 후 소유 프로세스 중단, 즉시 재시작 v3는 return1/Play 미실행, v4는 IL Post Processor runner IPC 연결 대기로 미완료다. 이는 제품 수정·기능 실패 재검증이 아니며 같은 제품의 추가 촬영 중단이다. `additional-capture-status.json` 및 v2/v3/v4 로그를 보존했다. 공유 Editor는 건드리지 않았다. 물리 단말·APK·실사용자 저장 검증은 이번 감사에서 하지 않았다. 사용자 최종 취향 승인을 가정하지 않는다. 공유 GAME/TASKS 및 다른 인계는 수정하지 않았다.


## 최종 실행 소스와 열람본

- `source-protection.json`의 표시 연결 10파일은 제품=실제 native-v1 실행 사본 SHA 일치다. 정확한 구성은 C# 4개 + 해당 meta 4개 + JSON 2개다(10개 C#가 아님).
- Run/Attack/Mail의 C# 3개+meta 3개, 보호 6파일은 이전096 대비 동일. 별도 독립 감사의 기존 C# 7개 동일·설정/INT095 보호8개·기존6앵커/신규4앵커 결과와 다른 집계 단위다.
- DeliveryConfig.cs의 변경 전 SHA는096 보호표에 없어 동일하다고 꾸며 적지 않았다. FirstRoom JSON SHA동일 및 실제 모델시간 검증을 별도로 기록했다.
- `playback/walk-native-both.gif`: 성공 v1의 실제11 PNG, 880ms 루프.
- `playback/combo-native-both.gif`: 같은 성공 run의 첫contact→둘째타끝 5sample, 630ms 열람본. 전체8포즈 재생이나 실시간 녹화가 아니다.
- 두 GIF는 원본 실제 PNG의 2배 단순 crop과 좌우 병치, 10ms hold 양자화로 조립했다. 새 원화 생성/보간을 하지 않았다. 독립 검사로 GIF frame별 delay와 timeline JSON이 동일함을 확인했다.
- root가 네 수평 contact의 실제 새 hook foreground count1과 body2컷을 직접 검토했고 독립 문서 담당도 좌첫타/우둘째타 원본을 직접 열었다. 원화 ±3px 제안이 절대적인 화면 오차 측정값으로 바뀐 것은 아니다.
- 자연 캠페인·물리 단말·메모리/성능은 이번 새원본 검수에서 미실행. 공유 작업표 완료 갱신은 통합 담당 소유다.
