# INT-095 코딩 인계

2026-11-24 KST. develop `587bd3eccf48a95ee826664cc9880160c06860ba`의 기존 dirty 작업을 보존하고 제품 `D:/StealTheMove/Huntbound`와 root 소유 CODE113 격리 Unity에서 진행했다. 상태는 **통합 대기**다. INT-096은 별도 진행 중이며, 이 문서는 INT-095 범위의 실행·동결 근거만 다룬다.

## 사용자 판단과 반영

사용자는 1-1 세 방을 월드 정원형으로 바꾸고, 1-2~1-6 모든15방에 지형·재질 혼합·거친 끝·저고도 볼륨 안개·30도 소품·외곽·파괴 소품을 적용하라고 지시했다. 코딩은 기존 카메라와 렘, 적/피해/도어/진행/보상 계약을 보존하면서 환경만 버전 경로로 분리했다. 목업 한 장을 배경으로 붙이지 않았다.

- 1-1 `BAK_T01~03`: 중심(0,0), 반경3.5, 96점 정다각형 XZ body다. 최대 현 오차는 약0.001874월드 단위다. E/W±3.5 출구/도착과 별도 passage를 유지했다. 현재 모델의 실제 남북 도보로3.5 경계와 old arena3 밖을 확인했다. 화면에서는 기존60도 추적 카메라의 원근 투영을 따른다.
- main15방: 방별 footprint/environment를 실제 실행 경로로 연결하고 외곽30개,30도 upright·수평 decal·혼합/거친 바닥·지면 안개를 사용한다. MAIN_1_5의 북→남 `D69_15_D1`과 기존 동서문을 보존했다. MAIN_1_6 R1은 원래 safe/적0이다. MAIN_1_3 R1의 렘 half-scale과60도 카메라/렘, 공격180도·range1.5도 유지했다.
- 파괴 소품은 Bakery/ChapterStage의 실제 출정ID와 현재 Run.BasicImpact를 읽는다. 방이 바뀌며 Run이 새로 생겨도 같은 출정의 잔해를 유지하고, 실제 새 출정에서 원형으로 복구한다. 누락 clip의 원형 유지 fallback은 남겨뒀다.

## 변경 파일과 연결

| 경로 | 용도 |
|---|---|
| `D:/StealTheMove/Huntbound/Assets/Scripts/Delivery/DeliveryBakeryGrowthProduct.cs` | Bakery traversal을 map의 opt-in resource에서 읽음 |
| `D:/StealTheMove/Huntbound/Assets/Scripts/Delivery/DeliveryEnemyExpansion.cs` | bakeryTraversalResource와 기존 INT091 fallback 경계 |
| `D:/StealTheMove/Huntbound/Assets/Scripts/Delivery/DeliveryViewBreakableScenery.cs` | Bakery/ChapterStage ownerID·실제 현재 source guard·잔해 유지/초기화 |
| `D:/StealTheMove/Huntbound/Assets/Resources/Delivery/EnemyMotion/Maps.json` | main5개 INT095 Stage와 BakeryTraversal 활성화, B resource 유지 |
| `D:/StealTheMove/Huntbound/Assets/Resources/Delivery/ChapterStages/INT095/` | 실행 JSON42개: environment18 +footprint18 +Stage5 +BakeryTraversal1 |
| `D:/StealTheMove/Huntbound/Assets/Resources/Delivery/Environment/INT095/` | 새 PNG11개와 새meta; 기존PNG/기존meta 덮어쓰기 없음 |

새 Stage12~16은 **환경/footprint 참조를 제외한 모든 원본 필드가 같음**을 동결 대조했다. 기존 INT091 데이터는 보존했다. 생성기가 이번 작업에서 만든 authoring JSON2개와 해당meta만 Resources 밖 `authoring-only/`에 보존 이동했다. 참조되는 실행42JSON과 구분한다. [이동 기록](<D:/StealTheMove/evidence/INT-095/code/authoring-only/move-record.json>).

11PNG의 원본·제품SHA 일치는 등록 기록과 아트 인계에 있다. PPU128/pivot은 [등록값](<D:/StealTheMove/evidence/INT-095/code/imported-art.json>)에 남겼다. 실제 Play에서 해당 리소스가 로드되어 표시됐으나, **11개 전체 TextureImporter/Sprite pivot 값을 별도 일괄 단언한 Unity 검사는 INT095에 기록되지 않았다**. 이를 새 아트 제작/미적용이나 전수 importer 실측 성공으로 바꾸어 쓰지 않는다.

## 실제 검증

| 실행 | 결과 | 범위 |
|---|---:|---|
| [bakery-v1](<D:/StealTheMove/evidence/INT-095/code/bakery-v1/result.json>) | 2,174검사 /10,899모델step /exit0 | 세 방 원형·일반 전투·양방향 도보·파괴·재시작·첫 지급. 새 메모리프로필 부품0→4/장비0→1, 지급완료 fixture 부품1→1/장비1→1. 같은 영수증 재시도로 추가 지급 없음 |
| [main-v4 최종](<D:/StealTheMove/evidence/INT-095/code/main-v4/result.json>) | 4,807검사 /24,259step /exit0 | 15 distinct live rooms,14 distinct 전투방+명시적 재시작1의 총15 정상 전투 완료, safe16R1 유지. 실제 문30회 양방향,15방 좌·중앙·우 도보45캡처,15방 각 소품 파괴·재방문 잔해 유지 |
| [compatibility-v1](<D:/StealTheMove/evidence/INT-095/code/compatibility-v1/result.json>) | 141검사 /exit0 | 실제 CODE110 완료/.bak를 메모리로 읽고 같은 건 Requery/Balance. 저장·영수증/잔액 무변경. 새 B/C 캠페인 완주/지급 검사가 아님 |
| [legacy-entry-v1/1920](<D:/StealTheMove/evidence/INT-095/code/legacy-entry-v1/1920/result.json>) | 212검사 /exit0 | First/Main/repeat/B/C/warehouse 실제 factory smoke. B첫 encounter/C첫 round만 진행; 전체 B/C정산 성공으로 확대하지 않음 |

main-v4는 실제 pointer/panel.Pick9회와 별도 idempotent 완료API 재시도를 구분한다. main 저장12회는5등록/5완료+재시작1의 등록·포기라는 정상 쓰기다. growth/equipment/audio는0회이며 repeat/B/C bytes도 유지됐다. main-v3의4,702검사/19,631step은 이전 통과본이고 v4와 **중복 합산하지 않는다**.

## 안개 픽셀·성능 기록

main15방마다 같은 모델/카메라/UI/geometry/environment의 ON/OFF 쌍을 비교했다. 저고도 외곽 표본3,109,256 중2,168,193픽셀이 바뀌었고 보호 영역12,127,195, 안개 상한 위4,873,320, 렘 불투명148,007, HP불투명22,686 표본의 변경은 모두0이었다. 이는 **15개 정지 장면 표본의 합**이며 한 화면의 고유 픽셀 수가 아니다. Bakery는 T01 별도 ON/OFF1쌍을 기록했으며 T02/T03까지 독립 광학쌍18개를 실행했다고 쓰지 않는다. 일반HUD worldBound에는 투명한 배경도 포함되므로 전체HUD 사각형의 모든 픽셀이 불변이라는 주장도 하지 않는다.

- main15 ON 표본의 depth draw51~60, CPU제출 시간 0.8615~4.2165ms(평균1.3373ms)였다. 이는 렌더 명령 제출의 CPU 관측값이며 GPU비용/기기 FPS가 아니다.
- 각1920프레임 RT18,662,400B,256×256 RGBAHalf mask 추정524,288B를 별도 기록했다. step24/downsample2, 실제 worldARGBHalf/volumeARGB32다.
- FrameTiming API는 사용됐지만 GPU표본은0/미제공이었다. **GPU0ms가 아니라 미검증**이다. 물리 단말·열·실기 GPU성능·APK는 미실행이다.
- 방별 광학/성능 원본과 수치는 [acceptance.json](<D:/StealTheMove/evidence/INT-095/code/acceptance.json>) 및 `main-v4/stage-*-r*-optics.json`에 있다.

## 시각 근거와 남은 차이

[최종18방 보드: bakery-v1+main-v4](<D:/StealTheMove/evidence/INT-095/code/final-v4-18-contact.jpg>) · [북남 통로/파괴 비교](<D:/StealTheMove/evidence/INT-095/code/final-v4-doors-props.jpg>) · [결과 HTML](<D:/StealTheMove/docs/reports/INT-095.html>).

기존 `all-18-actual-1920-contact.jpg`와 `all-18-captures.json`은 main-v3 기반 보드다. 같은 geometry의 이전 실제 실행으로 보존하고 최종v4 원본과 혼동하지 않는다. 아트 담당의 [독립 시각 대조](<D:/StealTheMove/evidence/INT-095/art/visual-review.md>)는 해당v3 대표 표본과 목업을 대조했으며 차단 결함을 찾지 못했다. 넓은 재질 전환 띠, 외곽 일부 밑동 윤곽과 어두운 후면 간격은 비차단 차이로 남았다. 여기서 사용자 최종 취향 승인을 받았다고 가정하지 않았다. 기록 작성 중 새 최종18방 보드와 북남/소품 보드도 직접 열어 확인했다. 목업의 황동 반사·돌조각과 현재 실행을 동일 재현했다고 하지 않는다.

## 실패·교정과 소스 동결

1. main-v1은 하네스의 RunOutcome namespace 누락으로 컴파일 실패했다. fully-qualified enum으로 하네스만 수정했다. [실패 소스](<D:/StealTheMove/evidence/INT-095/code/main-v1-harness.cs>) · [로그](<D:/StealTheMove/evidence/INT-095/code/main-v1.log>).
2. main-v2는262검사 뒤 실제 플레이어가 패배했다. view.enabled=false인 하네스가 CloseApprovedModal 뒤 실제 Update를 호출하지 않아 approvedResumeGuard가 유지되었고 AI 입력도 막힌 상태였다. 재시작/재개 뒤 실제 Update를 호출하고 ApprovedInputBlocked=false를 단언하도록 **하네스만** 교정했다. 제품·밸런스·geometry는 바꾸지 않았다. [실패 결과](<D:/StealTheMove/evidence/INT-095/code/main-v2/result.json>) · [당시 소스](<D:/StealTheMove/evidence/INT-095/code/main-v2-harness.cs>) · [로그](<D:/StealTheMove/evidence/INT-095/code/main-v2.log>).
3. 실패 로그/PNG/소스와 v3를 보존하고 최종v4를 새 경로에서 실행했다. 이전 작업 증거를 덮어쓰지 않았다.

[source-protection](<D:/StealTheMove/evidence/INT-095/code/source-protection.json>)는 **INT096이 기존Run/View hooks를 수정하기 전** 동결했다. 기존파일 변경4개만, 기존누락0/meta변경0, 소유파일 product/clone SHA일치, main5정의 필드보존, INT097오디오7파일SHA보존을 기록했다. [실행 코드 동결 SHA](<D:/StealTheMove/evidence/INT-095/code/verified-source/sha.json>)와 해당7개 코드/Maps 사본이 실행 버전 기준이다. 이후 진행 중인 INT096의 현재 root 변경을 다시 해시하여 INT095 오염으로 오판하지 않는다.

## 통합 담당이 할 일

INT095는 통합 검토 대기다. 공용 GAME/TASKS는 직접 수정하지 않았다. 대표1920화면과 남은 비차단 재질/밑동 차이를 검토하고, 이후 INT096 결과와 분리해 완료 상태를 결정한다. 공유Editor, 실사용자 원장, 자동화 상주, APK추출/배포는 이번 범위에서 수행하지 않았다. 11개 importer/pivot 전수 실측과 실기 GPU성능은 기록된 한계로 유지한다.
