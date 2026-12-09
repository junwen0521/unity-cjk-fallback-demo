# Unity CJK fallback demo (TextMeshPro) — fixes Chinese text showing as □□□

**Symptom:** Chinese strings from your localization table show as empty boxes (or nothing) in TextMeshPro, because the font asset only has Latin glyphs.

## Option A – dynamic CJK fallback (fastest, recommended first)
1. Download a CJK font you may embed, e.g. *Noto Sans TC* (SIL Open Font License 1.1) and put it at `Assets/Fonts/`. Keep the licence file next to it.
2. Copy `Assets/Scripts/*.cs` into your project.
3. Add `CjkFallbackInstaller` to a GameObject in your first scene. Drag the font into *Cjk Source Font*; leave *Primary Font* empty to use TMP's default font.
4. Optionally list a few strings in *Sample Strings*; any character that still cannot be drawn is logged by `MissingGlyphReport`.

Pros: no atlas to maintain, build stays small, new strings just work. Cons: glyphs are rasterised at runtime the first time they appear (a tiny hitch on first use), and the font file ships in the build (≈ 5–15 MB depending on the font).

## Option B – static subset atlas (best for consoles / strict size budgets)
1. `python3 tools/extract_chars.py Localization/zh-TW.json > characters.txt`
2. *Window ▸ TextMeshPro ▸ Font Asset Creator*, source font = your CJK font, *Character Set = Characters from File*, pick `characters.txt`, atlas 2048², mode *SDFAA*, click *Generate*, save the asset.
3. Add that asset to your primary font's *Fallback Font Asset List* (or *Project Settings ▸ TextMeshPro ▸ Settings ▸ Fallback Font Assets*).
4. Re-run step 1–2 whenever translators add new characters (put it in your build checklist).

## Notes from real localization work
- Check **all** dialogue/UI text, not only menus; one missing character (e.g. a rare 祕) still shows as a box.
- Keep Latin and Chinese in one string readable: add a half-width space between Latin terms/numbers and Chinese.
- Line-breaking: enable *Wrapping* and avoid manual \n inside Chinese sentences; TMP can break between any two CJK characters, so check kinsoku (don't start a line with 。，！).
- Windows/macOS system fonts are **not** available on Android/iOS/consoles. Always ship your own font.

## Status (tested)
- **Compiled and tested on 10 Dec 2026 in Unity 6000.3.27f1** (Unity 6.3, built-in render pipeline, TextMeshPro from `com.unity.ugui` 2.0.0), as a Windows 64-bit Mono player build running on an Intel Iris Xe laptop. No compiler errors in the demo scripts.
- Result of that run (`evidence/results.txt`): with the default TMP font *LiberationSans SDF* `MissingGlyphReport` found **39** characters it cannot draw (rendered as boxes); after `CjkFallbackInstaller.Install()` it found **0**, and 40 CJK glyphs were rasterised into the dynamic atlas at runtime.
- Before/after renders and a 39-second video of that run: https://jun-localization.wuyoung877.workers.dev/unity-cjk-fix (stills: /img/unity-cjk-before.png, /img/unity-cjk-after.png, video: /img/unity-cjk-before-after.mp4).
- Not re-tested: Unity 2021/2022 with the separate `com.unity.textmeshpro` 3.x package (same API names; check before promising), mobile/console builds, URP/HDRP.
- `tools/extract_chars.py` was run and verified on the sample translations of the Pixel Dungeon case study.

## Run the demo yourself
1. Get the font (not stored in git): run `tools/get-font.ps1` (Windows) or `tools/get-font.sh`, which downloads *NotoSansTC-Regular.otf* into `Assets/Fonts/`. Do this **before** opening the project so the font keeps its GUID from the committed `.meta`.
2. Open the folder with Unity 6000.3.x (Hub ▸ Add project from disk), or in batchmode:
   - `Unity -batchmode -projectPath . -executeMethod CjkFallbackDemo.EditorTools.DemoBuilder.ImportTmpEssentials -logFile import.log` (no `-quit`: it exits when the TMP Essential Resources import finishes)
   - `Unity -batchmode -quit -projectPath . -executeMethod CjkFallbackDemo.EditorTools.DemoBuilder.BuildDemo -logFile build.log` (creates `Assets/Scenes/Demo.unity` and builds `Build/CjkFallbackDemo.exe`)
3. Run `Build/CjkFallbackDemo.exe -captureDir capture`: it renders a title card, the *before* state, calls `CjkFallbackInstaller.Install()`, renders the *after* state, writes `title.png`, `before.png`, `after.png`, typing frames and `results.txt`, then quits.

## Files
- `Assets/Scripts/CjkFallbackInstaller.cs` – the fix (dynamic fallback; `Install()` is public, `installOnAwake` on by default).
- `Assets/Scripts/MissingGlyphReport.cs` – `Check()` / `CountMissing()` coverage helper.
- `Assets/Scripts/DemoCapture.cs` – demo only: before/after capture to PNG/JPG.
- `Assets/Editor/DemoBuilder.cs` – demo only: batchmode import, scene setup, player build.
- `tools/extract_chars.py` – unique-character list for a static subset atlas (Option B).

## Licences
- Scripts in this repository: MIT.
- **Noto Sans TC** (`Assets/Fonts/NotoSansTC-Regular.otf`, downloaded by `tools/get-font.*` from github.com/notofonts/noto-cjk) is © Google / Adobe and licensed under the **SIL Open Font License 1.1**; the full licence text is in `Assets/Fonts/OFL.txt`. The OFL allows bundling the font in games and apps, including commercial ones; the font itself may not be sold on its own, and a modified version must not use the reserved name "Noto".
- TextMeshPro Essential Resources (LiberationSans) are imported from Unity's package at setup time and are not redistributed here.
