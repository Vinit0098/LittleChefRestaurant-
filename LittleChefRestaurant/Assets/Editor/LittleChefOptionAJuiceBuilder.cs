using System.IO;
using LittleChefRestaurant.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LittleChefRestaurant.EditorTools
{
    /// <summary>
    /// Option A Enhancement: Adds the Juice FX Pack (flying Gold Coins, floating hearts/sparkles,
    /// rising steam puffs on hot food, soft button pop SFX on every button, and Stove/Fryer sizzle!).
    /// </summary>
    public static class LittleChefOptionAJuiceBuilder
    {
        private const string MainMenuScenePath = "Assets/Scenes/MainMenu.unity";
        private const string RestaurantScenePath = "Assets/Scenes/Restaurant.unity";

        [MenuItem("Little Chef/Enhancements/Option A: Add Juice Pack (Coins, Hearts & Steam)", false, 100)]
        public static void ApplyJuicePack()
        {
            GenerateFxSprites();
            AddButtonPopSfxToScene(MainMenuScenePath);
            AddJuiceLayerAndPopSfxToRestaurant();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Option A Juice Pack applied! Enjoy flying coins, hearts, sparkles, steam & bubbly button pops!");
        }

        private static void GenerateFxSprites()
        {
            SaveSprite("Assets/Art/UI/fx_heart.png", CreateHeartTexture(128, 128));
            SaveSprite("Assets/Art/UI/fx_sparkle.png", CreateSparkleTexture(128, 128));
            SaveSprite("Assets/Art/UI/fx_steam_puff.png", CreateSteamTexture(128, 128));
            AssetDatabase.Refresh();
        }

        private static void SaveSprite(string path, Texture2D tex)
        {
            string dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

            TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null)
            {
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.spritePixelsPerUnit = 100f;
                imp.mipmapEnabled = false;
                imp.alphaIsTransparency = true;
                imp.maxTextureSize = 256;
                TextureImporterPlatformSettings android = imp.GetPlatformTextureSettings("Android");
                android.overridden = true;
                android.name = "Android";
                android.maxTextureSize = 256;
                android.format = TextureImporterFormat.ASTC_6x6;
                imp.SetPlatformTextureSettings(android);
                imp.SaveAndReimport();
            }
        }

        private static Texture2D CreateHeartTexture(int w, int h)
        {
            Texture2D t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            t.SetPixels32(new Color32[w * h]);
            Color pink = new Color(0.98f, 0.34f, 0.50f, 1f);
            Color shine = new Color(1f, 0.72f, 0.80f, 0.9f);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float nx = (x - w * 0.5f) / (w * 0.36f);
                    float ny = (y - h * 0.44f) / (h * 0.36f);
                    float eq = Mathf.Pow(nx * nx + ny * ny - 1f, 3f) - nx * nx * ny * ny * ny;
                    if (eq <= 0f) t.SetPixel(x, y, pink);
                }
            }
            // Specular dot
            for (int y = 78; y < 94; y++)
                for (int x = 40; x < 56; x++)
                    if (Vector2.Distance(new Vector2(x, y), new Vector2(48, 86)) <= 7f)
                        t.SetPixel(x, y, shine);
            t.Apply();
            return t;
        }

        private static Texture2D CreateSparkleTexture(int w, int h)
        {
            Texture2D t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            t.SetPixels32(new Color32[w * h]);
            Color gold = new Color(1f, 0.86f, 0.24f, 1f);
            Color core = new Color(1f, 0.98f, 0.82f, 1f);
            float cx = w * 0.5f, cy = h * 0.5f;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = Mathf.Abs(x - cx) / 56f;
                    float dy = Mathf.Abs(y - cy) / 56f;
                    float star = Mathf.Pow(dx, 0.45f) + Mathf.Pow(dy, 0.45f);
                    if (star <= 0.72f) t.SetPixel(x, y, core);
                    else if (star <= 1.05f) t.SetPixel(x, y, gold);
                }
            }
            t.Apply();
            return t;
        }

        private static Texture2D CreateSteamTexture(int w, int h)
        {
            Texture2D t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            t.SetPixels32(new Color32[w * h]);
            Vector2[] puffs = { new Vector2(54, 54), new Vector2(76, 68), new Vector2(60, 86) };
            float[] radii = { 26f, 28f, 22f };
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float maxA = 0f;
                    for (int i = 0; i < puffs.Length; i++)
                    {
                        float d = Vector2.Distance(new Vector2(x, y), puffs[i]) / radii[i];
                        if (d < 1f) maxA = Mathf.Max(maxA, (1f - d * d) * 0.68f);
                    }
                    if (maxA > 0.01f) t.SetPixel(x, y, new Color(1f, 1f, 1f, maxA));
                }
            }
            t.Apply();
            return t;
        }

        private static void AddButtonPopSfxToScene(string scenePath)
        {
            Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            Button[] allButtons = Object.FindObjectsByType<Button>(FindObjectsInactive.Include);
            foreach (Button b in allButtons)
            {
                if (b.GetComponent<ButtonPopSFX>() == null)
                {
                    b.gameObject.AddComponent<ButtonPopSFX>();
                }
            }
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, scenePath);
        }

        private static void AddJuiceLayerAndPopSfxToRestaurant()
        {
            Scene scene = EditorSceneManager.OpenScene(RestaurantScenePath, OpenSceneMode.Single);
            Transform canvasTr = GameObject.Find("RestaurantCanvas")?.transform;
            Transform safeRoot = canvasTr != null ? canvasTr.Find("SafeAreaRoot") : null;
            if (canvasTr == null) return;

            Transform oldFx = canvasTr.Find("JuiceFXLayer");
            if (oldFx != null) Object.DestroyImmediate(oldFx.gameObject);

            GameObject fxObj = new GameObject("JuiceFXLayer", typeof(RectTransform));
            fxObj.transform.SetParent(canvasTr, false);
            RectTransform fxRt = fxObj.GetComponent<RectTransform>();
            fxRt.anchorMin = Vector2.zero;
            fxRt.anchorMax = Vector2.one;
            fxRt.offsetMin = Vector2.zero;
            fxRt.offsetMax = Vector2.zero;
            fxObj.transform.SetAsLastSibling();

            RectTransform coinTarget = safeRoot != null ? safeRoot.Find("CoinBadge")?.GetComponent<RectTransform>() : null;
            RectTransform plateOrigin = safeRoot != null ? safeRoot.Find("StationWorkspace/CounterPanel/AssemblyPlate")?.GetComponent<RectTransform>() : null;

            JuiceFXController fx = fxObj.AddComponent<JuiceFXController>();
            SerializedObject so = new SerializedObject(fx);
            so.FindProperty("fxLayer").objectReferenceValue = fxRt;
            so.FindProperty("coinTargetRect").objectReferenceValue = coinTarget;
            so.FindProperty("plateOriginRect").objectReferenceValue = plateOrigin;
            so.FindProperty("coinSprite").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_coin.png");
            so.FindProperty("heartSprite").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/fx_heart.png");
            so.FindProperty("sparkleSprite").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/fx_sparkle.png");
            so.FindProperty("steamSprite").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/fx_steam_puff.png");
            so.ApplyModifiedPropertiesWithoutUndo();

            Button[] allButtons = Object.FindObjectsByType<Button>(FindObjectsInactive.Include);
            foreach (Button b in allButtons)
            {
                if (b.GetComponent<ButtonPopSFX>() == null)
                {
                    b.gameObject.AddComponent<ButtonPopSFX>();
                }
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, RestaurantScenePath);
        }
    }
}
