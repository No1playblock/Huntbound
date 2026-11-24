# CODE-014 2D 스프라이트 전투장

- 전투장 바닥, 옆면, 문, 나무와 엄폐물을 2D SpriteRenderer로 표시한다. Unity 카메라는 XY 정사영이며 경기장 투영은 논리 XY에서 화면 XY로 적용한다.
- 실제 바닥 경계, 공격 예고, 이동, 출구 및 전투 입력을 보존한다. 캐릭터와 지형 소품은 발·밑면의 논리 깊이 순서로 정렬한다.
- 범위는 HuntView 런타임 partial, HuntCombatMedia의 연출 투영, HuntConfig/Hunt.json 및 이 작업 인계다. 씬, PNG와 임포트, Unity 에디터는 통합 담당이 관리한다.
- 코드에서 자산과 크기를 설정 데이터로 읽는다. ART-011은 gate, tree, rock 스프라이트를 제공한다. 기존 이미지·스프라이트로 대체 표시할 수 있다.
