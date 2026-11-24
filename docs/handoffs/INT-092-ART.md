# INT-092 제빵소 골목 레벨 아트

2026-11-23 KST. 본편 1-1의 세 방을 대상으로 바닥 타일 변형, 생활 소품, 외곽에 세울 2D 구조물과 안개의 PNG 16장을 제작했다. 아트는 통합 대기다. 제품 임포트와 배치는 코딩 담당 범위다. [아트 모아보기](../../AssetSources/Art/INT-092/index.html) · [ready.json](../../AssetSources/Art/INT-092/ready.json) · [최종 통합 매니페스트](../../AssetSources/Art/INT-092/manifest.json)

## 바닥 타일

보수 벽돌, 갈라진 벽돌, 습기 자국, 흙과 낙엽의 타일 PNG를 저장했다. 네 장 모두 512×512 RGB이고 PPU 128, 월드 XZ 반복 크기 4×4다. 각 변의 24px는 현재 `bakery-floor-wet-brick`과 픽셀 단위로 같으며 회전하지 않은 기존 UV를 따른다. 기본 타일과 변형을 같은 그리드에서 사용한다. 셰이더가 총 네 슬롯을 사용할 경우 기본과 보수·습기·흙을 기본 조합으로 두고, 방별로 한 슬롯을 갈라짐과 바꿀 수 있다. [타일 매니페스트](../../AssetSources/Art/INT-092/terrain/manifest.json) · [타일 비교](../../AssetSources/Art/INT-092/terrain/tile-contact.png) · [반복 조합](../../AssetSources/Art/INT-092/terrain/tile-mix.png)

첫 시안의 축소 확인에서 보수와 습기 차이가 약했다. ImageGen으로 큰 보수 돌판 모둠과 길게 이어지는 젖은 띠를 재생성하고 최종 PNG에 반영했다. 194×194 타일 비교와 반복 조합에서 두 형태가 구분된다. 기존 줄눈 방향과 24px 바깥 띠는 유지했다. 실제 Unity 셰이더 혼합과 추적 카메라 거리의 가독성은 제품에서 확인한다.

## 외곽과 생활 소품

| 묶음 | 독립 원화와 재사용 기준 |
| --- | --- |
| 외곽 | 벽돌 기둥 9u, 철골 8.5u, 층진 배관 7.5u, 갈대 4.5u. 통행 면 밖에 앞·중간·뒤로 나눠 겹친다. 기존 제빵소 입면과 차양을 재사용한다. [크기와 접지 피벗](../../AssetSources/Art/INT-092/outer/manifest.json) |
| 전신주와 안개 | 전신주 317×1024, 독립 케이블 1744×218, 안개 오버레이 1536×512. 케이블은 좌우 걸림점으로 맞추고, 안개는 바깥 소품의 밑동 위에 별도 레이어로 둔다. 플레이어와 통로가 안개에 묻히지 않게 검수한다. [피벗·케이블 걸림점](../../AssetSources/Art/INT-092/atmosphere/manifest.json) · [합성 예시](../../AssetSources/Art/INT-092/atmosphere/preview.png) |
| 바닥 위 | 낡은 손수레, 우편 자루와 상자 더미, 젖은 종이, 얕은 물기, 낮은 풀. 기존 상자·자루·배수구와 조합하며, 바닥 장식은 중심 피벗, 수직 소품은 발 피벗을 사용한다. 중앙 전투 구간과 출입 통로는 비운다. [소품 명세](../../AssetSources/Art/INT-092/props/manifest.json) |

기존 PNG 18장과 세 방의 출입구·통행 외곽을 대조했다. 소품 후보 앵커와 방별 구성을 정리했으며 새 아트에 충돌이나 포장 외곽을 포함하지 않았다. 기존 추적 카메라의 기울기와 배치 레이어는 제품 설정을 기준으로 삼는다. [재사용 감사표](../../AssetSources/Art/INT-092/reuse-audit.md) · [세 방 배치 후보](../../AssetSources/Art/INT-092/reuse-footprint-proposal.png)

## 검증

16장에 대해 PNG를 디코딩하고 실제 치수, RGBA 경계, PPU, 정규화 피벗, 원본과 납품 SHA-256을 확인했다. 타일 네 장의 24px 경계를 기존 타일과 픽셀별로 대조했다. Unity 임포트와 추적 카메라의 가림, 도보 왕복과 전투는 코딩 검증 범위다. [PNG 검증](../../AssetSources/Art/INT-092/qa.json) · [ArtLibrary 반영용 행](../../AssetSources/Art/INT-092/art-library-rows.csv)

후속 아트 검토에서 방별 좌·중앙·우측 초기 캡처와 밑동 페이드 이후 세 방 중앙 캡처를 비교했다. 배관과 갈대의 밑동이 초기 적용보다 안개 안에서 흐려졌으며, 렘과 출입 표식은 읽힌다. 일부 기존 등 발판과 뒤쪽 어두운 간격은 보인다. 보수판과 젖은 띠는 실제 축소 화면에서 명확하게 나뉘지 않는다. 코딩 쪽 최종 재실행 295개 통과 결과와 캡처를 확인했다. [캡처 아트 검토](../../evidence/INT-092/art/visual-review.md) · [Unity 검증](../../evidence/INT-092/code/after/result.json)
