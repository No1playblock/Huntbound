# 구형 제품 에셋·연결 코드 정리 — 코딩 인계

2026-11-23 · 요청 상태: 통합 검토 대기. 사용자 직접 요청에 따른 수동 작업이며 통합 창구에 작업 ID·소유 범위 배정을 요청했다. 공통 GAME/TASKS/다른 작업 카드는 수정하지 않았다. 실제 기준은 `D:/StealTheMove/Huntbound`, develop의 기존 미커밋 변경을 포함한 작업 디렉터리다.

사용자 판단: 최신본 대신 쓰이는 이전 그림과 에셋 코드를 제거하라고 요청했다. AI는 참조·manifest·SHA256·GUID를 조사하고 최신 연결로 통일한 뒤 구형 제품 파일을 퇴역시켰다. 대체가 없는 공용 재사용 자산이나 저장 호환 코드를 없애라는 의미로 확대하지 않았다.

## 실제 변경

- `HuntView.cs`: 현재 Delivery 타이틀·탐색·성장·안전영역 호스트만 유지하고 구형 HuntRun 전투 표시와 입력을 제거. 클래스/GUID는 유지했다.
- `Assets/Scenes/Hunt.unity`: 구형 전투 그림 객체와 Media/AudioSource 23 YAML 블록 제거. 현재 Host/UIDocument/Camera/AudioListener와 연결 fileID, 씬 meta 유지.
- 구형 Rules/HuntConfig·HuntRun, HuntCombatMedia, 구형 HuntView partial, Hunt.json, ART-001~003/INT-003, VOICE-001, 옛 HuntExpansion 그림·구형 Editor 검수, 이들과 연결된 옛 Recovery 씬 7개를 제품에서 제거.
- `UiKitV3/Catalog.json`, UX029의 Inventory/Dispatch06/CombatModal11/RunChoice10/Materials03 카탈로그: 현재 공개 ID를 유지하며 최신 Inventory086/Route086/Materials086 패밀리 27행으로 통일. clean panel 별칭13개는 직접 최신 참조로 정규화. 사용하지 않는 별도 윤곽7ID 퇴역.
- `DeliveryUiKit.cs`: contentReplacement 우회 필드/분기를 제거해 Art와 Apply가 같은 최신 자산을 사용. `CompactInventory.uss`, `07-EquipmentComparison.uxml`, `ChapterDispatchUI/Skin.json`의 관련 구형 참조 정리. UXML ID/동작·저장·장비 지급은 유지.
- 중복 UI PNG47장 및 각각의 meta 퇴역. 재료03 UXML/USS/표시코드는 그대로 유지했다.
- 현재 적 모션 카탈로그74클립은 전부 character-v1 최신프레임을 사용한다. 구 로봇 포즈189PNG/meta378파일은 전체Assets exactresource/GUID참조0을 재확인한 뒤 추가 퇴역했다(`motion-retired.json`). 최신156프레임/SharedFX3/현행anchor·잔상은 유지하고 과거 저장·profile매핑용 기본식별그림3개는 보존했다. 렘은 현재94PNG가 모두참조되며 최신승인68개 원본/제품/meta해시가 같아 추가 제거0이다.

최종 파일별 경로·해시는 `evidence/asset-cleanup/final-removal-index.json`, 교정 diff/전후 원본은 `staged/`, `staged-ui/`를 참조한다. 역사적 `legacy-applied.json`의 Fonts.meta 한 행은 현재 공용 폰트 폴더에 복원해 보존한 예외이므로 최종 제거 수는 최종 index를 기준으로 한다.

## 보존 경계

Unity가 읽는 Assets에서 제거했으며 원래 파일과 meta의 바이트는 `evidence/asset-cleanup/retired-product`에 보존했다. 영구 소거는 하지 않았다. AssetSources 제작 원본, 사용자의 실제 저장·CODE117 장비, 다른 대화의 dirty 변경, 현행 원장/중복지급/강화 호환, 공유 Hunt.uss, 공용 Nanum 폰트와 OFL, 삭제 참조가 없는 Recovery 씬 2개, 최신 시안에 재사용 명시된79행은 유지한다. INT090 환경·전투 입력 작업은 수정하지 않았다.

## 검증과 재현

1. 정적 검토: `evidence/asset-cleanup/final-static-review.json/md` — 제거 GUID/resource exact 참조0, 최신 원본/제품 hash·meta와 UXML13개, 현재 host/scene/폰트/호환 코드 보호를 확인했다.
2. 전용 CODE113 Unity6000.4.7f1 복사본에 현재 제품을 동기화하고 compile exit0(`compile.log`). 공유 Unity는 조작하지 않았다.
3. `AssetCleanupPlay.Run` **2008검사 exit0**. 실제 실행 결과·범위는 `evidence/asset-cleanup/play/result.json`, 로그는 `play.log`를 기준으로 한다. 실제1920 Play9컷은 같은 폴더 PNG이며 생성 시안과 구분한다. 전용 메모리 원장과 기존 완료 기록 fixture + 시험장비8개로 탐색했다. 화면 선택·미리보기 뒤 원장5종과 장착 sidecar는 불변이었다. root는 현재 inventory/story/materials/upgrade 및 효과음 dash-captured 원본 PNG를 직접 열었다. 강화 캡처는 시험조끼의 현행 레시피 없음 상태다.
4. 별도 승인 효과음은 `mailbox-sfx-code.md`에 분리했다. 이 효과음의 전투 Play는 구형 Hunt 전투가 아닌 현재 DeliveryView를 실제로 열어 검수했다.

사용자 저장에 접근하지 않았으며 전체 전투 완주·모든 B/C 상태·물리 단말·APK는 이번 재실행 범위가 아니다. 정적 참조 통과가 모든 그림의 시각 합격을 뜻하지 않는다. 최종 HTML에 실제 실행 증거와 한계를 함께 연결한다: `docs/reports/asset-cleanup.html`.

첫 Play는 검수 코드가 상태 필드의 정상적인 assetID 참조를 파일 경로로 오인해344검사 뒤 중단됐다. 제품은 변경하지 않고 검수기를 카탈로그 ID 재귀 해석/순환 검사로 교정한 뒤 위 최종 결과를 얻었다. 첫 실패는 `evidence/asset-cleanup/rejected-first-catalog-probe/`와 같은 이름 log에 보존했다.

UI2008검사 이후 옛 로봇189장만 참조0 삭제했다. 이후 `MotionCleanupVerify.Run`은 현재6종/74클립/256프레임참조/156고유Sprite와meta를 전부 Unity에서 실제로드하고 `MailboxAudioPlay.Run`을 이어 실행했다. 결과는 `motion-import-result.json`/`motion-play.log`와 최신효과음result가 기준이다. UI2008전체를 모션삭제뒤 반복했다고 합산하지 않는다. 동일업무수정24파일의제품/검수clone을 `final-source-protection.json`에서 대조했다.

동시변경 보존: 별도 작성자가 Skin.recordOnlyRewardLabel='완료 기록'을 추가했고,03문서의 materialsTitle/ownedMaterials를 각각 '인벤토리 · 재료'/'보유 재료'로 변경한 상태를 발견했다. root가 쓴 문구가 아니며 작성주체/승인경위를 추정하지 않았다. 레이아웃/자산 참조와 분리해 보존했고,03 최신문구 렌더는 이번 Play 검수로 승계하지 않는다. 원래해시baseline은 그대로 남긴다.

## 통합

새 공유 파일 편집·재임포트 조작 없이 현재 변경을 검토해 작업표의 상태를 반영해 달라. 되돌릴 필요가 있으면 전체 옛 폴더를 일괄 복구하지 말고 최종 index와 현재 참조를 함께 검토한다. 신규 자동화와 APK/배포는 수행하지 않았다.
