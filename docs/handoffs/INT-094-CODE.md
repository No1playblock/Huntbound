# INT-094 코딩 인계

2026-11-24 KST. 제품 `Huntbound`의 develop `587bd3e` 작업본과 전용 CODE113 Unity 사본을 사용했다. 요청 상태는 **통합 대기**다. 코드 작성과 전용 Unity 사용권을 반환했다.

## 연결

- 1-1 `BAK_T01~T03`의 기존 바닥·출입 폴리곤을 같은 위치에서 렌더링한다. 바닥과 연결 통로가 공유하는 거리 마스크로 거친 외곽 띠와 작은 이 빠짐을 구현했다.
- 기존 지면 볼륨 안개의 밀도를 4에서 6.1로 올리고 차콜색을 사용했다. 기존 카메라·렘은 60도, 옥외·지면 upright 소품은 30도, 데칼과 평면 표시는 수평이다.
- 각 방의 장식 상자 2개, 자루 2개, 손수레 1개, 우편 더미 2개가 기본 공격의 실제 명중 순간에 반응한다. 렘의 기존 명중 부채꼴을 사용한다. 해당 출정 동안 방 이동과 재방문을 거쳐 잔해를 유지하며 새 출정에서 초기화한다.
- 투명 PNG 16장을 원본과 같은 SHA-256으로 등록했다. 스프라이트는 128 PPU 및 계열별 공통 피벗을 유지한다. 파괴 세 컷을 각각 50ms, 70ms, 85ms 동안 보여준 다음 마지막 잔해를 유지한다. 누락된 클립은 원형 소품을 유지한다.

| 경로 | 용도 |
| --- | --- |
| `Huntbound/Assets/Scripts/Delivery/{DeliveryRun,DeliveryView,DeliveryViewEnvironment,DeliveryViewWalkFloor,DeliveryViewBreakableScenery,DeliveryViewFloorEdge94}.cs` | 기존 공격 명중 이벤트 연결, 방별 잔해 표시, 바닥 외곽 거리 마스크 |
| `Huntbound/Assets/Resources/Delivery/ChapterStages/INT091/Environment-BAK_T0{1,2,3}.json` | 30도 기울기, 바닥 셰이더와 클립 카탈로그, 개별 소품의 상호작용 설정 |
| `Huntbound/Assets/Resources/Delivery/ChapterStages/{INT093/HeightFog.json,INT094/FloorMixEdge.shader}` | 볼륨 안개 농도 및 바닥 셰이더 |
| `Huntbound/Assets/Resources/Delivery/Environment/INT094/` | 파괴 아트, 텍스처 설정 및 시간 데이터 |

## 실제 검증

| 확인 | 결과 |
| --- | --- |
| 1920×1080 Unity 6000.4.7f1 D3D11 실제 Play | 950개 검사와 7,662 모델 스텝 통과. [결과](../../evidence/INT-094/code/after-v4/result.json) |
| 소품 명중과 상태 | 기존 공격 입력으로 원거리·뒤 방향 빗나감, 원형·충격·파손·낙하·잔해별 스프라이트, 다시 때리기, 방을 왕복한 뒤 잔해 유지, 전투 중 파괴와 같은 View에서의 실제 재출정 복원을 확인. [실제 캡처 비교](../../evidence/INT-094/code/animation-evidence.jpg) |
| 카메라와 경계 | 세 방에서 upright 기울기 30도·데칼 수평·기존 앵커, 렘·카메라 60도, 공용 바닥·출입 마스크를 확인. [첫 방](../../evidence/INT-094/code/after-v4/fresh-profile-02-room-one-fighting.png) · [두 번째](../../evidence/INT-094/code/after-v4/fresh-profile-04-room-two-arrival.png) · [감독기](../../evidence/INT-094/code/after-v4/fresh-profile-08-boss-arrival.png) |
| 안개 | 같은 위치에서 안개 켜기·끄기를 비교했다. 낮은 외곽 픽셀 146,838개에 변화가 있었고, 보호 픽셀 546,596개와 상한 위 202,481개, 렘과 HP 바의 불투명 픽셀은 바뀌지 않았다. [픽셀 검사](../../evidence/INT-094/code/after-v4/fresh-profile-room-one-optics.json) |
| 원래 진행 | 새 프로필, 지급 이력이 있는 프로필 모두 정상 입력으로 세 방 전투·도보 왕복·보상을 확인했다. 기존 지급 재확인 중복과 다른 원장 쓰기는 0건이었다. [결과](../../evidence/INT-094/code/after-v4/result.json) |
| 소스 | 제품과 사본의 담당 파일 55개와 원본 PNG 16개의 SHA-256을 대조했다. 기존 세 방의 각 앵커와 설정은 지정된 변경만 있었다. [대조 기록](../../evidence/INT-094/code/source-audit.json) |

## 검증 중 교정

1. 새 기준 캡처 시도는 Windows 샌드박스의 라이선스 연결 거절에서 중단했다. 같은 프로젝트의 기존 [INT-093 실제 첫 방](../../evidence/INT-093/code/after-final-v2/fresh-profile-02-room-one-fighting.png)을 변경 전 비교에 사용했다.
2. 기존 연구용 검수 코드의 출력 경로 제한을 INT-094로 옮기고 기존 광학 샘플은 외곽 INT-093 스프라이트를 대상으로 유지했다. 공격 시점 검사는 기존 재생률 0.8을 반영해 모델의 실제 명중 순간으로 교정했다. 각 과정의 결과와 로그는 `evidence/INT-094/code/after*`에 남겼다.

## 남은 확인

제품에는 연결되어 있다. 대표 화면과 파괴 모션은 통합 HTML과 열람 목록에 연결할 수 있다. 격리 에디터에서 입력 경로와 렌더를 확인했고 물리 기기·APK·기기 성능은 미검증이다. 실사용자 원장, Unity 공유 인스턴스, 씬과 프로젝트 설정은 조작하지 않았다.
