# CODE-031 창고 감독기 · 돌진과 원형 충격파

## 결과

2026-11-18 KST, 코딩 담당 Codex(모델명 미확인). `D:/StealTheMove`, `develop`, 기준 `587bd3e` 위 기존 변경을 보존했다. [작업 카드](../tasks/CODE-031.md), CODE-030·DES-051 전투안·ART-051, GAME/TASKS, 코딩/RPG/AI 검증 지침을 읽었다. **구현·격리 검증을 마쳐 통합 대기를 요청하고 파일을 반환한다.** 공유 씬·원본 아트·HuntView·GAME/TASKS·자동화는 수정하지 않았다. AI가 소스 임포트·구현·검사·실행·캡처 검토를 수행했으며 사용자 외형 승인·직접 플레이 판단으로 기록하지 않는다.

감독기 원본을 끝방에만 연결했다. **HP120·가드48, 빨강 단발 충격파→회수→보라 돌진→회수**를 데이터로 실행한다. 일반/흡수재발송 두 공략에서 실제 제압과 출정 완료를 확인했다. 기존 잡몹은 순찰기, 첫 배달도 기존 데이터/그림을 유지한다.

## 변경 파일

| 파일(Huntbound/Assets 기준) | 변경 |
| --- | --- |
| `Scripts/Delivery/DeliveryAttack.cs`, `DeliveryConfig.cs` | 공격 radius와 pulse 종류 추가. pulse는 유효 반경·시각과 흡수불가/재발송 없음 조건을 검사한다. dash의 기존 검증과 first-room 정의는 유지. |
| `Scripts/Delivery/DeliveryRun.cs` | 예고 때 충격파 중심 고정, 발동 경계 단발 피해·피격 소비, 회피/범위 밖 무피해. 이동 돌진 계산과 분리하고 pulse를 흡수 후보에서 제외. 같은 경계 시각 입력은 기존 회피 우선 처리 후 피해 확정. |
| `Scripts/Delivery/DeliverySupervisorConfig.cs` + `.meta` | 별도 감독기 데이터 로드/검증·사본 적용. 기존 설정을 덮어쓰지 않고 보스 전투 인스턴스에만 공격 목록/패턴/스프라이트/표시 설정을 적용. |
| `Scripts/Delivery/DeliveryRegionBattle.cs`, `DeliveryWarehouseSession.cs` | 보스 프로필 선택 연결. 보스HP/가드는 지역 정의의120/48을 그대로 사용. 일반 방은 기존 순찰기 패턴 유지. |
| `Scripts/Delivery/DeliveryView.cs`, `DeliveryViewWarehouse.cs` | 전투 인스턴스의 Sprite/크기/그림자/표식 높이 적용. pulse의 실제 고정 중심·반경으로 빨간 원 경계/사선을 생성하고 HUD에 감독기HP/가드·패턴 안내 표시. |
| `Resources/Delivery/WarehouseSupervisor.json` + `.meta` | 감독기 프로필·패턴·표시 데이터. |
| `Resources/Delivery/WarehouseEncounters.json` | 잡몹은 임시 순찰기이며 원거리 미연결이라는 안내로 갱신. 끝방은 감독기 전용 안내를 읽는다. |
| `Resources/Delivery/Art/warehouse-supervisor-idle.png` + 새 `.meta` | ART-051 원본을 가공 없이 복사, Single Sprite·PPU100·개별 지상 피벗·mipmap off·uncompressed 임포트. |
| `Editor/Delivery/DeliveryBossVerify.cs` + `.meta`, `DeliveryBossPlayVerify.cs` + `.meta` | 신규 규칙70·실제 보스 Play42검사. 독립 하위 코딩 담당의 초안을 부모가 임포트/안정 프레임 투영/실제 원 안 회피 검사로 보완했다. |
| `Editor/Delivery/DeliveryWarehousePlayVerify.cs` | 이전 CODE-030 전용 경로 검사 대신 현재 격리 프로젝트의 작업 폴더 아래에 명시한 DELIVERY_PLAY_EVIDENCE만 허용. 현재 카드의 지역 회귀 실행을 지원. |

기존 meta와 FirstRoom JSON/USS·기존 순찰기/표식 PNG는 유지했다. [수정 전 파일](../../evidence/CODE-031/before/), [원본/검증본 해시19건](../../evidence/CODE-031/verified-files.json).

## 데이터와 실제 처리

- `supervisor-pulse`: **빨강·흡수불가**, 예고0.90초, 반경2.0, 피해18. 예고 시작의 지면 중심을 고정하며 발동 순간 한 번 판정한다. 활성 표시0.05초 후 회수1.10초. 원 안의 기존 회피는 피해를 막고, 원 밖으로 나가도 피해가 없다. 특수 실패는 해당 실행을 취소하거나 봉투를 만들지 않는다.
- `supervisor-dash`: **보라·흡수 가능**, 예고1.10초, 이동0.50초·거리5·폭 반경0.4·피해18. 기존 최초 접촉190ms 창을 사용하고 성공하면 해당 돌진1건만 취소한다. 재발송은 기존 patrol-dash(24피해/24가드)를 한 번 소비한다. 실패 재시도0ms·180ms 다른 공격 보호·420ms 착지/해제 규칙은 유지한다.
- 가드는 기존 우선 차감이다. 기본4회로48→0, 그 뒤 기본10회로HP120을 제거한다. 재발송1회로48→24, 기본2회로0이다. 가드 파괴 타격에 HP를 동시에 깎지 않는다. 전투안의 추가 가드 파괴 경직은 이번에 새 규칙으로 넣지 않았다.
- 원형 표시와 피해는 **같은 실행 스냅샷의 center/radius**를 사용한다. 원 밖 투명·안쪽 빨강 사선·외곽 경계를 표시하고 기존 danger 아이콘을 해당 실행 ID로 연결한다. 충격파에는 선정 봉투/꺾쇠를 주지 않는다. 경고를 따라 중심을 계속 움직이거나 발동 피해를 매 프레임 반복하지 않는다.

ART-051 PNG는1024×1024, 피벗 `(0.5,0.1015625)`, PPU100, scale0.3이다. 원본과 리소스 SHA-256은 **363d7f384eb7854ca943b6c5f069216ae76c56d66cce0275bd18164827a7bcaa**로 일치한다. [해시 기록](../../evidence/CODE-031/boss-art-sha256.txt). 대기1장을 이동시켜 돌진을 표현하며 전용 공격/피격/제압 애니메이션을 제작한 것은 아니다.

## 실제 검증

Unity **6000.4.7f1**, 격리 `evidence/CODE-031/Huntbound`. 최신 Assets/Packages/ProjectSettings를 복사하고 CODE-030 PackageCache만 재사용해 새 Library로 임포트했다. 공유 Unity는 조작하지 않았다. 모든 Play 프로세스의 DELIVERY_PLAY_EVIDENCE를 **CODE-031**의 `boss/`, `warehouse/`, `first-delivery/`로 명시했다. 이전 작업 캡처는 저장 대상으로 쓰지 않았다.

| 실행 | 실제 결과 |
| --- | --- |
| `-batchmode -nographics -quit -executeMethod SupervisorRegression.Run` | 종료0, **548 PASS = 기존478 + 감독기70**. wrapper는 격리 프로젝트에만 있다. [rules.log](../../evidence/CODE-031/rules.log) |
| `-batchmode -force-d3d11 -executeMethod DeliveryBossPlayVerify.Run` | 종료0, **DELIVERY BOSS PLAY42 PASS**. [boss-play.log](../../evidence/CODE-031/boss-play.log) |
| 기존 `DeliveryWarehousePlayVerify.Run` | 종료0, **162 PASS**. 양 갈래·보급·방문/제압·문 이동·미니맵·감독기 제압 후 완료와 별도 피격패배→입구 새 출정 회귀. [warehouse-play.log](../../evidence/CODE-031/warehouse-play.log) |
| 기존 `DeliveryPlayVerify.Run` | 종료0, **112 PASS**. 첫 배달·가로2단·최신 순찰기/표식·합성 화면 포인터 흡수/해제/재발송·완료/귀환 회귀. [first-delivery-play.log](../../evidence/CODE-031/first-delivery-play.log) |

규칙70건은 중심 거리1.999/2/2.001(반경2), 예고 직전/발동, 고정 중심, 회피 경계, 특수 거절, 큰 delta 단발, 실제 패턴 교대와 두 가드 공략을 검사했다. 가드 단위 검사는 정지 표적 fixture이며 실제 공략 비교와 구분한다.

보스 Play는 **실제 하부 경로를 두 번 이동**해 HP100·보스120/48·빈 보관·같은 도착 위치/초기 상태에서 비교했다. 실제 이동/입력/피해로 진행하며 HP·가드·보스 위치/패턴 시각을 직접 대입하지 않았다. 일반 경로는 보라 돌진 회피, 빨강 원 밖 이탈과 원 안 회피를 보인 뒤 흡수/재발송0으로 제압했다. 두 번째는 실제 돌진 흡수·착지/새 입력 재발송을 사용해 제압했다. 각각 별도 완료 버튼으로1회 완료하고 보상은 지급하지 않는다.

최종 Fight 루프 집계 로그: 일반 공략 기본 입력시도16·회피2·흡수0/발송0·HP100, 재발송 공략 기본 입력시도10·흡수2/발송2·HP100. 루프 밖의 시연 회피 입력은 이 회피 횟수에 합산되지 않았다. 기록된 전투시간15.970/10.355초에는 일반 경로의 시연 대기·추가 회피 단계가 포함돼 있어 속도/난도 우위 수치로 해석하지 않는다. 두 경로의 실제 완료와 한 통 단위 소비를 확인한 근거다. [검사 상세](../../evidence/CODE-031/tests-notes.txt)

직접 연 이미지: [빨강 원16:9](../../evidence/CODE-031/boss/red-pulse-warning-16x9.png), [빨강 원20:9](../../evidence/CODE-031/boss/red-pulse-warning-20x9.png), [원 안 회피·무피해](../../evidence/CODE-031/boss/red-pulse-dodged.png), [보라 돌진/꺾쇠](../../evidence/CODE-031/boss/purple-supervisor-dash.png). 실제 원 지름4/고정 지면 중심, 원본 Sprite/피벗/PPU와 위험 아이콘의 실행 ID도 Play에서 확인했다. 19파일의 원본/실행 복사본 해시 일치 및 diff 공백 검사 통과.

## 검수 도구 수정과 한계

- View Update를 멈춘 검수 fixture에서16:9→20:9 직후 표식이 이전 UI 좌표에 남은 캡처를 발견했다. 카메라/패널이 안정된 프레임에서 Render를 재호출하고 다음 프레임에 캡처하도록 보완했다. 임포트/투영 검사도 추가했다. [수정 전](../../evidence/CODE-031/before-aspect/), [이전 로그](../../evidence/CODE-031/boss-before-aspect.log). 최종20:9 이미지는 위험 아이콘이 감독기 위에 위치한다. 실제 게임 Update가 멈춘 제품 버그로 확정하지 않는다.
- 기존 창고 검증기는 CODE-030 경로만 허용해 첫 CODE-031 회귀를 거절했다. 실행 작업 루트에서 검증 경로를 판별하고 환경 변수 명시를 필수로 바꿔, 이번 경로를 안전하게 허용했다. [거절 기록](../../evidence/CODE-031/warehouse-before-evidence-guard.log). 게임 플레이 실패가 아니다.
- 최종 Play 로그의 기존 UnityEditor.Search.SearchDatabase 초기화 예외1회는 게임 코드 스택이 아니다. 이후 모든 검사와 종료0을 확인했지만 콘솔 무오류로 보고하지 않는다. 최종 컴파일/검사 실패는 없다.

이 카드는 **감독기 첫 두 패턴과 화면 연결**이다. 전용 보스 애니메이션·원거리 봉인기·장애물/전용 방 아트·영구 정산은 미구현이다. 커다란 그림의 빈 공간을 통과 가능한 충돌 구멍으로 모델링하지 않았고 기존 지면 점/공격 geometry를 유지한다. 대기 그림/공격 사거리의 모든 시각 접촉 문제나 실제 기기 가독성까지 해결했다고 판정하지 않는다. 실제 손/멀티터치·Android·대상 빌드·수동 난도 검수는 미실행이며 APK 추출/배포는 수행하지 않았다.

다음 우선순위는 **통합의 실제 수동 보스 플레이와 그림/충격파/문·미니맵 가독성 확인**이다. 이후 원거리1종 또는 보스 키포즈 중 필요한 필수 작업을 별도 카드로 배정한다. 기존 첫 배달·창고 진입과 새 출정 회귀가 유지된 상태로 파일을 반환하며 GAME/TASKS 갱신과 최종 완료 판정은 통합 담당에게 요청한다.
