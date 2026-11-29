# INT-086 스테이지 정산 UI 인계

사용자가 선택한 1-2 정산 목업을 기준으로 1920×1080에서 사용할 분리 에셋을 제작했다.

- [기준 목업](../../AssetSources/Art/INT-086/pause-settlement-mockups/04-Stage-Settlement-Brass-Board.png)
- [패널·버튼 배치표](../../AssetSources/Art/INT-086/stage-settlement/button-state-panel-map.json)
- [PNG 치수·알파 경계·SHA-256](../../AssetSources/Art/INT-086/stage-settlement/manifest.json)
- [글자와 아이콘을 뺀 조립 검수](../../evidence/INT-086/art/stage-settlement/04-assembled-art.png)
- [ArtLibrary 목록 병합용 행](../../AssetSources/Art/INT-086/stage-settlement/art-library-rows.csv)

## 레이어와 데이터

배경 위에 `board.png`를 둔다. 상단의 `stage-plate.png`와 `stage-number-badge.png` 위에 스테이지 번호, 제목, 클리어 구분, 최종 구역 이름을 표시한다. `paper.png` 위에 기존 클립·소인·창고 그림·지급 도장 외곽을 올린다. 런타임에서 받은 품목과 수량을 각 `reward-card.png` 위에 표시한다. 실제 정산 데이터에 맞춰 카드 수와 상호작용을 결정한다.

## 출정 지도 버튼

| 상태 | PNG | 전환 |
| --- | --- | --- |
| 기본 | `map-button-normal.png` | 입력과 포커스가 없을 때 |
| 포커스 | `map-button-focus.png` | 지원되는 키보드·패드 포커스가 있을 때 |
| 눌림 | `map-button-pressed.png` | 버튼을 누르고 있는 동안. 눌림 표시가 포커스보다 우선 |

기존 `chapterStageReturn` 동작을 사용한다. 누른 채 밖으로 나가 취소하면 기존 화면에 머물고, 정상 클릭이나 탭 입력을 완료하면 출정 지도로 돌아간다. 버튼 표면, 트럭, 화살표, 레이블은 각 레이어에 배치한다. 상태 PNG 세 장은 460×77이고 완전히 같은 알파와 피벗을 사용한다.

## 아트 검증

ImageGen으로 받침판, 종이, 명판, 번호 배지, 보상 카드, 버튼 기본 원화를 새로 그렸다. 생성 원화에서 여백을 정리하고 모서리를 유지한 채 가운데 길이를 맞췄다. 버튼 포커스·눌림은 같은 원화의 명도와 색을 조정했다. 최종 PNG 8장의 RGBA, 치수, 외곽, 모서리 알파, 공용 버튼 알파 및 ArtLibrary 열람본 해시를 검증했다. 1920×1080 무문자 조립본에서 패널 간 배치와 테두리를 확인했다.

제품 등록과 실제 1-2 Unity Play 검증은 UI 화면 적용 코딩 대화에 전달했다. 제품 폴더 `Huntbound/Assets/Resources/Delivery/UiKitV3/UX029/StageSettlement04/`의 PNG 8장 SHA-256이 원본과 일치하고 각 파일에 Unity 메타가 있는 것을 확인했다.

## Unity 적용 확인

격리 Unity의 테스트 프로필에서 1-2 재배달에 출정했다. 자동 입력으로 세 방을 전투로 클리어한 뒤 확정 지급을 표시하는 새 정산을 촬영했다. 실제 캡처에서 스테이지 번호와 제목, 최종 구역, 정비 부품 ×3, 소인 합금 ×2를 확인했다. 검증은 73개를 통과했고 누른 채 밖에서 떼기, 버튼 상태 복구, 정상 클릭으로 출정 지도 복귀, 중복 지급 방지를 포함했다.

- [1920×1080 실제 클리어 캡처](../../evidence/INT-086/code/stage-settlement-brass/runtime/1920x1080/04-stage-1-2-repeat-settlement.png)
- [버튼 눌림 캡처](../../evidence/INT-086/code/stage-settlement-brass/runtime/1920x1080/04-stage-1-2-map-pressed.png)
- [출정 지도 복귀 캡처](../../evidence/INT-086/code/stage-settlement-brass/runtime/1920x1080/04-stage-1-2-return-map.png)
- [Unity Play 검증 결과](../../evidence/INT-086/code/stage-settlement-brass/runtime/result.json)
