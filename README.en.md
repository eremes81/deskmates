# 작은 작업실 · DeskMates 0.3.7

**🌐 Languages:** [한국어 — Original](README.md) · **English** · [日本語](README.ja.md) · [ไทย](README.th.md) · [Bahasa Indonesia](README.id.md) · [简体中文](README.zh-Hans.md) · [繁體中文](README.zh-Hant.md)

<!-- translator-note -->
> **Translator's note** — This guide was translated from the Korean [README.md](README.md) with AI assistance. The Korean original stays in this repository, and code, paths and numbers are unchanged.
>
> - **Screenshots.** The widget pictures on this page show the Korean interface. The app shows its screens in the language you pick in the installer, and the labels quoted on this page are the English ones. 작은 작업실 (“Little Workroom”) is the app's Korean name.
> - If this page and the Korean original disagree, follow the Korean original.
<!-- /translator-note -->

![DeskMates screen](docs/screenshot.png)

**Download:** Get `DeskMates-Setup-0.3.7.exe` from [Releases](https://github.com/eremes81/deskmates/releases) and run it. It runs on Windows 10 · 11 (.NET Framework 4.x is built in).

**📚 The author's books:** [*AI Workflow for Game Designers*](https://www.amazon.com/dp/B0H421TWBM) (Amazon Kindle, English edition) · [『직장인을 위한 AI 업무 설계의 기술』](https://www.yes24.com/product/goods/196815993) (Hanbit Media, YES24, Korean). Details are in “The author's books” below.

A Windows widget that shows the state of your Claude Code and Codex sessions as SD characters sitting at desks. While a session works, its character looks at the laptop; when it finishes, the character raises a hand; while it rests, the character closes its eyes. When Claude Code asks whether it may use a tool, the character waves a document at you. Starting from 0.1, the first prototype made with Codex, nine things changed. 0.2 covers the first three, 0.3 adds 12 characters and random assignment, 0.3.1 adds language selection, 0.3.2 adds the permission pose, 0.3.6 adds sessions chatting, and 0.3.7 adds 20 characters, more rows of desks and clearing finished Codex sessions. 0.3.3 fixes how Claude Code background sessions are shown.

| Change | Details |
| --- | --- |
| Installable app | Installs from a single `dist\DeskMates-Setup-0.3.7.exe`. The pictures are embedded in the executable, so no `assets` folder is needed. |
| Drag either edge to change the number of seats | Drag the left or right edge of the window to add or remove one desk at a time. The minimum is 3, and the maximum is as many as fit the screen width (8 on Full HD, 10 in compact view). The cap of 12 that applied up to 0.3.6 is gone in 0.3.7. `Ctrl` + `+` / `-` also works. |
| Click to jump to a session | In “Live sessions”, click a character to go to its session. The table below describes what happens. |
| 20 characters · random assignment (0.3 · 0.3.7) | 0.3 went from 4 to 12, and 0.3.7 adds 8 female characters for 20. When a new session appears, one of the characters not currently on screen is picked at random. Characters repeat only when all 20 are in use, and a character stays with its session while the app runs. “Preview” also reshuffles every time you turn it on. The generation record is in `ART_PROMPTS.md`. |
| Language selection (0.3.1) | Pick one of 7 languages (한국어 · English · 日本語 · ไทย · Bahasa Indonesia · 简体中文 · 繁體中文) during setup. The Windows display language is selected at first. After installing, right-click the window → “Language” to change it. The Start menu name follows the language too: “작은 작업실” in Korean, “DeskMates” in every other language. |
| Permission pose (0.3.2) | When Claude Code opens a permission prompt asking whether it may use a tool, that session's character holds up a document with both hands and waves it, and the speech bubble turns to “Permission”. For a question prompt, the character raises a hand with a “?”. Both states take the front seats, ahead of the other sessions. |
| Sessions chatting (0.3.6) | When Claude Code sessions message each other, or a Claude session hands work to Codex (`codex exec`), the two characters turn to each other and chat, with a “…” speech bubble beside the head. Their status bubbles get an orange outline and are joined by an orange dashed line. It lasts 2 minutes after the last message (for a subcontract, while it works); a permission request or a question still shows its own pose. |
| More rows of desks (0.3.7) | When the sessions don't fit in one row, the desks wrap onto another row. The window grows upward and keeps its bottom edge, and shrinks again when sessions leave. The default is at most 2 rows; drag the top or bottom edge of the window to set the most rows (1 ~ 6, up to the screen height). With 1 row it pages as in 0.3.6. When two chatting desks sit on different rows, they turn to each other without the orange dashed line. |
| Clear finished Codex sessions (0.3.7) | When finished Codex sessions are “Idle”, two buttons appear right of the session count. “Clear from list” (amber) only takes them off the widget's list; the Codex record stays, and a session that works again sits back down. “Close sessions too” (red) also archives them in Codex with Codex's own archive command (`codex archive`). To undo, use `codex unarchive <세션 번호>`. If the window is too narrow for the buttons, the right-click menu does the same. |

## Screens

All widget screens were taken in “Preview” (example sessions). In “Live sessions”, the Claude Code · Codex sessions open right now sit in these seats.

| Compact view | 3 seats wide · paging |
| --- | --- |
| ![Compact view](docs/screenshot-compact.png) | ![3 seats wide](docs/screenshot-3desks.png) |

More rows of desks (6 sessions on 4 desks, 0.3.7):

![Two rows](docs/screenshot-2rows.png)

The 20 characters and their seven cells (working · raising a hand when done · resting · the two permission frames · chatting to the left · to the right):

![20 characters](docs/characters.png)

The permission pose swaps its two frames every 0.54 seconds:

![Permission request](docs/permission.gif)

Two sessions chatting (desks 5 · 6 of the motion preview):

![Sessions chatting](docs/talk.png)

The setup window (pick the language at the top):

![Setup window](docs/setup-en.png)

## Install and uninstall

- Run `DeskMates-Setup-0.3.7.exe` and press “Install”. It installs for this user account only, without administrator rights.
  - Pick the language at the top. The setup window switches to it right away, and the widget opens in that language.
  - Install location: `%LOCALAPPDATA%\Programs\DeskMates`
  - A Start menu shortcut “DeskMates” (“작은 작업실” in Korean) is always created. A desktop shortcut and “Run automatically when Windows starts” are optional.
  - If DeskMates (including an earlier version) is running, the installer first asks whether to close it. Two versions never run at the same time.
- Uninstall: Windows Settings → Apps → Installed apps → “DeskMates” (“작은 작업실 (DeskMates)” in Korean) → Uninstall. This removes the shortcuts, the program folder and the settings (`HKCU\Software\DeskMates`).
- If an earlier version is installed, the installer overwrites the same folder and upgrades it to 0.3.7. Reinstalling also overwrites, and the desktop shortcut and autostart choices start from their current state.
- The executable is not signed, so Windows SmartScreen may warn about a file received from the internet or a messenger. Continue with “More info → Run anyway”.

## Where does a click go?

| Session | Action |
| --- | --- |
| Claude Code · Windows Terminal | Brings that terminal window to the front and selects the tab whose title matches the session name. |
| Claude Code · VS Code · Cursor | Brings the editor window that started the session to the front. If there are several windows, it picks the one whose title contains the working folder name. |
| Claude desktop app | Brings the Claude app window to the front. |
| Claude Code · background session (0.3.4) | The session has no window, so it opens in a new terminal tab with `claude attach <작업 번호>`. The tab is titled “session title · job id”. If a terminal already shows that session, it switches to that tab instead of opening another. |
| Codex | Opens the thread in the Codex desktop app with `codex://threads/<스레드 번호>`. If the app is closed, it starts the app and opens the thread. |

The result appears in the bottom panel (in compact view, in the session count spot at the top) for 6 seconds. If no window is found, nothing moves and the working folder is shown instead. With the keyboard, choose with `←` / `→` (and `↑` / `↓` when there are several rows) and go with `Enter`. In “Preview”, a click only changes the pose and does not navigate.

## Remembered settings

The number of seats, the most rows, the sessions cleared from the list, the window position, compact view, “On top” and the language are saved in `HKCU\Software\DeskMates` and restored at the next launch. If the saved position is outside the monitors connected now, the window moves to the bottom right. Launching again from the Start menu while the app is running brings the open window to the front instead of starting a new one.

## What it actually detects

| Target | Files read | States it can show |
| --- | --- | --- |
| Claude Code | `~/.claude/sessions/*.json`, the project log of that session | Matches the running process and its start time, then shows working / done / waiting. Since 0.3.2 a permission prompt shows as “Permission” and a question prompt as “Needs input”. Since 0.3.3 a session sent to the background shares one desk with its original terminal (state from the background job, a click goes to the original terminal tab), and spare processes kept ready for the next job are not counted. From 0.3.4, a background session that nobody is attached to (`unwatched`) leaves its desk while it waits, and sits down again when it works or asks for permission or input (right after it finishes, it stays for 3 minutes with its hand raised). From 0.3.5, a session whose reply has ended while a command it started in the background still runs (`shell`) counts as working (Claude carries on when the command ends). From 0.3.6, it finds the desks that are talking from whom and when sessions messaged (never the message itself), and from when a Claude session ran a Codex subcontract command and when the run (`source: exec`) started. |
| Codex | `~/.codex/sessions/**/*.jsonl`, `session_index.jsonl` | Reads task start / completion / interruption / input requests from up to 48 logs changed in the last 48 hours. |

It reads only local files, sends nothing over the network, and never changes Claude · Codex settings or logs. Navigation only brings a window to the front, opens a Codex address, or opens a background session with `claude attach`, and never sends input to a session. The one exception is “Close sessions too” in 0.3.7, which runs Codex's own archive command (`codex archive`); the app never moves or edits Codex files itself. Approval requests from Codex are not detected yet.

## Files and development

- `src/Monitor.cs`: state detection and read-only log collection. 0.2 added the process ID · session name · launch location of Claude sessions. 0.3.2 added Claude permission prompts and questions. 0.3.3 added merging of Claude background sessions.
- `src/Window.cs`: the widget screen. Edge dragging (snapped to whole desks with the window messages `WM_NCHITTEST` · `WM_SIZING`), top and bottom dragging and the layout in several rows from 0.3.7 (snapped to whole rows), mirrored tiling of the forest background, click navigation, window tests (`--ui-test`).
- `src/Navigator.cs`: finds session windows and switches to them, in this order: the console's owner window → a window of a parent process → a terminal window with a matching title. 0.3.4 added opening a background session, which has no window, with `claude attach`.
- `src/Settings.cs`: saves window settings.
- `src/L10n.cs`, `assets/strings.json`: the interface text in 7 languages. All text lives in the single file `assets/strings.json`, which is embedded in both the app and the installer. To add a language, fill in its entries in that file.
- `src/Tests.cs`: 108 regression tests (22 from 0.1 + 13 from 0.2 for seat math · Codex addresses · session data + 5 from 0.3 for random assignment + 10 from 0.3.1 for translations + 10 from 0.3.2 for the permission request + 6 from 0.3.3 for session detection + 10 from 0.3.4 for opening and hiding background sessions + 2 from 0.3.5 for the shell state + 20 from 0.3.6 for sessions chatting + 6 from 0.3.7 for desk rows · seat math + 4 from 0.3.7 for clearing finished Codex sessions).
- `installer/Setup.cs`, `installer/app.manifest`: the installer and uninstaller. The manifest keeps Windows from asking for administrator rights because of the word “Setup” in the file name.
- `tools/make_icon.ps1`: builds `assets/app.ico` from the cell of the silver-haired character raising a hand (run with Windows PowerShell 5.1).
- `tools/compose_atlas.py`: joins the original 4-character sheet (`assets/characters_base4.png`) and new 4 × 3 sheets into one sheet (`assets/characters.png`), aligned by desk position. The app counts the characters from the sheet width.
- `tools/add_rows.py`: appends chosen rows of newly drawn 4 × 3 sheets to the sheet as rows 4 · 5 (the two permission frames). Each character is matched to the desk size and position of its own existing three cells, so the desk does not move when the pose changes. 0.3.6 used `--keep 5` to append rows 6 · 7 (chatting both ways).
- `tools/add_characters.py`: appends new characters to the right of the sheet as columns (0.3.7, 12 → 20). The base sheet (working · raised hand · resting) is matched to the sheet's mean desk, and the permission and chatting sheets to that character's own three base cells. It checks that the existing columns stay byte for byte the same.
- `tools/make_docs_pictures.py`: makes `docs/characters.png` (every pose) and `docs/permission.gif` (the permission action) from the sheet.
- `tools/check_translations.py`: checks that the 6 translated READMEs keep the original's structure (inline code · links · tables · lists · numbers). When the README changes, update the translations too and run this check.

`pwsh -File .\build.ps1` builds the app and the installer into `dist\`. Add `-Test` to run the regression tests and window tests as well. The diagnostic commands are `DeskMates.exe --diagnose <파일>`, `--locate <pid> <파일> [세션 이름]`, `--snapshot <파일> [책상 수] [줄 수]` and `--archive-codex <세션 번호> <파일>` (one archive, as “Close sessions too” does).

## The author's books

| Book | About |
| --- | --- |
| 📖 *AI Workflow for Game Designers* (Korean original 『게임 기획 실무에서 바로 쓰는 AI·클로드 코드 활용법』, BOOKK, 2026) | How to use AI and Claude Code in everyday game design work, told through real work cases. The full English edition is free on [GitHub](https://github.com/eremes81/game-design-ai-practice-en). Buy: [Amazon Kindle](https://www.amazon.com/dp/B0H421TWBM) (English edition) |
| 📕 『직장인을 위한 AI 업무 설계의 기술』 (Hanbit Media, 2026, Korean) | A book on designing AI-assisted work for office workers who are not developers. Buy: [YES24](https://www.yes24.com/product/goods/196815993) |

## License

MIT. See [LICENSE](LICENSE). The character and background pictures were made with an AI image generation tool, and the generation record is in [ART_PROMPTS.md](ART_PROMPTS.md).
