# 작은 작업실 · DeskMates 0.3.5

**🌐 語言：** [한국어 — 原文](README.md) · [English](README.en.md) · [日本語](README.ja.md) · [ไทย](README.th.md) · [Bahasa Indonesia](README.id.md) · [简体中文](README.zh-Hans.md) · **繁體中文**

<!-- translator-note -->
> **譯註** — 本指南由韓文 [README.md](README.md) 在 AI 輔助下翻譯而成。韓文原文保留在本儲存庫中，程式碼、路徑與數字均未改動。
>
> - **關於截圖。** 本頁的小工具圖片顯示的是韓文介面。應用程式會以安裝時選擇的語言顯示，本頁引用的介面名稱為繁體中文版的名稱。「작은 작업실」是應用程式的韓文名稱，意為「小小工作室」。
> - 若本頁與韓文原文不一致，請以韓文原文為準。
<!-- /translator-note -->

![DeskMates 畫面](docs/screenshot.png)

**下載：** 從 [Releases](https://github.com/eremes81/deskmates/releases) 下載 `DeskMates-Setup-0.3.5.exe` 並執行。可在 Windows 10 · 11（已內建 .NET Framework 4.x）上執行。

**📚 作者的書：** [『게임 기획 실무에서 바로 쓰는 AI·클로드 코드 활용법』](https://www.yes24.com/product/goods/192113087)（YES24 電子書，韓文）· [『직장인을 위한 AI 업무 설계의 기술』](https://www.yes24.com/product/goods/196815993)（Hanbit Media，YES24，韓文）。詳見下方「作者的書」。

這是一個 Windows 小工具，用坐在書桌前的 SD 角色來顯示 Claude Code 與 Codex 工作階段的狀態。工作階段在工作時，角色看著筆記型電腦；完成時舉起一隻手；休息時閉上眼睛。當 Claude Code 詢問能否使用工具時，角色會舉起文件揮動。以用 Codex 做出的第一個原型 0.1 為基礎，改了六個地方。0.2 包含前三項，0.3 加入 12 個角色與隨機分配，0.3.1 加入語言選擇，0.3.2 再加入請求許可的姿勢。0.3.3 修正了 Claude Code 背景工作階段顯示錯誤的問題。

| 變更 | 內容 |
| --- | --- |
| 可安裝的應用程式 | 只要一個 `dist\DeskMates-Setup-0.3.5.exe` 就能安裝。圖片已內嵌在執行檔中，因此不需要 `assets` 資料夾。 |
| 拖曳兩側邊緣調整人數 | 拖曳視窗的左側或右側邊緣，書桌會一張一張地增加或減少。最少 3 人，最多為螢幕寬度放得下的數量（Full HD 為 8 人，縮小檢視為 10 人）。也可以用 `Ctrl` + `+` / `-` 調整。 |
| 點擊前往工作階段 | 在「實際工作階段」中點擊角色，就會前往該工作階段。詳細行為請見下表。 |
| 12 個角色 · 隨機分配 (0.3) | 從 4 個增加到 12 個。新的工作階段出現時，會從目前不在畫面上的角色中隨機挑選一個。只有 12 個角色全部在用時才會重複，角色一旦決定，在應用程式執行期間都保持不變。「動作預覽」每次開啟時也會重新洗牌。產生紀錄請見 `ART_PROMPTS.md`。 |
| 語言選擇 (0.3.1) | 安裝時從 7 種語言（한국어 · English · 日本語 · ไทย · Bahasa Indonesia · 简体中文 · 繁體中文）中選擇。一開始會選取 Windows 的顯示語言。安裝後，在視窗上按右鍵 → 「語言 (Language)」即可變更。開始功能表中的名稱也會跟著語言改變：韓文為「작은 작업실」，其他語言為「DeskMates」。 |
| 請求許可的姿勢 (0.3.2) | Claude Code 跳出詢問能否使用工具的許可確認視窗時，該工作階段的角色會用雙手舉起文件揮動，對話框也會變成「請求許可」。如果是提問視窗，角色會舉手並顯示「?」。這兩種狀態都會坐在其他工作階段前面的位置。 |

## 畫面

所有小工具截圖都是在「動作預覽」（範例工作階段）中拍攝的。在「實際工作階段」中，坐在這些位置上的是目前開啟的 Claude Code · Codex 工作階段。

| 縮小檢視 | 3 人寬度 · 換頁 |
| --- | --- |
| ![縮小檢視](docs/screenshot-compact.png) | ![3 人寬度](docs/screenshot-3desks.png) |

12 個角色與五格（工作中 · 完成時舉手 · 休息中 · 請求許可的兩個畫面）：

![12 個角色](docs/characters.png)

請求許可的姿勢每 0.54 秒在兩個畫面之間切換：

![請求許可](docs/permission.gif)

安裝視窗（在最上方選擇語言）：

![安裝視窗](docs/setup-zh-Hant.png)

## 安裝與解除安裝

- 執行 `DeskMates-Setup-0.3.5.exe`，按下「安裝」。不需要系統管理員權限，只安裝到目前的使用者帳戶。
  - 在最上方選擇語言。選擇後安裝視窗會立刻切換成該語言，小工具也會以該語言開啟。
  - 安裝位置：`%LOCALAPPDATA%\Programs\DeskMates`
  - 一定會建立開始功能表捷徑「DeskMates」（韓文為「작은 작업실」）。桌面捷徑與「Windows 啟動時自動執行」可以自行選擇。
  - 如果有正在執行的 DeskMates（包括舊版本），會先詢問是否關閉。兩個版本不會同時執行。
- 解除安裝：Windows 設定 → 應用程式 → 已安裝的應用程式 → 「DeskMates」（韓文為「작은 작업실 (DeskMates)」） → 解除安裝。會刪除捷徑、程式資料夾與設定（`HKCU\Software\DeskMates`）。
- 如果已安裝舊版本，會覆寫同一個資料夾並升級為 0.3.5。重新安裝時也會覆寫，桌面捷徑與自動執行的選項會以目前狀態作為預設值。
- 執行檔沒有數位簽章，因此從網路或通訊軟體收到的檔案可能會被 Windows SmartScreen 警告。請按「其他資訊 → 仍要執行」繼續。

## 點擊後會去哪裡

| 工作階段 | 行為 |
| --- | --- |
| Claude Code · Windows Terminal | 把該終端機視窗帶到最前面，並選取標題與工作階段名稱相符的分頁。 |
| Claude Code · VS Code · Cursor | 把啟動該工作階段的編輯器視窗帶到最前面。若有多個視窗，會選擇標題中含有工作資料夾名稱的那個。 |
| Claude 桌面應用程式 | 把 Claude 應用程式視窗帶到最前面。 |
| Claude Code · 背景工作階段 (0.3.4) | 這類工作階段沒有視窗，因此會在新的終端機分頁中用 `claude attach <작업 번호>` 開啟。分頁標題為「工作階段標題 · 工作編號」。如果已有終端機開啟了該工作階段，就直接切換到那個分頁，不會再開新的。 |
| Codex | 透過 `codex://threads/<스레드 번호>` 在 Codex 桌面應用程式中開啟該對話串。應用程式未執行時，會先啟動再開啟。 |

結果會在下方欄位（縮小檢視時為上方顯示工作階段數量的位置）顯示 6 秒。找不到視窗時不會移動，而是顯示工作資料夾。使用鍵盤時，按 `←` / `→` 選擇，按 `Enter` 前往。在「動作預覽」中，點擊只會改變姿勢，不會前往。

## 會記住的設定

人數、視窗位置、縮小檢視、「置頂」與語言會儲存在 `HKCU\Software\DeskMates`，下次啟動時原樣還原。若儲存的位置在目前連接的螢幕之外，視窗會移到右下角。應用程式已在執行時，再從開始功能表啟動不會另開一個，而是把顯示中的視窗帶到最前面。

## 實際偵測範圍

| 對象 | 讀取的資料 | 可顯示的狀態 |
| --- | --- | --- |
| Claude Code | `~/.claude/sessions/*.json`、該工作階段的專案記錄檔 | 比對正在執行的處理程序與其啟動時間後，顯示工作中 / 完成 / 等待。從 0.3.2 起，許可確認視窗顯示為「請求許可」，提問視窗顯示為「等待輸入」。從 0.3.3 起，轉到背景的工作階段會與原本的終端機合併為一個座位（狀態取自背景工作，點擊後切換到原本的終端機分頁），為下一個工作預先啟動的空處理程序不再計入。從 0.3.4 起，沒有人在看的（`unwatched`）背景工作階段在等待時會離開座位，開始工作或出現請求許可 · 提問時會重新坐下（剛完成後的 3 分鐘內會舉著手顯示）。從 0.3.5 起，Claude 回覆結束後自己啟動的背景命令仍在執行的狀態（`shell`）視為「工作中」（命令結束後 Claude 會繼續工作）。 |
| Codex | `~/.codex/sessions/**/*.jsonl`、`session_index.jsonl` | 從最近 48 小時內變更、最多 48 個記錄檔中讀取任務開始 / 完成 / 中斷 / 輸入要求。 |

只讀取本機檔案，不透過網路傳送任何內容，也不會修改 Claude · Codex 的設定與記錄檔。前往功能也只是把視窗帶到最前面、開啟 Codex 網址，或用 `claude attach` 開啟背景工作階段，不會對工作階段送出輸入。目前還不偵測 Codex 的核准請求。

## 檔案與開發

- `src/Monitor.cs`：狀態判定與唯讀的記錄檔收集。0.2 加入了 Claude 工作階段的處理程序編號 · 工作階段名稱 · 啟動位置。0.3.2 加入了 Claude 的請求許可與等待回答。0.3.3 加入了 Claude 背景工作階段的合併。
- `src/Window.cs`：小工具畫面。兩側拖曳（用視窗訊息 `WM_NCHITTEST` · `WM_SIZING` 對齊整張書桌）、森林背景左右鏡像拼接、點擊前往、視窗測試（`--ui-test`）。
- `src/Navigator.cs`：尋找工作階段的視窗並切換過去。依主控台的擁有者視窗 → 父處理程序的視窗 → 標題相符的終端機視窗的順序尋找。0.3.4 加入了用 `claude attach` 開啟沒有視窗的背景工作階段。
- `src/Settings.cs`：儲存視窗設定。
- `src/L10n.cs`、`assets/strings.json`：7 種語言的介面文字。所有文字都集中在 `assets/strings.json` 這一個檔案中，同時放進應用程式與安裝程式。要新增語言，就在這個檔案中補上對應項目。
- `src/Tests.cs`：78 個迴歸測試（0.1 的 22 個 + 0.2 的座位計算 · Codex 網址 · 工作階段資訊 13 個 + 0.3 的隨機分配 5 個 + 0.3.1 的翻譯 10 個 + 0.3.2 的請求許可 10 個 + 0.3.3 的工作階段判定 6 個 + 0.3.4 的開啟與隱藏背景工作階段 10 個 + 0.3.5 的 shell 狀態判定 2 個）。
- `installer/Setup.cs`、`installer/app.manifest`：安裝與解除安裝程式。資訊清單可避免 Windows 因檔名中的「Setup」而要求系統管理員權限。
- `tools/make_icon.ps1`：從舉手的銀髮角色那一格產生 `assets/app.ico`（以 Windows PowerShell 5.1 執行）。
- `tools/compose_atlas.py`：把原有的 4 人圖集（`assets/characters_base4.png`）與新的 4 × 3 圖集依書桌位置對齊，合成一張（`assets/characters.png`）。應用程式依圖集寬度計算角色數量。
- `tools/add_rows.py`：把新畫的 4 × 3 圖集中選出的列，作為圖集的第 4 · 5 列（請求許可的兩個畫面）加上。每個角色都依其原有三格的書桌大小與位置對齊，所以換姿勢時書桌不會移動。
- `tools/make_docs_pictures.py`：用圖集產生 `docs/characters.png`（所有姿勢）與 `docs/permission.gif`（請求許可的動作）。
- `tools/check_translations.py`：比對 6 個翻譯版 README 是否與原文結構一致（行內程式碼 · 連結 · 表格 · 清單 · 數字）。修改 README 時，請一併修改翻譯版並執行此檢查。

用 `pwsh -File .\build.ps1` 在 `dist\` 中產生應用程式與安裝程式。加上 `-Test` 會一併執行迴歸測試與視窗測試。診斷命令為 `DeskMates.exe --diagnose <파일>`、`--locate <pid> <파일> [세션 이름]`、`--snapshot <파일> [책상 수]`。

## 作者的書

| 書 | 內容 |
| --- | --- |
| 📖 《遊戲策劃實務即用的 AI·Claude Code 活用法》（韓文原版『게임 기획 실무에서 바로 쓰는 AI·클로드 코드 활용법』，BOOKK，2026） | 以實際工作案例整理在遊戲企劃實務中運用 AI 與 Claude Code 的方法。繁體中文版全文可在 [GitHub](https://github.com/eremes81/game-design-ai-practice-zh-hant) 免費閱讀。韓文原版：[YES24 電子書](https://www.yes24.com/product/goods/192113087) · [PDF 電子書](https://bookk.co.kr/bookStore/6a2c8a6fd9d0a3ee9fe4c9eb)· [紙本書](https://bookk.co.kr/bookStore/6a298be0ff49b1a6034c7703)（BOOKK） |
| 📕 『직장인을 위한 AI 업무 설계의 기술』（Hanbit Media，2026，韓文） | 寫給非開發人員上班族的 AI 工作設計書。購買：[YES24](https://www.yes24.com/product/goods/196815993) |

## 授權條款

MIT。請參閱 [LICENSE](LICENSE)。角色與背景圖片以 AI 影像生成工具製作，產生紀錄請見 [ART_PROMPTS.md](ART_PROMPTS.md)。
