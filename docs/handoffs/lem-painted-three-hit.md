# 손채색 렘 3단 콤보 개정

사용자는 초기 삼면도풍 대신 이전 손채색 전투 스프라이트 외형으로 복귀하고, 기존 1→2컷과 5→6컷 사이를 보강하며 3타에만 전진 한 걸음을 넣도록 요청했다. AI는 현재 전투 대기 원화를 참조해 ImageGen으로 전신 24컷을 새로 그렸다. 세부 모델명은 미확인이다.

- 새 2~4컷은 대기에서 봉을 낮추고 장전하는 사이, 9~11컷은 첫 타의 높은 끝 자세에서 반대쪽 낮은 장전으로 이어진다. 18~22컷은 앞발을 들어 앞으로 내디딘 뒤 체중을 싣고 찍는 구간이다. GIF의 발 기준점 이동은 18컷부터 적용했다.
- [24컷 자세 비교](../../ArtLibrary/Characters/Lem/PaintedThreeHit/poses.png)를 직접 열어 오른손 그립과 발 디딤 순서를 확인했다. PNG 24장의 알파 경계·공통 발 피벗·고유 SHA와 두 GIF의 프레임 수·시간을 검사했다. [개별 프레임](../../AssetSources/Art/lem-painted-three-hit/frames/) · [매니페스트](../../AssetSources/Art/lem-painted-three-hit/manifest.json) · [아트 목록 병합 행](../../AssetSources/Art/lem-painted-three-hit/artlibrary-rows.csv)
- 이동량은 미리보기 시안이다. Unity 적용, 실제 발 미끄러짐과 타격 타이밍은 미검증이다.
