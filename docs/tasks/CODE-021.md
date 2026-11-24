# CODE-021 2D 스프라이트 깊이 재질

- 코딩 하위 에이전트가 `Huntbound/Assets/Resources/HuntExpansion` 아래 새 스프라이트 알파 클립 셰이더와 `.meta`, `docs/handoffs/CODE-021.md`만 수정한다.
- SpriteRenderer의 아틀라스 UV, 색 및 플립을 보존하고, 보이는 픽셀만 깊이에 기록한다. 컷오프는 재질 속성으로 노출한다. 기존 렌더러 및 다른 재질에는 영향을 주지 않는다.
- 통합 담당이 검증용 콤보 연습장에만 적용하고 Play Mode를 확인한다.
