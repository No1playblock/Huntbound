# INT-041 아트 조사·첫 대체 후보

## 결과

- 2026-11-18 KST, 아트제작 Codex. `D:/StealTheMove`, `develop` / `587bd3e` 위 기존 작업을 보존했다. [INT-041 카드](../tasks/INT-041.md) 범위에서 신규 **바퀴형 우편 회수 순찰기 대기 그림 1건**을 생성했다. 상태는 **통합 대기·외형 후보**다.
- 변경 범위는 `AssetSources/Art/INT-041/`와 이 인계서다. Unity 공용 에셋·씬·설정·메타·다른 담당 문서는 수정하거나 삭제하지 않았다. 예약 도구를 조작하지 않았고 자동화를 재개하지 않았다.
- 역할·RPG 아트 지침과 AI_VERIFICATION_GUIDE를 읽고 `create-game-assets`·`imagegen`을 적용했다. 사용 도구는 built-in `image_gen`, `view_image`, PowerShell/rg, Pillow이며 생성 모델 세부 버전은 미확인이다.

## 확인한 노출 경로와 보존 대상

| 리소스 / 실제 파일 | 확인한 참조·내용 | 현재 판단과 통합 조치 |
| --- | --- | --- |
| `HuntExpansion/Art/SignalRoom/patrol` / `Huntbound/Assets/Resources/HuntExpansion/Art/SignalRoom/patrol.png` | FirstRoom.json의 `enemySprite` → DeliveryView.Initialize의 LoadSprite → BuildWorld의 Recovery patrol. PNG를 열어 신호등 머리의 긴 인간형 제복을 확인했다. | 첫 방에 직접 연결된 이전 세계관 임시 아트. 신규 후보 교체 우선순위1. 동일 리소스를 `Assets/Data/Hunt.json`의 신호실 순찰원도 참조하므로 기존 PNG·meta를 덮어쓰거나 삭제하지 않는다. |
| `HuntTitle/Platform` / `Huntbound/Assets/Resources/HuntTitle/Platform.png` | PNG를 열어 윤 CCTV 머리·리아 마이크 머리·열차와 승강장을 확인. 구 Hunt.json `titleScreen.backdrop`에서 참조한다. 조사 시작 시 HuntView.BuildTitle도 이 설정을 로드했다. | 조사 도중 코딩 담당 수정으로 현재 HuntView.Start/BuildTitle은 DeliveryConfig의 제목과 시작 버튼을 사용하며 배경 Texture 로드가 사라졌다. **현재 파일의 정적 참조 제거를 확인한 것이며 실제 타이틀 캡처 검수는 미실행**이다. 배경 파일이 남아 있다는 사실과 화면 노출은 구분한다. |
| `Assets/Art/ART-036/yun-idle.png` | Hunt.unity의 HuntCombatMedia.playerIdle GUID `f193578a847f15706300ae1f3bd3acc2`. CharacterPortrait(false) → HuntViewInventory.cs의 이전 장비 화면 초상 경로. | 현재 수정된 HuntView.Start는 oldMedia를 비활성화하고 이전 인벤토리 진입 대신 첫 배달을 연다. 씬 직렬화 참조는 남아 있다. 실제 노출 여부·컴포넌트 정리는 코딩/통합 검수 대상이다. |
| `Assets/Art/ART-036/ria-pulse-01.png` | Hunt.unity의 companionAppear GUID `208ad3a8ef9b57bee5b487bcb66d6b4b`. CharacterPortrait(true)가 이전 장비 화면에 사용한다. | 윤 초상과 같은 보존·분리 대상. 미참조를 확정하기 전에 삭제하지 않는다. |
| `Assets/Art/ART-002/Arena/arena-day-v1.png`, `Assets/Scenes/Disc.png` | Hunt.unity의 구 SpriteRenderer GUID를 meta에서 역추적했다. | 첫 배달의 바닥·위험선·그림자는 DeliveryView가 흰 Texture2D로 별도 생성한다. 구 씬의 범용 바닥/원판까지 폐역 인물로 분류해 일괄 삭제할 근거가 없다. |
| `Resources/HuntCombo/`, `Assets/Art/ART-036/`, `Resources/HuntExpansion/Art/InventoryGear/Yun/`, `.../Ria/` | 이전 콤보·펄스·장비 이미지 파일이 남아 있다. | 폴더 존재만으로 첫 방 노출을 단정하지 않는다. 첫 방 기본 공격과 공중제비는 Delivery/Art의 렘 ART-047/048 경로다. 구 컴포넌트 제거와 최종 dependency 확인은 통합 소유다. |

참조 근거 파일은 `Huntbound/Assets/Scripts/Delivery/DeliveryView.cs`, `Resources/Delivery/FirstRoom.json`, `Scripts/HuntView.cs`, `Scripts/HuntViewInventory.cs`, `Scripts/Presentation/HuntCombatMedia.cs`, `Scenes/Hunt.unity`, `Data/Hunt.json`이다. 동시 코딩 변경을 재읽어 위 표에 반영했으며 전체 Unity 의존성이 사라졌다는 검증은 하지 않았다.

## 실제 생성 산출물

| 경로 | 용도 |
| --- | --- |
| [신규 순찰기 PNG](../../AssetSources/Art/INT-041/recovery-patrol-idle-candidate.png) | 640×640 RGBA, 오른쪽 전면3/4, 단일 대기 그림 |
| [manifest](../../AssetSources/Art/INT-041/manifest.json) · [validation](../../AssetSources/Art/INT-041/validation.json) | 피벗·권장 연결 경로·모드/알파·SHA-256·보존 원본 기록 |
| [기존/후보/렘 비교](../../AssetSources/Art/INT-041/previews/legacy-candidate-lem.png) | 같은 캔버스 배율, 밝고 어두운 배경 비교. 게임 캡처 아님 |
| [축소 가독성](../../AssetSources/Art/INT-041/previews/size-readability.png) | 캔버스128/192/256px, 본체 약78/116/155px 비교 |
| [생성 요청·출처](../../AssetSources/Art/INT-041/sources/generation-prompt.md) · [정규화 스크립트](../../AssetSources/Art/INT-041/sources/package_candidate.py) | 실제 생성 원본 보존 및 재현 방법 |

후보 선택은 AI 제안이다. 렘과 같은 따뜻한 페인터리 선화·황동/도장 금속 재질을 사용하고, 봉투 표식·회수 자루·낮은 범퍼·바퀴로 우편 회수와 직선 돌진 역할을 읽히게 했다. 렘의 붉은 우체통 머리와 구 순찰원의 신호등 머리·긴 인간 체형을 반복하지 않았다. 스토리·적 명칭·수치·새 공격은 변경하지 않았다. 경광등은 장식이며 실제 흡수 가능 신호는 기존 UI/전투 이벤트가 소유한다.

## 연결 제안 — 통합 담당 소유

1. 후보 채택 시 새 `Huntbound/Assets/Resources/Delivery/Art/recovery-patrol-idle.png`로 임포트하고 FirstRoom.json의 `enemySprite`만 `Delivery/Art/recovery-patrol-idle`로 변경한다. 기존 SignalRoom/patrol과 meta는 유지한다. 기존 첫 방의 다른 참조를 깨지 않는 별도 리소스 경로다.
2. Texture Type Sprite, single, PPU100 비교를 권장한다. 커스텀 피벗은 좌상단 `(320,566)`, Unity 정규화 `(0.5,0.115625)`. 바퀴 접지는 y566이다. 기존 patrol 피벗 `(0.5,0.021875)`를 무조건 복사하면 새 캔버스의 지상 위치가 어긋난다.
3. 현재 enemyScale .3을 시작 비교값으로 두되 이전 인간형보다 낮고 넓다. 기계 외형의 실제 화면 범퍼와 논리 접촉 반경·그림자가 맞는지 확인한다. 그림만 교체했다고 C07의 접촉 간격이 해결됐다고 올리지 않는다. 원본 방향은 화면 오른쪽이고 현재 DeliveryView.flipX는 적이 렘 오른쪽에 있으면 왼쪽으로 뒤집는다. 봉투에 글자가 없어 미러링 글자 오류는 없으나 광원/가림은 실제 화면에서 검수한다.
4. 이번 후보는 대기 그림 한 장이다. 기존 정적 적 표시를 대체하는 최소 연결에 한정한다. 돌진 예고·바퀴 회전·피격·제압 애니메이션은 제작하지 않았으며 추가 세트를 만든 것으로 보고하지 않는다.

## 실제 검증·남은 항목

- 원본 patrol·타이틀·렘 참조와 결과 비교판/축소판을 직접 열었다. 새 후보에서 봉투 판·우편 자루·바퀴·범퍼가 배경별로 읽히고, 작은 표시에서는 볼트 세부가 줄어드는 것을 확인했다. 이는 이미지 검수이며 38도 실제 게임 화면·모바일 손 입력 검수가 아니다.
- 새 PNG가 640×640 RGBA이고 알파0~255, 불투명 주요 경계 `(70,178)~(570,566)`임을 검사했다. 고정 피벗 기준 바퀴 접지와 여백을 확인했다. 원본 ref5개 SHA-256을 기록하고 최종 검사에서 일치 여부를 확인한다.
- 새 후보의 Unity 임포트·카메라 투영·충돌 정렬·실제 시작/완료/재시작/귀환은 **미실행**이다. 타이틀 코드 정적 변경은 확인했으나 구 초상·배경이 실제 화면에서 모두 사라졌다고 판정하지 않는다. APK 추출·배포는 수행하지 않았다.
- 다음 우선순위: 통합의 후보 채택/새 경로 임포트 → 기본 공격·화면 흡수·공중제비·재발송을 같은 첫 방에서 재검수 → 구 타이틀/초상 serialized 참조 제거 판단. 현재 아트 원본을 지우는 작업보다 첫 방에 연결된 순찰기 교체를 먼저 요청한다.
