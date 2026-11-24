# CODE-066 적 피격 UI 아트 통합

코딩대화 담당. CODE-061 검증본과 UX-022 batch01을 사용해 머리 위 HP 바와 피해 숫자의 실제 제품 UI에 프레임과 피해 판을 연결한다. 기존 보라·빨간 공격 예고, 플레이어 버튼 입력, 적별 HP 비율·피해 숫자 수명·흰색 피격·감속·음향을 유지한다. 해상도에서 작은 피격 판이 예고를 가리면 실제 캡처를 근거로 크기·겹침·채택을 조정한다.

수정 범위는 `DeliveryViewHitFeedback.cs`, `DeliveryHitFeedbackSettings.cs`, `Assets/Resources/Delivery/HitFeedback.json` 및 `.uss`와 신규 `Assets/Resources/Delivery/HitFeedbackArt/`·메타, `docs/handoffs/CODE-066.md`, `evidence/CODE-066/`다. 신규 파일은 Huntbound 아래에 둔다. 기존 스프라이트 메타, 주 전투 모델/뷰, ART-062 모션 설정, 보상·3방 세션·타이틀은 수정하지 않는다.

격리 Unity 검수에서 16:9·20:9, 잡몹/보스/다중 적, 미스, 가드, 실제 HP 및 막타 숫자, 시각 경고 가독성과 레이어 입력 비차단을 확인한다. 공유 에디터·APK는 범위 밖이다. 회귀와 미검증 상태를 인계한다.
