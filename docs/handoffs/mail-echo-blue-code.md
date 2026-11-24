# 재발송 실루엣 청색·투명도 후속 인계

- 사용자 선택: 조금 더 진하고 옅은 파란 홀로그램 느낌. AI가 RGB (0.65,0.85,1), alpha [0.25,0.45,0.6,0.4,0]을 채택. 기존 [0.15,0.35,0.5,0.3,0]에서 양수 단계 +0.1. 최대0.5→0.6. starts [0,.05,.15,.8,.9], 수명0.9초 유지.
- 상태: 통합 대기. 기준 develop, 기존 dirty 보존. 코드·데이터 3파일만 수정: Huntbound/Assets/Resources/Delivery/MailPresentation.json, Assets/Scripts/Delivery/DeliveryMailPresentationSettings.cs, DeliveryViewMailPresentation.cs. echo별 tint 기본값white로 기존 데이터 호환. tint.a는1만 허용하고 phase alpha만 한 번 적용. PNG/meta/전투 설정/판정·저장 변경 없음.
- 전용 CODE113 Unity6000.4.7f1 D3D11 1920×1080 실제 Play: before 및 after 전체340검사 각각exit0. 4원본 실제 흡수→재발송, 이동/회피/기본공격/LastLaunch교체 위치·방향·크기 고정, .89초 유지/.9초 종료, 연속2인스턴스 독립, pause/재개, generation 재시작/Run교체/Close/직접Destroy, 5메모리 원장 보존.
- 최종 밝기 probe는 전후89검사 각각exit0, 4원본×2밝기 RGB/peakalpha 확인. 환경SpriteRenderer만 fixture에서 어둡게 조절한 실제Play 캡처이며 자연 방조명 변경을 뜻하지 않음. 렘·적/경고·피격색은 별도이고 제품 수정은 echo.color 두 지점에만 한정. 4원본 확대 전후 직접 확인: 원형·부품 식별 유지, 금색/갈색 원본에 옅은 청색이 곱해짐.
- 첫 before/play의 palette캡처는 바닥아래 baseFloor만 바꿔 밝기 비교에 실패. 실패원인 확인후 environment sprite를 조절해 palette-before-final/palette-after-final로 재촬영. 이전 파일은 보존하되 밝기 성공 근거로 쓰지 않음. comparison-final-zoom.png가 최종 확대.
- 근거: evidence/mail-echo-blue/{before,play}/result.json, {palette-before-final,palette-after-final}/result.json 및 PNG/색·transform JSON, source-protection.json, 신규 MailEchoBluePlay.cs. 이전작업 증거 덮어쓰기 없음.
- 미검증: 물리단말/자연전투 완주/문도보/실사용자저장/SFX 별도청취. Run교체는 방바인딩 정리 검증이며 자연 문통과로 부풀리지 않음. 공유Editor/자동화/APK 사용 안 함.
- 다음: 통합에서 최종 시각 확인. GAME/TASKS는 담당에게 통합대기 요청만.

## 사용자 후속 판단
파란 곱색은 더 안 보일 수 있고 원한 것은 네온 형광 느낌이라는 사용자 수정 지시를 수신. 본 안은 이전 반려안으로 보존. 최신 구현/검토용은 docs/handoffs/mail-echo-neon-code.md와 docs/reports/mail-echo-neon.html을 참조.
