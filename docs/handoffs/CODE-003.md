# CODE-003 토벌 루프 구현 인계

## 결과

- 요청 상태: **통합 대기**. Codex가 2026-11-13 KST에 작성했다. 모델 세부명은 미확인이다.
- 작업 경로 `/workspace/Huntbound`, 기준 `origin/develop`에서 fetch한 `ef8d12b1ce8b0e8435dba99825c46b710fd088f5`, 작업 브랜치 `work/code-003-hunt-loop`.
- 원격의 제한된 fetch 설정 때문에 `origin/develop` 로컬 참조가 없어서 확인된 `FETCH_HEAD`에서 분기했다. 초기 로컬 `work` 브랜치는 `work/...` 이름과 충돌해 `checkout-initial`로 이름만 바꿨다.
- 배정 메시지를 제작 확정 카드로 사용했다. 별도 `docs/tasks/CODE-003.md`는 기준 커밋에 없다. DES-003~007, ART-002와 공통 지침을 읽었다.
- 검격 가드 피해 10/HP 피해 0, 공통 가드 붕괴·남은 연타 취소, 수동 내려베기, 낮/밤 순번, 보상 잔액·강화 전후 수치를 구현했다.

## 변경 파일

| 경로 | 변경 |
| --- | --- |
| `Huntbound/Assets/Scripts/Rules/HuntRun.cs` | 공통 가드/HP 피해와 승리 처리, 내려베기 준비·취소·경직별 사용권, 타격 순번 |
| `Huntbound/Assets/Scripts/Rules/HuntConfig.cs` | 신규 수치·문구 설정 및 누락 검증 |
| `Huntbound/Assets/Scripts/HuntView.cs` | 전용 버튼, 순번과 습득·정산·강화 미리보기, 아트용 읽기 속성 |
| `Huntbound/Assets/Scripts/Presentation/HuntCombatMedia.cs` | 선택적 내려베기·2타 시퀀스, 예고 전환 시 직전 타격 포즈 제거 |
| `Huntbound/Assets/Data/Hunt.json` | 피해 10/추가 8/준비 0.4초와 영어 HUD 문구. 기존 보상 3/5·강화 비용 3 유지 |
| `Huntbound/Assets/UI/Hunt.uss` | 강화 미리보기·안내 줄바꿈 |
| `Huntbound/Assets/Editor/HuntBuild.cs` | 기존 Verify에 신규 규칙 시나리오 추가. 빌드·씬 생성 코드는 변경하지 않음 |
| `docs/handoffs/CODE-003.md` | 이 인계 |

## 규칙과 저장 계약

- 검격과 Break는 `DamageGuard`를 공유한다. 붕괴 타격의 초과 피해는 HP에 넘기지 않는다. 붕괴 시 `strikesLeft=0`, 경직 1.8초, 사용권 초기화다. 경직 종료 후 기존 최대 가드와 새 1타 패턴이 돌아온다.
- `SlashUnlocked`는 기존 `Progress.hardUnlocked`에서 파생한다. 새 저장 필드·재료 이관·추가 지급은 없다. 첫 낮 승리에 밤 해금과 기술을 함께 얻으며 구형 해금 저장도 즉시 사용할 수 있다.
- 내려베기는 근접·경직·회피 아님·충분한 경직 잔여 시간·경직당 미사용 조건에서 전용 버튼을 눌러 시작한다. 수락 시 사용권 소모, 0.4초 뒤 현재 검격 피해+8이다. 준비 중 이동 허용, Attack과 추가 내려베기 차단, 수락된 Dodge는 준비 취소다. 타격 순간 사거리·경직을 재확인하며 실패한 사용권은 돌려주지 않는다.
- Attack과 내려베기는 `DamageHealth`의 같은 처치 경로를 쓴다. 전투 종료 뒤 입력·Tick은 무시하고 해당 판 보상은 한 번만 가산한다. 기존 승리 화면의 Save와 구매 Save를 유지한다.
- 사용자 지시대로 기존 반복 구매·레벨 효과를 보존했다. DES-004의 +1 상한안, DES-005의 출정 영수증·저장 재시도·직접 재도전·일회성 귀환 안내는 채택하지 않았다. 습득 안내는 첫 결과와 해금 후 거점에 표시한다. 저장 강제 종료 내구성은 기존 PlayerPrefs 수준이며 미검증이다.

## 실제 검증

- `git diff --check`: 통과.
- Python 정적 검사: JSON 파싱, 설정 클래스와 JSON 필드 일치·중복 필드 없음, 10/0.4/8 및 3/5/3, 강화 19/32, cue/feedback enum 참조, 보상 가산 한 위치, 스틱 캡처·취소 핸들러 존재, 기존 `.meta` 무변경을 확인했다.
- 소스 자체 검토: 준비 중 Attack 차단, 거절 전 사용권 보존, 같은 승리 경로, 남은 타격 제거를 읽어 확인했다. 두 번째 예고 시작 시 `bossSwing`을 지워 직전 타격 포즈가 새 예고를 가리지 않도록 수정했다. 게임에서의 재검증은 미실행이다.
- `command -v Unity/unity/dotnet/mcs` 및 `/opt`, `/usr/local/bin` 파일 검색에서 사용할 Unity·C# 컴파일러를 찾지 못했다. **Unity 컴파일, Verify 실행, USS 임포트, Play Mode, Android 빌드·실기기 검증은 미실행**이다. 실행 영상이나 게임 통과 로그는 생성하지 않았다.
- Verify에 추가한 검사: 새 진행/구형 해금, 검격 단독 가드 파괴와 붕괴 타격 HP 유지, 첫 낮 해금 및 중복 지급 방지, 밤 1/2→2/2와 검/부적 각각 2타 취소 및 다음 패턴 초기화, 내려베기 준비/중복 입력/경직당 한 번/회피·이탈 취소/짧은 경직 거절/새 경직 재사용/내려베기 막타 단일 정산. 경계 상태는 Editor 코드의 reflection 체크포인트로 만들고 런타임에 테스트 전용 API를 추가하지 않았다. 기존 완주·강화·패배·재도전 검사는 유지했다.

## 통합과 로컬 재실행

Unity 6000.4.7f1에서 기존 프로젝트·씬·참조를 그대로 열고 컴파일 및 Console의 USS 경고를 확인한다. PowerShell 예시(실제 Editor 경로에 맞출 것):

```powershell
& 'C:\Program Files\Unity\Hub\Editor\6000.4.7f1\Editor\Unity.exe' -batchmode -nographics -quit -projectPath 'D:\StealTheMove\Huntbound' -executeMethod HuntBuild.Verify -logFile 'D:\StealTheMove\code-003-verify.log'
```

종료 코드와 `HUNT LOOP VERIFICATION PASSED` 및 모든 PASS 행을 함께 확인한다. 이 명령은 Verify만 호출하며 씬 생성이나 APK 빌드를 호출하지 않는다.

Play Mode와 실기기에서 새 진행 낮 완주 → 결과 +3·밤/기술 해금 → 강화 전후 13→19/21→27 또는 20→32 → 밤 두 예고 → 가드 붕괴로 2타 제거 → 내려베기 이동/회피/사거리 이탈/연타 → 막타 +5 한 번을 확인한다. 구매·패배 후 재실행과 구형 저장도 확인한다. 스틱을 유지하며 Attack/Break/Dodge/내려베기를 다른 손가락으로 각각 누르고 화면 안전 영역 및 네 버튼 배치를 확인한다.

### ART-002 연결

- 기존 직렬화 필드명·GUID·씬과 에셋 참조는 유지했다. 새 슬롯을 비워도 기존 애니메이션이 동작하며 내려베기 자산 미연결은 포즈만 생략한다.
- `HuntCombatMedia.playerDownwardSlash`: 준비/타격/회수 0/1/2, impactFrame 1, 캔버스 보정 시작값 1.2. 준비는 0번을 규칙의 0.4초 동안 유지한다. 실제 피해 이벤트에서 impactFrame부터 재생하므로 FPS는 타격·회수 표시 길이에만 사용한다.
- `bossAttack`은 1타 준비/타격, 선택적 `bossSecondAttack`은 2타 준비/타격을 각각 0/1로 연결한다. 후보 4장 기준 원본 순서 0/1과 2/3이다. 미연결이면 기존 bossAttack으로 대체한다. impactFrame 1과 보정 800/720부터 확인한다.
- `HuntView.CombatCue`에 `DownwardSlashReady`, `DownwardSlashImpact`, `DownwardSlashCancelled`를 덧붙였다(기존 enum 순서 유지). `StrikeIndex`는 EnemyWindup/EnemyAttack 콜백 시 해당 타격 번호를 읽을 수 있다. 가드 붕괴 때 0으로 지우며 기존 GuardBroken cue로 보스 포즈를 끈다.
- 배경, Dodge 포즈, VFX 임포트·슬롯 추가는 이 작업에서 수행하지 않았다. 통합 담당이 연결과 실제 크기·피벗·좌우 반전을 검증한다.

## AI 작업과 사용자 판단

사용자는 별도 코딩 대화에서 기존 기획의 구현과 APK 전달을 요청했다. 검객의 가드 파괴와 수동 기술은 기존 기획에서 채택한 방향이며, 준비 중 이동과 취소·저장 호환·구매 동작은 이번 테스트를 위해 통합 담당이 정한 구현 기준이다. Codex는 해당 코드를 작성하고 공통 피해 경로와 파생 해금 방식을 선택했으며 정적 검사와 자체 검토를 수행했다. 사용자 판단 이유와 실제 플레이 결과는 추측하지 않았다. 최종 완료·APK 제작 및 전달은 통합 담당이 수행한다.
