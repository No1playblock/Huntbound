# CODE-066 적 피격 UI 아트 통합

## 결과와 기준

- 코딩대화 Codex, 2026-11-20 KST. 요청 상태 **통합 대기**. [작업 카드](../tasks/CODE-066.md)의 일회성 작업이며 반복 자동화 중지 상태를 유지했다.
- `D:/StealTheMove`, `develop`, `587bd3eccf48a95ee826664cc9880160c06860ba` 위 기존 미커밋 작업을 보존했다. AGENTS·GAME/TASKS·코딩/RPG 전투·UI·검수 지침, AI_VERIFICATION_GUIDE, CODE-061 및 UX-022 인계를 읽었다. `unity:ui`, `unity:ui-uitk`, 격리 실행에는 `unity:unity-cli` 지침을 참고했다.
- UX-022 batch01의 **실제 HP 프레임과 빈 피해 판 PNG**를 Resources에 복제하고 제품 피격 뷰에 연결했다. 원본과 바이트 동일하다. 신규 그림을 생성하거나 아트 원본을 수정한 작업이 아니다.
- 실제 HP 비율·실제 적용 피해 숫자·수명·흰 점멸·로컬 감속·VOICE-003 음향을 유지했다. Run/View 메인·모션·3방·타이틀·보상·공유 씬/에디터·APK는 이 작업에서 수정/조작하지 않았다.

## 변경 파일과 연결

제품은 기존4파일 + 신규5파일, 총9파일이다. 기존 메타는 유지했다.

| 경로 | 변경과 용도 |
|---|---|
| `Huntbound/Assets/Scripts/Delivery/DeliveryViewHitFeedback.cs` | HP 내부 트랙/프레임 분리, 피해 Label 배경에 판 연결. 추가 장식마다 PickingMode.Ignore, 기존 정리/수명 공유 |
| 같은 폴더 `DeliveryHitFeedbackSettings.cs` | 두 아트 리소스·HP 안쪽 여백·피해 판 최소 폭/높이/여백 설정 및 유효성 검사 |
| `Huntbound/Assets/Resources/Delivery/HitFeedback.json` | 실제 PNG 참조와 크기/간격 데이터 |
| 같은 폴더 `HitFeedback.uss` | 프레임·판의 9-slice와 내부 채움 스타일 |
| 같은 폴더 `HitFeedbackArt.meta` | 새 폴더 GUID |
| `HitFeedbackArt/hp-frame.png`, `.meta` | UX-022 export512×64 복제, Texture2D 임포트 |
| `HitFeedbackArt/damage-plate.png`, `.meta` | UX-022 export256×96 복제, Texture2D 임포트 |
| `evidence/CODE-066/` | 시작 사본/해시, 독립 Unity 프로젝트, 검사 소스·실행 스크립트·로그·전후 캡처·제품9파일 해시 |

HP 외곽124×16, 안쪽 좌우12/상하5이므로 기준 내부100×6이다. **fill 폭은 내부 영역의 Health/MaxHealth 백분율**이며 금속 장식을 포함한 전체 폭으로 비율을 계산하지 않는다. 프레임은 마지막 자식으로 채움 위에 그린다. 9-slice는 USS 한 경로만 사용한다: HP 원본 L/R48,T/B20, scale0.25; 피해 판 L/R32,T/B24, scale0.25. Sprite border를 중복 적용하지 않는다. 이 Unity 버전의 USS 파서는 slice-scale에 길이 단위를 요구해 `0.25px`로 기록하며 실제 resolvedStyle0.25를 검사했다.

피해 판 높이36, 글자24, 최소 폭56, 좌우 여백10, 같은 적의 세로 분산38이다. 폭은 `max(최소 폭, 글자 크기×문자 수+좌우 여백)`으로 정하며 리소스 참조/조정값은 JSON을 읽는다. 두 판의 불투명 바탕이 겹치던 위험을 세로 간격으로 줄이고 기존 머리 표식·피해 높이0.75·가로 분산15·상승42·수명0.65초를 유지했다. HP 이벤트를 재계산하거나 guard-only 숫자를 추가하지 않았다.

PNG SHA256:

- HP `29B35BEA8BA89EA4B2F4C9B9FA17D028ED74801E2FB36C0AE2731BD28A7C3C16`
- 피해 판 `375DC51489F68BC73A8AB61A932373F6048725641BDC40C2ED8C3F22559CEEA1`

새 PNG만 격리 에디터에서 sRGB·알파·Bilinear·Clamp·밉맵없음·무압축·Read/Write꺼짐·NPOT크기보존으로 임포트하고 해당 메타를 제품에 반영했다. Resources Texture2D를 UI 배경으로 사용하므로 씬/에셋 등록이나 신규 Sprite PPU 설정이 필요 없다.

## 실제 검증

검증 프로젝트는 **`evidence/CODE-066/Huntbound`**다. 배정에서 지정한 CODE-061 검증본의 Assets/Packages/ProjectSettings를 복제하고 승인된 이번 제품9파일만 갱신했다. Unity6000.4.7f1 숨김 batchmode/D3D11, 1280×720 및1600×720 RenderTexture·실제 UI Toolkit/전투 뷰를 사용했다. 전용 DeliveryPlayTestProfile/중앙 factory가 부팅 전에 evidence 안의 프로필을 선택해 실제 사용자 저장에 연결하지 않는다. CLI 업데이트 확인은 네트워크 DNS 오류였으며 프로젝트 지정 버전의 설치된 Editor 실행 파일로 검사했다.

| 실행 | 실제 결과 |
|---|---|
| `art-import-v2.log`, `Code066ArtImport.Run` | 종료0. 두 PNG 실제 임포트 크기/밉맵/비읽기 확인, 누락 아트 설정·잘못된 HP inset 거부. 초기 slice-scale 단위 경고는 이후 수정했으며 최종 Play 로그에는 해당 경고 없음 |
| **`art-play-v4.log`**, `Code066HitPlay.Run` | **1546 PASS, 종료0**, 카메라3221표본, `art-play-v4/` PNG30장 |
| **`first-regression.log`**, `Code066FirstDeliveryRegression.Run` | **143 PASS, 종료0**. 기존 첫 배달의 공격·회피·예고/후보·흡수·착지·놓기·새 입력·재발송 UI 콜백/모델 fixture 회귀 |
| `verify-products.ps1`, `verified-product-hashes.csv` | 제품9파일 모두 실제 검증본과 SHA256 일치. PNG 두 장은 UX-022 원본과 동일. 기존 파일 변화 목록 별도 보존 |

이번 최종 Play 단언 합계 **1689**다. 프레임별 시간/상태 검사도 포함한 단언 수이며1689판 완주나 사람 테스트 수가 아니다. 실패/이전 반복 실행, 선행 CODE-061의 모델118·시계8 검사를 중복 합산하지 않았다.

피격 아트 검사는 실제 titleStart·이동·공격·흡수/재발송을 사용하며 적 HP/위치/타이머를 주입하지 않는다. 가드1/2타 및 guard-only 재발송 숫자0, 실제 HP12/12와 재발송24, 실제 HP72→48 및 보스120→108, 세 적 독립 바, 막타/Won 판 보존, 재시작 미스0·중복 Render·방 전환·Close 정리를 검사했다. 흰 Sprite 셰이더/RT 흰 픽셀, 음향 요청 그룹, 전역 시간 불변·정상 Update의 실제 감속/만료도 회귀했다. 새 검사에는 모든 장식의 Ignore, 실제 panel.Pick의 공격/회피/특수 버튼 통과, 이미지 리소스/9-slice 값·안쪽 HP 폭·실제 glyph 맞춤·같은 적의 연속 판 비겹침·유한 좌표/폭이 포함된다.

캡처 순간은 명시적 timeScale0 pause다. 긴 전투 컨트롤러는 CODE-061과 같은 로컬 시계 적분 델타로 Step하며 별도 실제 활성 View.Update에서 만료/감속을 확인한다. 첫 배달143검사는 일부 의도적 모델 fixture와 UI 콜백이므로 전부 무수정 터치 플레이로 표현하지 않는다.

### 직접 연 이미지

- 변경 전: `before/hp-hit2-number-16x9.png`는 CODE-061 최종 캡처의 사본이다. 이번 시작의 피격 소스는 before에 별도 저장했다.
- 변경 후: `art-play-v4/hp-hit2-number-16x9.png`, `hp-hit2-number-20x9.png`에서 머리 위 프레임과 분리된 두12판·보라 봉투/바닥 예고를 확인했다.
- `art-play-v4/resend-hp-hit-number-16x9.png` 실제24판과48/72 바, `boss-hp-hit-20x9.png` 실제12판·108/120 바·보라 예고, `won-final-numbers-16x9.png` 마지막12판 보존을 직접 확인했다.
- `art-play-v4/three-enemy-bars-20x9.png` 및 `boss-red-warning-16x9.png`에서 세 적의 바와 빨간 충격파·위험 아이콘을 직접 확인했다. 모든30장을 육안 확인하거나 모든 가능한 카메라/HUD 겹침0을 보증한 것은 아니다.

## 발견·수정·재검증

1. 최초 `art-import-v1.log`는 검사 함수 CheckArt를 추가하기 전에 검사 코드가 먼저 컴파일돼 종료1이었다. 제품 컴파일 오류가 아니라 전용 하네스의 누락이었고 `before/incomplete-harness.cs.txt`에 보존했다. 함수 완성 후 import-v2 종료0.
2. import-v2에서 단위 없는 `-unity-slice-scale:0.25`가 길이 기대 경고를 냈다. 제품 USS를0.25px로 바꿨고 이후 Play의 실제 resolvedStyle0.25와 경고 해소를 확인했다.
3. art-play-v1/v2는20:9에서 내부 높이가6.4로 픽셀 반올림돼 정확히6이라는 검사에 실패했다. v2의 ART GEOMETRY 로그로 원인을 확인하고 제품을 바꾸지 않은 채 검사에1UI단위 반올림 오차를 허용했다. 실제 fill의 내부 폭 비율 검사는 계속 유지했다.
4. **art-play-v3의1510단언은 통과했지만 실제 캡처의 숫자 판이 화면 왼쪽으로 밀렸다.** 생성 직후 `MeasureTextSize`가 유효하지 않은 폭을 반환해 width/left가NaN이 될 수 있는데 초기 검사는 좌표 유효성을 보지 않았다. `before/feedback-v3.cs.txt`, `art-play-v3/hp-hit2-number-16x9.png`에 보존했다. 제품 폭 계산을 위의 문자 수 기반 값으로 바꾸고 유한 width/left/top 검사도 추가했다. **v4 1546 PASS 및 동일 조건의 두 화면비 직접 이미지 확인**으로 수정 판정했다. 숫자 내용·이벤트·수명은 그대로다.

## AI 작업과 사용자 판단

- 사용자가 확정한 범위는 기존 UX-022 batch01 HP 프레임·피해 판의 제품 연결과 격리 회귀다. 반복 일정은 중지 상태를 유지하라는 지시를 따랐다. 사용자 미적 승인 이유나 아직 하지 않은 손 조작을 추정하지 않았다.
- Codex가 코드/설정·메타 연결, 검사·캡처 판독·기록을 수행했다. 읽기 전용 보조 리뷰에서 내부 HP 비율, 9-slice 배율, Ignore 자식, 불투명 판 간격의 위험을 확인했고 구현/검사에 반영했다. 도구에 세부 모델명이 표시되지 않아 모델명 미확인으로 기록한다.
- AI의 스타일 선택은 납품 프레임 제안124×16을 사용하고 작은 피해 판/문자 간격을 실제 캡처에 맞추는 것이었다. 자동 통과만으로 판정을 끝내지 않고 직접 이미지에서 좌표 오류를 발견해 고쳤다.

## 보존·통합 요청과 한계

- `existing-file-changes.csv`에서 이번 승인4파일 외에 시작 해시와 달라진 `DeliveryGrowthMaintenanceVerify.cs`, `HuntView.cs`, `DeliveryView.cs`, `Growth/DeliveryGrowthLedger.cs`, `Growth/DeliveryGrowthSettings.cs`를 관찰했다. **이 작업에서는 해당5파일을 수정/복구하지 않았다.** 동시 작업 변화로 기록하고 그대로 보존했다. 그 변경은 이번 CODE-061 기반 격리 검증본에 섞지 않았다.
- 제품9파일과 기존 메타를 함께 인수하고 GAME/TASKS 상태는 통합 담당이 갱신한다. 씬 변경 없이 Resources/설정으로 연결된다. 이번 `DeliveryHitFeedbackSettings` 새 필드는 필수이므로 C#만 단독 반영하지 말고 JSON·아트·USS를 함께 반영한다.
- 다음 우선순위는 **통합 최신 결합판에서 새3방/모션과 함께 실제 손 조작으로 HP/판 위치와 예고 가독성을 확인**하는 것이다. 이번 검사본이 동시 작업의 최신 Run/View·성장 변경까지 검증했다고 해석하지 않는다.
- Android 실기기 터치·컷아웃·GLES/Player·성능 측정·사람 음향 청취/믹스·처음 사용자 가독성 평가는 미검증이다. APK 추출/배포 없음. 기존 Unity SearchDatabase 시작 예외/라이선스 진단이 있어 콘솔 오류0으로 보고하지 않으며 최종 하네스 완료와 종료0을 근거로 한다.
