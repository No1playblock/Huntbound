# CODE-070 렘 걷기·2단 공격 격리 Unity 비교 인계

## 결과

- 아트제작 담당 AI, 2026-11-20 KST. 요청 상태: **검수 자료 통합 대기 / 아트 채택 판단 필요**.
- 실제 Unity6000.4.7f1 별도 프로세스에서 Play Mode를 실행했다. 최종 실행 PID45840, exit0. 검증 체크96개, 시점/변형 샘플202개를 저장했다. 이는96개 독립 사용자 테스트나 모바일 검수가 아니다.
- 제품의 DeliveryRun/DeliveryView를 복제해 같은60도 카메라·PPU100·scale0.3·1280×720에서 현행 프레임과 ART-062 걷기/dynamic-v2를 비교했다. 두 버전의 논리 위치·프레임·HP/가드·예약·회피 상태가 대조 지점에서 일치했다.
- **제품에 적용하지 않았다.** 제품 Resources/씬/설정/공유 에디터·작업표·APK·자동화 예약은 수정하지 않았다. 새 PNG와 meta는 evidence/CODE-070/Huntbound 복제본에만 임포트했다. v1 사용자 반려는 유지하며 이번 검수가 v2의 사용자 채택을 대신하지 않는다.

## 실제 경로와 산출물

| 경로 | 용도 |
|---|---|
| `evidence/CODE-070/Huntbound/` | 격리 Unity 프로젝트. 제품 스크립트/Delivery 리소스 스냅샷 및 후보 PNG/meta, 독립 Editor 하네스 |
| [result.json](../../evidence/CODE-070/result.json) | 최종 Play Mode 체크·샘플·검증 범위 |
| [validation.json](../../evidence/CODE-070/validation.json) | 두 버전 논리/카메라 대조, 파일 해시, 접점 및 크기 추정 |
| [runtime-trace.txt](../../evidence/CODE-070/runtime-trace.txt) · [unity-compare.log](../../evidence/CODE-070/unity-compare.log) | 실제 런타임 명중/입력 trace 및 Unity 로그 |
| [콤보 비교 GIF](../../evidence/CODE-070/previews/combo-comparison.gif) · [느린 비교](../../evidence/CODE-070/previews/combo-comparison-slow2x.gif) | 좌 현행 / 우 v2, Unity 월드 카메라 캡처를 같은 크기로 자른 비교 |
| [우향 걷기](../../evidence/CODE-070/previews/walk-right-comparison.gif) · [좌향 걷기](../../evidence/CODE-070/previews/walk-left-comparison.gif) | 현행 걷기와 ART-062 걷기의 실제 이동/위상 비교. slow2x 파일도 같은 폴더에 있음 |
| [자세·전환 비교판](../../evidence/CODE-070/previews/pose-and-transitions.png) · [걷기 위상 비교](../../evidence/CODE-070/previews/walk-phase-strip.png) | 직접 열어 확인한 시점별 비교 |
| [2타 외곽 접점 비교](../../evidence/CODE-070/previews/hit2-contact-summary.png) · [좌우 전체 접점판](../../evidence/CODE-070/previews/contact-left-right.png) | 노랑=봉 림 추정 / 청록=해당 높이의 현재 적 알파 표면 |
| [접점 CSV](../../evidence/CODE-070/contact-comparison.csv) · [발 실루엣 추적](../../evidence/CODE-070/walk-foot-proxies.json) | 이미지 기반 보조 측정. 물리 콜라이더 또는 지지발 리그 검증 아님 |
| `evidence/CODE-070/baseline/*.png`, `dynamic-v2/*.png` | 1280×720 원본 캡처. 최신 result.json의 scenario가 이번 최종 실행의 파일 목록 |

## 검수 조건과 범위

- `DeliveryView.Open`으로 실제 월드/리소스를 생성한 Play Mode다. `Time.timeScale=0`, `DeliveryView.Update`는 끄고 현재 `DeliveryRun.Tick`, `DeliveryView.Render`를 지정 시점에 직접 호출했다. 따라서 결정적 스텝 검수이며 실시간 조작 플레이나 물리 터치 시험이 아니다.
- 실제 등록된 Button.clickable의 clicked 콜백을 호출하고 `FlushInput`을 실행해 1타 시작과2타 예약을 검사했다. 터치 좌표·UI 패널 Pick·기기 입력 지연은 미실행이다.
- 카메라60도, 거리9, FOV48, 캐릭터/적scale0.3, 현재 스프라이트의 발 피벗(299,566)/Unity(.4671875,.115625), Bilinear를 유지했다. 신품 PNG는 원래 importer 설정을 복사하되 새 GUID로 별도 임포트했다.
- 모션 가독성 비교는 적 루트를3.0 떨어뜨려 비명중 상태로 재생했다. 접점 검사는 루트 간격1.0과 사거리 외곽1.19, 좌/우 방향에서 각각 실행했다. 논리 사거리1.2와 각도·피해/가드·이동 배율0.35·속도3은 변경하지 않았다. 적의 AI 다음 이벤트만1000초로 미뤄 고정 표적 fixture로 사용했다.
- 이미지는 ViewCamera의 RenderTexture 월드 렌더로, HUD/UI 합성이 없다. 실제 월드 그림·피격 점멸·접촉 효과는 포함한다. UI는 콜백 검사만 했으며 전체 모바일 화면 검수가 아니다.
- 콤보 원형은635ms에 회수한다. 비교 GIF는0~680ms 캡처와 마지막120ms 홀드를 포함해800ms 루프다. slow2x는 그2배다. APNG는 캡처 시점의 밀리초를 보존한다. 걷기는40ms 간격17샘플로, 일반 GIF40ms/slow2x80ms다. 비교 반복 끝의 바닥 위치 리셋은 녹화 반복이며 실제 이동 루프의 끊김으로 판정하지 않는다.

## 검증 결과와 판정

| 항목 | 실제 결과 | 판정/한계 |
|---|---|---|
| 1타 단독 | F5/130ms 타격 자세,430ms에Step0 회수 | 두 버전 일치 |
| 1→2 연계 | 100ms에 예약,240ms2타 시작,F4/335ms2타,635ms회수 | 두 버전 일치 |
| 논리 명중 | 거리1.0/1.19 좌우 모두130ms/335ms에 DamageHits1/2,가드24→12→0 | 실제 DeliveryRun 결과. HP피해는 가드가 소진되기 전 발생하지 않음 |
| 예약 경계 | 79ms 거절,80ms허용,중복거절,241ms거절 | 두 버전 일치.240ms 정밀 UI 동시입력 추가 검수는 별도 |
| 등록 버튼 콜백 | 최초 입력1타,100ms추가입력2타예약 | 물리 터치 아님 |
| 이동→공격 | 걷기 프레임이 해제되고1타를 표시 | 좌우 모두 확인 |
| 공격→회피→가드 | 공격/걷기 해제,회피 상태,지속시간 이후가드 | 현재 회피 표현은 가드 그림의 청록 틴트+이동이다. 새 회피 애니메이션을 제작/확인한 것이 아님 |
| 좌우 | 동일 발 피벗 기준 flipX,카메라/루트/프레임 대조 일치 | 전체 반전이므로 별도 해부학적 오른손 유지 좌향 원화 판정 아님 |
| 비율/역동성 | v2에서 앞발 디딤·등판이 보이는1타와 앞면이 돌아오는2타가 원래 모션보다 구분됨 | AI 정적 캡처 확인. 사용자의 그림 채택 판단 필요 |
| 접점 | 아래 수치와 캡처 참조 | 시각적 빈 거리 감소. 무조건 접촉감 통과로 판정하지 않음 |
| 접지 | 피벗/루트가 지면에 유지되고 걷기8→1 위상 반복과 공격 중 디딤을 캡처 | 지지발 월드 고정/미끄러짐 최종 판정 보류. 아래 한계 참조 |

### 봉 끝과 적 표면의 비교

봉 림은 ART-062의 수동 이미지 좌표±6px, 적 표면은 **현재 적 ID의 SpriteRenderer**와 해당 높이 PNG알파≥0.5의 가까운 가장자리를 사용했다. 이를 같은 카메라 화면에 투영했다. 양수는 빈 거리, 음수는 그림 겹침이며 충돌/압력/깊이를 뜻하지 않는다. 좌우는 측정 오차 범위에서 같았다.

| 루트 간격 | 현행1타 | 현행2타 | v2 1타 | v2 2타 |
|---|---:|---:|---:|---:|
| 1.00 | -10.7px | +45.6px | -35.3px | -33.1px |
| 1.19 | +4.8px | +61.1px | -19.8px | -17.5px |

- 기존2타는 논리 명중에도 봉이 반대쪽에 있어 빈 거리가 남는다. v2는 오른쪽 접점에서 되치기를 시작해 그 빈 거리가 없어졌지만, 근거리에서는 봉이 적 그림 안쪽에 깊이 들어간다.
- 실제 캡처에서 적의 흰 피격 점멸과 같은 깊이 렌더 순서 때문에 v2 소인봉 일부가 적 그림에 가려진다. 모션 궤적 개선과 별개로 접촉 FX/그리기 순서·명중 순간 가독성은 재검토가 필요하다. 이 작업은 FX/정렬/논리 사거리를 바꾸지 않았다.
- 실제1280×720에서 불투명 높이 투영 추정은 현행 가드102.5px/걷기F1 104.7px, v2 가드101.1px/ART-062 걷기F1 104.0px다. 걷기→가드의 약3px 높이 차이가 남으며 얼굴 비율·선화 결합도 사용자가 확인해야 한다. 이는 공통 빌보드 면의 투영 계산이지 리그/체적 측정이 아니다.
- 걷기 왼쪽 부츠 실루엣 추적34개를 남겼지만 교차 시 해부학적 발 ID와 지지/스윙 상태를 보장하지 않는다. 따라서 proxy 월드좌표 변화만으로 발 미끄러짐 통과/실패를 정량 확정하지 않았다. 속도3에서640ms 한 주기의 루트 이동은1.92유닛이며 이 속도와 디딤의 대응을 사용자 비교 GIF로 확인한 뒤, 필요하면 아트/위상 조율을 별도 배정해야 한다.

## 하네스 수정과 실패 기록

- 샌드박스 실행은 라이선스 초기화의 WMI 장치 정보 접근 거부로 중단됐다. `attempt-sandbox-license.log` 보존 후 승인된 권한 제한 밖 실행으로 격리 프로젝트를 재실행했다. 공유 Unity 인스턴스는 선택/종료/수정하지 않았다.
- 첫 체크는 1타 명중을2타 전용 ContactHits 개수로 잘못 판정했다. DamageHits/실제 가드 감소로 바꿨다. 일반 ClickEvent 합성도 실제 clickable 콜백과 달라 작동하지 않아 프로젝트 기존 검수 방식처럼 등록 콜백을 직접 호출했다. `attempt-harness-*.json/log/txt`에 실패 보존. 게임 명중/입력 버그를 고친 것이 아니다.
- 즉시 반복 재시작 시 Unity의 지연 Destroy 때문에 이전 적 그림이 프레임 끝까지 남아 이름 검색과 캡처에 섞였다. 현재 적 ID의 프레젠테이션을 조회하고 이전 fixture의 렌더러만 즉시 정리했다. `attempt-stale-fixture-*`의 수치는 폐기하며 최신 result/validation만 사용한다.
- 캡처용 Texture2D를 매번 만들고 지연 파괴하던 실행은 PNG 인코딩 중 OutOfMemoryException 및 종료 crash가 났다. 단일 readback 텍스처 재사용과 주기적 GC로 바꾼 최종 실행은 exit0이다. `attempt-memory-*` 및 temp/Unity/Editor/Crashes에 당시 기록 보존. 중단된 세션의 파일을 삭제하지 않았다.

## 원본 보존과 재현

- 복제 준비 시 제품419파일의 해시를 기록했다. 최종적으로 모션 PNG29장과meta29개, 핵심 DeliveryRun/Config/View 및 FirstRoom.json의 해시는 일치했다.
- 스냅샷 뒤 본 작업 범위 밖 UI/성장/튜토리얼 파일 변경이 감지됐으며 목록은 validation.json의 product_changes_since_snapshot에 있다. 이 작업에서 해당 파일을 수정하거나 이전 상태로 복원하지 않았다. 이번 비교는 보존된 복제 시점 기준이다.
- 재실행: `evidence/CODE-070/Run-Isolated.ps1` 실행 → Unity 프로세스 종료 및 result.json 확인 → Python3.14/Pillow로 `evidence/CODE-070/package_comparison.py` 실행. 준비 스냅샷을 보존하려면 **prepare.py를 다시 실행하지 않는다**. 실행은 장치 정보/라이선스 접근이 가능한 환경이 필요하다.
- `Run-Isolated.ps1`은 WindowStyle Hidden인 별도 배치 Unity를 실행하고 종료를 기다리는 일회성 명령이다. OS 예약·상주 루프·반복 자동화를 만들지 않았다. 실행 경로는 evidence/CODE-070/Huntbound뿐이다.

## 통합 담당에게 전달할 다음 우선순위

1. 이 비교 GIF로 v2 체형/회전의 사용자 판단을 받고 제품 교체 여부를 결정한다. 이번 자료는 검수 후보이며 제품 적용 승인이 아니다.
2. v2 명중 순간의 무기 가림·접촉 FX와 걷기/가드 체형 조화를 ART-062 후속 범위로 배정한다. 논리 사거리/이동을 임의로 보정하지 않는다.
3. 지지발을 구분한 실제 속도 걷기 접지, 동적 적·다중 적·경계/사선 조준·물리 모바일 입력은 남은 검수다. 공유 에디터 및 제품 적용/플랫폼 빌드는 통합 담당의 별도 작업이다.
