# 작은 작업실 · DeskMates 0.3.6

**🌐 语言：** [한국어 — 原文](README.md) · [English](README.en.md) · [日本語](README.ja.md) · [ไทย](README.th.md) · [Bahasa Indonesia](README.id.md) · **简体中文** · [繁體中文](README.zh-Hant.md)

<!-- translator-note -->
> **译注** — 本指南由韩文 [README.md](README.md) 在 AI 辅助下翻译而成。韩文原文保留在本仓库中，代码、路径与数字均未改动。
>
> - **关于截图。** 本页的小组件图片显示的是韩文界面。应用会以安装时选择的语言显示，本页引用的界面名称为简体中文版的名称。“작은 작업실”是应用的韩文名，意为“小小工作室”。
> - 如本页与韩文原文不一致，以韩文原文为准。
<!-- /translator-note -->

![DeskMates 界面](docs/screenshot.png)

**下载：** 从 [Releases](https://github.com/eremes81/deskmates/releases) 下载 `DeskMates-Setup-0.3.6.exe` 并运行。可在 Windows 10 · 11（已内置 .NET Framework 4.x）上运行。

**📚 作者的书：** [《AI Workflow for Game Designers》](https://www.amazon.com/dp/B0H421TWBM)（Amazon Kindle 英文版）· [『직장인을 위한 AI 업무 설계의 기술』](https://www.yes24.com/product/goods/196815993)（Hanbit Media，YES24，韩文）。详见下方“作者的书”。

这是一个 Windows 小组件，用坐在书桌前的 SD 角色来显示 Claude Code 和 Codex 会话的状态。会话工作时，角色看着笔记本电脑；完成时举起一只手；休息时闭上眼睛。当 Claude Code 询问能否使用工具时，角色会举起文件挥动。以用 Codex 做出的第一个原型 0.1 为基础，改动了六个地方。0.2 包含前三项，0.3 加入了 12 个角色和随机分配，0.3.1 加入了语言选择，0.3.2 又加入了请求许可的姿势。0.3.3 修正了 Claude Code 后台会话显示错误的问题。

| 改动 | 内容 |
| --- | --- |
| 可安装的应用 | 只需一个 `dist\DeskMates-Setup-0.3.6.exe` 即可安装。图片已嵌入可执行文件，因此不需要 `assets` 文件夹。 |
| 拖动两侧边缘调整人数 | 拖动窗口的左侧或右侧边缘，书桌会一张一张地增加或减少。最少 3 人，最多为屏幕宽度能放下的数量（Full HD 下为 8 人，缩小视图下为 10 人）。也可以用 `Ctrl` + `+` / `-` 调整。 |
| 点击跳转到会话 | 在“实际会话”中点击角色，即可跳转到该会话。具体行为见下表。 |
| 12 个角色 · 随机分配 (0.3) | 从 4 个增加到 12 个。新会话出现时，会从当前不在屏幕上的角色中随机挑选一个。只有 12 个角色全部在用时才会重复，角色一旦确定，在应用运行期间保持不变。“动作预览”每次打开时也会重新打乱。生成记录见 `ART_PROMPTS.md`。 |
| 语言选择 (0.3.1) | 安装时从 7 种语言（한국어 · English · 日本語 · ไทย · Bahasa Indonesia · 简体中文 · 繁體中文）中选择。一开始会选中 Windows 的显示语言。安装后，右键点击窗口 → “语言 (Language)”即可更改。开始菜单中的名称也随语言变化：韩文为“작은 작업실”，其他语言为“DeskMates”。 |
| 请求许可的姿势 (0.3.2) | Claude Code 弹出询问能否使用工具的许可确认窗口时，该会话的角色会用双手举起文件挥动，对话气泡也会变成“请求许可”。如果是提问窗口，角色会举手并显示“?”。这两种状态都会坐在其他会话前面的位置。 |
| 会话之间聊天 (0.3.6) | 当 Claude Code 会话之间互发消息，或 Claude 会话把工作交给 Codex（`codex exec`）时，两个角色会转向对方聊天，头旁出现“…”对话气泡。状态气泡会加上橙色边框，并用橙色虚线连起来。持续到最后一条消息后 2 分钟（外包则在工作期间一直持续），请求许可 · 等待回答的姿势优先。 |

## 界面

所有小组件截图都是在“动作预览”（示例会话）中拍摄的。在“实际会话”中，坐在这些位置上的是当前打开的 Claude Code · Codex 会话。

| 缩小视图 | 3 人宽度 · 翻页 |
| --- | --- |
| ![缩小视图](docs/screenshot-compact.png) | ![3 人宽度](docs/screenshot-3desks.png) |

12 个角色与七格（工作中 · 完成时举手 · 休息中 · 请求许可的两个画面 · 向左聊天 · 向右聊天）：

![12 个角色](docs/characters.png)

请求许可的姿势每 0.54 秒在两个画面之间切换：

![请求许可](docs/permission.gif)

两个会话聊天的样子（动作预览中的第 5 · 6 个座位）：

![会话之间聊天](docs/talk.png)

安装窗口（在顶部选择语言）：

![安装窗口](docs/setup-zh-Hans.png)

## 安装与卸载

- 运行 `DeskMates-Setup-0.3.6.exe`，点击“安装”。无需管理员权限，只安装到当前用户账户。
  - 在顶部选择语言。选择后安装窗口会立即切换为该语言，小组件也会以该语言打开。
  - 安装位置：`%LOCALAPPDATA%\Programs\DeskMates`
  - 一定会创建开始菜单快捷方式“DeskMates”（韩文为“작은 작업실”）。桌面快捷方式和“Windows 启动时自动运行”可以自行选择。
  - 如果有正在运行的 DeskMates（包括旧版本），会先询问是否关闭。两个版本不会同时运行。
- 卸载：Windows 设置 → 应用 → 已安装的应用 → “DeskMates”（韩文为“작은 작업실 (DeskMates)”） → 卸载。会删除快捷方式、程序文件夹和设置（`HKCU\Software\DeskMates`）。
- 如果已安装旧版本，会覆盖同一文件夹并升级到 0.3.6。重新安装时也会覆盖，桌面快捷方式与自动运行的选项会以当前状态作为默认值。
- 由于可执行文件没有签名，从网上或聊天软件收到的文件可能会被 Windows SmartScreen 警告。请点击“更多信息 → 仍要运行”继续。

## 点击后会去哪里

| 会话 | 行为 |
| --- | --- |
| Claude Code · Windows Terminal | 把该终端窗口带到最前，并选中标题与会话名一致的标签页。 |
| Claude Code · VS Code · Cursor | 把启动该会话的编辑器窗口带到最前。如有多个窗口，选择标题中包含工作文件夹名的那个。 |
| Claude 桌面应用 | 把 Claude 应用窗口带到最前。 |
| Claude Code · 后台会话 (0.3.4) | 这类会话没有窗口，因此会在新的终端标签页中用 `claude attach <작업 번호>` 打开。标签页标题为“会话标题 · 任务编号”。如果已有终端打开了该会话，就直接切换到那个标签页，不会再开新的。 |
| Codex | 通过 `codex://threads/<스레드 번호>` 在 Codex 桌面应用中打开该线程。应用未运行时会先启动再打开。 |

结果会在下方栏位（缩小视图下为顶部显示会话数的位置）显示 6 秒。找不到窗口时不会跳转，而是显示工作文件夹。使用键盘时，按 `←` / `→` 选择，按 `Enter` 跳转。在“动作预览”中，点击只会改变姿势，不会跳转。

## 会记住的设置

人数、窗口位置、缩小视图、“置顶”和语言保存在 `HKCU\Software\DeskMates` 中，下次启动时原样恢复。如果保存的位置在当前连接的显示器之外，窗口会移到右下角。应用已在运行时，再从开始菜单启动不会新开一个，而是把已显示的窗口带到最前。

## 实际检测范围

| 对象 | 读取的资料 | 可显示的状态 |
| --- | --- | --- |
| Claude Code | `~/.claude/sessions/*.json`、该会话的项目日志 | 核对正在运行的进程及其启动时间后，显示工作中 / 完成 / 等待。从 0.3.2 起，许可确认窗口显示为“请求许可”，提问窗口显示为“等待输入”。从 0.3.3 起，转到后台的会话会与原来的终端合并为一个座位（状态取自后台任务，点击后转到原来的终端标签页），为下一个任务预先启动的空进程不再计入。从 0.3.4 起，没有人在看的（`unwatched`）后台会话在等待时会离开座位，开始工作或出现请求许可 · 提问时会重新坐下（刚完成后的 3 分钟内会举着手显示）。从 0.3.5 起，Claude 回复结束后自己启动的后台命令仍在运行的状态（`shell`）视为“工作中”（命令结束后 Claude 会继续工作）。从 0.3.6 起，根据会话之间消息的对象与时间（不读取消息内容），以及 Claude 会话执行 Codex 外包命令的时间与外包会话（`source: exec`）的开始时间，找出正在聊天的两个座位。 |
| Codex | `~/.codex/sessions/**/*.jsonl`、`session_index.jsonl` | 从最近 48 小时内变更的最多 48 个日志中读取任务开始 / 完成 / 中断 / 输入请求。 |

只读取本地文件，不通过网络发送任何内容，也不会修改 Claude · Codex 的设置和日志。跳转功能也只是把窗口带到最前、打开 Codex 地址，或用 `claude attach` 打开后台会话，不会向会话发送输入。目前还不检测 Codex 的批准请求。

## 文件与开发

- `src/Monitor.cs`：状态判定与只读日志收集。0.2 中加入了 Claude 会话的进程号 · 会话名 · 启动位置。0.3.2 中加入了 Claude 的请求许可与等待回答。0.3.3 中加入了 Claude 后台会话的合并。
- `src/Window.cs`：小组件界面。两侧拖动（用窗口消息 `WM_NCHITTEST` · `WM_SIZING` 对齐到整张书桌）、森林背景左右镜像拼接、点击跳转、窗口测试（`--ui-test`）。
- `src/Navigator.cs`：查找会话窗口并切换过去。按控制台所属窗口 → 父进程的窗口 → 标题匹配的终端窗口的顺序查找。0.3.4 中加入了用 `claude attach` 打开没有窗口的后台会话。
- `src/Settings.cs`：保存窗口设置。
- `src/L10n.cs`、`assets/strings.json`：7 种语言的界面文字。所有文字都集中在 `assets/strings.json` 这一个文件中，同时放入应用和安装程序。要增加语言，就在这个文件里补上对应条目。
- `src/Tests.cs`：98 个回归测试（0.1 的 22 个 + 0.2 的座位计算 · Codex 地址 · 会话信息 13 个 + 0.3 的随机分配 5 个 + 0.3.1 的翻译 10 个 + 0.3.2 的请求许可 10 个 + 0.3.3 的会话判定 6 个 + 0.3.4 的打开与隐藏后台会话 10 个 + 0.3.5 的 shell 状态判定 2 个 + 0.3.6 的会话之间聊天 20 个）。
- `installer/Setup.cs`、`installer/app.manifest`：安装与卸载程序。清单文件可防止 Windows 因文件名中的“Setup”而要求管理员权限。
- `tools/make_icon.ps1`：从举手的银发角色那一格生成 `assets/app.ico`（用 Windows PowerShell 5.1 运行）。
- `tools/compose_atlas.py`：把原有的 4 人图集（`assets/characters_base4.png`）与新的 4 × 3 图集按书桌位置对齐，合成为一张（`assets/characters.png`）。应用根据图集宽度计算角色数量。
- `tools/add_rows.py`：把新画的 4 × 3 图集中选出的行，作为图集的第 4 · 5 行（请求许可的两个画面）加上。每个角色都按其原有三格的书桌大小与位置对齐，所以换姿势时书桌不会移动。0.3.6 用 `--keep 5` 加上了第 6 · 7 行（两个方向的聊天）。
- `tools/make_docs_pictures.py`：用图集生成 `docs/characters.png`（所有姿势）和 `docs/permission.gif`（请求许可的动作）。
- `tools/check_translations.py`：核对 6 个翻译版 README 是否与原文结构一致（行内代码 · 链接 · 表格 · 列表 · 数字）。修改 README 时，请同时修改翻译版并运行此检查。

用 `pwsh -File .\build.ps1` 在 `dist\` 中生成应用和安装程序。加上 `-Test` 会同时运行回归测试和窗口测试。诊断命令为 `DeskMates.exe --diagnose <파일>`、`--locate <pid> <파일> [세션 이름]`、`--snapshot <파일> [책상 수]`。

## 作者的书

| 书 | 内容 |
| --- | --- |
| 📖 《游戏策划实务即用的 AI·Claude Code 活用法》（韩文原版『게임 기획 실무에서 바로 쓰는 AI·클로드 코드 활용법』，BOOKK，2026） | 以真实工作案例整理在游戏策划实务中使用 AI 与 Claude Code 的方法。简体中文版全文可在 [GitHub](https://github.com/eremes81/game-design-ai-practice-zh-hans) 免费阅读。购买：[Amazon Kindle（英文版）](https://www.amazon.com/dp/B0H421TWBM) |
| 📕 『직장인을 위한 AI 업무 설계의 기술』（Hanbit Media，2026，韩文） | 写给非开发人员上班族的 AI 工作设计书。购买：[YES24](https://www.yes24.com/product/goods/196815993) |

## 许可证

MIT。参见 [LICENSE](LICENSE)。角色和背景图片由 AI 图像生成工具制作，生成记录见 [ART_PROMPTS.md](ART_PROMPTS.md)。
