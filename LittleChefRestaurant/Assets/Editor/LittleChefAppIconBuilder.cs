using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace LittleChefRestaurant.EditorTools
{
    /// <summary>
    /// Safely applies the original Little Chef Restaurant Android app icon / logo
    /// and provides a one-click safe Android Test APK builder that NEVER overwrites
    /// scenes, Phase 3-7 assets, or Options A-D enhancements!
    /// </summary>
    public static class LittleChefAppIconBuilder
    {
        private const string IconAssetPath = "Assets/Art/UI/app_icon_little_chef.png";
        private const string MainMenuScenePath = "Assets/Scenes/MainMenu.unity";
        private const string RestaurantScenePath = "Assets/Scenes/Restaurant.unity";
        private const string TestApkPath = "Builds/Android/LittleChefRestaurant_Test.apk";

        [MenuItem("Little Chef/Polish: Apply Game App Icon (Android)", false, 90)]
        public static void ApplyAppIcon()
        {
            Texture2D iconTex = ImportSharpIcon(IconAssetPath);
            if (iconTex == null)
            {
                Debug.LogError("App icon PNG not found at " + IconAssetPath);
                return;
            }

            // Default fallback icon (used by Editor / Desktop / Android fallback)
            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { iconTex }, IconKind.Application);

            // Android Legacy + Round + Adaptive icons (clean full-bleed edge-to-edge!)
            AssignPlatformIcons(NamedBuildTarget.Android, BuildTargetGroup.Android, iconTex);

            AssetDatabase.SaveAssets();
            Debug.Log("Little Chef Restaurant app icon applied cleanly to Android & Default icons!");
        }

        private static Texture2D ImportSharpIcon(string assetPath)
        {
            string fullPath = Path.Combine(Application.dataPath, assetPath.Substring("Assets/".Length));
            if (!File.Exists(fullPath)) return null;

            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            TextureImporter ti = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (ti != null)
            {
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.alphaIsTransparency = true;
                ti.mipmapEnabled = false;
                ti.maxTextureSize = 1024;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                ti.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
        }

        private static void AssignPlatformIcons(NamedBuildTarget target, BuildTargetGroup group, Texture2D tex)
        {
            PlatformIconKind[] kinds = PlayerSettings.GetSupportedIconKinds(target);
            foreach (PlatformIconKind kind in kinds)
            {
                PlatformIcon[] icons = PlayerSettings.GetPlatformIcons(group, kind);
                if (icons == null || icons.Length == 0) continue;

                for (int i = 0; i < icons.Length; i++)
                {
                    int layerCount = Mathf.Max(1, icons[i].maxLayerCount);
                    Texture2D[] layers = new Texture2D[layerCount];
                    layers[0] = tex;
                    icons[i].SetTextures(layers);
                }

                PlayerSettings.SetPlatformIcons(group, kind, icons);
            }
        }

        [MenuItem("Little Chef/Build: Build Android Test APK (Safe — All Features)", false, 91)]
        public static void BuildSafeAndroidTestApk()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
            {
                EditorUtility.DisplayDialog(
                    "Android Module Missing",
                    "Android Build Support is not installed in this Unity version. Install it in Unity Hub -> Installs -> Add Modules -> Android Build Support.",
                    "OK"
                );
                return;
            }

            ApplyAppIcon();

            PlayerSettings.companyName = "LittleChefStudio";
            PlayerSettings.productName = "Little Chef Restaurant";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.littlechef.restaurant");
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToLandscapeLeft = false;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.Android.forceInternetPermission = false;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

            string dir = Path.GetDirectoryName(TestApkPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            EditorUserBuildSettings.buildAppBundle = false;
            EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC;

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { MainMenuScenePath, RestaurantScenePath },
                locationPathName = TestApkPath,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = BuildOptions.Development // Keeps DEV test menu active for phone testing!
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result == BuildResult.Succeeded)
            {
                string fullPath = Path.GetFullPath(TestApkPath);
                Debug.Log($"Safe Android Test APK built! {fullPath} ({report.summary.totalSize / (1024 * 1024):0.0} MB)");
                EditorUtility.RevealInFinder(fullPath);
            }
            else
            {
                Debug.LogError($"Android Test APK build finished with result: {report.summary.result}. Check Console above for details.");
            }
        }
    }
}
