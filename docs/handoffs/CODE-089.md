# CODE-089 회수봉 활성 아트 제품 통합

**최신 ART-070 후속 결과: 방향별 실제 렌더·판정·조작 회귀 확인 후 제품 사거리1.5를 채택했다. 아래 첫 회차의1.2 유지/보류 기록은 당시 결과이며, 최신 근거는 문서 마지막 ART-070 절을 따른다. 통합 검토 대기다.**

## ART-068 회차 결과와 인수 범위 (이전)

2026-11-20 KST, 전투시스템 Codex. 기준 `D:/StealTheMove`, develop `587bd3e` 위 기존 변경을 보존했다. 요청 상태: **아트 연결 통합 대기 / 사거리1.5 채택 보류**. [CODE-089 카드](../tasks/CODE-089.md), [ART-068](ART-068.md), [CODE-079](CODE-079.md)를 기준으로 작업했다.

ART-068의 활성 캐릭터38PNG와 갈고리 앞 레이어2장을 제품의 기존 리소스 경로에 교체했다. 기존 GUID40개·PPU100을 유지하고 896×640·발 피벗(427,566), Unity 하단좌표(427,74)/정규(.4765625,.115625)를 함께 적용했다. 갈고리ROI2개·실제 흡수 투입구10점을 병합했다.

**제품 사거리는1.2를 유지한다.** 후보1.5는 가로 접점은 맞지만 ±45도에서 논리 명중과 갈고리 픽셀이 분리돼 보여 제품에 채택하지 않았다. 수락 조건을 완화하거나 피해·각도·적 위치를 바꿔 통과시키지 않았다. 아트 연결과 전체 방향 접점/사거리 채택은 별도 결과다.

## 변경 파일·백업

| 변경 | 내용 |
| --- | --- |
| ART-068 CSV의 `Delivery/Art/lem-attack-*`, `lem-walk-*`, `Absorption/lem-guard/lem-flip-*` PNG38개 및 기존 meta | 원본 그대로 교체. meta에서 피벗만 수정하고 GUID/PPU·기타 임포트 설정 보존 |
| 기존 `lem-stamp-front-hit01/02.png` 및 meta | 새 갈고리 레이어로 교체. ID는 유지, 같은896캔버스/피벗 |
| `Assets/Resources/Delivery/FirstRoom.json` | `attack`/`instructions`의 회수봉 표시와 `absorbArt.slotAnchors`10점만 변경. range1.2·poseStarts·heightBaked·입자6경로/시각·피해/속도/입력은 그대로 |
| `Assets/Resources/Delivery/LemMotion.json` | regions만 `[779,336..855,402]`, `[723,346..799,419]`로 변경 |

`DeliveryViewLemMotion.cs`는 픽셀좌표를 실제 sprite rect/pivot/PPU로 변환하므로 코드 수정 없이 새 ROI를 사용했다. `DeliveryView.cs`도 수정하지 않았다. 예전 파일명의 stamp는 기존 Resource ID 보존이며 소인봉 그림을 다시 사용한다는 뜻이 아니다. 성장 품목 ID·옛 저장 이름은 일괄 변경하지 않았다.

백업은 [before](../../evidence/CODE-089/before/), [작업 전 해시](../../evidence/CODE-089/before-hashes.json)에 있다. PNG/meta80개+설정2개+읽기 전용 모션 코드1개, 총83파일을 보존했다. 실제 변경은82파일이다. [검증 파일](../../evidence/CODE-089/verified-files.json)의 제품/최종 격리본83개가 모두 일치한다. [계약 대조](../../evidence/CODE-089/contracts.json)에 GUID40개 일치와 FirstRoom의 세 필드 변경만 기록했다. ART-068 원본 폴더는 시작/종료 해시 변경0이다.

## 사거리 판단과 실제 화면

1.5 후보에서 현재60도 카메라·좌우·16:9/20:9의 두 명중컷을 실제 렌더했다. 새 원화의 갈고리ROI 알파와 적 원화 알파를 각 Sprite의 실제 transform 및 카메라로 투영해 겹침/최소 간격을 기록했다. 접촉 FX·흰 점멸을 접점 측정의 대용으로 쓰지 않았다. 이는 뼈대/3D 물리 접촉 판정이 아닌 화면상 불투명 픽셀 비교다.

- 수평0도·거리1.49/1.50의1/2타는 겹침이 있다. [수평2타1.50](../../evidence/CODE-089/hook-candidate/hit2-1280-1-1.50-0.png)를 직접 열었다.
- ±45도·거리1.49는 약18.71~23.80px,1.50은 약19.17~24.25px의 간격이 남고 겹치지 않는다. [좌향 사선1타1.50](../../evidence/CODE-089/hook-candidate/hit1-1600--1-1.50--45.png)를 직접 열어 봉 끝과 피격 적이 떨어져 있음을 확인했다. 해당 값은 이번 캡처 조건의 측정이며 전 해상도 일반화는 아니다.
- 수평1.51에서는 논리 비명중이어도 큰 적의 그림과 무기가 겹칠 수 있다. 기존 판정은 적 발 중심 거리이며 몸 외곽 충돌로 바꾸지 않았다. 화면 알파 겹침을 곧바로 논리 명중 조건으로 사용하지 않는다.
- [후보/제품 전체 접점 결과](../../evidence/CODE-089/verification-summary.json), 각 `hook-candidate/result.json`·`hook-product/result.json`에1.0/1.19/1.20/1.21/1.49/1.50/1.51, 좌우·0/±45도·각 타·여러 적의 표본이 있다. 기본1.2도 모든 사선의 시각 일치를 해결한 것으로 올리지 않는다.

따라서 이번 작업에서 사거리 확대는 **미채택**이다. [range-decision.json](../../evidence/CODE-089/range-decision.json)에 근거를 남겼다. 다음 아트/표현 카드는 XZ 전후 방향을 포함한 공격 자세/궤적을 어떻게 보여 줄지 정한 뒤 같은 표본으로 재검수해야 한다. 현재 범위·각도를 임의 축소하거나 적/표시 루트를 당기는 우회는 하지 않는다. 기존 C07 전체 시각 접촉도 해결로 처리하지 않는다.

## 실제 실행과 확인 수준

Unity6000.4.7f1의 **별도 `evidence/CODE-089/Huntbound`**에서 batch/D3D11·worker2로 실행했다. 공유 에디터/MCP·APK는 사용하지 않았다. 새 프로필/성장·중앙 파일은 각 evidence 하위로 주입했고 기존 PlayerPrefs 키는 읽기 전후 비교만 수행했다. CODE-087의 제품 파일은 수정하지 않았고 해당 UI를 별도 검수 대상으로 실행하지 않았다.

| 조건/실행 | 결과 |
| --- | --- |
| 후보1.5 `Code089ProductPlay.Run` | 첫 배달·첫 완료/장착/정비·새 출정 기본12→15·흡수/발송 회귀208 PASS, 종료0. `candidate.log`, `candidate/result.json` |
| 최초 원화 접점 검사 |249개 확인 뒤 명목1.50 좌향 경계에서 기대 피해수 불일치, 종료2. `hook.log`, `hook/result.json`. 아래 원점 fixture 보완으로 분리 |
| 후보1.5 `HookArt089Play.Run` | 임포트·ROI·앵커·거리/방향·입력/정리1079 PASS, 종료0. **시각 간격은 보고값이며 자동 통과 항목 아님** |
| 최종 제품과 동일한1.2 `HookArt089Play.Run` |1007 PASS, 종료0. `hook-product.log`·`hook-product/result.json`, 실제 렌더203PNG |
| 최종 제품1.2 `Code089ProductPlay.Run` |213 PASS, 종료0. `product.log`·`product/result.json`. 기본HP12/정비 후15 및 별도 재발송HP24 실적용 |
| 최종 범위 규칙 | 기존1.2/후보1.5·거리/각도 경계·1/2적·좌우·피해12/15 비교2144 PASS. `product/range-rules.json`. 후보 실행의 같은 검사를 중복 합산하지 않음 |

모든 종료 코드는 각 `.exit`, 최종 요약은 [verification-summary.json](../../evidence/CODE-089/verification-summary.json)이다. 원본 규칙은 CODE-079 하네스를 새 작업 경로로 복제해 사용했다. 검사 보조 에이전트는 `HookArt089Play.cs`와 원인 분석만 작성했고 실행/최종 인수는 부모가 수행했다. 제품 Editor 검사 파일은 덮어쓰지 않았다.

### 회귀에서 확인한 것

- 실제 로드한 활성 sprite의896×640·pivot427,74·PPU100, 갈고리 레이어와ROI, 투입구10점이 원화의 검은 투입구 안에 있음을 검사했다.
- 양 방향 흡수10pose를 실제 Render했다. 입자가 표시되는 구간은 sprite 크기·피벗·flip을 적용한 새 앵커와 렌더 위치를 대조했다. 입자가 이미 꺼진 뒤의 앵커를 실제 입자 표시로 검사한 것으로 쓰지 않는다. [좌향 흡수pose4](../../evidence/CODE-089/hook-product/absorb--1-pose04.png)와 `candidate/base-absorb-20x9.png`를 직접 열었다.
- `heightBaked:true`와 기존 입자 타이밍·걷기8컷400ms·공격0.8배속을 유지했다. 원본 명중F5/130ms·F4/95ms, 연계335ms는 그대로이며 모델 시각162.5/418.75ms와 구분한다.
- 두 적 독립 HP/가드 사건·공격당 대상1회, 이동 중1타 방향 고정/2타 방향 갱신, 회피 예약 취소·걷기/대기·방 경계 정리·실패/Restart·착지 hold 후 새입력 발송을 확인했다. TEST 벽/다른 적 가림에서는 실제 갈고리ROI의 승격 억제를 검사했다.
- 실제 발송 표본은 가드12가 있으면 HP피해0/가드0으로, 가드가 없으면 HP48→24·숫자24로 유지됐다. 정비 전/후 재발송 모두24이며 기본만12→15다. `product/resend-proof.json`에 구분했다.

접점 하네스는 AI를 지연하고 적 위치/가드/원점과 시각을 고정한 **표현 fixture**다. Time.timeScale0·자동 View Update 중지 후 실제 Run.Tick/Render를 호출했다. 벽은 기존 환경 root 아래에 만든 전용 흰 sprite이고, 무타격 적 가림은 루트가 아닌 표시 sprite를 ROI에 놓은 표현 검사용이다. 이를 실제 전장의 자연 가림 해결이나 적 당기기 구현으로 보고하지 않는다. 제품/성장 하네스는 합성 방향·모델시간·UI 콜백으로 실제 전투/완료 경로를 진행했다. 물리 터치·실시간 조작 검증은 아니다.

## 실패·원인·보완

최초 접점 검사에서 실제 시작X=-.65 계열에 좌향1.5를 더하면 float 상쇄 후 offset이 약-1.5000001이 됐다. 제곱 거리 초과 약4.768e-7이 기존 Run epsilon1e-7보다 커 명목경계가 비명중이었다. `origin-boundary-reproduction.json`, `HookArt089Play-before-origin-fix.cs.txt`와 초기 로그를 보존했다. 제품 Run/epsilon을 바꾸지 않고 경계 표본의 시작점을0으로 두는 fixture로 분리해 반복했다. 자연 시작 위치의 부동소수 경계 오차를 제품 수정 완료로 보고하지 않는다.

처음 가림 fixture는 무타격 적 루트가 실제 새ROI를 가린다는 보장이 없었다. 최종에는 무타격 적의 표시 sprite와 새ROI가 실제 겹치게 한 **표현 전용 fixture**를 사용했다. 제품 가림 조건을 느슨하게 하지 않았다. 부모의 정적 요약 초안에서 가드만 감소한 발송까지 HP24로 기대한 오류도 있었다. 실제 로그처럼 가드존재 HP0/가드없음24로 대조해 수정했으며 제품 코드 오류가 아니다.

Unity Search 인덱서 시작의 기존 ArgumentOutOfRangeException과 접점용 빈 씬의 AudioListener 경고는 로그에 남는다. C# 컴파일·검사 완료/종료0과 콘솔 무오류는 구분한다. 사람의 명중음 청취는 수행하지 않았다.

## 통합 담당이 할 일·남은 한계

1. 제품82개 변경과 원본/GUID 보존 근거를 인수하고 현재 공유 에디터의 재임포트/실제 손 조작은 소유 담당이 수행한다. 원본 ART-068은 그대로 유지한다.
2. FirstRoom 전체를 과거 복제본으로 덮어쓰지 않는다. 이번 병합은 공격명/안내·흡수10앵커와 별도 LemMotion ROI뿐이며 사거리는1.2다. `DeliveryViewLemMotion.cs`/`DeliveryView.cs`의 추가 코드 변경은 필요하지 않았다.
3. 사거리1.5를 기본 채택하려면 사선 접점·방향 표현 결정/아트 보완을 별도 카드로 배정한다. 가로 접점 통과만으로 CODE-089 전체 조건을 완료하지 않는다. ART-066 자루·CODE-087 UI와 별도다.
4. 현재 상태를 **아트 연결 인수 / 사거리 확대 미완료**로 기록한다. 최종 미적 승인·실제 발 고정/모든 원근·자연 벽/적 가림·모든 초기화 경계·모바일/성능·APK는 미검증이다. 픽셀 투영 검수는 리그/실물 길이 증명이 아니다.

사용자/통합 지시는 승인 원본 연결·기존계약/GUID 보존·검증 후 범위 채택이다. AI가 백업/범위 내 병합·격리 실행·화면/로그 판독과 **접점 미충족 때문에1.5를 보류**하는 판단을 수행했다. 사용자가 결과를 승인했다고 기록하지 않았다. GAME/TASKS·타 카드·CODE-087·공유 씬은 수정하지 않았다.

## ART-070 후속 · 방향별 표현과 사거리1.5 채택

2026-11-20 KST, 사용자/통합의 후속 배정에 따라 [ART-070](ART-070.md) 접촉4컷·국소 연결8컷·갈고리 전경4장을 연결했다. **요청 상태: 통합 대기 / 제품 기본 사거리1.5 채택 검증 완료.** 정적 합성만으로 바꾸지 않고 실제 Unity 카메라 렌더와 기존 Run의 명중 결과, 전투/입력 회귀를 확인한 뒤 range 필드만1.2→1.5로 바꿨다. 승인 범위는 지정한 방향별 키컷과 기존 부채꼴 판정이며 모든 표적에 대한 픽셀 충돌 일치를 뜻하지 않는다.

### 신규 파일과 기존 소유 파일 변경

- `Assets/Resources/Delivery/Art/HookDiagonal/`: 신규16PNG와 각 메타·폴더 메타. ART-070 원본을 그대로 복사하고896×640·pivot427,74·PPU100을 사용한다. 기존 ART-068 수평/이동/흡수 PNG·GUID는 이번 회차에 변경하지 않았다.
- `Assets/Resources/Delivery/LemMotion.json`: `directions`만 추가했다. far/near 각각1타F4/5/6,2타F3/4/5에 pre/hit/post와 방향별 foreground/ROI를 둔다. 기존 수평 리소스·ROI·정렬 상한·시간 오차값은 유지했다.
- `Assets/Scripts/Delivery/DeliveryViewLemMotion.cs`: 위 선택적 데이터를 로드하고 해당 컷의 PlayerSprite/전경/ROI를 같이 선택한다. `Atan2(AttackForward.y,abs(AttackForward.x))`로 수평기준 부호각을 구하고 ±22.5도부터 far/near를 선택한다(하한 포함, 최대90도). 좌향은 기존 AttackForward.x 기반 flip을 한 번만 쓴다. 키가 없는 나머지 프레임은 ART-068 원본이다. `RenderedLemMotionDirection`은 검수용 읽기 결과다.
- `Assets/Resources/Delivery/FirstRoom.json`: 이번 회차는 `range`만1.5로 변경했다. 피해·가드·이동·공격/입력 시각·흡수/발송·앵커는 이번 회차 전후 동일하다.

표현은 **고정된 각 타의 AttackForward**를 읽는다. 적을 추적하거나 적 위치를 당기지 않고, 이동 중인 스틱으로1타 자세를 도중에 바꾸지 않는다.2타는 기존 모델이 새로 고정한 방향을 읽는다. 빗나가도 공격 자세는 재생하고, 갈고리 전경 승격은 기존 실제 명중 사건·대상·깊이 상한·벽/다른 적 가림을 통과할 때만 적용한다. 데이터가 없는 이전 LemMotion도 기존 수평 방식으로 동작한다.

`DeliveryView.cs`는 CODE-096 소유로 **수정하지 않았다**. 기존 InitializeLemMotion/RenderLemMotion/DisposeLemMotion 연결점으로 충분했다. 최신 공유 View의 자루 도입은 기존 RenderLemMotion 뒤 RenderBakeryIntro를 호출하며 실제 입력을 잠근다. 이번 결합 검수는 도입의 실제 건너뛰기 버튼 콜백 뒤 전투를 진행했으며, 도입 자체의 UX/연출 수락은 CODE-096 범위다.

### 백업·계약·원본 보존

후속 증거는 모두 `evidence/CODE-089/art070/`에 두어 첫 회차를 덮어쓰지 않았다. `before/`, `before-hashes.json`, `backup-provenance.txt`가 기준이다. 모션 코드의 원래 버전은 첫 CODE-089에서 제품/격리본 해시가 일치했던 그대로의 검증 복사본에서 보존했고, 두 JSON은 이번 수정 전 제품에서 직접 복사했다. 제안 패치도 별도 보존했다. ART-070 원본 전체는 해시 변경0이다.

[검증 파일36개](../../evidence/CODE-089/art070/verified-files.json)는 신규PNG/meta/폴더33개와 기존 소유3파일의 제품/최종 격리본 일치를 기록한다. [계약 대조](../../evidence/CODE-089/art070/contracts.json)에 FirstRoom 변경 키가 range 하나, LemMotion 변경 키가 directions 하나임을 확인했다. 기존 활성40PNG/meta의 이번 회차 불변과 새GUID를 구분한다. 공유 View는 CODE-096 작성본을 읽기 전용 복사했으며 최종 검사 시 제품과 같은 해시였다.

### 실제 실행 결과

Unity6000.4.7f1, 별도 `evidence/CODE-089/Huntbound`, batch/D3D11/worker2를 사용했다. 공유 Editor/MCP·APK는 사용하지 않았다. 신규 성장/중앙 원장은 각 출력 폴더 또는 메모리 저장소로 주입했다. 기존 제품 Editor 검사 소스는 수정하지 않고 전용 검증기를 격리본에만 복사했다.

| 검사 | 결과/근거 |
| --- | --- |
| 방향 모듈 추가 후 기존 제품 흐름 |208 PASS·종료0. `art070/product-candidate.log` |
| 새 사선 검증기 첫 컴파일 | 종료1. 검증기 내부 class Direction/method Direction 동명 오류. `compile-before-fix.log`, 수정 전 검사기 보존 |
| 이름 충돌 수정 후 방향/렌더 검사 |2286 PASS·종료0. `directional.log`, `directional/result.json` |
| 기존 수평·걷기/회피·흡수10컷·앵커/발송·실패/전이/재시작 |1079 PASS·종료0. `horizontal-and-absorb.log` |
| CODE-096 최신 공유 View 결합의 실제 전투/성장/흡수·발송 |210 PASS·종료0. [현재 View 흐름](../../evidence/CODE-089/art070/current-view-product.log), `current-view-product/result.json`. 실제 새 도입 skip 콜백 포함 |
| CODE-096 최신 View 결합의 방향별 실제 렌더/판정 |2286 PASS·종료0. [최종 방향 로그](../../evidence/CODE-089/art070/current-view-directional.log), [184접점 표본](../../evidence/CODE-089/art070/current-view-directional/result.json) |
| 범위 규칙 |2144 PASS. 최종 제품 흐름의 `range-rules.json`:1.2/1.5,12/15피해,1/2적,거리·각도·회피 취소. 이전 실행과 중복 합산하지 않음 |

방향 검사명령은 `HookArt070089Play.Run`, 환경변수 `CODE089_ART070_EVIDENCE=<전용출력>`, `CODE089_EXPECTED_RANGE=1.5`다. 제품 흐름은 `Code089ProductPlay.Run`과 `DELIVERY_PLAY_EVIDENCE`를 사용했다. 실제 명령/출력 경로는 각 로그에 있다. 검사 보조 에이전트는 evidence의 검사기만 작성했고 부모가 컴파일 보완·실행·로그/이미지 판독·채택을 수행했다.

이 회차의 검사기는 원점·AI지연·적 가드/배치를 명시한 표현 fixture와 실제 Run.Tick/Render를 쓴다. 전후 컷도 원래 clip/모델 시각에서 정지해 실제 Sprite와 리소스를 대조했다. 제품 흐름은 합성 방향/시간·UI 콜백으로 첫 배달·정비·재출정을 진행한다. 물리 터치나 사람이 직접 플레이한 결과는 아니다.

### 접점·거리·각도와 남는 표현 범위

[최종 요약](../../evidence/CODE-089/art070/contact-summary.json)과 [채택 기록](../../evidence/CODE-089/art070/range-adoption.json)을 구분해 읽는다.

- 조준한 ±45도·좌우·두 해상도·두 타의1.49/1.50 **32표본 모두 실제 명중+갈고리/적 알파 겹침**이다. 같은 조건의1.51 **16표본은 비명중**이다. 큰 적 그림은1.51에서도 겹칠 수 있으므로 알파를 논리 판정으로 사용하지 않았다.
- ±22.49/22.50/22.51도·수평의 방향 선택 경계56명중 표본(거리1.4)도 해당 Sprite 선택/flip과 접점을 확인했다. 하한 포함 방식은 외부 데이터와 일치했다. 모든 중간 각도를 연속 보간한 것은 아니다.
- 기존120도 부채꼴의 상대각±59/60도는 명중,±61도는 비명중이다. **부채꼴 경계의32명중 표본은 단일 접촉 컷과 알파가 겹치지 않으며 최대 약89.02px 차이가 있다.** 이는 스윙 전체의 지면 범위와 한 접촉 자세를 구분한 결과다. 적/실제 판정을 옮기거나 부채꼴을 좁히지 않았다. 전체 C07 픽셀 충돌 해결로 보고하지 않는다.
- 다중32명중 표본 중 접촉 컷의 알파 겹침은16개, 나머지는 최대 약16.47px 간격이다. 타격 사건은 각각1회이고 적은 움직이지 않았다. 한 장의 자세가 넓은 범위의 모든 적을 동시에 접촉한다고 주장하지 않는다.

부모가 직접 연 최신 실제 이미지: [우향 far1타1.50](../../evidence/CODE-089/art070/directional/hit1-1280-aligned-h45.00-s1-d1.50-rel0.00-n1.png), [최신 View의 좌향 near2타1.50](../../evidence/CODE-089/art070/current-view-directional/hit2-1600-aligned-h-45.00-s-1-d1.50-rel0.00-n1.png). 무기 ROI의 실제 불투명 픽셀을 적 알파와 카메라로 투영해 측정했으며 흰 점멸/숫자를 접점 증명으로 대신하지 않았다. 전후 컷·다중/가림 PNG도 각 출력에 보존했다. 모든 PNG를 개별 육안 승인했다고 기록하지 않는다.

**채택 판단:** 첫 회차의 ‘조준한 사선도 수평 컷만 써서 생긴19~24px 틈’은 방향별 키컷에서 해결됐다. 그 키방향의 사거리 경계와 기존 넓은 부채꼴/다중 공격 계약을 각각 검증한 뒤1.5를 채택했다. 범위 전체의 한 프레임 픽셀 접촉을 요구하는 방식이라면 별도 스윙/방향 확장이 필요하다. 순수 전후90도나 모든 연속각/표적 크기·실전 가림의 시각 일치는 이번 수락 범위가 아니다.

### 통합·남은 검수

제품 변경은 새 전용 아트·외부 방향 데이터·표현 partial·range뿐이다. 피해·가드·이동·입력/감속/타격 시각·흡수/발송·우체통 앵커·기존 GUID·성장 저장은 보존했다. 기존 회수봉을 더 길게 늘이거나 적을 당기는 기능은 없다. MODULE의 선택은 현재 스틱/표적 추적이 아니라 고정 AttackForward다.

통합은 이 소유36파일과 기존 메타를 유지하고, CODE-096의 현재 View 변경과 실제 손 조작을 최종 결합 확인한다. 추가 공유 View 작성권은 필요하지 않았다. 도입 중에는 CODE-096의 입력 잠금을 따르고 정상 전투 RenderLemMotion 연결점을 유지하면 된다. 사람의 자세/연결컷 튐·한손 그립 최종 승인, 전 방향/넓은 부채꼴 전체의 시각 접촉, 모바일 터치·성능·음향 청취·APK는 미검증이다. 공유 GAME/TASKS·타 카드·CODE-096 파일은 수정하지 않았다.
