# INT-090 첫 방 실제 구현 인계

## 결과
- 작성: Codex 코딩 담당, 2026-11-23. 상태: 통합 대기. `docs/tasks/INT-090.md` 마지막 절과 통합의 직접 배정에 따라 MAIN_1_3/D66_13_R1만 변경했다.
- `D:/StealTheMove`, develop, 기존 dirty와 사용자 저장 보존. 기준 커밋/최종 제품·검증 사본 SHA는 `evidence/INT-090/room-one/source-protection.json` 참조. GAME/TASKS/공용 카드/다른 방 파일 미수정.
- 승인 그림 한 장을 배경으로 붙이지 않았다. 5단계 독립 레이어/총 45개 SpriteRenderer로 바닥·절단 단면, 안개, 정면 입면, 가로등/전신주/배관/자루/상자, 동쪽 돌길/등을 배치했다. 43개 중간판/44개 통로 안개 중간판과 최종45개를 혼동하지 않는다.
- R1 렘의 표시 XY 월드 배율은 기존 .3→.15(정확0.5). 발 피벗/스프라이트 원본/공격·충돌 수치·카메라 추적 공식은 그대로이며 R2에서 .3으로 돌아온다.
- 정상 전투로 기존 두 48HP 순찰기를 처치하고, 클리어 후 공격·회피 사용, 오른쪽 실제 걷기 입력으로 제품 StepChapterStage→AtDoor→EnterDoor를 통해 R2에 도착했다. 도착 API를 검수 도구에서 직접 호출하지 않았다.

## 변경 파일과 연결
- `Huntbound/Assets/Scripts/Delivery/DeliveryViewEnvironment.cs`
- `Huntbound/Assets/Scripts/Delivery/DeliveryViewChapterStage.cs`
- `Huntbound/Assets/Resources/Delivery/ChapterStages/Environment-D66_13_R1.json`
- `Huntbound/Assets/Resources/Delivery/ChapterStages/Scenery/RoomOne090-01-floor.json`
- `Huntbound/Assets/Resources/Delivery/ChapterStages/Scenery/RoomOne090-02-outer-mist.json`
- `Huntbound/Assets/Resources/Delivery/ChapterStages/Scenery/RoomOne090-03-frontage.json`
- `Huntbound/Assets/Resources/Delivery/ChapterStages/Scenery/RoomOne090-04-props.json`
- `Huntbound/Assets/Resources/Delivery/ChapterStages/Scenery/RoomOne090-05-east-passage.json`
- `Huntbound/Assets/Resources/Delivery/ChapterStages/Scenery/RoomOne090PassageFade.shader`
- `Huntbound/Assets/Resources/Delivery/Environment/INT090RoomOne/low-fog.png`
- `Huntbound/Assets/Resources/Delivery/Environment/INT090RoomOne.meta`

- 새 JSON 5개·돌길 표시 shader 1개·안개 PNG와 해당 신규 메타/폴더 메타를 생성했다. 기존 제품 메타3개 바이트 동일. 이미지 원본/GUID를 덮어쓰거나 재생성하지 않았다.
- `Environment-D66_13_R1`이 새 레이어만 참조한다. 공유 CanalAndQuay/DikeApproach/EastPassage 및 R2는 그대로다. 단계 순서: 01-floor →02-outer-mist →03-frontage →04-props →05-east-passage.
- `DeliveryViewEnvironment.cs`: 옵트인 cropSource+sourceRectTopLeft/개별 tint/방 배경색/통로 표시 알파 읽기. 기존 JSON은 cropSource=false, tint=white, playerVisualScale=1, fade 없음으로 동작한다. 런타임 크롭 Sprite와 표시 Material은 기존 수명 정리에 등록해 해제한다.
- `DeliveryViewChapterStage.cs`: 현재 방 환경의 playerVisualScale만 PlayerSprite에 적용한다. 모델 config.playerScale/카메라/충돌/스폰/적은 고치지 않았다.
- 정면 입면은 기존 west-relay-block의 정면 창문 행(x400,y210,w928,h280)만 runtime Sprite.Create로 사용하며, 지붕/옆면/가게 내부는 표시하지 않는다. 원본 PNG 변경 없음.
- `low-fog.png`는 통합이 전달한 실제 투명 원본(2172×724)을 제품에 바이트 동일 등록했다. 초안 soft-shadow/MistMask shader는 최종 채택하지 않았다. Importer PPU128/alpha사용/NPOTNone/max4096/Clamp, 새GUID를 사용한다.
- 최종 PassageFade shader는 안개 원화가 아니라 돌길 한 요소의 표시 끝 처리다. tiled UV가 아닌 실제 world X=7부터8.8까지 alpha만 줄여 돌길 끝이 낮은 안개 뒤에서 사라지게 했다. 문 판정(5)은 이 구간 이전이므로 전투/출입/충돌에는 영향 없다. 해당 shader 참조가 없는 모든 기존 환경은 기존 표시를 사용한다.

## 실제 검증과 실측
전용 `evidence/CODE-113/Huntbound`, Unity6000.4.7f1/D3D11/1920×1080 batch Play. 공유 Editor 미조작. 기존 CODE110 growth와 locked-chapter(메인1-2 완료/1-3 미완료) fixture를 읽어 새 메모리 저장소에 설치했다. 실제 사용자 저장 접근/변경 없음.

| 행동 | 실제 결과 | 근거 (`evidence/INT-090/room-one/` 기준) |
|---|---|---|
| 변경 전 실제 전투와 출구 | exit0 / 53검사 / 1208시뮬레이션 step | before/result.json, before.log |
| 최종 실제 전투와 출구 | exit0 / 53검사 / 1208시뮬레이션 step | after/result.json, after.log |
| 1-3 실제 factory→두 적 처치 | 정상 Won/증명1회/RoomCleared, 강제 피해·승리·좌표 setter 없음 | 01/02/03 PNG·JSON, movement 로그 |
| 클리어 후 공격/회피 | 기존 제품 입력 수락 | result assertions |
| 오른쪽 걷기→D69_13_D1→R2 | 실제 트리거 전 x≈4.575를 찍고 오른쪽 이동으로 전환, (-5,0) 도착 | 04/05/06 PNG·JSON |
| 보유품/강화/재료·영수증 | growth/equipment/repeat/B/C 원문 동일, 실제 전투·이동 중 새 지급 없음 | result assertions, growthWrites0/equipmentWrites0 |
| R2 보호 | 환경·정의 SHA 동일, 도착 PNG가 변경 전과 바이트까지 동일 | source-protection.json, 06 비교 |
| 180도/거리1.5/echo0.9 | 유지 | 실행 assertions, 보호 SHA |

- 실제 통로 밝은 바닥: x4.5~8.8, z±.75. 기존 문 판정은 중심(5,0), x4.8~5.2/z±.6으로 밝은 바닥 안에 완전히 들어온다. 바닥 끝 x6 또는 돌길 끝 x8.8에 도달해야 전환된다고 해석하지 않는다. 기존 계약상 문 중심에서 이미 다음 방으로 넘어간다.
- `room-one-measurements.json`에 바닥/트리거 범위와 화면 투영을 기록했다. 각 snapshot의 doorProjected는 실제 판정 범위를 그 카메라에서 투영한 값이다.
- 표시 scale XY는 정확 .5. 검수 도구의 renderer **월드 AABB** 투영 비율은 폭0.47718, 높이0.49971; 이는 투명 픽셀을 제외한 실제 그림 픽셀 측정이 아니므로 화면 픽셀 폭도 정확 .5라고 보고하지 않는다.
- 카메라 FOV48/각60/거리9와 기존 플레이어 추적 공식, 지면 발 transform/PPU/원본 pivot 유지. 레이어에 Collider를 추가하지 않았다. 충돌 계약 자체는 기존 Stage13/INT077 정의 SHA로 보호했다.

## 버그·실패와 수정
- 검수 첫 초안이 chapter14의 이미 완료한1-3을 시작해 제품이 정상 거부했다. 미완료/해금된 locked-chapter fixture로 도구를 고쳤다. `rejected-complete-fixture` 보존.
- R2 검수 기대값이 오래된 patrol48이어서 현재 확정 INT077 집게기60을 오판했다. 현재 실제 CurrentRoom 정의를 비교하도록 도구만 수정했다. `rejected-old-r2-expectation` 보존. 제품 배치/체력 변경 없음.
- crop reference가 누락된 기존 JSON도 JsonUtility에서 0크기 객체로 생성돼 최초 Play가 실패했다. 명시적 cropSource 옵트인으로 고쳐 기존 방은 검사를 적용하지 않고, 필요한 정면입면에만 true로 연결했다. `rejected-implicit-crop` 보존; 최종 R2 PNG 동일로 호환 재검증.
- 첫 실제 렌더에서 입면 창문 일부 잘림/전면 단면 얇음과 통로 끝 hardedge를 발견했다. 배치 데이터만 조정해 창문 노출·단면·안개 겹침을 수정했다. `intermediate-*`는 최종 결과로 계산하지 않는다. 최종 after에서 같은 정상 전투/도보 흐름을 다시 실행했다.

## AI 작업과 판단
사용자는 승인 목업·분리 배치·첫 방 렘50%·정상 전투 후 오른쪽 도보 도착을 확정했다. Codex가 기존 에셋 감사/표시 로직·배치 데이터/격리 Play 도구 작성과 실제 실행·캡처 검토를 했다. 독립 감사 에이전트는 읽기전용 이미지·SHA 대조와 통로 끝 시각 결함 지적을 맡았다. 사용한 도구는 shell/apply_patch/Unity Editor/Python이고 확인 가능한 모델명은 미확인이다. 새 배경 원화를 제가 생성했다고 보고하지 않는다. 안개 원화 제작자는 통합/아트이며 이 작업은 제품 등록·배치다.

## 통합·한계·다음 우선순위
- 제품 연결은 저장됐다. HTML `docs/reports/INT-090-room-one.html`과 final-review 및 source-protection/measurements를 대조하고 공용 작업표에 통합 대기를 반영해 주세요. ArtLibrary의 기존 INT090 항목에 실제 Unity 적용 보고서와 안개 제품 경로 연결을 통합에 제안한다.
- 기존 승인 분리 석재/금속 단면/소품을 재사용해 구성했다. 목업의 불규칙한 젖은 돌·물반사·모든 손그림 디테일을 새 원화로 완전히 재제작한 결과는 아니다. 규칙적 slate는 .5 tile scale로 작게 반복했다.
- 카메라 추적을 보존했으므로 목업처럼 방 전체가 항상 한 화면에 들어오는 고정 구도가 아니다. 플레이어 위치에 따라 상단 입면/전면 단면 일부가 프레임 밖으로 나갈 수 있다. 이동 경로 실측과 승인 정지 목업을 구분한다.
- 이번은 합성 이동/실제 제품 모델 기반 Editor Play. 물리 단말 터치·다른 해상도·Android/APK·R2 전투/1-3 전체 정산·모든 다른 방 회귀는 미검증/범위 밖이다. 사용자 실제 저장을 사용하지 않았다.
- 다음 우선순위는 통합과 사용자 실제 화면 검토. 다른 다섯 스테이지나 R2 환경으로 확장하지 않았다. 자동화/APK 없음.
