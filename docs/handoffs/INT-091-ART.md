# INT-091 1장 레벨 아트 인계

2026-11-23 KST. 1-1~1-6의 대표 목업과 1-3 비대칭 타원을 기준으로, 현재 제품의 방별 아트를 확인하고 필요한 조립 부품을 분리했다. Unity 제품의 임포트·씬·이동·충돌은 코딩 담당 범위다.

## 산출물

아트 작업은 통합 대기다. 패키지 시작점은 [ready.json](../../AssetSources/Art/INT-091/ready.json), 시각 자료는 [분리 아트 모아보기](../../AssetSources/Art/INT-091/index.html)다.

| 묶음 | 파일 | 용도 |
| --- | --- | --- |
| 18개 방 기존 자산 | [재사용 감사표](../../AssetSources/Art/INT-091/reuse-audit.md) · [방·도어·기존 자산 참조](../../AssetSources/Art/INT-091/reuse-map.json) | 35개 기존 PNG의 GUID, PPU, 피벗, 알파 경계와 기존 방별 배치 |
| 바닥·출입구·안개 | [terrain 매니페스트](../../AssetSources/Art/INT-091/terrain/manifest.json) · [미리보기](../../AssetSources/Art/INT-091/terrain/preview.png) | 512×512 젖은 석재·마른 석판, 낮은 등 1종, 참고 외곽 6개, 기존 안개·포장 표식 연결 |
| 후면 입면 | [facades 매니페스트](../../AssetSources/Art/INT-091/facades/manifest.json) · [입면 미리보기](../../AssetSources/Art/INT-091/facades/verification/facades-contact.png) | 1-2 구호품 창고, 1-4 분류실, 1-5 검수실, 1-6 창고 셔터, 1-5 북쪽 개구부용 좌우 모듈 |
| 방별 독립 소품 | [props 매니페스트](../../AssetSources/Art/INT-091/props/manifest.json) | 구호품 팔레트, 분류함, 기록물 랙, 감독기 계기판의 2D 장식 |

## 연결 계약

- 바닥 재질은 월드 XZ에서 4×4 단위로 반복한다. 방의 바닥과 출입 통로를 같은 코딩 폴리곤으로 정의해 타일 메시와 통행 영역을 함께 맞춘다. `terrain/alpha-reference/`는 그림 외곽 참고 자료다. 타일에 차단선과 난간을 그리지 않았다.
- 낮은 출입구 등은 33×82 RGBA, PPU 128, 피벗 `(0.5, 0.0)`이다. 하나의 PNG를 통로 양쪽에 한 번씩 배치한다. 도어 데이터의 외향 벡터에 직교하는 축으로 옮겨 동·서·남·북에서 쓴다. 바닥 표식은 기존 `Delivery/Environment/BakeryAlley073/paving-transition`을 회전해 쓸 수 있다.
- 기존 저층 안개 `Delivery/Environment/INT090RoomOne/low-fog`와 끝부분 페이드를 사용한다. 통행 바닥과 입구의 발 위치는 안개 안쪽에서도 읽혀야 한다.
- 기존 `ClosedEastEdge`, `EastPassage`, 고정 난간 배치를 참조 그대로 넣으면 새 외곽 또는 북·남 통로를 막을 수 있다. 필요한 독립 아트와 데이터 방향만 연결한다.
- 1-1 제빵소 입면·차양과 1-3 기존 창문 줄은 재사용한다. 1-5에 북쪽 도어가 있을 때는 기록 검수실 좌우 모듈 사이를 실제 개구부에 맞춰 비운다. 입면은 뒤 레이어, 방 소품과 출입구 등은 발 기준 깊이 정렬이다. [동·서 및 북·남 조립 예시](../../AssetSources/Art/INT-091/terrain/door-direction-preview.png)

## 검증

ImageGen으로 바닥 재질과 등, 입면과 방별 소품을 만들었다. 검수실 좌우 모듈은 생성한 기록 검수실 입면에서 분리했다. 납품 PNG 13장의 치수, 모드, SHA-256, PPU 128을 확인했다. 바닥 타일 두 장의 상하·좌우 끝 RGB는 일치했다. 여섯 개 외곽 마스크와 미리보기를 열어 무테 외곽과 동·서 및 북·남 독립 배치 실루엣을 확인했다. Unity 임포트, 도보 왕복, 실제 충돌·가림은 코딩 쪽 검증 항목이다. [검증 명세](../../AssetSources/Art/INT-091/qa.json) · [ArtLibrary 반영용 행](../../AssetSources/Art/INT-091/art-library-rows.csv)

### Unity 반영 확인

코딩 담당이 납품 PNG 13장의 제품 임포트와 18개 방의 메시를 검증했다. 결과 파일에서 임포트·메시 563개, 경계 모델 243개, 메인 15개 방 도보·전투 491개, 제빵소 3개 방 도보·전투 211개 통과를 확인했다. 1-5의 북쪽 통로와 남쪽 도착 지점을 포함한 최종 캡처는 코딩 근거에 있다. 플레이 화면은 기존 추적 카메라와 코드 폴리곤 외곽을 사용한다. 목업의 가장자리 돌조각과 빛 반사 표현은 실제 화면에서 차이가 남는다. [시각 대조](../../evidence/INT-091/code/visual-review.md) · [메시·임포트](../../evidence/INT-091/code/mesh-import-result.json) · [메인 Play](../../evidence/INT-091/code/after/result.json) · [제빵소 Play](../../evidence/INT-091/code/bakery/after/result.json)

코딩 최종 인계에서 B/C 과거 출정 기록 읽기 141개, 명시적 복구 48개, 기존 진입 회귀 202개가 통과했다. 본편 도보·전투 검사는 최종 지형에서 진행했고, 이후 호환성 보완은 이 세 검사로 별도 확인했다. 아트 원본 변경 없이 통합 대기 상태다. [실제 전후 및 왕복 비교](../reports/INT-091-code.html) · [코딩 인계](INT-091-CODE.md) · [최종 검증 명세](../../evidence/INT-091/code/acceptance.json)
