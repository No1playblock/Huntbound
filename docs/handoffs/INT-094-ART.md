# INT-094 지면 소품 파괴 아트 인계

2026-11-24 KST. 본편 1-1 제빵소 골목의 현재 제품 소품을 참조해 파괴 애니메이션 4종을 제작했다. 16개 RGBA 프레임과 비교판 및 GIF 4개를 저장했고 코딩 담당에게 Unity 임포트 계약을 전달했다.

| 종류 | 동작 | 적용 원화 ID |
| --- | --- | --- |
| 목재 우편 상자 | 뚜껑과 X 버팀대 균열 → 목편 비산 → 판자와 끈이 내려앉음 | `BakeryAlley073/mail-crate` |
| 우편 자루 | 옆 솔기 파열 → 봉투가 튐 → 천과 편지가 바닥에 내려앉음 | `BakeryAlley073/mail-sack` |
| 하역 수레 | 짐이 뜨고 판이 휨 → 적재판과 바퀴 분리 → 손잡이와 바퀴가 옆으로 쓰러짐 | `INT092/props/bakery-flatbed-cart` |
| 꾸러미 더미 | 윗상자 균열과 자루 기울어짐 → 상자 파손 → 낮은 더미로 주저앉음 | `INT092/props/bakery-parcel-stack` |

## 제품 연결

- [프레임·피벗·PPU·SHA 명세](../../AssetSources/Art/INT-094/manifest.json). 경로는 `Delivery/Environment/INT094/break/{crate,sack,cart,cargo}/01`부터 `04`까지다. RGBA Single·FullRect·PPU128, Bilinear·Clamp, sRGB, NPOT 축소 없음 기준이다. 명세의 종별 커스텀 피벗과 실제 소품의 배치 변환을 적용한다.
- 화면 표시는 즉시 01, +50ms에 02, +120ms에 03, +205ms에 04다. 04 잔해에서 끝낸다. 01 앞의 온전한 원본은 GIF의 비교용 첫 컷이며 기존 게임 스프라이트를 사용한다.
- 소품에는 기존 PPU와 실제 원화 기준의 접지를 유지하고, ImageGen이 만든 컷마다 별도 크기 보정을 하는 대신 소품별 한 가지 스케일로 등록했다.

## 확인

- 현재 제품 RGBA 4장을 실제 참조로 첨부해 OpenAI ImageGen으로 각각 2×2 파괴 시트 4장을 제작했다. 모델 버전은 도구에서 제공받지 않았다. [생성 입력과 원본 이름](../../AssetSources/Art/INT-094/source/generation-records.json)
- 시트 잉크 영역이 셀 밖으로 넘치지 않는지, 16장 알파와 등록 캔버스, 프레임 SHA 차이, 고정 접지, 잔해 최종 높이 감소를 점검했다. 5컷 GIF 4개를 재열어 재생 길이를 확인했다. GIF는 10ms 단위라 85ms 컷이 80ms로 표시된다. 실제 임포트용 85ms 명세를 유지한다. [파일 검수](../../AssetSources/Art/INT-094/qa.json)
- 개별 컷은 원본과 같은 기준 크기로 놓은 비교판을 직접 열어 확인했다. Unity 앵커·명중·복귀·단말은 아트 담당이 실행하지 않았으며 통합 검수에서 판정한다.

[프레임과 GIF 모아보기](../../AssetSources/Art/INT-094/index.html) · [ArtLibrary 병합 행 20개](../../AssetSources/Art/INT-094/art-library-rows.csv)
