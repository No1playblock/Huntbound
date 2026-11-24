# INT-096 비행 투사체 아트 인계

2026-11-24 KST. [실제 전투 경로](INT-096-COMBAT.md)에 맞춰 원거리 적탄 세 종류와 렘 재발송탄 두 종류를 만들었다. 현재 전투의 발사기 외형과 흡수 표식의 색상을 참조 입력으로 사용했고, OpenAI ImageGen이 그린 결과를 크롭·등록해 128×128 RGBA 다섯 장을 내보냈다. 생성 모델 버전은 도구에서 제공받지 않았다. [완성 PNG와 축소 비교](../../AssetSources/Art/INT-096/projectiles/index.html)

| 발사/원본 데이터 | 연결 경로에서 사용할 키 | 실루엣 |
| --- | --- | --- |
| `sealer-shot` | `seal-red` | 빨갛고 각진 쐐기. 회피 대상 |
| `sealer-purple-shot` | `seal-purple` | 보라색 원형 봉인과 플레어 꼬리. 흡수 가능 |
| `int077-pressure-shot` | `pressure-purple` | 보라색 캡슐과 굵은 황동 띠. 흡수 가능 |
| `seal-return` / `Delivery/Art/sealing-machine-idle` | `return-seal` | 밝은 종이 쐐기와 보랏빛 가장자리 |
| `seal-return` / `Delivery/EnemyMotion/int077-pressure-mailer/idle/frame-00` | `return-pressure` | 밝은 캡슐과 보라색 이중 포트 |

- 제안 제품 경로는 `Delivery/Art/INT096/Projectiles/<키>`다. 적탄은 공격 ID, 렘 탄은 기존 `seal-return` 및 `SourceSilhouetteId`를 함께 사용한다. 새로운 공격·재발송 모델 ID가 필요하지 않다.
- Single·FullRect·PPU128, 중심 피벗 (0.5, 0.5), Bilinear·Clamp·sRGB, mipmap 끔. 원화에는 오른쪽 +X가 앞쪽이다. 실제 진행 방향을 화면 평면에 투영해 회전하고 다음 탄에 기존 회전을 물려주지 않는다. 본문 색을 그대로 표시하는 흰색 틴트를 사용한다.
- 비행은 1컷 고정이다. 제품의 실제 수명과 소멸 시점을 사용한다. 이 묶음에는 바닥 경고, 궤적, 발사·명중 효과, 번짐 레이어가 들어 있지 않다. 팁·꼬리 앵커와 보이는 몸체 너비·표시 스케일 제안은 [명세](../../AssetSources/Art/INT-096/projectiles/manifest.json)에 있다. 표시 크기는 공격 판정에 연결하지 않는다.

## 확인

- 각 시안은 제품의 발사기 프레임을 실제 이미지 참조로 전달해 별도로 생성했다. [참조 및 프롬프트](../../AssetSources/Art/INT-096/projectiles/source/generation-records.json)
- 5장 모두 alpha 0/255, 중심 alpha 224 이상, 중심을 포함하는 96px 안팎의 보이는 가로 폭, 서로 다른 SHA를 확인했다. 16·24·32px 캔버스에서 어두운 배경과 밝은 배경에 놓아 육안 확인했다. 16px에서는 밝은 봉인 재발송탄이 폭이 좁으므로 위치·속도와 함께 보는 실제 화면 검증이 필요하다.
- [ArtLibrary 병합 행](../../AssetSources/Art/INT-096/projectiles/art-library-rows.csv)을 준비했다. 제품 파일, 기존 시각효과와 공용 카탈로그는 아트 담당이 수정하지 않았다. 실제 Play·발사·충돌·회전·흡수 검증은 제품 담당과 통합에서 수행한다.
