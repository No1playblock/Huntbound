# CODE-042 격자 자동 검사의 테스트 저장 격리

## 결과와 반환

- 요청 상태: **통합 대기**, 담당 Editor 파일 작성권을 반환한다. 코딩 대화, 2026-11-19 KST. 기준 `D:/StealTheMove`, develop / `587bd3eccf48a95ee826664cc9880160c06860ba`의 기존 미커밋 작업본이다.
- CODE-041의 제품 격자 잠금을 유지하면서 원본 창고·보스·봉인기 검사가 실행마다 별도 파일 프로필과 **모델 본선 해금 fixture**를 사용하도록 연결했다. 모델 해금은 실제 본선 공략 성공으로 기록하지 않는다.
- 변경 파일은 `Huntbound/Assets/Editor/Delivery/DeliveryWarehousePlayVerify.cs`, `DeliveryBossPlayVerify.cs`, `DeliverySealingPlayVerify.cs`, 신규 `DeliveryPlayTestProfile.cs`와 메타다. 산출물은 이 인계와 `evidence/CODE-042/`다. 제품 코드·데이터·공유 씬/에디터·GAME/TASKS·다른 카드는 수정하지 않았다.

## 원인과 연결

변경 전 세 검사는 타이틀 warehouseStart를 바로 누른다. CODE-041 이후 새 제품 프로필에서는 본선 완료 저장 전 해당 버튼이 잠기므로 기존 검사를 같은 진입 조건으로 실행할 수 없다. 변경 전 기준 소스는 `before/`에 보존했다. 이번 카드에서 변경 전 원본을 실제 사용자 프로필로 실행해 재현하지 않았다. 원인은 CODE-041 인계와 진입/잠금 코드를 정적으로 대조해 확인했다.

세 Run의 첫 줄에 `DeliveryPlayTestProfile.Prepare(Key)`, Finish에 `Release(Key)`만 추가했다. 전투·문 이동·렌더링·판정 본문과 기존 검사 조건/횟수는 유지했다. 공용 helper가 다음을 수행한다.

1. 씬 변경/Play 진입 전에 `evidence/<작업ID>/Huntbound` 형태의 격리 Editor와 명시적인 절대 `DELIVERY_PLAY_EVIDENCE`를 확인한다. 출력은 현재 작업 안이며 Unity 프로젝트 밖이어야 한다. 누락·상대·타 작업·Assets 내부 출력은 거절한다.
2. 실행마다 새 profile GUID와 `<출력>/profiles/<새GUID>/progress.json`을 예약한다. Prepare 자체는 파일을 쓰지 않는다.
3. BeforeSceneLoad에서 HuntView.Start 전에 CODE-041의 테스트 Override를 설치한다. 먼저 쓰기가 차단된 비영속 대체 프로필을 설치하므로 이후 준비 예외가 실제 기본 프로필 접근으로 전환되지 않는다. 다음으로 검증한 전용 파일 저장소를 설치하고 모델 본선 등록→감독기 자격→완료 저장으로 격자만 연다. 이 fixture의 배지 지급은0이다.
4. `setup.json`에 검사 소유 키·프로필·저장 경로·fixture runId·Unity 버전·모델 구분을 기록한다. 준비 실패는 exit1이며, 성공 후 기존 실제 격자 검사를 그대로 진행한다. 종료 시 Editor 임시 예약만 해제하며 실제 사용자 프로필로 되돌리지 않는다. 과거 증거/프로필을 삭제하거나 덮어쓰지 않는다.

## 실제 검증

Unity 6000.4.7f1의 `evidence/CODE-042/Huntbound`에서 세 원본 Run을 **각각 별도 새 Unity 프로세스**로 처음부터 실행했다. 별도 CODE-041 환경 setup 파일이나 원본 검사 보정본은 복사하지 않았다. 실행마다 해당 출력으로 DELIVERY_PLAY_EVIDENCE를 지정하고 batchmode/D3D11을 사용했다.

| 원본 실행 | 실제 결과 | 근거 |
| --- | --- | --- |
| DeliveryWarehousePlayVerify.Run | **162 PASS, exit0** | `warehouse.log`, `warehouse/` |
| DeliveryBossPlayVerify.Run | **62 PASS, exit0** | `boss.log`, `boss/` |
| DeliverySealingPlayVerify.Run | **48 PASS, exit0**, 카메라4,713표본 | `sealer.log`, `sealer/` |
| 출력 경로/실행별 ID/소유 해제/씬·Play 상태 보존 규칙 | **10 PASS, exit0** | `isolation-rules.log`, `Code042IsolationRules.cs` |

기존 Play 합계272건과 격리 규칙10건을 구분한다. 카메라 표본은 검사 수에 합산하지 않았다. 기존 전투/지도/보급/왕복/재시작/감독기/봉인기 검사는 합성 입력과 모델 시간으로 실행하며 사람 손 조작/Android 검증을 대신하지 않는다. 본선 모델 해금은 기존 격자 검사에 필요한 선행 상태일 뿐 별도 실제 본선 플레이 횟수가 아니다.

`profile-summary.json`과 각 출력의 `profiles/*/setup.json`에서 서로 다른 세 프로필·세 파일과 저장 profileId 일치를 확인했다. 창고 결과는 배지1, 보스는 서로 다른 두 출정의 완료로 배지2, 봉인기는 완료 지급 없이0이다. 보스 하네스의 두 실제 완료 요청은 원본 122/148행에 있고 그 사이 새 출정이 있으므로 같은 출정의 이중 지급으로 해석하지 않는다. fixture 자체는 세 실행 모두 지급0이다.

`verification-exits.txt`에 실제 종료 코드를, `changes.patch`에 변경을 남겼다. 수정/신규 Editor 소스/메타8파일이 원본과 격리 실행본에서 SHA256 일치(`verified-files.json`)했다. `protected-files.json`의 제품 소스·진행 저장/데이터·공유 씬10파일도 작업 중 해시가 유지됐다. 기존 메타를 교체하지 않았다.

경로 오류 검사는 Play에 들어가지 않고 누락·상대·현재 작업 밖·프로젝트 Assets 안의 경로를 거절했다. 유효 Prepare의 파일 미생성, 재요청마다 다른 ID/디렉터리, 다른 소유자의 Release 무효, 올바른 소유자의 정리, 씬/Play 상태 불변을 확인했다. 공유 프로젝트 경로 거절 및 준비 후 예외 시 대체 프로필 유지 경로는 정적 확인이며 공유 에디터에서 실행하지 않았다.

Unity Search 시작 인덱서의 ArgumentOutOfRangeException 진단은 로그에 남았다. 전용 검사는 모두 끝까지 완료했으며 콘솔 무오류를 주장하지 않는다. 이번 변경은 저장 격리이므로 새 캡처의 시각 검수는 수행하지 않았다. OS 파일 접근 추적기나 전원 차단 검사가 아니라 코드 경로·테스트 Override·전용 파일/로그로 확인한 격리다.

## AI 작업과 통합 요청

기획·통합이 CODE-042에서 원본 검사 격리를 배정했다. AI Codex(정확한 모델명 미확인)가 helper/연결 코드와 격리 규칙을 작성하고 실행했다. 사용자 판단과 실제 실행 근거를 구분하고 AI_VERIFICATION_GUIDE·코딩 지침을 다시 읽었다. 사용자의 손 조작/체감 승인이나 말하지 않은 판단 이유를 기록하지 않았다.

통합은 네 Editor 소스와 신규 메타를 인수하고 TASKS 완료를 판정한다. 이후 위 세 Run은 별도 evidence 프로젝트와 출력 환경변수를 지정해 사용한다. 실제 기본 프로필/고정 테스트 저장을 준비하는 수작업은 필요 없다. 원본 첫 배달 검사와 다른 별도 걷기/효과 하네스는 이번 소유 범위 밖이므로 자동 연결하지 않았다. 필요하면 해당 하네스에도 별도 카드로 이 helper를 배정한다.

기존 사용자 저장을 읽거나 편집하지 않았고 Android/APK·실제 멀티터치·저사양 성능·앱 전원 중단은 미검증이다. CODE-041의 제품 플레이·저장·외형 한계는 그대로 유지한다. 다음 우선순위는 통합의 검사 인수와 사용자 실제 조작 검수다.
