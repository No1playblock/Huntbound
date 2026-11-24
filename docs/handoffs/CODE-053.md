# CODE-053 창고 검수실의 수령 기록 환경 배치

## 결과

- 코딩대화 Codex, 2026-11-19 KST. 요청 상태 **통합 대기**.
- 기준: `D:/StealTheMove`, `develop`, `587bd3eccf48a95ee826664cc9880160c06860ba`와 CODE-052 인수 뒤의 기존 미커밋 결합판. [CODE-053 카드](../tasks/CODE-053.md), GAME, 코딩 역할·AI_VERIFICATION_GUIDE와 ART-060 장부함 인계를 확인했다.
- 기존 본선 `MAIN_WH_INSPECT`에 장부함을 후방 장식으로 연결했다. 창고 바닥·수면·단면·계류 말뚝을 재사용하며 기존 세 적/전투·수령 기록 목표·D04/감독기실 진행을 유지했다.
- 자동화5-2는 일시중지 유지. 이번 일회성 배정만 수행했다. 공유 에디터·씬·HUD·전투 룰·GAME/TASKS·타 인계·APK는 수정/실행하지 않았다.

## 변경 파일과 연결

| 경로 | 변경 | 용도 |
|---|---|---|
| `Huntbound/Assets/Resources/Delivery/Environment/EnvironmentLayouts.json` | 수정 | 기존 목록에 `Delivery/Environment/WarehouseInspect` 추가 |
| 같은 폴더 `WarehouseInspect.json`, `.meta` | 생성 | `MAIN_WH_INSPECT` 전용 배치 |
| 같은 폴더 `central-ledger.png`, `.meta` | 생성 | ART-060 장부함 원본 등록 |
| `evidence/CODE-053/` | 생성 | 변경 전 상태·diff·검사/복제 프로젝트·로그·캡처·해시 |

제품은 catalog 한 파일 수정/새 파일4개이며 **런타임 C# 수정은 없다**. 기존 환경 부분 클래스와 호출을 그대로 사용한다. 이전 PNG/meta GUID·기존 방 환경 데이터는 유지했다.

장부함은 ART-060 `central/central-ledger.png`와 byte/SHA 동일하다. Sprite Single/FullRect, Texture2D, PPU128, Bilinear/Clamp, sRGB, mipmap off, 무압축. 좌하단 피벗(.5,32/768), 월드 수직XY, 배치(-.9,0,2.9), XY배율 .3, 깊이 정렬 기준100→실제71이다. 바닥/수면은 XZ다. `Delivery ledger environment`는 기존 반경6×4에 바닥12×8·수면20×16·앞 단면·말뚝을 표시한다. 장부함에는 콜라이더·상호작용·기록 획득·보상 기능을 부여하지 않았다.

사용자/통합이 기존 검수실 후방 장식과 검증 범위를 지정했다. 코딩 AI가 등록·배치·격리 실행을 수행하고 하위 코딩 에이전트가 전용 검사 작성과 읽기 전용 이미지 검토를 맡았다. CODE-052의 근접 후방 가림 사례를 반영해 .3 배율로 시작했다. 이번 장부함은 선택 캡처에서 얼굴 전체로 렘을 식별할 수 있어 추가 제품 조정은 하지 않았다. 사용자가 말하지 않은 채택 이유는 추측하지 않았다.

## 실제 검증

Unity6000.4.7f1/D3D11, **`evidence/CODE-053/Huntbound` 복제 프로젝트만** 실행했다. 경로 가드와 `DeliveryPlayTestProfile.Prepare/Release`로 전용 GUID 저장/테스트 해금 fixture를 사용했으며 실제 사용자 저장에는 연결하지 않았다.

| 실행 | 결과 | 근거 |
|---|---|---|
| 장부함 Sprite 임포트·피벗/Resources 로딩 | 1 PASS, 종료0 | `evidence/CODE-053/import.log`, `Code053Import.cs` |
| 검수실 전용 양 화면비 Play | **267 PASS**, 카메라 기준점4,365회, PNG14장, 종료0 | `inspect-final.log`, `inspect-final/`, `Code053InspectPlay.cs` |
| CODE-052 검사 사본의 혼합방·새 검수실 전환 회귀 | **393 PASS**, 카메라 기준점3,124회, PNG18장, 종료0 | `mixed-regression.log`, `mixed-regression/`, `Code053MixedRegression.cs` |
| 원본과 기존 작업 보존 | 변경 전78개 중 catalog만 변경/77개 동일. 환경 파일+환경 코드 root/clone43/43 동일. 장부함 원본·manifest·등록 PNG SHA 일치 | `baseline-comparison.json`, `verified-files.json`, `art-source-hashes.json` |

이번 Play 합계 **660 PASS = 267+393**. 실패 후 수정한 검사의 이전 실행은 합계에서 제외했다. 카운트는 assertion 수이며 사람의 터치 횟수가 아니다.

검수용 출정 API로 기존 본선 입구를 연 뒤 실제 모델 이동으로 D01→하역 통로 제압→D02→혼합방 제압→D03→검수실에 진입했다. 세 적의 원래 HP·위치·공격 시각을 바꾸지 않고 빨간 원거리/보라 돌진 예고가 함께 나타나는 시점을 두 화면비로 캡처했다. 실제 접촉 후보 흡수·착지·놓기/새 입력 재발송, 검수실 제압과 D04 개방, 기존 `clearedObjective` 문구 일치, 장부함 .15칸 뒤/.7칸 앞 이동을 확인했다. 실제 D04를 건너 `MAIN_WH_BOSS` 진입을 두 화면비로 캡처하고 이전 환경 캐시 비활성·기존 바닥 복원을 검사했다. 감독기 전투 완료는 이번 검증 범위가 아니다.

`view.enabled=true`, `Time.timeScale=0`에서 Unity Update/패널 갱신을 유지하고 상태/해상도 변경 뒤10 Editor프레임을 기다렸다. 모델 시간은 Step, 입력은 합성 Flush 명령으로 진행했다. 캡처 직전 별도 Render를 추가하지 않았다. 데이터 참조·수직/수평 방향·정렬·피벗/PPU·타일 범위·무충돌·기존 추적 카메라·실제 배우 앞뒤 정렬을 검사했다. 정상 화면 갱신의 증거이며 사람이 조작한 전 구간 실시간 플레이는 아니다.

회귀 사본은 CODE-052의 원본 증거를 보존한 채 이번 경로/클래스/프로필로 이식했다. 혼합방의 기존 검사에 더해 다음 검수실에서 **장부함 환경 활성·렌더러6개·기존 기본 바닥 비활성**을 명시적으로 검사한다. 기존 검사/타 작업 파일은 수정하지 않았다.

## 직접 이미지 확인과 한계

- 본 코딩대화는 `inspect-v1`의 예고16/재발송20, 최종 `inspect-final` 장부함 바로 뒤16·앞20·예고20·다음 감독기실16, 회귀 사본의 새 검수실20을 직접 열었다. 하위 검토자는 최종 장부함 뒤/예고의 양 화면비4장도 직접 확인했다.
- 장부함은 초기/예고에서 HUD 옆에 분리되며 렘과 적3기의 머리·몸통, 빨간 사선/위험 아이콘과 보라 테두리/봉투가 구분된다. 바로 뒤에서는 **모자·얼굴 전체·목 윗부분**이 보인다. 몸통·팔다리는 대부분 가려지므로 상체/전신 노출을 승인하지 않는다.
- 긴 빨간 예고가 조작 영역/화면 아래로 이어지는 장면, 공격 중 적과 렘이 서로 겹치는 장면은 기존 공격/배우 배치에 따른다. 새 장부함의 가림과 구분하며 이번 카드 범위에서 HUD·전투 기하를 바꾸지 않았다.
- 모든 이동 위치의 불투명 픽셀·접지·가림 전수 측정, 실제 터치 체감·Android 실기기·성능·APK는 미실행이다. 제빵소 완주/감독기 제압·정산은 이번에 재실행하지 않았다.

## 검사 실패·수정 기록

첫 실행 `inspect-v1.log`는 검수실 제압/D04 개방까지174개를 통과한 뒤 검증 코드의 목표 라벨 조회에서 NullReferenceException으로 종료1이었다. 일반 첫 배달 이름 `deliveryMessage`를 사용했으나 검수 출정은 `DeliveryViewWarehouse.cs`의 기존 ProgressBinding 분기에서 이름을 `warehouseProgressResult`로 바꾼다. 검증 사본만 실제 이름과 null 안전 비교로 수정했다. `inspect-v1/Code053InspectPlay.cs`에 수정 전 검증 코드를 보존했다. 같은 조건 재실행은267 PASS/종료0이다. 제품 버그나 제품 수정으로 분류하지 않는다.

Unity 초기화 로그에 기존 `UnityEditor.Search.SearchDatabase`의 `ArgumentOutOfRangeException`과 라이선스 handshake 진단이 있다. 최종 C# 컴파일 오류는 없고 검사 완료/각 종료0을 근거로 판정했다. 콘솔 오류0으로 보고하지 않는다.

## 통합 담당에게

1. 위 catalog/새 JSON·PNG/meta를 한 묶음으로 검토하고 CODE-053 통합 대기 전환을 요청한다. 별도 씬 연결 없이 기존 본선 네 번째 방에서 표시된다.
2. 다음 우선순위는 장부함 상대 크기·가림에 대한 아트 검수와 실제 단말에서 세 적의 예고/감독기실 문 접근 조작이다. 별도 장소·새 상호작용·보상을 확대하지 않는다.
3. GAME/TASKS 및 ART-060 채택 기록은 통합 담당이 갱신한다. 코딩 자동화5-2는 일시중지 상태를 유지한다.
