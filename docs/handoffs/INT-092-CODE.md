# INT-092 코딩 인계

2026-11-23 KST. 상태: 통합 대기. 실제 develop / D:/StealTheMove/Huntbound, 기존 dirty/GUID/저장 보존. 사용자 범위는 본편1-1 BAK_T01~T03 표시만. AI는독립 하위담당에 floor/data/검수helper를분리했고 root가제품연결·단독CODE113 Unity·최종검증·시각판단을진행했다.

## 적용 파일
- DeliveryViewEnvironment.cs: optional4variants/seed/blendScale/sharpness와 full-rect upright rootFade 데이터 validation/binding. 누락시기존단일바닥/기존ground worldFade경로 그대로.
- DeliveryViewWalkFloor.cs: 4동일치수Texture2D bind, roomseed/blendScale/sharpness. 원래outline/passages mesh/UV/triangles/fade/도어등 코드는보존.
- 새 ChapterStages/INT092/FloorMix.shader(+meta): 4sample 고정seed/연속worldUV+warped smoothweights. sharpness2.5로우세패치보존. 회전UV/시간Random/새렌더파이프라인없음.
- 새 OuterRootFade.shader(+meta): 24외곽구조물의하단22~24%UV만fade. 독립veil와겹침. 원본PNG불변.
- INT091/Environment-BAK_T01/02/03.json만옵트인. seeds139/521/887, scale1.35, sharpness2.5, 방별tile순서/비대칭x/z/scale. 각방57독립배치(기존12+신규45): standing24(3깊이+추가far6), 별도안개8, 작은생활12, wire1. 기존외곽장식lamp-1만통합의명시허용에따라제거, 기존나머지12배치·통로등설정그대로.
- Delivery/Environment/INT092/{terrain,outer,props,atmosphere}: 원본16PNG+신규meta. terrain4 Repeat/PPU128/동일512, others12 Clamp/PPU128/manifest pivot/FullRect/NPOTNone. 원본SHA=제품=clone, 최종 final-assets-16.json.

## 실제검증
- Unity6000.4.7f1/D3D11, root전용 evidence/CODE-113/Huntbound, 실제1920×1080 Play. 새class/key/output검사후실행했고 이번evidence/INT-092/code만출력했다.
- 기존before229검사exit0. 최종after295검사exit0: fresh+기지급두프로필 세방정상명령전투, 실제Step/도보동↔서통로·역방향복귀, 동일runID/health/보관source, 재방문적재생성없음/clearcount불변/도착latch, bossproof유지, 첫회수봉1+정비부품4만지급/기지급0, 재시도동일영수증/추가write0, 다른원장bytes불변/중단복구guard.
- 공용코드최종판 별도legacy202검사exit0(이후 외곽lamp-1 데이터제거는Bakery295로재검증): standalone/warehouse/1-1/본편/재배달/B/C진입과기존실제상태UI, 지급메모리보존. 전체B/C전투재완주로표현하지않음.
- 모든actualPNG마다floor mesh가collisionfootprint와같음/material지원·4distinctTexture/Repeat 관찰. 각seed당한번 격리GPU4basis diagnostic: 같은seed rawSHA동일, seed변경차이, 4weight존재. 해당UV[-2,2] 진단은실제방전체4종우세영역비율로과장하지않음. sourceUV/geometry는이동·재진입시불변.
- 3방실제전투활성·중앙/좌/우9장·통로접근/도착/왕복·정산을원본과contact로직접열람. 렘/적/중앙교전·문앞유지, 일부구조물머리화면밖, 밑동fade+별도fog, 도보바닥과외곽구분확인. projectedbounds overlap는alpha가림합격의대체가아님. 네온최신0.9/180도등이전작업도보존.

## 재현/실패/교정
1. 첫실화면에서밑동선명: rejected-first-bases/after(첫271검사성공)보존. 기존ground worldFade를upright에연결한초안은validation실패했고 rejected-root-fade-binding에보존. 의미가독립적인rootFadeShader/rootFadeRange옵트인으로교정.
2. 통합실화면지적: 바닥은임포트후갱신된repair/damp원본2개가제품에미반영상태였다. 최신2PNG만재연결(meta보존), sharpness2.5와방별slot순서로큰보수판/젖은띠우세영역확보. 초기import해시기록은그때버전이며final-assets-16만최종이다.
3. 3방동일좌우프레임/상단검은띠: 방별비대칭offset/scale, 먼구조물6·얇은fog2, 하단풀/종이/물기4개분산추가. rejected-before-asymmetry/rejected-before-patch-dominance 보존.
4. 외곽lamp-1밝은받침은rootFade만으로충분히안가려져 rejected-lamp-fade-too-weak 보존후해당장식등배치만제거. 통로유도등불변. 최종source로전체295재검증.

## 근거와한계
- evidence/INT-092/code/{before,after}/result.json, after-accepted.log, legacy-entry/1920/result.json / legacy-entry.log.
- after 실제PNG/JSON/visual-audit, floor-probe-seed-*.{png,json}, acceptance.json/source-protection.json/final-assets-16.json.
- comparison-final.png / views-final.png / play-final.png, docs/reports/INT-092-code.html.
- 실제사용자저장·공유Editor·APK·물리단말/모바일GPU성능/보조해상도는이번미실행. GPU고정성은이실행GPU범위이며crossGPU비트동일성아님. 1920추적카메라시야검수. 일부아트타일의반복은의도적4×4UV로남아있고새절차지형/충돌을만들지않음.
- source-protection: 기존meta변경/파일삭제0. 이회차기존제품변경8파일중INT0925파일, 별도사용자승인echo-neon3파일을분리기록. 다른1-1밖콘텐츠/전투/도어/footprint/저장/UI소스bytes불변. 공용GAME/TASKS/타카드는수정하지않았고통합판정요청만한다.
