# 기본 공격 전방180도 적용 — 코딩 인계

2026-11-23 · 통합 검토 대기. 사용자 전투 창구의 확정 지시: 두 기본 공격 모두180도(좌우90도 경계 포함), range1.5 유지. 실제 기준 `D:/StealTheMove/Huntbound`, develop의 기존 dirty 작업 디렉터리. 공용 GAME/TASKS/타 카드는 수정하지 않았으며 통합에 작업 범위와 결과 검토를 요청했다.

## 사용자 판단과 원인

사용자는 사선 시점에서 위쪽 적이 맞아 보이는데 빗나간다고 지적하고, 넓게 휘두르는 회수봉에 맞춰 공격 각도를 거의180도로 넓히라고 선택했다. 전투 창구가180도 경계를 확정해 전달했다. AI는 전체 설정/덮어쓰기와 actual Run 판정을 조사했다. 기존값120도는 전방±60도만 포함해 ±89/90도 적은 두 타격 모두 빗나가는 동작을 수정 전 Play에서 재현했다. 지면 각도와 화면 위쪽을 같다고 추정하지 않고 실제60도 카메라의 발점 투영을 기록했다.

## 실제 제품 변경

1. `Huntbound/Assets/Resources/Delivery/FirstRoom.json`: `arcDegrees`120→180 **한 값**만 수정. range1.5와 다른 필드 deep-equal, 원래 meta 동일. `DeliveryRun.cs`와 판정/피해/몸집/자동조준/히트창/모션 코드는 수정하지 않았다. 두 타격 모두 기존 ResolveBasicImpact→InAttackSector를 사용한다.
2. 필요한 저장 호환: `RecoveryExpedition/Product/RecoveryProductContent.cs`, `RecoveryProductSettlement.cs`, `Resources/Delivery/RecoveryExpedition/Product/ContentBase-arc120.json` 및 새 meta. B ExecutionHash가 FirstRoom 원문을 포함해 각도만 바꿔도 기존 Exploring/Eligible 기록의 엄격 검증이 실패하는 경계를 발견했다. 정확한120 원문을 바이트 그대로 보존하고 v1/v2의 과거 정의를 정직하게 재구성한다. 최신/기존legacy 실패 후에도 원래 strict ctor/Snapshot을 통과하고 미해결 기록이 있는 후보만 선택한다. 원본 stamp/hash·토큰·저장·정산 계약을 재작성하지 않는다. 기존 terminal-only 예외는 그대로이며 새 Start는 항상 Bind(Load())로 최신180도를 사용한다.

현재 balance JSON180과 historical120은 역할이 다르다. 이전 B 조회용 원문은 새로운 전투의 사거리·각도 덮어쓰기가 아니다. 기본 설정과 과거 원문을 같은 hash로 위장하지 않았다. 사용자 저장 전체 삭제·초기화·임의성공·중복지급은 수행하지 않았다.

## 실제 검증

- **수정 전 Play465검사 exit0**: 실제120도 설정의 기존 포함/제외 동작. 성공 기능 변경이 아니라 이전 동작 비교 근거다. `evidence/basic-arc-180/before/result.json`, `before.log`,1920 PNG6장.
- **수정 후 Play467검사 exit0**: 두 타격×좌우 바라보기의 실제48개 피해 경계 행.0/±60/±89/정확±90 포함,±91/후방180 제외. 사거리1.5 포함/1.501 제외. HP와 DamageHits는 타격당 대상1회, 기존 ContactHits는2타만 생성되는 계약 유지. 앞쪽 위/아래/정면 복수 적 동시 명중, 뒤쪽 제외, 기존 콤보 입력창/명중 전 회피취소를 검사했다. 실제 rendering camera transform60도와 각 적의 월드좌표/화면발점/dot/HP/hit 기록을 저장했다. `play/result.json`, `play.log`, PNG/JSON6쌍. root가 오른쪽1타 전후와 왼쪽2타 원본 이미지를 직접 열었다.
- B는 UI와 구분한 **Editor 모델/원장 실행**이다. 이전120도 v1/v2에서 실제 Exploring/Eligible/Completed6개 컨테이너를 생성해39검사 통과(`b-compat/before-result.json`), 새180도 제품에서35검사 통과(`after-result.json`). 읽기 원문0변경/0쓰기, 원래run의 명시적 포기·정산, 같은 승인 재처리와 영수증 재조회 추가지급0, 새 actual Battle180도, 알수없는 hash는 엄격 거부를 확인했다. 기존 실제 사용자 저장을 읽거나 고치지 않았다.
- 흡수/재발송은 별도 실제 Play **84검사 exit0**. 성공·실발사1회/실패·연타·재연결·재시작/퇴역Run 중복0, 메모리 원장5종 불변. `absorb-resend-result.json`, `absorb-resend-regression.log`. 음향 청취 증거로 확대하지 않는다.
- 정적 사용경로5검사와 호환15검사 실패0. `usage-audit.json/md`, `compat-static-review.json/md`. Tutorial/warehouse/Main/redelivery/B/C의 공통 설정 복제 경로를 기록했다. 현재 제품 코드의 arc/range 할당 override0이며 장비는 HP/basic/guard/resend만 바꾼다. 현재모델 source hash와 before-source 동일,4개 변경 source 및 meta가 실제 검수 clone과 동일함은 `source-protection.json`에 기록했다.

## 환경·범위·한계

Unity6000.4.7f1 전용 CODE113 복사본,1920×1080, 통제된 높은HP/가드0/적 NextEvent100 fixture와 메모리 원장. 높은HP·정지는 검수 전용이며 제품 수치 변경이 아니다. 공유 Unity를 조작하지 않았고 APK/배포/자동화 없음. 자연 전체 전투·물리 터치/Android·실사용자 저장·스피커 청취는 미검증이다. 기존 수치의 부동소수점 Epsilon도 변경하지 않았다.

후속 실루엣0.9초와 고정위치/독립수명은 변경하지 않았다. B 검증 hash에 영향을 주는 새 기본 파일 변경 시 historical 정의·pending 경계를 함께 검토해야 한다. 추가 기능 확대는 하지 않았다.

사용자 결과 보고서: `docs/reports/basic-arc-180.html`. 통합 담당이 변경·실측·한계를 검토하고 작업 ID/작업표 상태를 반영해 달라.
