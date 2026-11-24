# CODE-087 1장 출정·정산 UI와 아트 Unity 연결

코딩대화 담당. UX-023의 화면 구조와 ART-067 투명 아이콘을 신규 UI Toolkit 모듈에서 연결한다. 메인/B/C와 장·등급, 출정 가능 여부, 소유/지급품 및 재료를 주입받아 표시한다. 상위 지역과 B/C의 미연결 출정은 제품에서 열지 않고 검수 시나리오에서만 실제 버튼 상태를 확인한다. 기존 공용 아트는 Resources에서 재사용한다.

소유 범위는 새 `Huntbound/Assets/Scripts/Delivery/ChapterDispatchUI/`, 새 `Huntbound/Assets/Resources/Delivery/ChapterDispatchUI/`, 각각의 메타와 전용 Editor 검수, `evidence/CODE-087/`, `docs/handoffs/CODE-087.md`다. 제품 타이틀·회수봉 데이터·공유 View/씬과 기존 원장·B 검수 창은 수정하지 않는다. 방어구/장신구나 해금·효율·비용 수치를 제품 상수로 넣지 않는다. 버튼 포커스, 잠김/복귀, 현재 재료·확정 영수증 분리, 아이콘 및 패널 슬라이스를 격리 Unity 16:9/20:9에서 확인한다. 실제 출정·보상 원장 바인딩은 후속이다.
