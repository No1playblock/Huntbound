# CODE-042 격자 자동 검사의 테스트 저장 격리

코딩대화 단독 담당. [CODE-041 인계](../handoffs/CODE-041.md)를 기준으로 기본 새 프로필에서 장신구 격자가 잠기면서 기존 자동 검사가 진입하지 못하는 실행 경계를 수정한다. 기존 검사와 같은 타이틀 진입 검증이 필요하면 CODE-041의 격리 프로젝트용 테스트 저장과 해금 fixture를 공용으로 사용한다. 자동 검사가 실제 사용자의 진행 저장을 읽거나 쓰지 않게 하고, 고정된 기본 경로 또는 저장 프로필을 오염시키지 않는다.

수정 범위는 `Huntbound/Assets/Editor/Delivery/DeliveryWarehousePlayVerify.cs`, `DeliveryBossPlayVerify.cs`, `DeliverySealingPlayVerify.cs` 및 전용 신규 Editor helper 1개/메타, `docs/handoffs/CODE-042.md`, `evidence/CODE-042/`다. 제품 스크립트와 공유 에디터·씬은 변경하지 않는다.

Unity 6000.4.7f1 격리본의 새 테스트 폴더에서 기존 세 실행을 각각 처음부터 수행한다. 실행별 독립 저장, 본선 해금 fixture와 실제 격자 플레이의 구분, 완료 종료 코드와 기존 검사 유지 여부를 인계한다.
