# CODE-049 출구 라벨·흡수 버튼 겹침의 결합 검증

## 결과

2026-11-19 KST, 코딩대화 Codex. 기준은 `D:/StealTheMove`, `develop` / `587bd3eccf48a95ee826664cc9880160c06860ba` 위 기존 변경이다. [CODE-049 카드](../tasks/CODE-049.md)의 요청 상태는 **통합 대기**다.

**보고된 겹침은 이전 검증 하네스의 View 갱신 중단 상태에서 재현됐고, 정상 Update를 사용하는 동일 원본에서는 재현되지 않았다.** 따라서 조건부 수정 대상인 `DeliveryViewWarehouse.cs`를 변경하지 않았다. USS·환경·HUD 아이콘·공유 씬과 다른 작업 문서도 수정하지 않았다. 이번 변경은 이 인계서와 `evidence/CODE-049/`뿐이다. 제품 코드를 수정해 해결한 것으로 보고하지 않는다.

## 원인 분리

아트가 지적한 [CODE-048 흡수20:9](../../evidence/CODE-048/combat-play/absorbed-patrol-20x9.png)를 직접 열고 기존 `GatherDoorLabelObstacles`·`PositionWarehouseDoorLabel`을 읽었다. 기존 회피 대상에 행동 그룹이 이미 포함돼 있었다. 초기 가설인 '특수 버튼이 부모 사각형 밖으로 돌출'은 측정에서 기각했다.

CODE-048 검사 사본은 `view.enabled=false`로 자동 Update를 멈추고 수동 모델 Step/Render를 사용했다. 그 사본의 `Resize`는 새 RenderTexture를 지정한 직후, UI Toolkit 패널이 이전 크기인 시점에 Render했다. 이후 패널은 새 화면비로 정착하지만 다음 수동 Render 전까지 라벨 위치가 다시 계산되지 않았다. 이전 캡처에서 이 상태를 실제 게임 결함 여부와 분리하지 못한 부분을 이번 검증으로 보완한다.

동일 소스에서 다음 세 조건을 실행했다.

1. **기존 캡처 그대로:** CODE-048 사본의 이름/경로만 옮기고 캡처마다 실제 사각형 로그를 추가했다. 실제 순찰기 접근·흡수·재발송·제압을 유지했다. [재현 캡처](../../evidence/CODE-049/frozen-repro/absorbed-patrol-20x9.png), `frozen-repro.log`에서 흡수20:9의 라벨/특수 버튼 교집합을 확인했다.
2. **정상 View Update:** `view.enabled=true`, `Time.timeScale=0`으로 실제 Unity Update/레이아웃 갱신은 유지하고, 동일한 합성 방향·전투 입력/모델 Step을 보냈다. 캡처는 화면비 변경 뒤10프레임 후에 사각형을 측정하며, 측정 함수는 Render를 호출하지 않는다. 두 화면비의 실제 적 접근·흡수·재발송·제압·출구95% 접근·다음 문 전환에서 라벨과 개별 특수/공격/회피 버튼 **51쌍 모두 교집합0**이었다.
3. **표현 갱신만 추가한 대조:** 기존처럼 View를 끈 채 유지하고, 20:9 패널 정착 후 흡수 캡처 전에 `view.Render()`를 한 번만 호출했다. 모델 Tick·HP·위치·전투/USS/라벨 알고리즘은 바꾸지 않았다. [단일 Render 대조](../../evidence/CODE-049/frozen-single-refresh/absorbed-patrol-20x9.png)에서 같은 겹침이 사라졌다. `frozen-single-refresh.log`에 표현 갱신 시점과 실제 사각형을 남겼다.

흡수20:9의 UI 패널 좌표는 아래와 같다. PNG 픽셀 좌표와 패널 배율을 혼동하지 않는다.

| 조건 | 라벨 `(x,y,w,h)` | 특수 버튼 `(x,y,w,h)` | 교집합 |
|---|---|---|---|
| View 정지·이전 캡처 방식 | `(1111.2,384,156.8,27.2)` | `(1136,378.4,116,116)` | 있음 |
| 정착 후 Render1회 | `(1106.4,304.4,161.6,28)` | 동일 | 없음 |
| 정상 Update | 위의 정상 위치와 일치 | 동일 | 없음 |

행동 그룹은 `(910.4,376,341.6,176)`이며 특수 버튼을 포함한다. 같은 코드의 부모 장애물 회피가 정상 Update에서 작동하므로 개별 버튼을 중복 장애물로 추가하거나 위치/간격 상수를 바꾸지 않았다.

## 실제 실행 결과

Unity6000.4.7f1, `evidence/CODE-049/Huntbound` 격리 프로젝트에서 실행했다. CODE-048 최종 코드/에셋27항목과 UX-017 최종8항목의 검증 해시를 대조해 **35항목 일치**를 `source-contracts.json`에 저장했다. USS뿐 아니라 최종 HUD PNG/meta도 포함한다. 시작 시점의 View3파일·USS4파일·환경22파일은 종료 시점에도 **29파일 모두 불변**이다(`basis-files.json`, `root-unchanged.json`). 창고 View 해시는 `02D5B2736E300469D7D49BE743591551F99787CA0147DC9A155CA2ED90D79CE6`으로 유지됐다.

| 실행 | 결과 | 증거 (`evidence/CODE-049/`) |
|---|---|---|
| 원래 CODE-048 캡처 조건 재현 | 전투178 PASS, 보고된 흡수 장면 포함 겹침3건 확인, exit0 | `Code049FrozenPlay.cs`, `frozen-repro.log`, `frozen-repro/` |
| 동일 상세 검사의 frozen 모드 | 68 PASS, 사각형51쌍 중 교집합4건·버튼 돌출0, exit0 | `frozen-measured.log`, `frozen-measured/rectangles.jsonl` |
| 동일 상세 검사의 live 모드 | 119 PASS, 사각형51쌍 중 교집합0·버튼 돌출0, exit0 | `live-measured.log`, `live-measured/rectangles.jsonl` |
| frozen 모드의 흡수 장면에 정착 후 Render1회 | 전투178 PASS, 해당 흡수20:9 교집합0, exit0 | `Code049FrozenRepairPlay.cs`, `frozen-single-refresh.log` |
| 기존 창고 경로·전투·보급·재출정·문·귀환 | 162 PASS, exit0 | `warehouse-original.log`, `warehouse-original/` |

정상 Update119건+기존 창고162건=**281건**이다. 원인 분리용 반복 실행을 합산해 제품 수정의 회귀 수치로 부풀리지 않는다. 상세 표본/조건별 집계는 `rectangle-summary.json`이다. frozen 상세 검사4건은 추가 출구 접근/화면비 시점을 포함하므로 기존 사본3건과 표본 집합이 다르다.

`Code049DoorLabelPlay.Run`에 `CODE049_MODE=frozen/live`, `CODE049_EXPECT=before/after`와 작업 내부 `DELIVERY_PLAY_EVIDENCE`를 지정한다. `after`는 제품 코드 변경 후라는 뜻이 아니라 정상 갱신에서 비중첩을 강제 검사하는 모드명이다. 실행은 `-batchmode -force-d3d11 -projectPath <격리본> -executeMethod <검사>.Run -logFile <작업 내부 로그>`이며 Play 자체 종료를 사용했다. 각 실행은 전용 테스트 프로필을 생성하고 해금은 명시적인 모델 fixture다. 공유 에디터는 조작하지 않았다.

## 화면 확인·남은 범위·통합 제안

직접 연 [정상 흡수20:9](../../evidence/CODE-049/live-measured/absorb-20x9-liveUpdate.png)에서는 출구 라벨이 흡수 버튼 위쪽으로 이동해 분리된다. [정상 출구 접근20:9](../../evidence/CODE-049/live-measured/exit-approach-20x9-liveUpdate.png)에서는 라벨이 출구 표식 가까이에 있고 버튼과 떨어져 있다. 실제 전투와 문 이동은 모델 입력으로 검증했으며 사람의 물리 입력 완주로 표현하지 않는다.

- 정상 출구 접근에서 라벨이 렘 하단 일부에 겹치고, 이동에 따라 작업등/수레 일부가 HUD 뒤나 화면 밖에 가리는 상태는 남는다. 이번 결과를 배우·환경의 모든 가림0으로 확대하지 않는다. CODE-049의 라벨/행동 버튼 문제와 구분해 다음 배치/UX 검토에 전달한다.
- 실제 Android·물리 멀티터치·컷아웃·실시간 화면비 변경의 최초 프레임·다른 프레임율/기기 성능은 미검증이다. Unity Search 초기화의 기존 `ArgumentOutOfRangeException` 진단이 있어 콘솔 무오류라고 보고하지 않는다. APK·자동화 설정은 수행하지 않았다.
- 통합은 CODE-048의 '출구/HUD 가림 대기'를 **정상 Update에서 미재현·기존 캡처 갱신 조건 확인**으로 판정할 수 있다. 예전 겹침 PNG를 제품 수정 전 버그 재현으로 계속 인용하지 않고 이 대조 결과와 함께 제시한다. 해당 공용 문서는 직접 변경하지 않았다.
- 후속 Play 캡처에서는 실제 View Update를 유지하거나, 수동 검증일 경우 패널 레이아웃이 정착한 뒤 Render하고 다음 UI 프레임에서 촬영한다. 화면비 변경 직후 한 번의 Render만으로 정착 후 배치를 검증했다고 판정하지 않는다. 새 실제 제품 재현이 들어오면 그 조건에서만 소유 파일을 수정한다.

사용자/통합은 재현 우선·조건부 최소 수정·단독 범위를 지정했다. AI가 원인 가설과 대조 검사·측정·이미지 확인·인계를 작성했으며 사용자의 말하지 않은 판단 이유는 추측하지 않았다. 역할 지침과 AI_VERIFICATION_GUIDE를 작업 전후 확인했다.
