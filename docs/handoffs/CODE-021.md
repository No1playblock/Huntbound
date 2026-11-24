# CODE-021 2D 스프라이트 깊이 재질

2026-11-16 KST. 코딩 하위 에이전트가 `D:/StealTheMove` develop `587bd3e` 작업 트리에 `DepthSprite.shader`와 `.meta`를 추가했다. 검증용 연습장의 단단한 소품과 인물이 그림의 알파 윤곽을 따라 서로 가려질 수 있도록 한다. 통합 대기를 요청한다.

- 기존 바닥·접지 그림자·예고와 같은 투명 렌더 큐를 사용한다. 장면의 정렬 순서로 이 요소를 먼저 그린 뒤, 스프라이트는 `_Cutoff` 이상인 픽셀만 색과 깊이를 기록한다. 채택 픽셀은 불투명하게 합성한다.
- Unity 6000.4.7f1의 `UnitySprites.cginc`에서 `SpriteVert`가 렌더러 색·플립·기존 UV를 적용하고 `SampleSpriteTexture`가 외부 알파를 지원하는 것을 코드를 통해 대조했다. `GraphicsSettings.asset`에서 Built-in 렌더러를 확인했다. 셰이더 컴파일과 플레이 검수는 통합 담당이 진행한다.
- `Resources.Load<Shader>("HuntExpansion/DepthSprite")`로 읽는다. 셰이더 이름은 `Huntbound/Depth Sprite`, 재질 속성은 `_Cutoff`다. 연습장에 연결하고 기둥 앞·뒤·옆에서 불투명 윤곽과 투명 영역을 확인한다.
- 접지 그림자, 예고, 잔상과 같은 반투명 효과는 기존 재질을 사용한다. 알파 컷오프 수치는 연습장 스프라이트 실제 가장자리를 보고 검수한다.
