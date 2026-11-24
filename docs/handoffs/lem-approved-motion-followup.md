# 렘 좌우 달리기·흡수·재발송 인계

2026-11-24 KST. 사용자가 확정한 [왼손 회수봉 공격·걷기](lem-left-hand-walk-bidirectional.md#렘의-좌우-공격걷기-확정안)를 기준으로 세 동작을 좌우 각각 ImageGen으로 그렸다. 스프라이트는 새 전신 작화에서 분리하고 공통 크기와 발 피벗에 등록했다. 세부 생성 모델명은 미확인이다. 이미 확정된 네 클립의 원본 manifest와 열람 GIF 해시가 그대로인 것을 확인했다.

| 동작 | 방향별 컷과 1배속 길이 | 검토 GIF |
|---|---|---|
| 달리기 | 8컷·440ms 루프 | [좌우](../../ArtLibrary/Characters/Lem/Run/run-both.gif) · [0.5배속](../../ArtLibrary/Characters/Lem/Run/run-both-slow.gif) |
| 흡수 | 5컷·420ms | [좌우](../../ArtLibrary/Characters/Lem/Absorb/absorb-both.gif) |
| 재발송 | 5컷·360ms | [좌우](../../ArtLibrary/Characters/Lem/Resend/resend-both.gif) |

## 검증 및 재작화

- 달리기에서 같은 다리가 반복해서 앞에 나온 초안, 왼향에서 봉이 등 뒤로 돌아간 컷, 무기 손을 바꿔 그린 접지안을 제외했다. 갈아 디디는 중간 자세까지 새로 그리고, 가까운 허벅지의 봉제선과 먼 허벅지의 가림을 따라 1번 **왼발·오른팔**, 5번 **오른발·왼팔**을 대조했다. 양쪽 모두 4·8번은 짧게 뜨는 구간이다. 회수봉은 왼손이 잡고 끝이 진행 방향에 놓인다. 오른쪽 6번은 무릎을 접으며 이마 위치가 다른 컷보다 조금 낮아진다. [접지 검토표](../../ArtLibrary/Characters/Lem/Run/run-contact-audit.png)
- 흡수는 후방 반동으로 무게를 받고, 재발송은 열리는 투입구가 전방으로 움직인다. 이전 왼향 초안의 무기 손을 바로잡았고, 여닫기 중간 컷을 추가했다. 3번에서 입구가 가장 넓게 열리는 것을 마스크 면적으로 다시 확인했다. 재발송의 우향과 좌향은 상체 기울기와 발 간격에 약간의 작화 차이가 있다.
- 원본 36장의 투명 RGBA, 896×640 캔버스, 좌상단 발 피벗 (427,566), 파일 해시와 GIF 프레임별 시간을 스크립트로 검사했다. 모자 폭은 달리기 199–208px, 흡수·재발송 196–209px였다. 팔·다리 해부학 판단은 자세표를 직접 대조했고, 자동화 검사는 그 검토 결과의 교대와 파일 규격을 검사한다. 별도 예약 없이 이 작업에서 검수와 재생성을 반복했다.

## 통합 인계

[투명 프레임·앵커·타임라인](../../AssetSources/Art/lem-approved-motion-followup/manifest.json) · [자동 검사 결과](../../evidence/lem-approved-motion-followup/validation.json) · [ArtLibrary 반영 행](../../AssetSources/Art/lem-approved-motion-followup/artlibrary-rows.csv)

흡수와 재발송 각각의 투입구 픽셀 위치는 manifest에 있고, 3번은 **미리보기의 흡수·방출 강조 컷**이다. 기존 Unity 판정 발동 시간은 이 수치로 교체하지 않았다. 투사체와 기존 효과는 이 전신 스프라이트 위에 별도로 연결할 수 있다. 사용자의 시각 검토 및 게임 내 재생·판정 연결 확인은 남아 있다.

## 오른쪽 달리기 먼 왼발 재작화

오른쪽 달리기 8컷을 새로 그렸다. 가까운 오른쪽 바짓단 바깥의 봉제선을 따라 두 발을 구분했다. 7→8→1→2에서 먼 왼무릎이 골반 아래에서 올라와 같은 왼발이 펼쳐지고 닿아 체중을 받는다. 3→4→5→6에서는 가까운 오른발이 그 순서를 이어간다. 첫 먼 발 원화와 처음 접지 후의 체중 이동 컷에서 봉제선이 앞발로 가는 문제를 발견해 다시 그렸다. 5번은 접지와 6번의 하중 자세가 구분되도록 추가 재작화했다. 무기는 왼손에 쥔다. 896×640 RGBA, 공통 발 피벗 (427,566), 원본과 동일한 8컷·440ms GIF 지연값 및 좌향 원본 해시를 검증했다. 3번의 머리가 가장 높고 5번에서 낮아지는 30px 차이가 있다. Unity 재생은 미검증이다.

[1배속 GIF](../../ArtLibrary/Characters/Lem/Run/run-right.gif) · [0.5배속 GIF](../../ArtLibrary/Characters/Lem/Run/run-right-slow.gif) · [발 교대 확인표](../../ArtLibrary/Characters/Lem/Run/run-right-foot-check.png) · [프레임·시간표](../../AssetSources/Art/lem-approved-motion-followup/right-run-redraw/manifest.json)

## 오른쪽 달리기 제복·7번 골반·팔 스윙

이전 발 교차 순서를 기준으로 8컷을 새로 그렸다. 바지의 흰 선을 없애고 어두운 원래 제복으로 맞췄다. 7번은 가방 아래의 가까운 오른허벅지가 화면 왼쪽 뒤로 이어지면서 먼 왼쪽 골반을 가리고, 접힌 왼무릎과 부츠가 그 앞쪽에서 나오도록 별도로 그렸다. 8→1에서 빈 오른주먹은 가슴 쪽으로 올라오고, 4→5에서는 몸 뒤로 가는 동안 반대쪽 왼손과 회수봉이 함께 올라가 앞으로 나간다. 2·3·6·7에서는 반대 자세로 이어지는 손 위치를 확인했다. 새 PNG 8장과 440ms 재생 시간, 투명도, 고정 피벗을 검사했다. Unity 검수는 진행하지 않았다.

[1배속](../../ArtLibrary/Characters/Lem/Run/run-right.gif) · [0.5배속](../../ArtLibrary/Characters/Lem/Run/run-right-slow.gif) · [자세표](../../ArtLibrary/Characters/Lem/Run/run-right-foot-check.png) · [투명 프레임과 타이밍](../../AssetSources/Art/lem-approved-motion-followup/right-run-arm-swing/manifest.json)

## 전방 대시 오른쪽 시안

기존 오른쪽 달리기와 확정 걷기를 참조해 오른쪽 전방 대시 전신 6컷을 ImageGen으로 새로 그렸다. 대기 후 무릎을 굽혀 체중을 싣고, 뒷발로 밀어 낮게 돌진한 뒤 앞발로 받아 자세를 회수한다. 왼손은 회수봉을 쥔 채 진행 방향을 향하게 했다. 896×640 투명 PNG 6장, 발 피벗 (427,566), 프레임 해시 및 GIF 재생 간격을 확인했다. 시안 동작은 340ms다. GIF 속 전진 이동량과 반복 사이 450ms 정지는 열람용이며, Unity 재생과 이동·판정 타이밍은 미검증이다.

[1배속 GIF](../../ArtLibrary/Characters/Lem/Dash/dash-right.gif) · [0.5배속 GIF](../../ArtLibrary/Characters/Lem/Dash/dash-right-slow.gif) · [자세표](../../ArtLibrary/Characters/Lem/Dash/dash-right-poses.png) · [투명 프레임과 시간표](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-right/manifest.json)

## 걷기 비율 기준 오른쪽 달리기·좌우 대기

사용자가 확정 걷기의 다리 동작과 비율을 유지하면서 상체를 더 앞으로 기울이라고 요청했다. 확정 원화의 접지·통과 자세를 기준으로 오른쪽 달리기 8컷과 양방향 대기 각 4컷을 ImageGen에서 새로 그렸다. 달리기는 상체를 골반에서부터 앞으로 숙이고 다리의 전후 간격과 체공을 작게 잡았다. 왼손 회수봉과 줄무늬 없는 제복을 반영했다. 7번은 처음에 앞발을 너무 길게 뻗은 자세가 나와, 먼 허벅지가 가방 아래 오른허벅지 뒤로 지나가며 무릎만 접히도록 다시 그렸다. 첫 대기 시안은 걷기와 모자 크기를 나란히 맞춰보면 키가 길어 보였고, 최종판은 허리와 다리를 짧게 그렸다.

투명 PNG 16장, 896×640, 공통 좌상단 피벗 (427,566)을 확인했다. 1배속 달리기 8컷/440ms, 대기 4컷/1120ms의 GIF 지연값과 파일 해시를 검사했다. 대기 프레임의 양발 하단 중심은 x=427에서 1px 이내, 바닥선은 y=566에서 1px 이내였다. 머리 최고점은 동일 방향에서 우향 5px, 좌향 8px 움직인다. 기존 좌향 달리기는 비교 GIF에서만 함께 사용했다. Unity 적용·재생은 검증 범위 밖이다.

[오른쪽 달리기](../../ArtLibrary/Characters/Lem/Run/run-right.gif) · [좌우 대기](../../ArtLibrary/Characters/Lem/Idle/idle-both.gif) · [걷기 기준 비율 비교](../../ArtLibrary/Characters/Lem/Run/walk-run-idle-scale.png) · [투명 프레임과 시간표](../../AssetSources/Art/lem-approved-motion-followup/walk-based-run-idle/manifest.json)

## 흡수·재발송 좌우 체형 크기 수정

사용자가 동작의 흐름은 괜찮지만 프레임마다 머리·다리 크기와 좌우 체형이 달라진다고 지적했다. 승인 걷기 원화를 참조해 좌우 5컷씩 ImageGen에서 전체 자세를 다시 그렸다. 머리와 모자, 제복과 부츠를 같은 비율로 그리고, 캔버스와 발 기준점을 맞췄다. 새 후보 중 발사 컷의 과대 모자와 양발 간격이 지나치게 좁거나 넓은 후보를 제외했다. 재발송 우향 3번과 좌향 1번은 별도 작화로 교체했다.

같은 순번 좌우 대응 기준으로 최대 전체 높이 차이는 흡수 10→6px, 재발송 44→5px였다. 부츠 바깥 간격 차이는 흡수 39→4px, 재발송 40→24px였다. 재발송은 장전 컷의 발 간격이 좌우에서 조금 다르다. 재발송 모자 폭 차이는 12→9px이고 흡수 모자 폭 차이는 2→6px로, 고개가 기울어진 투영 차이가 조금 남았다. 투명 PNG 20장, 고정 피벗 (427,566), 3번 투입구 최대 열림, 5컷 순서와 GIF 지연값(흡수 420ms, 재발송 360ms)을 확인했다. 이 결과는 아트 미리보기이며 새 Unity 재생은 미검증이다.

[흡수 GIF](../../ArtLibrary/Characters/Lem/Absorb/absorb-both.gif) · [재발송 GIF](../../ArtLibrary/Characters/Lem/Resend/resend-both.gif) · [동일 크기 자세표](../../AssetSources/Art/lem-approved-motion-followup/mail-proportion-redraw/previews/proportions.png) · [PNG/투입구 앵커 및 시간표](../../AssetSources/Art/lem-approved-motion-followup/mail-proportion-redraw/manifest.json) · [비교 수치](../../evidence/lem-approved-motion-followup/mail-proportion-redraw/validation.json)

## 좌우 제자리 대시

오른쪽 대시가 승인된 뒤 사용자가 왼쪽 방향도 그리되 이동을 코드에서 처리하도록 요청했다. 왼쪽 6컷을 같은 동작과 340ms 시간표로 새로 그렸다. 첫 시안은 몸통 가까운 팔이 빈손으로 나와 반대 손으로 봉을 잡은 것처럼 보여, 승인 왼쪽 자세를 참고해 왼쪽 어깨와 회수봉 손이 이어지도록 다시 그렸다. 오른쪽 원본 6장의 해시는 유지하고 오른쪽 GIF의 전진 오프셋만 제거했다. 좌우는 896×640 투명 프레임과 발 피벗 (427,566)을 공유한다. GIF와 명세의 프레임별 전진 오프셋은 모두 0이고, 몸 기울기와 낮은 도약은 각 컷의 자세에 들어 있다. 좌우 PNG 해시와 GIF 프레임·지연을 검증했다. Unity 이동량과 재생은 미검증이다.

[좌우 1배속](../../ArtLibrary/Characters/Lem/Dash/dash-both.gif) · [좌우 0.5배속](../../ArtLibrary/Characters/Lem/Dash/dash-both-slow.gif) · [왼쪽 명세](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left/manifest.json) · [오른쪽 명세](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-right/manifest.json)

## 재발송 오른쪽 3번과 왼쪽 가방 수정

사용자 피드백에 따라 우향 3번의 과도한 투입구 열림과 발 간격을 줄였다. 투입구의 어두운 내부 면적은 2,993→1,394px², 양발 바깥 폭은 287→252px, 전체 높이는 375→374px이다. 좌향 5컷은 가방을 캐릭터 오른쪽 골반(화면에서 먼 쪽)에 걸고 끈이 그쪽으로 이어지게 다시 그렸다. 자세표에서 왼손 회수봉과 가방 위치를 확인했다. 

수정 6컷은 ImageGen 신규 작화이며, 896×640 투명 캔버스와 좌상단 발 피벗 (427,566), 좌우 5컷/360ms 재생, 3번 최대 열림을 검증했다. 우향 나머지 4컷과 흡수 10컷은 원본 해시로 재사용을 확인했다. Unity 새 컷 연결 및 재생은 미검증이다.

[좌우 GIF](../../ArtLibrary/Characters/Lem/Resend/resend-both.gif) · [컷별 자세표](../../ArtLibrary/Characters/Lem/Resend/resend-poses.png) · [프레임·시간·투입구 좌표](../../AssetSources/Art/lem-approved-motion-followup/mail-resend-detail-redraw/manifest.json) · [수정 전후 측정](../../evidence/lem-approved-motion-followup/mail-resend-detail-redraw/validation.json)

## 왼쪽 대시 비율과 가방 보정

사용자가 오른쪽 대시 대기를 기준으로 시각 크기를 맞추고, 왼향에서 가방을 반대편에 걸도록 요청했다. 오른쪽 대기 컷을 공통 배율 기준으로 삼아 왼쪽 6컷을 다시 그렸다. 대기 컷의 모자 폭은 왼쪽 210→194px로 줄어 오른쪽 194px와 일치하고, 전신 높이는 왼쪽 427→423px와 오른쪽 415px다. 가방은 왼향에서 화면 왼쪽에 보이는 먼 오른쪽 골반으로 옮기고, 해당 골반으로 내려오는 어깨끈을 그렸다. 낮게 돌진하는 4번에서는 가방이 몸통에 가려진다. 마지막 회수 컷에서는 무릎을 굽힌 새 자세를 적용했다. 제자리 오프셋 0, 340ms, 896×640 투명도와 발 피벗, 오른쪽 PNG 및 왼쪽 새 PNG 해시를 검증했다. Unity 재생은 미검증이다.

[좌우 비교](../../ArtLibrary/Characters/Lem/Dash/dash-both.gif) · [대기 자세 크기 비교](../../ArtLibrary/Characters/Lem/Dash/dash-guard-scale.png) · [최신 왼쪽 명세](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-proportion/manifest.json)

## 왼쪽 달리기 보폭과 가방 위치

사용자가 좌향 달리기의 보폭을 키우고 가방을 반대쪽에 메도록 요청했다. ImageGen에서 좌향 전신 8컷을 새로 그렸다. 가방을 카메라에서 먼 오른쪽 골반으로 옮기고 왼쪽 어깨에서 이어지는 끈을 그렸다. 카메라 가까운 왼손으로 C자 회수봉을 잡고, 양발이 번갈아 앞으로 나오도록 골반부터 무릎까지 이어지는 실루엣을 확인했다. 반대발이 앞으로 나오는 4·5번에서 보폭이 충분히 넓어지지 않은 첫 후보를 제외하고 이 두 컷을 다시 그렸다.

같은 표시 크기로 비교한 1·4·5·8번의 프레임 하단 118px 실루엣 폭은 각각 316→327, 301→355, 305→352, 295→347px였다. 896×640 RGBA 8장과 좌상단 피벗 (427,566), 접지 컷 바닥선을 확인했다. 1배속 440ms와 0.5배속 880ms의 무한 반복 GIF 지연값, 기존 우향 프레임·열람본의 SHA를 검증했다. 사용자 검토용 아트이며 Unity 플레이 검증은 미실행이다.

[좌향 1배속](../../ArtLibrary/Characters/Lem/Run/run-left.gif) · [좌향 0.5배속](../../ArtLibrary/Characters/Lem/Run/run-left-slow.gif) · [보폭 전후 증거](../../evidence/lem-approved-motion-followup/left-run-wide-stride/run-left-stride-compare.png) · [프레임·시간표](../../AssetSources/Art/lem-approved-motion-followup/left-run-wide-stride/manifest.json)

## 대기 자세 기준 삼면도

최신 대기 자세에서 머리와 모자, 짧은 팔다리, 제복과 부츠 비율을 참조해 정면·왼쪽 측면·후면을 ImageGen으로 다시 그렸다. 최신 좌향 달리기와 일관되게 왼손에는 C자 회수봉, 오른쪽 골반에는 가방을 배치했다. 초기 측면 초안은 모자와 몸체의 방향이 엇갈려 다시 그렸다. 최종 1920×819 PNG에서 측면 모자 챙·우체통·발끝이 모두 왼쪽을 향하는지, 세 방향의 바닥선과 그립·가방 위치가 이어지는지 육안으로 확인했다. PNG 디코딩과 열람본 SHA를 검증한 캐릭터 설정 시안이다.

[삼면도](../../ArtLibrary/Characters/Lem/Turnaround/lem-idle-turnaround.png) · [작업 원본](../../AssetSources/Art/lem-approved-motion-followup/idle-turnaround/lem-idle-turnaround.png)

## 확정 걷기·공격 기준 렘 삼면도

사용자 요청은 확정 걷기와 공격을 기준으로 렘의 체형과 팔다리 두께를 정할 수 있는 정면·왼쪽 측면·후면 시안이다. 원화 기준은 [걷기·공격 승인 기록](../../evidence/lem-left-hand-walk-bidirectional/approved-combat-and-walk.json)이다. 대기용 삼면도를 함께 넣은 첫 ImageGen 결과는 종전 체형에 가까워 제외했다. 걷기 우향과 공격 양방향 자세표만 직접 참조해 최종 시안을 생성했다.

- 정면 기준 모자 포함 머리는 약 43% 높이다. 걷기에서 읽히는 짧고 도톰한 허벅지와 넓고 둥근 부츠를 살리고, 팔은 공격 컷처럼 팔꿈치부터 손목까지 좁혀 소매 끝과 손을 읽기 쉽게 했다. 이 수치와 두께는 시안에서 제안하는 기준이다.
- 정면·측면·후면의 모자 높이 및 바닥선, 왼손 C자 회수봉, 왼쪽 어깨에서 오른쪽 골반으로 이어지는 가방끈, 후면 우편 투입구 부재를 육안 확인했다. 측면 회수봉은 손목 회전에 따라 정면·후면보다 낮게 그려져 있다.
- PNG 1774×887 디코딩 및 작업 원본과 ArtLibrary 복사본 SHA 일치 확인. 상태는 검토용 최신이다. 카탈로그 병합 행은 작업 폴더의 artlibrary-rows.csv에 뒀다. Unity 적용과 새 모션 제작은 이 시안의 검수 범위에 포함되지 않는다.

[열람용 삼면도](../../ArtLibrary/Characters/Lem/Turnaround/lem-walk-attack-turnaround.png) · [ImageGen 원본](../../AssetSources/Art/lem-approved-motion-followup/walk-attack-turnaround/lem-walk-attack-turnaround.png) · [최종 생성 프롬프트](../../AssetSources/Art/lem-approved-motion-followup/walk-attack-turnaround/prompt.txt)

## 승인 걷기·공격 원화만 사용한 삼면도 재작화

사용자가 이전 삼면도를 반영하지 말아 달라고 지정했다. ImageGen 신규 생성에 승인 걷기 좌·우 자세표와 승인 2타 공격 좌·우 자세표 네 장만 전달했다. 걷기의 통과 자세에서 골반과 무릎 간격을, 공격의 팔을 뻗은 자세에서 소매와 손목 두께를 잡았다. 정면 시안에서 모자까지 포함한 머리는 전체 높이의 약 40%다. 세 방향에서 양발 접지선, 모자 높이, 왼손 회수봉과 오른쪽 골반 가방을 육안 대조했다. 1774×887 PNG 디코딩과 열람본 SHA 일치 확인. 최신 열람본을 교체하고 위 시안은 작업 원본에 보존했다.

[최신 삼면도](../../ArtLibrary/Characters/Lem/Turnaround/lem-walk-attack-turnaround.png) · [입력 이미지와 해시](../../AssetSources/Art/lem-approved-motion-followup/approved-motion-only-turnaround/manifest.json) · [생성 프롬프트](../../AssetSources/Art/lem-approved-motion-followup/approved-motion-only-turnaround/prompt.txt)

## 삼면도 우체통 얼굴 폭과 모자 높이

사용자가 정면 얼굴이 좁고 모자가 높아 보인다고 지적했다. 승인 공격에서 정면에 가까운 1타 끝 자세와 걷기의 모자 실루엣을 대조했다. 직전 시안에 ImageGen 편집을 적용해 양옆 황동 장식 사이 우체통 본체를 더 넓히고, 세 방향에서 정수리 부분을 낮췄다. 우체통의 아랫선과 바닥선, 몸의 자세 및 소품 위치를 육안으로 비교했다. 관측값은 정면 그림의 근사치이며 얼굴 본체 폭 약 205→245px, 모자까지 포함한 머리 높이는 전체 키의 약 40→36%다. 1774×887 PNG를 디코딩하고 열람본과 작업 원본의 해시를 비교했다.

[수정 삼면도](../../AssetSources/Art/lem-approved-motion-followup/turnaround-head-proportion/lem-walk-attack-turnaround.png) · [수정 전](../../AssetSources/Art/lem-approved-motion-followup/approved-motion-only-turnaround/lem-walk-attack-turnaround.png) · [생성 프롬프트](../../AssetSources/Art/lem-approved-motion-followup/turnaround-head-proportion/prompt.txt)

## 우체통 얼굴의 세로 비율 미세 조정

직전 시안의 얼굴 폭이 과하다는 피드백을 반영했다. ImageGen에서 직전 삼면도를 편집하고 승인 공격 자세표를 외형 참고로 사용했다. 정면과 후면의 우체통 본체 폭을 조금 좁히고, 세 방향에서 모자 아래 우체통 본체 높이를 조금 늘렸다. 낮은 모자 형태와 목 아래 자세, 왼손 그립, 바닥선을 눈으로 비교했다. PNG 1774×887 디코딩과 열람본 해시 일치를 확인했다.

[수정 삼면도](../../AssetSources/Art/lem-approved-motion-followup/turnaround-face-refinement/lem-walk-attack-turnaround.png) · [직전 시안](../../AssetSources/Art/lem-approved-motion-followup/turnaround-head-proportion/lem-walk-attack-turnaround.png) · [생성 프롬프트](../../AssetSources/Art/lem-approved-motion-followup/turnaround-face-refinement/prompt.txt)

## 모자 윗부분과 우체통 본체 높이 조정

사용자가 모자와 얼굴을 각각 조금 높여 달라고 요청했다. 직전 삼면도를 ImageGen으로 편집해 세 방향에서 모자 크라운과 우체통 본체를 각각 높였다. 정면의 모자 최고점은 약 22px 올라갔다. 얼굴 본체 폭과 턱선, 바닥선과 전신 자세는 수정 전과 육안으로 대조했다. 1774×887 PNG 디코딩과 열람본 SHA 일치를 확인했다.

[수정 삼면도](../../AssetSources/Art/lem-approved-motion-followup/turnaround-face-crown-height/lem-walk-attack-turnaround.png) · [생성 프롬프트](../../AssetSources/Art/lem-approved-motion-followup/turnaround-face-crown-height/prompt.txt)

## 승인 삼면도 기준 재발송과 좌향 흡수 가방

승인 삼면도에서 우체통 얼굴과 모자 높이, 제복 소매와 짧은 허벅지 두께를 가져와 재발송 좌우를 각 5컷 새로 그렸다. 3번의 투입구는 두 방향 모두 최대 열림이지만 세로로 과하게 벌어지지 않게 잡았다. 좌향 흡수 5컷은 가까운 왼손에 회수봉을 유지하고, 가방끈이 왼쪽 어깨에서 먼 오른쪽 골반으로 이어지도록 새로 그렸다. 방향이 뒤집힌 첫 좌향 재발송 시안은 제외했다. 흡수 우향 5장은 원본 해시와 일치한다.

896×640 RGBA, 공통 좌상단 발 피벗 (427,566), 투입구 앵커, 3번 최대 열림과 시간표를 검사했다. GIF 1배속은 재발송 360ms, 흡수 420ms다. 같은 컷의 재발송 좌우 전체 높이는 최대 10px 차이며, 좌향 2→3번의 고개 움직임과 방향별 투영으로 모자 너비와 양발 간격에는 차이가 남는다. 이번 납품은 사용자 시각 검토용이며 Unity 재생은 미검증이다.

[재발송 좌우](../../ArtLibrary/Characters/Lem/Resend/resend-both.gif) · [왼쪽 흡수](../../ArtLibrary/Characters/Lem/Absorb/absorb-left.gif) · [네 방향 자세표](../../AssetSources/Art/lem-approved-motion-followup/approved-turnaround-mail/previews/proportions.png) · [PNG·시간·투입구 앵커](../../AssetSources/Art/lem-approved-motion-followup/approved-turnaround-mail/manifest.json)

사용자가 2026-11-24 위 삼면도를 렘의 최종 기준 원화로 승인했다. 아트 지침에 [렘의 삼면도 적용 및 프레임 검수 기준](../roles/art.md#렘의-확정-삼면도와-애니메이션-비율)을 기록했다. 열람본과 원본의 SHA-256은 `2aa1721028d6b5a91a6a0ed84c7e2ca177db2032aa8a5316961e33a2f8d64f86`이다. 이번 확정은 설정 원화와 후속 제작 기준에 해당한다.

## 좌우 달리기 교차 컷 추가

사용자가 기존 1·2·6·7·8번의 다리 방향과 발이 교차하는 컷의 누락을 지적했다. 좌우 동작을 ImageGen으로 재작화하고 3·8번에 각 지지발을 지나는 자세를 넣어 방향별 10컷으로 정리했다. 새 1·2번은 먼 다리 지지, 6·7번은 가까운 다리 지지다. 두 통과 컷은 곧게 버티는 발과 들어 올린 무릎을 비교해 지지발이 바뀌는 것을 확인했다. 회수봉이 반대 손으로 넘어간 후보와 화면에서 잘린 후보는 열람본에 쓰지 않았다. 왼손 그립과 오른쪽 골반 가방을 사용했다. 좌향 전후반의 자세 높이와 모자 투영에는 여전히 작은 차이가 있다.

20장 모두 고유 SHA의 896×640 RGBA이며 좌상단 발 피벗은 (427,566)이다. 각 방향에서 1배속은 440ms, 0.5배속은 880ms로 검증했다. 기존 동작은 원본 작업 폴더에 보존했고, 새 달리기 후보의 Unity 재생은 미검증이다.

[좌우 1배속](../../ArtLibrary/Characters/Lem/Run/run-both.gif) · [0.5배속](../../ArtLibrary/Characters/Lem/Run/run-both-slow.gif) · [컷별 자세표](../../ArtLibrary/Characters/Lem/Run/run-poses.png) · [이전 자세표](../../evidence/lem-approved-motion-followup/run-passing-redraw/run-before-poses.png) · [프레임 명세](../../AssetSources/Art/lem-approved-motion-followup/run-passing-redraw/manifest.json)

## 오른쪽 달리기 8번 팔과 머리

사용자가 수정 방향을 오른쪽 달리기로 바로잡고, 8번에서 빈팔이 뒤로 되감기는 느낌과 머리 형태가 늘어지는 점을 지적했다. 오른쪽 7·8·9번을 참고해 8번 전신만 ImageGen으로 다시 그렸다. 빈 오른팔을 가슴 앞쪽으로 돌리고, 첫 후보에서 턱까지 올라온 주먹을 인접 컷의 가슴 높이에 맞춰 낮췄다. 왼손 회수봉과 오른발 지지·왼발 통과 순서를 유지했다. 7–9번 자세표에서 우체통과 모자 실루엣, 빈손 이동을 비교했다.

896×640 RGBA, 좌상단 피벗 (427,566), 지지발 실루엣 y=565, 좌우 각 10컷과 1배속 440ms·0.5배속 880ms를 확인했다. 원본 19컷과 좌향 GIF는 해시 일치. Unity 재생은 미검증이다.

[오른쪽 1배속](../../ArtLibrary/Characters/Lem/Run/run-right.gif) · [0.5배속](../../ArtLibrary/Characters/Lem/Run/run-right-slow.gif) · [7–9번 전후 비교](../../evidence/lem-approved-motion-followup/run-right-frame08/run-right-frame08-compare.png) · [8번 투명 PNG](../../AssetSources/Art/lem-approved-motion-followup/run-right-frame08/frames/run/right/frame-08.png)

## 좌우 달리기 머리 각도와 왼쪽 재작화

사용자가 우향 1·2번에서 얼굴이 옆으로 돌아가 형태가 변한다고 지적하고 왼쪽 달리기 재작화를 요청했다. 우향 3번의 우체통 정면 노출과 투입구 기울기를 기준으로 1·2번을 ImageGen에서 새로 그렸다. 같은 크기로 나란히 두었을 때 모자 폭의 측정값은 1·2·3번에서 211·205·210px이며 모자 최고점은 y=152·152·149다. 우향 3–10번은 이전 버전과 해시가 같다.

좌향 10컷을 별도로 새로 그렸다. 3·8번의 교차와 왼손 회수봉, 오른쪽 먼 골반의 가방 위치를 확인했다. 첫 좌향 8번 후보에서 들린 발이 무릎 뒤에 가려져 발끝이 보이는 자세로 교체했다. 좌우 896×640 RGBA, 좌상단 발 피벗 (427,566), 각각 10컷과 1배속 440ms·0.5배속 880ms를 검증했다. Unity 재생은 미검증이다.

[좌우 1배속](../../ArtLibrary/Characters/Lem/Run/run-both.gif) · [왼쪽 1배속](../../ArtLibrary/Characters/Lem/Run/run-left.gif) · [머리 각도 비교](../../evidence/lem-approved-motion-followup/run-head-angle-redraw/run-right-head-angle-compare.png) · [컷별 자세표](../../ArtLibrary/Characters/Lem/Run/run-poses.png) · [프레임 명세](../../AssetSources/Art/lem-approved-motion-followup/run-head-angle-redraw/manifest.json)

## 왼쪽 제자리 대시의 빈 오른팔과 체형 보정

사용자가 오른쪽 대시 자세는 좋다고 확인했고 왼쪽의 빈팔을 굽힘→폄→굽힘으로 움직이며 삼면도 기준의 키와 팔·다리 두께를 맞춰 달라고 했다. 확정 삼면도와 좌우 기존 자세표를 열어 대조한 뒤 ImageGen으로 왼쪽 6컷을 새로 그렸다. 첫 후보는 빈팔 동작이 읽혔으나 소매와 허벅지가 여전히 두꺼워 다시 그렸다. 최종안은 1·2컷의 굽힌 빈 오른팔이 3·4컷에서 뒤로 뻗고 5·6컷에서 접힌다. 왼손 C자 회수봉과 오른쪽 먼 골반의 가방도 컷별로 확인했다.

동일 표시 스케일에서 대기 자세의 모자부터 밑창까지 측정한 높이는 오른쪽 415px, 왼쪽 418px이다. 소매와 바지 실루엣은 확정 삼면도와 같은 비교표에서 육안 검토했다. 투명 프레임 좌우 각 6장, 896×640, 좌상단 피벗 (427,566), 제자리 340ms, 기존 오른쪽 PNG 6장의 SHA-256과 GIF 지연값을 점검했다. 4컷의 짧은 지면 이탈은 포즈에서 표현하며, 프레임별 루트 이동은 0px이다. GIF 비교에는 마지막 자세를 보기 위한 450ms 간격을 추가했다. Unity 적용과 플레이 검증은 이번 회차에서 수행하지 않았다.

[좌우 비교](../../ArtLibrary/Characters/Lem/Dash/dash-both.gif) · [왼쪽 자세표](../../ArtLibrary/Characters/Lem/Dash/dash-left-poses.png) · [삼면도와 좌우 대기 비교](../../ArtLibrary/Characters/Lem/Dash/dash-guard-scale.png) · [전후 및 검증 기록](../../evidence/lem-forward-dash-left-turnaround/) · [프레임 명세](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-turnaround/manifest.json) · [공용 목록 병합 행](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-turnaround/artlibrary-rows.csv)

## 재발송 좌우 새 작화

사용자가 재발송을 좌우 모두 처음부터 다시 그려 달라고 요청했다. 확정 삼면도를 외형 기준으로 신규 전신 10컷을 ImageGen으로 생성했다. 준비에서 체중을 뒤로 실었다가 발사 3번에서 시선 방향으로 고개와 상체가 기울고, 무릎과 회수봉이 따라 움직인 뒤 회수한다. 첫 좌향 후보는 무기 팔이 먼 어깨에서 나와 제외했다. 기존 좌향의 해부학적 그립을 확인한 뒤 투입구가 왼쪽을 향하고 가까운 왼쪽 어깨부터 손까지 이어지는 시안으로 새로 그렸다. 우향의 생성 배경에 포함된 수평선은 스프라이트 분리 때 제거했다.

투명 PNG 896×640, 발 피벗 (427,566), 좌우 5컷 각 360ms와 3번 최대 열림을 확인했다. 3번에서 의도적으로 고개가 낮아지며, 같은 순번의 좌우 전체 높이 차이는 최대 2px이다. 오른쪽의 빈팔 동작 범위가 왼쪽보다 크다. Unity 연결과 실제 플레이는 검증 범위에 포함되지 않았다.

[좌우 1배속](../../ArtLibrary/Characters/Lem/Resend/resend-both.gif) · [컷별 자세표](../../ArtLibrary/Characters/Lem/Resend/resend-poses.png) · [투명 PNG·시간·투입구 앵커](../../AssetSources/Art/lem-approved-motion-followup/resend-fresh-redraw/manifest.json) · [전후 자세표와 검사](../../evidence/lem-approved-motion-followup/resend-fresh-redraw/) · [생성 프롬프트](../../AssetSources/Art/lem-approved-motion-followup/resend-fresh-redraw/prompts.txt)

## 재발송 좌향 발사 자세 및 우향 끝 그립

사용자가 좌향 3번의 빈팔 처짐과 우향 회수봉의 중간 그립을 지적했다. 우향 3번을 동작 참고로 좌향 3번을 ImageGen에서 다시 그렸다. 발사 방향으로 상체와 고개를 숙이고 빈 오른팔은 몸 뒤로 보내면서 왼손 회수봉을 유지했다. 첫 좌향 후보는 부츠 너비가 266px이고 빈팔이 높아 제외했고, 최종판 부츠 너비는 237px로 좌향 인접 컷과 일치한다. 우향 5컷은 왼손 아래에 손잡이 마개만 조금 보이도록 끝 그립을 새로 그렸다.

좌향 1·2·4·5번은 직전 원본 해시와 일치한다. 896×640 RGBA, 공통 발 피벗 (427,566), 좌우 5컷/360ms의 GIF 지연값, 3번 최대 열림과 새 투입구 앵커를 검증했다. 좌우 3번에서 상체 기울기, 빈팔과 왼손의 연결, 우향 회수봉 손잡이 끝을 자세표로 확인했다. Unity 재생은 미검증이다.

[좌우 1배속](../../ArtLibrary/Characters/Lem/Resend/resend-both.gif) · [컷별 자세표](../../ArtLibrary/Characters/Lem/Resend/resend-poses.png) · [투명 PNG 및 프레임 명세](../../AssetSources/Art/lem-approved-motion-followup/resend-grip-and-release/manifest.json) · [수정 전후](../../evidence/lem-approved-motion-followup/resend-grip-and-release/)

## 재발송 발사 컷 반송구 덮개

사용자가 승인한 발사 자세에 반송구 열림만 추가했다. 좌우 3번의 반송구 덮개를 살짝 들어 올려 아래의 어두운 입구가 드러나게 다시 그렸다. 첫 우향 시안은 덮개가 어두운 입구를 가려 2번보다 좁게 읽혔고, 덮개가 더 들리는 시안으로 교체했다. 준비와 회복에 해당하는 양방향 8장은 원본 해시와 일치한다.

좌우 3번의 전체 높이와 부츠 너비가 직전 시안과 일치하고, 896×640 RGBA, 발 피벗, 3번 최대 열림, 기존 5컷/360ms 지연값을 검증했다. 수정된 입구 위치는 프레임 앵커에 기록했다. 결과는 1배속 열람본으로 정리했다.

[좌우 GIF](../../ArtLibrary/Characters/Lem/Resend/resend-both.gif) · [자세표](../../ArtLibrary/Characters/Lem/Resend/resend-poses.png) · [프레임·앵커](../../AssetSources/Art/lem-approved-motion-followup/resend-hatch-release/manifest.json) · [전후 검증](../../evidence/lem-approved-motion-followup/resend-hatch-release/)

사용자가 우향 열림은 승인하고 좌향 입구를 더 크게 보이도록 요청했다. 좌향 3번만 ImageGen으로 덮개 쪽을 다시 그렸다. 투입구 내부의 어두운 픽셀 면적은 873→1,360px²이며, 전체 높이는 352px, 부츠 너비는 237→238px다. 다른 9장의 프레임 SHA 일치와 좌우 5컷/360ms GIF 지연값을 확인했다. [좌향 3번 PNG](../../AssetSources/Art/lem-approved-motion-followup/resend-left-hatch-wider/frames/resend/left/frame-03.png) · [프레임·앵커](../../AssetSources/Art/lem-approved-motion-followup/resend-left-hatch-wider/manifest.json) · [수정 전후](../../evidence/lem-approved-motion-followup/resend-left-hatch-wider/)

## 재발송 최종 승인 및 과거 시안 정리

사용자가 커진 좌향 반송구를 포함한 마지막 좌우 재발송을 승인했다. 승인 PNG 10장과 출처를 최종 폴더 안에 모으고 원본과 동일한 해시를 확인했다. ArtLibrary 열람본 네 항목을 승인으로 등록했다. 이 작업의 이전 재발송 단독 원화·프레임·열람본과 ArtLibrary의 기존 Unity 리소스 복사본을 정리했다. 이전 시안의 직접 링크는 작업 이력이며, 유지한 비교 근거는 evidence에 있다. Unity 원본·참조 및 흡수 자산은 보존했다.

[승인 재발송 원본](../../AssetSources/Art/lem-approved-motion-followup/resend-left-hatch-wider/manifest.json) · [최신 흡수 좌우 1배속](../../ArtLibrary/Characters/Lem/Absorb/absorb-both.gif)

## 오른쪽 흡수 체형 재작화

사용자가 우향 흡수의 자세는 좋고 팔·다리가 두껍고 얼굴이 크다고 지적했다. 확정 삼면도와 직전 우향 자세표를 참조해 우향 5컷을 ImageGen으로 다시 그렸다. 고개가 뒤로 기울며 입구가 열리는 자세와 왼손 회수봉을 유지하고, 얼굴·모자 폭과 팔·다리 볼륨을 줄였다. 같은 표시 높이에서 우향 모자 폭 중앙값은 205→176px이다. 좌향 프레임 5장과 해시가 일치하는지 확인했다.

896×640 투명 프레임, 공통 좌상단 발 피벗 (427,566), 3번 최대 열림과 1배속 5컷/420ms GIF를 검증했다. [우향 GIF](../../ArtLibrary/Characters/Lem/Absorb/absorb-right.gif) · [좌우 비교](../../ArtLibrary/Characters/Lem/Absorb/absorb-both.gif) · [프레임·앵커](../../AssetSources/Art/lem-approved-motion-followup/absorb-right-proportion-redraw/manifest.json) · [전후 검증](../../evidence/lem-approved-motion-followup/absorb-right-proportion-redraw/)

사용자가 2026-11-24 해당 좌우 흡수 시안을 승인했다. 양방향 PNG 10장과 열람본 4개의 해시를 확인하고 작업 명세 및 ArtLibrary 목록에 승인 상태를 기록했다. 상태는 원화 승인이다.

## 승인 흡수·재발송 Unity 인계

사용자 요청에 따라 코딩대화에 양방향 흡수·재발송 연결과 실제 인게임 재생 검증을 배정했다. 원본 20장의 해시, 896×640 RGBA와 발 피벗 (427,566), 3번 컷의 반송구 위치가 불투명 영역에 해당하는 것을 검증했다. 최대 열림 컷의 좌상단 기준 반송구 위치는 흡수 좌 (390.51,280.39)·우 (447.45,274.23), 재발송 좌 (325.91,341.02)·우 (503.44,333.43)다. 원화 미리보기의 애니메이션 시간과 실제 전투 이벤트 타이밍은 구분해 인계했다.

[코딩 인계](lem-approved-mail-unity.md) · [승인 흡수 원본](../../AssetSources/Art/lem-approved-motion-followup/absorb-right-proportion-redraw/manifest.json) · [승인 재발송 원본](../../AssetSources/Art/lem-approved-motion-followup/resend-left-hatch-wider/manifest.json)

## 왼쪽 달리기 착지 높이와 머리색

사용자가 좌향 5→6번에서 머리가 갑자기 올라가고 일부 컷의 빨강이 우향보다 강하다고 지적했다. 6·7번은 무릎과 골반을 조정해 ImageGen으로 새로 그렸다. 모자 최고점은 5→6→7번에서 y=168→141→142px였고 수정본은 168→163→153px다. 896×640 투명 캔버스 및 좌상단 발 피벗 (427,566)을 유지했고 6·7번 접지 실루엣은 y=566 기준 1px 내다.

우향 원본 10컷에서 모자와 우체통의 빨강을 표본으로 잡아 좌향 10컷의 해당 색을 맞췄다. 8비트 HSV에서 좌향 빨강 표본의 컷별 채도 중앙값 범위는 173–189에서 164로, 밝기 75분위는 227–240에서 218–220으로 좁아졌다. 나머지 좌향 8컷의 알파 데이터, 우향 10컷의 PNG 해시, 좌향 0.5배속 GIF 10컷·880ms를 검증했다. Unity 재생은 미검증이다.

[왼쪽 0.5배속](../../ArtLibrary/Characters/Lem/Run/run-left-slow.gif) · [4–7번 전후](../../evidence/lem-approved-motion-followup/run-left-landing-color/run-left-landing-compare.png) · [프레임 명세](../../AssetSources/Art/lem-approved-motion-followup/run-left-landing-color/manifest.json)

## 왼쪽 대시 작화와 팔 연결 재작화

사용자가 오른쪽과 그림체가 달라졌고 왼쪽 팔에서 두 팔이 갈라져 보인다고 지적했다. 승인된 오른쪽 자세표의 낮은 채도, 짙은 윤곽선, 은은한 제복 질감과 삼면도 비율을 기준으로 ImageGen에서 왼쪽 6컷을 재작화했다. 첫 생성은 그립이 반대로 읽혀 제외했고 다음 후보는 일부 컷에서 빈팔이 무기를 든 어깨와 같은 위치에서 출발해 보였다. 최종 원화에서는 먼 오른팔의 윗부분을 몸통 뒤로 가리고 등 신체 윤곽 아래쪽에서 소매와 빈손이 나오게 했다. 1·2컷 굽힘, 3·4컷 뒤로 뻗기, 5·6컷 회수 흐름과 왼손 그립을 6컷 자세표에서 육안으로 확인했다. 가방은 먼 오른쪽 골반에 두고 몸에 가려지는 자세에서 감췄다.

원래 오른쪽 6컷 해시와 새 왼쪽 6컷 RGBA를 검증했다. 대기 자세의 모자부터 밑창 높이는 오른쪽 415px, 왼쪽 417px이다. 양쪽 피벗은 (427,566), 동작은 제자리 340ms다. 비교 GIF에는 마지막 컷을 보기 위한 450ms 간격을 넣었다. Unity 미적용 검토본이다.

[좌우 비교](../../ArtLibrary/Characters/Lem/Dash/dash-both.gif) · [왼쪽 자세표](../../ArtLibrary/Characters/Lem/Dash/dash-left-poses.png) · [프레임 명세](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-style-redraw/manifest.json) · [프롬프트](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-style-redraw/prompt.txt) · [검증](../../evidence/lem-forward-dash-left-style-redraw/verification.json) · [목록 갱신 행](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-style-redraw/artlibrary-rows.csv)

## 왼쪽 대시의 오른팔 팔꿈치 접기

사용자가 좌향 대시의 빈 오른팔이 뻗은 채로 내려오기만 한다고 지적했다. 기존 좌향 자세표를 외형·하체 기준으로, 우향 자세표를 팔꿈치 타이밍 기준으로 사용해 ImageGen에서 좌향 6컷을 새로 그렸다. 2·5컷은 오른쪽으로 나온 팔꿈치보다 주먹이 몸통 쪽에 있고, 3·4컷은 주먹이 팔꿈치 바깥으로 나가는 것을 자세표에서 확인했다. 1·6컷은 몸통 뒤로 접힌 빈팔의 소맷부리와 주먹 일부만 남겼다. 왼손 C자 회수봉과 오른팔의 소매가 따로 이어지는지 6컷을 대조했다.

896×640 투명 PNG 6장, 기존 우향 PNG 해시, 두 방향 공통 발 피벗 (427,566), 340ms 제자리 타이밍과 GIF 프레임 지연값을 확인했다. Unity 재생은 미확인이다.

[좌우 비교](../../ArtLibrary/Characters/Lem/Dash/dash-both.gif) · [왼쪽 자세표](../../ArtLibrary/Characters/Lem/Dash/dash-left-poses.png) · [프레임 명세](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-elbow/manifest.json) · [프롬프트](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-elbow/prompt.txt) · [전후와 검증 기록](../../evidence/lem-forward-dash-left-elbow/) · [공용 목록 갱신 행](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-elbow/artlibrary-rows.csv)

## 왼쪽 대시의 반대편 어깨와 시작 자세

사용자가 빈팔이 무기를 든 팔과 같은 어깨에서 시작해 보이고 첫 자세에서도 살짝 굽혀져야 한다고 지적했다. 새 ImageGen 6컷에서는 가슴을 카메라 쪽으로 조금 더 열어 목깃 양옆이 보이게 했다. 첫 컷에서 가슴 오른쪽 화면의 가까운 왼팔은 회수봉을 들고, 빈 오른팔은 화면 왼쪽의 먼 어깨에서 이어져 주먹이 허리 앞쪽에 걸린다. 2컷에서 빈팔을 더 굽히고 3·4컷에서 펴면서 몸통에 가려지며 5·6컷에서 다시 앞으로 접힌다. 뒤쪽 소매와 왼팔 소매가 한 어깨에서 갈라지지 않는지 자세표를 대조했다. 중간 후보는 손이 바뀌어 보이거나 방향이 오른쪽이라 제외했다.

우향 원본 SHA와 좌우 각각 6개의 896×640 RGBA 프레임, 공통 발 피벗 (427,566), 340ms 재생 시간과 제자리 기준, 열람본 GIF 지연값을 확인했다. Unity 적용 전 검토본이다.

[좌우 비교](../../ArtLibrary/Characters/Lem/Dash/dash-both.gif) · [왼쪽 자세표](../../ArtLibrary/Characters/Lem/Dash/dash-left-poses.png) · [프레임 명세](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-opposite-shoulder/manifest.json) · [전후 및 검증](../../evidence/lem-forward-dash-left-opposite-shoulder/) · [목록 갱신 행](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-opposite-shoulder/artlibrary-rows.csv)

## 오른쪽 회수봉 팔 스윙과 좌우 전신 높이

사용자가 우향에서도 무기를 쥔 팔을 흔들고 좌향 전신 높이와 머리 상하 폭을 맞춰 달라고 요청했다. 우향 1·2·3·8·9·10번을 ImageGen으로 다시 그렸다. 오른쪽 빈팔을 앞으로 보낼 때 왼쪽 회수봉 손이 허리 뒤까지 이동하고, 반대 구간에는 앞으로 돌아오도록 했다. 손이나 무기가 중복되거나 바뀐 후보는 제외했다. 좌향은 낮아 보이던 2–6번을 다시 그렸고 기존 우향 빨강 기준을 적용했다. 이전 승인 편집이 들어간 빈팔 자세와 발 교차 순서를 참조했다.

896×640 캔버스 및 좌상단 발 피벗 (427,566) 기준 모자 최고점의 상하 폭은 좌향 30→22px, 우향 22→23px다. 모자 최고점의 좌우 평균 높이 차이는 8.8→1.6px이며, 착지 실루엣과 1배속 440ms·0.5배속 880ms, 미교체 원본 9컷 SHA를 확인했다. 남은 시각 차이는 자세에 따른 모자·우체통의 폭 및 원화 질감이다. Unity 플레이는 미검증이다.

[좌우 0.5배속](../../ArtLibrary/Characters/Lem/Run/run-both-slow.gif) · [우향 전후](../../evidence/lem-approved-motion-followup/run-arm-swing-height/run-right-revision.png) · [좌향 전후](../../evidence/lem-approved-motion-followup/run-arm-swing-height/run-left-revision.png) · [프레임 명세](../../AssetSources/Art/lem-approved-motion-followup/run-arm-swing-height/manifest.json)

## 오른쪽 달리기 1·2·9·10번 회수봉 끝 방향

사용자가 오른쪽 달리기 1·2·9·10번에서 C자 고리가 진행 반대편으로 뒤집히는 점을 지적했다. 네 컷 전신을 ImageGen에서 다시 그렸다. 무기 손은 여전히 먼 왼팔의 후방 스윙에 있고, 봉 끝은 왼손 주먹 기준 우상향이다. 화면 왼쪽부터 평평한 손잡이 끝, 왼손, 황동 연결부, C자 고리 순서이며 오른팔은 빈손이다. 고리가 뒤집힌 후보, 그립 위치가 앞쪽으로 되돌아간 후보, 봉 길이가 늘어난 후보를 제외했다. 전후 자세표에서 네 컷의 손과 고리 방향을 확인했다.

896×640 투명 프레임, 기존 좌상단 피벗 (427,566), 원본 16컷의 해시, 1배속 440ms와 0.5배속 880ms GIF 지연값을 검증했다. Unity 재생은 미검증이다.

[오른쪽 0.5배속](../../ArtLibrary/Characters/Lem/Run/run-right-slow.gif) · [네 컷 전후 비교](../../evidence/lem-approved-motion-followup/run-right-hook-forward/run-right-hook-compare.png) · [프레임 명세](../../AssetSources/Art/lem-approved-motion-followup/run-right-hook-forward/manifest.json)

## 왼쪽 대시의 오른쪽 대시 채색 기준 적용

사용자가 반대편 어깨 수정안을 확인하고 그림체만 오른쪽 대시와 맞춰 달라고 했다. 승인한 왼쪽 6컷을 재채색 대상으로, 오른쪽을 선·색·질감 참조로 ImageGen에 입력했다. 붉은 우체통과 모자의 중간톤, 소매의 자주빛 직조와 가죽 하이라이트를 조정했다. 왼쪽을 향한 자세, 양쪽 어깨의 분리, 첫 컷의 굽힌 빈 오른팔, 4컷의 가림, 5컷의 접힘을 전후 자세표로 확인했다. 재작화에 따른 모자 외곽과 신발 윤곽 등의 작은 차이는 남아 있다.

공통 피벗과 340ms 동작 시간, 기존 오른쪽 PNG 해시, 새 좌향 투명 PNG 6장과 네 GIF를 확인했다. Unity 적용 전 검토본이다.

[좌우 비교](../../ArtLibrary/Characters/Lem/Dash/dash-both.gif) · [왼쪽 자세표](../../ArtLibrary/Characters/Lem/Dash/dash-left-poses.png) · [프레임 명세](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-style-match/manifest.json) · [프롬프트](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-style-match/prompt.txt) · [전후와 검증](../../evidence/lem-forward-dash-left-style-match/) · [목록 병합 행](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-style-match/artlibrary-rows.csv)

## 왼쪽 대시 피부색과 우체통의 빨강 맞춤

사용자가 좌우의 피부색과 머리색 차이를 지적했다. 오른쪽 대기 자세의 손 피부, 모자와 우체통 정면 중간톤을 샘플링해 왼쪽 6컷 ImageGen 색 보정의 입력으로 사용했다. 첫 시안은 손에 주황기가 강해 제외했다. 최종 6컷에서 오른쪽과 비교해 피부의 분홍빛 베이지와 우체통·모자의 따뜻한 붉은색을 육안 확인했다. 자세표에서 시작의 빈팔 굽힘, 4컷 가림, 두 어깨 위치와 왼손 그립을 다시 확인했다. 색을 다시 그리는 과정에서 세부 윤곽에 작은 차이는 있다.

오른쪽 원본 PNG 해시, 좌우 6컷 896×640 투명 PNG, 공통 피벗 및 340ms 타이밍, 최신 GIF 복사본을 검증했다. Unity 적용 전 검토본이다.

[좌우 비교](../../ArtLibrary/Characters/Lem/Dash/dash-both.gif) · [왼쪽 자세표](../../ArtLibrary/Characters/Lem/Dash/dash-left-poses.png) · [프롬프트](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-color-match/prompt.txt) · [전후 및 검증](../../evidence/lem-forward-dash-left-color-match/) · [공용 목록 갱신 행](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-color-match/artlibrary-rows.csv)

## 오른쪽 달리기 1·2·9·10번 고리 가림

사용자가 후방 팔 스윙에서 회수봉의 고리는 몸에 가리고, 손잡이만 표시하도록 요청했다. 오른쪽 1·2·9·10번을 ImageGen으로 다시 그려 왼손에 쥔 어두운 손잡이 끝만 보이도록 했다. 네 컷 모두 금속 고리와 황동 연결부가 보이지 않는 것을 전후 자세표에서 확인했다. 오른쪽 3–8번과 왼쪽 전체 16컷은 직전 버전과 SHA가 같다. 896×640 투명 프레임, 발 피벗 (427,566), 1배속 440ms·0.5배속 880ms GIF 지연을 확인했다. Unity 플레이는 미검증이다.

[오른쪽 0.5배속](../../ArtLibrary/Characters/Lem/Run/run-right-slow.gif) · [네 컷 전후 비교](../../evidence/lem-approved-motion-followup/run-right-hidden-hook/run-right-hook-compare.png) · [프레임 명세](../../AssetSources/Art/lem-approved-motion-followup/run-right-hidden-hook/manifest.json)

## 좌우 대시 색과 재질 대비 재보정

사용자가 왼쪽의 탁한 색과 질감 차이를 재지적했다. 오른쪽 실제 원본 프레임을 직접 기준으로 ImageGen 두 차례를 적용했다. 첫 재작화에서 붉은 면과 직조를 살렸으나 주황빛 반사와 무늬가 강해, 최종안에서 이를 낮추고 오른쪽 원화의 넓고 부드러운 하이라이트에 맞췄다. 같은 배율로 대기 1컷과 착지 5컷을 오른쪽 기준, 이전 왼쪽, 수정 왼쪽으로 나란히 검토했다. 붉은 도장면과 자주빛 제복의 분리, 손과 부츠의 밝은 면을 확인했다. 각도와 원화 채색에 따른 잔여 색 차이는 있다. 회수봉 왼손 그립, 빈팔의 반대편 어깨와 첫 컷 굽힘, 돌진의 팔 가림을 새 자세표에서 확인했다.

공통 피벗, 340ms, 896×640 RGBA 좌우 각 6장, 오른쪽 원본 SHA, GIF 네 종 및 열람본 해시를 점검했다. Unity 미적용이다.

[색·재질 전후 비교](../../ArtLibrary/Characters/Lem/Dash/dash-material-comparison.png) · [좌우 GIF](../../ArtLibrary/Characters/Lem/Dash/dash-both.gif) · [프레임 명세](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-material-match/manifest.json) · [프롬프트](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-material-match/prompt.txt) · [검증](../../evidence/lem-forward-dash-left-material-match/verification.json) · [공용 목록 갱신 행](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-material-match/artlibrary-rows.csv)

## 오른쪽 달리기 1·2·9·10번 팔꿈치와 손잡이

사용자가 첨부한 자세표 아래 줄의 굽힌 팔을 기준으로 오른쪽 1·2·9·10번을 ImageGen으로 다시 그렸다. 후방 왼팔의 손목을 가방 가까이 당기고 팔꿈치를 굽혔다. 네 컷 모두 왼손에 손잡이 끝이 보이고, 금속 고리와 연결부는 몸통 뒤에 가려진 것을 전후 자세표에서 확인했다. 오른쪽 3–8번 및 왼쪽 전체 16컷은 원본 해시를 확인했다. 896×640 RGBA, 발 피벗 (427,566), 0.5배속 10컷·880ms를 검증했다. Unity 재생은 미검증이다.

[오른쪽 0.5배속](../../ArtLibrary/Characters/Lem/Run/run-right-slow.gif) · [네 컷 전후 비교](../../evidence/lem-approved-motion-followup/run-right-bent-grip/run-right-hook-compare.png) · [프레임 명세](../../AssetSources/Art/lem-approved-motion-followup/run-right-bent-grip/manifest.json)

## 오른쪽 달리기 1→2·9→10번 팔 스윙 진행

사용자가 다리 동작이 이어지는 동안 1·2번과 9·10번의 팔 각도에도 작은 차이를 주도록 요청했다. 1·9번을 기준으로 2·10번을 ImageGen으로 다시 그렸다. 2번의 빈 오른주먹은 착지 때 약간 낮아지고 10번에서는 공중 보폭이 열리면서 앞으로 더 올라간다. 왼쪽은 팔꿈치를 굽혀 허리 근처에서 손잡이를 쥐고, 두 컷 모두 고리는 몸에 가려진다. 자세표에서 같은 크기와 발 기준 위치로 앞뒤 컷을 비교했다. 나머지 18컷 해시, 896×640 RGBA, 발 피벗 (427,566), 0.5배속 10컷·880ms를 확인했다. Unity 플레이는 미검증이다.

[오른쪽 0.5배속](../../ArtLibrary/Characters/Lem/Run/run-right-slow.gif) · [각도 전후 비교](../../evidence/lem-approved-motion-followup/run-right-arm-progression/run-right-hook-compare.png) · [프레임 명세](../../AssetSources/Art/lem-approved-motion-followup/run-right-arm-progression/manifest.json)

## 오른쪽 달리기 회수봉 팔 진행도

사용자가 각도 차이를 줄 대상은 빈 오른팔이 아니라 회수봉을 든 왼팔이라고 바로잡았다. 직전 빈팔 조정 전의 자세를 참고해 오른쪽 2·10번을 ImageGen으로 다시 그렸다. 1→2번에서 왼손은 가방 뒤에서 낮아지고, 9→10번에서 뒤로 조금 더 올라간다. 두 컷에서 팔꿈치는 계속 굽힌 상태이고 회수봉의 손잡이 끝만 보인다. 같은 크기의 자세표에서 두 쌍의 손잡이 위치를 비교했다. 나머지 18컷 해시, 896×640 RGBA, 발 피벗 (427,566), 0.5배속 10컷·880ms를 확인했다. Unity 플레이는 미검증이다.

[오른쪽 0.5배속](../../ArtLibrary/Characters/Lem/Run/run-right-slow.gif) · [회수봉 팔 전후 비교](../../evidence/lem-approved-motion-followup/run-right-weapon-arm-progression/run-right-hook-compare.png) · [프레임 명세](../../AssetSources/Art/lem-approved-motion-followup/run-right-weapon-arm-progression/manifest.json)

## 오른쪽 모델로 왼쪽 대시 새 작화

사용자가 이전 왼쪽 자세는 유지하고 체형과 얼굴색, 전체 그림체는 오른쪽을 모델로 삼아 새로 그리도록 요청했다. 오른쪽 대기의 개별 투명 PNG를 모델 원화로 사용하고 이전 왼쪽 자세표는 관절 위치·손·가방의 참고로 제한했다. 첫 후보는 손 배치가 바뀌었고 두 번째는 가방 위치가 바뀌고 4컷 부츠 끝이 잘려 제외했다. 새 6컷의 대기/착지를 원본·이전·재작화 순으로 같은 배율에서 대조하고, 양 어깨, 왼손 그립, 오른쪽 먼 골반 가방, 돌진 중 먼 팔 가림을 컷별로 점검했다. 기존 왼쪽의 가슴이 열린 시점 때문에 화면에 드러나는 몸통 폭과 명암에는 차이가 있다.

896×640 RGBA 좌우 12장, 원본 오른쪽 PNG SHA, 공통 피벗 (427,566), 340ms와 열람 GIF 지연을 검증했다. Unity 적용 전 검토본이다.

[모델 비교](../../ArtLibrary/Characters/Lem/Dash/dash-model-comparison.png) · [좌우 GIF](../../ArtLibrary/Characters/Lem/Dash/dash-both.gif) · [프레임 명세](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-right-model/manifest.json) · [프롬프트](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-right-model/prompt.txt) · [검증 기록](../../evidence/lem-forward-dash-left-right-model/verification.json) · [목록 갱신 행](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-right-model/artlibrary-rows.csv)

## 오른쪽 달리기 얼굴 크기 정리

사용자가 팔 자세 검토 후 얼굴 크기 변화만 조정하도록 요청했다. 우향 10컷의 모자 부분 실루엣 폭을 재어 유난히 넓거나 좁은 6·7·8·10번을 선택했다. 4번 각도를 기준으로 우체통 머리 원화를 ImageGen으로 새로 그려 네 컷의 기존 몸체에 같은 크기로 배치했다. 목 연결이 끊겨 보이지 않도록 머리 하단을 각 컷 옷깃 기준으로 맞췄다. 반투명 원화의 실제 연결과 모자 영역(모자 최고점에서 하단 120px)의 실루엣 폭을 확인했다. 프레임 간 폭 범위는 211–235px에서 219–224px로 줄었다.

6·7·8·10번은 y=350 아래의 팔·몸체·발 픽셀이 동일하다. 나머지 16컷은 이전 PNG 해시와 일치한다. 896×640 투명 캔버스, 발 피벗 (427,566), 1배속 440ms 및 0.5배속 880ms를 확인했다. 이 결과는 아트 열람본이며 Unity 재생은 미검증이다.

[오른쪽 0.5배속](../../ArtLibrary/Characters/Lem/Run/run-right-slow.gif) · [얼굴 크기 비교](../../evidence/lem-approved-motion-followup/run-right-head-size/run-right-head-size.png) · [프레임 명세](../../AssetSources/Art/lem-approved-motion-followup/run-right-head-size/manifest.json)

## 오른쪽 달리기 목과 옷깃 연결

사용자가 얼굴 크기 수정 뒤 머리와 몸통이 떨어져 보이는 컷만 수정하도록 요청했다. 6·7·8·10번의 목 부분을 같은 배율에서 대조해 배경이 얇게 비친 오른쪽 6·7·10번을 골랐다. ImageGen에서 그린 옷깃 연결 원화를 목의 틈 영역에만 적용했다. 8번과 나머지 컷은 기존 원본과 동일하다. 수정된 세 컷에서 목 주변 경계 밖 픽셀 일치, 다른 17컷 일치, 발 피벗 (427,566)과 0.5배속 GIF 10컷·880ms를 검증했다. Unity 플레이는 미검증이다.

[오른쪽 0.5배속](../../ArtLibrary/Characters/Lem/Run/run-right-slow.gif) · [목과 옷깃 확대 비교](../../evidence/lem-approved-motion-followup/run-right-neck-join/run-right-neck-join.png) · [프레임 명세](../../AssetSources/Art/lem-approved-motion-followup/run-right-neck-join/manifest.json)

## 왼쪽 대시 우체통 얼굴 수정

사용자가 왼쪽 대시의 얼굴만 오른쪽 얼굴 느낌에 맞춰 다시 그리라고 했다. 기존 왼쪽의 몸과 자세를 기준으로, 오른쪽 대기와 착지의 얼굴 원화를 참조해 모자 아래 빨간 문을 ImageGen으로 국소 수정했다. 도장면 외곽의 단차, 검은 투입구 테두리, 얇은 황동 손잡이와 우편함 문 네 귀퉁이의 황동 리벳을 맞췄다. 하단 리벳이 약한 초안과 배경 번짐 때문에 발 기준 검사를 통과하지 못한 후보를 제외했다. 최종 1·5컷을 오른쪽 원본·왼쪽 이전·왼쪽 수정 순으로 같은 크기로 확대해 읽었다. 몸·손·발의 동작과 방향은 육안으로 대조했으며 재작화로 음영과 가장자리에 작은 차이는 남는다.

공통 캔버스, 피벗, 기존 우향 PNG 해시, 340ms 프레임 타이밍과 비교 GIF를 확인했다. Unity 적용 전 검토본이다.

[얼굴 확대 전후](../../ArtLibrary/Characters/Lem/Dash/dash-face-comparison.png) · [좌우 GIF](../../ArtLibrary/Characters/Lem/Dash/dash-both.gif) · [프레임 명세](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-face-match/manifest.json) · [검증](../../evidence/lem-forward-dash-left-face-match/verification.json) · [프롬프트](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-face-match/prompt.txt)

## 오른쪽 대시 전면판 좌우반전 비교

사용자의 제안대로 1컷 대기와 5컷 착지에서 오른쪽 우체통의 붉은 전면판과 문에 부착된 부품만 잘라 좌우반전한 비교 시안을 만들었다. 왼쪽 얼굴 네 모서리에 원근을 맞췄다. 얼굴의 내부 색과 금속 질감은 오른쪽 원화를 따르고, 모자와 옆 황동 장식, 몸, 알파 실루엣은 기존 왼쪽 그대로다. 변경 픽셀이 전면판에만 있는 것을 확인했다. 상단 모자 조명의 방향은 왼쪽 원화의 결과가 남는다. 비교 시안이며 최신 왼쪽 대시 GIF와 게임에 적용하지 않았다.

[비교 시안](../../ArtLibrary/Characters/Lem/Dash/dash-face-flip-comparison.png) · [대기 PNG](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-face-flip-preview/face-flip-frame-01.png) · [착지 PNG](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-face-flip-preview/face-flip-frame-05.png) · [검증](../../evidence/lem-dash-face-flip/verification.json)

## 오른쪽 우체통 머리와 모자 좌우반전 시안

사용자의 요청에 따라 오른쪽 대시 6컷의 머리 전체(모자, 전면판, 옆 황동 장식)를 컷별로 분리하고 좌우반전해 왼쪽 원본의 목 위치에 배치했다. 배율 변환이나 재채색 없이 머리의 목 기준점만 옮겼다. 우향 어깨가 같은 마스크에 들어가는 부분과 좌향 얼굴 하단의 잔여 픽셀을 잘라냈다. 6컷 자세표에서 실루엣과 목 경계, 동일 896×640 캔버스, (427,566) 피벗, 기존 하체 픽셀과 340ms 타이밍을 확인했다. 우향에서 그대로 가져온 머리 각도 때문에 좌향 원화의 몸과 만나는 목선, 특히 4컷에는 미세한 차이가 보인다. 별도 검토 시안이며 기존 대시 GIF와 Unity는 유지했다.

[비교 GIF](../../ArtLibrary/Characters/Lem/Dash/dash-head-flip.gif) · [6컷 자세표](../../ArtLibrary/Characters/Lem/Dash/dash-head-flip-poses.png) · [전후 비교](../../ArtLibrary/Characters/Lem/Dash/dash-head-flip-comparison.png) · [검증](../../evidence/lem-dash-head-flip/verification.json)

## 왼쪽 달리기 머리 크기와 위치 안정화

사용자가 좌향 달리기에서 머리 크기와 위치가 컷마다 변한다고 지적했다. ImageGen에서 좌향 머리 원화를 새로 그려 10컷에 같은 크기로 배치했다. 모자 상단 120px 영역의 폭은 기존 208–238px에서 모든 컷 216px가 되었고, 가로 픽셀 범위는 x=326–541로 통일했다. 달릴 때 필요한 상하 움직임은 모자 최고점 기준 8px로 잡고 마지막→첫 컷까지 인접 변화를 최대 4px로 조정했다. 옷깃 연결부도 보정해 알파 175 이상에서 10컷 모두 머리·몸을 하나의 실루엣으로 확인했다.

오른쪽 10컷과 왼쪽 y=355 아래 픽셀, 발 피벗 (427,566), 프레임 길이와 0.5배속 880ms를 검증했다. Unity 재생은 미검증이다.

[왼쪽 0.5배속](../../ArtLibrary/Characters/Lem/Run/run-left-slow.gif) · [머리 전후 비교](../../evidence/lem-approved-motion-followup/run-left-head-stability/run-left-head-stability.png) · [프레임 명세](../../AssetSources/Art/lem-approved-motion-followup/run-left-head-stability/manifest.json)

## 반전 전 왼쪽 대시의 얼굴과 모자 색 보정

사용자가 반전 시안의 목 경계와 각도가 어색하다고 판단해 반전 전 좌향 6컷의 얼굴·모자만 우향 색에 맞추도록 요청했다. ImageGen 시안은 몸 명암까지 바뀌어 최종에는 사용하지 않았다. 원본 우향 프레임의 모자와 얼굴 붉은 영역 중간톤을 샘플링하고, 원본 좌향의 같은 붉은 재질에만 채널을 조정했다. 몸 픽셀과 6컷 알파가 변경되지 않았음을 비교했다. 목과 고개 윤곽, 오른쪽 원본과 왼쪽 전후의 같은 배율 확대, 340ms 및 GIF 네 종을 검증했다. 좌우 각도로 인해 보이는 하이라이트 위치는 기존 그림을 따른다.

[얼굴과 모자 비교](../../ArtLibrary/Characters/Lem/Dash/dash-head-palette-comparison.png) · [좌우 GIF](../../ArtLibrary/Characters/Lem/Dash/dash-both.gif) · [프레임 명세](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-head-palette/manifest.json) · [검증](../../evidence/lem-forward-dash-left-head-palette/verification.json) · [목록 갱신 행](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-head-palette/artlibrary-rows.csv)

## 오른쪽 대시 기준으로 왼쪽 모자와 제복의 밝은 얼룩 완화

사용자가 왼쪽 모자와 몸에 밝은 얼룩이 많고 전체가 희게 뜬다고 지적했다. 우향 원본을 색·재질 기준, 반전 전 좌향 자세를 구도 기준으로 ImageGen 보정을 했다. 모자의 붉은 면에 퍼진 반사와 제복의 회백색 반점을 완화하고 짙은 자주빛과 미세한 직조를 남겼다. 대기와 착지를 같은 배율로 오른쪽 원본·왼쪽 전후 순서로 비교했다. 자세와 목선은 컷별로 육안 대조했으며, 재작화에 의한 미세한 윤곽과 명암 차이는 남는다.

896×640 좌우 RGBA 각 6컷, 공통 발 피벗 (427,566), 340ms와 네 GIF 재생 지연, 오른쪽 원본 해시를 확인했다. Unity 적용 전 검토본이다.

[색과 질감 비교](../../ArtLibrary/Characters/Lem/Dash/dash-matte-comparison.png) · [좌우 GIF](../../ArtLibrary/Characters/Lem/Dash/dash-both.gif) · [명세](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-matte-match/manifest.json) · [프롬프트](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-matte-match/prompt.txt) · [검증](../../evidence/lem-forward-dash-left-matte-match/verification.json) · [목록 병합 행](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-matte-match/artlibrary-rows.csv)

## 왼쪽 대시 모자와 머리의 붉은색 강화

사용자가 옷색은 우향과 비슷해졌고 모자와 머리의 어둡고 탁한 색만 줄이도록 요청했다. 우향 원본의 붉은 중간톤을 비교하고 ImageGen 색 시안을 만들었다. 최종은 승인한 직전 옷색과 실루엣을 보존하도록 좌향 원본의 모자와 우체통 붉은 픽셀만 보정했다. 밝은 면의 하얀 얼룩을 다시 넣지 않고 붉은 채도를 높였다. 확대에서 1·5컷 전후를 확인했고 모든 6컷에서 알파 동일과 수정 픽셀의 머리 범위를 검사했다. 각도에서 생기는 명암의 위치는 원래 좌향 원화를 따랐다.

[머리 전후 확대](../../ArtLibrary/Characters/Lem/Dash/dash-vivid-head-comparison.png) · [좌우 GIF](../../ArtLibrary/Characters/Lem/Dash/dash-both.gif) · [검증](../../evidence/lem-forward-dash-left-vivid-head/verification.json) · [프레임 명세](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-vivid-head/manifest.json)

## 왼쪽 달리기 상체 전경사

사용자가 좌향 달리기의 팔다리 자세를 좋게 보고 상체를 앞으로 숙이도록 요청했다. 기존 좌향 10컷을 각 순번의 참조로 지정해 ImageGen에서 전신을 다시 그렸다. 골반에서부터 몸통을 진행 방향으로 기울였고, 3·8번의 지지발 교대와 왼손 회수봉 그립, 오른쪽 골반 가방, 옷깃 연결을 검토했다. 좌향 원화의 머리 기준점은 x=391에서 1px 이내이고, 발 피벗은 (427,566)이다. 모자의 옆면 폭은 컷마다 작화 차이가 조금 남는다. 896×640 RGBA 20컷과 우향 10컷 원본 해시, 0.5배속 880ms를 검증했다. Unity 재생은 미검증이다.

[왼쪽 0.5배속](../../ArtLibrary/Characters/Lem/Run/run-left-slow.gif) · [상체 전후 비교](../../evidence/lem-approved-motion-followup/run-left-forward-lean/run-left-forward-lean.png) · [프레임 명세](../../AssetSources/Art/lem-approved-motion-followup/run-left-forward-lean/manifest.json)

## 왼쪽 얼굴 부품 디테일 수정

사용자가 왼쪽 얼굴 디테일의 차이를 지적했다. 우향 얼굴 각도를 좌향에 그대로 옮기지 않고, 같은 부품 구조를 좌향 각도로 ImageGen에서 편집했다. 1·5컷을 확대해 검은 투입구의 각진 모서리와 붉은 돌출 테두리, 가는 황동 손잡이와 둥근 양 끝, 네 고정 리벳, 옆 황동 원판의 링을 비교했다. 확정된 색과 자세를 목표로 작업했으며 생성으로 국소 명암과 윤곽의 작은 차이는 남는다. 우향 원본 해시, 공통 피벗과 340ms 타이밍, 네 GIF를 검증했다.

[얼굴 전후 비교](../../ArtLibrary/Characters/Lem/Dash/dash-face-detail-comparison.png) · [좌우 대시 GIF](../../ArtLibrary/Characters/Lem/Dash/dash-both.gif) · [명세](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-face-detail/manifest.json) · [검증](../../evidence/lem-forward-dash-left-face-detail/verification.json)

## 왼쪽 대시 얼굴 디테일 대비 완화

사용자가 추가한 얼굴 디테일의 강도가 높다고 지적했다. 방금 수정한 좌향 6컷과 우향 기준 확대를 ImageGen에 입력해 투입구 테두리의 밝은 선과 아래 그림자를 약하게 하고 황동 원판·리벳의 반사를 낮췄다. 1·5컷 확대에서 사각형 구조는 유지하고 부품 대비만 줄어든 것을 비교했다. 재작화로 생긴 일부 음영 차이는 남는다. 공통 발 피벗, 340ms 컷별 지연, 우향 PNG 해시와 최종 미리보기 복사본을 검증했다.

[얼굴 디테일 전후](../../ArtLibrary/Characters/Lem/Dash/dash-face-soft-comparison.png) · [좌우 GIF](../../ArtLibrary/Characters/Lem/Dash/dash-both.gif) · [프레임 명세](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-face-soft/manifest.json) · [검증](../../evidence/lem-forward-dash-left-face-soft/verification.json)

## 왼쪽 달리기 5·6번 모자 뒷윤곽

사용자가 좌향 달리기 중 모자가 뒤로 당겨 보이는 순간만 수정해 달라고 했다. 5→6컷에서 모자의 높이 변화를 제외한 뒷윤곽을 대조했고, ImageGen으로 새로 그린 모자에서 뒤쪽 붉은 면만 두 컷에 합성했다. 비교한 6개 높이에서 두 컷의 뒷윤곽 차이는 최대 9px에서 3px로 줄었다. 얼굴·팔·가방·발과 5·6컷의 모자 꼭대기 높이를 유지했다. 좌우 나머지 18컷의 해시, 896×640 RGBA, 공통 발 피벗 (427,566), GIF 10컷과 440/880ms 지연을 확인했다. Unity에는 적용하지 않은 검토본이다.

[왼쪽 0.5배속](../../ArtLibrary/Characters/Lem/Run/run-left-slow.gif) · [모자 전후 확대](../../ArtLibrary/Characters/Lem/Run/cap-before-after.png) · [프레임 명세](../../AssetSources/Art/lem-approved-motion-followup/run-left-cap-alignment/manifest.json) · [검증](../../evidence/lem-approved-motion-followup/run-left-cap-alignment/verification.json)

## 왼쪽 대시 모자 위쪽 갈색 면 축소

사용자가 모자 위쪽의 갈색 면을 줄여 달라고 했다. 직전 좌향 6컷을 대상으로 ImageGen에서 꼭대기의 붉은 천 면을 위로 넓히고 갈색은 얇은 곡선 테두리처럼 남겼다. 챙 위쪽의 짙은 밴드는 구조를 유지했다. 대기와 착지의 전후 확대와 6컷 자세표를 확인했다. 생성에 따른 일부 세부 명암과 윤곽 차이는 있다. 원본 우향 해시, 공통 피벗과 340ms, GIF 네 종 지연값을 검증했다.

[모자 확대 전후](../../ArtLibrary/Characters/Lem/Dash/dash-cap-trim-comparison.png) · [좌우 대시 GIF](../../ArtLibrary/Characters/Lem/Dash/dash-both.gif) · [프레임 명세](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-cap-trim/manifest.json) · [검증](../../evidence/lem-forward-dash-left-cap-trim/verification.json)

## 왼쪽 달리기 1–4번 모자 뒤쪽 수정

사용자가 좌향 1–4번의 모자가 뒤로 늘어나 보인다고 했다. 기존 수정된 5·6번 윤곽에 맞춰 ImageGen으로 새로 그린 모자 뒤쪽을 합성했다. 윗부분의 뒷윤곽은 컷마다 최대 4.5–6.3px 줄었다. 각 컷의 모자 꼭대기와 얼굴·몸통 영역을 픽셀로 대조하고 나머지 좌우 16컷을 해시로 확인했다. 10컷 유지 시간, 발 피벗 (427,566), 0.5배속 880ms를 검증했다. Unity 미적용 검토본이다.

[왼쪽 0.5배속](../../ArtLibrary/Characters/Lem/Run/run-left-slow.gif) · [전후 확대](../../ArtLibrary/Characters/Lem/Run/run-left-cap-trim.png) · [프레임 명세](../../AssetSources/Art/lem-approved-motion-followup/run-left-cap-trim/manifest.json) · [검증](../../evidence/lem-approved-motion-followup/run-left-cap-trim/verification.json)

### 왼쪽 달리기 사용자 승인

2026-11-24 사용자가 모자 뒤쪽을 수정한 좌향 달리기 10컷을 확정했다. 직전 5·6번 수정도 이 세트에 포함된다. 프레임 명세와 작업별 아트 목록 병합 행에 승인 범위를 기록했다. PNG 10컷의 해시, 440ms 재생 길이와 GIF 두 종의 열람용 복사본을 확인했다. Unity 적용 전 아트 승인이다.

[확정 프레임 명세](../../AssetSources/Art/lem-approved-motion-followup/run-left-cap-trim/manifest.json) · [확정 GIF](../../ArtLibrary/Characters/Lem/Run/run-left-slow.gif) · [아트 목록 병합 행](../../AssetSources/Art/lem-approved-motion-followup/artlibrary-rows.csv)

### 오른쪽 달리기 사용자 승인

2026-11-24 사용자가 목·옷깃 연결 수정이 반영된 우향 달리기 10컷도 확정했다. 좌향 확정 세트에 함께 들어 있는 우향 PNG 10컷이 해당 원본과 해시가 일치함을 확인했다. 양방향 프레임 명세와 작업별 아트 목록 병합 행에 승인을 반영했다. Unity 적용 전 아트 승인이다.

[양방향 확정 프레임 명세](../../AssetSources/Art/lem-approved-motion-followup/run-left-cap-trim/manifest.json) · [오른쪽 0.5배속](../../ArtLibrary/Characters/Lem/Run/run-right-slow.gif) · [좌우 0.5배속](../../ArtLibrary/Characters/Lem/Run/run-both-slow.gif)

## 왼쪽 대시 고개 각도 조정

사용자가 정면판이 길게 보이고 좌우 얼굴 기울기가 다르다고 했다. 우향 얼굴을 반대 방향의 각도 기준으로 사용해 좌향 각 컷에서 우체통과 모자를 더 왼쪽으로 돌려 그렸다. 정면판과 투입구 폭을 원근상 줄이고 황동 원판이 붙은 옆면을 더 드러나게 했다. 대기와 착지 확대 및 6자세를 대조했다. 새 작화라 세부 체형 윤곽과 명암에 차이가 있다. 340ms와 기존 우향 원본 해시, 공통 피벗과 네 GIF를 검증했다.

[얼굴 각도 전후](../../ArtLibrary/Characters/Lem/Dash/dash-head-yaw-comparison.png) · [좌우 대시 GIF](../../ArtLibrary/Characters/Lem/Dash/dash-both.gif) · [프레임 명세](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-head-yaw/manifest.json) · [검증](../../evidence/lem-forward-dash-left-head-yaw/verification.json)

## 고개 각도 수정 전 버전으로 복구

사용자가 각도를 돌린 버전을 반려해 직전 모자 위 갈색 면 조정본을 최신 열람본으로 복구했다. 좌우·왼쪽 GIF, 0.5배속 GIF, 6컷 자세표와 비교표를 해당 버전 원본 및 기록본과 해시 대조했다. 각도 수정 시안은 해당 작업 원본과 기록에 보관했다.

[복구한 좌우 GIF](../../ArtLibrary/Characters/Lem/Dash/dash-both.gif) · [복구한 왼쪽 6컷](../../ArtLibrary/Characters/Lem/Dash/dash-left-poses.png) · [원본 프레임 명세](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-cap-trim/manifest.json)

## 좌우 제자리 대시 승인과 Unity 코딩 인계

사용자가 모자 위쪽 갈색 면을 줄인 좌향 복구본과 기존 우향을 확정했다. 원본은 좌향 [forward-dash-left-cap-trim](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-left-cap-trim/manifest.json), 우향 [forward-dash-right](../../AssetSources/Art/lem-approved-motion-followup/forward-dash-right/manifest.json)이다. 양쪽 각 6개 투명 PNG와 SHA를 확인했다. 896×640, 좌상단 발 피벗 (427,566), 컷 유지 시간 40·60·40·50·60·90ms(합계 340ms), 비반복, 루트 이동 0이다. 좌우는 각각의 원본을 사용한다. 코딩 담당은 기존 대시 코드가 이동을 모두 처리하는 상태로 표시를 연결하고 수평 좌우의 시작·재생·복귀를 Unity에서 검증한다. 이 기록은 아트 승인과 인계 범위다.

[승인 좌우 GIF](../../ArtLibrary/Characters/Lem/Dash/dash-both.gif)
