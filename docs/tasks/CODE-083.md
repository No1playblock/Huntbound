# CODE-083 1등급 C 연속전 시제품

전투시스템 담당. DES-065의 정예 순찰기→감독기 두 라운드 연속전을 독립 C#으로 검증한다. 같은 전장 안에서 실제 전투 결과를 읽어 다음 라운드로 이동하고 HP·보관 공격은 이어가며 진행 중인 입력/동작만 정리한다. 최종 유효 결과 뒤 한 번만 명시 완료할 수 있다. 타이머·수치·보상은 개발 검증 데이터에 둔다. 제품의 전투 규칙은 기존 Run 모델을 재사용한다.

소유 범위는 신규 `Huntbound/Assets/Scripts/Delivery/SealChallenge/`, 신규 `Huntbound/Assets/Editor/Delivery/DeliverySealChallengeVerify.cs`와 메타, `evidence/CODE-083/`, `docs/handoffs/CODE-083.md`다. CODE-082 및 CODE-081·080, 기존 창고/중앙 데이터, 공용 씬·타이틀·성장 원장은 수정하지 않는다. 제품 보상·해금과 UI는 별도 통합이다. 패배 후 새 출정 초기화, 중간 라운드 지급 자격 없음, 제압·생존·토큰 일치/중복 거절을 격리 환경에서 검증한다. 공유 에디터·APK는 범위 밖이다.
