# CODE-050 출구 라벨의 렘 가림 개선

## 결과와 범위

2026-11-19 KST, 코딩대화 Codex. 기준은 `D:/StealTheMove`, `develop` / `587bd3eccf48a95ee826664cc9880160c06860ba` 위 기존 작업본이다. [CODE-050](../tasks/CODE-050.md)의 요청 상태는 **통합 대기**다.

**본선 입구·하역 통로·격자 입구의 두 화면비, 같은6개 문 접근 장면에서 라벨/렘 불투명 영역 교집합이6건→0건으로 줄었다.** 정상 Unity Update에서 확인했으며 CODE-049의 갱신 중단 캡처 문제와 구분한다.

제품 수정은 `Huntbound/Assets/Scripts/Delivery/DeliveryViewWarehouse.cs` 한 파일이다. 기존 `GatherDoorLabelObstacles()`에 렘의 현재 화면 사각형을 추가했다. 현재 Sprite 로컬 bounds의4꼭짓점을 실제 transform·좌우/상하 반전에 따라 변환한 뒤 기존 `ProjectSignal`로 투영한다. 투명 캔버스 여백까지 포함한 보수적 quad AABB를 보호하므로 제품에서 GPU 읽기·픽셀 스캔·에셋 임포트를 수행하지 않는다.

기존 USS의 문 라벨 gap과 안전 영역·가장 가까운 유효 후보 선택을 재사용했다. 새 간격 상수나 UI 데이터/공개 인터페이스를 추가하지 않았다. 판정·문 트리거·카메라·환경 위치·입력 로직은 바꾸지 않았다. 원래 meta/GUID는 유지했으며 변경 전 파일·패치는 `before/DeliveryViewWarehouse.cs`, `changes.patch`에 있다.

## 기준 고정과 병행 변경

UX-019가 `DeliveryView.cs`와 `FirstRoom.uss`를 병행 수정하므로 **CODE-049 검증 프로젝트의 View·USS·환경을 고정**해 before/after를 비교했다. `evidence/CODE-050/Huntbound`를 별도 생성했고, 변경 전 실행 후 제품 파일 하나만 교체했다. 고정 사본은 `basis/`, 전체 해시는 `parallel-basis.json`에 기록했다.

검증 기준 View는 `7AB698BCDFD1F7AF51825FE6ECD87A6A543819EF6C1E9B3C9843E788E6FB8B28`, FirstRoom.uss는 `101BD77B3846FED2ABF7B297C6A12CD91599FF7D9BBE8C7106EEF78D0E305F28`다. Warehouse.uss는 `5B19136DEC2D4DF7E774E62B7F2C72F5720752E427746A628DD20EA1DC120292`다.

인계 시 root의 View/FirstRoom.uss가 고정본과 달라진 것을 확인했다. **UX-019의 병행 변경을 되돌리거나 덮어쓰지 않았으며, 그 최신본과 결합한 실행 통과로 보고하지 않는다.** 현재 제품 창고 View와 실제 검사본의 해시 및 기존 meta 일치는 `verified-files.json`으로 확인했다.

## 문제 재현·수정·같은 조건 검증

1. CODE-049의 정상 Update 출구 접근 캡처와 UX-018 인계에서 렘 하단 가림을 직접 확인했다. 변경 전 별도 실행에서는 실제 방향 이동으로 문 중심의95% 지점까지 접근했다. 문 트리거 이전 위치를 유지하고 UI 레이아웃10프레임이 정착한 뒤16:9/20:9를 촬영했다.
2. 본선 안전 입구, 실제 두 순찰기 전투 제압 후 하역 통로 출구, 격자 안전 입구를 각각 측정했다. 제품 코드의 quad와 독립적으로 **테스트 전용 GPU 알파 복사**에서 alpha≥26/255 픽셀의 bbox를 계산·투영했다. 렘의 불투명 실루엣 사각형, 넓은 Renderer bounds, 작은 발 기준, 버튼·지도·안전 영역을 분리했다. 이미지 픽셀별 가림률이 아니라 불투명 픽셀을 포함하는 사각형 교집합이다.
3. 기존 장애물 목록은 HUD·지도·다른 라벨을 보호하지만 렘 자체가 빠져 있었다. 새 투영 사각형을 추가해 같은 회피 탐색이 렘 아래/옆의 유효 위치를 선택하도록 했다. Sprite 투명 여백 때문에 필요한 것보다 넓게 피하는 선택은 의도한 보수적 처리다.
4. 같은6장면의 플레이어 좌표와 문까지의 거리가 전후 일치한다. 변경 후 불투명 bbox·발 기준·행동 버튼·미니맵 교집합이 모두0이고 라벨이 안전 영역 안에 있다. `geometry-comparison.json`과 두 실행의 `player-label-rectangles.jsonl`에 원시 사각형·같은 위치 판정을 남겼다.

| 동일 접근 장면 | 변경 전 불투명 bbox 겹침 | 변경 후 |
|---|---|---|
| 본선 입구16:9 /20:9 | 2건 | 0건 |
| 하역 통로 제압 후16:9 /20:9 | 2건 | 0건 |
| 격자 입구16:9 /20:9 | 2건 | 0건 |

직접 연 [하역20:9 변경 전](../../evidence/CODE-050/player-before/melee-cleared-20x9.png) → [변경 후](../../evidence/CODE-050/player-after/melee-cleared-20x9.png), [변경 후 본선 입구16:9](../../evidence/CODE-050/player-after/main-entry-16x9.png)에서 렘 전신과 발이 라벨에서 분리되고, 라벨이 기존 문 표식 가까이에 남아 있는 것을 확인했다. 문은 실제로 통과해 원래 목적지로 이동했다.

## 실제 실행 결과

Unity6000.4.7f1의 격리 프로젝트에서 합성 방향/전투 명령과 실제 모델 이동·제압·문 전환을 사용했다. `view.enabled=true`와 timeScale0을 유지해 정상 Update/패널 레이아웃은 진행하고 모델 시간은 명시적으로 Step했다. 위치·HP·정렬 값을 강제로 바꾸지 않았다. 테스트별 새 프로필을 사용하며 해금은 helper의 모델 fixture다. 공유 에디터·씬·APK·자동화는 조작하지 않았다.

| 검사 | 결과 | 증거 (`evidence/CODE-050/`) |
|---|---|---|
| 수정 전 독립 불투명 bbox 재현 | 32 PASS,6표본 모두 겹침, 카메라2850표본, exit0 | `player-before.log`, `player-before/` |
| 수정 후 동일6표본·버튼/지도/안전 영역·실제 문 이동 | 38 PASS,6표본 겹침0, 카메라2850표본, exit0 | `player-after.log`, `player-after/`, `Code050PlayerLabelPlay.cs` |
| 정상 Update의 실제 보라 예고·흡수·재발송·제압·출구 접근·문 전환 | 119 PASS,51개 라벨/버튼 표본 교집합0, exit0 | `approach-after.log`, `approach-after/`, `Code050ApproachProbe.cs` |
| 기존 창고 경로·보급·재출정·문·귀환 | 162 PASS, exit0 | `warehouse-after.log`, `warehouse-after/` |
| 원본 보스 두 공략·예고·흡수/재발송 | 62 PASS, exit0 | `boss-after.log`, `boss-after/` |
| 봉인기 상부/선반/검수실 | 48 PASS, 카메라4713표본, exit0 | `sealer-after.log`, `sealer-after/` |

최종 Play **429건 통과**다. 변경 전32건·접근119건·창고162건은 중복 합산하지 않는다. 보조 접근 Probe의 최초 진단에서 viewport 정규화 좌표를 패널 사각형과 비교한 측정 오류를 발견해 단위를 환산했고 다시 실행했다. 초기 로그는 `approach-before-normalized-fixture.log`에 보존했다. 제품 오류나 독립 GPU bbox 검사의 결과로 혼동하지 않는다.

Play 실행은 `-batchmode -force-d3d11 -projectPath <이 작업 격리본> -executeMethod <검사>.Run -logFile <이 작업 로그>`이며 자체 종료한다. `DELIVERY_PLAY_EVIDENCE`는 CODE-050 내부 각 폴더, 전용 검사의 `CODE050_EXPECT`는 before/after다. Unity Search/라이선싱 초기 진단은 로그에 남아 있으므로 콘솔 무오류라고 주장하지 않는다. 새 규칙층 변경이 없어 별도 규칙590건을 재실행한 것으로 보고하지 않는다.

## 통합과 남은 한계

- 통합은 UX-019 최종 View·USS와 이 창고 View를 결합해 같은6개 접근 장면을 다시 확인한다. 제품 한 파일은 검증본과 동일하며 다른 담당의 병행 변경은 보존했다. GAME/TASKS 상태·완료 판정은 통합에 요청한다.
- 전체 Sprite quad의 여백만큼 라벨이 더 멀어질 수 있다. 모든 모션/회전/화면 크기나 장애물이 화면을 거의 채우는 경우의 배치까지 통과한 것은 아니다. 좌우 반전·현재 transform은 구현에 반영했지만 모든 애니메이션 프레임을 전수 검사하지 않았다.
- 이번 수정은 렘/라벨에 한정한다. 소품의 HUD 가림, 다른 배우/예고와 라벨 관계, 수직 아트의 그림체·카메라 가독성 승인은 별도다. 물리 키보드·터치·컷아웃·Android·성능은 미검증이다.

사용자/통합은 실제 가림 재현과 렘 투영 영역 추가·파일 소유권을 지정했다. AI가 최소 코드 변경·독립 측정·동일 위치 비교·이미지 확인·인계를 작성했다. 사용자가 말하지 않은 선택 이유는 추측하지 않았다. 코딩/RPG 지침과 AI_VERIFICATION_GUIDE를 작업 전후 확인했다.
