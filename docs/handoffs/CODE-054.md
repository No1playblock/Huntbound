# CODE-054 창고 감독기실의 수문 경계 배치

## 결과

- 코딩대화 Codex, 2026-11-19 KST. 요청 상태 **통합 대기**.
- 기준: `D:/StealTheMove`, `develop`, `587bd3eccf48a95ee826664cc9880160c06860ba`와 CODE-053 인수 뒤 미커밋 결합판. [CODE-054 카드](../tasks/CODE-054.md), GAME, 코딩 역할·RPG README/content·AI_VERIFICATION_GUIDE와 ART-060 묶음05를 확인했다.
- 기존 본선 `MAIN_WH_BOSS`에 창고 바닥·수면·단면과 수문·난간을 연결했다. 중앙을 비워 기존 감독기 외형·보라 돌진·빨간 충격파가 읽히게 했다. 중앙 반송국 분류기·새 보스·새 상호작용은 추가하지 않았다.
- 코딩 자동화5-2는 일시중지 유지. 일회성 배정만 수행했다. 공유 에디터·씬·HUD·본선/정산 룰·GAME/TASKS·타 인계·APK는 수정/실행하지 않았다.

## 변경 파일과 연결

| 경로 | 변경 | 용도 |
|---|---|---|
| `Huntbound/Assets/Resources/Delivery/Environment/EnvironmentLayouts.json` | 수정 | 기존 목록에 `Delivery/Environment/WarehouseBoss` 추가 |
| 같은 폴더 `WarehouseBoss.json`, `.meta` | 생성 | `MAIN_WH_BOSS` 전용 배치 |
| 같은 폴더 `floodgate-sluice.png`, `.meta` | 생성 | ART-060 수문 원본 등록 |
| 같은 폴더 `floodgate-railing.png`, `.meta` | 생성 | ART-060 난간 원본 등록 |
| `evidence/CODE-054/` | 생성 | 변경 전 상태·diff·검사/복제 프로젝트·로그·캡처·저장 재로드/해시 |

제품은 catalog 한 파일 수정/새 파일6개이며 **런타임 C# 수정은 없다**. 기존 환경 부분 클래스의 방 선택·정렬·캐시 숨김을 재사용한다. 기존 PNG/meta GUID와 앞 방의 배치 데이터는 유지한다.

두 PNG는 ART-060 원본·manifest와 SHA 동일하다. Sprite Single/FullRect, Texture2D, PPU128, Bilinear/Clamp, sRGB, mipmap off, 무압축. 좌하단 피벗은 수문(320/768,32/768), 난간(.5,32/384)다. 수문은 손잡이로 외곽이 비대칭이므로 자동 중앙 피벗으로 바꾸지 않았다.

최종 수문은 **(-1.6,0,4.02), XY배율 .35**, 난간은 **(2.9,0,3.2), XY배율 .5**다. 월드 수직XY, 지면 접점 기반 정렬을 유지한다. 수문은 기존 보행 반경6×4의 후방 경계 바로 바깥에 고정하며 열림/수위 조절/새 통로 판정은 없다. 바닥12×8·수면20×16·앞 단면·계류 말뚝은 기존 창고 데이터를 재사용한다. 추가 콜라이더·광원·난간 상호작용은 없다.

## AI 작업·수정 판단

사용자/통합이 기존 감독기실 외곽과 두 공략·정산/귀환 검증을 지정했다. 코딩 AI가 등록·배치·격리 실행을 수행했고 하위 코딩 에이전트가 전용 검사 작성·읽기 전용 이미지 검토를 맡았다. 아트는 기존 납품 PNG를 그대로 사용했다. 사용자가 말하지 않은 채택 이유는 추측하지 않았다.

초기 수문(-.6,0,4.02), 배율.4의 앞 방→감독기실 진입20:9에서 손잡이가 우상단 버튼 뒤에 일부 숨었다. `inspect-regression/next-boss-20x9.png`와 그 폴더의 `WarehouseBoss.json`이 수정 전 증거다. 수문 X를 -1.6, XY배율을 .35로 바꾸고 같은 입구/두 화면비를 재검증했다. 최종 입구에서 수문 전체와 손잡이가 HUD·버튼 사이에 보였다. 카메라나 공유 HUD를 변경하지 않았다.

처음에는 Verification 출정의 완료/중복 정산만 확인했다. 이것만으로 정식 본선의 최초 해금 저장을 입증할 수 없으므로, 별도 신규 파일 프로필과 실제 본선 버튼을 사용하는 Product 검사를 추가했다. 새 프로필에는 모델 해금/수동 eligibility fixture를 적용하지 않고 두 번의 실제 전투 완주로 정산했다.

## 실제 검증

Unity6000.4.7f1/D3D11, **`evidence/CODE-054/Huntbound` 복제 프로젝트만** 실행했다. Play마다 경로 가드·전용 출력·`DeliveryPlayTestProfile.Prepare/Release`를 적용했다. 실제 사용자 저장에는 연결하지 않았다.

| 실행 | 결과 | 근거 |
|---|---|---|
| 수문/난간 Sprite 임포트·비대칭 피벗/Resources 로딩 | 2 PASS, 종료0 | `evidence/CODE-054/import.log`, `Code054Import.cs` |
| 최종 Product 본선 두 완주·난간 앞뒤·실제 파일 정산 | **450 PASS**, 카메라 기준점9,853회, PNG20장, 종료0 | `product-final.log`, `product-final/`, `Code054ProductBossPlay.cs` |
| 최종 인접 검수실→감독기실 환경 전환 회귀 | **269 PASS**, 카메라 기준점4,365회, PNG14장, 종료0 | `inspect-final.log`, `inspect-final/`, `Code054InspectRegression.cs` |
| 기존 별도 격자 보스 두 공략·귀환 회귀 | **62 PASS**, 종료0 | `grid-boss-regression.log`, `grid-boss-regression/`, `Code054GridBossRegression.cs` |
| 원본/기존 작업 보존 | 변경 전82개 중 catalog만 변경/81개 동일. 환경 파일+환경 코드 root/clone49/49 동일. 두 PNG 원본·manifest·등록 SHA 일치 | `baseline-comparison.json`, `verified-files.json`, `art-source-hashes.json` |

최종 Play 합계 **781 PASS = 450+269+62**. 위치 조정 전 검사와 사전 Verification 검사334개(`boss-v1.log`, PNG16장)는 이 합계에서 제외한다. 카운트는 assertion 수이며 사람의 터치 횟수가 아니다.

### 정식 본선과 저장

- 시작 도우미가 만든 사전 해금 fixture 프로필과 다른 GUID/파일을 `product-final/product-profile/` 아래에 새로 만들고 타이틀을 갱신했다. `runs=0`, `owned=0`, 격자 잠김/본선 가능 상태를 검사한 뒤 **실제 `warehouseMainStart` UI 콜백**으로 Product 출정을 시작했다. 프로필 위치는 `product-profile-location.txt`에 있다.
- 두 공략 모두 실제 모델 이동으로 D01→하역 통로 제압→D02→혼합방 제압→D03→검수실 제압→D04를 거쳤다. 보스 입구 HP/위치가 같음을 대조하고 기존 감독기의 HP120/가드48/원래 스프라이트를 검사했다. 적 HP·위치·스케줄·외형·정렬은 강제 변경하지 않았다.
- 기본 공략은 보스전 중 흡수/재발송0으로 승리했다. 두 번째는 실제 감독기 보라 돌진을 접촉 후보에서 흡수하고 착지·놓기/새 입력으로 재발송해 승리했다. 앞 방 공략에는 기존 흡수·재발송을 사용할 수 있다.
- 기존 `warehouseComplete` UI 콜백으로 정산했다. 첫 완료 `unlockGranted=true`, 두 번째 새 출정 완료 `false`, 둘 다 Product/본선/Completed·정식 unlock ID·배지 수량0/아이템 없음·보유량 불변을 확인했다. 같은 완료를 반복하면 false이고 저장 Snapshot이 바뀌지 않았다.
- 같은 실제 파일로 새 `DeliveryProgressIntegration`을 만들어 재로드했다. live Snapshot과 완전히 같고 **완료된 본선 기록2개, 해금 적용1회, `gridUnlocked=true`, 보유 배지0개**였다. `product-reload-after-1.json`, `product-reload-after-2.json`에 재로드 Snapshot을 보존했다. 두 번 모두 타이틀로 귀환해 첫 배달/본선 버튼과 해금된 격자 버튼 사용 가능을 확인했다.

### 화면·전환

Product 검사는 `view.enabled=true`, `Time.timeScale=0`에서 정상 Unity Update/패널 갱신을 유지하고 상태/해상도 변경 뒤10 Editor프레임을 기다린다. 모델 시간은 Step, 전투 명령은 합성 Flush, 버튼은 실제 UI 콜백을 합성 호출한다. 캡처 직전 별도 Render를 추가하지 않았다. 사람이 터치한 실시간 플레이로 표현하지 않는다.

입구·보라 돌진·빨간 고정 반경 충격파·흡수/재발송·완료를 각각1280×720/1600×720에서 캡처했다. 원래 warning pose/인스턴스별 봉투·위험 아이콘, 충격파 반경과 흡수 불가 속성도 대조했다. 중앙 반송국 분류기가 없고 추가 충돌이 없음을 검사했다. 두 번째 승리 후 완료 전에 난간 .15칸 뒤와 .7칸 앞으로 실제 이동해 양 화면비를 캡처하고 배우 앞뒤 정렬을 검사했다.

검수실 회귀 사본은 원래 CODE-053의 ‘감독기실 기본 바닥 복원’ 기대를 **새 수문 환경 활성/렌더러7개·기본 바닥 비활성**으로 바꿨다. 앞 방 캐시는 비활성임을 확인했다. 원본/타 작업 증거는 보존했다. 별도 격자 `WH_BOSS`에는 이번 본선 전용 배치를 연결하지 않으며 기존 격자 검사도 통과했다. 격자 사본은 기존 수동 Tick/Render·일부 직접 세션 재시작 검사를 유지하며, 정상 Update 증거는 Product 검사와 구분한다.

## 이미지 확인·남은 한계

- 본 코딩대화는 수정 전 입구20, `boss-v1` 입구20/충격파16, 최종 `product-final` 난간 뒤16·앞20·재발송 공략 완료20을 직접 열었다. 하위 검토자는 사전 지정5장과 최종 난간 앞뒤4장·두 예고 양 비율4장·기본/재발송 완료20 각1장도 직접 확인했다.
- 선택 캡처에서 기존 감독기 정체성·렘·빨간 원/사선·위험 아이콘과 보라 테두리/봉투가 구분되고 새 설비가 중앙 전투를 가리지 않았다. 난간 바로 뒤에서도 머리·얼굴·몸통·팔이 보이며 다리/발은 기둥·가로대에 부분적으로 가려진다. 난간 앞에서는 전신이 보인다. 전신 가림0이나 모든 이동 위치의 노출을 보장하지 않는다.
- **남은 소품/HUD 겹침:** `product-final/basic-completed-20x9.png`는 난간 오른쪽 상부 일부가 재시작 버튼 뒤에, `railing-front-20x9.png`와 `resend-completed-20x9.png`는 수문 왼쪽 상부 일부가 좌상단 HUD 뒤에 가려진다. 해당 캡처에서 렘·완료 문구/버튼은 읽히지만 모든 설비가 항상 HUD 밖이라고 보고하지 않는다. 기존 추적 카메라/공유 HUD를 바꾸거나 임의 소품 추적 이동 기능을 추가하지 않았다. 통합/아트 검수에서 이 잔여를 함께 검토한다.
- Unity 초기화의 기존 `UnityEditor.Search.SearchDatabase` `ArgumentOutOfRangeException`과 라이선스 handshake 진단이 로그에 있다. 최종 C# 컴파일 오류는 없고 검사 완료/각 종료0을 근거로 판정했다. 콘솔 오류0으로 보고하지 않는다.
- 모든 이동 위치의 접지/투명 픽셀 전수 측정, 물리 터치·실기기·저사양 성능·APK, 제빵소 완주 재검증은 미실행이다. 검증용 저장 외 실제 사용자 프로필을 시험하지 않았다.

## 통합 담당에게

1. catalog/새 JSON·PNG/meta를 한 묶음으로 검토하고 CODE-054 통합 대기 전환을 요청한다. 별도 씬 연결 없이 기존 본선 마지막 방에 표시된다.
2. 다음 우선순위는 위 잔여 소품/HUD 겹침에 대한 통합·아트 판단과 실제 단말에서 보스 대응·정산·타이틀 귀환 조작이다. 새 장소·보스·수문 작동/보상을 확대하지 않는다.
3. GAME/TASKS와 ART-060 채택 기록은 통합 담당이 갱신한다. 코딩 자동화5-2는 일시중지를 유지한다.
