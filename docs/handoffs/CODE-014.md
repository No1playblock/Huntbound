# CODE-014 전투장 2D 스프라이트 인계

## 결과

- 코딩 하위 에이전트가 2026-11-14에 [CODE-014 작업 카드](../tasks/CODE-014.md) 범위를 구현했다. 통합 대기 전환을 요청한다.
- 작업 기준은 `D:\StealTheMove`의 `develop` 커밋 `587bd3e`와 CODE-013 적용 작업 트리다. 기준 화면은 [변경 전 Play Mode 캡처](../../evidence/CODE-014/before-room-opening.png)다.
- 사용자가 요청한 2D 전투장을 구현하기 위해 통합 담당이 렌더링, 접지, 검증을 역할별로 나눴다. Codex 코딩 하위 에이전트가 런타임과 설정을 수정했다. 이 세션에서 확인 가능한 모델명은 없다.

## 변경 파일과 산출물

| 파일 | 변경 |
| --- | --- |
| [HuntViewSpatial.cs](../../Huntbound/Assets/Scripts/HuntViewSpatial.cs) | XY 정사영에서 색상 바닥, 기존 이미지 부분 크롭, 얕은 전면 단면, 문·나무·엄폐물과 접지 그림자를 스프라이트로 표시한다. 소품 이미지의 원본 비율을 유지하며 하단 가운데를 발 위치에 맞춘다. 문 이미지가 없으면 색을 입힌 직사각형 스프라이트 세 장을 쓰고, 나무·바위 이미지가 없으면 기존 엄폐물 스프라이트를 사용한다. |
| [HuntView.cs](../../Huntbound/Assets/Scripts/HuntView.cs), [HuntViewExpansion.cs](../../Huntbound/Assets/Scripts/HuntViewExpansion.cs) | 전투 논리 XY를 화면 XY로 투영한다. 사선 경고의 전체 변환, 원형 경고·출구, 캐릭터와 지형 소품이 같은 바닥을 기준으로 배치된다. 겹친 캐릭터와 소품은 논리 깊이와 안정적인 동률 순서로 정렬한다. |
| [HuntCombatMedia.cs](../../Huntbound/Assets/Scripts/Presentation/HuntCombatMedia.cs) | 동료를 발 깊이로 정렬하고 부적과 피격 효과를 XY 위에서 재생한다. 부적과 피격 효과는 캐릭터보다 앞에 표시한다. |
| [HuntConfig.cs](../../Huntbound/Assets/Scripts/Rules/HuntConfig.cs), [Hunt.json](../../Huntbound/Assets/Data/Hunt.json) | `presentation.arenaSprites`에 자산 경로, 화면 크기·여백, 스프라이트 크기·접지 오프셋, 바닥·그림자 설정을 둔다. |

## 실제 검증

- JSON 파싱, 3D 전투장 런타임 참조 제거, 추적 파일의 `git diff --check`를 확인했다.
- 통합 담당의 첫 Play Mode 실행에서 XY 정사영, 3D MeshRenderer·Collider 부재, 같은 크기, 바닥 네 방향 이동 제한, 출구, 대각 찌르기·회전 공격·두 번째 지면 폭발 정합, 엄폐물 앞·뒤 순서, ART-011의 Sprite 임포트가 통과했다. 16:9·20:9 확인과 지역별 진입 테스트도 실행했다. [첫 렌더 로그](../../evidence/CODE-014/first-sprite-render.log)
- 첫 2D 렌더에서 나무 발과 바닥 후면 사이에 어두운 공백이 보였다. 기존 설정의 양수 후면 오프셋이 두 발을 바닥 밖에 놓는 것을 소스에서 확인했다. 문을 논리 후면 경계 Y=3.1에, 나무 발을 Y=2.98과 Y=2.48에 옮겼다. 같은 입력으로 최종 위치와 접지 그림자를 재검증했다. [수정 전 2D 캡처](../../evidence/CODE-014/first-sprite-room.png)

- 최종 격리 Unity Play Mode에서 문과 나무 두 개의 접지, 16:9·20:9, 경계 네 방향, 엄폐물 깊이, 공격 예고와 출구 정합이 통과했다. 최종 캡처에서 플레이어와 적 발 그림자가 보인다. 16:9 첫 방에서 문 지붕과 상단 HUD가 겹치며 흰색 문구는 읽힌다. [렌더 로그](../../evidence/CODE-014/ArenaSpriteCapture.Run.log) · [16:9](../../evidence/CODE-014/room-opening.png) · [20:9](../../evidence/CODE-014/room-wide-20x9.png)
- 통합 담당이 기존 다중 적 출전과 전투, 약초골 보스 패턴 회귀 검증을 실행했다. [다중 적 로그](../../evidence/CODE-014/HuntBuild.VerifyEncounterRevision.log) · [약초골 보스 로그](../../evidence/CODE-014/HuntBuild.VerifyHerbCombat.log)

## 통합 담당이 할 일

1. `Resources/HuntExpansion/Art/Arena2D/{gate,tree,rock}.png`를 Sprite (2D and UI), Single, Full Rect, 알파 투명으로 임포트했다. 자산 교체 시 투명 여백은 소품의 실제 발이 이미지 아래 가운데에 오도록 자른다. 런타임은 Sprite.bounds로 가져오기 피벗과 PPU 차이를 보정한다.
2. 씬의 전투 카메라와 스프라이트 참조를 통해 네 방향 이동, 출구, 대각선 띠와 원, 캐릭터와 소품 깊이, 동료·부적 효과를 확인한다. 최종 화면에서 문과 나무의 접지, 16:9·20:9 프레임과 발 그림자를 확인한다.
3. Android 빌드, 실기기 입력 검증은 미실행이다.

