# 신규 RPG 작업표

통합 담당은 현재 기획 세션의 리드 AI다. 첫 Android APK를 빌드했고, Unity에서 토벌과 성장 규칙을 검증했다. Android 기기에서의 실행은 미검증이다.

| ID | 작업 | 담당 | 상태 | 결과 또는 다음 조건 |
| --- | --- | --- | --- | --- |
| DES-001 | 2D RPG 메인 콘텐츠와 반복 성장 루프 기획 | 사용자 + 리드 AI | 완료 | [확정 루프](GAME.md) 및 [기획 인계](handoffs/DES-001.md) |
| DES-002 | 첫 토벌과 첫 강화 선택 기획 | 현재 기획·통합 대화 | 작업 중 | 비교 연구를 반영한 정밀 회피·브레이크 연결 제안. [기획 초안](handoffs/DES-002.md), [작업 카드](tasks/DES-002.md) |
| DES-003 | 첫 토벌의 스토리·세계관 기획 | 별도 스토리·세계관 대화 | 작업 중 | [작업 카드](tasks/DES-003.md), 인계 경로 `docs/handoffs/DES-003.md` |
| DES-004 | 첫 빌드 강화 시스템 기획 | 별도 강화 대화 | 작업 중 | [작업 카드](tasks/DES-004.md), [인계](handoffs/DES-004.md) |
| DES-005 | 강화 재료 수급과 반복 토벌 기획 | 별도 재료 수급 대화 | 작업 중 | [작업 카드](tasks/DES-005.md), [인계](handoffs/DES-005.md) |
| DES-006 | 토벌 전투와 보스 대응 기획 | 별도 전투 대화 | 작업 중 | [작업 카드](tasks/DES-006.md), 인계 경로 `docs/handoffs/DES-006.md` |
| DES-007 | 모바일 첫 플레이와 핵심 루프 재미 검증 설계 | 별도 플레이 검증 대화 | 작업 중 | [작업 카드](tasks/DES-007.md), 인계 경로 `docs/handoffs/DES-007.md` |
| SETUP-001 | 새 RPG 프로젝트와 첫 플레이 작업 배정 | 리드 AI | 완료 | Android 우선으로 전투와 통합 작업 배정 |
| CODE-001 | 토벌 전투와 성장 규칙 | 리드 AI · 코딩 | 완료 | [규칙 구현 카드](tasks/CODE-001.md), [구현 인계](handoffs/CODE-001.md) |
| INT-001 | 모바일 화면, Android 빌드 및 검증 | 리드 AI · 통합 | 통합 대기 | ADB 기기 미연결로 v1.2 빌드 3 설치와 이동 중 Attack·Break·회피 터치 확인 대기. [통합 카드](tasks/INT-001.md), [검증 기록](handoffs/INT-001.md) |
| INT-002 | Huntbound 이름 적용 및 Unity 에디터 연결 | 리드 AI · 통합 | 완료 | [연결 카드](tasks/INT-002.md), [실제 연결 기록](handoffs/INT-002.md) |
| INT-003 | 캐릭터 앞면이 보이는 전투 시점과 Android 테스트 배포 | 리드 AI · 아트/코딩/통합 | 완료 | [작업 카드](tasks/INT-003.md), [Play Mode·빌드·배포 기록](handoffs/INT-003.md). 실기기 검증은 INT-001에서 계속 |
| CODE-002 | 공격·피격 피드백과 입력 결과 표시 | 코딩 세션 | 완료 | [인계](handoffs/CODE-002.md) 및 [Play Mode 검증](handoffs/INT-004.md) |
| ART-001 | 플레이어와 보스의 이동·공격 애니메이션 | 아트 세션 | 완료 | [인계](handoffs/ART-001.md) 및 [Play Mode 검증](handoffs/INT-004.md) |
| ART-002 | 플레이어·고갯길·전투 애니메이션·VFX 제작 | 별도 아트 제작 대화 | 작업 중 | 첫 검객 스프라이트 착수, 5분 간격 후속 작업 설정. [작업 카드](tasks/ART-002.md), 인계 경로 `docs/handoffs/ART-002.md` |
| VOICE-001 | 공격·회피·피격 효과음 | 음성 세션 | 완료 | [인계](handoffs/VOICE-001.md) 및 [이벤트 재생 검증](handoffs/INT-004.md) |
| INT-004 | 병렬 산출물 연결과 전투 검증 | 리드 AI · 통합 | 완료 | [에디터 검증 및 v1.2 배포](handoffs/INT-004.md). 실기기 입력 검증은 INT-001에서 대기 |
| INT-005 | 하위 에이전트 운영 지침과 Codex Cloud 연결 | 리드 AI · 통합 | 완료 | Huntbound 환경에서 `origin/develop`의 `5c852a8` 체크아웃 검증. [작업 카드](tasks/INT-005.md), [연결 인계](handoffs/INT-005.md) |
| INT-006 | `develop` 중심 Git 브랜치 운영 적용 | 리드 AI · 통합 | 완료 | [작업 카드](tasks/INT-006.md), [브랜치 설정 인계](handoffs/INT-006.md) |
| INT-007 | Android 실기기 검증 전 클라우드 소스 사전 점검 | Codex Cloud · 리드 AI 통합 | 완료 | PR #1을 `develop`에 병합하고 `ee754ef`에서 Unity 6000.4.7f1 C# 컴파일과 토벌 규칙 검사 13개 통과. [작업 카드](tasks/INT-007.md), [검증 기록](handoffs/INT-007.md) |
| INT-008 | 로컬 작업을 Codex Cloud에 인계 | 리드 AI · 통합 | 작업 중 | [작업 카드](tasks/INT-008.md), [인계 기록](handoffs/INT-008.md) |
| CODE-003 | 검격 가드 파괴·내려베기·성장 표시 | 클라우드 코딩 대화 | 완료 | [구현 인계](handoffs/CODE-003.md), Unity 검증은 INT-009 |
| INT-009 | v1.3 빌드 4 통합과 테스트 배포 | 기획·통합 대화 | 완료 | [빌드·배포 기록](handoffs/INT-009.md). Android 실기기 검증 대기 |
