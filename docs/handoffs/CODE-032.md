# CODE-032 제방 창고 상부 원거리 봉인기

## 결과와 파일 반환

- 2026-11-18 KST, 코딩대화 Codex. 기준은 `D:/StealTheMove`, `develop` / `587bd3eccf48a95ee826664cc9880160c06860ba` 위 기존 작업 트리다. [카드](../tasks/CODE-032.md)의 봉인기 빨간 흡수 불가 단발을 구현했다. 요청 상태는 **통합 대기**다.
- **아래 CODE-032 수정 파일의 작성권을 통합 담당에게 반환한다. 이 대화에서 추가 편집 중인 런타임·설정·검사 파일은 없다.** 공유 View·설정은 후속 감독기 포즈 통합에서 인수할 수 있다. 다른 작업자의 기존 변경·기존 meta·아트 원본·공유 씬·프로젝트 설정을 보존했다. GAME/TASKS는 수정하지 않았다.
- 이번 마무리 회차는 현재 파일과 기존 최종 로그를 대조해 누락된 인계를 작성했다. 구현이나 Unity 검증을 처음부터 반복하지 않았다. [검증본과 현재 파일의 SHA-256 대조 17건](../../evidence/CODE-032/verified-files.json)은 모두 일치한다.

## 구현과 연결

상부 통로는 봉인기1+순찰기1, 봉인기 선반은 봉인기2, 검수실은 봉인기1+순찰기2다. 하부 통로·적재장은 기존 순찰기이며 끝방은 기존 감독기다. 각 적의 프로필을 별도로 적용해 혼합 방에서도 Sprite·패턴·표식 높이·그림자를 구별한다. HP72/가드24, 보스HP120/가드48과 기존 지역 상태 계약을 유지한다.

`WarehouseSealer.json`에서 예고0.9초, 발사 자세0.05초, 속도4, 피해18, 수명2초, 판정 반경0.18, 회수1.5초를 읽는다. `aimLockSeconds=0`으로 예고 시작에 조준을 고정하며, 이후 플레이어 이동을 추적하지 않는다. 현재 검증기는 다른 잠금 시점을 지원하지 않고 거절한다. 빨간 위험 표식·사선과 단일 탄체를 표시하고 흡수·보관·재발송 대상에서 제외한다.

탄체는 발사원 자세와 독립된 인스턴스다. 발사원만 쓰러져도 이미 발사한 탄은 살아 있으며, 마지막 적 제압·방 전환·패배·닫기·재시작에서는 폐기한다. 이동 표적과 탄체의 연속 최초 접촉으로 한 번만 피해를 주고, 접촉 정각 회피 입력을 먼저 처리한다. 벽 또는 수명 만료로 종료하며 이전 지역 토큰의 입력은 새 방에 전달되지 않는다.

ART-050 원본을 신규 `Resources/Delivery/Art/sealing-machine-idle.png`로 복사했다. 원본/복사본 SHA-256은 `8263B810AC5627A142CFE8269186E6C05AF605028CB483BA1F8F95311842A54B`로 동일하다. Single Sprite·PPU100·피벗 `(0.5,0.115625)`·mipmap off·uncompressed와 신규 meta를 사용한다. 최초 진입은 기존 타이틀의 제방 창고 출정이다.

## 반환 파일

아래 경로는 모두 `Huntbound/Assets/` 기준이다. 신규 파일의 `.meta`도 함께 반환한다.

| 파일 | CODE-032 변경 |
|---|---|
| `Scripts/Delivery/DeliveryAttack.cs` | projectile 수치, 개별 적 프로필과 탄체 인스턴스 |
| `Scripts/Delivery/DeliveryConfig.cs` | projectile·표현 데이터 검증, 흡수 불가 계약 |
| `Scripts/Delivery/DeliveryRun.cs` | 고정 조준·발사·독립 수명·연속 접촉·종료/세대 경계 |
| `Scripts/Delivery/DeliveryWarehouseSession.cs` | 적별 actor 프로필 적용, 전투 카메라 가중치 검증 |
| `Scripts/Delivery/DeliveryView.cs` | 적별 외형과 고정 조준 방향, 실제 탄체 위치 렌더링, 창고 전투 카메라 보정 |
| `Resources/Delivery/WarehouseEncounters.json` | 상부/선반/검수실 actor 배치와 안내, `combatCameraGroupWeight=0.6` |
| `Scripts/Delivery/DeliverySealerConfig.cs` + `.meta` | 신규 봉인기 데이터 로드·사본 등록/적용 |
| `Resources/Delivery/WarehouseSealer.json` + `.meta` | 신규 봉인기 공격·외형·탄체 데이터 |
| `Resources/Delivery/Art/sealing-machine-idle.png` + `.meta` | ART-050 대기 원본 복사와 임포트 |
| `Editor/Delivery/DeliverySealingVerify.cs` + `.meta` | 신규 봉인기 규칙42검사 |
| `Editor/Delivery/DeliverySealingPlayVerify.cs` + `.meta` | 신규 상부 실제 플레이46검사 |
| `Editor/Delivery/DeliveryBossPlayVerify.cs` | 증거 경로를 현재 격리 프로젝트의 작업 폴더 아래로 제한하도록 일반화 |

기존 `DeliveryRegionBattle.cs`는 수정 전 사본 목록에 있으나 CODE-032에서 변경하지 않았다. 기존 WarehousePlay 검사·FirstRoom JSON/USS·HuntView·기존 감독기 데이터/PNG도 이번 수정 대상이 아니다. 문서 산출물은 이 인계이며 전용 증거는 `evidence/CODE-032/`다.

## 실제 검증

격리 프로젝트 `evidence/CODE-032/Huntbound`의 Unity 6000.4.7f1에서 실행했다. 공유 Editor는 조작하지 않았다. Play 증거 환경변수 `DELIVERY_PLAY_EVIDENCE`는 각 `evidence/CODE-032/<검사명>/`으로 명시했다. 테스트 하위 담당이 신규 검사의 초안을 작성했고, 부모 코딩 담당이 실제 격리 실행과 화면 확인·보완을 수행했다.

| 확인 수준 | 결과와 근거 |
|---|---|
| 규칙 실행 | [rules.log](../../evidence/CODE-032/rules.log): 기존166+공격54+지역202+지역전투56+보스70+봉인기42 = **590 PASS**, 종료 코드0 |
| 봉인기 Play Mode | [sealer-play.log](../../evidence/CODE-032/sealer-play.log): **46 PASS**. 실제 상부 진입·예고·고정 방향 발사·빨강 특수 거절·회피·한 발18피해/중복0·독립2탄·보급·검수실 제압·탄 폐기·왕복/이전 토큰 거절 |
| 창고 회귀 Play Mode | [warehouse-play.log](../../evidence/CODE-032/warehouse-play.log): **162 PASS**. 하부·문·보급·제압·퇴각·패배/새 출정·미니맵 포함 |
| 보스 회귀 Play Mode | [boss-play.log](../../evidence/CODE-032/boss-play.log): **42 PASS**. 일반 및 흡수/재발송 공략으로 실제 제압·출정 완료 |
| 첫 배달 회귀 Play Mode | [first-delivery-play.log](../../evidence/CODE-032/first-delivery-play.log): **112 PASS** |
| 파일 대조 | 현재 파일과 최종 격리본17건 해시 일치, ART-050 복사본 해시 일치 |

봉인기 Play는 실제 문까지 이동하고 게임 입력으로 공격·회피·흡수·보급을 수행한다. 적 HP/가드·플레이어 위치를 직접 바꿔 제압한 결과가 아니다. 규칙 검사의 독립 fixture와 실제 Play 검증을 구분한다. 최종 화면 [선반의 두 봉인기와 두 탄체](../../evidence/CODE-032/sealer/shelf-two-independent-projectiles.png)를 직접 열어 두 본체가 미니맵 밖에 표시되는 것을 확인했다. 그 외 상부 예고·발사·회피·검수실 캡처도 같은 sealer 폴더에 있다.

### 발견·보완한 문제

- **미니맵 가림:** 초기 Play43검사는 통과했지만 화면에서 두 번째 선반 봉인기가 우하단 미니맵에 가려졌다. [보정 전 캡처](../../evidence/CODE-032/before-framing/)와 [초기 로그](../../evidence/CODE-032/sealer-before-framing.log)를 보존했다. 창고 전투에서만 카메라 중심을 플레이어40%+살아 있는 적 중심60%로 보정하고 두 봉인기 전체 경계의 화면 내부/미니맵 비중첩 검사3건을 추가했다. 최종46검사와 캡처로 해당 조건을 재확인했다. 38도·FOV·거리, 첫 배달 및 비전투 이동의 기존 추적은 유지했다. 이는 GAME의 플레이어 발 추적 설명에 대한 **통합 변경 검토 사항**이다.
- **증거 경로 검사:** 기존 BossPlay의 CODE-031 고정 경로 검사가 CODE-032 회귀 시작을 거절했다. 게임 동작 실패가 아닌 검증 도구 경로 제한이었다. [실패 로그](../../evidence/CODE-032/boss-before-evidence-guard.log)를 보존하고 현재 격리 프로젝트 작업 폴더를 기준으로 검사하도록 수정했다. 최종 Boss42 PASS를 확인했다. SealingPlay도 같은 방식으로 환경변수 명시와 경로 제한을 적용한다.
- 로그에는 Unity Search 인덱싱 `ArgumentOutOfRangeException` 및 시작 시 라이선싱 진단이 포함된다. PASS 결과와 별개로 콘솔 오류가 전혀 없었다고 보고하지 않는다.

## 남은 한계와 통합 담당 확인

- 봉인기는 대기1장이다. 걷기·발사 애니메이션, 전용 탄체 흡수와 재발송은 후속 범위다. 탄체는 빨간 단색 사각형 임시 표현이며 전용 아트를 생성한 것이 아니다.
- ART-050 노즐 소켓은 확정되지 않았다. 현재 발사점은 논리 지면 좌표이며 탄체 표시 높이는0.25다. 실제 노즐에 붙는 발사 효과/방향별 자세 연결을 완료했다고 보고하지 않는다.
- 카메라 보정의 광범위한 수동 조작감·모든 위치 가림, Android 실기기 터치·성능·영구 보상/저장·플랫폼 빌드는 미검증이다. APK 추출·배포는 수행하지 않았다.
- 통합은 새 자산/meta와 JSON을 함께 인수하고, GAME/TASKS 상태 및 창고 전투 카메라 설명의 반영 여부를 판단한다. 후속 감독기 포즈 담당은 현재 View의 적별 프로필·탄체 렌더링·카메라 처리를 보존하고 변경분을 검증한다. 기존 ART-052 원본과 후속 포즈 연결은 CODE-032 산출물에 포함되지 않는다.
- 다음 우선순위는 통합의 감독기 포즈 연결 및 수동 상·하부 경로 검수다. 이번 인계만으로 최종 완료를 선언하지 않으며 통합 담당이 카드 조건을 확인한다.
