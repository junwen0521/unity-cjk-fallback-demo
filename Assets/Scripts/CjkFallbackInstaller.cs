using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace CjkFallbackDemo
{
    /// <summary>
    /// Adds a dynamically populated CJK font as a fallback to your primary TextMeshPro font,
    /// so Chinese characters that are missing from the primary atlas render instead of showing as boxes.
    /// Put this on any GameObject in your first scene (it runs in Awake, before UI text is built),
    /// or untick installOnAwake and call Install() yourself.
    ///
    /// Note: in Editor Play Mode the fallback list of the primary font asset is changed in memory; Unity may
    /// mark the asset dirty. In a player build the change only lives for the session.
    /// </summary>
    public class CjkFallbackInstaller : MonoBehaviour
    {
        [Tooltip("A CJK TTF/OTF placed in Assets/Fonts, e.g. Noto Sans TC (SIL Open Font License). Must stay in the build.")]
        public Font cjkSourceFont;

        [Tooltip("The TMP font asset your UI uses. Leave empty to use TMP_Settings.defaultFontAsset.")]
        public TMP_FontAsset primaryFont;

        [Tooltip("Sampling size used when glyphs are rasterised into the dynamic atlas.")]
        public int samplingPointSize = 72;

        [Tooltip("Install automatically in Awake. Untick to call Install() from your own code.")]
        public bool installOnAwake = true;

        [Tooltip("Optional: strings to check at startup; any character still missing is logged.")]
        [TextArea] public string[] sampleStrings;

        /// <summary>The dynamic fallback font asset created by Install(), or null before that.</summary>
        public TMP_FontAsset CreatedFallback { get; private set; }

        private void Awake()
        {
            if (installOnAwake) Install();
        }

        /// <summary>Creates the dynamic CJK font asset and appends it to the primary font's fallback list. Safe to call twice.</summary>
        public bool Install()
        {
            if (CreatedFallback != null) return true;

            if (cjkSourceFont == null)
            {
                Debug.LogError("[CjkFallbackInstaller] Assign a CJK source font first.");
                return false;
            }

            TMP_FontAsset primary = primaryFont != null ? primaryFont : TMP_Settings.defaultFontAsset;
            if (primary == null)
            {
                Debug.LogError("[CjkFallbackInstaller] No primary TMP font asset found.");
                return false;
            }

            // Dynamic atlas: glyphs are added on demand, so the build does not carry thousands of unused characters.
            TMP_FontAsset cjk = TMP_FontAsset.CreateFontAsset(
                cjkSourceFont,
                samplingPointSize,
                9,                          // atlas padding
                GlyphRenderMode.SDFAA,
                1024, 1024,
                AtlasPopulationMode.Dynamic,
                true);                      // multi-atlas support: a new texture is added when one is full

            if (cjk == null)
            {
                Debug.LogError("[CjkFallbackInstaller] CreateFontAsset failed. Is 'Include Font Data' enabled on the font importer?");
                return false;
            }

            cjk.name = cjkSourceFont.name + " (dynamic fallback)";

            if (primary.fallbackFontAssetTable == null)
                primary.fallbackFontAssetTable = new List<TMP_FontAsset>();

            if (!primary.fallbackFontAssetTable.Contains(cjk))
                primary.fallbackFontAssetTable.Add(cjk);

            CreatedFallback = cjk;
            Debug.Log("[CjkFallbackInstaller] Added '" + cjk.name + "' as fallback of '" + primary.name + "'.");

            if (sampleStrings != null)
                foreach (string s in sampleStrings)
                    MissingGlyphReport.Check(primary, s);
            return true;
        }
    }
}
