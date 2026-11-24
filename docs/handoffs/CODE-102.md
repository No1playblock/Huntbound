# CODE-102 흡수·재발송 표현 연결 인계

2026-11-20 KST, 전투 표시 Codex. **최신 결과: 통합 담당이 제품에 여섯 호출을 병합한 뒤, 실제1-2 세 방의 표현·이월·완료를 추가57개 검사로 확인했다. 최종 수락 요청 상태다.** [카드](../tasks/CODE-102.md)·[CODE-101](CODE-101.md)·[ART-071](ART-071.md)을 기준으로 작업했다. 공유 `DeliveryView.cs`는 직접 수정하지 않았다. 최초346개는 clone-only 훅 검사이며, 아래 마지막 **제품 훅 병합 후 실제1-2 검수** 절이 현재 실행 결과다. 모든 Unity 실행은 별도 제품 복제본이며 공유 Editor/실제 사용자 저장/APK는 사용하지 않았다.

## 제품 추가 파일과 원본 보존

- `Huntbound/Assets/Scripts/Delivery/DeliveryViewMailPresentation.cs` + meta: 새 전용 partial. 즉시 슬롯 동작·흡입/방출·출처 실루엣·혼합 탄 색·탄의 시각 원점·정리·계측을 담당한다.
- `Huntbound/Assets/Scripts/Delivery/DeliveryMailPresentationSettings.cs` + meta, `Huntbound/Assets/Resources/Delivery/MailPresentation.json` + meta: 표시 데이터 로드/검증. 타임라인·앵커·팔레트·전환·레이어 값은 외부 데이터다.
- `Huntbound/Assets/Resources/Delivery/Art/MailPresentation/` + 폴더 meta: ART-071 PNG64장과 Unity에서 만든 PNG/폴더 메타75개. PNG 원본 바이트는 변경하지 않았다. 이미지 생성이나 원화 수정 작업이 아니다.
- 이 인계, [partial/API 정적 인계](CODE-102-partial.md), `evidence/CODE-102/`: 패치·임포터·검사·캡처·실패/수정 근거.

이번 제품 산출물은 메타 포함145개다. [무결성 결과](../../evidence/CODE-102/final-integrity.json)에서 **145개 모두 최종 실행 사본과 SHA-256 일치**, 원본 PNG64개 동일, 신규 GUID78개 중복 없음을 확인했다. CODE-101 규칙/보라 전용 파일7개와 기존 FirstRoom/LemMotion/빨간 탄 데이터·제품 프로젝트 설정을 보존했다. GAME/TASKS/공유 View/기존 다른 partial/타이틀/저장/씬·카메라/공유 Editor/APK는 수정하지 않았다. 병행 담당자가 바꾼 파일은 [클론 갱신 기록](../../evidence/CODE-102/final-clone-sync.json)의4개를 **복제본에만** 반영했으며 되돌리지 않았다.

## 정식 통합 시 필요한 훅

검토/적용 가능한 [integrate-mail-view.patch](../../evidence/CODE-102/integrate-mail-view.patch)를 CODE-099/통합 담당에게 넘긴다. `git apply --check --ignore-space-change`는 종료0으로 확인했고 실제 적용은 하지 않았다. 기준 제품 View SHA-256은 `75160f8dfa3846646778d24b0c4bf647ac41b484018ae5fdce813327ce277104`다. [원문 스냅샷](../../evidence/CODE-102/shared-main-snapshot.cs.txt)과 [검증한 수정 사본](../../evidence/CODE-102/patched-main.cs.txt)을 함께 제공한다. 제품 View가 이후 바뀌면 최신 문맥에 선별 병합한다.

| 위치 | 추가 호출 |
|---|---|
| Initialize에서 Run 결정 직후, 원래 UI/카메라를 전환하기 전 | `InitializeMailPresentation();` 다음 `BindMailPresentation();` |
| FlushInput 시작, 상태별 입력 분기 전 | `BindMailPresentation();` |
| Render 시작의 SyncWarehouse/SyncBakery/SyncChapterStageRun 직후 | `BindMailPresentation();` |
| Render의 기존 모든 표현 호출 뒤, 현재 RenderChapterStage 다음 | `RenderMailPresentation();` |
| Dispose에서 disposed=true 직후, 기존 정리·Run 종료 전 | `DisposeMailPresentation();` |

공유 View에 총6회 호출을 추가하는 패치다. 사전 로드는 누락 자료를 UI 전환 전에 감지하고, Bind는 새 Run/Generation을 구독하면서 LastLaunch를 재생하지 않는다. 마지막 Render 훅이 기존 흡수 회전/상승 표현을 새 지상 자세로 대체한다. Dispose 훅은 구독·임시 렌더러·정렬 그룹을 정리한다. 최초 인계 때는 미병합이었고, 현재는 통합 담당이 이 호출을 병합했다. 정규화한 전체 제품 Main이 검증 패치와 같음을 [읽기 검토](../../evidence/CODE-102/integrated/source-review.md)에서 확인했다.

## 표시 계약

- 흡수 수락과 실제 재발송 사건의0시각부터 ART-071의 **index4, 즉5번째 PNG**를 사용한다. 전체 원화의 준비145/100ms를 기다리게 하지 않는다. 입력 잠금420/280ms·원 탄 취소·재발송 생성·피해 시각은 CODE-101 그대로다. 흡수의 짧은 즉시 구간 이후에는 마지막 가드 자세를 유지한다.
- 캐릭터/립은896×640, 발 피벗 `(427,74)` 하단좌표·PPU100. 슬롯 local은 `((x-427)/100,(566-y)/100)`이며 실제 렘 변환을 적용한다. 좌향은 발 피벗 기준으로 반전한다. VFX는256×256·emitter `(64,128)`, 실루엣은640×640·피벗 `(320,74)`다. 새 Single Sprite 임포터를 격리 Unity에서 설정했고 기존 SpriteRect/메타는 편집하지 않았다.
- 흡수물은 실제 AbsorbOrigin에서 움직이는 슬롯으로 표시상0.10초 동안 모인다. 원거리 재발송의 렌더러만 슬롯에서 실제 `shot.Position + projectileHeight` 궤도로0.18초 보간한다. 물리 XZ/접촉 반경/피해를 이동하거나 지연하지 않는다. 근거리 적에게 보간 완료 전에 실제 명중하면 탄은 즉시 소모된다. 현재 탄 자체는 기존 사각 스프라이트의 색/원점 보정이며 별도 비행 탄 원화를 제작한 것은 아니다.
- FX 회전은 실제 ViewCamera가 투영한 조준 방향을 사용한다. 보라/빨강은 각 탄의 absorbable 값으로 구분하고 기존 빨간 팔레트를 보존한다. 실루엣은 이벤트가 보관한 `SourceSilhouetteId`로만 선택한다. 지원 매핑은 순찰기 `Delivery/Art/recovery-patrol-idle`, 봉인기 `Delivery/Art/sealing-machine-idle`다. 원 적을 제거한 뒤에도 같은 출처를 표시한다. 그 밖의 출처 그림은 임의로 대체하지 않는다.
- 실루엣은 **마스터 한 장 + 런타임 알파 한 번**을 사용한다. baked-alpha PNG는 임포트만 하고 중복 곱하지 않는다. 실루엣은 SpriteRenderer 장식이며 충돌/피해를 만들지 않는다.
- 몸/FX/립은 actor SortingGroup 내부에서 몸→FX→립 순서로 고정한다. 그룹의 월드 순서와 정렬 중심은 기존 몸의 값/중심을 유지한다. 실루엣·흡수 이동물·실제 탄은 그룹 밖에 두어 외부 적/벽 정렬을 유지한다. 회피·피격·행동 종료·방/Run/Generation 변경·종결·Close에는 필요한 연출을 정리하고 플레이어를 원래 world 부모로 돌린다. 이미 발사된 탄의 비행은 규칙대로 계속 표시한다.

표시 시간은 Run.Time 기준이다. 로컬 감속이 적용되면 벽시계 재생 시간은 달라지며, 이번 정밀 표본을 실제 입력 지연/실시간 체감 측정으로 사용하지 않는다.

## 실제 Unity 검증

Unity6000.4.7f1 전용 `evidence/CODE-102/ImportProject`와 최신 제품 복제본 `ProductProject`를 사용했다. 공유 Editor/MCP를 조작하지 않았다.

| 검사 | 실제 결과·증거 |
|---|---|
| PNG 원본/Single Sprite importer·크기/피벗/PPU/GUID | **64장 통과·종료0**, [임포트 결과](../../evidence/CODE-102/art-import-result.json)·[로그](../../evidence/CODE-102/unity-art-import.log) |
| 최신 제품 partial/DTO 컴파일·Resources 로드·FullRect | **64개 리소스+설정 검증·종료0**, [preflight 결과](../../evidence/CODE-102/preflight-result.json)·[로그](../../evidence/CODE-102/unity-preflight.log) |
| 실제 Play/표현/입력/정리 | **최종346개 assertion PASS·종료0**, [결과 JSON](../../evidence/CODE-102/play-result.json)·[로그](../../evidence/CODE-102/unity-play.log)·[종료 코드](../../evidence/CODE-102/play-exit.txt) |
| 슬롯 안 FX 실제 가시성 | 수정 전7×7 중0픽셀→수정 후 **49/49픽셀**, 최대 RGB 차이214. [최종 차분](../../evidence/CODE-102/visibility-debug-resend-right-30ms-result.json) |

실제 타이틀 시작/도입 스킵 콜백을 실행했고 Unity 프레임11→21, 첫 방 Run.Time0→0.118829503364395의 **실제 Update 진행**을 확인했다. 그 뒤 정밀 검수는 view.Update를 정지하고 실제 모델 Tick/View.Render·합성 포인터/버튼 콜백을 사용한 fixture다. 모든 게임 저장 경계는 메모리로 대체했고 회사/제품명도 복제본에서만 CODE102Verification으로 분리했다. 게임 저장 파일 접근으로 성공을 만든 것이 아니다. 기록된 읽기33/쓰기2는 메모리 store 호출이다.

검수 범위:1280×720·1600×720, 우향/좌향/지면±45도, 흡수0/50ms, 재발송0/30/60/181ms의 실제 렌더, 슬롯/립 alpha와 emitter 일치, 출처2종·원 적 제거·한 번 알파, 보라/빨강 탄, 버튼 누름/해제/보관·새 입력, 이미 발사한 탄을 유지하는 회피/피격 취소, 방 변경·새 Run/Generation·재시작·실패·Close·마지막 적 실제 킬/Won의 정리다. 실제 마지막 킬 검사에서는 HP1 경계 fixture를 재발송탄의 **실제 Damage/Finished**로 종료했다. 기존 기본 가로2타와 순찰기 돌진 재발송도 Play에서 확인했다.

0.18초 원점 보간은0/30/60/181ms 표본에서 투영 조준 방향으로 뒤로 가지 않고 실제 궤도에 수렴했다. 원래0.06초 값의 역행 가능성은 검토에서 제기한 것이며 수정 전0.06초 움직임 실행 결과로 주장하지 않는다. 월드 가림은 외부에 주입한 불투명 벽의 실제 녹색 픽셀과 native 앞쪽 봉인기의 월드 순서로 검사했다. 모든 실제 환경 소품/벽을 검수한 결과는 아니다.

**일반 게임 카메라/UI 캡처54장 + 별도 진단4장**을 저장했다. 대표: [우향 재발송30ms](../../evidence/CODE-102/resend-30ms-1280-0.png), [20:9 사선](../../evidence/CODE-102/resend-30ms-1600-45.png), [순찰기 출처](../../evidence/CODE-102/patrol-dash-immediate.png), [외부 벽 fixture](../../evidence/CODE-102/normal-depth-wall-occlusion.png), [실제 최종 승리 정리](../../evidence/CODE-102/final-win-cleared-mail.png). 부모가 이 대표 프레임과 원화/임포트를 열어 확인했다. 진단 on/off PNG는 UI 없는 world-only 캡처로 일반 게임 캡처와 구별한다.

## 발견·수정·재검증

1. 최초 Play 검수기는 CPU 비가독 스프라이트에 GetPixel을 호출해 실패했다. 제품 임포트의 isReadable=false는 유지하고 **검수기만 GPU Blit/ReadPixels**로 바꿨다. [최초 실패](../../evidence/CODE-102/play-failure-initial.txt)·[당시 로그](../../evidence/CODE-102/unity-play-initial.log)를 보존했다.
2. 상태값337개가 통과한 뒤 실제 캡처에서 슬롯 효과 가시성이 의심됐다. 동일한 카메라/시각에서 실제 탄 사각형만 양쪽 모두 숨기고 FX on/off의 슬롯7×7 픽셀을 비교해 **0/49·최대 RGB 차이2**를 재현했다. 몸/FX/립이 같은 순서100인데 투명 정렬 중심이 달라 FX가 몸 뒤에 놓였다. [수정 전 소스·로그·PNG·JSON](../../evidence/CODE-102/before-slot-layer-fix/)을 보존했다.
3. 전용 partial에서 SortingGroup으로 내부 순서만 고정하고, 데이터에 `mailFxInternalOffset=1`, `mailLipInternalOffset=2`를 추가했다. 수정 후 같은 표본은49/49·최대214였다. child 순서는 몸100/FX101/립102지만 **유효 월드 순서는 전부100**이다. 외부 벽/적 가림·부모 복원·입력과 탄 수명까지 재검증했다. 상태 플래그 통과만으로 가시성을 통과 처리하지 않았다.

최종 로그에는 Unity Editor Search 시작 인덱싱의 기존 ArgumentOutOfRangeException이 기록되어 있다. 이를 없앴거나 콘솔 오류0이라고 보고하지 않는다. CODE-102 검증은 별도로 끝까지 실행되어346개 통과·종료0 및 실제 캡처/차분을 남겼다.

## 다음 통합과 미검증

최초 인계 때의 다음 작업은6개 호출 병합과 실제1-2 출정 검수였다. 둘 다 아래 후속 단계에서 수행했다. 부분 source/API 인계의 초기 정적 대기 기록보다 이 문서의 최종 실행 결과를 우선 읽는다.

최초346개 검사의 조우 위치/HP·AI 지연/벽은 명시적 fixture였다. 후속 실제1-2 검수는 원래 적 수치·위치·AI와 문을 그대로 사용한다. 실제 사용자 저장·지급·기기 재진입, 물리 모바일 터치, 다른 조준 각도와 모든 환경 가림, 주관적 모션 체감·성능, Android/APK는 여전히 미검증이다. 강제 씬 폐기를 포함한 모든 외부 종료 방식까지 테스트한 것은 아니다.

## AI 작업과 판단

사용자/통합이 새 partial·외부 데이터·별도 ART 임포트와 clone-only 공유 View 패치라는 범위를 정했다. ART-071의 원화 생성은 선행 아트 담당 작업이다. Codex 하위 담당이 신규 코드·데이터·임포터/검수기를 작성했고 부모가 격리 Unity 실행·원본 메타 반영·실제 이미지 검토·픽셀 가시성 문제 재현/수정 조율·최종 대조를 수행했다. 표시 보간0.18초와 내부 그룹 수정은 AI의 구현 판단이며 사용자의 독립적 판단으로 쓰지 않는다. 세부 모델명은 미확인이다. 인계 결과/작업표 최종 수락은 통합 담당에게 요청한다.

예약은 CODE-101 완료 때 기존5를 종료한 뒤 통합 담당이 CODE-102용5를 새로 생성한 상태를 확인했다. 같은 목적의 임시 automation-3은 삭제했고, 현재 대화에 연결된 예약5 한 개의 ACTIVE/5분 저장 상태를 확인했다. 통합 대기 중에는 같은 산출물/검사를 반복하지 않으며 카드 수락·새 배정에 따라 후속을 판단한다.

## 제품 훅 병합 후 실제1-2 검수 · 최신

제품 Main SHA-256 `983d97f9639c335d437466132f1285c21b1c5dc18d4d5831eb55c540f83c5537`을 포함해 최신 제품을 **새 IntegratedProject로 그대로 복제했다. View 패치는 추가 적용하지 않았다.** 초기1070개 입력과 마지막 병행 변경 갱신의 해시를 [integrated 증거](../../evidence/CODE-102/integrated/)에 남겼다. CODE-104/103의 방 등록·전이·환경 변경31개 파일도 복제본에만 마지막으로 갱신한 뒤 재실행했다. 제품의 다른 담당 파일을 변경하지 않았다.

**최종57개 assertion PASS·종료0**, [실행 결과](../../evidence/CODE-102/integrated/integrated-result.json), [로그](../../evidence/CODE-102/integrated/unity-integrated-play.log), [trace](../../evidence/CODE-102/integrated/integrated-trace.txt), [종료 코드](../../evidence/CODE-102/integrated/exit-code.txt)가 근거다. 이전 중간53/57과 반복 실행을 누적 가산하지 않는다. 최초346개 fixture 표현 검사와 이번57개 실제 경로 검사를 구분한다.

- CODE-099에서 **이미 실제1-1을 완료한 검수 프로필**의 growth/context만 정상 file-store Read로 체크섬을 검증해 메모리에 재생했다. 이번에1-1을 새로 완료했다고 쓰지 않는다. 기존 chapter 기록은 해시만 확인하고 새 메모리 chapter store를 사용했다. 선행 완료나 새1-2 성공을 직접 조작하지 않았다.
- 실제 출정 메뉴/요청의 선행 검사를 통과해 `MAIN_1_2 / D66_12_R1`에 진입했다. 프레임12→18·Run.Time0→0.501181341591291의 실제 Update를 확인한 뒤, 실제 StepChapterStage/HitClock·UI 포인터/버튼·이동 입력으로 정밀 검수했다. Run 교체·적 HP/위치/AI 타이머·텔레포트·완료 조건 수정은 없다.
- 실제 자연 보라 탄의 약100ms 접촉 전 흡수,0/50ms 슬롯 표현, 원래 적 기본 타격 승리와 문까지의 이동을 실행했다. R2 진입에서 HP와 같은 출처 한 통을 보존했고, 실제 조준 재발송0/30ms·봉인기 실루엣·HP24 피해1회·명중 즉시 렌더러 제거를 확인했다. 실제 빨간 탄은 같은 입력으로 흡수/취소되지 않았고 수직 회피로 피했다.
- R3의 실제 순찰기/보라 봉인기 혼합과 가드·원래 MaxHealth36/48을 유지해 전투했다. 실제3방 승리/이동 후에도 명시 확인 전 완료 영수증0, 확인 후 **같은 run의 메모리 완료 영수증1회**를 확인했다. 마지막 완료 시 모든 mail FX/실루엣/탄 렌더러/그룹을 정리했다.
- actual R2 슬롯7×7 FX on/off에서49/49픽셀·최대 RGB 차이222를 확인했다. [실제 방 차분](../../evidence/CODE-102/integrated/actual-r2-slot-visibility.json)은 사각 탄 렌더러만 양쪽 모두 잠깐 숨긴 world-only 진단이다. 일반 UI 캡처와 구별한다.

16:9/20:9의 **일반 게임 UI 캡처16장 + world-only 진단2장**을 추가했다. 대표 [실제 보라 탄 흡수](../../evidence/CODE-102/integrated/actual-stage12-r1-absorb0-20x9.png), [R2 이월](../../evidence/CODE-102/integrated/actual-stage12-r2-carry-16x9.png), [실제 재발송/출처](../../evidence/CODE-102/integrated/actual-stage12-r2-resend30-16x9.png), [실제 세 방 완료](../../evidence/CODE-102/integrated/actual-stage12-completed-16x9.png)를 열어 확인했다.

### 이번 회차의 실제 수정1건: 봉인탄 HUD 명칭

초기 실제1-2는53개 동작 검사가 통과했지만 실제 캡처에서 봉인탄을 받았는데 `돌진 한 통 확보/보관`, 대기/경고에서도 돌진 안내가 표시되는 문제를 찾았다. 원인은 기존 FirstRoom 문구를 새 공격 종류에도 공통 적용한 것이다. [수정 전 캡처·소스·53개 결과](../../evidence/CODE-102/integrated/before-projectile-hud-copy/)를 보존했다.

기존 FirstRoom/Main/전투 규칙은 바꾸지 않고 **신규 partial/DTO/표시 JSON**에서만 보라 탄 확보·보관·경고 문구를 추가했다. 저장된 SourceKind가 projectile일 때 적용한다. 실제 발사 전 대기/회수 상태도 등록된 profile의 projectile 종류로 판별하고, 빨간 탄은 기존 profile.warningText를 사용한다. 돌진/펄스/empty/resend와 원래 표시 숨김·입력은 유지한다. 새3개 문구는 `projectileAbsorbedHeld`, `projectileHeld`, `projectileWarning`이다.

재실행에서 실제 경고·흡수 직후·착지 후·R2 이월 HUD4건을 추가 확인하여57개가 통과했다. 이 변경은 적/규칙/씬의 수정이 아니다. 최초 검수기 설치는 file-store envelope 전체를 payload로 잘못 주입해 실패했으며, **검수기만** 정상 Read로 수정했다. [설치 실패 이력](../../evidence/CODE-102/integrated/install-initial/)을 보존했다.

[최종 무결성](../../evidence/CODE-102/integrated/final-integrity.json): 실제 공유 Main과 신규145개 제품 파일 모두 최종 실행 사본과 일치, CODE-101 파일7개·기존 전투/FirstRoom/빨간 탄/Stage12/제품 설정 보존, 원본 검수 파일4개 SHA-256 불변. 검수 중의 게임 저장은 모두 메모리이고 실제 사용자 저장을 읽거나 쓰지 않았다. [실행 스크립트](../../evidence/CODE-102/integrated/Run-Verification.ps1)와 [무결성 재검사](../../evidence/CODE-102/integrated/Audit-Integrity.py)를 제공한다. 이전 clone-only 무결성 스크립트는 **병합 전 Main 기준의 역사적 검사**이며 현재 제품에는 이 integrated 검사를 사용한다.

이번 배정의 제품 표현/실제1-2 검수 산출물이 준비됐으므로 통합 담당에게 CODE-102 최종 수락을 요청한다. 새1-3~1-6 출정과 기기/성능/물리 터치는 이번 검증으로 통과 처리하지 않는다. 추가 미완 배정이 없어 CODE-102용 예약5는 이번 검증 인계 뒤 종료한다.
