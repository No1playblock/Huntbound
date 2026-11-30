# 렘 전방향 달리기·대시·공격 표시 수정

- 일자: 2026-11-24 KST
- 상태: 사용자 요청 제품 적용·격리 Play 검증 완료 / 통합 인수 대기
- 사용자 지시: 대시 파란색 제거, 이동은 무조건 달리기, 캐릭터 확대, 위 단독 입력은 오른쪽/아래 단독 입력은 왼쪽, 옛 공격 재생 원인 교정, 위 입력 대시 연결.
- AI 조절 판단: 구체 배율은 지정되지 않아 표시를 우선30% 확대했다. 사용자 최종 크기 취향 승인으로 간주하지 않는다.
- 범위: 코딩 단독 제품7파일. 하위 담당은 evidence의 검수 C#/GIF 도우미만 작성했고 제품/clone/Unity는 root가 맡았다. 공유 Editor·실사용자 저장·APK·자동화는 조작하지 않았다.

## 원인과 변경

1. `DeliveryViewApprovedLem`이 수평 범위에만 새 원화를 적용했다. 수직/사선 걷기·대시·공격은 옛 표시로 빠졌다. 새 원화 선택을 모든 방향으로 확장하고 X부호를 쓰되 정확한 수직 입력은 위→right, 아래→left로 정했다. 모델 Forward/AttackForward/DodgeForward와 판정은 바꾸지 않았다.
2. 달리기는 스틱 속도 비율0.9 이상일 때만 선택되고 나머지는 걷기였다. 실제 이동 변위가0보다크면 달리기로 통일했다. 공격·회피·흡수·재발송의 행동 우선순위는 유지한다.
3. 새 공격 뒤 `RenderLemMotion`의 옛 사선 프레임 패치가 몸체를 덮었다. 새 승인 공격 중에는 그 패치를 건너뛰고 INT096 스윕도 같은 새 좌우 원화의 갈고리 앵커로 연결했다.
4. 대시 색은 `DeliveryView`의 `.6,.85,1` 직접 지정이었다. 흰 Renderer tint로 바꿔 원화 색을 유지했다.
5. 기본 config.playerScale은 이전과 같은0.3이었다. 반면 기존 첫 공격 원화의 전체 alpha bbox는796×574, 새 승인 첫 포즈는363×417로 같은 캔버스 안 콘텐츠 면적이 다르다. 이는 신체만의 정밀 측정이 아니라 원화 전체 불투명 영역 비교다. 표시 전용 `visualScale=1.3`을 데이터로 두어 일반방0.39가 되게 하고 기존 방별 배율은 보존했다. 커진 입구와 FX/발사 snapshot/잔상도 같은 표시 배율을 쓴다.

## 수정 파일

- `Huntbound/Assets/Scripts/Delivery/DeliveryViewApprovedLem.cs`: 공통 좌우 표시 선택, 전방향 새 공격/대시·run-only, `PlayerVisualScale` 및 JSON visualScale 검증.
- `Huntbound/Assets/Scripts/Delivery/DeliveryView.cs`: 대시 tint 제거, 렌더 배율 적용, 실제 이동 여부 추적.
- `Huntbound/Assets/Scripts/Delivery/DeliveryViewLemMotion.cs`: 승인 공격을 옛 사선 원화로 덮지 않음.
- `Huntbound/Assets/Scripts/Delivery/DeliveryViewCombatPresentation96.cs`: 승인 원화와 맞는 새 좌우 스윕 앵커.
- `Huntbound/Assets/Scripts/Delivery/DeliveryViewMailPresentation.cs`: 표시 확대와 동일한 입구/효과/발사·잔상 배율.
- `Huntbound/Assets/Scripts/Delivery/DeliveryViewWalkFloor.cs`: 방 환경 등록 시에도 공통 표시 배율 사용.
- `Huntbound/Assets/Resources/Delivery/LemApproved/Clips.json`: visualScale1.3. 기존 승인 원본 참조/모션 시간은 유지.

게임 수치/DeliveryRun/FirstRoom/모든 PNG·meta는 수정하지 않았다. 현재 대시240ms·거리1.68·쿨다운700ms·공격180도/거리1.5·콤보 종료창과 판정은 유지한다. 원본/GUID·기존 idle/run/mail/dash 작업을 보존했다. 수정 전7파일은 [before-source](../../evidence/lem-motion-fixes/before-source)에 있다.

## 검증

AGENTS/GAME/TASKS/코드·RPG 전투/AI 검증 지침 및 이전 Unity 스킬·인계 기준을 적용했다. CODE113 전용 격리 Unity6000.4.7f1 실제 Play1920×1080. 기존 executeMethod 하네스이며 공유 Editor 제어·패키지/프로젝트 설정 변경 없음.

- [native-v1/result.json](../../evidence/lem-motion-fixes/native-v1/result.json): **exit0 /1,631개 단언**, 처음 실행 통과.
- 8방향×스틱0.2/0.4/1 모두run, 정지idle. 위right/아래left. 비반전 승인 원화 사용.
- 8방향 대시6프레임 모두 재생, tint 흰색, 실제1.3배율, 발 피벗=model좌표, 렌더 없는 동일 모델과 이동좌표 일치. 잠긴 회피방향/거리/쿨다운 보존. 실제 pulse 반경 내 회피피해0/비회피 기존피해 대조.
- 8방향1·2타 실제 표적에 각1회 명중, 실제 접촉·시작 프레임이 새 PNG, 옛 사선 패치 없음. 콤보 종료창/180도/사거리 유지.
- 양방향 실탄흡수→보관→실재발송. 최대열림 시 actualSprite.TransformPoint(입구)와 RenderedMailSlot 일치, FX 위치/깊이 일치, 소리각1회 카운터, 본문 종료 후 탄 유지.
- [소스 보호](../../evidence/lem-motion-fixes/source-protection.json): 소유7파일 제품=실행clone SHA일치. 기존3,714파일 동일. 모델/FirstRoom 불변. 아래 동시 정산4파일 차이는 별도 보존.

## 직접 열람 및 산출물

- [실제 캡처·전후·재생 보고서](../reports/lem-motion-fixes.html)
- [같은 배율 대시 전후](../../evidence/lem-motion-fixes/dash-before-after-same-scale.png): 이전 대시검수와 현재 검수의 오른쪽80ms 실제 PNG를 동일 영역 crop. 확대 조작 없음.
- `evidence/lem-motion-fixes/native-v1/`: 8방향run/1·2타명중, 상하좌우대시 시퀀스·실제1배속GIF4개/60샘플, 양방향메일 PNG, 로그/모델/스프라이트경로·색·배율 기록.
- root가 up-run/down-run/up-dash80ms/up-attack1-contact 실제 원본을 직접 열어 방향·크기·파란색 제거·새 공격 사용을 확인했다.

GIF는 모델20ms 간격의 실제 PlayerLoop 카메라/HUD1920 PNG를 같은960×540으로 축소한1배속 재생이며 벽시계 녹화가 아니다. HP1000·적 위치/휴식 설정은 생성 전 검수 fixture다. 현재 본편맵 자연플레이 완주로 표현하지 않는다.

## 동시 작업 보존·한계

실행 후 비교에서 `DeliveryViewChapterStage.cs`, `GrowthUI/DeliveryReceipt04.cs`, `Redelivery/RedeliveryProduct.cs`, `Redelivery/Presentation.json`의 별도 정산 StageSummary 변경이 발견됐다. root는 수정/덮어쓰기하지 않았고 `concurrent-*.diff`와 `source-comparison-live.json`에 보존했다. 자체7파일은 그대로 일치한다. 이 정산4파일의 최신 내용을 이번 Play 검증 성공으로 확대하지 않는다. 통합에 즉시 전달했다.

물리기기·OS키보드/터치·전체 캠페인·모든 방/새 장애물 경계·성능·PCM 청취는 미실행. 소리는 제출 카운터 검증이다. 표준방 배율1에서 실제1.3을 검증했고 기존1-3 첫방0.5는 데이터 보존/수식 대조이며 해당 방을 새로 도보 완주하지 않았다.

공용 GAME/TASKS/다른 작업 문서는 변경하지 않았다. 통합 담당에게 인수와 최신 열람 링크 등록을 요청한다.
