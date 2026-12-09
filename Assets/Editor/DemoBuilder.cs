using System;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace CjkFallbackDemo.EditorTools
{
    /// <summary>Batchmode entry points used to build the demo. See README.</summary>
    public static class DemoBuilder
    {
        const string LiberationPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";
        const string CjkFontPath = "Assets/Fonts/NotoSansTC-Regular.otf";
        const string ScenePath = "Assets/Scenes/Demo.unity";

        const string BodyText = "歡迎來到像素地牢！\n你撿起了一把生鏽的短劍。\n「小心，前方有鼠王出沒。」\n生命值 20/20　金幣 35　深度 3";

        public static void ImportTmpEssentials()
        {
            foreach (string pkg in new[] { "com.unity.ugui", "com.unity.textmeshpro" })
            {
                var info = UnityEditor.PackageManager.PackageInfo.FindForAssetPath("Packages/" + pkg);
                if (info == null) continue;
                string file = Path.Combine(info.resolvedPath, "Package Resources", "TMP Essential Resources.unitypackage");
                Debug.Log("[DemoBuilder] package " + pkg + " " + info.version + " -> " + file + " exists=" + File.Exists(file));
                if (!File.Exists(file)) continue;
                // ImportPackage is asynchronous: run this method WITHOUT -quit; it exits when the import finishes.
                AssetDatabase.importPackageCompleted += name =>
                {
                    AssetDatabase.Refresh();
                    bool ok = File.Exists(LiberationPath);
                    Debug.Log("[DemoBuilder] TMP Essential Resources imported (" + name + "), LiberationSans SDF present=" + ok);
                    EditorApplication.Exit(ok ? 0 : 3);
                };
                AssetDatabase.importPackageFailed += (name, err) =>
                {
                    Debug.LogError("[DemoBuilder] import failed: " + err);
                    EditorApplication.Exit(4);
                };
                AssetDatabase.ImportPackage(file, false);
                return;
            }
            throw new Exception("[DemoBuilder] TMP Essential Resources.unitypackage not found");
        }

        static TMP_Text MakeText(Transform parent, string name, TMP_FontAsset font, float size, Color color,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax, TextAlignmentOptions align)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rtf = (RectTransform)go.transform;
            rtf.anchorMin = anchorMin; rtf.anchorMax = anchorMax;
            rtf.offsetMin = offsetMin; rtf.offsetMax = offsetMax;
            var t = go.AddComponent<TextMeshProUGUI>();
            t.font = font;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.textWrappingMode = TextWrappingModes.Normal;
            return t;
        }

        public static void BuildDemo()
        {
            var primary = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(LiberationPath);
            if (primary == null) throw new Exception("[DemoBuilder] missing " + LiberationPath);
            var cjkFont = AssetDatabase.LoadAssetAtPath<Font>(CjkFontPath);
            if (cjkFont == null) throw new Exception("[DemoBuilder] missing " + CjkFontPath);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.09f, 0.10f, 0.14f);
            cam.orthographic = true;

            var canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = 5;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = 0.5f;

            var tr = canvasGo.transform;
            var tag = MakeText(tr, "Tag", primary, 30, Color.white, new Vector2(0, 1), new Vector2(1, 1), new Vector2(80, -110), new Vector2(-80, -40), TextAlignmentOptions.TopLeft);
            tag.fontStyle = FontStyles.Bold;
            var body = MakeText(tr, "Body", primary, 48, Color.white, new Vector2(0, 0), new Vector2(1, 1), new Vector2(110, 190), new Vector2(-110, -150), TextAlignmentOptions.TopLeft);
            body.lineSpacing = 20;
            var status = MakeText(tr, "Status", primary, 24, new Color(1f, 0.9f, 0.55f), new Vector2(0, 0), new Vector2(1, 0), new Vector2(80, 90), new Vector2(-80, 140), TextAlignmentOptions.BottomLeft);
            var footer = MakeText(tr, "Footer", primary, 18, new Color(0.6f, 0.65f, 0.75f), new Vector2(0, 0), new Vector2(1, 0), new Vector2(80, 30), new Vector2(-80, 65), TextAlignmentOptions.BottomLeft);

            var installerGo = new GameObject("CjkFallbackInstaller");
            var installer = installerGo.AddComponent<CjkFallbackInstaller>();
            installer.cjkSourceFont = cjkFont;
            installer.primaryFont = primary;
            installer.installOnAwake = false; // the demo calls Install() between the before and after captures

            var runner = new GameObject("DemoCapture").AddComponent<DemoCapture>();
            runner.cam = cam; runner.tagLabel = tag; runner.body = body; runner.status = status; runner.footer = footer;
            runner.installer = installer;
            runner.bodyText = BodyText;

            Directory.CreateDirectory("Assets/Scenes");
            if (!EditorSceneManager.SaveScene(scene, ScenePath)) throw new Exception("[DemoBuilder] could not save scene");
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };

            PlayerSettings.companyName = "Jun Localization";
            PlayerSettings.productName = "CjkFallbackDemo";
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.resizableWindow = false;
            PlayerSettings.runInBackground = true;
            AssetDatabase.SaveAssets();

            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = "Build/CjkFallbackDemo.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            });
            Debug.Log("[DemoBuilder] build result=" + report.summary.result + " size=" + report.summary.totalSize + " errors=" + report.summary.totalErrors);
            if (report.summary.result != BuildResult.Succeeded) throw new Exception("[DemoBuilder] Build failed");
        }
    }
}
