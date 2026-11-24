# CODE-052 창고 검수실 앞의 분류 설비 배치

## 결과

- 코딩대화 Codex, 2026-11-19 KST. 요청 상태 **통합 대기**.
- 기준: `D:/StealTheMove`, `develop`, `587bd3eccf48a95ee826664cc9880160c06860ba`와 CODE-051 승인 뒤의 미커밋 결합판. [CODE-052 카드](../tasks/CODE-052.md), GAME, 코딩 역할·AI_VERIFICATION_GUIDE 및 ART-060 묶음04 인계를 읽었다.
- 기존 본선 `MAIN_WH_MIX`의 검수실 앞에 릴레이·컨베이어를 연결했다. 기존 창고 바닥·수면·앞 단면·계류 말뚝을 재사용했다. 방 이름·기존 적/공격·출구·보상·다음 방 진행은 유지한다.
- 자동화5-2는 중지 유지. 이번 일회성 배정만 수행했다. 공유 에디터·씬·HUD·전투 룰·GAME/TASKS·타 작업 인계·APK는 수정/실행하지 않았다.

## 변경 파일과 연결 방법

| 경로 | 변경 | 용도 |
|---|---|---|
| `Huntbound/Assets/Resources/Delivery/Environment/EnvironmentLayouts.json` | 수정 | 기존 두 창고 배치 뒤에 `Delivery/Environment/WarehouseMixed` 추가 |
| 같은 폴더 `WarehouseMixed.json`, `.meta` | 생성 | `MAIN_WH_MIX`에만 표시하는 배치 데이터 |
| 같은 폴더 `sorting-relay.png`, `.meta` | 생성 | ART-060 원본 릴레이 등록 |
| 같은 폴더 `sorting-conveyor.png`, `.meta` | 생성 | ART-060 원본 컨베이어 등록 |
| `evidence/CODE-052/` | 생성 | 변경 전 상태·검사 코드·격리 프로젝트·로그·캡처·해시 |

제품은 catalog 한 파일 수정과 새 파일6개다. 기존 환경 부분 클래스의 방별 표시·캐시 숨김·지면 정렬을 그대로 활용해 **런타임 C# 수정은 없다**. 기존 PNG와 meta GUID는 유지한다.

새 PNG는 ART-060 `sorting/` 원본과 manifest SHA-256이 일치한다. Sprite Single/FullRect, Texture2D, PPU128, Bilinear/Clamp, sRGB, mipmap off, 무압축. 좌하단 피벗은 릴레이(.5,.05), 컨베이어(.5,32/384)다. 두 설비는 월드 수직XY, 바닥/수면은 XZ다. 별도 콜라이더·광원·설비 작동/운반 기능은 없다.

최종 릴레이는 (-.9,0,2.9), XY배율 .3, 컨베이어는 (2.6,0,2.7), XY배율 .5다. 후방 장식으로 두고 중앙 전투와 기존 동쪽 문을 비운다. 배치 범위는 기존 반경6×4, 바닥12×8/수면20×16/앞 단면/말뚝은 하역 통로 데이터를 재사용했다. `Delivery sorting environment`는 방 이탈 시 숨겨진다.

## 발견·수정과 같은 조건 재검증

사용자/통합은 기존 방의 설비 배치와 두 화면비 검증을 지정했다. 코딩 AI가 데이터 연결·임포트·검증을 수행하고 하위 코딩 에이전트가 전용 검사 작성/읽기 전용 이미지 검토를 맡았다. 아트는 기존 납품 PNG를 그대로 사용했다. 사용자가 말하지 않은 판단 이유는 추측하지 않았다.

1. **초기 HUD 가림:** 릴레이(-4.4,0,2.6), 배율.5의 초기/경고16:9에서 상단이 기존 좌상단 HUD에 가렸다. `mixed-v1/`과 그곳의 `WarehouseMixed.json`을 보존했다. AI가 HUD/카메라 대신 위치를 (-.9,0,2.9)로 옮겼다. `mixed-final/` 양 화면비에서 설비 전체가 HUD 옆으로 드러났다.
2. **근접 후방 얼굴 가림:** 처음에는 설비 .7칸 뒤에서 머리/상체 일부가 보였지만, 검증을 .15칸 뒤로 강화하자 배율.5 릴레이가 렘 얼굴을 가려 모자만 보였다. `mixed-near/relay-behind-16x9.png`와 당시 JSON이 재현 증거다. 릴레이 XY배율을 .3으로 줄인 뒤 같은 .15칸 뒤·동일 카메라 조건을 재검증했다. `final/relay-behind-16x9.png`, `relay-behind-20x9.png`에서 얼굴 전체·목·어깨·재킷 상부·손이 드러난다. 하체와 발은 설비 뒤에 가려진다.

축소 릴레이는 발광관4개·계기판 행·종이의 큰 형태가 남는다. 작은 계기 눈금의 상세 판독을 승인한 것은 아니다. 컨베이어 바로 뒤에서는 머리·얼굴·상체가 보이고 하체/발 일부는 가려진다. 기존 정렬을 유지했으며 실루엣 투시나 캐릭터 상시 최상단 기능은 추가하지 않았다.

## 실제 검증

Unity6000.4.7f1/D3D11, **`evidence/CODE-052/Huntbound` 복제 프로젝트만** 실행했다. 모든 Play는 경로 가드와 `DeliveryPlayTestProfile.Prepare/Release`를 적용했고 전용 GUID 저장 파일/테스트 해금 fixture를 사용했다. 실제 사용자 저장은 연결하지 않았다.

| 실행 | 실제 결과 | 증거 |
|---|---|---|
| 새 설비 임포트·피벗/Resources 로딩 | 2 PASS, 종료0 | `evidence/CODE-052/import.log`, `Code052Import.cs` |
| 최종 혼합방 전용 검사 | **391 PASS**, 카메라 기준점3,124회, PNG18장, 종료0 | `final-play.log`, `final/`, `Code052MixedPlay.cs` |
| 창고 입구 회귀, 두 화면비12지점 | 24 PASS, 종료0 | `warehouse-entry.log`, `warehouse-entry/` |
| 제빵소 기존 배치·전투 표현 회귀, 두 화면비 | 441 PASS, PNG12장, 종료0 | `bakery-regression.log`, `bakery-regression/` |
| 보존 확인 | 변경 전72개 중 catalog만 변경, 나머지71개 동일. 최종 환경 파일+환경 코드 root/clone39/39 동일. 새 PNG2개 원본/manifest 해시 일치 | `baseline-comparison.json`, `verified-files.json`, `art-source-hashes.json` |

이번 검사 합계 **856 PASS = 391+24+441**. 수정 전 반복 실행은 합계에서 제외했다. 입구/제빵소 회귀 후 변경된 제품은 혼합방 JSON의 릴레이 위치/크기뿐이며, 해당 변경은 최종 혼합방391개에서 확인했다. 합계는 assertion 수이며 사람의 터치 횟수가 아니다.

최종 혼합방 실행은 검수용 출정 API로 기존 본선 입구를 연 뒤 **실제 이동으로 D01→하역 통로 제압→D02→검수실 앞**에 도달했다. 기존 적 시각·HP·위치는 바꾸지 않았다. 원래 봉인기의 빨간 원거리 예고와 순찰기의 보라 돌진 예고가 겹치는 시점을 기다려 두 화면비로 캡처했다. 실제 접촉 후보 흡수·착지·놓기/새 입력 재발송, 실제 혼합 적 제압으로 D03 개방, 각 설비 앞/뒤 이동, D03을 건너 **기존 `MAIN_WH_INSPECT`** 진입을 확인했다. 다음 방도 두 화면비로 캡처하고 sorting 환경이 숨겨짐을 검사했다. 전투 봇의 합성 모델 입력이며 사람이 직접 완주한 것으로 표현하지 않는다.

`view.enabled=true`, `Time.timeScale=0`에서 실제 Unity Update/패널 갱신을 유지하고 상태/해상도 변경 뒤10 Editor프레임을 기다렸다. Step/Flush로 모델 시간·명령을 주며 캡처 직전에 임의 Render를 추가하지 않았다. 렌더러 참조·배치/방향·깊이순서·피벗/PPU·무충돌·기존 추적 카메라와 실제 앞뒤 배우 정렬을 검사했다. 이는 정상 화면 갱신의 증거이며 전 구간 실제 시간 진행/물리 터치 검증은 아니다.

직접 연 캡처: 초기 `mixed-v1`의 두 예고16:9와 설비 뒤16/20, `mixed-final` 예고16/릴레이 뒤20, `mixed-near` 릴레이 뒤16/컨베이어 뒤20, 최종 `final` 릴레이 뒤16·예고20·컨베이어 앞16·다음 방20. 하위 검토자는 최종 초기/예고/릴레이 뒤 각각 양 화면비6장도 직접 확인했다. 빨간 사선과 보라 테두리/봉투, 배우·설비가 구분되며 예고끼리 교차하는 구간 자체는 남는다. 모든 픽셀·모든 이동 위치의 가림0을 주장하지 않는다.

## 재현 방법과 남은 범위

- 복제 프로젝트에 evidence의 전용 검사 코드를 넣은 상태에서 Unity `-batchmode -force-d3d11 -projectPath D:/StealTheMove/evidence/CODE-052/Huntbound -executeMethod Code052MixedPlay.Run -logFile <CODE-052 아래 새 로그>`로 실행한다. `DELIVERY_PLAY_EVIDENCE`는 같은 CODE-052 아래, Unity 프로젝트 밖의 새 출력 폴더로 지정한다. Play 종료는 검사 코드가 담당하므로 `-quit`는 사용하지 않는다.
- 원거리/근접 동시 예고 검사는 현재 원래 공격 스케줄에 맞춘다. 추후 시간 데이터가 바뀌면 테스트 시점도 검토해야 한다. 실제 UI 포인터·모바일 실기기·저사양 성능·전 이동 경로의 얼굴/접지 전수 검사·APK는 미실행이다.
- Unity 초기화 로그에 기존 `UnityEditor.Search.SearchDatabase`의 `ArgumentOutOfRangeException`과 라이선스 handshake 진단이 있다. 최종 C# 컴파일 오류는 없고 검사 완료/각 종료0으로 판정했다. 콘솔 오류0으로 보고하지 않는다.
- 이전 `evidence/INT-047/Int047CombatPlay.cs`와 CODE-051의 창고 전투 사본 `InspectAbsent()`는 다음 혼합방에 환경이 없다고 기대한다. 이번 승인된 환경 추가 뒤에는 그 **검사 기대가 오래된 것**이므로 통합 재실행 시 `WarehouseMixed` 활성/이전 배치 숨김 검사로 바꿔야 한다. 타 작업 증거 원본은 수정하지 않았다.

## 통합 담당에게

1. 위 catalog/새 JSON·PNG/meta를 한 묶음으로 검토하고 CODE-052 통합 대기 전환을 요청한다. 별도 씬 연결 없이 기존 본선 세 번째 방에서 표시된다.
2. 다음 우선순위는 아트 담당의 최종 상대 크기·접지 확인과 사람이 두 화면비에서 혼합 예고/문 접근을 조작해 보는 것이다. 미배정 장소·새 방·충돌/운반 기능을 확대하지 않는다.
3. GAME/TASKS 및 ART-060 채택 기록 갱신은 통합 담당에게 맡긴다. 코딩 자동화5-2는 중지 상태를 유지한다.
