# INT-096 전투 VFX 아트 인계

## 렘 회수봉 휘두름 1·2타 인계

2026-11-24 KST. 수평 기준 1타는 위에서 아래, 2타는 아래에서 위로 보이는 호를 각각 네 컷으로 ImageGen에서 만들었다. 캔버스 384×192 RGBA, 각각 100ms, 한 번만 재생한다. 기존 제품의 수평 타격 컷 위에 합성해 갈고리 끝과 궤적의 위치를 확인했다. 방향별 갈고리·주먹 중심은 실제 제품 PNG 6장에서 확인해 원본 좌상단 좌표와 해시를 기록했다.

| 자산 | 프레임·배치 계약 | 미리보기 |
|---|---|---|
| 1·2타 휘두름 | [투명 프레임](../../AssetSources/Art/INT-096/vfx/frames/) · [sweep.json](../../AssetSources/Art/INT-096/vfx/metadata/sweep.json) | [1타](../../AssetSources/Art/INT-096/vfx/previews/lem-sweep-01.gif) · [2타](../../AssetSources/Art/INT-096/vfx/previews/lem-sweep-02.gif) · [현행 제품 포즈 정적 합성](../../AssetSources/Art/INT-096/vfx/previews/lem-sweeps-product-pose.png) |

`BasicImpact` 발생 시 한 번 시작한다. 0.8배속에서 개별 시작 후 162.5ms/118.75ms이며 기존 소인 접촉, 피해 및 히트 점멸과 분리한다. 앵커는 타격 컷의 갈고리이며 주먹→갈고리의 투영 방향으로 회전한다. 좌향에는 X 반전, 사선에는 해당 실제 포즈 좌표를 사용한다. 월드 폭은 아트 제안값이다. Unity 재생·이벤트 중복 및 사선 실제 렌더는 코딩 검증 항목이다. 이 소스는 임포트 검토 대기 상태다.

## 몹 구동·제동 먼지, 압력 링·파편 인계

ImageGen으로 구동 먼지, 제동 먼지, 압력 링, 지면 파편을 각각 네 컷씩 그렸다. 회수봉까지 총 6개 클립·24개 투명 PNG다. 구동과 제동은 붉은색·보라색 대신 중립 먼지로 표시한다. 압력은 중앙이 비어 있는 원형 확산과 지면 파편을 각각 배치한다. 각 공격의 월드 스케일, 배치 앵커 및 발동 계약은 [ready.json](../../AssetSources/Art/INT-096/vfx/ready.json)에 있다.

| 실제 공격 ID | 효과 / 재생 시점 |
|---|---|
| `patrol-marked`, `patrol-ordinary` | 실제 Active 진입 시 후방 구동 먼지, 정상 회복 전환에서 제동 먼지 |
| `supervisor-dash` | 순찰기 구동과 제동을 1.4배로 표시 |
| `int077-rotor-lateral` | 0.72배 중립 먼지. 횡이동 무피해 규칙 유지 |
| `supervisor-pulse`, `int077-clamp-pulse`, `int077-rotor-pulse` | Active 진입 1회에 압력 링과 파편. 기존 공격별 원형 반경과 예고 유지 |
| `sealer-shot`, `sealer-purple-shot`, `int077-pressure-shot` | 기존 포구 연결 3컷·90ms를 재사용. 포구에 별도의 폭발을 겹칠 필요가 없는 것으로 판단 |

기존 포구 PNG 세 장과 설정의 간격·색·알파를 열어 확인하고 해시를 기록했다. 순찰·감독기 돌진과 회전기 횡이동은 실제 Active 전환에 한 번만 재생하며, 제동은 정상 종료에만 연결한다. 압력 링의 PNG에 원근이 이미 표현돼 있다. 바닥 쿼드에 붙이는 경우 그 압축을 먼저 보정하고, 화면 배치라면 해당 카메라의 지면 투영 비율을 한 번만 맞춘다. 링의 최대 시각 지름은 현재 반경 기준 판정 지름의 약 72%를 제안한다. 접촉·피해·흡수·재발송 큐는 기존 계약을 따른다.

[구동·제동 자세표](../../ArtLibrary/VFX/INT-096/Combat/drive-poses.png) · [압력·파편 자세표](../../ArtLibrary/VFX/INT-096/Combat/pressure-poses.png) · [기존 캡처 기반 정적 합성](../../ArtLibrary/VFX/INT-096/Combat/enemy-effects-static.png)

## 검증과 다음 연결

384×192 RGBA 24장의 잘림과 해시, 각 클립의 네 PNG와 GIF 재생 간격, 7개 실제 적 공격 ID의 대응을 검사했다. 정적 합성과 확대 자세표에서 반대 궤적, 압력 링 중앙의 투명 영역, 제동·구동 먼지의 바닥 방향을 확인했다. 정적 합성은 기존 Unity 캡처 위에 새 아트를 합친 것으로 이번 에셋을 실행한 화면은 아니다. [검증 기록](../../evidence/INT-096/art-vfx/validation.json) · [ArtLibrary 등록 행](../../AssetSources/Art/INT-096/vfx/artlibrary-rows.csv)

코딩은 ready.json의 실제 경로를 원본으로 사용해 모션과 별도 표시 큐로 연결한다. 1920×1080에서 좌·우·사선, 헛스윙과 실제 명중, 가드·경고 가림, 마주 보는 돌진과 횡이동, 포구 연결 중복, 중단과 방 교체를 확인한다. 상태는 아트 인계 완료·제품 재생 검수 대기다. 투사체 본체는 별도 담당 인계를 따른다.

## 실제 Play 캡처 아트 검토

코딩의 1920×1080 헛스윙 캡처 6방향×2타를 50ms 최고 구간끼리 비교했다. 수평에서 1타 궤적은 갈고리 아래, 2타 궤적은 위로 이어지고 좌향도 그 방향 관계를 유지했다. 사선에서도 상하 차이는 읽힌다. 위 사선의 일부 컷은 호와 갈고리 사이에 여백이 생기므로 갈고리에 전 프레임 밀착하는 것으로 판정하지 않는다. 정지 컷으로는 그 여백의 실시간 체감을 확인할 수 없다. [6방향 실제 화면 비교](../../evidence/INT-096/art-vfx/actual-sweep-six-direction-peaks.png)

집게기 Active 첫 컷과 감독기 일시정지 캡처에서 중립색 압력 링은 붉은 경고 원 안에 남고 경고 원 외곽과 HP바를 가리지 않았다. 발동 직후에는 본체와 붉은 사선에 겹쳐 지면 파편이 옅게 보인다. 집게기 최고 구간의 파편 가독성은 이 첫 컷만으로 판정하지 않는다. [집게기 발동 캡처](../../evidence/INT-096/code/enemy-play-v1/int077-clamp-pulse-active.png) · [감독기 압력 링 캡처](../../evidence/INT-096/code/enemy-play-v1/pause-pressure-ring.png)
