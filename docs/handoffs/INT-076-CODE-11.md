# INT-076 11 정지, 포기, 패배 및 반송품 회수 기록 구현 인계

- Unity 6000.4.7f1, `D:/StealTheMove/Huntbound`, `develop` 기준 `587bd3e`.
- 일시정지·포기 확인·패배는 실제 전투 월드를 어둡게 유지하고 해당 모달의 버튼과 문구를 표시한다. 버튼 키보드 포커스, 누름, 선택, 비활성을 기존 UI Toolkit 입력에 연결했다. 글자와 아이콘은 모달이나 버튼의 자식으로 두고 같은 논리 캔버스에서 맞춘다.
- 계속하기는 기존 해제 대기와 입력 초기화를 사용한다. 포기 확인을 열거나 취소하면 실행을 유지하고, 명시적인 기존 포기 확정에서만 실제 폐기 또는 저장 처리를 한다.
- 1-1 출정 상세에서 들어간 첫 배달의 패배 복귀는 검증된 호출자의 정확한 오퍼를 다시 연다. 이 발신 정보가 없는 진입은 기존 복귀 동작을 사용한다. 패배 복귀의 저장 응답이 지연되어도 확정한 목적지가 같은 재시도에 연결된다.
- 11d는 B 출정 상세의 실제 중단 기록과 상태를 표시한다. 동일 토큰·리비전으로 확인 가능한 동작만 활성화한다. [11d 구현과 파일](INT-076-CODE-11D.md)

## 변경 파일

| 경로 | 적용 |
|---|---|
| `Assets/Scripts/Delivery/DeliveryViewCombatModal11.cs`, `DeliveryViewApprovedUi.cs` | 실제 정지, 포기, 패배의 이벤트와 에셋 |
| `Assets/Scripts/HuntView.cs`, `HuntViewChapterDispatch.cs` | 첫 배달 패배 복귀에 실제 출정 상세 발신 정보 전달 |
| `Assets/Resources/Delivery/CombatModal11.uss`, `ApprovedCombatUi.json` | 모달·버튼 배치와 목적지 문구 |
| `Assets/Resources/Delivery/UiKitV3/UX029/CombatModal11/` 및 카탈로그 | 모달과 버튼·아이콘 PNG 14개 및 Unity 메타 |

## 검증

- 11 아트 납품 60개 SHA-256을 다시 대조했다. [납품 기록](../../evidence/INT-076/11/art-readiness.json)
- 1920×1080과 1280×720의 격리 Hunt Play Mode에서 11a~11c 검사 130개를 통과했다. 실제 스틱·공격 입력 차단, 누름 취소, 계속하기 해제 가드, 포기 취소와 확정, 실제 피해에 따른 패배, 새 실행 재시작, 원래 1-1 상세 복귀와 무지급을 확인했다. [변경 전 로그](../../evidence/INT-076/11/before/audit.txt) · [최종 로그](../../evidence/INT-076/11/after/audit.txt)
- 첫 적용에서 포기 제목에 필요한 글자 높이가 제목 영역을 넘었고 취소·확정의 좌우 순서가 뒤집혀 있었다. 글자 크기를 조정하고 취소를 왼쪽에 배치했다. 두 화면에서 버튼이 서로 겹치지 않고 글자·아이콘이 각 부모 안에 들어오는지 다시 확인했다. [포기 확인 화면](../../evidence/INT-076/11/after/1280/11b-abandon.png)
- 11d는 1920×1080, 1280×720, 1600×720에서 396개 검사를 통과했다. 실제 새 실행에서 만든 중단·정산 적격 기록을 재개했고, 응답 유실을 재현해 같은 요청 재조회와 중복 지급 방지를 검증했다. 옛 검증 자료의 비종료 기록은 실행 정의가 달라 현재 비교에 사용할 수 없었다. [11d 로그](../../evidence/INT-076/11/record-after/audit.txt)
- 제품 에디터에서 USS와 카탈로그, 화면 구성 메서드를 로드하고 콘솔 오류가 0건임을 확인했다. [제품 에디터 확인](../../evidence/INT-076/11/product-editor-verification.json)
- Android 기기 입력과 APK는 검증 범위에서 제외했다.
- [12개 화면군 변경 전후와 자동화 종료 보고서](../reports/INT-076-CODE-automation-end.html)
