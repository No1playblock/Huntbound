# INT-076-CODE-06 출정 상세 적용 인계

- 범위는 [INT-076 작업 카드](../tasks/INT-076.md)의 두 번째 화면군이다. 개발 기준은 develop 587bd3e 작업 디렉터리와 Unity 6000.4.7f1의 Hunt 씬이다.
- UX-029-06, 06b, 06c, 06d, 06e는 발주 원본과 ArtLibrary 모두 1920×1080이며 [발주 목록](../../evidence/INT-076/mockup-inputs.json)의 SHA-256과 일치한다.
- 06 납품의 69개 파일 SHA-256과 manifest의 47개 PNG 해시를 대조했다. UI 카탈로그에 필요한 플레이트·상태·삽화를 등록했다. 요청 상태는 통합 대기다. [아트 납품](INT-076-ART-06.md)

## 기존 연결 대조

| 요소 ID | 현재 동작과 적용 시 확인할 차이 |
| --- | --- |
| chapterMode-Main / Recovery / Challenge | 기존 활동 탭은 모드를 바꾼다. 거점의 B/C 직행은 OpenPlayerChapter에 B_T1 또는 C_T1 오퍼를 전달한다. |
| chapterOffer-bakery-first-delivery / chapterOffer-MAIN_1_2…MAIN_1_6 | 첫 배달은 제품 계약의 실제 활동 ID를 쓴다. 이후 카드의 선택과 출정은 해당 오퍼를 사용한다. 화면 진입 때 첫 오퍼나 다음 진행 오퍼를 자동 선택하는 코드가 있으므로 06d를 적용할 때 거점에서 본편만 연 경우를 미선택으로 둔다. 재료 획득처·잠금 선행 조건·복귀 등 특정 오퍼로 연결하는 진입에는 해당 선택을 유지한다. |
| chapterOffers / chapterBody / chapterActions | 카드 가로 스크롤과 의뢰서 세로 스크롤을 독립 유지한다. 같은 화면에서 카드 선택·해제가 바뀌어도 가로 위치를 보존하고, 새 선택 때 의뢰서만 위로 올린다. 미선택이면 우측 의뢰서와 출정 버튼을 숨긴다. 의뢰서 제목과 출정 버튼은 스크롤 바깥에 둔다. |
| chapterDispatch | 승인된 선택 ID로 기존 출정 핸들러를 호출한다. 안내 대상은 기존 BeginHunt → OpenBakeryTutorial로 이어지는 첫 배달 도입과 조작 안내다. |
| chapterPrerequisite | 실제 잠금 선행 임무를 열어 준다. B 오퍼를 재구성하는 DecorateRecoveryProductTitle에서 StoryLocked가 전달되지 않는 코드 경로가 있으므로 B 상세 연결 시 잠금 안내, 선행 이동, 출정 차단을 함께 재검증한다. |
| chapterWalletToggle / chapterReceipt / chapterReturn | 보유 재료·정산 확인 및 기존 호출자 복귀를 유지한다. 거점에서 정산 내역 버튼을 숨긴 뒤에도 정산 및 출정 상세의 기존 내역 경로를 유지한다. |

## 배치 및 데이터 준비

- Screen.uxml, ChapterDispatch.uss, MailJourney.uss 및 ChapterDispatchScreen의 partial 클래스가 런타임 계층을 구성한다. 1920×1080 본편 목업에서 가로 카드 영역과 우측 의뢰서를 형제로 두고, 우측 숨김 상태에서도 왼쪽 카드 영역 폭은 유지한다. 카드 사이 화살표는 진행 방향을 알리는 장식이다.
- 1-2의 최초 완료 기록과 재배달 보상 표시는 실제 계약에서 읽는다. 다른 카드 선택 시 해당 보상의 존재 여부를 다시 계산한다. 잠금·실행 가능·기록 확인 중은 각 상태의 출정 가능 여부와 실제 이유에 맞춘다.
- B와 C는 각자의 배경·보드·의뢰서 아트를 적용해도 같은 명령 검증 및 저장 경계를 사용한다. 1920×1080과 1280×720에서 처음 열기, 1-6 접근, 가로 드래그와 의뢰서 세로 이동, 버튼 고정, 잠금 상태, 거점 복귀를 확인한다.

## 변경과 검증

- ChapterDispatchPresentation06.cs, Dispatch06.uss 및 UiKitV3/UX029/Catalogs/Dispatch06.json으로 본편 카드·화살표, 의뢰서, B/C의 큰 삽화와 출정 상태 아트를 연결했다. ChapterDispatchScreen.cs, ChapterDispatchNavigation.cs, ChapterDispatchCards.cs, Skin.json 및 HuntViewPlayerTitle.cs에서 거점 본편 미선택, 독립 스크롤과 고정 출정, 전용 상세 직행을 연결했다.
- 기존 본편 첫 배달, 최초·반복 보상, 출정 승인, 지급, 정산 내역 동작을 재사용했다. HuntViewRecoveryProduct.cs에서 이미 계산한 B 선행 해금 정보가 오퍼의 StoryLocked 표시까지 전달되도록 수정했다. 잠긴 상세에서는 기존 선행 임무 버튼을 재사용한다.
- 첫 Unity 렌더에서 B/C 삽화의 부모가 의뢰서용 기본 행 높이로 계산되어 크게 그려지지 않았다. 전용 화면에서 보드 자체 높이를 준 뒤 다시 검증했다. 제목은 종이 장식과 겹치지 않게 아래로 옮겼으며, 잠금·출정 안내의 폭과 하단 버튼 여백을 확인했다.
- 격리된 Unity 6000.4.7f1의 실제 Hunt 씬에서 진행 저장 각각 66개와 새 저장 각각 47개, 합계 226개를 통과했다. 1-6 접근, 새 선택의 의뢰서 위치 초기화와 가로 위치 복원, 1-2 최초 기록과 재수행 보상 구분, 의뢰서 스크롤 중 출정 위치, B/C의 잠금·해금, 정산 내역 접근 및 첫 배달 도입 UIDocument의 건너뛰기 버튼 표시를 확인했다.
- [1280×720 적용 전](../../evidence/INT-076/06/before/1280/02-story-entry.png) · [1280×720 미선택](../../evidence/INT-076/06/after/1280/02-story-entry.png) · [1920×1080 보상 스크롤](../../evidence/INT-076/06/after/1920/03b-story-rewards-scroll.png) · [1280×720 B 잠금](../../evidence/INT-076/06/after-fresh/1280/05-recovery-direct.png) · [1920×1080 C 해금](../../evidence/INT-076/06/after/1920/06-seal-direct.png) · [새 저장 검사](../../evidence/INT-076/06/after-fresh/1280/audit.txt)
- 지정된 제품 Huntbound 에디터에서 스크립트·스타일·카드 아트 임포트와 로드를 확인했다. 에디터 콘솔의 오류는 0개였다. [제품 에디터 검사](../../evidence/INT-076/product-editor-verification.json)
- Play Mode에서 실제 B/C 출정을 완료해 정산을 다시 지급하는 절차와 Android 실기기 터치는 미실행이다.
