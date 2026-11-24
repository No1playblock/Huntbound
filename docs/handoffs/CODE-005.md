# CODE-005 전투 HUD 구현 인계

## 결과

- 로컬 코딩 대화의 Codex가 2026-11-13 KST에 작성했다. 모델 세부명은 미확인이다. 작업 기준은 `develop`의 `587bd3e`와 CODE-004 수정이 포함된 작업 트리다.
- [CODE-005 작업 카드](../tasks/CODE-005.md)의 오른손 2×2 배치, 해금 슬롯, 상태 표시를 [UX-001 설계](UX-001.md)에 따라 구현했다.
- 요청 상태는 **통합 대기**다.

## 변경 파일

| 파일 | 변경 |
| --- | --- |
| `Huntbound/Assets/Scripts/HuntView.cs` | 윗줄 Break·Downward Slash와 아랫줄 Dodge·Attack을 구성했다. 해금 전 슬롯은 배치 공간을 유지하며 버튼을 숨기고 비활성화한다. `CanSlash`, `SlashPreparing`, `FirstClear`로 상태를 표시한다. 화면과 패널의 크기 변경 시 안전 영역을 패널 좌표로 환산한다. |
| `Huntbound/Assets/UI/Hunt.uss` | 104×104 패널 단위 버튼, 16 단위 간격, 오른쪽 28·아래 26 단위 여백을 적용했다. 내려베기 준비·사용 가능 및 첫 습득을 강조하고, 밤 타격 순번은 고정 높이 상태 행에 표시한다. |
| `Huntbound/Assets/Data/Hunt.json` | 내려베기 `Ready`와 `Preparing` 문구를 추가했다. 경직 문구를 `Guard broken · Move in and attack`으로 바꿨다. |

## 실제 검증

| 검증 | 결과 | 근거 |
| --- | --- | --- |
| Unity 6000.4.7f1 배치 컴파일, USS 임포트와 `HuntBuild.Verify` | 검증 전용 복사본에서 종료 코드 0, PASS 52행. CODE-004 타격 경계 검사와 기존 낮·밤 완주, 경직, 연타 취소, 보상 검사를 포함한다. | [배치 로그](../../evidence/CODE-005/verify.log) |
| Play Mode의 16:9와 20:9 전투 HUD | 1280×720 및 1600×720에서 각각 잠금·해금 상태를 1회씩 확인했다. 버튼 104×104, 간격 16 패널 단위였고 네 슬롯의 좌표가 해금 전후에 일치했다. 잠긴 내려베기 버튼은 숨김·비활성이었으며 슬롯 중앙에서 패널이 버튼을 선택하지 않았다. 종료 코드 0. | [배치 Play Mode 로그](../../evidence/CODE-005/layout-fixed.log) |
| JSON 파싱 및 `git diff --check` | 추가 문구를 읽었고 담당 파일의 공백 검사를 통과했다. | PowerShell 및 Git에서 실행 |

Play Mode 검사는 검증 복사본의 임시 Editor 스크립트로 `Hunt.unity`에서 낮 토벌을 시작하고 해금 플래그를 전환했다. 두 해상도의 안전 영역은 모두 화면 전체였다. 초기 시도는 그래픽 장치 또는 해상도 설정 문제로 측정하지 못했다. 고정 해상도와 D3D11로 실행한 마지막 로그에는 Unity Search 인덱싱 예외와 별개로 HUD 검사 4건 통과가 기록됐다.

## 통합과 남은 검증

- 기존 `Hunt.unity`의 `HuntView`가 기존 USS와 JSON을 읽으므로 코드와 데이터 반영 후 추가 씬 연결은 필요 없다.
- 첫 승리부터 이어지는 수동 UI 흐름, Android 설치, 실제 컷아웃 안전 영역과 두 손가락 동시 입력은 미검증이다. [DES-007 검수 계획](DES-007.md)
