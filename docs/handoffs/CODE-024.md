# CODE-024 인벤토리 외형 토글 구현

- 2026-11-17 KST. 타격봉·조끼·점검기 슬롯 선택 시 전신 아래에 `외형 변경 켬` 또는 `외형 변경 끔`을 표시하는 UI Toolkit 토글을 추가했다. 시각 레이어가 있는 부위에 표시한다. `inventoryPortraitArt.vestSlot`은 조끼 규칙의 슬롯 ID를 사용한다. [작업 카드](../tasks/CODE-024.md)
- `HuntProgress.hiddenEquipmentAppearance`에 슬롯별 비트를 저장한다. 값이 없던 기존 저장은 모두 켬으로 읽는다. 누르면 전신 레이어만 다시 그려 현재 후보 선택, 스크롤, 포커스를 보존한다. 끈 부위는 표준 타격봉·기본 조끼·표준 점검기 외형을 표시하고 장비 효과는 기존 장착 상태를 사용한다.
- 변경 파일은 `HuntViewInventory.cs`, `HuntConfig.cs`, `HuntExpansion.cs`, `Hunt.json`, `Hunt.uss`다. 전투 외형과 애니메이션을 이번 변경에 연결하지 않았다.
- Unity 6000.4.7f1 번들 C# 컴파일러와 Bee 입력을 사용해 임시 출력에 컴파일했고 진단 없이 종료 코드 0을 확인했다. 설정의 조끼 슬롯 ID를 실제 장비 설정과 대조했다. [컴파일 로그](../../evidence/CODE-024/compile.log)
- `inventory-appearance-toggle`의 `Toggle.value`를 변경하면 실제 토글 콜백을 시험할 수 있다. Play Mode에서 세 부위의 독립 표시·저장과 장비 효과 유지 확인은 통합 담당에 인계한다.
