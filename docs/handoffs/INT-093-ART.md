# INT-093 제빵소 외곽 원화 인계

2026-11-24 KST. 1-1 세 방 외곽에 반복감을 줄이기 위해 ImageGen으로 여섯 계열의 독립 투명 PNG 24장을 제작했다. 먼저 완성한 3장과 전체 24장의 경로를 UI 코딩 대화에 각각 직접 전달했다. 제품 임포트, 실제 배치와 지면 높이의 월드 안개 재질은 코딩 담당이 연결한다. [전체 아트 미리보기](../../AssetSources/Art/INT-093/index.html)

| 계열 | 수량과 형태 |
| --- | --- |
| 벽돌 기둥·철골 | 각 4장, 갈라진 굴뚝과 쌍기둥, 가로대와 가새가 다른 철골. [매니페스트](../../AssetSources/Art/INT-093/structure/manifest.json) |
| 전신주·벽돌 입면 | 각 4장, Y자 주두·엇갈린 가로대·수직 전선·보강대 및 창살·통풍창이 다른 벽 조각. [매니페스트](../../AssetSources/Art/INT-093/upright/manifest.json) |
| 배관 | 4장, 높은 라이저, 삼중 아치, 지그재그 코일, 비대칭 헤더. [매니페스트](../../AssetSources/Art/INT-093/pipes/manifest.json) |
| 갈대·덩굴 | 4장, 갈대, 담쟁이, 넓은 사초, 가는 덩굴. [매니페스트](../../AssetSources/Art/INT-093/foliage/manifest.json) |

24장은 PPU 128, sRGB, 발 기준의 커스텀 피벗을 사용한다. 권장 높이는 4.6~9 월드 유닛 범위다. 본체와 밑동 알파를 남겼으며 안개·바닥·그림자·충돌은 원화에 넣지 않았다. 열린 아치형 벽돌과 철골은 기존 도어처럼 읽히지 않도록 출입축과 거리를 둔다. 방마다 전경 7개, 중경 11개, 후경 12개의 바깥쪽 후보를 제시한다. 기존 방의 도어와 행동 영역을 최종 기준으로 삼는다. [90개 배치 후보](../../AssetSources/Art/INT-093/placement-reference.json)

PNG 24장을 디코딩하고 원본·납품 SHA-256, 알파 경계, PPU 128, 피벗 범위를 대조했다. 원본 해시와 납품 해시가 각각 24개 모두 고유하다. 세 방의 실제 INT-092 추적 카메라를 기준으로 90개 배치 후보의 발 위치가 기존 통행 면 밖이고, 활성 도어 여유 폭을 침범하지 않는지 확인했다. 새 제품 화면의 다양성, 밑동 가림과 전투·통로 가독성은 코딩 실행 캡처로 확인한다. [전체 매니페스트](../../AssetSources/Art/INT-093/manifest.json) · [아트 검증](../../AssetSources/Art/INT-093/qa.json) · [ArtLibrary 병합 행](../../AssetSources/Art/INT-093/art-library-rows.csv)

## 안개 1차 실행 대조

Unity 리소스에 들어간 PNG 24장의 해시가 납품본과 일치했다. 첫 안개 켜기·끄기 캡처를 같은 시점에서 대조했다. 안개를 켜면 하단에서 소품의 검은 실루엣이 PNG 밑동 아래로 늘어져 보이고, 앞쪽 통행 바닥 일부가 푸르게 가려졌다. 안개를 끈 장면의 원본 실루엣은 정상이다. 바닥·캐릭터·통로·HUD 픽셀 보존에서 실패한 코딩 결과와 함께 재현 지점을 전달했다. 현재 아트 파일은 추가 변경이 필요하지 않으며 최종 안개 화면은 재실행으로 확인한다. [1차 안개 비교 확대](../../AssetSources/Art/INT-093/verification/prototype-fog-before-after.png) · [1차 결과](../../evidence/INT-093/code/prototype-v1/result.json)

교정 후 안개 비교와 세 방 좌·중앙·우 9장을 열었다. 검은 실루엣 늘어짐과 앞쪽 바닥에 번진 푸른 띠가 사라졌다. 배관·철골·창이 방마다 다른 위치에 보이며 일부 큰 구조물은 화면 위로 이어진다. 안개 아래로 일부 바닥판 윤곽이 희미하게 보이지만 세 방의 렘·공격 버튼·통로 표식은 읽힌다. 코딩 실행에서 방마다 독립 수직 소품 30개를 확인했고, 안개 켜기·끄기와 시간차, 실제 전투·도보와 첫 정산을 포함한 307개가 통과했다. 안개 미지원 경로 검사 52개도 통과했다. 실제 기기 성능은 이번 캡처에서 확인하지 않았다. [세 방 9장 실제 비교](../../AssetSources/Art/INT-093/verification/after-v3-three-room-visual.png) · [교정 후 안개 비교](../../AssetSources/Art/INT-093/verification/prototype-v4-fog-comparison.png) · [307개 실행 결과](../../evidence/INT-093/code/after-v3/result.json) · [미지원 경로](../../evidence/INT-093/code/fallback-v1/result.json)

## 최종 배치 시각 확인

최종 `after-final-v2`의 좌·중앙·우 비교판과 활성 전투 중 안개 켜기·끄기·시간차 비교판을 다시 열었다. 받침 앵커를 내리고 전경 식물을 가장자리로 옮긴 뒤 렘 전투선과 활성 도어 표식이 읽힌다. 일부 가까운 철골 받침은 희미하게 보인다. 최종 Play 373개, 안개 미지원 경로 52개, 외부 진입 회귀 213개가 통과한 기록을 확인했다. PNG나 원본 메타에 추가 변경은 없다. 실제 기기 성능 검증은 미실행이다. 상태는 통합 대기다. [최종 전후·안개 보고서](../reports/INT-093-code.html) · [최종 코딩 인계](INT-093-CODE.md) · [최종 Play 기록](../../evidence/INT-093/code/after-final-v2/result.json)
