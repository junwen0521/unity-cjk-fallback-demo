using System;
using System.Collections;
using System.IO;
using System.Text;
using TMPro;
using UnityEngine;

namespace CjkFallbackDemo
{
    /// <summary>
    /// Demo-only: renders the scene to a RenderTexture and saves a title card, a "before" state (default TMP font only)
    /// and an "after" state (CjkFallbackInstaller.Install() called), plus typing-animation frames for a video.
    /// Run the player with -captureDir PATH. Quits when done.
    /// </summary>
    public class DemoCapture : MonoBehaviour
    {
        public Camera cam;
        public TMP_Text tagLabel;
        public TMP_Text body;
        public TMP_Text status;
        public TMP_Text footer;
        public CjkFallbackInstaller installer;
        [TextArea(4, 10)] public string bodyText;
        public int width = 1280;
        public int height = 720;
        public int framesPerChar = 2;

        private string outDir;
        private RenderTexture rt;
        private Texture2D tex;
        private readonly StringBuilder log = new StringBuilder();

        private static string GetArg(string name)
        {
            string[] a = Environment.GetCommandLineArgs();
            for (int i = 0; i < a.Length - 1; i++)
                if (a[i] == name) return a[i + 1];
            return null;
        }

        private IEnumerator Start()
        {
            outDir = GetArg("-captureDir") ?? Path.Combine(Application.dataPath, "..", "capture");
            Directory.CreateDirectory(Path.Combine(outDir, "frames"));
            rt = new RenderTexture(width, height, 24);
            cam.targetTexture = rt;
            tex = new Texture2D(width, height, TextureFormat.RGB24, false);

            log.AppendLine("unityVersion=" + Application.unityVersion);
            log.AppendLine("platform=" + Application.platform);
            log.AppendLine("gpu=" + SystemInfo.graphicsDeviceName + " (" + SystemInfo.graphicsDeviceType + ")");
            log.AppendLine("utc=" + DateTime.UtcNow.ToString("o"));

            TMP_FontAsset primary = body.font;
            string footerText = "Unity " + Application.unityVersion + "  |  TextMeshPro  |  Windows player build  |  " + SystemInfo.graphicsDeviceName;
            footer.text = footerText;

            // Title card
            tagLabel.text = "UNITY CJK FALLBACK DEMO";
            tagLabel.color = new Color(0.55f, 0.75f, 1f);
            body.text = "Chinese (zh-TW) text in TextMeshPro\n\nBefore: default font only\nAfter: CjkFallbackInstaller + Noto Sans TC";
            body.maxVisibleCharacters = 99999;
            status.text = "Real render from a compiled Unity player, not a mock-up.";
            yield return Capture("title.png", false);

            // BEFORE
            string miss;
            int before = MissingGlyphReport.CountMissing(primary, bodyText, out miss);
            log.AppendLine("before.fonts=" + primary.name + " (+" + primary.fallbackFontAssetTable.Count + " fallback)");
            log.AppendLine("before.missingCount=" + before);
            log.AppendLine("before.missingChars=" + miss);
            tagLabel.text = "BEFORE  -  default TMP font (" + primary.name + ")";
            tagLabel.color = new Color(1f, 0.45f, 0.4f);
            status.text = "MissingGlyphReport: " + before + " distinct characters cannot be drawn (shown as boxes)";
            yield return Typing("before");
            yield return Capture("before.png", false);

            // AFTER
            bool ok = installer.Install();
            log.AppendLine("install=" + ok);
            body.SetAllDirty();
            body.ForceMeshUpdate(false, true);
            int after = MissingGlyphReport.CountMissing(primary, bodyText, out miss);
            log.AppendLine("after.missingCount=" + after);
            log.AppendLine("after.missingChars=" + miss);
            tagLabel.text = "AFTER  -  CjkFallbackInstaller.Install()  (Noto Sans TC, dynamic atlas)";
            tagLabel.color = new Color(0.45f, 0.95f, 0.55f);
            status.text = "MissingGlyphReport: " + after + " missing";
            yield return Typing("after");
            int glyphs = installer.CreatedFallback != null ? installer.CreatedFallback.characterTable.Count : -1;
            log.AppendLine("after.dynamicGlyphs=" + glyphs);
            status.text = "MissingGlyphReport: " + after + " missing  |  " + glyphs + " CJK glyphs rasterised at runtime";
            yield return Capture("after.png", false);

            File.WriteAllText(Path.Combine(outDir, "results.txt"), log.ToString());
            Application.Quit();
        }

        private IEnumerator Typing(string prefix)
        {
            int n = bodyText.Length;
            body.text = bodyText;
            int f = 0;
            for (int i = 0; i <= n; i++)
            {
                body.maxVisibleCharacters = i;
                for (int k = 0; k < framesPerChar; k++)
                    yield return Capture("frames/" + prefix + "_" + (f++).ToString("D4") + ".jpg", true);
            }
            body.maxVisibleCharacters = 99999;
            log.AppendLine(prefix + ".frames=" + f);
        }

        private IEnumerator Capture(string name, bool jpg)
        {
            yield return new WaitForEndOfFrame();
            RenderTexture prev = RenderTexture.active;
            RenderTexture.active = rt;
            tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            tex.Apply(false);
            RenderTexture.active = prev;
            byte[] bytes = jpg ? tex.EncodeToJPG(92) : tex.EncodeToPNG();
            File.WriteAllBytes(Path.Combine(outDir, name), bytes);
        }
    }
}
