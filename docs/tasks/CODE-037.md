# CODE-037 렘 중심 카메라와 걷기 애니메이션 연결

단독 담당은 코딩대화다. 기준은 현재 `D:/StealTheMove`의 `develop` 작업본이다. CODE-036 작업 파일 반환 뒤 수정한다. 카메라는 독립적으로 먼저 연결할 수 있고, 걷기 등록은 ART-054 인계를 사용한다.

## 범위

- `Huntbound/Assets/Scripts/Delivery/DeliveryView.cs`, `DeliveryConfig.cs`, `DeliveryWarehouseSession.cs`
- `Huntbound/Assets/Resources/Delivery/FirstRoom.json`, `WarehouseEncounters.json`. 전용 신규 `Art/lem-walk-*.png`와 해당 메타는 기획·통합이 먼저 등록한다.
- 카메라 중심 기대값이 바뀌는 `Huntbound/Assets/Editor/Delivery/DeliverySealingPlayVerify.cs` 검사와 `docs/handoffs/CODE-037.md`, `evidence/CODE-037/`
- 공유 에디터·씬 조작은 통합 담당이다. 격리 Unity 6000.4.7f1에서 검증한다.

## 구현과 검증

- 첫 배달과 창고 모든 방에서 카메라의 기준점은 매 프레임 렘의 위치다. 전투 진입·적 이동/처치·보스·문 이동·새 출정에도 위치 오프셋과 각도가 일정하고 적에 따라 카메라가 이동하지 않는다. 16:9·20:9에서 확인한다. 기존 공격 타격 효과의 연결과 전투 판정은 보존한다.
- 걷기는 이동 입력이 아닌 실제 지상 이동에 맞춰 반복한다. 벽·정지에선 대기, 방향은 기존 반전 방식, 콤보·공중제비·회피 등 기존 전투 표현이 우선이다. 모션 프레임과 재생 설정은 데이터로 두고 16:9 플레이와 창고 왕복에서 확인한다.
- 카메라 기준 변경 전후, 정지·이동·좌우·전투 전환 화면 및 검증 로그를 인계한다. 합성 입력과 물리 입력은 구분한다.
