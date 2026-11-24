# 미배달국 UI UX 조사와 콘텐츠 개편 적용 기준

2026-11-20 KST · 작성 Codex · 대상 가로 모바일 1920×1080, 20:9 확장, Unity UI Toolkit.

핵심 개선 방향은 **지금 할 행동이 먼저 보이고, 선택의 결과와 실제 저장 상태를 읽을 수 있는 화면**이다. 최신 메인·B·C 구조를 콘텐츠 선택과 획득처 안내에 반영한다. 장비의 등급·희귀도·정비를 세 축으로 구분하고, 정비 성공은 이번 변화와 현재 상태를 나눈다. 장식을 줄이는 것만으로 UX가 좋아졌다고 판단하지 않고, 실제 과제 수행으로 확인한다.

## 1 조사 범위와 근거의 강도

서로 다른 주소의 자료 100건을 조사 목록으로 정리했다. **SNS 게시글 29건, 작성자 블로그 1건, UX 연구·게임 지침·접근성 원문 70건**이다. 100개의 독립 실험이나 100명의 전문가 의견이라는 의미는 아니다. 여러 지침은 같은 발행처의 개별 문서이며, 같은 원리를 반복 설명한다.

| 분류 | 건수 | 확인 수준과 사용 방법 |
| --- | ---: | --- |
| Steve Schoger의 X 게시글 | 28 | 원문 주소는 403. Digital Synopsis에 실린 게시글 전재문·일자·원문 링크를 대조. 이미지 원본이나 댓글까지 확인했다고 보고하지 않는다. |
| Adham Dannaway LinkedIn 게시글 | 1 | 작성자 게시글 본문 확인. 컨테이너 외의 그룹화 방법을 참고. |
| Adham Dannaway 블로그 | 1 | 작성자 공개 아카이브의 본문 핵심 구간 확인. 같은 글의 반복 게재는 별도 자료로 세지 않았다. |
| Nielsen Norman Group | 18 | 개별 원문의 핵심 설명 구간 확인. UX 원칙과 검수 방법에 활용. |
| Game Accessibility Guidelines | 20 | 개별 게임 지침의 핵심 설명 구간 확인. 모바일 조작·가독성·튜토리얼에 활용. |
| W3C WAI Understanding 문서 | 20 | 개별 성공 기준의 목적·핵심 설명 확인. 웹 기준의 조건을 구분해 참고. |
| Microsoft Xbox Accessibility Guidelines | 12 | 개별 게임 지침의 목적·배경 구간 확인. 게임 UI 문맥에 활용. |
| 합계 | **100** | 직접 원문 확인 72건, SNS 전재 대조 28건. |

X·Threads·Instagram을 대상으로 검색했다. Threads/Instagram에서는 이번 도구로 본문을 확인할 수 있는 적합한 개별 게시글을 확보하지 못했다. 이를 조사 완료 목록에 넣지 않았다. X의 50개 팁 묶음 소개 페이지 하나를 50개의 읽은 게시글로 세지도 않았다. 차단·빈 검색·발견만 한 자료는 100건에서 제외했다. X 28건은 **전재 본문 대조 자료**로 포함하며 원문 확인 자료와 구별한다. 좋아요·조회수·SNS 작성자의 자신감은 효용의 검증 근거로 사용하지 않았다.

전재문 확인 경로: [Digital Synopsis의 Steve Schoger 게시글 모음](https://digitalsynopsis.com/design/useful-ui-ux-design-tips/). 아래 목록에서 R001~R028은 모두 이 경로를 통해 확인했다. 요약은 짧게 재서술했고 게시물 이미지·유료 책·강좌를 복제하지 않았다.

## 2 최신 프로젝트에 적용할 경계

[GAME](../GAME.md)과 [INT-053](INT-053.md)은 스토리 메인·로그라이크 B·별도 전투 도전 C의 세 축을 구분한다. 사용자 방향과 세부 설계 제안, 현재 구현을 아래처럼 구분한다.

| 항목 | 현재 근거 | UI 적용 |
| --- | --- | --- |
| 세 대분류 | 메인·로그라이크·전투 도전의 개편 방향 | 콘텐츠 목록을 장소 이름만으로 나열하지 않는다. 목적·핵심 플레이·주요 획득군을 함께 설명한다. |
| 이름과 지급군 | 배달 여정 / 반송품 회수 / 봉인 해제전, B 방어구·C 장신구는 개편 설계 | 시안에 반영하되 구현 완료나 최종 확률로 소개하지 않는다. |
| 해금·등급 | DES-063~065 예정. 정확한 완료ID·해금·지급 계약은 후속 | 잠김 이유를 데이터로 읽을 자리만 지정한다. 특정 메인 완료를 확정 조건으로 코드에 넣지 않는다. |
| 현재 격자 | 고정 경로·보급·배지 지급 | 새 B의 랜덤 경로·임시 강화·방어구 지급이 이미 있는 것처럼 이름만 바꾸지 않는다. |
| 장비 표시 | 등급 × 희귀도, 정비는 별도 축 | `2등급 · 레어 · 방수 재킷`과 `상의 정비 +1`을 별도 행으로 표시하는 설계. 구형 장비에 등급을 임의 부여하지 않는다. |
| 첫 성장 | 표준 소인봉1, 부품4, 비용3, 손+1, 다음 출정 기본 피해12→15 | 현재 계약에서 조회. 현재 구현의 손 정비와 향후 다부위 정비를 혼합하지 않는다. |
| 흡수·콤보 | 접촉 직전 흡수, 착지·해제·새 입력으로 재발송; 추가 입력으로 가로2타 | HUD는 실제 후보·보관·행동 상태·Queued를 읽는다. 새로운 입력창이나 내려찍기를 추가하지 않는다. |

기존 구현의 출처는 [CODE-073 성장 연결](CODE-073.md), [CODE-078 결합판](CODE-078.md)이다. 이 문서가 새 B/C 구현이나 데이터 이관을 승인하는 문서는 아니다. 구체적인 화면 구성·문구·간격은 이번 조사에 기반한 AI 설계 판단이며, 사용자의 미적 선택 이유를 대신 작성하지 않는다.

## 3 조사에서 채택한 제작 기준

### 3.1 행동의 우선순위를 먼저 정한다

메뉴·정산의 주 행동 하나를 가장 강하게 강조한다. 닫기·돌아가기는 같은 황동 채움 버튼으로 경쟁시키지 않는다. 전투의 공격·회피·흡수는 동시에 필요한 조작이므로 ‘모든 화면은 버튼 하나만’이라는 SNS 규칙을 그대로 적용하지 않는다. 전투는 위치 고정과 상태 구별이 우선이다. [R040 시각 위계](https://www.nngroup.com/articles/visual-hierarchy-ux-definition/) · [R030 제작자 사례](https://www.adhamdannaway.com/category/blog/ui-design)

**프로젝트 적용:** 콘텐츠 선택의 주 행동은 선택 임무 출정, 정비 확인의 주 행동은 부품 소비 확정이다. 성공 뒤에는 인벤토리/출정 상세로 이어지는 행동을 문맥에 맞게 정한다. 콘텐츠 카드 세 개 모두를 강한 금색 확정 버튼처럼 만들지 않는다.

### 3.2 상태는 버튼 장식보다 구체적인 말로 알린다

선택·장착·입력 포커스는 서로 다른 상태다. 선택은 행 배경과 ‘선택’, 장착은 체크와 ‘장착 중’, 포커스는 외곽선으로 표시한다. ‘저장 중’, ‘완료’, ‘결과 확인 필요’도 별개다. 사용자에게 실제로 필요한 상태를 설명하고 내부 원장/트랜잭션 ID는 개발 증거에 남긴다. [R032 상태 피드백](https://www.nngroup.com/articles/visibility-system-status/) · [R096 게임 포커스](https://learn.microsoft.com/en-us/xbox/accessibility/xbox-accessibility-guidelines/113)

### 3.3 비교 정보는 같은 기준으로 나란히 놓는다

후보 장비와 현재 장착품의 속성 순서·단위를 맞춘다. ‘장비 자체 효과’와 ‘장착 후 최종 결과’를 분리한다. 등급 상승이 모든 특화 효과의 무조건적 개선이라는 인상을 주지 않는다. 전투 계산이 없는 후보에 임의의 전투력이나 녹색 상승 수치를 만들지 않는다. [R036 재인과 회상](https://www.nngroup.com/articles/recognition-and-recall/) · [R097 문맥](https://learn.microsoft.com/en-us/xbox/accessibility/xbox-accessibility-guidelines/114)

### 3.4 중요한 변화는 완료 직후 확인할 수 있게 한다

현재 정비 성공 화면은 최신 상태를 다시 비교해 ‘15→15’, ‘+3→+3’을 보여준다. 계산 버그라고 확인된 것은 아니지만 성공의 의미가 약하다. 성공 화면의 첫 정보는 **이번 거래의 손+0→+1, 기본 피해12→15, 부품4→1**로 바꾼다. 그 아래 ‘현재 손+1 / 보유1’을 둔다. 거래 영수증으로 전후를 확인할 수 없으면 과거 값을 역산하지 않고 ‘정비 완료 · 현재 손+1’처럼 표시한다. [R032](https://www.nngroup.com/articles/visibility-system-status/) · [R036](https://www.nngroup.com/articles/recognition-and-recall/)

### 3.5 세부 설명을 숨기되 결정에 필요한 조건은 숨기지 않는다

콘텐츠 목록에는 목적·주요 획득군·진행/잠김만 둔다. 선택 상세에서 실패 시 보상·적용 장비·한 판 임시 효과·완료 확정 조건을 설명한다. 비용·잠김 이유·잃는 효과를 ‘상세’ 뒤에 감추지 않는다. [R039 점진적 공개](https://www.nngroup.com/articles/progressive-disclosure/)

### 3.6 외형과 기능을 일치시킨다

클릭할 수 없는 금속 장식과 상태 배지를 버튼처럼 만들지 않는다. 배달판 목록과 획득처 링크는 실제 도착 화면을 예측할 수 있게 이름을 붙인다. ‘확인’ 대신 ‘손 +1 정비’, ‘장착’, ‘출정 상세’ 같은 결과 중심 문구를 쓴다. [R034 일관성](https://www.nngroup.com/articles/consistency-and-standards/) · [R044 정보 단서](https://www.nngroup.com/articles/information-scent/)

### 3.7 터치 영역은 물리 화면과 입력으로 확인한다

CSS px, Android dp, iOS pt, Unity 패널 좌표는 같은 단위가 아니다. 웹 WCAG의 24×24 최소AA와44×44 향상AAA를 ‘게임 버튼은24px면 충분’으로 옮기지 않는다. UI Toolkit PanelSettings 배율과 실제 Screen.safeArea를 확인하고 가장 작은 대상에서 읽힘·손가락 오입력을 검수한다. 이번 시안의 56~64 CSS px 버튼은 **브라우저 시안 규격**이며 Unity 실기기 통과값이 아니다. [R049 게임 터치](https://gameaccessibilityguidelines.com/ensure-interactive-elements-virtual-controls-are-large-and-well-spaced-particularly-on-small-or-touch-screens/) · [R083](https://www.w3.org/WAI/WCAG22/Understanding/target-size-enhanced) · [R084](https://www.w3.org/WAI/WCAG22/Understanding/target-size-minimum)

### 3.8 텍스트와 경고는 배경이 바뀌어도 읽혀야 한다

일반 핵심 글자4.5:1, 의미 있는 비문자 표식3:1을 제작 목표로 둔다. 색·모양·글자를 함께 쓴다. 흡수 가능 보라와 회피 필요 빨강은 색 외에도 열린 봉투/돌진 선과 위험 패턴으로 구분한다. 웹 기준의 비활성 예외를 ‘잠금 이유를 흐리게 해도 된다’로 쓰지 않는다. 희귀도는 색 띠와 ‘레어/에픽’ 글자를 같이 쓴다. [R060 게임 색](https://gameaccessibilityguidelines.com/ensure-no-essential-information-is-conveyed-by-a-fixed-colour-alone/) · [R070 대비](https://www.w3.org/WAI/WCAG22/Understanding/contrast-minimum) · [R090 게임 대비](https://learn.microsoft.com/en-us/xbox/accessibility/xbox-accessibility-guidelines/102)

### 3.9 확인 대화상자를 모든 탭에 붙이지 않는다

목록 선택·비교·닫기는 저장 거래를 만들지 않는다. 부품 소비처럼 명확한 결과가 있는 행동만 대상·전후·비용을 확인한다. 미확인 저장은 새 요청이나 새 출정으로 우회하지 않고 기존 계약의 조회/복구 행동을 유지한다. ‘항상 취소 가능’ 지침을 이유로 진행 중 거래를 중단·초기화하지 않는다. [R046 확인](https://www.nngroup.com/articles/confirmation-dialog/) · [R098 오류 방지](https://learn.microsoft.com/en-us/xbox/accessibility/xbox-accessibility-guidelines/115)

### 3.10 복귀할 때 사용자의 문맥을 돌려준다

획득처로 이동했다 돌아오면 재료 탭·선택 품목·스크롤·포커스를 복원한다. 정산 재열기는 같은 영수증을 읽고 재추첨/재지급하지 않는다. 일반 조회 모달의 닫기와 수락된 거래의 처리 중 제약을 구분한다. [R033 사용자 제어](https://www.nngroup.com/articles/user-control-and-freedom/) · [R095 탐색](https://learn.microsoft.com/en-us/xbox/accessibility/xbox-accessibility-guidelines/112)

### 3.11 가독성 검수와 사용자 검수를 나눈다

스크린샷 bounds·대비 통과는 이해도나 조작성 통과가 아니다. 실제 사용자에게 ‘방어구를 얻으려면 어디로 가나요’, ‘지금 고른 장비가 장착됐나요’, ‘이번 정비로 무엇이 바뀌었나요’를 설명 없이 수행하게 한다. 첫 선택·오입력·막힌 위치·완료 여부를 기록한다. 목표 시간·성공률을 이번에 측정한 것처럼 쓰지 않는다. [R047 사용성 검수](https://www.nngroup.com/articles/usability-testing-101/)

### 3.12 일관된 간격과 얇은 테두리로 기능을 돕는다

4/8 간격 계열은 정리 도구이며 모든 수치를 무조건 배수로 만드는 법칙이 아니다. 제목·본문·라벨을 먼저 구분하고 관련 항목 사이 간격보다 그룹 간 간격을 넓힌다. 금속 테두리는 ART-059의 세계관을 유지하되 모든 하위 행을 큰 장식 패널로 감싸지 않는다. [R029 그룹화](https://www.linkedin.com/posts/adhamdannaway_uidesign-uxdesign-uidesigner-activity-6983210140497838080-Ksw7) · [R041 시각 원칙](https://www.nngroup.com/articles/principles-visual-design/)

## 4 현재 화면에서 확인된 점과 이번 설계 적용

아래 ‘확인’은 기존 실제 Unity 캡처를 읽은 결과다. 원인 추정은 구분했다. 새 사용자 사용성 검수는 수행하지 않았다.

| 화면 | 확인한 점 | 적용안과 근거 | 완료 조건 |
| --- | --- | --- | --- |
| 콘텐츠 진입 | 최신 문서는 메인/B/C인데 기존 구현은 장소별 출정 | 세 활동을 목적·획득군으로 묶고 임무/장소는 상세로 내림. R039/044 | 방어구·장신구 획득처를 제목과 설명만으로 찾을 수 있음 |
| 정비 성공 | CODE-073의 성공 화면에 현재값15→15, +3→+3; 실제 전후는 하단 영수증 | 이번 변화와 현재 상태를 분리한 성공 레이아웃 적용. R032/036 | ‘이번 변화’가 첫 화면에 보이고 과거/현재 혼동 없음 |
| 결과 행동 | 최초 정산은 인벤토리와 닫기가 유사한 금색 채움 | 문맥의 주 행동을 채움, 닫기는 보조로 분리. R030/040 | 첫 행동을 찾을 수 있고 닫기 접근성 유지 |
| 전투 HUD | CODE-078 캡처에서 HP·적 상태가 한 문장, 목표·일시 메시지가 헤더 주변에 모임 | 플레이어HP/목표/적HP, 고정보관/일시알림을 별도 영역으로 분리하는 인계 | 같은 시점에서 체력·목표·특수상태를 각각 찾음 |
| 2타 연계 | 규칙의 Queued는 존재하지만 최신 전체 상태 캡처는 부족 | 공격 옆 작은 ‘연계 예약’ 표시. 거절/취소는 규칙 상태대로 해제 | 단탭/추가탭/회피취소/특수수락에서 표식 일치 |
| 등급/희귀도 | 새 모델은 설계 단계, 현재 장비에 등급 이관 없음 | 시안에서 등급·희귀도·부위정비 독립 행. 임의 저장 변환 없음 | 2등급·레어·+1을 서로 다른 의미로 설명 가능 |
| 금속 패널 | CODE-076이 원본256×96과 로드256×128 차이를 측정 | 기존 상하32 보정 근거 유지. 타이틀/미니맵은 기존 인계의 별도 확인 대상으로 유지 | 실제 Texture·slice와 같은 해상도 캡처 대조 |

시각 근거: [첫 정산](../../evidence/CODE-073/play-v1/first-settlement-16x9.png), [정비 성공](../../evidence/CODE-073/play-v1/maintenance-success-20x9.png), [최신 패널 수정](../../evidence/CODE-076/product-after/first-settlement-16x9.png), [착지 중 HUD](../../evidence/CODE-078/product/base-absorb-16x9.png), [재발송 HUD](../../evidence/CODE-078/product/base-resend24-20x9.png).

## 5 화면 구조와 데이터 연결

### 콘텐츠 선택

왼쪽은 대분류, 가운데는 선택한 활동의 임무, 오른쪽은 목적·보상군·완료/실패·해금 상세다. 장소와 콘텐츠 분류를 혼동하지 않게 제목과 보조 설명을 나눈다. 주 행동 ‘선택 임무 출정’은 하단 고정이다. 현재 구현 보기와 개편안 보기는 **시안 도구 바깥의 보기 선택**으로 나누며, 실제 게임 안에 개발 버전 선택 UI를 넣지 않는다.

개편 B/C는 정확한 해금 계약이 확정되기 전 실제 출정 버튼에 연결하지 않는다. 해금과 ‘선택한 등급’은 구별하고, 출정 시 고정된 등급을 결과에서 유지한다. 완료된 메인으로 새 자격이 열려도 이미 시작한 출정의 보상 등급을 바꾸지 않는다.

### 장비 비교

`현재 장착 | 보유 장비 | 선택 후 비교`를 기본으로 두되 작은 안전영역에서는 목록/상세의 두 단계로 줄이는 후보를 함께 검수한다. 장비 행의 정보 순서는 품목명 → 등급·희귀도 → 부위 → 장착/선택이다. 정비 단계는 부위 설명에 따로 표시한다. 실제 계산할 수 없는 총합 전투력은 만들지 않는다.

재료는 현재량·사용처·획득처를 연결하고 ‘2등급 방어구를 얻으려면 B의 해당 등급 도전’처럼 도착지를 설명한다. 잠긴 상세는 열어 이유를 읽을 수 있게 하되 출정은 실제 조건으로 차단한다.

### 정비 성공

상단 ‘손 +1 정비 완료’ 아래 영수증의 이번 변화 세 행을 고정한다. 화면 높이가 작아도 비용 결과·현재량·다음 행동이 스크롤 아래로 밀리지 않게 한다. 부가 가드/재발송 불변 설명은 접어 볼 수 있는 상세로 둔다. 영수증이 없는 재진입은 ‘현재 정비 상태’ 화면으로 열어 성공 연출을 재생하지 않는다.

### HUD

좌상 플레이어HP, 상단 목표, 적 위 HP/가드, 좌하 이동, 우하 고정 세 조작을 유지한다. 특수 버튼 근처 고정 상태는 `0/1 → 지금 흡수 → 착지 중1/1 → 버튼 놓기 → 재발송 가능`로 구분한다. 같은 적의 지정 예고와 실제 흡수 후보는 별도 신호다. 무표적·거리 밖·너무 이름 같은 실패 이유는 규칙 조회 없이 추정하지 않는다. 위험 경로와 캐릭터 발 주변을 UI로 덮지 않는다.

### UI Toolkit 인계 계약

| 표시 | 실제 데이터 출처 | 갱신 시점 |
| --- | --- | --- |
| 임무명·보상군·잠김 이유 | 확정 콘텐츠 카탈로그와 해금 조회 | 진입·진척 저장 확인 후 |
| 장착 체크 | 장착 Snapshot의 실제 인스턴스/슬롯 ID | 명시 장착 영수증 확인 후 |
| 이번 지급/정비 전후 | 완료·정비 영수증 | 해당 영수증 확인 후 고정 |
| 현재 재료·손 단계 | 최신 성장 Snapshot | 진입·거래 완료·재조회 후 |
| 후보·보관·착지·연계 | AbsorbCandidate, StoredAttack, Absorbing, CanSpecial, Queued 및 입력 해제 상태 | 현재 규칙 Render 시점 |
| 등급·희귀도 | 후속 확정 모델 | 계약 연결 전 예시만 사용 |

UI가 확률·판정·등급 해금을 재계산하지 않는다. UXML은 영역과 순서, USS는 배치/색/상태, C# 조정기는 실제 조회와 거래를 담당한다. 새 원장·승인 API를 시안에서 발명하지 않는다. 특수 포인터가 캡처된 동안 단순 비활성 처리로 해제 이벤트를 잃지 않는 기존 계약을 유지한다. SafeArea와 패널 좌표는 실제 변환을 사용한다.

## 6 이번 산출물과 검증 범위

동반 [조작 가능한 화면 시안](../../evidence/UX-022/research-100/ui-study-prototype.html)은 콘텐츠 개편·정비 성공·HUD 정보 위계를 적용한 **HTML 설계 프로토타입**이다. 현행 모드와 개편안 보기, 선택 상세, 정비 성공의 이번 변화, 비교 표식, 특수 상태를 탐색할 수 있다. 데이터는 별도 fixture이며 실제 저장·지급·장착·출정을 실행하지 않는다. 글자와 수치는 이미지에 굽지 않았다.

이번 작업에서 제품 C#/USS·씬·GAME/TASKS·다른 작업 카드는 수정하지 않았다. 기존 ‘담당 파일만 수정’ 경계를 유지하고, 사용자 요청의 새 조사 문서와 담당 evidence 안의 시안에 적용했다. 실제 Unity 런타임 적용은 위 데이터/레이아웃 계약에 따른 통합 변경으로 남는다. 최신 개편의 미확정 해금·보상을 기존 게임에 임의 연결하지 않았다.

검증 결과와 화면 캡처는 같은 폴더의 `validation.json` 및 `preview-16x9.png`, `preview-20x9.png` 등으로 기록한다. 이 파일들이 증명하는 범위는 프로토타입 렌더·배치·상태 연결이며, Unity Play·Android·사용자 이해도 결과가 아니다. 실행하지 않은 검수는 통과로 기재하지 않는다.

## 7 적용 순서와 수락 과제

1. **정비 성공 표현 개선:** 기존 영수증만 사용해 이번 변화/현재 상태를 분리. 최초0→1/4→1, 재진입, 거래 미확인, 반복 정산0을 같은 저장으로 확인.
2. **콘텐츠 선택 개편:** DES-063~065 확정 계약 수신 후 메인/B/C에 실제 임무 매핑. 기존 격자 배지 저장을 보존하고 신규 B/C 보상으로 소급 표시하지 않음.
3. **장비 세 축:** 이관 계약 후 등급·희귀도·부위 정비를 독립 표시. 선택/장착/포커스와 손익 비교 확인.
4. **HUD 상태와 실제 손 조작:** 이동 유지+세 버튼, 한 통 보관·회피·새 예고 동시 상태, 착지 후 해제/새 입력, 2타 예약/취소를 양 화면비에서 확인.
5. **실제 사용자 과제:** 방어구 획득처 찾기, 잠김 이유와 해제 행동 설명, 장비 선택 후 장착 여부 설명, 정비 변화 설명, 재료에서 획득처 왕복. 관찰값을 기록하고 수정 전후 같은 과제로 비교.

이 순서는 AI의 우선순위 제안이다. 외부 자료의 권고가 기존 확정 게임 규칙을 자동으로 바꾸지 않는다. 자동화는 사용자 중지 요청을 유지하며 재개하지 않았다. APK 추출·배포는 수행하지 않았다.

## 8 자료 100건 목록

확인일은 모두 **2026-11-20 KST**다. ‘원문 핵심 구간 확인’은 해당 글 전체·영상·첨부 이미지·댓글을 정독했다는 의미가 아니다. 표의 짧은 요약은 이 게임에 참고할 내용이며, 채택 여부와 적용의 세부 한계는 위 본문을 따른다. R001~R028은 공통 전재 경로와 원문 주소를 함께 보관했고, 나머지는 아래 링크의 원문을 확인했다.


### SNS 전재

| 자료 | 작성/발행 | 요약과 적용 판단 | 확인 |
| --- | --- | --- | --- |
| [R001 · 보조행동](https://twitter.com/steveschoger/status/892808889535737868) | Steve Schoger | 보조를 낮춘다 | 원문403·전재본문 확인 |
| [R002 · 테두리](https://twitter.com/steveschoger/status/897849211110273024) | Steve Schoger | 경계를 줄인다 | 원문403·전재본문 확인 |
| [R003 · 문자정렬](https://twitter.com/steveschoger/status/875427320147972098) | Steve Schoger | 읽기축 정렬 | 원문403·전재본문 확인 |
| [R004 · 배경색조](https://twitter.com/steveschoger/status/874333097168314370) | Steve Schoger | 문맥색 조정 | 원문403·전재본문 확인 |
| [R005 · 글자그림자](https://twitter.com/steveschoger/status/880449411150753792) | Steve Schoger | 밝은배경 보완 | 원문403·전재본문 확인 |
| [R006 · 아이콘크기](https://twitter.com/steveschoger/status/931198630333165568) | Steve Schoger | 무리한 확대주의 | 원문403·전재본문 확인 |
| [R007 · 회색팔레트](https://twitter.com/steveschoger/status/975796307196604417) | Steve Schoger | 중립색 통일 | 원문403·전재본문 확인 |
| [R008 · 글자굵기](https://twitter.com/steveschoger/status/979055525060055040) | Steve Schoger | 크기별 굵기 | 원문403·전재본문 확인 |
| [R009 · 배너대비](https://twitter.com/steveschoger/status/888021897782362114) | Steve Schoger | 배경 대비확보 | 원문403·전재본문 확인 |
| [R010 · 겹침](https://twitter.com/steveschoger/status/892077100705996801) | Steve Schoger | 전투에는 보류 | 원문403·전재본문 확인 |
| [R011 · 그림자방향](https://twitter.com/steveschoger/status/877209916179709955) | Steve Schoger | 자연스러운 깊이 | 원문403·전재본문 확인 |
| [R012 · 아이콘명도](https://twitter.com/steveschoger/status/872865304719892480) | Steve Schoger | 의미 유지 | 원문403·전재본문 확인 |
| [R013 · 목록기호](https://twitter.com/steveschoger/status/872478203016826880) | Steve Schoger | 체크 남용주의 | 원문403·전재본문 확인 |
| [R014 · 상단강조](https://twitter.com/steveschoger/status/872114194816126977) | Steve Schoger | 장식은 절제 | 원문403·전재본문 확인 |
| [R015 · 영역대비](https://twitter.com/steveschoger/status/871757453033132034) | Steve Schoger | 불필요한 선축소 | 원문403·전재본문 확인 |
| [R016 · 그라디언트](https://twitter.com/steveschoger/status/879365654238941184) | Steve Schoger | 현 게임 보류 | 원문403·전재본문 확인 |
| [R017 · 본문크기](https://twitter.com/steveschoger/status/870328030270500864) | Steve Schoger | 16px 직복사금지 | 원문403·전재본문 확인 |
| [R018 · 대문자간격](https://twitter.com/steveschoger/status/869932734466195456) | Steve Schoger | 한글엔 직복사금지 | 원문403·전재본문 확인 |
| [R019 · 입력외형](https://twitter.com/steveschoger/status/920706913624625152) | Steve Schoger | 기능과 외형일치 | 원문403·전재본문 확인 |
| [R020 · 지도표현](https://twitter.com/steveschoger/status/882949496388321284) | Steve Schoger | 실제 상태우선 | 원문403·전재본문 확인 |
| [R021 · 연결선](https://twitter.com/steveschoger/status/882621941684850688) | Steve Schoger | 관계 표현 | 원문403·전재본문 확인 |
| [R022 · 간격체계](https://twitter.com/steveschoger/status/885514519182802944) | Steve Schoger | 간격 토큰화 | 원문403·전재본문 확인 |
| [R023 · 두열폼](https://twitter.com/steveschoger/status/905830324139155458) | Steve Schoger | 비교순서 주의 | 원문403·전재본문 확인 |
| [R024 · 강조수단](https://twitter.com/steveschoger/status/910162010754748416) | Steve Schoger | 굵기로 위계 | 원문403·전재본문 확인 |
| [R025 · 행간](https://twitter.com/steveschoger/status/968519052800024577) | Steve Schoger | 제목·본문 분리 | 원문403·전재본문 확인 |
| [R026 · 표](https://twitter.com/steveschoger/status/913062604540653568) | Steve Schoger | 수치축 정렬 | 원문403·전재본문 확인 |
| [R027 · 콘텐츠서식](https://twitter.com/steveschoger/status/941378205549809669) | Steve Schoger | 정보 우선순위 | 원문403·전재본문 확인 |
| [R028 · 메뉴설명](https://twitter.com/steveschoger/status/953297226985549825) | Steve Schoger | 터치에서도 설명 | 원문403·전재본문 확인 |

### SNS 원문

| 자료 | 작성/발행 | 요약과 적용 판단 | 확인 |
| --- | --- | --- | --- |
| [R029 · 컨테이너를 줄이는 그룹화](https://www.linkedin.com/posts/adhamdannaway_uidesign-uxdesign-uidesigner-activity-6983210140497838080-Ksw7) | Adham Dannaway | 근접·유사성·정렬로도 관계를 드러낼 수 있다. 패널을 모두 삭제하라는 뜻은 아니다. | 작성자 게시글 본문 확인 |

### 작성자 원문

| 자료 | 작성/발행 | 요약과 적용 판단 | 확인 |
| --- | --- | --- | --- |
| [R030 · 14 logic-driven UI design tips](https://www.adhamdannaway.com/category/blog/ui-design) | Adham Dannaway | 간격·대비·행동 위계·아이콘과 글자를 논리적인 기준으로 정리한다. 숫자 규칙은 플랫폼에 맞춰 재검증한다. | 작성자 본문 핵심 구간 확인 |

### UX 연구

| 자료 | 작성/발행 | 요약과 적용 판단 | 확인 |
| --- | --- | --- | --- |
| [R031 · 10 Usability Heuristics for User Interface Design](https://www.nngroup.com/articles/ten-usability-heuristics/) | Nielsen Norman Group | 행동 결과와 현재 상태를 적시에 알린다. | 원문 핵심 구간 확인 |
| [R032 · Visibility of System Status](https://www.nngroup.com/articles/visibility-system-status/) | Nielsen Norman Group | 확정 처리 중과 완료를 구분해 중복 입력의 불확실성을 줄인다. | 원문 핵심 구간 확인 |
| [R033 · User Control and Freedom (Usability Heuristic #3)](https://www.nngroup.com/articles/user-control-and-freedom/) | Nielsen Norman Group | 이전 화면·선택으로 돌아가는 경로를 제공한다. | 원문 핵심 구간 확인 |
| [R034 · Maintain Consistency and Adhere to Standards (Usability Heuristic #4)](https://www.nngroup.com/articles/consistency-and-standards/) | Nielsen Norman Group | 같은 동작의 이름·위치·표현을 화면 사이에서 일치시킨다. | 원문 핵심 구간 확인 |
| [R035 · What the Erroneous Hawaiian Missile Alert Can Teach Us About Error Prevention](https://www.nngroup.com/articles/error-prevention/) | Nielsen Norman Group | 실수하기 쉬운 선택과 실행 동작을 구별한다. | 원문 핵심 구간 확인 |
| [R036 · Memory Recognition and Recall in User Interfaces](https://www.nngroup.com/articles/recognition-and-recall/) | Nielsen Norman Group | 이전 수치를 기억하게 하지 말고 비교 대상을 함께 보여준다. | 원문 핵심 구간 확인 |
| [R037 · Aesthetic and Minimalist Design (Usability Heuristic #8)](https://www.nngroup.com/articles/aesthetic-minimalist-design/) | Nielsen Norman Group | 현재 과제에 무관한 정보가 중요한 정보를 밀어내지 않게 한다. | 원문 핵심 구간 확인 |
| [R038 · Error-Message Guidelines](https://www.nngroup.com/articles/error-message-guidelines/) | Nielsen Norman Group | 문제와 가능한 복구 행동을 구체적인 말로 알린다. | 원문 핵심 구간 확인 |
| [R039 · Progressive Disclosure](https://www.nngroup.com/articles/progressive-disclosure/) | Nielsen Norman Group | 주요 행동을 먼저 제시하고 드문 상세는 요청 시 연다. | 원문 핵심 구간 확인 |
| [R040 · Visual Hierarchy in UX: Definition](https://www.nngroup.com/articles/visual-hierarchy-ux-definition/) | Nielsen Norman Group | 크기·대비·그룹화로 읽는 순서를 만든다. | 원문 핵심 구간 확인 |
| [R041 · 5 Principles of Visual Design in UX](https://www.nngroup.com/articles/principles-visual-design/) | Nielsen Norman Group | 크기·균형·대비·근접성을 함께 설계한다. | 원문 핵심 구간 확인 |
| [R042 · Icon Usability](https://www.nngroup.com/articles/icon-usability/) | Nielsen Norman Group | 익숙하지 않은 아이콘에는 뜻을 설명하는 글자를 붙인다. | 원문 핵심 구간 확인 |
| [R043 · Fitts's Law and Its Applications in UX](https://www.nngroup.com/articles/fitts-law/) | Nielsen Norman Group | 목표 크기와 도달 거리가 선택 난도에 영향을 준다. | 원문 핵심 구간 확인 |
| [R044 · Information Scent: How Users Decide Where to Go Next](https://www.nngroup.com/articles/information-scent/) | Nielsen Norman Group | 버튼 이름과 설명으로 도착 화면의 내용을 예측하게 한다. | 원문 핵심 구간 확인 |
| [R045 · Designing Empty States in Complex Applications: 3 Guidelines](https://www.nngroup.com/articles/empty-state-interface-design/) | Nielsen Norman Group | 빈 목록을 오류·로딩과 구별하고 다음 행동을 제공한다. | 원문 핵심 구간 확인 |
| [R046 · Confirmation Dialogs Can Prevent User Errors](https://www.nngroup.com/articles/confirmation-dialog/) | Nielsen Norman Group | 중요한 결과가 있는 실행만 구체적인 내용으로 확인한다. | 원문 핵심 구간 확인 |
| [R047 · Usability (User) Testing 101](https://www.nngroup.com/articles/usability-testing-101/) | Nielsen Norman Group | 사용자에게 실제 과제를 주고 관찰하며 개선한다. | 원문 핵심 구간 확인 |
| [R048 · UX Prototypes: Low Fidelity vs. High Fidelity](https://www.nngroup.com/articles/ux-prototype-hi-lo-fidelity/) | Nielsen Norman Group | 프로토타입은 설계 가설이며 실제 사용으로 확인해야 한다. | 원문 핵심 구간 확인 |

### 게임 지침

| 자료 | 작성/발행 | 요약과 적용 판단 | 확인 |
| --- | --- | --- | --- |
| [R049 · Ensure interactive elements / virtual controls are large and well spaced, particularly on small or touch screens](https://gameaccessibilityguidelines.com/ensure-interactive-elements-virtual-controls-are-large-and-well-spaced-particularly-on-small-or-touch-screens/) | Game Accessibility Guidelines 공동 제작진 | 가상 조작은 충분히 크고 떨어뜨려 오입력을 줄인다. | 원문 핵심 구간 확인 |
| [R050 · Ensure that all areas of the user interface can be accessed using the same input method as the gameplay](https://gameaccessibilityguidelines.com/ensure-that-all-areas-of-the-user-interface-can-be-accessed-using-the-same-input-method-as-the-gameplay/) | Game Accessibility Guidelines 공동 제작진 | 게임 조작에 쓰는 입력으로 메뉴도 접근할 수 있게 한다. | 원문 핵심 구간 확인 |
| [R051 · Ensure controls are as simple as possible, or provide a simpler alternative](https://gameaccessibilityguidelines.com/ensure-controls-are-as-simple-as-possible-or-provide-a-simpler-alternative/) | Game Accessibility Guidelines 공동 제작진 | 불필요한 복합 입력을 줄이고 간단한 대안을 검토한다. | 원문 핵심 구간 확인 |
| [R052 · Allow controls to be remapped / reconfigured](https://gameaccessibilityguidelines.com/allow-controls-to-be-remapped-reconfigured/) | Game Accessibility Guidelines 공동 제작진 | 입력 재배치는 접근성 개선 후보이며 현재 지원 여부를 별도 확인한다. | 원문 핵심 구간 확인 |
| [R053 · Allow players to progress through text prompts at their own pace](https://gameaccessibilityguidelines.com/allow-players-to-progress-through-text-prompts-at-their-own-pace/) | Game Accessibility Guidelines 공동 제작진 | 중요한 안내는 읽는 속도를 강요하지 않는다. | 원문 핵심 구간 확인 |
| [R054 · Include interactive tutorials](https://gameaccessibilityguidelines.com/include-interactive-tutorials/) | Game Accessibility Guidelines 공동 제작진 | 조작을 실제 맥락에서 연습할 수 있게 설명한다. | 원문 핵심 구간 확인 |
| [R055 · Use simple clear language](https://gameaccessibilityguidelines.com/use-simple-clear-language/) | Game Accessibility Guidelines 공동 제작진 | 짧고 직접적인 말로 목표와 행동을 설명한다. | 원문 핵심 구간 확인 |
| [R056 · Allow the game to be started without the need to navigate through multiple levels of menus](https://gameaccessibilityguidelines.com/allow-the-game-to-be-started-without-the-need-to-navigate-through-multiple-levels-of-menus/) | Game Accessibility Guidelines 공동 제작진 | 시작 전 불필요한 메뉴 깊이를 줄인다. | 원문 핵심 구간 확인 |
| [R057 · Use simple clear text formatting](https://gameaccessibilityguidelines.com/use-simple-clear-text-formatting/) | Game Accessibility Guidelines 공동 제작진 | 읽기 쉬운 글꼴·정렬·행간과 단순한 배경을 사용한다. | 원문 핵심 구간 확인 |
| [R058 · Use an easily readable default font size](https://gameaccessibilityguidelines.com/use-an-easily-readable-default-font-size/) | Game Accessibility Guidelines 공동 제작진 | 작은 실제 화면에서도 기본 글자가 읽히는지 확인한다. | 원문 핵심 구간 확인 |
| [R059 · Provide high contrast between text/UI and background](https://gameaccessibilityguidelines.com/provide-high-contrast-between-text-ui-and-background/) | Game Accessibility Guidelines 공동 제작진 | 배경이 바뀌어도 글자와 UI의 대비를 보존한다. | 원문 핵심 구간 확인 |
| [R060 · Ensure no essential information is conveyed by a fixed colour alone](https://gameaccessibilityguidelines.com/ensure-no-essential-information-is-conveyed-by-a-fixed-colour-alone/) | Game Accessibility Guidelines 공동 제작진 | 색과 함께 글자·모양·패턴을 사용한다. | 원문 핵심 구간 확인 |
| [R061 · If any subtitles / captions are used, present them in a clear, easy to read way](https://gameaccessibilityguidelines.com/if-any-subtitles-captions-are-used-present-them-in-a-clear-easy-to-read-way/) | Game Accessibility Guidelines 공동 제작진 | 자막은 배경·크기·표시 문맥을 고려한다. | 원문 핵심 구간 확인 |
| [R062 · Ensure no essential information is conveyed by sounds alone](https://gameaccessibilityguidelines.com/ensure-no-essential-information-is-conveyed-by-sounds-alone/) | Game Accessibility Guidelines 공동 제작진 | 필수 정보는 소리 외의 통로로도 전달한다. | 원문 핵심 구간 확인 |
| [R063 · Provide separate volume controls or mutes for effects, speech and background / music](https://gameaccessibilityguidelines.com/provide-separate-volume-controls-or-mutes-for-effects-speech-and-background-music/) | Game Accessibility Guidelines 공동 제작진 | 효과음·음성·음악의 별도 조정은 후속 범위로 검토한다. | 원문 핵심 구간 확인 |
| [R064 · Provide subtitles for all important speech](https://gameaccessibilityguidelines.com/provide-subtitles-for-all-important-speech/) | Game Accessibility Guidelines 공동 제작진 | 중요한 말과 조작 지시는 자막으로도 전달한다. | 원문 핵심 구간 확인 |
| [R065 · Solicit accessibility feedback](https://gameaccessibilityguidelines.com/solicit-accessibility-feedback/) | Game Accessibility Guidelines 공동 제작진 | 접근성 문제는 실제 사용자 피드백으로 확인한다. | 원문 핵심 구간 확인 |
| [R066 · Ensure that all settings are saved/remembered](https://gameaccessibilityguidelines.com/ensure-that-all-settings-are-saved-remembered/) | Game Accessibility Guidelines 공동 제작진 | 설정을 세션 사이에 기억해 반복 설정 부담을 줄인다. | 원문 핵심 구간 확인 |
| [R067 · Provide details of accessibility features in-game](https://gameaccessibilityguidelines.com/provide-details-of-accessibility-features-in-game/) | Game Accessibility Guidelines 공동 제작진 | 접근성 기능이 존재함을 게임 안에서 찾을 수 있게 한다. | 원문 핵심 구간 확인 |
| [R068 · Offer a wide choice of difficulty levels](https://gameaccessibilityguidelines.com/offer-a-wide-choice-of-difficulty-levels/) | Game Accessibility Guidelines 공동 제작진 | 난도 선택은 검토 후보이며 이번 조사로 밸런스를 변경하지 않는다. | 원문 핵심 구간 확인 |

### 웹 접근성

| 자료 | 작성/발행 | 요약과 적용 판단 | 확인 |
| --- | --- | --- | --- |
| [R069 · Understanding Success Criterion 1.4.1: Use of Color](https://www.w3.org/WAI/WCAG22/Understanding/use-of-color) | W3C WAI | 색에만 의미를 맡기지 않는다. | 원문 핵심 구간 확인 |
| [R070 · Understanding Success Criterion 1.4.3: Contrast (Minimum)](https://www.w3.org/WAI/WCAG22/Understanding/contrast-minimum) | W3C WAI | 일반 글자의 대비4.5:1과 큰 글자3:1의 조건을 구분한다. | 원문 핵심 구간 확인 |
| [R071 · Understanding Success Criterion 1.4.4: Resize Text](https://www.w3.org/WAI/WCAG22/Understanding/resize-text) | W3C WAI | 글자를 키워도 내용·기능을 잃지 않게 한다. | 원문 핵심 구간 확인 |
| [R072 · Understanding Success Criterion 1.4.5: Images of Text](https://www.w3.org/WAI/WCAG22/Understanding/images-of-text) | W3C WAI | 조정 가능한 글자를 이미지에 굽지 않는다. | 원문 핵심 구간 확인 |
| [R073 · Understanding Success Criterion 1.4.11: Non-text Contrast](https://www.w3.org/WAI/WCAG22/Understanding/non-text-contrast) | W3C WAI | 의미 있는 비문자 표식은 인접 배경과3:1을 검토한다. | 원문 핵심 구간 확인 |
| [R074 · Understanding Success Criterion 1.4.12: Text Spacing](https://www.w3.org/WAI/WCAG22/Understanding/text-spacing) | W3C WAI | 사용자 글자 간격 조정에 내용이 잘리지 않게 한다. | 원문 핵심 구간 확인 |
| [R075 · Understanding Success Criterion 1.4.13: Content on Hover or Focus](https://www.w3.org/WAI/WCAG22/Understanding/content-on-hover-or-focus) | W3C WAI | 호버·포커스 설명은 예측 가능하게 닫고 읽을 수 있어야 한다. | 원문 핵심 구간 확인 |
| [R076 · Understanding Success Criterion 2.1.1: Keyboard](https://www.w3.org/WAI/WCAG22/Understanding/keyboard) | W3C WAI | 키보드로 접근 가능한 동작을 제공한다. 게임 고유 입력 예외는 따로 본다. | 원문 핵심 구간 확인 |
| [R077 · Understanding Success Criterion 2.1.2: No Keyboard Trap](https://www.w3.org/WAI/WCAG22/Understanding/no-keyboard-trap) | W3C WAI | 키보드가 특정 요소에 갇히지 않게 한다. | 원문 핵심 구간 확인 |
| [R078 · Understanding Success Criterion 2.4.3: Focus Order](https://www.w3.org/WAI/WCAG22/Understanding/focus-order) | W3C WAI | 의미 있는 순서로 포커스를 이동한다. | 원문 핵심 구간 확인 |
| [R079 · Understanding Success Criterion 2.4.6: Headings and Labels](https://www.w3.org/WAI/WCAG22/Understanding/headings-and-labels) | W3C WAI | 제목·라벨이 목적을 설명해야 한다. | 원문 핵심 구간 확인 |
| [R080 · Understanding Success Criterion 2.4.7: Focus Visible](https://www.w3.org/WAI/WCAG22/Understanding/focus-visible) | W3C WAI | 입력 포커스를 눈으로 식별할 수 있게 한다. | 원문 핵심 구간 확인 |
| [R081 · Understanding Success Criterion 2.4.11: Focus Not Obscured (Minimum)](https://www.w3.org/WAI/WCAG22/Understanding/focus-not-obscured-minimum) | W3C WAI | 포커스 요소가 고정 패널에 완전히 가려지지 않게 한다. | 원문 핵심 구간 확인 |
| [R082 · Understanding Success Criterion 2.5.2: Pointer Cancellation](https://www.w3.org/WAI/WCAG22/Understanding/pointer-cancellation) | W3C WAI | 실수로 누른 포인터 동작을 취소할 경로를 둔다. 전투 입력의 필수 예외는 구분한다. | 원문 핵심 구간 확인 |
| [R083 · Understanding Success Criterion 2.5.5: Target Size (Enhanced)](https://www.w3.org/WAI/WCAG22/Understanding/target-size-enhanced) | W3C WAI | 44×44 CSS px는 향상 기준AAA이며 Unity 물리 픽셀과 같지 않다. | 원문 핵심 구간 확인 |
| [R084 · Understanding Success Criterion 2.5.8: Target Size (Minimum)](https://www.w3.org/WAI/WCAG22/Understanding/target-size-minimum) | W3C WAI | 24×24 CSS px는 최소AA이며 간격·예외 조건이 있다. 모바일 게임 권장 크기로 직복사하지 않는다. | 원문 핵심 구간 확인 |
| [R085 · Understanding Success Criterion 3.3.1: Error Identification](https://www.w3.org/WAI/WCAG22/Understanding/error-identification) | W3C WAI | 오류 항목과 문제를 글자로 설명한다. | 원문 핵심 구간 확인 |
| [R086 · Understanding Success Criterion 3.3.3: Error Suggestion](https://www.w3.org/WAI/WCAG22/Understanding/error-suggestion) | W3C WAI | 알려진 해결 방법을 제안한다. | 원문 핵심 구간 확인 |
| [R087 · Understanding Success Criterion 3.3.7: Redundant Entry](https://www.w3.org/WAI/WCAG22/Understanding/redundant-entry) | W3C WAI | 같은 활동에서 이미 입력한 정보를 불필요하게 재입력시키지 않는다. | 원문 핵심 구간 확인 |
| [R088 · Understanding Success Criterion 4.1.3: Status Messages](https://www.w3.org/WAI/WCAG22/Understanding/status-messages) | W3C WAI | 포커스를 강제로 빼앗지 않는 상태 알림도 보조기술로 전달한다. | 원문 핵심 구간 확인 |

### 게임 플랫폼 지침

| 자료 | 작성/발행 | 요약과 적용 판단 | 확인 |
| --- | --- | --- | --- |
| [R089 · XBOX Accessibility Guideline 101 - Microsoft Game Dev · Microsoft Learn](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/101) | Microsoft | 플레이 환경·화면 크기에 맞춘 글자 크기와 간격을 검토한다. | 원문 핵심 구간 확인 |
| [R090 · XBOX Accessibility Guideline 102 - Microsoft Game Dev · Microsoft Learn](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/102) | Microsoft | 게임 중요 정보와 배경의 대비를 확보한다. | 원문 핵심 구간 확인 |
| [R091 · XBOX Accessibility Guideline 103 - Microsoft Game Dev · Microsoft Learn](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/103) | Microsoft | 중요 신호는 시각·청각 등 여러 방식으로 표현한다. | 원문 핵심 구간 확인 |
| [R092 · XBOX Accessibility Guideline 104 - Microsoft Game Dev · Microsoft Learn](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/104) | Microsoft | 대사 자막과 비언어 소리 설명을 구분한다. | 원문 핵심 구간 확인 |
| [R093 · XBOX Accessibility Guideline 106 - Microsoft Game Dev · Microsoft Learn](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/106) | Microsoft | 화면 낭독은 별도 구현·플랫폼 검증이 필요한 후속 범위다. | 원문 핵심 구간 확인 |
| [R094 · XBOX Accessibility Guideline 107 - Microsoft Game Dev · Microsoft Learn](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/107) | Microsoft | 선택한 입력 수단으로 인터페이스를 조작하도록 설계한다. | 원문 핵심 구간 확인 |
| [R095 · XBOX Accessibility Guideline 112 - Microsoft Game Dev · Microsoft Learn](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/112) | Microsoft | 전체 게임에서 일관된 메뉴 탐색을 제공한다. | 원문 핵심 구간 확인 |
| [R096 · XBOX Accessibility Guideline 113 - Microsoft Game Dev · Microsoft Learn](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/113) | Microsoft | 선택·장착과 별개로 현재 입력 포커스를 표시한다. | 원문 핵심 구간 확인 |
| [R097 · XBOX Accessibility Guideline 114 - Microsoft Game Dev · Microsoft Learn](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/114) | Microsoft | 버튼을 누르기 전에 목적과 결과를 알 수 있게 한다. | 원문 핵심 구간 확인 |
| [R098 · XBOX Accessibility Guideline 115 - Microsoft Game Dev · Microsoft Learn](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/115) | Microsoft | 영구적 결과 전 입력을 검토·수정할 수 있게 한다. | 원문 핵심 구간 확인 |
| [R099 · XBOX Accessibility Guideline 116 - Microsoft Game Dev · Microsoft Learn](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/116) | Microsoft | 메뉴를 읽고 조작하는 데 불필요한 시간 제한을 두지 않는다. | 원문 핵심 구간 확인 |
| [R100 · XBOX Accessibility Guideline 117 - Microsoft Game Dev · Microsoft Learn](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/117) | Microsoft | 자동으로 움직이는 콘텐츠와 카메라 효과의 부담을 검토한다. | 원문 핵심 구간 확인 |

## 9 판단과 인계 기록

사용자가 요청한 일은 최신 정리 내용을 반영한 UI/UX 개선과 약100개 자료 조사·문서화다. AI가 웹 검색·원문 핵심 구간 및 전재문 대조, 출처 분류, 최신 프로젝트 대조, 프로토타입 제작과 정적/브라우저 검수를 수행했다. 사용자가 이 상세안을 채택했다거나 직접 사용성 검수를 했다는 사실은 기록하지 않는다.

기존 5분 예약은 중지 상태다. 이번 작업에서 재개하지 않았다. 소유 밖 제품 변경은 이 문서의 구현 인계로 남겼다. 새 B/C의 확정 데이터 연결과 실제 터치 검수는 통합 후속이며, 단순히 웹 자료를 읽었다는 이유로 UX 개선 효과가 실증됐다고 보지 않는다.


## 10 최종 확인 결과

- 출처 목록100행, 서로 다른 URL100개를 확인했다. 직접 원문72건·SNS 전재28건이며 같은 팁 묶음 안의 항목을 별도 원문으로 부풀리지 않았다.
- 독립 숨김 Chrome의 실제 viewport를1920×1080,2400×1080,1280×720,1600×720으로 고정했다. 6장 캡처에서 이미지 크기가 요청 크기와 같았다.
- 두 보기 모드의 콘텐츠 선택3종·장비·정비·특수 상태5종에 대해 네 viewport의 **중복 제거80개 배치 조건**에서 대상 요소의 화면 밖 이탈과 버튼 내용 넘침이 검출되지 않았다. 이는80판 플레이나 사용자 검수80회가 아니다. 상세 본문의 의도된 스크롤은 유지했다.
- 시안 내부의 흡수준비→공중→보관→해제준비→소비, 연계예약/회피취소 상태 연결을 확인했다. 버튼 클릭에 연결한 설계 상태 전환으로 실제 포인터 유지·해제 동작의 게임 검증을 대신하지 않는다.
- 지정한 글자·보조 글자·주 버튼·특수 버튼·행 경계의5개 단색 조합이 각각4.5:1 또는3:1 목표를 넘었다. 배경 이미지 위의 모든 실제 픽셀 대비·색각 시뮬레이션까지 검증한 것은 아니다.
- 초기 작은 화면에서 상세 행동과 HUD 조작이 아래로 밀렸다. 상세 본문 스크롤/행동 고정, 전투 중복 헤더·푸터 제거, 특수 상태 상자 고정 폭으로 수정했다. 초기 JSON과 PNG2장을 보존했고 최종 동일 조건에서 재검사했다. 직접 이미지 확인으로 발견한 2타 문구의 외톨이 줄도 짧게 수정했다.
- 기록 조립기의 정규식과 렌더 도구의 정상HTTP101 응답 처리 문제는 검수 도구에서 수정했다. 제품 결함으로 집계하지 않았다.
- 자동화 ui-5-2는 PAUSED 상태를 읽어 확인했다. Unity 제품 실행·Android·물리 터치·실제 사용자 과제는 미검증이며 제품 코드·거래·저장은 바꾸지 않았다.

최종 증거: [검증 JSON](../../evidence/UX-022/research-100/validation.json), [자료 목록 JSON](../../evidence/UX-022/research-100/sources.json), [브라우저 상태별 결과](../../evidence/UX-022/research-100/browser-results.json), [초기 실패 결과](../../evidence/UX-022/research-100/browser-results-initial.json), [개편안16:9](../../evidence/UX-022/research-100/preview-16x9.png), [개편안20:9](../../evidence/UX-022/research-100/preview-20x9.png), [정비 성공16:9](../../evidence/UX-022/research-100/preview-success-16x9.png).
