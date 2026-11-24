# CODE-102 전용 partial과 View 훅 인계

2026-11-20 KST, 전투 표시 구현 하위 에이전트. [CODE-102](../tasks/CODE-102.md), [ART-071 마지막 인계](ART-071.md)와 manifest를 직접 읽고 작업했다. **현재 상태: 부모의 격리 Unity 컴파일·Play 검증 대기.** 원본 공용 `DeliveryView.cs`는 CODE-099 소유로 유지했다.

## 산출물

- 제품 신규 `Huntbound/Assets/Scripts/Delivery/DeliveryViewMailPresentation.cs` 및 신규 meta.
- [View hook patch](../../evidence/CODE-102/DeliveryView-hook.patch), [격리용 patched main](../../evidence/CODE-102/patched-main.cs.txt), [기준 main 해시](../../evidence/CODE-102/hook-base-sha256.txt).
- 표시 DTO/JSON/ART-071 임포트는 별도 데이터 담당 산출물이다. 본 담당은 기존 partial·규칙·저장·타이틀·GAME/TASKS·공유 에디터·APK를 수정하지 않았다.

## 연결 순서

1. `InitializeMailPresentation()`은 실제 Run을 생성한 뒤 UI를 숨기기 전에 설정/모든 sprite를 미리 읽는다. 누락 자산은 기존 LoadSprite 오류로 드러난다.
2. `BindMailPresentation()`은 Run 생성 직후, FlushInput 시작, Render의 모든 Run 교체 동기화 이후 실행한다. 이전 Run 이벤트는 해제하고 새로운 Run/Generation에 중복 ID·연출 캐시를 초기화한다. `LastLaunch`는 재생하지 않는다.
3. `RenderMailPresentation()`은 기존 Render의 마지막, ChapterStage/기존 body·projectile·환경·HitFeedback·LemMotion/Intro 처리 뒤 실행한다. ART-071 성공 구간을 적용할 때 기존 흡수 spin/lift를 실제 발 root+카메라 billboard로 되돌리고 old absorbMail을 숨긴다.
4. `DisposeMailPresentation()`은 Dispose의 disposed=true 다음에 호출해 이벤트·개별 renderer를 정리한다. 실제 World 객체 정리는 기존 Dispose 흐름을 유지한다.

패치는 작성 당시 최신 CODE-099 ChapterStage 훅을 포함한 main에 적용했다. 통합은 최신 main과 해시/주변 문맥을 다시 비교해 호출만 병합한다. `patched-main.cs.txt`를 제품에 무조건 덮어쓰는 지시는 아니다.

## 표시 계약

- 흡수는 실제 Absorbing/StoredAttack.SourceInstanceId 전환과 AbsorbProgress로 성공 시각을 읽어 F4부터 즉시 시작한다. 실제 탄의 AbsorbOrigin에서 움직이는 머리 슬롯으로 흡입 물체를 보낸다. logical 190ms 창이나 피해/보관/입력 잠금을 바꾸지 않는다.
- 재발송은 `AttackLaunched(IsResend=true)` 수신 시 snapshot을 고정한다. F4/방출/출처 echo를 실제 이벤트0부터 표시한다. 원 적 Transform/생존을 조회하지 않는다. patrol/sealer는 설정의 sourceSilhouetteId 매핑을 따른다.
- 새로운 outgoing은 이벤트 시 슬롯 원점과 실제 지면 궤도 사이의 offset을 저장한다. 설정 transitionSeconds 동안 offset만 줄인다. 탄을 숨기거나 actual XZ·명중·발사 시간을 늦추지 않는다. 실제 탄이 소모되면 그림도 정리한다.
- 조준은 실제 카메라 WorldToScreenPoint 차이로 회전하며 슬롯의 sprite-local 앵커를 발 피벗 기준 flipX로 반전한다. lip/FX/echo는 월드 SpriteRenderer이며 HUD sorting으로 올리지 않는다. 추가 sorting offset 때문에 기존 적/환경이 가려질 위험이 있으면 lip/FX를 보수적으로 숨기고 MailLayerSuppression에 blocker 이름을 남긴다.
- echo는 master sprite와 단계 alpha를 한 번만 적용한다. 설정 scale은 playerScale에 대한 배율이다. FX도 설정 scale×playerScale을 적용한다. 전역 빨간 탄 색을 바꾸지 않고 각 실제 projectile의 absorbable 여부로 표시 색만 선택한다.
- intro/성장 차단/중앙 차단/ChapterStage 비전투·등록 차단/Navigation/모든 terminal은 새 효과를 정리한다. 회피·비치명 피격은 이미 발사된 outgoing의 실제 비행을 유지한다. 방/Run/Generation 변경과 폐기는 중복 이벤트 상태와 outgoing offset을 지운다.

## 검수 계측

공개 읽기 속성: RenderedMailBodyFrame(0부터), RenderedMailAction, RenderedMailSlot, RenderedMailAimDegrees, RenderedMailLaunchId, RenderedMailEchoSource, RenderedMailOutgoingCount, MailPresentationGeneration, MailIntakeVisible, MailEffectVisible, MailEchoVisible, MailLipVisible, MailIntakeWorld, MailEffectWorld, MailLayerSuppression. 실제 renderer를 더 읽을 때 private mailLip/mailFx/mailEcho/mailIntakeObject와 mailOutgoing 사전을 reflection으로 확인할 수 있다. 이 계측은 피해/충돌을 생성하지 않는다.

## 확인 수준과 다음 검증

본 담당은 지침/아트·실제 View 순서·최신 ChapterStage 상태를 정적으로 대조하고 훅 6회(Initialize1/Bind3/Render1/Dispose1) 위치를 검사했다. Unity 실행 성공을 아직 주장하지 않는다. 부모의 별도 최신 제품 사본에서 16:9/20:9, F4 이벤트0, ±45도 투영, 흡입/방출 슬롯 원점, 같은 ID 새 Run, 흡수 후 원 적 퇴장, 혼합 탄 색, 월드 가림, 입력 해제·회피·중간 방 전환·재시작·최종 승리·폐기를 검증해야 한다. 실제 터치/Android/음향은 이 범위에서 미검증이다.

AI 작업은 Codex 도구(모델명 미확인)로 전용 표시 partial·hook patch·API 기록을 작성한 것이다. 사용자의 판단 이유는 추측하지 않았다. 최종 실행 결과와 완료 판정은 부모/통합 인계에 연결한다.

## 컴파일 전 후속 정적 수정

actual DTO의 master1장+phase5개 계약에 맞춰 echo sprites 길이가1이면 master0을 사용하고 alpha만 phase로 선택한다. 이 수정 전 구현은25ms 이후 master 배열 범위를 벗어날 수 있었다. 추가로 수락된 회피/실제 재발송 행동 종료/발사 후 HP감소를 관찰하면 actor body·슬롯 FX·echo 재생을 취소 상태로 고정한다. 이미 발사된 outgoing은 별도 목록으로 계속 표시한다. 실제 Run 동작과 피해는 변경하지 않는다. 이 단계의 수정은 정적 검토 결과이며 재현/재검증 실행 결과는 부모 Play 기록을 따른다. 현재 DTO의 Validate 구현도 다시 직접 읽었다.

## 슬롯 내부 레이어 순서 수정

부모의 실제 Camera.Render 검사에서 release FX on/off의 슬롯7×7 ROI changedPixels=0, maxRGB 차이2였다. 이전 body/FX/lip 모두 sortingOrder100으로 두는 방식은 각 renderer bounds 중심의 거리 정렬에 따라 FX를 몸 뒤로 보낼 수 있었다. 수정 전 증거는 `evidence/CODE-102/before-slot-layer-fix/`에 부모가 보존했다.

승인 후 신규 partial 안에만 SortingGroup을 추가했다. 실제 action 동안 PlayerSprite/body·FX·lip만 그룹에 넣고 그룹의 외부 sortingOrder/layer는 기존 몸 값으로 유지한다. 그룹 위치는 매번 body.bounds.center, 즉 원래 SpriteSortPoint.Center 기준으로 두고 worldPositionStays=true로 자식화를 적용해 몸의 발·회전·배율을 이동시키지 않는다. body의 원래 sortingOrder 값도 유지한다. 내부 FX/lip 순서는 외부 표시 설정 `mailFxInternalOffset`/`mailLipInternalOffset`으로 명시한다. 외부 벽/적·echo·이동 중 intake·실제 탄의 sorting은 승격하지 않는다. Render 시작/차단/Reset/폐기 시 자식들을 world 부모로 worldPositionStays 복원하고 그룹을 비활성화한다.

추가 읽기 계측은 `MailActorGroupingActive`, `MailWorldSortingOrder(SpriteRenderer)`다. raw child sortingOrder와 외부 effective group order를 구분한다. 그룹이 활성화되면 과거 layerSortingOffset 보수 숨김 대신 실제 그룹 world 정렬을 사용한다. 수정 후 ROI·발 위치·외부 가림의 실행 결과는 부모의 후속 Play 기록을 따른다. 이 문서는 실행 전 수정을 통과로 보고하지 않는다.

## 실제1-2 HUD의 탄/돌진 문구 혼동 수정

부모의 실제1-2 통합 검사53개 통과 캡처에서, 봉인탄을 흡수/보관한 상태에도 기존 돌진 문구가 나타나는 표시 문제를 확인했다. 수정 전 근거는 `evidence/CODE-102/before-projectile-hud-copy/`에 부모가 보존했다. 공용 main·FirstRoom 데이터는 변경하지 않고 신규 partial의 최종 표시 단계에 RenderMailHudCopy를 추가했다. 이 호출은 설정/World 유효성 확인 뒤, MailPresentationBlocked 조기 return 앞이다.

StoredAttack.SourceKind가 projectile일 때만 흡수중/보관 문구를 외부 표시 데이터 `projectileAbsorbedHeld`/`projectileHeld`로 고른다. 착지 후 버튼 해제가 필요한 동안은 기존 config.releaseSpecial을 사용한다. 첫 살아 있는 적의 실제 공격 출처가 projectile·absorbable이고 Rest가 아니며 흡수/재발송/후보 준비 상태가 아닐 때만 기존 돌진 경고 문구를 `projectileWarning`으로 바꾼다. empty/resend/dash의 기존 표시·숨김·입력·피해 규칙은 변경하지 않았다. 제품 DTO/JSON의 세 문구 필드는 데이터 담당이 추가한다. 수정 후 실행 결과는 부모의 재검증 기록을 따른다. 이 한 건 후 추가 확장은 하지 않았다.

### 같은 HUD 문제의 최종 보완/소스 동결

실제 R1/R2의 최초 Rest/Attack=null에서도 기존 recoveryText의 돌진 설명이 남는 문제를 부모가 추가 확인했다. 최종 경고 선택은 앞 절의 nonRest 조건을 확장해, 한 통 없음·흡수/재발송/흡수 후보 준비 아님 상태에서 첫 살아 있는 적의 profile을 확인한다. 현재 Attack이 있으면 그 Definition을 사용하고 없으면 profile.pattern의 다음 등록 공격을 조회한다. projectile 역할이면 Rest에서도 보라는 projectileWarning, 빨간 비흡수탄은 기존 profile.warningText를 그대로 쓴다. profile 없는 유형·dash/pulse는 변경하지 않는다. 새 문구는 기존 승인3개를 유지하며 FirstRoom/main 수정은 없다. 이 수정 후 partial 소스를 동결하고 부모의 최종 재검증에 넘겼다.
