# CODE-034 보급의 실제 회복량 표시

## 결과와 반환

- 2026-11-18 KST, 코딩대화 Codex. 기준은 `D:/StealTheMove`, `develop` / `587bd3eccf48a95ee826664cc9880160c06860ba` 위 기존 작업본이다. [작업 카드](../tasks/CODE-034.md)와 [실제 회복 표시 계약](DES-051-upgrade.md#최신-검토--보급-화면의-실제-회복량-안내), 성장 인계·코딩/RPG UI/UX·AI 검증 지침을 적용했다. 요청 상태는 **통합 대기**다.
- **수정한 아래 다섯 파일의 작성권을 통합에 반환한다. 활성 런타임 편집은 없다.** CODE-033 전투 안내·잠금 색/기호, 기존 회복 비율·소수 버림·최대HP 상한·1회 사용/새 출정 초기화·문/전투 규칙을 유지했다. GAME/TASKS·공유 씬·아트 원본·공유 Editor는 변경하거나 조작하지 않았다.

## 문제·산식·실제 변경

기존 보급은 정적인 `최대 HP 30%` 버튼만 표시하고 실제 거래의 `out healed`를 버렸다. 사용 전 실제 회복량·회복 후HP, 사용 후 확정 회복량과 불가 이유가 없었다. 수정 전 격리 창고162 PASS·종료0 후 [기존 보급 화면20:9](../../evidence/CODE-034/before-warehouse/supply-used-20x9.png)를 직접 열어 확인했다. [수정 전 로그](../../evidence/CODE-034/before-warehouse.log). HP/소비 계산 오류를 발견한 것으로 보고하지 않는다.

지역 관리자의 기존 계산은 `기준량 = decimal.Floor(MaxHealth * (decimal)supplyFraction)`, `실제 회복 = Min(MaxHealth - Health, 기준량)`이다. 현재 데이터의30%를 유지한다. **미리보기와 TryUseSupply 모두 같은 `PreviewSupply` 계산을 호출**한다. 미리보기는 HP·사용 기록·요청ID를 바꾸지 않는다. 거래는 빈/중복 요청과 지역 토큰을 검사하고 실제 증가가 있는 경우에만 HP/사용 기록을 함께 확정한다.

| 파일 (`Huntbound/Assets/` 기준) | 변경과 표시 데이터 흐름 |
|---|---|
| `Scripts/Delivery/DeliveryRegionRun.cs` | 읽기 전용 `DeliverySupplyPreview`(현재/최대HP·기준량·실제량·회복후HP·가용 상태)와 `PreviewSupply(token)` 추가. 기존 거래가 같은 미리보기 계산을 사용하도록 추출. |
| `Scripts/Delivery/DeliveryWarehouseSession.cs` | 지역 미리보기에 기존 근접 조건을 적용. 성공한 `TryUseSupply`의 반환 `healed`와 전후HP를 `LastSupplyResult`에 보관. 실패/연타가 성공 결과를 덮어쓰지 않으며, 실제 방 전환·재시작·닫기에서 결과를 제거. 새 표시 설정/포맷 검증. |
| `Scripts/Delivery/DeliveryViewWarehouse.cs` | 보급 방 패널에 확정 전 전후HP·실제량·기준량·비율/버림/횟수, 확정 후 거래 결과·사용완료를 표시. Ready에서만 버튼을 활성화. 방 밖/출정 비활성에서는 패널을 숨김. |
| `Resources/Delivery/WarehouseEncounters.json` | 버튼·미리보기·성공·현재HP와 거리 밖/만피/사용완료/계산0/이용불가 문구를 데이터로 설정. 회복 비율을 이 파일에 중복 정의하지 않음. |
| `Resources/Delivery/Warehouse.uss` | 보급 패널과 설명/확정 버튼 배치. 좌측 상단 헤더 아래에 두어 스틱·행동 버튼·우하단 지도와 분리. 기존 잠금 스타일 보존. |

불가 사유는 지역의 사용완료·만피·계산0·이용불가를 먼저 유지하며, 회복 가능한 상태가 거리 밖이면 근접 안내를 표시한다. 재방문 시 `SupplyUsed`는 유지하되 이전 성공량은 다시 표시하지 않고 현재HP와 사용완료를 표시한다. 일반 전투·안전방 안내 계산과 분리했다. 새 영구 저장·재화·장비 효과·보급 비용은 추가하지 않았다.

[수정 전 파일](../../evidence/CODE-034/before/)·[변경 diff](../../evidence/CODE-034/changes.patch)·[검증본 해시10건](../../evidence/CODE-034/verified-files.json)을 남겼다. 다섯 파일과 기존 meta 모두 현재 원본/격리본이 일치한다. 신규 게임 파일/meta는 없다.

## 실제 검증과 증거

Unity **6000.4.7f1**, 격리본 `D:/StealTheMove/evidence/CODE-034/Huntbound`에서 실행했다. 원본 Assets/Packages/ProjectSettings와 기존 패키지 캐시를 복사하고, 전용 검사만 격리본 Editor에 추가했다. 원본 Editor 파일은 수정하지 않았다. 각 Play 실행의 `DELIVERY_PLAY_EVIDENCE`를 CODE-034 하위 폴더로 명시했다. [종료 기록](../../evidence/CODE-034/verification-exits.txt)의 모든 실행은 종료0이다.

| 검사 | 실제 결과 |
|---|---|
| `Code034Rules.Run` (`-batchmode -nographics -quit`) | 기존 지역202 + 지역전투56 + 신규 보급78 = **336 PASS**. [rules.log](../../evidence/CODE-034/rules.log). 65/100→95(30), 110/115→115(5, 기준34), 99/100→100(1), 반복 미리보기 무변경, 만피/계산0 미소비, 빈/중복 요청, 재진입·오래된 토큰·패배/초기화·닫기 경계. |
| `Code034SupplyPlay.Run` (`-batchmode -force-d3d11`) | **185 PASS**. [supply-play.log](../../evidence/CODE-034/supply-play.log). 실제 Label의 예측/성공 수치·불가 사유/버튼 상태, 지역/전투HP와 거래 반환량 일치, 연타1회, 같은 출정 재방문과 성공표시 제거, 재시작 초기화,16:9/20:9 패널 경계와 스틱/행동 버튼/지도 비중첩. |
| `Code034WarehousePlay.Run` | **224 PASS**. [warehouse-play.log](../../evidence/CODE-034/warehouse-play.log). CODE-033의 실제 방 이동·적 제압·보급·재방문·패배/새 출정 및 활성 위협 안내·잠긴 문 색/기호 회귀. |
| `DeliverySealingPlayVerify.Run` | **46 PASS**. [sealer-play.log](../../evidence/CODE-034/sealer-play.log). 상부 봉인기 실탄/회피/특수거절·한 번 피해·제압/보급·검수실 이동과 이전 탄체 폐기 유지. |

Play 합계는 **455 PASS**다. 규칙과 Play는 서로 다른 확인 수준이다. 실행 명령은 `Unity.exe -batchmode [-nographics -quit 또는 -force-d3d11] -projectPath <위 격리본> -executeMethod <표의 메서드> -logFile <CODE-034 전용 로그>`이며, [검사 생성 스크립트](../../evidence/CODE-034/prepare_checks.py)·[추가 규칙 검사](../../evidence/CODE-034/Code034Rules.cs)를 보존했다.

### 확인 수준 구분

- 전용 보급 화면 검사의 HP100/65·115/110 등은 **표시/거래 fixture**다. 지역 API로 방 전이·전투 결과를 구성한 뒤 실제 보급 미리보기·근접 이동·버튼 Clickable 콜백·거래를 실행했다. fixture의 전투 제압이나 HP115를 실제 손 조작·방수 재킷 통합으로 보고하지 않는다.
- 별도 창고224·봉인기46 검사는 실제 방향/delta 이동과 공격/회피/흡수 입력으로 전투·문·보급을 진행한다. 적HP0/순간이동으로 경로를 통과한 검사가 아니다. 버튼 콜백/합성 입력이며 OS 손 입력 완주가 아니다.
- 직접 연 [110/115 미리보기16:9](../../evidence/CODE-034/supply/supply-ready-115-110.png)에서 실제5·기준34·회복후115를, [성공 후](../../evidence/CODE-034/supply/supply-success-5.png)에서 실제5·110→115와 사용완료를 확인했다. [20:9](../../evidence/CODE-034/supply/supply-ready-20x9.png)에서도 설명/버튼·스틱·지도의 분리를 확인했다. 만피·거리 밖·계산0·재진입 캡처는 같은 supply 폴더에 있다.
- 기존 Unity Search 인덱싱 예외·라이선싱 시작 진단이 포함되므로 콘솔 무오류로 보고하지 않는다. 이번에는 새 제품 버그 수정 실패나 규칙/Play 실패가 없었다. 설명 부족을 해결한 작업이며 기존 소비 오류를 수정했다고 주장하지 않는다.

## 통합 확인과 남은 한계

통합은 다섯 파일을 함께 인수하고 보급패널·지역 계산 API·문구 설정을 함께 유지한다. GAME/TASKS의 상태 판정은 통합 담당이 수행한다. 다음 우선순위는 실제 모바일 터치로 보급량 설명과 불가 사유를 읽고 확정할 수 있는지의 수동 검수다.

Android·물리 멀티터치·사용자 가독성/조작감 승인·모든 안전영역/화면비·영구 저장/장비/재화는 미검증이다. 보스/첫 배달 전용 Play와 규칙 전체를 이번에 다시 실행하지 않았다. 공유 Editor·씬·APK 추출/배포는 수행하지 않았다. 사용자 판단 칸인 **실기기에서 설명을 이해했는지와 버튼 배치 승인**은 미확인으로 남긴다.
