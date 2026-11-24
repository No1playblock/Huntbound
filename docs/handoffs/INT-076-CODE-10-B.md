# INT-076 10a–10c 반송품 회수의 경로·임시 효과·보급

## 적용

- `D:/StealTheMove/Huntbound`의 Unity 6000.4.7f1, `develop` 기준 `587bd3e`에서 기존 반송품 회수의 UI Toolkit 메뉴에 분리 납품 아트를 적용했다. 10d 봉인 해제전의 다음 라운드는 별도 담당이 연결한다.
- 경로와 효과 카드를 누르면 미리 선택한다. 의도적인 효과 없음은 빈 선택과 구분한다. 실제 확정은 현재 단계에서 표시한 기존 토큰과 원래 회수 계약을 사용한다.
- 안전·위험 경로의 설명과 효과 이름은 실제 콘텐츠 데이터를 표시한다. 보급에서 현재 체력과 미리보기 수치를 계산하고, 최대 체력에서는 받기를 비활성화한다. 수락과 건너뛰기 뒤에는 실제 전후 수치를 표시하고 `bProductNext`로 기존 다음 노드로 간다.
- 논리 캔버스를 안전 영역 안에 배치했다. 도안의 스탬프, 그림과 수치, 버튼 글자는 각 카드와 장부의 자식으로 배치한다.

## 변경 파일

| 파일 | 적용 |
| --- | --- |
| `Assets/Scripts/Delivery/RecoveryExpedition/Product/DeliveryViewRecoveryProduct.cs` | 기존 입력, 토큰, 보급 결과 전달 |
| 같은 폴더의 `DeliveryViewRecoverySelection10.cs` | 경로·효과·보급의 상태별 표시 |
| `Assets/Resources/Delivery/RecoveryExpedition/Product/RunChoice10.uss` | 배치, 버튼 상태 이미지와 안전 영역 맞춤 |
| `Assets/Resources/Delivery/UiKitV3/UX029/RunChoice10/`과 `Catalogs/RunChoice10.json` | 준비된 분리 PNG 28개와 Unity 메타, 공유 카탈로그 ID 16개 |

## 검증

- 납품의 SHA-256 80개와 제품 PNG 28개의 원본 일치, 새 Texture GUID의 프로젝트 전체 중복 여부, 카탈로그 ID 중복 여부를 검사했다. 동일한 인벤토리 버튼, 인장과 보급 화살표는 기존 리소스를 재사용한다. [납품과 제품 정적 대조](../../evidence/INT-076/10/b-static-verification.json)
- 격리된 실제 Hunt 씬의 Play Mode에서 1280×720과 1920×1080을 비교했다. 변경 전 93개, 변경 후 10d와 합계 464개 확인이 통과했고 두 프로세스 종료 코드는 0이다. [변경 전](../../evidence/INT-076/10/before/audit.txt) · [변경 후](../../evidence/INT-076/10/after/audit.txt)
- 실제 세 B 출정에서 창을 열어 제공된 효과를 누르고 명시적인 효과 없음 및 실제 효과 확정을 각각 검증했다. 미리 선택한 경로는 확정하기 전 토큰과 원장을 바꾸지 않았다. 안전 확정 후 보급에 도달했고 위험 확정 후 보급 전에 전투에 진입했다. [안전 경로](../../evidence/INT-076/10/after/1280/10-route-safe-heal.png) · [위험 경로](../../evidence/INT-076/10/after/1920/10-route-risk.png)
- 실제 보급에서 체력 66의 미리보기가 96에 맞았고, 수락 후 96을 표시했다. 체력 100에서는 받기 버튼을 비활성화했고 건너뛰기로 체력이 유지됐다. 보급의 전후 수치, 아이콘, 버튼 글자가 두 해상도에서 부모 영역 안에 들어왔다. [보급](../../evidence/INT-076/10/after/1280/10-supply.png) · [최대 체력](../../evidence/INT-076/10/after/1920/10-supply-full.png)
- 검증기는 실제 전투의 피해 이벤트와 시계를 가속하고 UI Toolkit 포인터로 선택했다. Android 실기기 입력은 확인하지 않았다.
