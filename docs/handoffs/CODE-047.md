# CODE-047 원본 보스 검사와 창고 입구 환경 연결

## 결과

2026-11-19 KST, 코딩대화 Codex. 기준은 `D:/StealTheMove`, `develop` / `587bd3eccf48a95ee826664cc9880160c06860ba` 위 기존 작업 트리다. [CODE-047 카드](../tasks/CODE-047.md)의 범위만 작성했으며 요청 상태는 **통합 대기**다. 자동화는 사용자의 중지 상태를 유지했고 APK·공유 에디터·씬은 작업하지 않았다.

1. CODE-046에서 인계한 원본 `DeliveryBossPlayVerify.cs`의 예고 기대 좌표를 `ground + camera.up * pose.signalLift`로 동기화했다. 이번에는 격리 전용 수정 검사만이 아니라 **수정된 root 원본 검사**를 복사해 실행했다. 환경 연결 전후 모두62건 통과했다. CODE-046의 원본 기대값 반영 대기는 이 결과로 해소한다.
2. ART-060 PNG **6종**을 새 Resources 에셋으로 등록했다. 본선 `MAIN_WH_ENTRY`와 격자 `WH_ENTRY`에 바닥·수면·앞 단면·선반·수위 표지·말뚝을 연결했다. 말뚝 두 개를 포함해 배치7개다. 다른 방에서는 이 환경을 숨기고 기존 바닥을 복원한다. 격자 입구로 돌아오면 기존 환경 객체를 재사용하며 중복 생성하지 않는다.
3. 렘·적은 기존60도 카메라와 평행하고, 선반·표지·말뚝·앞 단면은 **월드 수직 XY 면**이다. 바닥·수면만 XZ 면이다. ART 인계의 카메라 평행 소품 제안보다 사용자/카드의 수직 기준을 적용했다. 캐릭터 발·XZ 판정·카메라 추적·기존 이동 경계는 유지한다.

## 변경 파일과 연결

| 경로 (`Huntbound/` 기준) | 변경 |
|---|---|
| `Assets/Editor/Delivery/DeliveryBossPlayVerify.cs` | 원본 보스 검사 기대 좌표 한 표현식 수정 |
| `Assets/Scripts/Delivery/DeliveryView.cs` | 환경 사전 로드·Render 호출·기존 바닥 참조 연결 |
| `Assets/Scripts/Delivery/DeliveryViewEnvironment.cs` 및 meta | 전용 부분 클래스와 JSON 정의/검증. 환경 생성·입구 한정 활성화·수직/평면 분류·깊이 정렬 |
| `Assets/Resources/Delivery/Environment/` 및 meta | `WarehouseEntry.json`, 원본 PNG6종과 meta |
| `docs/handoffs/CODE-047.md`, `evidence/CODE-047/` | 인계·격리 프로젝트·검사·캡처·로그 |

`Delivery/Environment/WarehouseEntry.json`에서 적용 방 ID·위치·스케일·리소스·타일 크기·정렬 값을 읽는다. 전용 레이아웃의 arena12×8과 실제 입구 경계가 맞는지 검사한다(데이터 half extent6/4). 수면은 y=-.35, 바닥은 y=.004다. 수면에는 진입 판정을 추가하지 않았다. 수직 소품은 발 접점 z에 따른 정렬을 사용하고 충돌체는 만들지 않는다. 위치·배율을 코드에 복제하지 않았다.

PNG는 [ART-060 manifest](../../AssetSources/Art/ART-060/manifest.json)의 원본 그대로이며 SHA-256 **6종 모두 일치**한다(`art-source-hashes.json`). Sprite Single/FullRect, PPU128, Bilinear, sRGB, 무압축, mipmap off, 바닥·수면 Repeat/나머지 Clamp다. 피벗은 아트 인계의 정규화 좌표를 사용했다. 기존 에셋 GUID를 교체하지 않았으며 새 에셋의 GUID는 유지한다. 실제 root 코드·에셋·meta와 검증 사본 **21개 SHA-256 일치**를 `verified-files.json`에 기록했다.

## 실제 검증

Unity6000.4.7f1의 `evidence/CODE-047/Huntbound` 격리 복제본에서 수행했다. root Assets/Packages/ProjectSettings와 PackageCache를 복사했고 공유 에디터는 조작하지 않았다. 각 Play 실행은 해당 작업 안의 새 테스트 프로필을 사용한다. 해금은 프로필 helper의 **모델 fixture**이며 실제 본선 완주 해금으로 주장하지 않는다. 환경 전용 검사는 Verification 진입과 실제 모델 방향 이동/문 전환을 사용하며 위치·HP·정렬 값을 강제 주입하지 않는다.

| 검사 | 최종 결과 | 증거 (`evidence/CODE-047/`) |
|---|---|---|
| 원본 보스 검사 우선 재검증 | 62 PASS, exit0 | `boss-original.log` |
| PNG Sprite·피벗·Texture2D 임포트 | 6 PASS, exit0 | `import.log`, `Code047Import.cs` |
| 본선/격자 입구, 두 화면비, 선반 앞뒤·깊이 정렬·발 기준·회전·바닥/수면·다른 방/복귀 | 272 PASS, exit0 | `environment-play.log`, `Code047EnvironmentPlay.cs`, `environment-play/` |
| 최종 원본 보스 두 공략·예고·흡수/재발송 | 62 PASS, exit0 | `boss-final.log`, `boss-final/` |
| 창고 경로·보급·재출정·완료 | 162 PASS, exit0 | `warehouse-final.log`, `warehouse-final/` |
| 첫 배달 UI·실제Update·공격·회피·흡수·재시작 | 142 PASS, exit0 | `first-final.log`, `first-final/` |
| 봉인기 상부/선반/검수실 경로 | 48 PASS, 카메라4713표본, exit0 | `sealer-final.log`, `sealer-final/` |
| 첫 방166·공격54·구역202·구역전투56·보스70·봉인기42 규칙 | 590 PASS, exit0 | `rules-final.log`, `Code047Rules.cs` |

최종 Play686건+규칙590건=**1276건**이며 임포트6건은 별도다. 환경 연결 전 보스62건과 선반 조정 전 환경272건은 중복 합산하지 않는다. 첫 배달 검사의 프로필 Prepare 추가는 격리 사본에만 적용했다. 원본 보스 검사는 root와 검증 사본이 동일하다.

실행은 `-batchmode -force-d3d11 -projectPath <격리본> -executeMethod <검사>.Run -logFile <이 작업 로그>`이며 Play는 자체 종료한다. `DELIVERY_PLAY_EVIDENCE`는 항상 CODE-047 내부의 각 출력 폴더다. 규칙은 `-batchmode -nographics -quit`으로 실행했다. Unity Search 시작의 기존 `ArgumentOutOfRangeException` 진단이 있어 콘솔 무오류라고 주장하지 않는다. 물리 터치/키보드·Android·APK·성능은 미검증이다.

## 발견·수정한 문제와 같은 조건 비교

- **신규 임포트 실패:** 최소 meta로 시작한 신규 텍스처가 Cubemap으로 로드되는 것을 객체 종류와 textureShape=2에서 확인했다. Sprite 모드만 지정한 첫 검사들은 실패했다. 임포트 도구에서 Texture2D를 명시해 실제 Sprite 로드와 피벗6종을 재검증했다. 여러 진단 로그는 `import-before-*.log`로 보존했으며 최종 성공만 `import.log`다. 그래픽 유무나 Sprite 로컬 ID가 원인이라는 초기 추측은 채택하지 않았다. 기존 meta를 일괄 삭제하지 않았다.
- **선반 뒤 렘 완전 가림:** 첫 배치의 스케일1은 정렬 검사272건을 통과했지만 [조정 전 캡처](../../evidence/CODE-047/environment-play-before-rack-scale/main-behind-rack-16x9.png)에서 렘이 완전히 숨었다. AI가 이미지를 확인하고 JSON의 선반 배율만 .55로 줄였다. [조정 후 같은 위치](../../evidence/CODE-047/environment-play/main-behind-rack-16x9.png)에서 머리·상체가 보이며 정렬·발 접점 검사272건도 다시 통과했다. 다리 일부의 자연스러운 가림은 남는다. 전후 JSON과 로그는 `before/WarehouseEntry-large-rack.json`, `environment-play-before-rack-scale.log`에 있다.

## 화면 확인과 통합 담당에게 남길 일

직접 연 [입구20:9](../../evidence/CODE-047/environment-play/main-center-20x9.png), [앞 경계·수면20:9](../../evidence/CODE-047/environment-play/main-water-front-edge-20x9.png), 선반 앞뒤16:9 캡처에서 바닥/수면 경계, 윗변이 연결된 앞 단면, 수직 소품과 렘의 다른 그림면, 머리 가독성을 확인했다. 입구는 안전 방이므로 전투 예고와 소품의 결합을 검증했다고 주장하지 않는다. 다른 방의 기존 전투와 예고는 원본 회귀로 확인했다.

수위 표지 일부는 상단 HUD 뒤에 가려진다. 바닥의 규칙적인 줄눈 반복과 원근 때문에 기울어 보이는 수직 소품의 그림체 적합성은 사용자/아트 검토가 남는다. 월드 회전이 카메라 평행으로 바뀌었다는 뜻은 아니며 실제 Quaternion/발 데이터 검사는 통과했다. 현행 UI/USS는 수정하지 않았고, UX-016 시안 적용 후 표지/HUD와 미니맵/예고의 결합 가림은 별도 확인해야 한다. 다른 전투방으로 같은 배치를 확대하지 않았다.

통합은 첫 창고 진입으로 새 Resources를 확인하고 상태를 판정한다. 공유 씬에 별도 배치할 필요 없이 런타임에서 생성한다. GAME/TASKS에 원본 보스 검사 반영 완료와 입구 환경 연결/남은 UI 가림을 반영할지 검토하되 이 대화는 공용 문서를 수정하지 않았다. 다음 우선순위는 사용자/아트의 수직 소품 축소 크기 승인과 UI 결합 검수다.

AI가 구현·임포트 도구·검사·이미지 검토·인계 초안을 작성했다. 사용자/통합은 카메라·수직 분류·범위·재개 순서를 지정했다. 사용자의 말하지 않은 판단 이유는 추측하지 않았다. 코딩/RPG 및 AI_VERIFICATION_GUIDE를 작업 전후 확인했다.
