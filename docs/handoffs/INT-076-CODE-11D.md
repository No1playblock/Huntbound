# INT-076 11d 반송품 회수 중단 기록 인계

## 적용

- `D:/StealTheMove/Huntbound`의 Unity UI Toolkit 반송품 회수 출정 상세에 기록 폴더를 연결했다. 저장소에 해당 출정 기록이 있고 실행 중인 반송품 회수 세션이 없을 때 화면을 연다.
- 실제 출정 번호와 조회 상태를 표시한다. 중단 기록 조회는 같은 기록 ID를 읽으며, 저장 결과를 알 수 없을 때는 고정된 토큰으로 재시도한다. 정산 복구는 실제 적격 기록에 연결했다.
- 진행 중이던 기록의 포기는 검토와 확정을 구분한다. 확정은 기존 토큰·상태·리비전 검사와 지급 없는 종료를 따르며 취소는 기록을 유지한다. `chapterReturn`은 출정 상세의 기존 뒤로 동작을 사용한다.
- 06 출정 패널의 크기 맞춤과 기기 안전 영역을 상속한다. 설명과 상태, 아이콘, 버튼을 각각 해당 행이나 버튼의 자식으로 배치했다. 기록 버튼과 뒤로의 탭 이동 범위는 폴더로 한정한다.

## 변경

| 경로 | 변경 |
|---|---|
| `Assets/Scripts/Delivery/ChapterDispatchUI/ChapterDispatchScreen.cs` | B 상세 활성 여부와 렌더 갱신 연결 |
| `Assets/Scripts/Delivery/RecoveryExpedition/Product/HuntViewRecoveryRecords.cs` | 저장 기록 조회·재시도·복구 UI 연결 및 기존 뒤로 버튼 배치 |
| `Assets/Resources/Delivery/RecoveryExpedition/Product/RecoveryRecordPanel.uxml`, `RecoveryRecordStyles.uss`, `RecoveryRecordText.json` | 폴더 구조·배치, 실시간 한글 상태 표시 |
| `Assets/Resources/Delivery/UiKitV3/UX029/Record11D/`, `Catalogs/Record11D.json` | 11d 원본 PNG 3개 임포트와 바이트가 일치하는 기존 03 기록 행 재사용 |

## 확인

- 납품 SHA-256 60개, 복사한 PNG 3개와 기존 기록 행의 SHA-256, 새 텍스처 GUID, UXML/JSON 구문을 확인했다. 1280×720, 1600×720, 1920×1080에서 폴더와 조작 영역의 환산 좌표가 화면에 들어오는지 계산했다. [정적 검증](../../evidence/INT-076/11/record11d-static-verification.json)
- 격리 Unity용 검증 도구를 준비했다. CODE-111에서 확보한 장부와 출정 해금 기록을 읽고, 현재 제품에서 새 출정을 등록하며 전투 피해 진행을 가속해 정산 적격 상태를 만든다. 실제 지급이 일어나기 직전에 저장 응답 오류를 주입하고, 저장된 출정부터 다시 열어 조회, 포기 취소, 같은 요청 재시도와 지급 1회를 검사한다. 세 해상도에서 실제 포인터 대상과 글자·아이콘 경계를 점검한다. [검증 실행 스크립트](../../evidence/INT-076/11/run-recovery-record.ps1)
- 격리 Unity에서 1280×720, 1920×1080, 1600×720의 폴더와 입력을 확인했다. 중단 조회와 포기 취소는 무기록이며, 두 차례 저장 장애에 같은 기록으로 재시도했다. 적격 기록의 정비 부품 3개·보강 원단 2개·장비 1개가 한 번만 반영되고 원래 장비 인스턴스가 유지됐다. 총 396개 검사 통과. [감사 로그](../../evidence/INT-076/11/record-after/audit.txt) · [1280×720 중단 기록](../../evidence/INT-076/11/record-after/1280/11d-interrupted.png) · [1920×1080 정산 가능](../../evidence/INT-076/11/record-after/1920/11d-interrupted-recoverable.png)
- 첫 비교 실행에서는 이전 전투 정의에 고정된 중단 기록을 현재 제품에서 검증할 수 없었다. 제품의 기록 검증은 그대로 두고 검증 프로그램에서 현재 출정 시작·저장 경로로 새 기록을 생성한 뒤 적용본을 다시 검증했다.
