# 렘 승인 좌우 제자리 대시 Unity 적용

- 일자: 2026-11-24 KST
- 상태: 제품 연결·격리 Play 검증 완료 / 통합 인수 대기
- 사용자 판단: `lem-approved-motion-followup.md` 마지막 인계에 따라 우향 `forward-dash-right`, 좌향 `forward-dash-left-cap-trim`을 승인했다. 모자 각도 수정 반려본이 아닌 복구본을 사용했다. 원본 manifest의 오래된 `visual review` 문자열을 임의 수정하지 않고 명시 사용자 승인을 기준으로 삼았다.
- 책임: 이 코딩대화가 제품/등록/격리 Unity 단독 작성. 하위 하네스 담당은 evidence의 C#/GIF 도우미만 작성하고 제품/clone/Unity를 조작하지 않았다.

## 입력 및 구현

AGENTS/GAME/TASKS, 코드/RPG 전투/AI 검증, Unity using-unity/sprite-editor/unity-cli/pipeline 지침과 기존 `lem-approved-unity.md`를 확인했다. 승인 방향별6장,총12장 SHA·896×640·발 피벗(427,566)·40/60/40/50/60/90ms를 대조했다. 기존 PPU100,normalized pivot(.4765625,.115625)을 새PNG에만 적용했다. 원본/기존GUID·현재 idle/run·공격/걷기/메일 연결과 dirty 변경은 유지했다.

변경 파일:

- `Huntbound/Assets/Scripts/Delivery/DeliveryRun.cs`: 읽기전용 `DodgeProgress`, `DodgeForward` 두 속성. 기존 시작/이동/거리/쿨다운/무적/충돌 로직은 변경하지 않았다.
- `Huntbound/Assets/Scripts/Delivery/DeliveryViewApprovedLem.cs`: 방향별 선택적 dodge 데이터/캐시·6컷 검증. 실제 모델 진행률로 비반복 표시. 회피 시작 때 잠긴 방향을 읽으며 Transform/Root Motion/Animation delta를 추가하지 않는다. 수평만 사용하고 사선은 기존 표시로 복귀한다.
- `Huntbound/Assets/Resources/Delivery/LemApproved/Clips.json`: `facings[].dodge` 참조/시작시간/원본340ms. 기존 필드는 유지.
- `Huntbound/Assets/Resources/Delivery/LemApproved/dodge-{left,right}/frame-01~06.png` 및 신규 meta/폴더 meta: 승인12원본 byte 복사, 새 GUID. 기존 meta 삭제/재생성 없음.

실제 회피는 기존240ms이며 speed7, cooldown700ms를 유지한다. `DodgeProgress × 원본340ms`로6컷을 매핑한다. 원본의 검토용 마지막450ms 정지는 게임에 넣지 않는다. 기존 푸른 회피 tint도 보존했다. 제자리 작화에 의한 추가 월드 이동은0이며 모델의 기존 이동1.68단위는 정상 유지된다.

## 실제 검증과 근거

전용 `evidence/CODE-113/Huntbound` Unity6000.4.7f1 batchmode 실제 Play·카메라/HUD1920×1080. 공유 Editor 및 사용자 저장은 조작하지 않았다. 새 Pipeline 패키지를 설치하거나 설정을 바꾸지 않고 기존 executeMethod 하네스를 사용했다.

- [native-v1/result.json](../../evidence/lem-approved-dash-unity/native-v1/result.json): **exit0 /182개 단언**. 처음 실행에서 통과했다.
- 좌우6컷 모두 재생, 독립 원본/비반전, 모든샘플 sprite 발 위치=model좌표, 렌더하지 않는 동일 public명령 모델과 좌표 일치. 회피 중 반대스틱을 넣어도 잠긴 회피방향은 유지됐다.
- 정확한1.68 이동,700ms 쿨다운 직전차단/정확경계허용. 대기→대시→대기/달리기, 부분스틱걷기·공격 복귀. 두 사선은 기존 fallback.
- 실제 감독기 pulse 피해반경 안에서 회피중 피해0/비회피 기존피해를 대조했다. 탄을 단순히 피한 것을 무적 성공으로 세지 않았다.
- [source-protection.json](../../evidence/lem-approved-dash-unity/source-protection.json): 두 읽기전용 속성과 주석을 제거한 모델소스=수정전 소스 완전일치. 기존3696파일 동일,위3파일만변경. 승인12PNG 원본/제품/실행clone과meta일치. 실행3파일 제품=clone SHA일치.
- [실행로그](../../evidence/lem-approved-dash-unity/native-v1.log), [수정 전3파일](../../evidence/lem-approved-dash-unity/before-source), [원본 임포트표](../../evidence/lem-approved-dash-unity/import-record.json).

## 실제 재생 열람

- [보고서·좌우 실제 Play GIF](../reports/lem-approved-dash-unity.html)
- [좌 실제1배속 GIF](../../evidence/lem-approved-dash-unity/native-v1/left-dash-play-1x.gif), [우 실제1배속 GIF](../../evidence/lem-approved-dash-unity/native-v1/right-dash-play-1x.gif)
- [동일배율 실제 포즈](../../evidence/lem-approved-dash-unity/actual-dash-same-scale.png)
- [GIF 타임라인/해시](../../evidence/lem-approved-dash-unity/native-v1/play-gif-manifest.json): 실제1920×1080 PNG32장을 같은960×540 배율로 축소. 모델20ms 간격1배속, 벽시계 동영상 녹화 아님. 동일 프레임 병합은 총 시간으로 대조했다.

root는 좌우 실제 대시0.08초 PNG 및 우 이동복귀 PNG를 직접 열어 원본 포즈/기존회피 tint/복귀를 확인했다. 카메라와 HUD는 실제 게임 표시다. HP1000·적 위치/휴식 설정은 생성 전 검수 fixture이며 현재 본편맵 자연플레이로 주장하지 않는다. 반대입력 시험이므로 회피 종료후 바라보는 방향이 바뀌는 것은 정상 입력 결과다.

## 한계와 인계

물리기기·OS터치·전체캠페인·새장애물 경계 충돌·소리/PCM은 이번에 실행하지 않았다. 충돌코드와 메일/VFX/SFX 원본 보존은 SHA/소스 비교이며 이번 별도 실제 전투 완주로 확대하지 않는다. 사용자 최종 취향 승인을 가정하지 않는다.

GAME/TASKS/다른 작업의 인계는 수정하지 않았다. 통합 담당에게 인수와 최신 열람 링크 등록을 요청한다. APK·자동화는 수행하지 않았다.
