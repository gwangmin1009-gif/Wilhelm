# NIGHTWIRE · 활 잠입 액션 프로토타입

네 명의 팀원이 같은 프로젝트로 플레이 감각을 검토하기 위한 2D 테스트 게임입니다. 적을 모두 처치한 뒤 오른쪽 아래 초록색 출구로 가세요. 다음 구역은 Enter로 시작합니다.

## Unity에서 시작

1. Unity Hub에서 **6000.7.1f1**을 선택합니다. 압축본을 사용한다면 먼저 전체를 풉니다.
2. Projects → Add → Add project from disk에서 Assets, Packages, ProjectSettings가 있는 Nightwire 폴더를 선택합니다.
3. 패키지 처리가 끝나면 Assets/Scenes/Main.unity를 엽니다. Game 창을 16:9로 두고 Play를 누릅니다.
4. Nightwire → Validate project에서 씬 참조를 검사할 수 있습니다. Windows x64 빌드는 Nightwire → Build Windows x64로 생성하며 결과 폴더는 Builds/Windows입니다.

Unity 6000.7.1f1 2D 템플릿, URP 17.7.0, Input System 6.7.0, uGUI 2.7.0 기준입니다. 씬의 시작 지점에 Launcher가 있습니다. 지형과 캐릭터는 Play 시작 시 만들어지므로 편집 모드에서는 비어 보일 수 있습니다. 개별 구역으로 시작하려면 Stage01, Stage02, Stage03 중 하나를 엽니다.

## 입력

| 키 | 기능 |
|---|---|
| A, D | 이동 |
| Space | 누르는 길이로 점프 높이 조절 |
| S | 웅크리기와 조용한 이동 |
| S + Space | 얇은 발판 아래로 내려가기 |
| Shift | 바라보는 쪽 대시. 공중에서 한 번 가능 |
| 마우스 | 방향 조준 |
| 왼쪽 버튼 | 누르면 활을 당기고 놓으면 발사 |
| 오른쪽 버튼 | 조준 취소 |
| R / Esc | 현재 구역 재시작 / 일시정지 |
| F1 | 적 상태와 마지막 관심 위치, 명중 및 고지대 기록 표시 |
| Enter | 클리어 이후 다음 구역. 3구역 이후 새 게임 |

## 첫 플레이에서 확인할 점

- **Salt Pier / 2명** — 첫 엄폐물 뒤에서 서 있을 때와 S를 눌렀을 때 노란 감지 게이지가 어떻게 달라지는지 확인하세요. 얇은 발판 위로 올라가 아래로 쏘거나, 반대쪽 벽에 화살을 맞혀 순찰병의 시선을 돌릴 수 있습니다.
- **Glass Viaduct / 4명** — 상단 발판 경로와 아래쪽 통로를 비교합니다. 회색 덩어리는 시야와 화살을 막고, 가느다란 발판은 아래로 사격할 수 있습니다.
- **Relay Nine / 6명** — 원거리 조준선이 굵어지는 순간 대시로 벗어나 보세요. 시야를 끊고 엄폐해 수색이 끝나는지도 확인합니다.

한 번 맞으면 사망합니다. 적 개개인이 경계 확정 또는 교전 상태에 들어가기 전에는 약한 화살도 한 방입니다. 경계 확정 이후에는 차징 80% 이상이면 한 방, 그 아래는 두 방입니다. 소리는 조사 지점을 전달합니다. 주변 적은 첫 경보가 울려도 자기 시야로 확인해야 공격합니다. 순찰병은 지정된 이동 범위 안에서 추적하며 층을 넘어 점프하지는 않습니다. 현재 소음은 AI 판정 전용입니다. 배경음이나 녹음된 효과음은 없습니다.

## 공동 개발

- Assets/ScriptableObjects/Balance.asset의 Rules에서 속도, 점프, 화살, 시야, 경보, 대시 및 피드백을 조절합니다. 속도·시간은 양수로 지정하세요. 거리 단위는 Unity 유닛, 시간 단위는 초입니다.
- Assets/Scripts/Core/StageManager.cs에서 Block은 고정 지형, Deck은 통과형 발판, Guard는 경비병 배치를 담당합니다.
- Assets/Scripts/UnityBridge는 입력, 직교 카메라, Kinematic Rigidbody2D와 BoxCollider2D, Physics2D BoxCast 및 Raycast를 담당합니다. Solid 레이어 8번을 유지하세요. 통과 발판과 투사체의 대상 판정은 공통 코드에서 처리합니다.
- Assets/Prefabs의 프리팹은 충돌 및 위치를 관리합니다. 임시 그림은 View에서 그려서 UnityCanvas가 메시로 출력합니다. 스프라이트를 적용할 때는 중복되는 임시 그림을 끄고 교체하세요.
- Git에는 Assets와 .meta, Packages, ProjectSettings, Preview 및 README를 포함합니다. Library, Temp, Builds, Logs는 제외합니다. 최초 정상 임포트 후 생성된 Packages/packages-lock.json도 함께 관리하세요.
- 개발자별로 기능 브랜치를 분리하고 같은 씬이나 Balance.asset을 동시에 편집하지 않는 편이 좋습니다.

## 플레이 로그

Unity는 Application.persistentDataPath 아래 playtest.csv에 기록합니다. Windows의 기본 위치는 %USERPROFILE%/AppData/LocalLow/NightwireLab/Nightwire입니다. 별도 Windows 미리보기는 %LOCALAPPDATA%/Nightwire/playtest.csv에 기록합니다.

구역 안에서 누적한 수치를 death, retry, clear 시점에 한 줄씩 저장합니다. 각 행은 누적 스냅샷이므로 합산하지 마세요. 여러 번 시도해서 클리어하면 처치 수가 구역 적 수를 넘을 수 있습니다. 구역을 변경하면 통계를 초기화합니다.

- total_seconds는 일시정지 및 사망 전환을 뺀 게임 시간입니다.
- alerts는 최초 발각부터 수색 종료까지를 한 사건으로 셉니다. exposed_seconds는 해당 사건들의 누적 생존 시간입니다.
- stealth_kills와 combat_kills는 피격 순간 대상의 경계 상태로 분류합니다. high_kills는 발사 지점의 높이가 피격 시 적 발 위치보다 2 이상인 경우입니다.
- arrows와 hits는 플레이어 화살의 발사 및 적 명중 수입니다. restealth는 적이 살아 있는 상태에서 수색을 벗어난 횟수입니다.

## 별도 미리보기와 검증 범위

Windows 미리보기는 공통 C# 로직과 Windows Forms를 사용합니다. Unity 전용 셰이더와 물리 API 대신 GDI+와 자체 충돌 계산을 사용하며 Balance.asset 대신 Rules.cs의 기본값을 읽습니다. Windows에서 Visual Studio의 Roslyn과 .NET Framework가 설치된 경우 Preview/Check.ps1로 로직 검사를 실행하고 Builds/Preview에 미리보기를 다시 만들 수 있습니다.

### Unity 6000.7.1f1에서 확인한 항목

- Main을 플레이 모드로 열고 마우스로 화살을 쐈습니다. 지형에 맞은 화살에 경비병이 반응했고, 다음 사격으로 발각 없이 경비병 한 명을 처치했습니다.
- 편집 모드에서 Nightwire → Validate project를 실행해 씬 4개와 프리팹, 물리 레이어, 밸런스 설정, 셰이더 연결을 검사했습니다.
- Main의 첫 구역에서 Nightwire → Check controls in Play Mode를 실행하면 별도 게임 세션에서 Unity Input System의 가상 키보드로 이동, 점프, 재시작, 대시, 웅크리기, 디버그 표시를 검사합니다. 실제 첫 구역의 Physics2D 충돌체를 사용하며 여섯 항목 모두 통과했습니다.
- 다른 창으로 전환하면 일시정지됩니다. Game 탭을 선택하고 PAUSED가 보이면 Esc를 누르세요.

공통 C# 로직 검사 24개와 세 구역의 무발각 자동 공략도 통과했습니다. 자동 공략은 적 좌표를 이용하고 별도 충돌 계산을 사용합니다. 세 구역을 Unity에서 직접 끝까지 진행하는 테스트와 독립 실행 빌드는 아직 확인하지 않았습니다.
