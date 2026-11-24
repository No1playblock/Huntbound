# CODE-096 첫 배달 자루 회수 도입

2026-11-20 KST, 코딩대화 Codex. `D:/StealTheMove`, develop `587bd3eccf48a95ee826664cc9880160c06860ba` 위 기존 변경을 유지했다. [작업 카드](../tasks/CODE-096.md), [ART-066](ART-066.md), [스토리 최종 인계](mail-followup-story.md), [UX-024](UX-024.md)를 적용했다. **요청 상태: 통합 대기.** 공유 에디터·APK·공유 작업표는 조작하지 않았다.

## 결과와 변경 범위

실제 타이틀의 첫 배달에서 발견→고리 걸기→낮게 회수→단서 확인→순찰기 진입을 자동 재생한다. 정상 완료와 어느 컷의 스킵도 같은 발 앵커의 기본 렘·회수 자루·기존 순찰기로 합류한다. 도입 동안 모델 전투 시간, AI, 피해, 이동과 공격 예약은 진행하지 않는다. 종점에서 활성 포인터·지원 키·실제 터치/주 마우스 버튼이 남아 있으면 해제까지 기다린 뒤 새 입력만 받는다.

| 제품 파일 | 변경 |
| --- | --- |
| `Huntbound/Assets/Scripts/Delivery/DeliveryView.cs` | 명령/특수 입력 차단, Update·Render·폐기 호출 지점 6곳만 추가. C 연결 보존 |
| `Huntbound/Assets/Scripts/Delivery/DeliveryViewBakeryTutorial.cs` | 도입 생성·입력/스텝 차단·같은 View 재시작 생략 호출 |
| `Huntbound/Assets/Scripts/Delivery/DeliveryViewBakeryIntro.cs`와 meta | 도입 재생, 동일 종점, 포인터/앱 중단 경계, UI·월드 표시의 독립 partial |
| `Huntbound/Assets/Resources/Delivery/BakeryIntro/Sequence.json`와 meta | 원본별 재생 시점·문구·리소스·배율·순찰기 표시 진입 설정 |
| `Huntbound/Assets/Resources/Delivery/BakeryIntro/Art/` 및 폴더 meta | ART-066 PNG 9개를 원본 바이트 그대로 별도 임포트 |

변경 전 두 C# 파일, 시작 파일 해시와 실제 추가 diff는 [source](../../evidence/CODE-096/source/)에 있다. 새 원화 생성은 하지 않았다. PNG 9개 모두1280×720/PPU100/피벗(0.33359375,0.13055556)/배율.3이다. 회수 중 묶음만 표시하고 종점에서 묶음을 끈 뒤 기존 전투 렘과 독립 최종 자루를 표시한다. 자루는 소품이며 충돌·획득·보상·저장 플래그를 추가하지 않았다.

세션의 기존 Exploring 등록은 원래 제품 흐름대로 먼저 이루어진다. 도입 자체는 지급·해금·완료 저장을 하지 않는다. 같은 View의 재시작은 생략하고 새 출정 View에서는 다시 재생하며 영구 시청 이력은 만들지 않았다. 스킵/완료는 한 번만 적용된다. 타이틀 폐기 뒤 옛 호출은 무시하고, 앱 중단/포커스 상실은 캡처를 취소한 후 복귀 시 종점으로 합류한다. 중단과 포커스가 함께 바뀌면 둘 다 복귀하기 전까지 멈춘다.

## 재생 시간과 UI 판단

초기4.8초 안의 회수 대사300ms와 단서 대사900ms를 그대로 채택하지 않았다. AI가 각각 **1.1초**, **1.8초**로 늘려 총 **6.5초**로 설정했다. 회수 대사는2.5–3.6초, 단서 대사는3.6–5.4초, 순찰기는5.4초 등장해6.0초 정지하고6.5초 조작으로 이어진다. 놓친 자막은 큐에 쌓지 않는다.

실제720높이16:9/20:9 캡처에서 짧은 한국어 두 문장을 읽고, 접점·봉투·차양을 가리지 않는 배치와 줄 넘침을 확인했다. [회수 대사](../../evidence/CODE-096/intro-integrated/06-recovery-line-16x9.png), [단서 대사](../../evidence/CODE-096/intro-integrated/07-destination-line-20x9.png), [해제 대기](../../evidence/CODE-096/intro-integrated/11-skip-wait-20x9.png)를 사용한다. 실제 Update 자동 재생도 실행했고 측정 시작부터 종점까지 약6.434초였다. 첫 프레임의 unscaled delta가 포함되므로 설정6.5초와 벽시계 측정 시작점은 완전히 같지 않다. 사람 대상 읽기 시간/사용성 시험이나 사용자 최종 승인을 얻었다는 뜻은 아니다.

기존 금속 패널/버튼을 재사용하고 도입 중 전투 HUD·조작을 숨겼다. 새 목표 상자를 만들지 않고 기존 목표/안내에 ‘파란 차양의 제빵소로 가기’와 ‘길을 막는 회수 순찰기 제압’을 넣는다. 루트 좌표로 변환한 Screen.safeArea와1080높이 기준 좌우64/상하44 여백 중 큰 값을 적용한다. 스킵 목표 hit 크기는244×88이며 기존 Button의 최소 높이도 유지한다. 자막/대기 안내는 picking Ignore다. 패널의 현재 실제 파일은256×96이므로 원본 비율에 맞춰 슬라이스를 계산한다.

## 실제 검증

Unity6000.4.7f1, 별도 `evidence/CODE-096/Huntbound`의 숨김 batch/D3D11·worker2에서 실행했다. 실제 Hunt 씬과 타이틀 진입, 기존 제품 세션/저장 브리지를 사용했고 모든 프로필·성장·중앙 저장은 해당 evidence 아래 전용 파일로 주입했다. 실제 사용자 저장을 출정·지급 대상으로 쓰지 않았다.

| 실행 | 결과와 근거 |
| --- | --- |
| 최신 결합본 도입 경계 | **182 PASS / 14 PNG**, [intro-integrated](../../evidence/CODE-096/intro-integrated/result.txt). 정상,9시점 스킵, 실제 Skip Button hit test 및 PointerDown/Up, 복수 포인터 유지·부분/최종 해제, 새 공격1회, 중복 완료, 재시작 생략, 앱 복귀, 폐기 뒤 호출, 큰 프레임 점프 |
| 실제 Update 자동 재생 | **21 PASS / 3 PNG**, [realtime](../../evidence/CODE-096/realtime/result.txt). 수동 Tick 없이 실제 unscaled 시간으로 진행하고 전투 시간/HP/가드/보관함/성장 기록 정지와 정상 종점 확인 |
| 원본 한 컷 누락 | **8 PASS / 1 PNG**, [missing-frame](../../evidence/CODE-096/missing-frame/result.txt). 검증 복제본에서만02-latched 경로를 없는 리소스로 바꿔 즉시 종점/기본 렘·입력 반환 확인 |
| 도입 데이터 누락 | **8 PASS / 1 PNG**, [missing-data](../../evidence/CODE-096/missing-data/result.txt). 검증 복제본에서만 Sequence.json을 제외하고 기존 첫 배달 진행/새 공격 가능 확인. 테스트 뒤 복원 |
| 최신 결합본 첫 배달 회귀 | **251 PASS / 24 PNG**, [product-integrated](../../evidence/CODE-096/product-integrated/result.json). 실제3방·보스·첫 지급 장비1/부품4·장착·부품3 정비·다음 출정 HP피해12→15·가드12·흡수/재발송24·재완료 중복 지급0 |
| 별도 프로세스 저장 재독해 | 종료0, [readback-integrated.log](../../evidence/CODE-096/readback-integrated.log). 장비1·부품1·손+1·완료2·정비 거래1, 읽기 전후 저장 파일 동일 |

집계 **470 PASS / 43 PNG / 6개 Unity 실행 종료0**. 재시도 및 이전 성공 실행은 이 수에 중복 합산하지 않았다. [verification-summary.json](../../evidence/CODE-096/verification-summary.json)에 소유 파일 해시, PNG 원본 일치, 보호 파일/동시 변경과 검증본 대조를 기록했다. 정상/스킵 종점 캡처는 바이트 해시까지 같다.

경계·회귀 검사는 합성 UI 포인터와 제어한 모델 시간 입력을 사용한다. 여러 포인터는 서로 다른 ID를 가진 합성 Unity 이벤트다. 회귀 하네스는 진입 뒤 제품의 도입 종료 함수를 호출해 스킵 종점으로 합류한 후 전투를 검사한다. 실제 Skip Button의 활성화는 별도 도입 경계 검사에서 확인했다. 기존 View 기반 Play 하네스도 전투 입력 전에 도입 완료/스킵을 기다려야 한다. 자동 정상 재생은 별도로 실제 Update/시간을 사용했다. 모바일 물리 멀티터치·키 유지·실제 OS 중단 이벤트를 사람이 조작한 검증과 구분한다. Unity 시작 때 기존 Search 데이터베이스 ArgumentOutOfRangeException이 로그에 있어 Console 오류0으로 보고하지 않는다.

## 발견과 수정

1. 첫 UIDocument 생성 직후 루트 크기가0이면 스킵/대기 안내의 배치가 정해지지 않았다. GeometryChanged에 배치를 연결하고 검사도 ‘화면 포함’에 더해 유효 폭/높이를 확인하도록 보완했다. 초기 [intro-final](../../evidence/CODE-096/intro-final/)과 최종 캡처/geometry.txt가 근거다.
2. 전투 그림을 숨겨도 순찰기 HP 바가 먼저 떠 있었다. 도입 동안 기존 hitLayer도 숨기고 종점에서 돌려놓았다. 대사 여백·정렬·현재 패널 치수에 따른 슬라이스도 보정했다.
3. 실제 Skip Button에서 Up이 루트로 전달되지 않아 포인터0이 남고 조작이 풀리지 않았다. [intro-event-order.log](../../evidence/CODE-096/intro-event-order.log)의 ROOT DOWN / SKIP UP / 루트 UP 없음과 남은 포인터가 재현 근거다. 캡처된 이벤트가 캡처 대상으로 직접 전달되는 경계이므로 스킵·특수·조이스틱 각각에도 Up/Cancel/CaptureOut 처리를 등록했다. 최종 실제 스킵 Down에서는 시작하지 않고 Up 뒤 잠금 해제, 다른 손이 남으면 계속 대기하는 검사를 통과했다.
4. 초기 앱 복귀 검사 실패는 하네스가 복귀 뒤 전투를.01초 진행한 후 ‘시간0’을 기대한 검증 오류였다. [intro-initial/failure.txt](../../evidence/CODE-096/intro-initial/failure.txt)를 보존하고 복귀 직후 상태를 검사하도록 고쳤다. 합성 PointerUp의 pressedButtons도 해제 상태로 명시했지만 실제 캡처 이벤트 문제는 위3번 수정까지 별도 재현·해결했다.

## 기존 작업 보존과 통합 요청

작업 중 다른 담당이 FirstRoom의 range1.2→1.5, DeliveryViewSealChallenge의 C 환경 연결, SealGamePreview/Catalog를 변경했다. 이를 되돌리거나 직접 수정하지 않았다. 마지막에는 해당 최신 자산/코드를 검증 복제본에 다시 받아 도입182검사와 실제 첫 배달251검사·저장 재독해를 실행했다. 누락 리소스16검사는 앞선 range1.2 복제본의 동일 도입 코드에서 수행한 것으로 구분한다.

승인된 speedScale.8 / 걷기400ms / 이동속도3은 유지한다. FirstRoom/LemMotion·전투 프레임·HuntView·씬·성장 writer는 이 작업이 수정하지 않았다. 공유 DeliveryView의 C 관련 훅도 바꾸지 않았다. C 신규 환경의 실제 플레이 검수는 해당 담당의 범위이며 이번 첫 배달 검사로 대신하지 않는다.

통합 담당은 카드 조건 검토 후 통합 대기로 전환하고 GAME/TASKS에 연결을 반영해 달라. 별도 수동 씬 연결 없이 OpenBakeryTutorial의 기존 첫 방 진입에서 도입 설정을 읽는다. 필요하면 Sequence.json에서 시간만 조정한다. 공유 에디터를 조작하거나 APK를 생성할 필요는 없었다.

## 남은 한계와 다음 우선순위

다음 우선순위는 모바일 실기기의 가로 양방향 safeArea, 물리 멀티터치/키 유지, 실제 앱 중단·복귀 및 두 대사 읽기 편안함을 통합 담당이 확인하는 것이다. 원화는 키포즈 유지이며06→기본 자세에서 봉투를 다시 꽂는 중간 동작은 없다는 ART-066의 한계가 그대로 남는다. 새 원화가 필요한지 여부는 이 전환의 사용자 관찰로 판단한다. 음성 생성/청취, 실제 Android 플레이·APK 빌드는 미실행이다. 자동화는 PAUSED 상태를 유지했다.

AI가 코드·데이터·검증·배치·시간 조정과 이 인계를 작성했다. 사용자 확정 사항은 자루 회수 도입 방향, 기존 속도 설정 유지 및 배정 범위다. 6.5초와 UI 세부값은 AI의 제작 선택이며 사용자의 판단 이유나 승인으로 꾸며 쓰지 않았다. 작업 시작/인계 때 AI_VERIFICATION_GUIDE를 확인했다.
