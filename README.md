# Unity 中文字變方框（□□□）的修法：TextMeshPro 動態替代字型

做中文化的時候很常遇到這個問題：翻譯表裡的中文，到了 TextMeshPro 上全部變成空心方框，或是直接不見。原因通常是主要字型只收了拉丁字母，沒有中文字。這個專案是我整理的兩種解法，附一個可以直接跑的 demo。

## 方法 A：動態 CJK 替代字型（建議先試這個）

1. 下載一套可以內嵌的中文字型，例如 Noto Sans TC（SIL Open Font License 1.1），放到 `Assets/Fonts/`，授權檔也一起放在旁邊。
2. 把 `Assets/Scripts/*.cs` 複製到你的專案。
3. 在第一個場景放一個 GameObject，掛上 `CjkFallbackInstaller`。把字型拖到 *Cjk Source Font*；*Primary Font* 留空的話會用 TMP 的預設字型。
4. 想順便檢查的話，可以在 *Sample Strings* 填幾段文字，還畫不出來的字 `MissingGlyphReport` 會寫進 Console。

這樣做不用自己維護字圖集，打包出來的檔案也不會因為事先塞幾千個字而變大，之後翻譯新增的字也能直接顯示。缺點是每個字第一次出現時要在執行期間畫進圖集，第一次用到可能會有一點點卡頓，而且字型檔會跟著打包（看字型大約 5 到 15 MB）。

## 方法 B：靜態子集字圖集（主機平台或檔案大小很嚴的時候用）

1. `python3 tools/extract_chars.py Localization/zh-TW.json > characters.txt`
2. 打開 *Window ▸ TextMeshPro ▸ Font Asset Creator*，來源字型選你的中文字型，*Character Set* 選 *Characters from File* 並指定 `characters.txt`，圖集設 2048²、模式選 *SDFAA*，按 *Generate* 後存成字型資產。
3. 把這個資產加到主要字型的 *Fallback Font Asset List*（或 *Project Settings ▸ TextMeshPro ▸ Settings ▸ Fallback Font Assets*）。
4. 翻譯之後如果加了新的字，要重跑第 1、2 步，最好寫進出版本前的檢查清單。

## 實際做中文化時踩過的地方

- 對話和所有 UI 文字都要檢查，不要只看選單。只要漏一個字（例如比較少見的「祕」），那個字還是會變方框。
- 同一句裡中英文混在一起時，在英文或數字和中文之間加一個半形空格會比較好讀。
- 換行要把 *Wrapping* 打開，中文句子裡盡量不要手動加 \n。TMP 可以在任兩個中文字之間斷行，所以要留意標點，不要讓「。，！」出現在行首。
- Windows 和 macOS 的系統字型在 Android、iOS 和主機上不存在，一定要自己附字型。

## 測試結果

2026 年 12 月 10 日在 Unity 6000.3.27f1（Unity 6.3，內建渲染管線，TextMeshPro 來自 `com.unity.ugui` 2.0.0）編譯並實際跑過，是 Windows 64 位元 Mono 版本，機器是 Intel Iris Xe 筆電。demo 的程式沒有編譯錯誤。

那次的結果記在 `evidence/results.txt`：用 TMP 預設字型 *LiberationSans SDF* 時，`MissingGlyphReport` 找到 **39** 個畫不出來的字（畫面上是方框）；呼叫 `CjkFallbackInstaller.Install()` 之後變成 **0** 個，執行期間有 40 個中文字被畫進動態圖集。

修改前後的截圖和一段 39 秒的錄影放在這裡：https://jun-localization.wuyoung877.workers.dev/unity-cjk-fix （截圖：/img/unity-cjk-before.png、/img/unity-cjk-after.png，影片：/img/unity-cjk-before-after.mp4）。

還沒重新測過的部分：使用獨立 `com.unity.textmeshpro` 3.x 套件的 Unity 2021/2022（API 名稱一樣，但要先確認）、手機和主機版本，以及 URP/HDRP。`tools/extract_chars.py` 有拿 Pixel Dungeon 案例的範例翻譯實際跑過。

## 自己跑 demo

1. 先取得字型（沒有放進 git）：執行 `tools/get-font.ps1`（Windows）或 `tools/get-font.sh`，會把 *NotoSansTC-Regular.otf* 下載到 `Assets/Fonts/`。要在打開專案**之前**做，字型才會沿用已經提交的 `.meta` 裡的 GUID。
2. 用 Unity 6000.3.x 開啟這個資料夾（Hub ▸ Add project from disk），或用 batchmode：
   - `Unity -batchmode -projectPath . -executeMethod CjkFallbackDemo.EditorTools.DemoBuilder.ImportTmpEssentials -logFile import.log`（不要加 `-quit`，TMP Essential Resources 匯入完它會自己結束）
   - `Unity -batchmode -quit -projectPath . -executeMethod CjkFallbackDemo.EditorTools.DemoBuilder.BuildDemo -logFile build.log`（建立 `Assets/Scenes/Demo.unity`，並打包出 `Build/CjkFallbackDemo.exe`）
3. 執行 `Build/CjkFallbackDemo.exe -captureDir capture`：它會先畫標題，再畫修改前的畫面，接著呼叫 `CjkFallbackInstaller.Install()`，畫修改後的畫面，寫出 `title.png`、`before.png`、`after.png`、打字過程的影格和 `results.txt`，然後關閉。

## 檔案

- `Assets/Scripts/CjkFallbackInstaller.cs`：修正本身（動態替代字型）。`Install()` 是公開的，`installOnAwake` 預設開啟。
- `Assets/Scripts/MissingGlyphReport.cs`：檢查字型涵蓋範圍的工具，有 `Check()` 和 `CountMissing()`。
- `Assets/Scripts/DemoCapture.cs`：只有 demo 用，把修改前後的畫面存成 PNG/JPG。
- `Assets/Editor/DemoBuilder.cs`：只有 demo 用，負責 batchmode 匯入、建立場景和打包。
- `tools/extract_chars.py`：列出方法 B 需要的不重複字元。

## 授權

- 這個 repo 裡的程式碼：MIT。
- **Noto Sans TC**（`Assets/Fonts/NotoSansTC-Regular.otf`，由 `tools/get-font.*` 從 github.com/notofonts/noto-cjk 下載）著作權屬於 Google / Adobe，授權是 **SIL Open Font License 1.1**，完整條文在 `Assets/Fonts/OFL.txt`。OFL 允許把字型包進遊戲和 App，商業用途也可以；但字型本身不能單獨拿來賣，修改過的版本也不能沿用保留名稱「Noto」。
- TextMeshPro Essential Resources（LiberationSans）是設定時從 Unity 的套件匯入的，這裡沒有再散布。
