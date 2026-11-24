# CODE-051 첫 배달 제빵소 골목 아트 연결

## 결과

- 작성: 코딩대화 Codex, 2026-11-19 KST. 요청 상태 **통합 대기**.
- 기준: `D:/StealTheMove`, `develop`, `587bd3eccf48a95ee826664cc9880160c06860ba` 및 기존 미커밋 결합판. [카드](../tasks/CODE-051.md), ART-060/061 인계와 GAME의 월드 수직 환경 규격을 따랐다.
- 첫 배달 한 방에 차양·모래주머니와 작은 벽돌 포장·따뜻한 제빵소 입면을 연결했다. 기존 전투·이동 경계·보상·카메라·HUD·미루 배달 흐름을 유지했다. 그림 속 닫힌 문은 장식이며 새 출구가 아니다.
- 자동화 5-2는 사용자 중지 지시에 따라 PAUSED 유지. ART-061 납품 후 받은 일회성 CODE-051 인계만 수행했다. 자동화 재개·OS 예약·공유 에디터 조작·APK 추출/배포는 하지 않았다.

## 변경 파일과 연결

| 경로 | 변경 | 역할 |
|---|---|---|
| `Huntbound/Assets/Scripts/Delivery/DeliveryViewEnvironment.cs` | 수정 | 단독 첫 배달 환경 로딩/표시를 기존 창고 방식에 추가 |
| `Huntbound/Assets/Resources/Delivery/Environment/EnvironmentLayouts.json` | 수정 | `standaloneLayout` 참조 추가, 기존 창고 목록 유지 |
| 같은 폴더 `BakeryFirstRoom.json`, `.meta` | 생성 | 배치·스케일·타일 크기·정렬을 데이터로 지정 |
| 같은 폴더 `bakery-awning.png`, `bakery-sandbags.png` 및 각각 `.meta` | 생성 | ART-060 원본 두 종 그대로 등록 |
| 같은 폴더 `bakery-floor-wet-brick.png`, `bakery-front-facade.png` 및 각각 `.meta` | 생성 | ART-061 원본 두 종 그대로 등록 |
| `evidence/CODE-051/` | 생성 | 변경 전 사본·diff·검사 코드·격리 프로젝트·로그·캡처·해시 |

제품은 위 2파일 수정/10파일 생성이다. `DeliveryView.cs`의 기존 Prepare/Render 호출을 재사용해 이 파일은 수정할 필요가 없었다. 창고 전용 코드·기존 환경 JSON/PNG/meta·USS·씬·공유 문서와 타 작업 인계는 수정하지 않았다.

`standalone`은 첫 배달과 창고의 문맥 혼용을 거부한다. 단독 배치는 빈 `roomIds`, 창고 배치는 기존 방 ID를 사용한다. 누락 자산·잘못된 배치/피벗 전제에 대한 기존 사전 로딩과 검증을 유지한다. `keepBaseFloor`는 소품만 확인할 때 기존 바닥을 남기는 용도이며 최종은 false다. 창고의 기본값 false와 미배치 방의 기존 바닥 복원 동작은 유지된다.

네 PNG는 Sprite Single/FullRect, PPU128, Bilinear, sRGB, mipmap off, 무압축으로 임포트했다. 바닥은 Repeat/XZ, 나머지는 Clamp/월드 수직XY다. 좌하단 정규화 피벗은 차양(.5,32/768), 모래주머니(.5,32/384), 바닥(.5,.5), 입면(.5,32/1024). 기존 GUID는 변경하지 않고 새 자산만 새 GUID를 부여했다.

최종 바닥 범위는 기존 반경 4.5×3에 맞는 9×6이다. 입면은 (.8,0,2.98), XY 스케일 .45, 차양은 (.3,0,2.93), XY 스케일 .4로 별도 배치한다. 깊이 차와 정렬 순서로 앞뒤를 구분한다. 모래주머니는 (-3.25,0,2.85), XY 스케일 .35의 경계 장식이다. 추가 콜라이더나 조명은 없다.

## AI 작업과 판단

- 사용자는 ART-060 소품부터 기존 바닥에 확인하고 ART-061 도착 뒤 연결하도록 범위를 지정했다. 아트 제작은 ART 담당 산출물을 사용했고 코딩 AI가 환경 로딩·배치 데이터·임포트·검증을 작성/실행했다. 사용자가 말하지 않은 채택 이유는 추측하지 않았다.
- 하위 코딩 에이전트는 전용 `Code051BakeryPlay.cs` 작성과 읽기 전용 검토를 맡았다. 제품 수정과 Unity 실행은 본 코딩대화가 단독 수행했다.
- AI가 첫 최종 캡처에서 입면 상단 잘림과 후방 바닥 틈을 관찰했다. 원본 아트·추적 카메라를 바꾸지 않고 입면/차양 크기를 .6→.45/.4, 접점 깊이를 3.2/3.15→2.98/2.93으로 수정했다. 선택한 최종 초기/예고/흡수/재발송 캡처에서 상단과 접점, 배우·HUD 분리를 확인했다.

## 실제 검증

Unity 6000.4.7f1, D3D11, `evidence/CODE-051/Huntbound` 복제 프로젝트만 실행했다. 각 Play는 `DeliveryPlayTestProfile.Prepare/Release`로 전용 GUID 저장 파일을 사용하며 실제 사용자 프로필에 연결하지 않는다. 대상 플랫폼 빌드는 실행하지 않았다.

| 검사 | 결과 | 근거 |
|---|---|---|
| 기존 바닥 + ART-060 소품, 1280×720/1600×720 | 261 PASS, 12 PNG. 진입/예고/흡수/착지/재발송/재시작 | `evidence/CODE-051/props-play-retry.log`, `props/` |
| 최종 네 자산 임포트·피벗·Sprite 로딩 | 4 PASS, 종료0 | `import-final.log`, `Code051Import.cs` |
| 최종 양 화면비, 정상 Update + timeScale0 | 441 PASS, 12 PNG. 실제 타이틀 버튼 진입, 원래 적 시계 1.2초 예고/2초 흡수 후보, 포인터 흡수·착지·새 입력 재발송·재시작·타이틀 복귀 | `final-play.log`, `final/`, `Code051BakeryPlay.cs` |
| 첫 배달 16:9 | 143 PASS. 기본/흡수 공략 승리 뒤 각각 배달 상태, 재시작·재진입·프레임/다중 공격 회귀 | `first-delivery-16x9-final.log`, `first-delivery-16x9-final/miru-delivered.png` |
| 첫 배달 20:9 | 143 PASS. 동일 완주·배달·재시작/입력 회귀 | `first-delivery-20x9.log`, `first-delivery-20x9/miru-delivered.png` |
| 창고 입구 양 화면비 12개 위치 캡처 | 24 PASS. 기존 입구/랙/수위표지/문 근접 배치 유지 | `warehouse-entry.log`, `warehouse-entry/measurements/` |
| 창고 하역 통로 양 화면비, 정상 Update | 119 PASS. 원래 적 둘 공략·보라 예고·흡수·재발송·출구·다음 혼합방. 라벨/버튼 측정51건 겹침0 | `warehouse-combat.log`, `warehouse-combat/rectangles.jsonl` |
| 원본/결합판 보존 | 등록 PNG4종 원본 SHA 일치. 환경 파일32개+환경 코드1개 root/clone 33/33 일치. 변경 전 해시25개 중 catalog만 변경, 나머지24개 그대로 | `art-source-hashes.json`, `verified-files.json`, `baseline-comparison.json` |

**최종 결합판 Play 합계 870 PASS = 441+143+143+24+119**. 소품만 연결한 중간 단계261개와 수정 전 실행은 이 합계에서 제외한다. 카운트는 assertion이며 사람이 터치한 횟수가 아니다.

새 제빵소 검사는 `view.enabled=true`, `Time.timeScale=0`, 실제 모델 시간 Step과 실제 UI 포인터를 사용하고 화면비/상태 변경 뒤 10 Editor 프레임을 기다린다. 렌더러 수·원본 참조·피벗/PPU·수직/수평 방향·배치/정렬·바닥 타일 범위·무충돌·추적 카메라/캐릭터 면을 반복 확인한다. 적 HP·위치·공격 시각을 이 검사에서 바꾸지 않았다.

기존 `DeliveryPlayVerify` 사본은 일부 고정 적 시각/다중 공격 fixture, 수동 Tick/Render 및 후반 정상 Update 검사를 포함한다. 실제 UI 콜백과 제압/배달 상태를 확인하지만 전 구간을 수동 조작이나 정상 실시간 플레이로 표현하지 않는다. 사본에 경로 가드·전용 프로필, 20:9 초기 타깃 선택, 특수 공략 후 Delivered 명시 assertion/캡처만 보강했다. 제품 Editor 검사 원본은 수정하지 않았다. 기존 검사 뒤쪽의 명시적인 화면비 전환도 남아 있으며 양 비율 완주는 각각 앞쪽 완주 구간에서 확인했다.

직접 연 이미지: `props/initial-16x9.png`, `final-v1/initial-16x9.png`, `final-v1/purple-warning-20x9.png`, 최종 `final/initial-16x9.png`, `absorbing-16x9.png`, `resending-20x9.png`, 미루 배달 양 비율, 창고 입구 초기16:9와 하역 경고20:9. 하위 검토자는 최종 초기16/경고20/흡수16도 직접 열었다. 선택 캡처에서 새 소품이 배우·예고를 가리지 않았고 보라선/검은 테두리가 포장과 구분됐다. 모든 이동 시점에 대한 가림0 승인은 아니다.

## 실패·수정 기록과 한계

- 첫 소품 Play 시도는 테스트 사본 경로 검사에 잘못 이스케이프한 C# 문자 리터럴 때문에 컴파일 실패했다(`props-play.log`). 경로 구분자 API로 고쳐 재실행한 `props-play-retry.log`는 종료0/261 PASS다. 제품 코드 오류로 분류하지 않는다.
- `final-v1/`은 상단 잘림/바닥 틈 수정 전 증거이며 최종 채택본은 `final/`이다. 초기 화면은 같은 조건으로 비교했다. 최종 미루 배달 캡처에서 추적 카메라가 렘을 따라 오른쪽으로 이동하므로 입면 일부가 HUD/화면 밖에 있는 것은 남는다. 카메라를 고정하거나 HUD를 바꾸지 않았다.
- Unity 시작 로그에 `UnityEditor.Search.SearchDatabase`의 기존 `ArgumentOutOfRangeException`과 라이선스 초기 handshake 진단이 있다. 이후 테스트가 완료되고 각 종료0임을 근거로 판정했으며 콘솔 오류0으로 보고하지 않는다. 신규 C# 컴파일 오류는 최종 실행에서 없었다.
- 바닥 포장에는 반복감이 있다. 현재 두 해상도 선택 캡처에서 확인했으며 모든 모바일 해상도의 모아레/성능, 실제 터치 체감, 전 이동 위치의 투명 경계/접지, Android 실기기·APK는 미검증이다. 새 그림 속 문에 상호작용이나 별도 미루 인물을 추가하지 않았다.

## 통합 담당에게

1. `BakeryFirstRoom` 및 네 PNG/meta를 포함한 위 환경 변경을 한 묶음으로 검토한다. 별도 씬·프리팹 연결은 필요 없고 기존 타이틀 첫 배달 진입으로 표시된다.
2. [CODE-051 카드](../tasks/CODE-051.md)의 통합 검수를 요청한다. TASKS/GAME과 ART-061 채택 상태 갱신은 통합 담당에게 맡긴다.
3. 다음 우선순위는 아트 담당의 최종 접지·포장 반복감 검수와 실제 터치 플레이다. 승인 범위 없이 새 장소/방/충돌/문 기능을 늘리지 않는다. 자동화5-2는 중지 상태를 유지한다.
