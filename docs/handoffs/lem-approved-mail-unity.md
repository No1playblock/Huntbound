# 렘 승인 좌우 흡수·재발송 Unity 적용

- 상태: 구현·격리 Play 검증 완료 / 통합 인수 대기
- 작업일: 2026-11-24 KST
- 사용자 판단: 아트 창구에서 좌우 흡수·재발송 원본을 승인하고 실제 제품 연결과 인게임 재생 확인을 요청했다. 이번 구현의 취향 최종 승인으로 확대하지 않는다.
- 담당: 코딩대화 제품/임포트 단독. 하위 감사는 source-audit.json, 하위 하네스는 ApprovedMailPlay.cs와 GIF 도우미만 작성했다. 공유 Editor는 조작하지 않았다.

## 입력과 보존

두 승인 manifest: `AssetSources/Art/lem-approved-motion-followup/absorb-right-proportion-redraw/manifest.json`, `resend-left-hatch-wider/manifest.json`. 각각 manifest 기준 상대 file/source를 읽었고 approved·20PNG SHA·896×640·좌상단 발 피벗(427,566)을 대조했다. 양방향 별도 원본을 사용하며 flip하지 않는다.

작업 전 AGENTS/GAME/TASKS, 코드·RPG 전투·AI 검증 지침 및 Unity using-unity/sprite-editor/unity-cli/unity-pipeline 스킬을 읽었다. 실제 Sprite 메타는 기존 승인 공격·걷기와 같은 설정(PPU100, normalized pivot .4765625/.115625)을 새 파일에만 적용했다. 기존 GUID/원본은 보존했다. 현재 패키지는 기존 MCP만 사용하며 이 작업에서 Pipeline 패키지를 추가하거나 공유 설정을 변경하지 않았다. 설치된 CLI 버전은 읽은 최신 명령 예제의 project/commands를 지원하지 않아 기존 승인된 전용 executeMethod 하네스로 실행했다.

## 변경 파일과 연결

- `Huntbound/Assets/Scripts/Delivery/DeliveryMailPresentationSettings.cs`: 선택적인 `approvedHorizontal` 좌우5프레임·anchor·시간 검증. 기존10프레임·사선 계약 유지.
- `Huntbound/Assets/Scripts/Delivery/DeliveryViewMailPresentation.cs`: 실제 방향별 새 body 선택, 비반전, 입구 앵커와 발사 순간 탄 origin snapshot을 동일 데이터로 연결. 새 포즈만 옛 lip/tailmask 억제. 공개 진단 facing/frame 추가.
- `Huntbound/Assets/Resources/Delivery/MailPresentation.json`: 실제 이미지 참조·프레임 시간·20개 mouth anchor.
- `Huntbound/Assets/Resources/Delivery/Art/ApprovedMail/{absorb,resend}/{left,right}/frame-01~05.png` 및 신규 meta/폴더 meta: 승인 원본20장 byte복사, 새 GUID. 기존 자산 삭제/재생성 없음.

수정 전 세 파일은 [before-source](../../evidence/lem-approved-mail-unity/before-source)에 보존했다. 수정한 모델·판정·보상·저장 파일은 없다. 기존 공격·걷기/180도/거리1.5/흡수·재발송 소리/원몹900ms 네온 잔상을 보존했다.

## 이벤트 기준 재생

| 표시 | 실제 연결 |
|---|---|
| 흡수 | 성공 순간 원본1번, 기존 입수 FX의100ms 도착에3번 최대열림, 기존420ms 모델 종료까지4·5번 복귀 |
| 재발송 | 실제 launch 순간3번 최대열림, 기존180ms body 표시 구간에4·5번 복귀. 실제 Resending280ms·발사·탄 수명 그대로 |
| 재발송 선행1·2번 | 원본5컷 미리보기에는 보존. 이미 발사가 확정된 뒤 선행동작을 끼워 타이밍을 늦추지 않으므로 실제 launch 경로에서는 재생하지 않음 |
| 사선 | 기존 방향 범위에 해당하면 옛10프레임·반전·lip/mask 그대로 |

mouth anchor는 `(x-427,566-y)/100`으로 변환한다. 새 원화는 lip를 포함하므로 옛 입구 테두리를 덧씌우지 않는다. 입수·방출 FX의 지속시간과 소리 이벤트는 유지했다.

## 실제 검증

전용 `evidence/CODE-113/Huntbound`, Unity6000.4.7f1, batchmode의 실제 Play/카메라/UI Toolkit 렌더1920×1080. 공유 Editor·사용자 장부·APK는 조작하지 않았다. HP1000/근접 보라 봉인기 구성은 생성 전 검수 fixture이며 현재 본편 배치의 자연 플레이 증거가 아니다. public Command/Tick/실탄으로 실행했고 강제 보관 공격 주입·결과 설정은 하지 않았다.

- [native-v1/result.json](../../evidence/lem-approved-mail-unity/native-v1/result.json): **exit0 / 75개 단언**. 네 좌우 흡수/재발송, 비반전·발 피벗·옛 lip 없음, 흡수 소리/재발송 소리 각1회 카운터, 반복 Render 중복0, 회피 취소 후 탄 유지,890ms 잔상 가시/901ms 정리, 기존 걷기·공격 및 사선 폴백.
- [로그](../../evidence/lem-approved-mail-unity/native-v1.log), [소스/원본 보호](../../evidence/lem-approved-mail-unity/source-protection.json): 실행 제품3파일=clone SHA,20PNG 원본/제품/clone 및20meta 일치. 의도한3파일 수정 후 시작 snapshot3632파일 변화0. 기존 dirty 변경은 되돌리지 않았다.
- 실제 프레임 기록에서 흡수는 양쪽0~4 모두, 재발송은 양쪽2~4 재생 확인. 원본은20장 모두 임포트.
- root가 네 방향 최대열림 PNG를 직접 열어 포즈·입구·기존 테두리 중복 없음 확인. 흡수표본은 근접 적과 일부 겹치므로 자연 전투의 모든 가림 검증으로 확대하지 않는다.

## 열람 산출물

- [실제 Play GIF4개·PNG·전체 보고서](../reports/lem-approved-mail-unity.html)
- [같은 배율 실제4포즈](../../evidence/lem-approved-mail-unity/actual-poses-same-scale.png)
- [GIF 타임라인·해시](../../evidence/lem-approved-mail-unity/native-v1/play-gif-manifest.json): 실제1920샘플78장을 동일960×540으로 축소, 모델20ms 간격의1배속. 동일 이미지 병합은 총 hold로 보존. 벽시계 동영상 녹화가 아니다.
- `evidence/lem-approved-mail-unity/source-{left,right}-{absorb,resend}-five-poses.gif`: 승인 원본 전체5컷의 동일0.5배율 미리보기. 실제 게임 캡처와 구분.

## 발견·교정과 미검증

옛 lip/slot mask와 새 포즈의 중복, Render만 교체할 때 발사 origin이 옛 앵커로 남는 위험을 정적 감사에서 확인하고 위 연결을 함께 수정했다. 실제 Play75검사는 처음 실행에서 통과했다. 별도 GIF 조립의 첫 검사는 PIL이 같은 프레임을 병합하는데 모든 encoded frame의20ms를 요구해 실패했다. 도우미를 총 hold 및20ms 배수 대조로 수정해4GIF/78샘플 출력에 성공했다. 이는 게임 실행 실패가 아니다.

물리기기/OS터치·PCM청취·전체 캠페인 자연 완주·성능·모든 사선 흡수 방향은 이번에 실행하지 않았다. 소리는 제출 카운터 검증이며 실제 청취 성공으로 보고하지 않는다. 기존 전체 콤보 검사를 반복하지 않았고, 이번 범위는 승인 걷기/공격 진입 및 관련 소스 보존만 확인했다.

공용 GAME/TASKS/타 작업 카드는 수정하지 않았다. 통합 담당에게 인수와 최신 열람 링크 등록을 요청한다.
