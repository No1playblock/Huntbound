# CODE-091 회수봉 표시·아이콘 연결 인계

- 작성: 코딩대화 Codex, 2026-11-20 KST. 기준: `D:/StealTheMove`, develop/587bd3e 위 기존 작업본. 요청 상태: **통합 대기**.
- 실제 첫 배달 정산·인벤토리·정비에서 **회수봉** 이름과 ART-069 v2 아이콘을 사용하도록 제품 표현을 연결했다. 표시 데이터/스타일 기존2개 수정, PNG/meta 신규2개 추가뿐이다.
- 격리 Unity6000.4.7f1: 새 실제 거래/표현 **256단언**, 과거 실제 저장/표현 **32단언**, 합계 **288PASS·30PNG**. 별도 프로세스 새 거래 저장 재조회도 통과. 세 실행 종료0.
- 기존 논리 품목/claim/recipe/승인·원장/설정·구 소인봉 PNG/meta·전투 View/FirstRoom/씬·제품 해금은 수정하지 않았다. GAME/TASKS/타 카드·공유 에디터·APK·예약도 변경하지 않았다.

## 변경 파일과 표현 매핑

| 실제 파일 | 변경 |
|---|---|
| `Huntbound/Assets/Resources/Delivery/GrowthUI/GrowthText.json` | `maintenance`: 첫 회수봉 정비, `postmark`: 회수봉, `needEquip`: 회수봉 장착 안내. 기존 key와 나머지 문자열은 유지 |
| `Huntbound/Assets/Resources/Delivery/GrowthUI/GrowthStyles.uss` | 기존 `.growth-postmark`의 background-image만 새 파일로 연결. 크기/레이아웃/버튼/패널 슬라이스는 그대로 |
| 같은 `Art/equipment-retrieval-pole.png` 및 `.meta` | ART-069의 `export/equipment-retrieval-pole-v2.png`를 바이트 동일 복사하고 새 GUID로 임포트 |

- PNG SHA256: `0ba2f89b20cb3125dc1485519fe21f2d72230ebec0e7efcf8c7680f2146de5c8`. 256×256 RGBA, sRGB/Bilinear/Clamp/mipmap 없음/NPOT0/알파 투명 처리다.
- 슬롯 스타일은 기존86×86px를 유지했다. 실제 캡처 시 모든 회수봉 요소의 너비/높이48px 이상을 검사했다. 정산·목록·상세·정비가 동일한 v2 그림을 사용하며 이름을 병기한다. 32px 단독 식별을 보장하는 변경은 아니다.
- 원래 `Art/item-postmark-standard.png`와 해당 meta는 시작 SHA256 그대로 보존했다. 역사적 소인봉 아트를 덮어쓰지 않았다. 과거 저장을 현재 UI로 열 때는 현재 회수봉 표현을 사용하며, 과거 저장 데이터/원본 그림을 변환한 것이 아니다.
- `DeliveryGrowthScreen.cs` 변경은 필요하지 않았다. 기존 `postmark` 문구 key와 `growth-postmark` class는 호환용 기술 이름으로 유지했다. 전체 저장/코드 ID 치환을 하지 않았다.

## 실제 검증

| 검증 | 직접 관찰/판정 | 근거 |
|---|---|---|
| 새 첫 배달3방→정산→장착→정비→다음 출정3방 | 실제 장비1/부품4, 손+0→+1·부품4→1, 다음 출정 실제 기본 HP 피해12→15, 반복 지급0 유지 | `evidence/CODE-091/product.log`, `product/result.json` |
| 실제 UI의 표시/그림 | 해당 성장 화면의 `소인봉` 문자열0, 회수봉 라벨 존재, 실제 background texture가 `equipment-retrieval-pole`, 요소48px 이상 | `Code091VisualCheck.cs`, 위 로그 |
| 1280×720 / 1600×720 | 새 정산·인벤토리·정비/확정/성공 캡처. 기존 레이아웃과 거래 흐름 유지 | `product/*.png` 총24장 |
| CODE-073의 실제 과거 저장 | 원본을 새 전용 파일에 복사해 구 확정 영수증·인벤토리·정비를 두 화면비로 열었음. 논리ID `REM_POSTMARK_STANDARD`, 부품1, 손+1 유지 | `historical.log`, `historical/result.txt`, PNG6장 |
| 과거 원본/사본 불변 | 모든 UI 왕복 뒤 두 저장 파일 내용 불변 및 동일 SHA256 | `historical.log`, `verification-summary.json` |
| 별도 프로세스 저장 재조회 | 새 검증 저장의 장비1·부품1·손+1·완료 출정2·정비 거래1, 읽기 전후 파일 동일 | `readback.log`, `product/readback.json` |

과거 저장 출처는 `evidence/CODE-073/play-v1/result.json`이 가리키는 실제 `growth.json`이다. 원본을 변경하지 않았고 새 사본은 `evidence/CODE-091/historical/historical-growth.json`이다. 두 파일의 최종 SHA256은 `42c1ccc9330aee5e36606d71e5cf4af6376b71d37dc58400b4cff04c09b36b1a`로 같다. 과거 UI 조회/탐색은 지급/장착/정비를 새로 실행한 것이 아니다.

신규 거래는 현재 실제 타이틀 첫 배달에서 시작했으며 적 HP/위치/AI 타이머 fixture 없이 모델 시간/합성 UI 입력으로 실행했다. 별도 과거 저장 검수는 빈 씬의 실제 `DeliveryGrowthScreen`에 복사 원장을 주입했다. 실제 사용자 프로필/파일을 사용하지 않았다.

직접 열어 본 대표 이미지:

- `product/inventory-equipped-16x9.png`: 동일 회수봉 그림 두 곳과 손 장착 상태.
- `product/first-settlement-16x9.png`: 회수봉×1·부품+4 확정 표시.
- `product/maintenance-preview-20x9.png`: 첫 회수봉 정비·기본 피해12→15.
- `historical/historical-maintenance-16x9.png`: 구 저장의 회수봉 표시·손+1·부품1·가드12/재발송24 유지.

v2의 긴 봉·열린 갈고리 방향이 어두운 패널에서 읽힘을 AI가 표본 관찰했다. 사용자 식별 과제/미적 승인을 대신하지 않는다. 나머지 캡처를 모두 개별 육안 검수했다고 하지 않는다.

## CODE-087 / 후속 표현 참조

- 논리 저장 품목: **`REM_POSTMARK_STANDARD` 유지**.
- UI 표시명: **회수봉**.
- Texture2D Resources 참조: **`Delivery/GrowthUI/Art/equipment-retrieval-pole`**.
- 기존 기록/그림의 역사적 Resources 참조: `Delivery/GrowthUI/Art/item-postmark-standard` 유지.
- 새 모듈의 표현 카탈로그에는 예를 들어 `retrieval-pole` 같은 **표현용 key**를 위 Resources 경로에 매핑할 수 있다. 그 key를 새 저장 품목 ID로 사용하지 않는다. 실제 받은 instance/slot·보유/지급 수량은 기존 주입 계약에서 공급한다.

CODE-087 `Skin.json`/주입 화면은 이 카드 소유 범위 밖이므로 직접 수정하지 않았다. 후속 소유자가 위 참조를 등록하면 된다. 새 방어구/장신구·희귀도·등급·소인 합금 비용이나 지급은 만들지 않았다.

## 재현·스냅샷·통합 담당에게

- `evidence/CODE-091/run-check.ps1 -Method Code091ProductPlay.Run -Name <새 출력>`: 새 거래 검증.
- 같은 실행기로 `-Method Code091LegacyPlay.Run`: 과거 실제 파일 사본 표시 검증. 기존 결과 보존을 위해 새 출력 이름을 쓴다.
- `run-readback.ps1`: 현재 product 저장의 별도 프로세스 재조회. 다른 출력으로 재현하면 명시 경로도 맞춘다. 공유 에디터를 제어하지 않고 CODE-091 복제 프로젝트 중복 실행만 차단한다.
- 변경 전 표현 파일은 `before/`, 시작 해시는 `source/start-hashes.json`. `verify.py`/`verification-summary.json`에 문자열 변경 key3개·USS 단일 참조 차이·신규 아이콘 해시·소유4개 파일의 원본/검증 복제 일치·구 원장/코드/그림 보존을 남겼다.
- 검증 중 C 도전 Editor 검수 파일3개가 별도 작업으로 바뀐 차이를 기록했다. 이를 수정/되돌리지 않았고 최신 공용 전체 결합판 검증이라고 확대하지 않는다.
- 통합 담당에게 제품 표현 변경 인수와 CODE-091 완료 조건 판정을 요청한다. GAME/TASKS 변경 제안은 기본 무기 현재 UI의 회수봉 표시/아이콘 연결과 기존 논리ID 보존 근거 연결뿐이며 직접 수정하지 않았다.

기존 Unity SearchDatabase 시작 예외가 로그에 있으므로 콘솔 오류0으로 보고하지 않는다. Android 텍스처 압축/물리 터치·실제 음향 청취·실사용 프로필·APK는 미검증이다. 전투 무기 원화/판정/버튼 이름은 CODE-089 담당 범위이며 이 작업이 완료했다고 보고하지 않는다.

## AI 작업과 판단

사용자/통합은 ART-069 v2 사용과 기존 거래/기록 보존을 지시했다. AI는 C# writer 수정 없이 표현 파일2개와 신규 PNG/meta로 연결하고, 기존86px 크기를 유지해 레이아웃 영향을 줄였다. 실제 새 거래와 과거 실제 파일 사본을 구분해 검증했다. 후보 아이콘의 개별 미감 승인이나 사용자 판단 이유를 추정하지 않았다. 실제 이미지 생성은 ART-069의 작업이며 이 작업은 임포트/표현 연결이다.
