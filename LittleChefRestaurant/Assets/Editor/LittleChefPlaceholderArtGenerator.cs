using System.IO;
using UnityEditor;
using UnityEngine;

namespace LittleChefRestaurant.EditorTools
{
    /// <summary>
    /// Generates clean, original, child-friendly placeholder PNG sprites for Phase 1.
    /// Zero blueprint images or external downloads are used.
    /// </summary>
    public static class LittleChefPlaceholderArtGenerator
    {
        public const string ArtRoot = "Assets/Art";

        public static void GenerateAllPhase1Sprites()
        {
            EnsureDir("Assets/Art/Characters");
            EnsureDir("Assets/Art/Ingredients");
            EnsureDir("Assets/Art/Food");
            EnsureDir("Assets/Art/Kitchen");
            EnsureDir("Assets/Art/UI");
            EnsureDir("Assets/Art/Backgrounds");

            // Characters
            SaveSprite("Assets/Art/Characters/chef_idle.png", CreateChefTexture(256, 256), Vector4.zero);
            SaveSprite("Assets/Art/Characters/customer_benny_bear.png", CreateBearTexture(256, 256, false), Vector4.zero);
            SaveSprite("Assets/Art/Characters/customer_benny_bear_happy.png", CreateBearTexture(256, 256, true), Vector4.zero);

            // Ingredients (Burger steps + Cheese decoy to verify Override 1)
            SaveSprite("Assets/Art/Ingredients/bun_bottom.png", CreateBottomBunTexture(256, 128), Vector4.zero);
            SaveSprite("Assets/Art/Ingredients/lettuce.png", CreateLettuceTexture(256, 128), Vector4.zero);
            SaveSprite("Assets/Art/Ingredients/tomato.png", CreateTomatoTexture(256, 128), Vector4.zero);
            SaveSprite("Assets/Art/Ingredients/cheese.png", CreateCheeseTexture(256, 128), Vector4.zero);
            SaveSprite("Assets/Art/Ingredients/patty_cooked.png", CreatePattyTexture(256, 128), Vector4.zero);
            SaveSprite("Assets/Art/Ingredients/bun_top.png", CreateTopBunTexture(256, 128), Vector4.zero);

            // Food icon (Burger = NO cheese)
            SaveSprite("Assets/Art/Food/food_burger.png", CreateBurgerIconTexture(256, 256), Vector4.zero);

            // Kitchen
            SaveSprite("Assets/Art/Kitchen/plate_assembly.png", CreatePlateTexture(320, 140), Vector4.zero);
            SaveSprite("Assets/Art/Kitchen/station_counter.png", CreateCounterTexture(512, 160), Vector4.zero);

            // Background
            SaveSprite("Assets/Art/Backgrounds/bg_wall_default.png", CreateWallTexture(512, 512), Vector4.zero);

            // UI
            SaveSprite("Assets/Art/UI/ui_coin.png", CreateCoinTexture(128, 128), Vector4.zero);
            SaveSprite("Assets/Art/UI/ui_rounded_rect.png", CreateRoundedRectTexture(128, 128, 28, Color.white), new Vector4(30, 30, 30, 30));
            SaveSprite("Assets/Art/UI/ui_speech_bubble.png", CreateRoundedRectTexture(160, 160, 36, new Color(1f, 0.99f, 0.94f, 1f)), new Vector4(38, 38, 38, 38));

            AssetDatabase.Refresh();
        }

        private static void EnsureDir(string assetPath)
        {
            if (!Directory.Exists(assetPath))
            {
                Directory.CreateDirectory(assetPath);
            }
        }

        private static void SaveSprite(string assetPath, Texture2D tex, Vector4 sliceBorder)
        {
            byte[] png = tex.EncodeToPNG();
            Object.DestroyImmediate(tex);
            File.WriteAllBytes(assetPath, png);
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);

            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 100f;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.filterMode = FilterMode.Bilinear;
                importer.spriteBorder = sliceBorder;
                importer.SaveAndReimport();
            }
        }

        private static Texture2D NewTex(int w, int h)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color32[] clear = new Color32[w * h];
            tex.SetPixels32(clear);
            return tex;
        }

        private static void BlendPixel(Texture2D tex, int x, int y, Color col, float alphaMul = 1f)
        {
            if (x < 0 || x >= tex.width || y < 0 || y >= tex.height) return;
            float a = Mathf.Clamp01(col.a * alphaMul);
            if (a <= 0.001f) return;
            Color dst = tex.GetPixel(x, y);
            float outA = a + dst.a * (1f - a);
            Color res = outA > 0.0001f
                ? (col * a + dst * dst.a * (1f - a)) / outA
                : Color.clear;
            res.a = outA;
            tex.SetPixel(x, y, res);
        }

        private static void DrawEllipse(Texture2D tex, float cx, float cy, float rx, float ry, Color col)
        {
            int x0 = Mathf.Max(0, Mathf.FloorToInt(cx - rx - 2));
            int x1 = Mathf.Min(tex.width - 1, Mathf.CeilToInt(cx + rx + 2));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(cy - ry - 2));
            int y1 = Mathf.Min(tex.height - 1, Mathf.CeilToInt(cy + ry + 2));

            for (int y = y0; y <= y1; y++)
            {
                for (int x = x0; x <= x1; x++)
                {
                    float nx = (x - cx) / rx;
                    float ny = (y - cy) / ry;
                    float d = Mathf.Sqrt(nx * nx + ny * ny);
                    float edge = Mathf.Clamp01((1.01f - d) * Mathf.Min(rx, ry));
                    if (edge > 0f) BlendPixel(tex, x, y, col, edge);
                }
            }
        }

        private static void DrawRoundedBox(Texture2D tex, float cx, float cy, float w, float h, float r, Color col)
        {
            float hx = w * 0.5f - r;
            float hy = h * 0.5f - r;
            int x0 = Mathf.Max(0, Mathf.FloorToInt(cx - w * 0.5f - 2));
            int x1 = Mathf.Min(tex.width - 1, Mathf.CeilToInt(cx + w * 0.5f + 2));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(cy - h * 0.5f - 2));
            int y1 = Mathf.Min(tex.height - 1, Mathf.CeilToInt(cy + h * 0.5f + 2));

            for (int y = y0; y <= y1; y++)
            {
                for (int x = x0; x <= x1; x++)
                {
                    float dx = Mathf.Max(Mathf.Abs(x - cx) - hx, 0f);
                    float dy = Mathf.Max(Mathf.Abs(y - cy) - hy, 0f);
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float edge = Mathf.Clamp01(r + 0.5f - d);
                    if (edge > 0f) BlendPixel(tex, x, y, col, edge);
                }
            }
        }

        private static Texture2D CreateRoundedRectTexture(int w, int h, float radius, Color fill)
        {
            Texture2D tex = NewTex(w, h);
            DrawRoundedBox(tex, w * 0.5f, h * 0.5f, w - 4, h - 4, radius, fill);
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateBottomBunTexture(int w, int h)
        {
            Texture2D tex = NewTex(w, h);
            Color outline = new Color(0.55f, 0.30f, 0.10f, 1f);
            Color bunMain = new Color(0.93f, 0.67f, 0.30f, 1f);
            Color bunLight = new Color(0.99f, 0.80f, 0.45f, 1f);
            DrawRoundedBox(tex, w * 0.5f, 54, 214, 72, 26, outline);
            DrawRoundedBox(tex, w * 0.5f, 56, 200, 58, 22, bunMain);
            DrawRoundedBox(tex, w * 0.5f, 70, 186, 24, 10, bunLight);
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateTopBunTexture(int w, int h)
        {
            Texture2D tex = NewTex(w, h);
            Color outline = new Color(0.55f, 0.30f, 0.10f, 1f);
            Color bunMain = new Color(0.94f, 0.64f, 0.24f, 1f);
            Color bunHighlight = new Color(1f, 0.81f, 0.46f, 1f);
            Color seed = new Color(1f, 0.96f, 0.82f, 1f);

            DrawEllipse(tex, w * 0.5f, 44, 110, 62, outline);
            DrawEllipse(tex, w * 0.5f, 46, 102, 54, bunMain);
            // Flatten bottom edge cleanly
            for (int y = 0; y < 30; y++)
                for (int x = 0; x < w; x++)
                    tex.SetPixel(x, y, Color.clear);
            DrawRoundedBox(tex, w * 0.5f, 36, 206, 28, 12, outline);
            DrawRoundedBox(tex, w * 0.5f, 38, 194, 22, 10, bunMain);
            DrawEllipse(tex, w * 0.5f - 18, 72, 52, 18, bunHighlight);

            // Sesame seeds
            DrawEllipse(tex, 90, 74, 7, 4, seed);
            DrawEllipse(tex, 128, 84, 7, 4, seed);
            DrawEllipse(tex, 166, 72, 7, 4, seed);
            DrawEllipse(tex, 112, 60, 6, 3.5f, seed);
            DrawEllipse(tex, 148, 60, 6, 3.5f, seed);

            tex.Apply();
            return tex;
        }

        private static Texture2D CreateLettuceTexture(int w, int h)
        {
            Texture2D tex = NewTex(w, h);
            Color dark = new Color(0.18f, 0.55f, 0.20f, 1f);
            Color mid = new Color(0.36f, 0.78f, 0.30f, 1f);
            Color light = new Color(0.60f, 0.92f, 0.44f, 1f);

            for (int i = 0; i < 6; i++)
            {
                float cx = 42 + i * 34;
                float cy = 58 + (i % 2 == 0 ? 6 : -4);
                DrawEllipse(tex, cx, cy, 30, 24, dark);
            }
            for (int i = 0; i < 6; i++)
            {
                float cx = 42 + i * 34;
                float cy = 62 + (i % 2 == 0 ? 6 : -4);
                DrawEllipse(tex, cx, cy, 24, 18, mid);
            }
            for (int i = 0; i < 5; i++)
            {
                float cx = 56 + i * 36;
                float cy = 68;
                DrawEllipse(tex, cx, cy, 15, 9, light);
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateTomatoTexture(int w, int h)
        {
            Texture2D tex = NewTex(w, h);
            Color dark = new Color(0.68f, 0.14f, 0.12f, 1f);
            Color red = new Color(0.94f, 0.26f, 0.22f, 1f);
            Color highlight = new Color(1f, 0.56f, 0.48f, 1f);
            Color seed = new Color(1f, 0.87f, 0.52f, 1f);

            DrawRoundedBox(tex, w * 0.5f, 60, 204, 48, 20, dark);
            DrawRoundedBox(tex, w * 0.5f, 62, 190, 36, 16, red);
            DrawEllipse(tex, w * 0.5f - 28, 70, 44, 7, highlight);
            DrawEllipse(tex, 88, 60, 8, 4, seed);
            DrawEllipse(tex, 128, 56, 8, 4, seed);
            DrawEllipse(tex, 168, 60, 8, 4, seed);
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateCheeseTexture(int w, int h)
        {
            Texture2D tex = NewTex(w, h);
            Color outline = new Color(0.76f, 0.49f, 0.05f, 1f);
            Color yellow = new Color(1f, 0.82f, 0.16f, 1f);
            Color light = new Color(1f, 0.92f, 0.46f, 1f);

            DrawRoundedBox(tex, w * 0.5f, 66, 206, 36, 10, outline);
            DrawRoundedBox(tex, w * 0.5f, 68, 194, 26, 8, yellow);
            // Melty cheese triangle drip
            for (int y = 26; y <= 62; y++)
            {
                float t = (y - 26f) / 36f;
                float halfW = Mathf.Lerp(2f, 34f, t);
                DrawRoundedBox(tex, 146, y, halfW * 2f, 4, 2, y < 32 ? outline : yellow);
            }
            DrawEllipse(tex, 96, 72, 36, 6, light);
            tex.Apply();
            return tex;
        }

        private static Texture2D CreatePattyTexture(int w, int h)
        {
            Texture2D tex = NewTex(w, h);
            Color outline = new Color(0.26f, 0.13f, 0.07f, 1f);
            Color brown = new Color(0.49f, 0.25f, 0.13f, 1f);
            Color sear = new Color(0.32f, 0.15f, 0.08f, 1f);
            Color warm = new Color(0.62f, 0.35f, 0.20f, 1f);

            DrawRoundedBox(tex, w * 0.5f, 60, 214, 58, 26, outline);
            DrawRoundedBox(tex, w * 0.5f, 62, 200, 46, 22, brown);
            DrawEllipse(tex, w * 0.5f, 74, 82, 10, warm);
            // Grill marks
            DrawRoundedBox(tex, 84, 62, 12, 32, 4, sear);
            DrawRoundedBox(tex, 128, 62, 12, 34, 4, sear);
            DrawRoundedBox(tex, 172, 62, 12, 32, 4, sear);
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateBurgerIconTexture(int w, int h)
        {
            Texture2D tex = NewTex(w, h);
            // Strictly Burger = Bottom Bun -> Lettuce -> Tomato -> Cooked Patty -> Top Bun (NO cheese!)
            BlitCentered(tex, CreateBottomBunTexture(256, 128), 0, -56, 0.85f);
            BlitCentered(tex, CreateLettuceTexture(256, 128), 0, -28, 0.88f);
            BlitCentered(tex, CreateTomatoTexture(256, 128), 0, -2, 0.85f);
            BlitCentered(tex, CreatePattyTexture(256, 128), 0, 22, 0.86f);
            BlitCentered(tex, CreateTopBunTexture(256, 128), 0, 56, 0.86f);
            tex.Apply();
            return tex;
        }

        private static void BlitCentered(Texture2D dst, Texture2D src, int offsetX, int offsetY, float scale)
        {
            int dstW = Mathf.RoundToInt(src.width * scale);
            int dstH = Mathf.RoundToInt(src.height * scale);
            int startX = (dst.width - dstW) / 2 + offsetX;
            int startY = (dst.height - dstH) / 2 + offsetY;

            for (int y = 0; y < dstH; y++)
            {
                for (int x = 0; x < dstW; x++)
                {
                    Color c = src.GetPixelBilinear((x + 0.5f) / dstW, (y + 0.5f) / dstH);
                    BlendPixel(dst, startX + x, startY + y, c);
                }
            }
            Object.DestroyImmediate(src);
        }

        private static Texture2D CreateBearTexture(int w, int h, bool happy)
        {
            Texture2D tex = NewTex(w, h);
            Color outline = new Color(0.32f, 0.18f, 0.09f, 1f);
            Color fur = new Color(0.68f, 0.44f, 0.24f, 1f);
            Color innerEar = new Color(0.92f, 0.72f, 0.54f, 1f);
            Color muzzle = new Color(0.95f, 0.84f, 0.68f, 1f);
            Color nose = new Color(0.24f, 0.14f, 0.10f, 1f);
            Color cheek = new Color(0.98f, 0.60f, 0.58f, 0.70f);
            Color shirt = new Color(0.24f, 0.62f, 0.86f, 1f);

            // Shoulders / cozy sweater
            DrawEllipse(tex, 128, 36, 78, 52, outline);
            DrawEllipse(tex, 128, 38, 70, 46, shirt);

            // Ears
            DrawEllipse(tex, 66, 200, 34, 34, outline);
            DrawEllipse(tex, 190, 200, 34, 34, outline);
            DrawEllipse(tex, 66, 200, 26, 26, fur);
            DrawEllipse(tex, 190, 200, 26, 26, fur);
            DrawEllipse(tex, 66, 198, 14, 14, innerEar);
            DrawEllipse(tex, 190, 198, 14, 14, innerEar);

            // Head
            DrawEllipse(tex, 128, 134, 84, 76, outline);
            DrawEllipse(tex, 128, 136, 76, 68, fur);

            // Muzzle
            DrawEllipse(tex, 128, 114, 34, 24, muzzle);
            // Nose
            DrawEllipse(tex, 128, 124, 12, 8, nose);

            // Rosy cheeks
            DrawEllipse(tex, 80, 116, 16, 10, happy ? new Color(0.98f, 0.48f, 0.50f, 0.85f) : cheek);
            DrawEllipse(tex, 176, 116, 16, 10, happy ? new Color(0.98f, 0.48f, 0.50f, 0.85f) : cheek);

            // Eyes
            if (happy)
            {
                DrawRoundedBox(tex, 96, 148, 22, 8, 4, nose);
                DrawRoundedBox(tex, 160, 148, 22, 8, 4, nose);
                // Big happy smile
                DrawEllipse(tex, 128, 104, 18, 12, new Color(0.84f, 0.28f, 0.30f, 1f));
                DrawRoundedBox(tex, 128, 111, 38, 10, 4, muzzle);
            }
            else
            {
                DrawEllipse(tex, 96, 148, 9, 11, nose);
                DrawEllipse(tex, 160, 148, 9, 11, nose);
                DrawEllipse(tex, 99, 152, 3, 3, Color.white);
                DrawEllipse(tex, 163, 152, 3, 3, Color.white);
                DrawRoundedBox(tex, 128, 106, 22, 5, 2.5f, nose);
            }

            tex.Apply();
            return tex;
        }

        private static Texture2D CreateChefTexture(int w, int h)
        {
            Texture2D tex = NewTex(w, h);
            Color outline = new Color(0.30f, 0.22f, 0.18f, 1f);
            Color skin = new Color(0.98f, 0.80f, 0.65f, 1f);
            Color coat = new Color(0.98f, 0.98f, 0.99f, 1f);
            Color hatShadow = new Color(0.88f, 0.90f, 0.95f, 1f);
            Color scarf = new Color(0.95f, 0.34f, 0.28f, 1f);
            Color cheek = new Color(0.98f, 0.58f, 0.56f, 0.65f);

            // Coat
            DrawEllipse(tex, 128, 34, 76, 52, outline);
            DrawEllipse(tex, 128, 36, 68, 46, coat);
            DrawRoundedBox(tex, 128, 66, 60, 18, 8, scarf);

            // Face
            DrawEllipse(tex, 128, 122, 62, 56, outline);
            DrawEllipse(tex, 128, 124, 55, 50, skin);

            // Eyes & smile
            DrawEllipse(tex, 106, 126, 7, 9, outline);
            DrawEllipse(tex, 150, 126, 7, 9, outline);
            DrawEllipse(tex, 108, 129, 2.5f, 2.5f, Color.white);
            DrawEllipse(tex, 152, 129, 2.5f, 2.5f, Color.white);
            DrawEllipse(tex, 88, 108, 12, 7, cheek);
            DrawEllipse(tex, 168, 108, 12, 7, cheek);
            DrawRoundedBox(tex, 128, 100, 26, 6, 3, outline);

            // Puffy Chef Toque Hat
            DrawEllipse(tex, 88, 206, 36, 32, outline);
            DrawEllipse(tex, 128, 218, 42, 34, outline);
            DrawEllipse(tex, 168, 206, 36, 32, outline);
            DrawRoundedBox(tex, 128, 178, 114, 38, 10, outline);

            DrawEllipse(tex, 88, 206, 29, 25, hatShadow);
            DrawEllipse(tex, 128, 218, 35, 27, coat);
            DrawEllipse(tex, 168, 206, 29, 25, hatShadow);
            DrawRoundedBox(tex, 128, 178, 102, 28, 8, coat);

            tex.Apply();
            return tex;
        }

        private static Texture2D CreatePlateTexture(int w, int h)
        {
            Texture2D tex = NewTex(w, h);
            Color shadow = new Color(0.15f, 0.12f, 0.10f, 0.18f);
            Color rim = new Color(0.84f, 0.87f, 0.90f, 1f);
            Color center = new Color(0.99f, 0.99f, 0.98f, 1f);
            Color accent = new Color(0.95f, 0.72f, 0.30f, 1f);

            DrawEllipse(tex, w * 0.5f, 52, 150, 44, shadow);
            DrawEllipse(tex, w * 0.5f, 64, 148, 44, rim);
            DrawEllipse(tex, w * 0.5f, 67, 134, 36, accent);
            DrawEllipse(tex, w * 0.5f, 68, 126, 32, center);
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateCounterTexture(int w, int h)
        {
            Texture2D tex = NewTex(w, h);
            Color trim = new Color(0.60f, 0.36f, 0.18f, 1f);
            Color top = new Color(0.95f, 0.89f, 0.78f, 1f);
            Color front = new Color(0.82f, 0.56f, 0.32f, 1f);
            Color stripe = new Color(0.76f, 0.48f, 0.25f, 1f);

            DrawRoundedBox(tex, w * 0.5f, 50, w - 4, 100, 12, front);
            for (int x = 32; x < w; x += 64)
                DrawRoundedBox(tex, x, 46, 12, 82, 4, stripe);
            DrawRoundedBox(tex, w * 0.5f, 108, w - 4, 36, 10, trim);
            DrawRoundedBox(tex, w * 0.5f, 114, w - 12, 24, 8, top);
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateWallTexture(int w, int h)
        {
            Texture2D tex = NewTex(w, h);
            Color wallA = new Color(1f, 0.95f, 0.85f, 1f);
            Color wallB = new Color(0.98f, 0.90f, 0.75f, 1f);
            Color dado = new Color(0.92f, 0.78f, 0.58f, 1f);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    if (y < h * 0.28f)
                    {
                        tex.SetPixel(x, y, dado);
                    }
                    else
                    {
                        bool alt = ((x / 48) % 2) == 0;
                        tex.SetPixel(x, y, alt ? wallA : wallB);
                    }
                }
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D CreateCoinTexture(int w, int h)
        {
            Texture2D tex = NewTex(w, h);
            Color outline = new Color(0.74f, 0.46f, 0.04f, 1f);
            Color gold = new Color(1f, 0.80f, 0.16f, 1f);
            Color shine = new Color(1f, 0.95f, 0.55f, 1f);
            DrawEllipse(tex, 64, 64, 58, 58, outline);
            DrawEllipse(tex, 64, 64, 50, 50, gold);
            DrawEllipse(tex, 64, 64, 34, 34, outline);
            DrawEllipse(tex, 64, 64, 29, 29, shine);
            DrawRoundedBox(tex, 64, 64, 16, 40, 6, outline);
            tex.Apply();
            return tex;
        }
    }
}
