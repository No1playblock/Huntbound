# CODE-036 소인봉 2타 접촉 효과

## 결과와 반환

- 2026-11-19 KST, 코딩대화 Codex. 기준 `D:/StealTheMove`, `develop` / `587bd3eccf48a95ee826664cc9880160c06860ba` 위 작업본. [카드](../tasks/CODE-036.md)·[ART-053](ART-053.md), 코드/아트/RPG·AI 검증 지침을 적용했다. 요청 상태는 **통합 대기**다.
- 실제 2타에서 HP 또는 가드가 줄어든 대상마다 접촉 표시를 한 번 연결했다. **표시 연결은 검증했으나 소인봉 헤드 자체의 C07 접촉 통과를 선언하지 않는다.** 기존 사거리1.20·각도120°·피해/가드12·1타130ms/2타335ms·프레임/콤보 길이를 유지했다.
- CODE-036 산출물은 아래 범위로 확정하고 통합에 반환한다. 이후 배정된 CODE-037은 별도 카드와 증거에서 계속한다. GAME/TASKS·공유 Editor/씬·ART 원본·기존 meta는 수정하지 않았다.

## 변경 파일

| 파일 (`Huntbound/Assets/` 기준) | 변경 |
|---|---|
| `Scripts/Delivery/DeliveryRun.cs` | 2타 실제 피해 처리 결과의 읽기 전용 `ContactHits` 추가. ID·공격/대상/세대·시각·공격자/표적 지면 좌표·방향·가드 여부 스냅샷. 타별 대상 중복 방지는 기존 판정을 그대로 사용. |
| `Scripts/Delivery/DeliveryConfig.cs` | `contactFx` 참조·월드 크기·수명·알파/표면 조절값과 검증. |
| `Scripts/Delivery/DeliveryView.cs` | 대상의 실제 알파 표면에 배치·좌우1회 반전·감쇠/제거. 방/Run 변경 시 이전 표시 제거. 창고 마지막 제압 뒤 같은 토큰의 종료 전투 결과도 표시하고 규칙 시계가 멈추면 unscaled 시계로 감쇠. |
| `Resources/Delivery/FirstRoom.json` | 효과 데이터만 추가. 기존 모든 프로퍼티가 수정 전과 동일함을 [contracts.json](../../evidence/CODE-036/contracts.json)으로 대조. |
| `Resources/Delivery/Art/lem-postmark-contact.png` + 새 `.meta` | ART-053 PNG 그대로 복사. Single Sprite·PPU100·중심(.5,.5)·Bilinear·mipmap off·무압축. 새 GUID를 사용하고 기존 meta는 보존. |

원본/복사 PNG SHA-256은 `A2F682E945D94F972C34F2B284ACD06634B6246627F924D3BA9CD7B4FCA461C0`으로 일치한다. 코딩 담당이 그림을 새로 생성하거나 기존 캐릭터/순찰기 그림을 변형한 것이 아니다. [수정 전 파일](../../evidence/CODE-036/before/)·[diff](../../evidence/CODE-036/changes.patch)·[원본/검증본 파일·meta10건 해시](../../evidence/CODE-036/verified-files.json)를 보존했다.

## 데이터와 표시 계약

`contactFx.sprite`는 `Delivery/Art/lem-postmark-contact`, 월드 캔버스 크기0.36, 수명0.08초다. 알파는0/20/50/80ms에서1/.75/.4/0으로 보간한다. 표면 높이는 실제 불투명 경계 높이의50%, 안쪽 비율4%, 알파 문턱0.1, 카메라 쪽 깊이 오프셋0.01, 대상 정렬 순서+1이다. 과거 화면 수동 좌표를 사용하지 않는다.

현재 순찰기의 메시가 투명 여백까지 포함한 사각형4정점이어서 메시/캔버스 경계를 표면으로 쓰지 않는다. 최초 대상 Sprite별로 GPU 임시 복사에서 알파를 읽어 실제 불투명 높이·행의 좌우 경계를 캐시한다. 원본 TextureImporter의 Read/Write나 meta는 바꾸지 않는다. 해당 행의 공격자 쪽 표면으로 배치하고 현재 적의 flip을 반영한다. FX 자체는 공격 방향에 따라 중심에서 한 번만 뒤집으며 렘 그림을 다시 뒤집지 않는다. 판정 범위를 넓히거나 지면 소인을 추가하지 않는다.

전투 중 결과 캐시는 모델 시간80ms에 정리한다. 마지막2타가 승리한 경우 결과는 보존하되 View가80ms에 제거한다. 재시작·방 변경·실패·닫기·배달 확정에서는 결과를 지운다. 1타·빗나감·취소·범위 밖·재발송에는 생성하지 않는다.

## 실제 검증

Unity **6000.4.7f1** 격리본 `D:/StealTheMove/evidence/CODE-036/Huntbound`에서 실행했다. `DELIVERY_PLAY_EVIDENCE`는 각 CODE-036 하위 폴더다. 신규 검사는 격리본 Editor에만 추가했으며 원본 Editor 파일은 수정하지 않았다. [실행 종료 기록](../../evidence/CODE-036/verification-exits.txt).

| 검사 | 최종 결과/근거 |
|---|---|
| `Code036Rules.Run` | 기존166+공격54+접촉107 = **327 PASS·종료0**. [rules.log](../../evidence/CODE-036/rules.log). 가드/HP·335ms·1타/재발송 무표시·좌우1.19/1.20/1.21·59/60/61°·동적 진입/이탈·다중/연속·취소·80ms·세대/방 경계·큰delta·마지막제압/배달 확정 포함. 하위 코딩 담당의 규칙 초안을 부모가 실제 실행했다. |
| 수정 전 접촉 화면 | **BEFORE39 PASS·종료0**. [before-play.log](../../evidence/CODE-036/before-play.log). 현재 기계 순찰기의 근거리/사거리 끝 좌우334/335/355ms 캡처를 실제 Unity 렌더로 보존. 이 시점에는 신규 효과가 없음을 검사. |
| 수정 후 `Code036ContactPlay.Run` | **AFTER63 PASS·종료0**. [after-play.log](../../evidence/CODE-036/after-play.log). 대상별1회·반전·0/20/80ms·다중2개·1타/빗나감/취소0·재시작/방 변경0·빨강/보라 기호·승리 후 정지 시계 감쇠. 1280×720에서 캔버스는 좌우/근거리/외곽 모두 **30.30px**. |
| 첫 배달 회귀 | **112 PASS·종료0**, [first-delivery.log](../../evidence/CODE-036/first-delivery.log). |
| 실제 창고 회귀 + 마지막 명중/방 전환 | **180 PASS·종료0**, [warehouse.log](../../evidence/CODE-036/warehouse.log). 실제 전투 마지막2타가 탐험 Run 채택 뒤에도 표시되고 새 방에서 제거됨을 추가 검증. 기존 문/보급/패배/새 출정 회귀 포함. |
| 보스/봉인기 회귀 | **62/46 PASS·각 종료0**, [boss.log](../../evidence/CODE-036/boss.log)·[sealer.log](../../evidence/CODE-036/sealer.log). |

수정 후 Play 합계는 **463 PASS**다. 규칙/Play·표시 fixture/실제 전투 경로를 구분한다. 공통 명령은 `Unity.exe -batchmode [-nographics -quit(규칙) 또는 -force-d3d11(Play)] -projectPath <위 격리본> -executeMethod <표의 메서드> -logFile <CODE-036 전용 로그>`다. [전용 화면 검사](../../evidence/CODE-036/Code036ContactPlay.cs)·[규칙 검사](../../evidence/CODE-036/Code036Rules.cs)·[창고 관찰기 생성](../../evidence/CODE-036/prepare_warehouse.py)을 남겼다.

전용 근거리0.65/외곽1.20과 HP/가드/적 초기 위치·대기/마지막제압 조건은 명시한 **표시 fixture**다. 공격은 실제 규칙의 두 탭·Tick·UI 버튼 콜백으로 실행했다. 별도 창고180·보스62·봉인기46은 이동/게임 입력으로 제압/문 전환을 진행한다. 물리 터치나 손 조작 난도 검증은 아니다.

### 확인한 실패와 수정

- 최초 규칙은 다른 전투 이벤트가 없는 구간에서80ms 캐시가 남는 문제를 잡았다. [실패 로그](../../evidence/CODE-036/rules-before-expiry-fix.log). 정리 위치를 이벤트 처리에서 모든 `MoveTo` 시간 갱신으로 옮겨 최종327검사로 재확인했다. 전투 이벤트 시각/피해는 변경하지 않았다.
- 최초 표시의 메시 사각 경계는 투명 여백을 표면으로 잡았고 크기는33.67px였다. [보완 전 로그](../../evidence/CODE-036/after-before-surface-fix.log). 알파 표면 캐시와 크기0.36으로 보완한 뒤 같은 네 조건에서30.30px·방향/표면 위치를 확인했다.
- 수정 전 관찰기 종료 조건이 반복되어 해당 격리 프로세스만 명령줄로 확인 후 종료했다. [관찰기 로그](../../evidence/CODE-036/before-harness-exit-loop.log)를 보존하고 조건을 고쳐 BEFORE39검사를 정상 종료했다. 게임 버그와 구분한다.

## 화면과 C07 판정 분리

다음 Unity 캡처를 직접 열어 현재 낮고 넓은 회수 순찰기·실제2타 F4·대상 표면의 크림색 표시와 방향을 확인했다.

- 우향 근거리 [전](../../evidence/CODE-036/before-play/right-near-guard-335ms-impact.png) / [후](../../evidence/CODE-036/after-play/right-near-guard-335ms-impact.png).
- 좌향 외곽 [전](../../evidence/CODE-036/before-play/left-edge-guard-335ms-impact.png) / [후](../../evidence/CODE-036/after-play/left-edge-guard-335ms-impact.png). 반대 두 조건도 같은 폴더에 있다.
- [빨강/보라 신호와 접촉](../../evidence/CODE-036/after-play/contact-with-red-and-purple-signals.png): 기호·빨간 사선·보라 실선이 유지된다.

근거리에는 두 몸체가 겹쳐 보이며, 사거리 끝 좌우 F4에서는 봉 헤드와 대상 표면의 효과가 분리돼 보인다. **효과는 피해 성공을 알리는 표시이며 봉 헤드의 실제 접촉/스윙 궤적을 수선하지 않는다. C07의 봉 자체 접촉은 미충족/통합 판단 대기로 유지한다.** 접촉 표시는 실행상 연결했지만 최종 외형·인지/체감 승인을 사용자가 한 것으로 기록하지 않는다.

## 인수와 한계

코드·FirstRoom 데이터·신규 PNG/meta를 함께 인수한다. Sprite별 최초 GPU 알파 읽기는 캐시되지만 최초 명중 비용/저사양 성능은 측정하지 않았다. 현재 비아틀라스 Resources Sprite에서 확인했으며 향후 회전/타이트 아틀라스 패킹은 별도 검증이 필요하다. 모든 위치의 가림·작은 화면 인지·Android·물리 멀티터치·영구 저장·APK는 미검증이다. 기존 Unity Search/라이선싱 진단이 있어 콘솔 무오류로 보고하지 않는다.

INT-045의 카메라 가중치0 및 걷기 에셋 등록은 이 격리 기준 복사 뒤 통합이 별도로 수행한 변경이다. CODE-036 파일10건의 일치는 위 manifest 범위로 한정하며, 이후 최신 카메라/걷기 전체 상태는 새 CODE-037에서 검증한다. 다음 우선순위는 통합의 접촉표시 가독성 판단과 별도 배정된 CODE-037이다.
