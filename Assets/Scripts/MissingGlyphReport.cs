using System.Text;
using TMPro;
using UnityEngine;

namespace CjkFallbackDemo
{
    /// <summary>
    /// Development helper: logs characters in a string that neither the font asset nor its fallbacks can draw.
    /// Run it over your localization tables in a test scene or CI-style editor test.
    /// </summary>
    public static class MissingGlyphReport
    {
        /// <summary>Returns how many distinct characters cannot be drawn; missingChars lists them.</summary>
        public static int CountMissing(TMP_FontAsset font, string text, out string missingChars)
        {
            var missing = new StringBuilder();
            if (font != null && !string.IsNullOrEmpty(text))
            {
                foreach (char c in text)
                {
                    if (char.IsWhiteSpace(c) || char.IsControl(c)) continue;
                    // searchFallbacks: true, tryAddCharacter: true (lets a dynamic fallback add it before we judge)
                    if (!font.HasCharacter(c, true, true) && missing.ToString().IndexOf(c) < 0)
                        missing.Append(c);
                }
            }
            missingChars = missing.ToString();
            return missing.Length;
        }

        public static bool Check(TMP_FontAsset font, string text)
        {
            if (font == null || string.IsNullOrEmpty(text)) return true;
            string missing;
            if (CountMissing(font, text, out missing) == 0) return true;
            Debug.LogWarning("[MissingGlyphReport] '" + text + "' has glyphs that cannot be rendered: " + missing);
            return false;
        }
    }
}
