# INT-076 09 도입·대사 Unity 적용 인계

- 작업 기준은 `develop`의 `587bd3e`이며 제품 프로젝트는 `D:/StealTheMove/Huntbound`의 Unity 6000.4.7f1이다.
- 기존 첫 배달의 실제 월드와 렘·자루 포즈 위에 09 대사판, 화자 이름표, 우표 프레임과 초상, 건너뛰기 버튼, 입력 해제 대기판을 적용했다.
- 기존 `BakeryIntro/Sequence.json`의 포즈와 타이밍에 따라 대사를 표시한다. 시작과 자루를 끌어오는 동안 대사판을 숨긴다. 두 대사는 기존 데이터의 `더 젖기 전에.`와 `파란 차양… 저기네.`다. 화자와 대사는 UI Toolkit의 텍스트로 그린다.
- `bakeryIntroSkip`이 기존 `FinishBakeryIntro`를 사용하며, 기존의 포인터 추적·입력 해제·완료 프레임 가드를 보존했다. 도입이 끝나거나 입력 해제를 기다릴 때 건너뛰기 컨트롤을 즉시 숨긴다. 대사판·초상·장식은 입력을 받지 않는다.

## 변경 파일

| 경로 | 용도 |
|---|---|
| `Assets/Scripts/Delivery/DeliveryViewBakeryIntro.cs` | 09 표시 트리, 도입 상태 바인딩, 게임 뷰와 안전 영역에 맞춘 균일 배율 |
| `Assets/Resources/Delivery/BakeryIntro/Intro09.uss` | 대사·이름표·초상 상대 배치, 우측 상단 건너뛰기 상태 이미지, 대기 문구 줄바꿈 |
| `Assets/Resources/Delivery/BakeryIntro/Sequence.json` | 해제 안내가 단어 중간에서 끊기지 않도록 기존 문구에 줄바꿈 추가 |
| `Assets/Resources/Delivery/UiKitV3/UX029/Intro09/` | 준비된 09 PNG 10개와 새 Unity 메타 |
| `Assets/Resources/Delivery/UiKitV3/UX029/Catalogs/Intro09.json` | 09 카탈로그 등록. 건너뛰기 화살표는 동일 해시의 기존 인벤토리 리소스 사용 |

화자판과 초상은 목업처럼 대사판 위쪽 테두리와 겹친다. 대사 컨테이너는 두 장식을 포함한 전체 경계를 사용한다. 도입 종료 후 임무 표식은 08 임무판에 포함된 표식으로 표시된다.

## 검증

- 납품 `ready.json`의 SHA-256 30개와 제품에 가져온 PNG 10개의 SHA-256을 확인했다. 카탈로그의 규격과 각 새 텍스처의 GUID를 대조했다. 1920×1080 논리 캔버스와 1280×720 환산 좌표, 원본 입력 상태 메서드의 일치 여부를 기록했다. [정적 검증 기록](../../evidence/INT-076/09/intro-static-verification.json)
- 변경 전 격리 Unity의 1280×720 두 번째 대사를 열어 기존 월드와 화자·대사·건너뛰기 배치를 확인했다. [변경 전 캡처](../../evidence/INT-076/09/before/1280/09-dialogue-2.png)
- 첫 실행에서 화면 테두리의 카탈로그 ID 접두사가 중복되어 도입 표시가 초기화되지 않았다. 코드와 카탈로그의 ID를 맞춘 후 재실행했다. 해제 안내가 한 단어 중간에서 끊기던 부분은 문구의 줄바꿈 위치를 조정했다.
- 격리 Hunt 씬의 1920×1080과 1280×720에서 08·09 합계 258개 검사를 통과했다. 시작, 자루 끌기, 타이밍에 따른 두 실제 대사, 건너뛰기 누름·취소와 재시도, 두 번째 터치 해제 대기, 같은 터치에서 전투 명령이 발생하지 않고 HUD가 돌아오는 것을 확인했다. [최종 감사 로그](../../evidence/INT-076/08/after/audit.txt) · [1280×720 두 번째 대사](../../evidence/INT-076/09/after/1280/09-dialogue-2.png) · [1920×1080 해제 대기](../../evidence/INT-076/09/after/1920/09-release-pending.png)
- 1600×720으로 열린 화면을 바꾼 상태에서도 대사와 초상, 이름표, 건너뛰기 영역을 확인했다. [1600×720 와이드 감사 로그](../../evidence/INT-076/08/wide/audit.txt)
- 제품 에디터에서 실제 09 USS와 카탈로그 리소스를 로드했고 콘솔 오류 0건을 확인했다. Android 기기 입력과 APK는 실행 범위에서 제외했다. [제품 에디터 확인](../../evidence/INT-076/09/product-editor-verification.json)
