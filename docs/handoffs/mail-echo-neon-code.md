# 재발송 네온 형광 재질 인계

2026-11-23 KST, develop. 사용자 선택: 이전 파란 곱색은 의도와 달랐으며 더 밝은 네온 형광 재질을 요청. 결과는 사용자 최종 취향 승인 전 검토용 / 통합 대기.

## 실제 변경
- Huntbound/Assets/Resources/Delivery/Effects/MailEchoNeon.shader(+신규 meta): Built-in Sprite unlit/premultiplied alpha. 원본 RGB에 cyan을 단순 곱하지 않고 luminance를 0.65~1 밝기로 재매핑, 원본색10% 유지, 얇은 내부 alpha경계 rim 0.35. 외부halo/카메라 bloom/전체 노출·조명/새PNG 없음. 셰이더의 밝은 코어로 실제 LDR 카메라에서도 형광색이 보이게 처리.
- MailPresentation.json: echoShader와 neonColor(.12,1,.8,1), mix .9/minimum .65/rim .35 추가. 기존 alpha [0.25,.45,.6,.4,0], starts [0,.05,.15,.8,.9], 수명.9/scale/offset/source/sprite 그대로. 색·강도·림 모두 데이터 조절 가능. 이는 AI 초기안이며 사용자 색상 확정으로 간주하지 않음.
- DeliveryMailPresentationSettings.cs: 옵트인 재질 파라미터 validation, 기존데이터는 경로없으면 원래 곱색 경로.
- DeliveryViewMailPresentation.cs: View당 echo전용 Material 한 개 공유, generatedWarningAssets 수명으로 Dispose. SpriteRenderer에는 원래phase alpha 한 번만, material사용시 흰RGB. MPB로 각sprite의UVrect를 설정해 경계샘플clamp, SpriteVert의flip/atlas/externalAlpha 지원. position/sorting/depth/instance/launch/정리경계 수정 없음. 실제 native sprite들은 개별texture; packedatlas/ETC 기기 동작은 미검증.

## 검증
- 격리 CODE113 Unity6000.4.7f1 / D3D11 실제Play. blue곱색 baseline1920 89검사, 최종neon1920 전체349검사, 1280×720 밝기matrix97검사, 1280 실제leftlaunch89검사 모두 exit0.
- 순찰/봉인/감독/압송 4원본 실제흡수→재발송. 밝은/어두운 환경sprite 밝기표시fixture에서 비교. 자연방조명 변경 검증으로 과장하지 않음.
- .89 visible/.9 expiry, launch transform 고정(이동/방향전환/회피/기본공격), unrelated LastLaunch/독립중첩/개별만료, pause/재개/restart/Run교체/Close/직접Destroy, 최종shared material Dispose, 5메모리원장 보존.
- 왼쪽 실launch flipX/UVrect, 반대방향이동 고정, .89/.9 및 echo만재질사용 확인. 원본 PNG/meta 보존, renderer source종류 유지. 다른 본체·피격흰flash·경고 재질은 이 재질을 사용하지 않음.
- comparison-1920-zoom.png(4원본×전후×2배경)와 small-contact.png 직접열어 부품식별/밝아진cyan형광/빈투명모서리사각형없음/큰번짐없음 확인. 스프라이트별 silhouette mask는 원본alpha 그대로이며 추가 스캔라인/점멸/왜곡 없음.

## 실패와 교정
1. 첫 materialPropertyBlock 필드초기화가 MonoBehaviour constructor 제한에 걸려 시작실패. InitializeMailPresentation에서 만들도록교정. rejected-first-init에 로그/결과보존.
2. 기존 Sprite의 HasPropertyBlock을 UV설정 완료로 오인해UVrect 미설정. left 실제검사가 검출. 자기 _SpriteUVRect의유효범위를확인하는캐시로 교정. rejected-first-uv 보존. 교정후1920전체/1280/left실제회귀 재실행.

## 근거/한계
- evidence/mail-echo-neon/play/result.json, small/palette-after-final/result.json, left/small/play/result.json, 각PNG/renderer-color/material/transform JSON, source-protection.json, MailEchoNeonPlay.cs.
- docs/reports/mail-echo-neon.html. 앞 blue보고서는 최신 사용자 반려본으로 별도보존. 원본텍스처재생성 없음.
- 실제사용자저장/공유Editor/APK/물리단말/모바일GPU/압축atlas/자연전체전투·문통과/SFX 별도청취는 이번미검증. Run교체 정리는 자연문통과와 구분. Built-in pipeline 유지. 180도/피해/흡수재발송타이밍은 제품코드 변경없고 실제model 명령회귀 범위에서확인.
- GAME/TASKS와타작업문서는 수정하지 않음. 통합/전투에 검토용 결과 전달하고 최종색 취향은 사용자 판단 대기.
