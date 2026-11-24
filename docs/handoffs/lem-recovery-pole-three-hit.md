# 렘 회수봉 3단 콤보 시안

사용자가 첨부한 게임 화면에서 설명한 방향과 박자를 참고해, 도트풍 렘과 회수봉에 맞는 전신이나 관절 자세를 imagegen으로 새로 그렸다. 세부 모델명은 미확인이다. 상대 캐릭터, 배경, 타격 효과는 그림에 사용하지 않았다.

- 1타는 화면 왼쪽에서 오른쪽으로, 2타는 오른쪽에서 왼쪽으로 쓸어 올린다. 오른손 그립으로 봉을 뒤로 장전한 뒤 머리 위를 지나 발 앞을 내려찍는다. 타격 검토 컷은 4·7·15번이다.
- [18컷 자세 비교](../../ArtLibrary/Characters/Lem/ThreeHitRecoveryPole/poses.png)를 열어 회수봉 궤적, 그립, 캔버스 잘림을 점검했다. [투명 PNG](../../AssetSources/Art/lem-recovery-pole-three-hit/frames/)는 896×640, 피벗은 좌상단 기준 (427,566)이다. 18컷의 고유 해시와 두 GIF의 프레임 수·지연값을 대조했다. [매니페스트](../../AssetSources/Art/lem-recovery-pole-three-hit/manifest.json) · [아트 목록 병합 행](../../AssetSources/Art/lem-recovery-pole-three-hit/artlibrary-rows.csv)
- [1배속](../../ArtLibrary/Characters/Lem/ThreeHitRecoveryPole/combo.gif)과 [0.4배속](../../ArtLibrary/Characters/Lem/ThreeHitRecoveryPole/combo-04x.gif)은 동작 검토용이다. Unity 연결과 실제 판정 타이밍은 미검증이다.
