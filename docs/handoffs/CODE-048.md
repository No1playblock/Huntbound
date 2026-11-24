# CODE-048 창고 하역 통로 전투 환경 연결

## 결과와 작성 범위

2026-11-19 KST, 코딩대화 Codex가 `D:/StealTheMove`, `develop` / `587bd3eccf48a95ee826664cc9880160c06860ba` 위 기존 변경을 보존해 [CODE-048](../tasks/CODE-048.md)을 구현했다. 요청 상태는 **통합 대기**다.

- 첫 본선 전투방 `MAIN_WH_MELEE`에 입구의 석재 바닥·수면·앞 단면·말뚝 구조와 ART-060 손수레·작업등을 연결했다. 바닥/수면은 XZ, 단면/소품은 월드 수직이다. 렘과 적의60도 카메라 평행 면, XZ 발 기준과 전투·이동·충돌 규칙은 유지했다.
- `DeliveryViewEnvironment.cs`는 데이터 카탈로그에서 방별 배치를 읽고 각 배치를 한 번 생성해 캐시한다. 입구→하역 통로→다음 혼합방에서 해당 환경만 활성화하며, 등록되지 않은 방은 기존 바닥을 복원한다. 중복 방 ID·리소스 참조를 거절한다.
- 새 `Environment/EnvironmentLayouts.json`은 기존 `WarehouseEntry`와 신규 `WarehouseMelee`를 연결한다. `WarehouseMelee.json`이 방 ID·에셋 참조·좌표·배율·타일 크기·정렬을 관리한다. 기존 입구 JSON은 작업 전후 SHA-256이 같으며, 기존6종 PNG와 GUID를 교체하지 않았다.
- 손수레/작업등 PNG·meta를 신규 등록했다. [batch02 manifest](../../AssetSources/Art/ART-060/manifest-batch-02.json)의 **원본2종과 해시가 일치**한다(`art-source-hashes.json`). Sprite Single/FullRect, Texture2D, PPU128, Bilinear, Clamp, sRGB, 무압축, mipmap off다. Unity 피벗은 손수레(.5,.0625), 작업등(.5,32/768)이다. 실시간 광원·바닥 광륜·그림자·애니메이션·운반 상호작용·충돌체는 추가하지 않았다.

변경은 `Huntbound/Assets/Scripts/Delivery/DeliveryViewEnvironment.cs`, `Huntbound/Assets/Resources/Delivery/Environment/`의 새 데이터/PNG/meta, 이 인계서와 `evidence/CODE-048/`다. `DeliveryView.cs`는 기존 연결을 그대로 사용해 이번에 수정하지 않았다. 공유 씬·UI/USS·HUD 아이콘·GAME/TASKS는 수정하지 않았다. 원본/검증 사본의 코드·에셋·meta와 읽기 전용 View 참조 **27개 해시 일치**를 `verified-files.json`에 기록했다. APK와 자동화 설정은 수행하지 않았다.

## 실제 검증

Unity6000.4.7f1의 `evidence/CODE-048/Huntbound`에서 격리 실행했다. root Assets/Packages/ProjectSettings와 PackageCache를 복사하고 UI 사본을 고정했다. 각 Play는 작업 내부의 새 프로필을 사용한다. helper의 해금은 **모델 fixture**이며 실제 본선 완주 해금으로 주장하지 않는다.

| 검사 | 최종 결과 | 증거 (`evidence/CODE-048/`) |
|---|---|---|
| 연결 전 기준 캡처·카메라/이동/문 전환 | 221 PASS, exit0 | `baseline.log`, `baseline/after/` |
| 손수레·작업등 Sprite/피벗 임포트 | 2 PASS, exit0 | `import.log`, `Code048Import.cs` |
| 입구→하역 통로,16:9/20:9 실제 예고·흡수·재발송 타격·제압→다음 문 | 178 PASS, 카메라1344표본, exit0 | `combat-play.log`, `Code048CombatEnvironmentPlay.cs`, `combat-play/` |
| 기존 첫 배달 UI·실제Update·전투·입력 회귀 | 142 PASS, exit0 | `first-final.log`, `first-final/` |
| 창고 경로·보급·재출정·완료 | 162 PASS, exit0 | `warehouse-final.log`, `warehouse-final/` |
| 원본 보스 두 공략·예고·흡수/재발송 | 62 PASS, exit0 | `boss-final.log`, `boss-final/` |
| 봉인기 상부/선반/검수실 | 48 PASS, 카메라4713표본, exit0 | `sealer-final.log`, `sealer-final/` |
| 첫 방166·공격54·구역202·구역전투56·보스70·봉인기42 규칙 | 590 PASS, exit0 | `rules-final.log`, `Code048Rules.cs` |

최종 Play592건+규칙590건=**1182건**이다. 연결 전 검사·위치 조정 전 재실행은 중복 합산하지 않으며 임포트2건은 별도다. 첫 배달의 프로필 Prepare 추가는 격리 사본에만 적용했다.

전용 검사에서는 실제 방향 이동으로 D01을 지나 두 순찰기 전투에 진입했다. 원래 준비 지연을 기다려 보라 예고를 촬영하고, 실제 접근이 접촉 창에 들어왔을 때 특수 입력으로 돌진 취소·한 통 보관을 확인했다. 착지/버튼 해제 뒤 새 특수 입력으로 재발송하고 원래 적 가드/HP가 감소함을 검사했다. 이후 기본/특수 합성 입력 봇으로 제압하고 D02를 지나 혼합방의 기존 바닥 복원을 확인했다. 적HP·위치·공격 지연·정렬을 강제로 바꾼 테스트가 아니다. 물리 터치/키보드·실기기 체감 검수는 미실행이다.

실행은 `-batchmode -force-d3d11 -projectPath <격리본> -executeMethod <검사>.Run -logFile <작업 내부 로그>`이며 Play는 자체 종료한다. `DELIVERY_PLAY_EVIDENCE`는 항상 CODE-048 내부 출력 폴더다. 규칙은 `-batchmode -nographics -quit`이다. 연결 전 카메라 검사 사본은 CODE-046을 CODE-048 경로로 옮긴 것이며 PHASE=after/각도60을 사용하므로 폴더명이 `baseline/after`다. Unity Search 시작의 기존 `ArgumentOutOfRangeException` 진단이 있어 콘솔 무오류라고 주장하지 않는다. Android·APK·성능은 미검증이다.

## 가림 검토와 데이터 조정

- 첫 배치에서 손수레 x4.2는16:9 최초 진입 화면의 대부분이 화면 밖에 있었다. [조정 전](../../evidence/CODE-048/combat-before-cart-position/melee-initial-16x9.png)을 직접 확인해 JSON의 x만2.6으로 옮겼고, [조정 후](../../evidence/CODE-048/combat-play/melee-initial-16x9.png)에서 더 넓은 수레 실루엣을 확인했다. 예전 JSON/로그/캡처는 `before/WarehouseMelee-cart-edge.json`, `combat-before-cart-position.log`, `combat-before-cart-position/`에 보존했다. 동일 전투178건을 재실행했다. 진입 순간16:9의 수레 오른쪽 끝 일부는 여전히 화면 밖이다. 카메라는 렘만 추적하며 모든 소품을 항상 화면 안에 넣는 카메라 변경은 하지 않았다.
- [20:9 보라 예고](../../evidence/CODE-048/combat-play/purple-warning-20x9.png), [16:9 재발송 타격](../../evidence/CODE-048/combat-play/resend-impact-16x9.png), [두 비율 흡수](../../evidence/CODE-048/combat-play/absorbed-patrol-20x9.png)를 직접 열었다. 검사한 전투 시점의 렘·순찰기·보라 경로는 새 소품에 가리지 않았다. 검사한 투영 AABB에서 소품/배우·예고 중첩 로그는 없었다. 투명 픽셀까지 계산한 전 프레임 가림률이나 모든 이동 지점의 비중첩을 보증하지 않는다.
- 이동/재발송 중 작업등 기둥 일부는 HUD 뒤로 가려진다. 원래 오른쪽 적이 화면 가장자리로 나가는 시점, 렘/적끼리 겹치는 시점도 존재한다. 소품이 원인인 가림과 구분하며 기존 카메라/전투 판정을 수정하지 않았다. HUD로 숨는 작업등은 UI 결합 검수에 전달한다. 중앙 전투 이동 통로에 새 충돌체를 두지 않았다.
- 다음 혼합방/보스/격자 하역 방까지 새 아트를 확대하지 않았다. 이번 새 전투 배치는 본선 `MAIN_WH_MELEE`만 적용한다.

## 사용한 USS 기준과 통합

UX-017이 병행 검증 중인 조건에 따라 아래 원본은 읽기 전용으로 다뤘다. 복사본을 `evidence/CODE-048/uss/`에 보존했고 전체 SHA-256은 `uss-basis.json`에 있다. 인계 시점에는 네 파일 모두 root와 일치하지만, **UX-017의 후속 최종본까지 결합 승인한 것은 아니다.**

| USS | 검증 사본 SHA-256 앞12자리 |
|---|---|
| `Assets/Resources/Delivery/FirstRoom.uss` | `101BD77B3846` |
| `Assets/Resources/Delivery/Warehouse.uss` | `5B19136DEC2D` |
| `Assets/Resources/Delivery/DeliveryBadgeEquipmentUI.uss` | `3355F2180FD3` |
| `Assets/UI/Hunt.uss` | `306146854ACF` |

통합은 UX-017 인수본과 환경 코드를 합쳐 같은 입구→하역 통로와 첫 보라 예고를16:9/20:9로 재확인한다. 작업등/HUD 가림, 경계의 수레 실루엣, 밝은 유리가 전투 신호보다 강하게 읽히는지는 사용자/아트의 판단이 남는다. 실제 카메라60도·발 접점·수직 분류·진입/이탈은 구현 검사로 확인했지만 최종 그림체/조작감 승인을 대신하지 않는다. 공유 씬에 수동 배치할 필요 없이 런타임이 생성한다. GAME/TASKS의 인수/완료 판정은 통합에 요청한다.

사용자/통합은 전투방 확대·재사용·수직 분류·단독 범위를 지정했다. AI가 코드·데이터·임포트 도구·전용 검사·캡처 검토·인계를 작성했다. 사용자에게 말하지 않은 선택 이유는 추측하지 않았다. 코딩/RPG 지침과 AI_VERIFICATION_GUIDE를 작업 전후 확인했다.
