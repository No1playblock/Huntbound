# 렘 레퍼런스 기반 2단 휘두르기 시안

2026-11-23 KST. 사용자 제공 8컷의 장전, 휘두르기, 정지, 반대 방향 되치기 순서를 렘의 기존 외형과 갈고리 회수봉에 적용했다. 이 시안은 레퍼런스의 왼손 그립을 사용한다.

- [투명 프레임과 manifest](../../AssetSources/Art/lem-two-sweep-reference-eight/)
- [8자세 비교판](../../ArtLibrary/Characters/Lem/ReferenceTwoSweep/poses.png)
- [1배속](../../ArtLibrary/Characters/Lem/ReferenceTwoSweep/combo.gif) · [0.4배속](../../ArtLibrary/Characters/Lem/ReferenceTwoSweep/combo-04x.gif)
- [ArtLibrary 등록 행](../../AssetSources/Art/lem-two-sweep-reference-eight/artlibrary-rows.csv)

실제 생성에는 imagegen을 사용했다. 6번은 회수봉을 쥔 팔이 반대 손처럼 보인 초안을 제외하고 왼쪽 어깨부터 손목까지 이어지는 자세로 별도 제작했다. 3·4번과 7·8번은 각 공격의 끝 자세를 잡는 구간이다. 896×640 투명 PNG 8장, 프레임 해시, 공통 발 피벗 (427,566), 양쪽 속도 GIF의 8프레임 및 각 프레임 지연값을 검사했다. 모션과 그립 검토를 위한 시안으로, Unity 재생 및 실제 타격 판정은 이 묶음에서 검증하지 않았다.

## 8번 자세 수정

7번의 낮은 휘두르기 뒤에 8번에서 왼팔꿈치를 굽히고 회수봉을 들어 올리는 새 전신 컷을 imagegen으로 제작했다. 1~7번 PNG의 기존 해시와 GIF 두 종의 프레임별 지연값이 유지되는지 검사했다. 이전 8번은 sources/08-reverse-hold-before.png에 보관했다.

## 사용자 승인

2026-11-24 KST에 이 공격 버전을 확정했다. [렘 좌우 공격·걷기 확정안](lem-left-hand-walk-bidirectional.md#렘의-좌우-공격걷기-확정안)에 승인한 원본과 GIF를 기록했다.
