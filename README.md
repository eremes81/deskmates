# 작은 작업실 · DeskMates 0.3.1

**🌐 언어:** **한국어 — 원본** · [English](README.en.md) · [日本語](README.ja.md) · [ไทย](README.th.md) · [Bahasa Indonesia](README.id.md) · [简体中文](README.zh-Hans.md) · [繁體中文](README.zh-Hant.md)

![작은 작업실 화면](docs/screenshot.png)

**내려받기:** [Releases](https://github.com/eremes81/deskmates/releases)에서 `DeskMates-Setup-0.3.1.exe`를 받아 실행합니다. Windows 10 · 11(.NET Framework 4.x 기본 포함)에서 돕니다.

**📚 저자의 책:** [『게임 기획 실무에서 바로 쓰는 AI·클로드 코드 활용법』](https://bookk.co.kr/bookStore/6a298be0ff49b1a6034c7703)(부크크) · [『직장인을 위한 AI 업무 설계의 기술』](https://www.yes24.com/product/goods/196815993)(한빛미디어, YES24). 자세한 내용은 아래 「저자의 책」에 있습니다.

Claude Code와 Codex의 세션 상태를 책상에 앉은 SD 캐릭터로 보여 주는 Windows 위젯입니다. 일하는 중이면 노트북을 보고, 끝나면 손을 들고, 쉬는 중이면 눈을 감습니다. Codex로 만든 첫 시제품 0.1을 바탕으로 다섯 가지를 바꿨습니다. 0.2는 앞의 세 가지까지이고, 0.3에서 캐릭터 12명과 무작위 배정을, 0.3.1에서 언어 선택을 더했습니다.

| 바뀐 점 | 내용 |
| --- | --- |
| 설치형 앱 | `dist\DeskMates-Setup-0.3.1.exe` 하나로 설치합니다. 그림은 실행 파일 안에 들어 있어서 `assets` 폴더가 필요 없습니다. |
| 양쪽 드래그로 인원 수 조절 | 창의 왼쪽이나 오른쪽 끝을 끌면 책상이 한 칸씩 늘거나 줄어듭니다. 최소 3명, 최대는 화면 너비만큼(Full HD 기준 8명, 작게 보기 10명)입니다. `Ctrl` + `+` / `-`로도 바꿀 수 있습니다. |
| 누르면 세션으로 이동 | 실제 세션 보기에서 캐릭터를 누르면 그 세션으로 갑니다. 자세한 동작은 아래 표에 있습니다. |
| 캐릭터 12명 · 무작위 배정 (0.3) | 4명에서 12명으로 늘렸습니다. 새 세션이 나타나면 지금 화면에 없는 캐릭터 가운데 하나를 무작위로 고릅니다. 12명이 모두 쓰이고 있을 때만 겹치고, 한 번 정한 캐릭터는 앱이 켜져 있는 동안 그대로입니다. 동작 미리보기도 켤 때마다 섞습니다. 생성 기록은 `ART_PROMPTS.md`에 있습니다. |
| 언어 선택 (0.3.1) | 설치할 때 7개 언어(한국어 · English · 日本語 · ไทย · Bahasa Indonesia · 简体中文 · 繁體中文) 가운데 고릅니다. 처음에는 Windows 표시 언어가 골라져 있습니다. 설치한 뒤에는 창에서 오른쪽 클릭 → 「언어 (Language)」로 바꿉니다. 시작 메뉴 이름도 언어를 따라, 한국어는 「작은 작업실」, 그 밖의 언어는 「DeskMates」가 됩니다. |

## 화면

모든 화면은 「동작 미리보기」(예시 세션)로 찍었습니다. 실제 세션 보기에서는 지금 열린 Claude Code · Codex 세션이 이 자리에 앉습니다.

| 작게 보기 | 3명 너비 · 쪽 넘김 |
| --- | --- |
| ![작게 보기](docs/screenshot-compact.png) | ![3명 너비](docs/screenshot-3desks.png) |

캐릭터 12명과 세 자세(작업 중 · 완료 때 손 들기 · 쉬는 중):

![캐릭터 12명](docs/characters.png)

설치 창(맨 위에서 언어를 고릅니다):

![설치 창](docs/setup-ko.png)

## 설치와 제거

- `DeskMates-Setup-0.3.1.exe`를 실행하고 「설치」를 누릅니다. 관리자 권한 없이 이 사용자 계정에만 설치합니다.
  - 맨 위에서 언어를 고릅니다. 고르면 설치 창이 바로 그 언어로 바뀌고, 위젯도 그 언어로 열립니다.
  - 설치 위치: `%LOCALAPPDATA%\Programs\DeskMates`
  - 시작 메뉴 바로 가기 「작은 작업실」(한국어가 아니면 「DeskMates」)은 늘 만듭니다. 바탕화면 바로 가기와 「Windows를 시작할 때 자동으로 실행」은 고를 수 있습니다.
  - 실행 중인 작은 작업실(이전 판 포함)이 있으면 닫을지 먼저 묻습니다. 두 버전은 동시에 켜지지 않습니다.
- 제거: Windows 설정 → 앱 → 설치된 앱 → 「작은 작업실 (DeskMates)」(한국어가 아니면 「DeskMates」) → 제거. 바로 가기, 프로그램 폴더, 설정(`HKCU\Software\DeskMates`)을 모두 지웁니다.
- 이전 판이 설치되어 있으면 같은 폴더에 덮어써서 0.3.1로 올립니다. 다시 설치할 때도 덮어쓰고, 바탕화면 · 자동 실행 선택은 지금 상태를 기본값으로 보여 줍니다.
- 서명하지 않은 실행 파일이라, 인터넷이나 메신저로 받은 파일은 Windows SmartScreen이 경고할 수 있습니다. 「추가 정보 → 실행」으로 진행합니다.

## 누르면 어디로 가나

| 세션 | 동작 |
| --- | --- |
| Claude Code · Windows Terminal | 그 터미널 창을 앞으로 가져오고, 탭 제목이 세션 이름과 맞는 탭을 고릅니다. |
| Claude Code · VS Code · Cursor | 세션을 띄운 편집기 창을 앞으로 가져옵니다. 창이 여럿이면 제목에 작업 폴더 이름이 든 창을 고릅니다. |
| Claude 데스크톱 앱 | Claude 앱 창을 앞으로 가져옵니다. |
| Codex | `codex://threads/<스레드 번호>`로 Codex 데스크톱 앱에서 그 스레드를 엽니다. 앱이 꺼져 있으면 켜면서 엽니다. |

결과는 아래 칸(작게 보기에서는 위쪽 세션 수 자리)에 6초 동안 나옵니다. 창을 찾지 못하면 이동하지 않고 작업 폴더를 알려 줍니다. 키보드로는 `←` / `→`로 고르고 `Enter`로 이동합니다. 동작 미리보기에서는 누르면 이동하지 않고 자세만 바뀝니다.

## 기억하는 설정

인원 수, 창 위치, 작게 보기, 위 고정, 언어를 `HKCU\Software\DeskMates`에 저장하고 다음 실행 때 그대로 엽니다. 저장한 위치가 지금 연결된 모니터 밖이면 오른쪽 아래로 옮깁니다. 이미 켜져 있을 때 시작 메뉴로 다시 실행하면 새로 켜지 않고 떠 있는 창을 앞으로 가져옵니다.

## 실제 감지 범위(0.1과 같음)

| 대상 | 읽는 자료 | 표시할 수 있는 상태 |
| --- | --- | --- |
| Claude Code | `~/.claude/sessions/*.json`, 해당 세션의 프로젝트 로그 | 실행 중인 프로세스와 시작 시각을 대조한 뒤 작업 중 / 완료 / 대기를 표시합니다. |
| Codex | `~/.codex/sessions/**/*.jsonl`, `session_index.jsonl` | 최근 48시간에 바뀐 로그 최대 48개에서 작업 시작 / 완료 / 중단 / 입력 요청을 읽습니다. |

로컬 파일만 읽고, 네트워크로 보내거나 Claude · Codex의 설정과 로그를 고치지 않습니다. 이동 기능도 창을 앞으로 가져오거나 Codex 주소를 여는 것뿐이고, 세션에 입력을 보내지 않습니다. 승인 대기는 여전히 동작 미리보기에서만 보여 줍니다.

## 파일과 개발

- `src/Monitor.cs`: 상태 판정과 읽기 전용 로그 수집. 0.2에서 Claude 세션의 프로세스 번호 · 세션 이름 · 실행 위치를 더했습니다.
- `src/Window.cs`: 위젯 화면. 양쪽 드래그(창 메시지 `WM_NCHITTEST` · `WM_SIZING`으로 책상 단위에 맞춤), 숲 배경 좌우 반전 이어 붙이기, 클릭 이동, 창 검사(`--ui-test`).
- `src/Navigator.cs`: 세션 창 찾기와 이동. 콘솔 주인 창 → 부모 프로세스의 창 → 제목이 맞는 터미널 창 순서로 찾습니다.
- `src/Settings.cs`: 창 설정 저장.
- `src/L10n.cs`, `assets/strings.json`: 화면 글 7개 언어. 글은 `assets/strings.json` 한 파일에 모여 있고, 앱과 설치 프로그램에 함께 들어갑니다. 언어를 더하려면 이 파일에 칸을 채웁니다.
- `src/Tests.cs`: 회귀 검사 50개(0.1의 22개 + 0.2의 자리 수 계산 · Codex 주소 · 세션 정보 13개 + 0.3의 무작위 배정 5개 + 0.3.1의 번역 10개).
- `installer/Setup.cs`, `installer/app.manifest`: 설치 · 제거 프로그램. 매니페스트는 파일 이름의 「Setup」 때문에 Windows가 관리자 권한을 요구하지 않게 막습니다.
- `tools/make_icon.ps1`: 손을 든 은발 캐릭터 칸에서 `assets/app.ico`를 만듭니다(Windows PowerShell 5.1로 실행).
- `tools/compose_atlas.py`: 기존 4명 시트(`assets/characters_base4.png`)와 새 4 × 3 시트들을 책상 위치에 맞춰 한 장(`assets/characters.png`)으로 합칩니다. 앱은 시트 너비로 캐릭터 수를 셉니다.
- `tools/check_translations.py`: 번역판 README 6개가 원본과 구조(인라인 코드 · 링크 · 표 · 목록 · 숫자)가 같은지 대조합니다. README를 고치면 번역판도 같이 고치고 이 검사를 돌립니다.

`pwsh -File .\build.ps1`로 `dist\`에 앱과 설치 파일을 만듭니다. `-Test`를 붙이면 회귀 검사와 창 검사를 함께 돌립니다. 진단 명령은 `DeskMates.exe --diagnose <파일>`, `--locate <pid> <파일> [세션 이름]`, `--snapshot <파일> [책상 수]`입니다.

## 저자의 책

| 책 | 내용 |
| --- | --- |
| 📖 『게임 기획 실무에서 바로 쓰는 AI·클로드 코드 활용법』(부크크, 2026) | 게임 기획 실무에 AI · 클로드 코드를 쓰는 방법을 실제 업무 사례로 정리한 책입니다. 전문을 [GitHub](https://github.com/eremes81/game-design-ai-practice)에서 무료로 읽을 수 있습니다. 구매: [종이책](https://bookk.co.kr/bookStore/6a298be0ff49b1a6034c7703) · [PDF 전자책](https://bookk.co.kr/bookStore/6a2c8a6fd9d0a3ee9fe4c9eb)(부크크) · [YES24 전자책](https://www.yes24.com/product/goods/192113087) |
| 📕 『직장인을 위한 AI 업무 설계의 기술』(한빛미디어, 2026) | 개발자가 아닌 직장인을 위한 AI 업무 설계 책입니다. 구매: [YES24](https://www.yes24.com/product/goods/196815993) |

## 라이선스

MIT. [LICENSE](LICENSE)를 봅니다. 캐릭터 · 배경 그림은 AI 이미지 생성 도구로 만들었고, 생성 기록은 [ART_PROMPTS.md](ART_PROMPTS.md)에 있습니다.
