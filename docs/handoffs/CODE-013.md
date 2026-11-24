# CODE-013 전투장 경계와 깊이 인계

## 결과

- 코딩 하위 에이전트가 2026-11-14에 [승인 시안](../../AssetSources/Art/ART-010/huntbound-arena-boundary-concept.png)의 바닥과 외곽 대비를 구현했다. 요청 상태는 통합 대기다.
- 작업 기준은 `D:\StealTheMove`의 `develop` 커밋 `587bd3e`와 CODE-012까지 적용된 작업 트리다. 통합 에디터 조작은 통합 담당이 맡는다.

## 변경 파일과 산출물

| 파일 | 결과 |
| --- | --- |
| [HuntViewSpatial.cs](../../Huntbound/Assets/Scripts/HuntViewSpatial.cs) | 사선 정사영을 적용했다. 앞·양옆 벽과 전면 랜딩을 제거하고, 기존 전투 범위에서 바닥이 어두운 수직 단면으로 끝나게 했다. 후방 랜딩·문·벽·나무·엄폐물을 기존 배치에 유지했다. |
| [HuntConfig.cs](../../Huntbound/Assets/Scripts/Rules/HuntConfig.cs), [Hunt.json](../../Huntbound/Assets/Data/Hunt.json) | 카메라 프레임 여백, 바닥 두께, 텍스처 강도·채도, 단면 그늘, 외곽 밝기와 지역별 팔레트를 데이터로 관리한다. |
| [SpatialArena.shader](../../Huntbound/Assets/Resources/HuntExpansion/SpatialArena.shader) | 바닥 텍스처의 색을 줄여 청보라색이 읽히게 하고, 수직 단면을 어둡게 그린다. 기존 불투명 깊이 쓰기를 사용한다. |

## 실제 검증

- PowerShell에서 JSON을 파싱해 전투 범위 X ±7, Z ±3.1과 팔레트, 셰이더 입력 이름을 확인했다. 기존 전면 랜딩과 전면·좌우 벽 생성 경로가 제거됐는지 소스에서 확인했다.
- 설정값과 정사영 계산으로 16:9의 바닥 모서리 범위가 뷰포트 X 0.086–0.914, Y 0.110–0.631에 있고, 20:9에서는 X 0.169–0.831, Y 0.110–0.631에 있음을 확인했다. 실제 화면 캡처나 Unity 재현 결과는 통합 기록을 따른다.
- 통합 담당의 격리 Unity Play Mode 검증에서 16:9·20:9 캡처, 정사영 크기, 바닥 네 방향 이동 제한, 공격 예고 띠·원의 판정 정합과 출구 정합이 통과했다. 기존 Unity Search 예외는 로그에 별도 기록됐다. [렌더 로그](../../evidence/CODE-013/render.log) · [16:9 화면](../../evidence/CODE-013/room-opening.png) · [20:9 화면](../../evidence/CODE-013/room-wide-20x9.png)
- 작업 전 화면은 [CODE-012 통합 캡처](../../evidence/INT-018/room-opening.png)를 기준으로 한다.

## 통합 담당이 할 일

1. 플레이 화면에서 네 방향 이동 제한과 바닥의 시각 경계, 기존 공격 예고·출구·캐릭터 발 위치가 일치하는지 확인한다.
2. 16:9와 20:9에서 앞·양옆 바닥 윤곽, 외부 대비, 캐릭터 얼굴과 후방 문을 확인한다. 정사영이므로 원근 카메라 검증의 거리별 스프라이트 크기 변화 대신 같은 높이 스프라이트의 화면 크기가 거리와 무관함을 확인한다.
3. 승인 시안의 사당·수목은 기존 런타임 도형으로 표시된다. 세부 아트와 실제 화면의 색은 캡처로 검수한다.
