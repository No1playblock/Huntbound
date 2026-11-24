# CODE-046 렘 추적 카메라 60도 적용

## 결과와 수정 범위

- 코딩대화 Codex가 2026-11-19 KST, `D:/StealTheMove`의 `develop` / `587bd3eccf48a95ee826664cc9880160c06860ba` 위 기존 변경을 보존해 작업했다. 요청 상태는 **통합 대기**다. 카드: [CODE-046](../tasks/CODE-046.md). 사용자 확정은 약 60도 시점과 렘 추적·카메라 평행 캐릭터·접지 유지다. 세부 수정과 검증 설계는 AI가 작성했다.
- `Huntbound/Assets/Resources/Delivery/FirstRoom.json`: `cameraPitch`만 38→60. 기존 거리9·원근 시야각48·배율·발 피벗·전투 데이터는 유지했다. 첫 배달·본선·격자 세 경로가 이 설정을 읽는다.
- `Huntbound/Assets/Scripts/Delivery/DeliveryView.cs`: 적 예고의 lift 방향을 월드 up에서 카메라 그림면 up으로 변경했다. 렘·적의 그림면, 렘 지면+기존 높이1 기준 추적 오프셋, 그림자·판정 XZ, 지면 표식은 기존 데이터/로직을 유지한다. 렘 발밑의 후보 표식과 투입구 앵커는 변경하지 않았다.
- `Huntbound/Assets/Editor/Delivery/DeliverySealingPlayVerify.cs`: 카메라 추적 표본마다 렘 그림면도 데이터 각도와 일치하는지 검사한다. 제품 코드에 60도 상수를 추가하지 않았다.
- 그 외 변경은 `evidence/CODE-046/`와 이 인계서다. 공유 씬·프리팹·설정·패키지·타이틀·UI/아트 담당 파일, GAME/TASKS는 수정하지 않았다. `.meta` GUID는 유지했다. 자동화는 사용자의 중지 지시대로 재개하지 않았다.

## 재현한 문제와 수정

60도만 적용한 최초 보스 회귀에서 `warning icon clears the authored opaque pose top ... at 1600x720` 검사가 실패했다. 로그의 iconBottom=224.80, bodyTop=181.52로 아이콘이 그림 위쪽과 겹쳤다. 원인은 카메라에 평행한 보스 그림과 월드 수직 방향의 예고 위치가 다른 축을 사용한 것이다. [수정 전 로그](../../evidence/CODE-046/boss-after-before-marker-fix.log)를 보존했다.

View의 예고 위치를 `Ground(enemy.Position) + ViewCamera.transform.up * 기존 signalLift`로 바꿨다. 각 적/자세의 lift 데이터는 그대로 읽는다. 수정 후 보스 검사62건과 실제 두 화면비의 돌진·충격파 캡처에서 보스 머리 위 예고를 확인했다. 이는 컴퓨터 합성 입력과 이미지 확인이며 사용자의 손 조작 검수는 아니다.

## 검증과 증거

Unity 6000.4.7f1 격리 프로젝트 `evidence/CODE-046/Huntbound`에서 실행했다. root Assets/Packages/ProjectSettings와 PackageCache를 복사했으며 공유 에디터는 조작하지 않았다. 각 Play 프로세스는 전용 테스트 프로필을 `DELIVERY_PLAY_EVIDENCE` 아래 생성한다. 해금은 명시적인 모델 fixture이며 실전 본선 제압으로 주장하지 않는다.

| 검사 | 결과 | 증거 |
|---|---|---|
| 변경 전 카메라·이동·문 전환, 16:9/20:9 | 221 PASS, exit0 | `camera-before.log`, `camera/before/` 16장 |
| 최종60도 동일 순서/위치·화면비·추적·그림면·발·그림자 | 221 PASS, exit0 | `camera-final.log`, `camera-final/after/` 16장 |
| 첫 배달: 실제 Update·UI·공격·회피·흡수·재발송·재시작 | 142 PASS, exit0 | `first-final.log`, `first-final/` |
| 창고 경로·보급·실패/재출정·완료 | 162 PASS, exit0 | `warehouse-final.log`, `warehouse-final/` |
| 보스 일반 공략·흡수/재발송 공략·두 화면비 예고 | 62 PASS, exit0 | `boss-after.log`, `boss-after/` |
| 봉인기 상부/선반/검수실 경로 | 48 PASS, 카메라4713표본, exit0 | `sealer-after.log`, `sealer-after/` |
| 첫 방166·공격54·구역202·구역전투56·보스70·봉인기42 규칙 | 590 PASS, exit0 | `rules-final.log`, `Code046Rules.cs` |

최종 Play635건 + 규칙590건 = **1225건**이다. 변경 전 검사와 중간 재실행은 중복 합산하지 않는다. 전용 카메라 검사는 첫 배달의 타이틀 진입, 본선/격자의 Verification 진입, 실제 이동과 문 전환을 사용한다. 원본 첫 배달 검사는 격리 사본에만 프로필 Prepare를 추가했다. 실제 터치·물리 키보드·Android·성능·APK는 미검증이다. Unity Search 초기화의 기존 `ArgumentOutOfRangeException` 진단이 있어 콘솔 무오류라고 보고하지 않는다.

실행은 `-batchmode -force-d3d11 -projectPath <격리본> -executeMethod <검사>.Run -logFile <이 작업 로그>`이며 Play에서는 `-quit`을 넣지 않고 검사 자체가 종료했다. 규칙은 `-batchmode -nographics -quit`이다. CLI 업데이트 조회는 CDN 이름 조회에 실패해 설치된 Unity Editor 실행 파일로 검증했다. 전용 카메라에는 `CODE046_PHASE=before/after`, `CODE046_EXPECT_PITCH=38/60`과 작업 내부의 `DELIVERY_PLAY_EVIDENCE`를 설정한다.

## 화면 비교와 한계

- [38도 첫 방16:9](../../evidence/CODE-046/camera/before/first-start-16x9.png) → [60도 첫 방16:9](../../evidence/CODE-046/camera-final/after/first-start-16x9.png).
- [38도 본선 하역20:9](../../evidence/CODE-046/camera/before/main-melee-arrival-20x9.png) → [60도 본선 하역20:9](../../evidence/CODE-046/camera-final/after/main-melee-arrival-20x9.png).
- 직접 연 첫 방/본선 비교와 [돌진16:9](../../evidence/CODE-046/boss-after/dash-windup-16x9.png)·[충격파20:9](../../evidence/CODE-046/boss-after/red-pulse-warning-20x9.png)·[선반20:9](../../evidence/CODE-046/sealer-after/shelf-player-camera-20x9.png)에서 넓어진 지면 투영, 전신 형태, 보스 머리 위 표식과 바닥 경고를 확인했다. 개인의 가독성·타이밍 체감 승인은 남아 있다.
- 현재 Delivery 런타임에는 ART-059의 분리된 수직 환경 소품이 없다. 기존 floor/경계는 지면으로 분류해 유지했으며, 수직 소품을 카메라 쪽으로 눕히는 일괄 변경은 하지 않았다. ART-060 등록 후 맵 안팎 소품의 발 위치·전후 가림은 통합 결합 검수가 필요하다. 이 작업이 소품 아트를 생성/등록한 것은 아니다.
- 충격파20:9 캡처에서는 경고 원 하단 일부가 미니맵 뒤로 가려진다. 선반 캡처의 봉인기 위험 아이콘은 기존 lift 데이터상 몸체 상부와 겹친다. 전체 경고/아이콘의 비중첩을 보증하지 않으며, UX-016/INT-046에서 아트와 결합해 검토할 항목이다. 이 때문에 카메라를 적 중심으로 옮기지는 않았다.

## 통합 담당에게 전달할 변경 제안

1. **원본 보스 검사의 기대 좌표 수정이 필요하다.** `Assets/Editor/Delivery/DeliveryBossPlayVerify.cs:255`는 월드 up을 기대한다. 이 파일은 카드 범위 밖이므로 root를 수정하지 않고 격리 사본의 이 한 표현식만 camera.up 기준으로 바꿔62건을 실행했다. [제안 패치](../../evidence/CODE-046/boss-test-proposal.patch)와 [실행한 검사 사본](../../evidence/CODE-046/DeliveryBossPlayVerify-marker-expectation.cs)을 담당에게 배정해 반영한다. **변경 없는 원본 보스 검사62건이 통과했다고 보고하지 않는다.**
2. GAME의 과거38도 설명을 최신 구현60도로 정리하고 TASKS의 최종 상태는 통합이 판정한다. 새 수직 환경 아트/HUD 연결 후 동일32장 시점의 소품 가림, 미니맵과 경고 겹침, 모바일 손 조작을 우선 확인한다. APK는 별도 요청 때만 수행한다.

AI 검증 기준과 코딩/RPG 지침을 작업 전후 확인했다. 사용자 판단 이유는 추가로 추측하지 않았다. 소스/데이터·meta 6개와 격리 실행본의 SHA-256이 모두 일치한다(`verified-files.json`). FirstRoom JSON은 pitch 이외 값이 동일하다. 비교 캡처16쌍의 이름·화면 크기·로그의 반올림된 플레이어 위치가 일치한다(`same-points.json`). 변경 전 파일은 `before/`를 기준으로 한다.
