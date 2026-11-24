# CODE-078 첫 배달 최종 결합판 검증 인계

- 작성: 코딩대화 Codex, 2026-11-20. 요청 상태: **통합 대기**.
- 기준: `D:/StealTheMove`, `develop`, HEAD `587bd3eccf48a95ee826664cc9880160c06860ba`와 기존 미커밋 제품 상태. CODE-073 성장 연결·CODE-076 패널·CODE-077 최신 ROI 수정이 들어간 681개 제품 파일을 고정했다.
- 결과: 격리 Unity 6000.4.7f1에서 성장 흐름 **204단언**, 타이틀/창고/격자/중앙 회귀 **305단언**, 별도 프로세스 저장 재조회 통과. 세 프로세스 종료 코드 모두 0. 캡처 36장. 원본 및 복제본의 기존 제품 파일 681개 해시 변화 없음.
- 제품 구현·아트·설정 변경 없음. 소유 범위인 `evidence/CODE-078/`와 이 인계서만 작성했다. APK·공유 에디터·실사용 프로필·예약 설정을 사용하거나 변경하지 않았다.

## 기준 파일과 최신 ROI 확인

- 시작 스냅샷: `evidence/CODE-078/source/current-hashes.json`. 기존 Git 상태는 같은 `source/git-status.txt`에 보존했다.
- CODE-076 채택 USS 3개는 `evidence/CODE-076/verified-product-hashes.csv`와 모두 일치한다.
- CODE-077의 `after-owned-hashes.json` 70개 중 68개 일치. 이후 수정된 아래 2개는 오래된 목록과 달라서 **CODE-077 최신 검증 복제의 실제 파일과 직접 대조했으며 모두 일치**한다. 근거: `source/code077-hash-comparison.json`, `source/code077-latest-roi.json`.
  - `Assets/Scripts/Delivery/DeliveryViewLemMotion.cs`: `df85fecf25fa6b4469bdb230534d256d3f8d2f635f400538d549bae6a009ebe6`
  - `Assets/Resources/Delivery/LemMotion.json`: `35704857110355c80c20b3218ba9c62fc414424098d0f2227b0cb370c3c695eb`
- 현재 ROI는 두 타격 각각 `(463,385)–(540,482)`, `(445,432)–(535,522)`의 작은 영역이다. 가림 판정에 이 영역의 월드 bounds를 사용한다. 최신 CODE-077 `result.json`·`runtime-trace.txt`·종료 0을 읽었으며, 본 작업에서는 해당 담당의 접촉/가림 fixture 전체를 다시 실행한 것으로 집계하지 않았다. 인계 작성 시 `docs/handoffs/CODE-077.md`는 아직 없었다.

## 직접 실행과 결과

| 검증 | 실제 결과 | 근거 |
|---|---|---|
| 첫 배달 3방→완료→정산 | 원래 적 수치로 전투/문 이동. 소인봉 1개·부품 4개, 자동 장착 없음 | `product.log`, `product/result.json` |
| 인벤토리→장착→정비 확인/확정 | 명시 입력으로 장착 1회, 손 +0→+1·부품 4→1·보너스 +3. 완료된 기존 출정은 피해12 유지 | 같은 로그, `product/maintenance-*.png` |
| 다음 출정 3방 | 새 출정 실제 기본 HP 피해15 관찰. 방 이동 후 중첩18 없음. 가드 피해12·재발송 설정24 유지 | `product.log`, 실제 첫 방 HP12 이벤트 2건·HP15 이벤트 1건 |
| 강화 전후 자연 흡수·재발송 | 아래 실제 피해 표 참고. 착지까지 누른 상태는 보관, 놓고 새 입력에서만 재발송 | `product/resend-proof.json`, 흡수/재발송 캡처 |
| 반복 완료 | 추가 장비0·부품0. 장비1·부품1·손+1 보존, 이전 창고/배지 저장 스냅샷 불변 | `product.log` |
| 프로세스 종료 후 저장 재조회 | 별도 Unity 프로세스에서 장비1·부품1·손+1·완료 출정2·정비 거래1. 조회 전후 저장 파일 내용 동일 | `readback.log`, `product/readback.json` |
| 타이틀/중앙/배지 모달 | 1280×720 및 1600×720에서 잠김/해금·버튼 범위·한글 높이·포커스 복귀·입력 차단 통과 | `title.log`, `title/*.json`, `title/*.png` |
| 기존 창고·격자·중앙 진입 | `warehouseMainStart`, `warehouseStart`, `centralEntryStart`가 각 지역/출정을 열고 첫 배달과 구분됨 | `title.log` |

### 실제 재발송 피해

동일한 원래 첫 방 회수 순찰기(HP48·가드12)에서 각각 두 번의 자연 지정 돌진을 기다렸다. HP·위치·AI 타이머 fixture는 쓰지 않았다.

| 출정 | 기본 HP 피해 | 첫 재발송 | 다음 재발송 | HP 피해 표시/피드백 |
|---|---:|---|---|---|
| 강화 전 | 12 | 가드12→0, HP48 유지 | HP48→24, 실제24 | 숫자24 하나·흰 점멸 하나·음향 요청 +1 |
| 강화 후 | 15 | 가드12→0, HP48 유지 | HP48→24, 실제24 | 숫자24 하나·흰 점멸 하나·음향 요청 +1 |

첫 가드 전용 재발송은 양쪽 모두 HP 숫자0·음향 요청0이었다. 재발송 중 기본 공격 전용 소인봉 foreground가 숨겨지는 것도 확인했다. UI 숫자는 실제 `DeliveryDamageHit` HP 차이와 대조했다. `actualGuard12` 보고 필드는 기존 검증기의 매 스텝 관찰 누적값이므로 고유 명중 횟수로 해석하지 않는다.

직접 열어 본 대표 캡처: `product/base-absorb-16x9.png`, `product/base-resend24-20x9.png`, `product/upgraded-room1-16x9.png`, `product/maintenance-success-20x9.png`, `title/central-ready-20x9.png`. 흡수 착지 안내, HP24/48·가드0·피해24·흰 실루엣, 정비 영수증, 중앙 출정 버튼을 확인했다. 전체 PNG 36장을 모두 개별 육안 검수한 것으로 주장하지 않는다.

## 재현과 테스트 조건

- 전용 복제: `evidence/CODE-078/Huntbound`. 검증기 `Code078ProductPlay.cs`, `Code078TitlePlay.cs`, `Code078PanelMetrics.cs`는 evidence 원본과 복제의 `Assets/Editor/`에만 있다. 제품의 기존 C#·데이터·자산은 그대로다.
- `run-check.ps1 -Method Code078ProductPlay.Run -Name product`, 이후 `-Method Code078TitlePlay.Run -Name title`, 이후 `run-readback.ps1` 순서로 실행했다. 각 스크립트는 실제 Unity Editor 실행 여부를 확인하고 전용 프로필/출력 경로를 사용한다. 재현 시 기존 증거 보존을 위해 새 출력 이름을 쓰고 readback 대상도 맞춘다.
- 첫 배달은 실제 UI callback과 `StepBakeryTutorial`을 통한 결정적 모델 시간 입력이다. 특수는 실제 버튼에 보낸 pooled PointerDown/Up 이벤트다. 전용 성장/중앙/기존 저장을 설치했다. 실제 손 터치/실시간 플레이는 아니다.
- 타이틀 회귀는 별도 전용 저장에서 **본선 완료를 모델 API로 설정하는 fixture**로 격자·중앙을 해금했다. 창고 본선 전체를 새로 완주해 해금한 결과가 아니다. 진입/모달 회귀 범위이며 창고·중앙 전체 완주 회귀를 주장하지 않는다.
- 최종 해시/종료 코드/단언/표본 요약: `evidence/CODE-078/verification-summary.json`; 재확인 스크립트 `verify.py`.

## 한계·다음 우선순위

- Android 물리 터치·기기 화면·실제 음향 청취·APK는 미검증. 음향은 API 요청과 해당 출력 상태를 확인했으며 청감 판정이 아니다.
- Unity 시작 시 `UnityEditor.Search.SearchDatabase.EnumerateAll`의 `ArgumentOutOfRangeException`이 로그에 있다. 플레이 단언 실패 없이 종료0이지만 콘솔 오류0으로 보고하지 않는다. 제품 런타임 원인으로 확인된 오류는 아니다.
- CODE-077 최종 인계/채택 해시 목록이 나오면 위 ROI 해시와 대조해 통합 기록을 마무리하는 것이 다음 우선순위다. 본 검증 이후 제품 파일이 바뀌면 이 결과의 기준 스냅샷과 구분한다.
- 통합 담당에게 CODE-078 **통합 대기** 전환과 완료 판정을 요청한다. GAME/TASKS/다른 카드 수정 제안은 최신 CODE-077 해시 연결 및 이 검증 근거 연결뿐이며 직접 수정하지 않았다.

## AI 작업과 사용자 판단

- 사용자/통합 지시: 제품 읽기 전용, 최신 결합판의 성장·재발송·기존 진입 검증, APK 제외.
- AI 수행: 기존 CODE-073/076 검증기를 현재 스냅샷의 격리 복제에 맞추고, 자연 흡수 후 실제 HP 재발송 표본을 보완했다. PowerShell·Python·Unity batch Play와 이미지 열기로 실행/판정했으며, 제품 수정이나 사용자 청감·물리 조작 결과를 추정하지 않았다.
- 검증기 보완과 테스트 조건 선택은 AI 판단이다. 사용자가 결과를 직접 승인하거나 관찰한 것으로 기록하지 않는다. 새 기능/밸런스/아트 결정은 하지 않았다.
