# INT-096 전투 투사체·공격 VFX·SFX 코딩 인계

## 결과

- 요청 상태: **통합 대기** (2026-11-24). 프로젝트 전체 완료나 사용자 최종 시각·청각 승인을 뜻하지 않는다.
- 기준: `docs/tasks/INT-096.md`, 공통 AGENTS·코드 역할·AI 검증 지침. 실제 제품 `D:/StealTheMove/Huntbound`.
- AI 작업: root 및 배정 코딩 담당이 제품 연결·격리 Unity 실행. int092_audit가 독립 정적 감사와 본 3개 문서 작성. 모델명 미확인. 사용자 지시는 신규 투사체/VFX/SFX 연결이며 사용자 미발언 판단은 추가하지 않았다.
- 피해·입력·공격 수치 변경 없이 실제 발동을 관찰해 표시/소리를 연결했다. 기존 180도/거리 1.5, 모션 속도 0.8, 0.9초 고정 월드 실루엣, 기존 흡수 C·재발송 A·히트음을 보존하는 범위다.

## 변경 파일과 연결

기존 수정 4개: `DeliveryRun.cs`, `DeliveryAttack.cs`, `DeliveryView.cs`, `DeliveryViewMailPresentation.cs` (모두 `Huntbound/Assets/Scripts/Delivery/`). Run은 실제 발동/정상 회복의 타입 이벤트·세대별 중복 방지, Attack은 재발송 원본 `SourceSilhouetteId` 읽기 전용 복사, View/Mail은 시각 서비스 수명과 투사체 렌더 연결이다.

신규 5개: 같은 경로의 `DeliveryEnemyActive.cs`, `DeliveryViewCombatPresentation96.cs`, `DeliveryCombatVfx96.cs`, `DeliveryCombatVfx96Settings.cs`, `DeliveryAttackAudio96.cs`. 단일 구독 소유, 활성·회복 이벤트 소비, 풀·예산·세대 정리, 일시정지·종료 꼬리, 6종 효과음 1회 재생을 담당한다.

실제 리소스: `Assets/Resources/Delivery/Art/INT096/Projectiles/` PNG 5개, `CombatVfx/INT096/` PNG 24개(6클립), `CombatVfx/INT096Catalog.json`, `Audio/INT096/` WAV 6개와 `AttackCues.json`. 실제 경로는 제품 `Huntbound/` 아래다. 원본/기존 GUID를 보존했다. 35개 source/manifest/product SHA와 meta는 독립 정적 대조, 실제 importer는 asset-native-v1에서 별도 검증했다.

- 봉인 빨강/보라/압송 보라는 기존 공격 ID에 대응한다. `seal-return`은 원본 실루엣 ID로 봉인 재발송/압송 재발송을 구분한다. 미등록 ID는 기존 표시로 남는다.
- 기본 1·2타 궤적 각 100ms, 구동 180ms/정상 제동 190ms, 압력 원형 140ms/조각 170ms. 기존 포구 3프레임 90ms는 재사용해 이중 발사 효과를 만들지 않는다.
- 새 소리는 `swing-1`, `swing-2`, `sealer-launch`, `pressure-launch`, `pulse-active`, `motor-active`. 재발송에는 새 적 발사음을 덧붙이지 않는다. BGM 0이 공격 Source나 전역 Listener를 음소거하지 않는다.

## 실제 검증

격리 Unity Editor Play, 사용자 저장 대신 메모리 표본. 1920×1080과 지정 1280×720 표본을 확인했다. 아래 수치는 서로 중복된 영역을 포함하므로 고유 검사 합계로 합치지 않는다.

| 묶음 | 결과 | 검증 | 조건·한계 |
|---|---|---|---|
| first-play-v2 | exit 0 / 17 | 실제 흡수·재발송·기본 2타 | 생성 전 고체력·배치 제어 표본 |
| basic-v2 | exit 0 / 54 | 6방향×2타·50ms peak·1280·Won 꼬리 | 생성 전 고체력/빗나감 및 별도 1HP 처치 표본 |
| enemy-play-v1 | exit 0 / 116 | 10공격·취소·정지·방/세대 정리·배경음 0 | 생성 전 HP1000·배치 제어 표본 |
| pressure-v1 | exit 0 / 18 | 1280 실제 압송탄 흡수·재발송·동작 종료 뒤 탄 유지 | 생성 전 제어 표본 |
| asset-native-v1 | exit 0 / 689 | 35개 실제 임포트·6클립·풀/해제·소형/반크기 | 실제 Play의 시각 서비스 직접 API 검사. 전투 콜백 검사가 아님 |
| campaign-v3 | exit 0 / 70 | MAIN_1_2~1_5 12방·8회 실도어·4완료 메모리 저장 | 정상 HP/스폰·공개 View 입력. 강제 HP/위치/승리/적 공격 발동 없음 |

각 원본은 `evidence/INT-096/code/<묶음>/result.json`. 캠페인 v3는 MAIN_1_2~MAIN_1_5의 정상 HP/스폰 12방, 실제 순방향 문 8회, 완료 4건 메모리 저장을 통과했다. 1-5 R3는 원래 AI 압송 발사를 기다리며 회피했고 강제 BeginEnemyAttack/체력·위치·결과 주입은 없다. 현재 완료 저장 계약을 새 보상 지급으로 확대 해석하지 않는다.

`native-audio-meters.json`의 실제 AudioListener 캡처 4개 모두 clipped_samples=0. true peak는 -12.2/-15.7/-17.9/-10.6 dBTP. 자동 분석이며 스피커 청취·기기 음량 승인으로 보고하지 않는다.

## 원본 보호와 재현

`source-protection.json`: 실제 실행 사본과 제품 C# 9개 및 meta 9개 모두 SHA 일치. 실행 소스는 `verified-source/`에 고정했다. `source-audit/audit.json`, `review.md`, `code-diff.md`: before-hooks 대비 관찰자 추가 부분을 제거하면 기존 4파일 본문 일치, 기존 타이밍·피해·거리·탄 수명 식 변경 없음(정적 범위). 구독 해제·세대/원본 참조 검사, 취소 전 발동 금지·정상 완료에서만 제동, 기존 흡수/재발송 보존도 검토했다. 실제 런타임 경계는 위 묶음으로 별도 확인했다. INT-095 검증본과 before-hooks 대응 및 보호 자산 SHA를 구분했으며 INT-095 결과를 INT-096 실검증으로 합산하지 않는다.

## 실패·수정 기록

- **first-play-v1**: 검수 입력 Release 누락. 하네스 입력 해제로 v2 재검증. 실패 소스·로그·PNG 보존.
- **basic-v1**: 수동 sparse Render에서 unscaled 프레임 꼬리 누적 부족. 실제 View.Update 활성화한 v2 통과. 실패 소스·로그·PNG 보존.
- **campaign-v1**: 미지급 표본에서 MAIN_1_2 잠금이 정상 동작. 선행 완료 메모리 fixture 교정. 실패 소스·로그·PNG 보존.
- **campaign-v2**: 12방/4완료 후 압송기가 발사 전에 처치되어 최종 자연 발사 보장 assertion 실패. v3에서 원래 AI 발사를 기다리며 회피. 제품·체력·밸런스 변경 없음. 실패 소스·로그·PNG 보존.

이 네 건은 하네스·표본 수정이며 제품 밸런스 수정으로 통과시킨 것이 아니다. campaign-v2의 12방 통과만으로 마지막 실패를 숨기지 않았고 v3 최종 결과를 채택했다.

## 근거와 남은 한계

- 보고서: `docs/reports/INT-096.html` (실제 원본 PNG·PCM·결과 링크).
- 기계 판정표: `evidence/INT-096/code/acceptance.json`.
- 캠페인 대표: `campaign-v3/stage-2-room-3-seal-purple.png`, `campaign-closeup-v2/stage-5-room-3-pressure-purple.png`. 추가 프레이밍은 동일한 정상 1-5 3방 재실행 exit 0 / 20이며 기존 12방 범위에 합산하지 않았다. 압송탄의 중앙 오른쪽 노출을 원본 PNG에서 직접 확인했다.
- 진단 표본 HP1000, 서비스 전용 장면, 정상 캠페인을 문서에서 분리했다. 큰 보라/빨강 선·원은 기존 지면 예고이며 신규 탄/VFX로 오인하지 않는다.
- 물리 단말 터치·멀티터치·Android·APK·성능 미검증.
- 음성 파일 자동 미터 분석이며 사람이 기기 스피커로 청취한 검수가 아님.
- 사용자 취향 최종 승인으로 간주하지 않음.
- 12방 캠페인은 순방향 8회 문 통과이며 이번 INT-096 양방향 왕복 검수로 확대하지 않음.
- 제어 표본의 HP1000/서비스 전용 장면을 일반 캠페인으로 간주하지 않음.
- 실사용자 저장·공유 Editor·상주 자동화·APK 변경/실행 없음.

## 통합 담당이 할 일

현재 제품·실행 소스 일치 및 6묶음 결과를 인수하고 작업 카드/공유 상태는 통합 담당이 갱신한다. campaign-closeup-v2 대표 프레이밍을 반영했으며 기존 70 기능 판정을 늘려 합산하지 않는다. GAME/TASKS 및 타 작업 문서는 본 문서 담당이 수정하지 않았다.


## 2026-11-24 원거리 후속 요청 — 현재 제품 대조

사용자 후속 요청은 원거리부터 실제 적용하고 흡수·재발송의 효과/소리를 확인하는 것이다. 전투 대화 인계에 따라 완료된 전체 검사를 반복하지 않고 현재 제품과 실제 검증 스냅샷을 먼저 대조했다. 이번 회차 제품 코드·자산·Unity·사용자 저장·APK는 수정/실행하지 않았다.

- `evidence/INT-096/code/ranged-current-review/review.json`: 현재 SHA와 실제 검증 SHA, 표시 전용 차이의 기계 대조. `display-only.diff`도 보존했다.
- **제품 전체가 INT096 당시와 바이트 단위로 동일한 것은 아니다.** 이후 승인된 렘 좌우 공격/걷기 38원본 적용으로 View의 `ApplyApprovedLemPose()` 호출과 CombatPresentation96의 기본 공격 좌우 앵커 선택이 추가됐다. 해당 차이를 제외하면 두 기존 파일 본문이 검증본과 같다.
- Run/Attack/MailPresentation, VFX 서비스/설정 코드, 공격 오디오 서비스·이벤트 및 그 meta는 INT096 실제 실행 SHA와 같다. 5투사체·24VFX·6WAV = **35개 제품 바이트**가 실제 importer 검증 기록과 모두 같다. 카탈로그의 원거리 5매핑과 적 공격 매핑도 동일하다. 추가된 4앵커는 근접 표시 전용이다.
- 새 렘 표시 함수는 Absorbing/Resending에서 즉시 제외된다. 최신 표시본의 `evidence/lem-approved-unity/native-v1/result.json` exit0/261에는 실제 보라탄 흡수, 기존 흡수/재발송 몸체, 발사와 독립 echo890ms 가시/900ms 만료도 포함된다. 진단 표본이며 자연 캠페인/물리 단말로 확대하지 않는다.

### 요청에 대응하는 실제 근거

| 범위 | 이미 실행한 근거 | 현재 판단 |
|---|---|---|
| 빨간 봉인탄·보라 봉인탄·보라 압송탄 실제 발사 | `enemy-play-v1/result.json`, `enemy-matrix.json` (10공격 중 실제 3원거리 경계) | 원거리 ID/판정/표시·발사 큐 경로 동일. 빨강은 흡수 불가 구분 유지 |
| 봉인 원본 흡수→재발송, 소리 각 1회 | `first-play-v2/result.json` exit0/17 및 `02-absorb-existing.png`, `03-return-seal-existing-echo.png` | 동일 원거리 경로의 기존 실검증 유지 |
| 압송 원본 흡수→재발송, 동작 종료 뒤 탄 유지 | `pressure-v1/result.json` exit0/18, `03b-return-pressure-after-body-action.png` | sourceSilhouetteId 보존, return-pressure 매핑, 기존 성공음 각 1회 |
| 실제 본편 표시 | `campaign-v3/stage-2-room-3-seal-purple.png`, `campaign-closeup-v2/stage-5-room-3-pressure-purple.png` | 정상 본편 표본. 현재 애니메이션 변경 이전 캡처임을 구분 |
| 실제 소리 출력 | `first-play-v2/native-sfx-background0.wav` 2.005s / −27.6LUFS / −12.2dBTP, `pressure-v1/native-sfx-background0.wav` 1.728s / −27.8LUFS / −10.6dBTP | AudioListener PCM 실제 파일과 `native-audio-meters.json`의 로컬 Earshot 측정. 두 파일 모두 clipping0 |

소리 제출 카운터와 실제 PCM 출력은 별개 근거다. 기존 카운터는 성공 큐 1회·중복 없음, 실제 AudioListener 녹음은 무음이 아닌 출력 및 clipping0을 뒷받침한다. 후속 전투 담당의 로컬 Earshot timeline 분석 두 파일도 수신해 실제 파일을 대조했다: `evidence/INT-096/combat/earshot-first-play-review.json`, `earshot-pressure-review.json`. 비무음 및 true peak −12.2/−10.6dBTP를 확인했으며, whoosh 등 모델 태그의 구간/온셋 개수는 재생 횟수로 쓰지 않는다. 소리 1회는 원래 실제 cue 카운터/로그 근거를 사용한다. 이 분석을 사람 청취로 기록하지 않는다. 물리 스피커·단말·최종 취향 승인은 미검증이다.

원거리와 관계없는 근접/맵 기능을 확대하거나 기존 전체 Play를 재반복하지 않았다. 현재 관련 경로 동일 대조와 이후 표시 변경의 실제261검증을 결합해 이번 요청의 코딩 근거를 인계한다.
