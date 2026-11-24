# 렘 화면 왼쪽을 향한 2단 콤보 시안

2026-11-23 KST. 기존 8컷과 같은 박자로 화면 왼쪽을 향하는 자세를 imagegen으로 새로 그렸다. 왼팔이 가슴 앞을 통과하고 되치기에서 다시 닫히며, 8번에서 왼팔꿈치를 굽혀 회수봉을 들어 올린다. 가방은 기존과 같은 골반 쪽에 둔다.

- [개별 투명 PNG, 원본 및 manifest](../../AssetSources/Art/lem-two-sweep-opposite-facing/)
- [8컷 비교판](../../ArtLibrary/Characters/Lem/ReferenceTwoSweepOpposite/poses.png) · [1배속 GIF](../../ArtLibrary/Characters/Lem/ReferenceTwoSweepOpposite/combo.gif) · [0.4배속 GIF](../../ArtLibrary/Characters/Lem/ReferenceTwoSweepOpposite/combo-04x.gif)
- [ArtLibrary 등록 행](../../AssetSources/Art/lem-two-sweep-opposite-facing/artlibrary-rows.csv)

896×640 RGBA 8컷, 공통 피벗 (427,566), GIF 두 종의 8프레임과 지연값, 기존 방향 및 신규 방향 PNG 해시를 검사했다. 2번은 빈 오른주먹이 봉 뒤로 겹쳐 보일 수 있다. Unity 연결과 실전 타격 판정은 미검증이다.

## 하체 자세 수정

팔과 왼손 회수봉의 자세 순서를 참조해 새 전신 8컷을 제작했다. 발을 앞뒤로 엇갈려 딛고 뒤쪽 무릎을 굽힌 모습과, 체중이 뒤쪽에 남는 실루엣을 비교판에서 확인했다. 새 프레임, 원본 및 manifest는 [하체 수정 묶음](../../AssetSources/Art/lem-two-sweep-opposite-facing/lower-body-revision/)에 있다. 이전 8컷의 해시, 신규 8컷의 해시, 원안과 같은 타이밍과 GIF 디코딩을 확인했다. 실제 게임 접지 검증은 별도다.

## 좌우반전 기준으로 8컷 재작화

오른향의 반전 비교판을 8컷별 발 위치·무릎 굽힘·골반과 봉 끝 위치의 가이드로 삼아 왼향을 새로 그렸다. 왼손과 오른쪽 골반 가방을 유지하기 위해 보이는 어깨와 팔이 이어지는 방식은 달라진다. 3~6번을 추가로 그려 왼팔과 회수봉이 이어지는 모습을 확인했다. [원본·PNG·manifest](../../AssetSources/Art/lem-two-sweep-opposite-facing/mirror-matched-revision/) · [0.4배속 비교](../../ArtLibrary/Characters/Lem/ReferenceTwoSweepOpposite/mirror-comparison-04x.gif). 같은 프레임 순서와 타이밍, 8장의 투명 PNG, GIF 프레임별 시간, 열람용 복사본 해시를 검사했다. 발끝과 어깨 위치에 작화 차이가 남는다.

## 7~8번 빈 오른팔 수정

기존 7~8번에서 빈 오른팔이 무기를 쥔 왼쪽 어깨 뒤와 같은 화면 방향으로 튀어나오는 것을 6→7→8→1 순서로 확인했다. 7번은 먼 오른팔이 몸통 뒤에 가려지게, 8번은 원래 있던 쪽에서 가방 가까이 다시 보이도록 전신 두 컷을 새로 그렸다. [수정 전후](../../ArtLibrary/Characters/Lem/ReferenceTwoSweepOpposite/arm-correction-07-08.png). 1~6번 PNG 해시와 8프레임 타이밍 유지, GIF 디코딩, 열람용 파일의 복사 해시를 확인했다.

## 사용자 승인

2026-11-24 KST에 이 공격 버전을 확정했다. [렘 좌우 공격·걷기 확정안](lem-left-hand-walk-bidirectional.md#렘의-좌우-공격걷기-확정안)에 승인한 원본과 GIF를 기록했다.
