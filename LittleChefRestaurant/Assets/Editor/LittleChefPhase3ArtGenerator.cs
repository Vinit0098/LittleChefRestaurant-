using System.IO;
using UnityEditor;
using UnityEngine;

namespace LittleChefRestaurant.EditorTools
{
    /// <summary>
    /// Generates rich, original, child-friendly sprites for all remaining Phase 3
    /// animal customers (idle + happy), ingredients, World 1 dishes, and combo icon.
    /// Zero blueprint images or external downloads are used.
    /// </summary>
    public static class LittleChefPhase3ArtGenerator
    {
        public static void GenerateAllPhase3Sprites()
        {
            LittleChefPlaceholderArtGenerator.GenerateAllPhase1Sprites();

            // 5 additional animal customers (idle + happy)
            SaveSprite("Assets/Art/Characters/customer_coco_bunny.png", CreateBunny(320, 320, false));
            SaveSprite("Assets/Art/Characters/customer_coco_bunny_happy.png", CreateBunny(320, 320, true));

            SaveSprite("Assets/Art/Characters/customer_max_fox.png", CreateFox(320, 320, false));
            SaveSprite("Assets/Art/Characters/customer_max_fox_happy.png", CreateFox(320, 320, true));

            SaveSprite("Assets/Art/Characters/customer_mimi_cat.png", CreateCat(320, 320, false));
            SaveSprite("Assets/Art/Characters/customer_mimi_cat_happy.png", CreateCat(320, 320, true));

            SaveSprite("Assets/Art/Characters/customer_oliver_panda.png", CreatePanda(320, 320, false));
            SaveSprite("Assets/Art/Characters/customer_oliver_panda_happy.png", CreatePanda(320, 320, true));

            SaveSprite("Assets/Art/Characters/customer_leo_lion.png", CreateLion(320, 320, false));
            SaveSprite("Assets/Art/Characters/customer_leo_lion_happy.png", CreateLion(320, 320, true));

            // New World 1 ingredients
            SaveSprite("Assets/Art/Ingredients/patty_raw.png", CreateRawPatty(320, 160));
            SaveSprite("Assets/Art/Ingredients/potato_raw.png", CreateRawPotatoes(320, 160));
            SaveSprite("Assets/Art/Ingredients/fries_golden.png", CreateGoldenFries(320, 160));
            SaveSprite("Assets/Art/Ingredients/fry_box.png", CreateFryBox(320, 220));
            SaveSprite("Assets/Art/Ingredients/bread_bottom.png", CreateBreadSlice(320, 160, false));
            SaveSprite("Assets/Art/Ingredients/bread_top.png", CreateBreadSlice(320, 160, true));
            SaveSprite("Assets/Art/Ingredients/hotdog_bun.png", CreateHotDogBun(320, 160));
            SaveSprite("Assets/Art/Ingredients/sausage_raw.png", CreateSausage(320, 160, false));
            SaveSprite("Assets/Art/Ingredients/sausage_cooked.png", CreateSausage(320, 160, true));
            SaveSprite("Assets/Art/Ingredients/mustard_sauce.png", CreateMustardSauce(320, 160));
            SaveSprite("Assets/Art/Ingredients/cup_empty.png", CreateCup(320, 320, 0));
            SaveSprite("Assets/Art/Ingredients/lemon_ice.png", CreateLemonIce(280, 280));
            SaveSprite("Assets/Art/Ingredients/cup_lemon_ice.png", CreateCup(320, 320, 1));
            SaveSprite("Assets/Art/Ingredients/lemonade_poured.png", CreateCup(320, 320, 2));
            SaveSprite("Assets/Art/Ingredients/lemonade_stream.png", CreatePourStream(64, 220));

            // Finished World 1 food icons + Combo
            SaveSprite("Assets/Art/Food/food_cheeseburger.png", CreateCheeseburgerIcon(320, 320));
            SaveSprite("Assets/Art/Food/food_fries.png", CreateFinishedFriesIcon(320, 320));
            SaveSprite("Assets/Art/Food/food_sandwich.png", CreateSandwichIcon(320, 320));
            SaveSprite("Assets/Art/Food/food_hotdog.png", CreateHotDogIcon(320, 320));
            SaveSprite("Assets/Art/Food/food_lemonade.png", CreateCup(320, 320, 2));
            SaveSprite("Assets/Art/Food/food_combo_classic.png", CreateComboIcon(360, 280));

            // Smooth fill bar sprite
            SaveSprite("Assets/Art/UI/ui_bar_fill.png", CreateSolidBar(64, 32));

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
                imp.filterMode = FilterMode.Bilinear;
                imp.SaveAndReimport();
            }
        }

        private static Texture2D NewTex(int w, int h)
        {
            Texture2D t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            t.SetPixels32(new Color32[w * h]);
            return t;
        }

        private static void Blend(Texture2D tex, int x, int y, Color c, float aMul = 1f)
        {
            if (x < 0 || x >= tex.width || y < 0 || y >= tex.height) return;
            float a = Mathf.Clamp01(c.a * aMul);
            if (a <= 0.001f) return;
            Color dst = tex.GetPixel(x, y);
            float outA = a + dst.a * (1f - a);
            Color res = outA > 0.0001f ? (c * a + dst * dst.a * (1f - a)) / outA : Color.clear;
            res.a = outA;
            tex.SetPixel(x, y, res);
        }

        private static void Ellipse(Texture2D t, float cx, float cy, float rx, float ry, Color c)
        {
            int x0 = Mathf.Max(0, Mathf.FloorToInt(cx - rx - 2));
            int x1 = Mathf.Min(t.width - 1, Mathf.CeilToInt(cx + rx + 2));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(cy - ry - 2));
            int y1 = Mathf.Min(t.height - 1, Mathf.CeilToInt(cy + ry + 2));
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    float d = Mathf.Sqrt(((x - cx) / rx) * ((x - cx) / rx) + ((y - cy) / ry) * ((y - cy) / ry));
                    float e = Mathf.Clamp01((1.01f - d) * Mathf.Min(rx, ry));
                    if (e > 0f) Blend(t, x, y, c, e);
                }
        }

        private static void RoundBox(Texture2D t, float cx, float cy, float w, float h, float r, Color c)
        {
            float hx = w * 0.5f - r;
            float hy = h * 0.5f - r;
            int x0 = Mathf.Max(0, Mathf.FloorToInt(cx - w * 0.5f - 2));
            int x1 = Mathf.Min(t.width - 1, Mathf.CeilToInt(cx + w * 0.5f + 2));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(cy - h * 0.5f - 2));
            int y1 = Mathf.Min(t.height - 1, Mathf.CeilToInt(cy + h * 0.5f + 2));
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    float dx = Mathf.Max(Mathf.Abs(x - cx) - hx, 0f);
                    float dy = Mathf.Max(Mathf.Abs(y - cy) - hy, 0f);
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float e = Mathf.Clamp01(r + 0.5f - d);
                    if (e > 0f) Blend(t, x, y, c, e);
                }
        }

        private static void Capsule(Texture2D t, Vector2 a, Vector2 b, float rad, Color c)
        {
            Vector2 ab = b - a;
            float lenSq = Mathf.Max(0.0001f, ab.sqrMagnitude);
            int x0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.x, b.x) - rad - 2));
            int x1 = Mathf.Min(t.width - 1, Mathf.CeilToInt(Mathf.Max(a.x, b.x) + rad + 2));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.y, b.y) - rad - 2));
            int y1 = Mathf.Min(t.height - 1, Mathf.CeilToInt(Mathf.Max(a.y, b.y) + rad + 2));
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    Vector2 p = new Vector2(x, y);
                    float h = Mathf.Clamp01(Vector2.Dot(p - a, ab) / lenSq);
                    float d = Vector2.Distance(p, a + ab * h);
                    float e = Mathf.Clamp01(rad + 0.5f - d);
                    if (e > 0f) Blend(t, x, y, c, e);
                }
        }

        private static void Smile(Texture2D t, float cx, float cy, float rx, float ry, float th, Color c)
        {
            Vector2 prev = Vector2.zero;
            for (int i = 0; i <= 14; i++)
            {
                float ang = Mathf.Lerp(Mathf.PI * 1.15f, Mathf.PI * 1.85f, i / 14f);
                Vector2 pt = new Vector2(cx + Mathf.Cos(ang) * rx, cy + Mathf.Sin(ang) * ry);
                if (i > 0) Capsule(t, prev, pt, th, c);
                prev = pt;
            }
        }

        private static void DrawAnimalFaceDetails(Texture2D t, float s, bool happy, Color noseCol, Color cheekCol, float noseY = 122f)
        {
            float cx = t.width * 0.5f;
            Ellipse(t, 88 * s, 114 * s, 14 * s, 9 * s, cheekCol);
            Ellipse(t, 168 * s, 114 * s, 14 * s, 9 * s, cheekCol);
            Ellipse(t, cx, noseY * s, 10 * s, 7 * s, noseCol);

            if (happy)
            {
                Smile(t, 98 * s, 142 * s, 11 * s, -7 * s, 3.5f * s, noseCol);
                Smile(t, 158 * s, 142 * s, 11 * s, -7 * s, 3.5f * s, noseCol);
                Ellipse(t, cx, 104 * s, 16 * s, 11 * s, new Color(0.86f, 0.30f, 0.34f, 1f));
            }
            else
            {
                Ellipse(t, 98 * s, 146 * s, 9 * s, 11 * s, noseCol);
                Ellipse(t, 158 * s, 146 * s, 9 * s, 11 * s, noseCol);
                Ellipse(t, 101 * s, 150 * s, 3 * s, 3 * s, Color.white);
                Ellipse(t, 161 * s, 150 * s, 3 * s, 3 * s, Color.white);
                Smile(t, cx, 108 * s, 14 * s, 7.5f * s, 2.8f * s, noseCol);
            }
        }

        private static Texture2D CreateBunny(int w, int h, bool happy)
        {
            Texture2D t = NewTex(w, h);
            float s = w / 256f;
            float cx = w * 0.5f;
            Color outl = new Color(0.42f, 0.34f, 0.32f, 1f);
            Color fur = new Color(0.98f, 0.94f, 0.89f, 1f);
            Color pink = new Color(0.98f, 0.68f, 0.74f, 1f);
            Color bow = new Color(0.96f, 0.45f, 0.64f, 1f);

            // Sweater
            Ellipse(t, cx, 36 * s, 74 * s, 48 * s, outl);
            Ellipse(t, cx, 38 * s, 66 * s, 42 * s, new Color(0.97f, 0.72f, 0.80f, 1f));
            // Tall bunny ears
            Ellipse(t, 90 * s, 212 * s, 24 * s, 56 * s, outl);
            Ellipse(t, 166 * s, 212 * s, 24 * s, 56 * s, outl);
            Ellipse(t, 90 * s, 212 * s, 17 * s, 48 * s, fur);
            Ellipse(t, 166 * s, 212 * s, 17 * s, 48 * s, fur);
            Ellipse(t, 90 * s, 208 * s, 9 * s, 34 * s, pink);
            Ellipse(t, 166 * s, 208 * s, 9 * s, 34 * s, pink);
            // Head
            Ellipse(t, cx, 130 * s, 78 * s, 70 * s, outl);
            Ellipse(t, cx, 132 * s, 70 * s, 62 * s, fur);
            // Pastel bow
            Ellipse(t, 158 * s, 184 * s, 16 * s, 11 * s, bow);
            Ellipse(t, 184 * s, 184 * s, 16 * s, 11 * s, bow);
            Ellipse(t, 171 * s, 184 * s, 7 * s, 7 * s, Color.white);
            DrawAnimalFaceDetails(t, s, happy, new Color(0.32f, 0.22f, 0.20f, 1f), new Color(1f, 0.62f, 0.68f, 0.72f));
            t.Apply();
            return t;
        }

        private static Texture2D CreateFox(int w, int h, bool happy)
        {
            Texture2D t = NewTex(w, h);
            float s = w / 256f;
            float cx = w * 0.5f;
            Color outl = new Color(0.38f, 0.16f, 0.06f, 1f);
            Color orange = new Color(0.95f, 0.46f, 0.14f, 1f);
            Color cream = new Color(0.99f, 0.92f, 0.80f, 1f);
            Color teal = new Color(0.18f, 0.72f, 0.70f, 1f);

            Ellipse(t, cx, 36 * s, 76 * s, 48 * s, outl);
            Ellipse(t, cx, 38 * s, 68 * s, 42 * s, teal);
            // Pointy ears
            Capsule(t, new Vector2(70 * s, 168 * s), new Vector2(56 * s, 224 * s), 20 * s, outl);
            Capsule(t, new Vector2(186 * s, 168 * s), new Vector2(200 * s, 224 * s), 20 * s, outl);
            Capsule(t, new Vector2(70 * s, 168 * s), new Vector2(58 * s, 218 * s), 13 * s, orange);
            Capsule(t, new Vector2(186 * s, 168 * s), new Vector2(198 * s, 218 * s), 13 * s, orange);
            // Head + cream cheek tufts
            Ellipse(t, cx, 132 * s, 84 * s, 70 * s, outl);
            Ellipse(t, cx, 134 * s, 76 * s, 62 * s, orange);
            Ellipse(t, cx, 108 * s, 58 * s, 32 * s, cream);
            DrawAnimalFaceDetails(t, s, happy, new Color(0.22f, 0.12f, 0.08f, 1f), new Color(0.99f, 0.56f, 0.46f, 0.72f));
            t.Apply();
            return t;
        }

        private static Texture2D CreateCat(int w, int h, bool happy)
        {
            Texture2D t = NewTex(w, h);
            float s = w / 256f;
            float cx = w * 0.5f;
            Color outl = new Color(0.36f, 0.22f, 0.12f, 1f);
            Color ginger = new Color(0.97f, 0.72f, 0.36f, 1f);
            Color white = new Color(0.99f, 0.96f, 0.90f, 1f);
            Color coral = new Color(0.96f, 0.40f, 0.36f, 1f);

            Ellipse(t, cx, 36 * s, 72 * s, 48 * s, outl);
            Ellipse(t, cx, 38 * s, 64 * s, 42 * s, coral);
            Capsule(t, new Vector2(72 * s, 168 * s), new Vector2(62 * s, 216 * s), 18 * s, outl);
            Capsule(t, new Vector2(184 * s, 168 * s), new Vector2(194 * s, 216 * s), 18 * s, outl);
            Capsule(t, new Vector2(72 * s, 168 * s), new Vector2(64 * s, 210 * s), 12 * s, ginger);
            Capsule(t, new Vector2(184 * s, 168 * s), new Vector2(192 * s, 210 * s), 12 * s, ginger);
            Ellipse(t, cx, 130 * s, 78 * s, 68 * s, outl);
            Ellipse(t, cx, 132 * s, 70 * s, 60 * s, ginger);
            Ellipse(t, cx, 112 * s, 38 * s, 24 * s, white);
            // Whiskers
            Capsule(t, new Vector2(68 * s, 118 * s), new Vector2(40 * s, 124 * s), 2.2f * s, outl);
            Capsule(t, new Vector2(68 * s, 110 * s), new Vector2(42 * s, 108 * s), 2.2f * s, outl);
            Capsule(t, new Vector2(188 * s, 118 * s), new Vector2(216 * s, 124 * s), 2.2f * s, outl);
            Capsule(t, new Vector2(188 * s, 110 * s), new Vector2(214 * s, 108 * s), 2.2f * s, outl);
            DrawAnimalFaceDetails(t, s, happy, new Color(0.30f, 0.16f, 0.14f, 1f), new Color(1f, 0.58f, 0.60f, 0.72f));
            t.Apply();
            return t;
        }

        private static Texture2D CreatePanda(int w, int h, bool happy)
        {
            Texture2D t = NewTex(w, h);
            float s = w / 256f;
            float cx = w * 0.5f;
            Color black = new Color(0.20f, 0.21f, 0.24f, 1f);
            Color white = new Color(0.98f, 0.98f, 0.97f, 1f);
            Color green = new Color(0.32f, 0.76f, 0.36f, 1f);

            Ellipse(t, cx, 36 * s, 76 * s, 48 * s, black);
            Ellipse(t, cx, 38 * s, 68 * s, 42 * s, green);
            Ellipse(t, 68 * s, 198 * s, 30 * s, 30 * s, black);
            Ellipse(t, 188 * s, 198 * s, 30 * s, 30 * s, black);
            Ellipse(t, cx, 132 * s, 82 * s, 72 * s, black);
            Ellipse(t, cx, 134 * s, 74 * s, 64 * s, white);
            // Dark panda eye patches
            Ellipse(t, 96 * s, 146 * s, 21 * s, 18 * s, black);
            Ellipse(t, 160 * s, 146 * s, 21 * s, 18 * s, black);
            if (!happy)
            {
                Ellipse(t, 96 * s, 148 * s, 6 * s, 6 * s, Color.white);
                Ellipse(t, 160 * s, 148 * s, 6 * s, 6 * s, Color.white);
                Ellipse(t, cx, 122 * s, 10 * s, 7 * s, black);
                Smile(t, cx, 108 * s, 14 * s, 7.5f * s, 2.8f * s, black);
            }
            else
            {
                Smile(t, 96 * s, 143 * s, 10 * s, -6 * s, 3.2f * s, Color.white);
                Smile(t, 160 * s, 143 * s, 10 * s, -6 * s, 3.2f * s, Color.white);
                Ellipse(t, cx, 122 * s, 10 * s, 7 * s, black);
                Ellipse(t, cx, 104 * s, 15 * s, 10 * s, new Color(0.86f, 0.30f, 0.34f, 1f));
            }
            Ellipse(t, 76 * s, 114 * s, 13 * s, 8 * s, new Color(1f, 0.62f, 0.66f, 0.72f));
            Ellipse(t, 180 * s, 114 * s, 13 * s, 8 * s, new Color(1f, 0.62f, 0.66f, 0.72f));
            t.Apply();
            return t;
        }

        private static Texture2D CreateLion(int w, int h, bool happy)
        {
            Texture2D t = NewTex(w, h);
            float s = w / 256f;
            float cx = w * 0.5f;
            Color outl = new Color(0.42f, 0.22f, 0.06f, 1f);
            Color mane = new Color(0.82f, 0.44f, 0.12f, 1f);
            Color gold = new Color(0.99f, 0.80f, 0.34f, 1f);
            Color shirt = new Color(0.95f, 0.36f, 0.26f, 1f);

            Ellipse(t, cx, 36 * s, 76 * s, 48 * s, outl);
            Ellipse(t, cx, 38 * s, 68 * s, 42 * s, shirt);
            // Fluffy mane ring
            for (int i = 0; i < 12; i++)
            {
                float ang = i * Mathf.PI * 2f / 12f;
                Ellipse(t, cx + Mathf.Cos(ang) * 76 * s, 134 * s + Mathf.Sin(ang) * 70 * s, 28 * s, 28 * s, outl);
            }
            for (int i = 0; i < 12; i++)
            {
                float ang = i * Mathf.PI * 2f / 12f;
                Ellipse(t, cx + Mathf.Cos(ang) * 72 * s, 134 * s + Mathf.Sin(ang) * 66 * s, 24 * s, 24 * s, mane);
            }
            Ellipse(t, cx, 134 * s, 70 * s, 62 * s, gold);
            DrawAnimalFaceDetails(t, s, happy, new Color(0.32f, 0.16f, 0.08f, 1f), new Color(1f, 0.56f, 0.44f, 0.72f));
            t.Apply();
            return t;
        }

        private static Texture2D CreateRawPatty(int w, int h)
        {
            Texture2D t = NewTex(w, h);
            RoundBox(t, w * 0.5f, 80, 236, 62, 28, new Color(0.54f, 0.18f, 0.20f, 1f));
            RoundBox(t, w * 0.5f, 82, 222, 50, 22, new Color(0.84f, 0.36f, 0.38f, 1f));
            t.Apply();
            return t;
        }

        private static Texture2D CreateRawPotatoes(int w, int h)
        {
            Texture2D t = NewTex(w, h);
            Color outl = new Color(0.52f, 0.36f, 0.14f, 1f);
            Color pale = new Color(0.95f, 0.84f, 0.54f, 1f);
            for (int i = -2; i <= 2; i++)
            {
                float x = w * 0.5f + i * 36;
                RoundBox(t, x, 78 + (i % 2) * 8, 28, 108, 10, outl);
                RoundBox(t, x, 80 + (i % 2) * 8, 20, 98, 7, pale);
            }
            t.Apply();
            return t;
        }

        private static Texture2D CreateGoldenFries(int w, int h)
        {
            Texture2D t = NewTex(w, h);
            Color outl = new Color(0.68f, 0.40f, 0.04f, 1f);
            Color gold = new Color(0.99f, 0.80f, 0.18f, 1f);
            for (int i = -2; i <= 2; i++)
            {
                float x = w * 0.5f + i * 36;
                RoundBox(t, x, 80 + (i % 2) * 10, 28, 114, 10, outl);
                RoundBox(t, x, 82 + (i % 2) * 10, 20, 104, 7, gold);
            }
            t.Apply();
            return t;
        }

        private static Texture2D CreateFryBox(int w, int h)
        {
            Texture2D t = NewTex(w, h);
            RoundBox(t, w * 0.5f, 92, 186, 152, 20, new Color(0.62f, 0.10f, 0.08f, 1f));
            RoundBox(t, w * 0.5f, 94, 170, 136, 16, new Color(0.90f, 0.20f, 0.18f, 1f));
            Ellipse(t, w * 0.5f, 94, 34, 34, new Color(1f, 0.82f, 0.16f, 1f));
            t.Apply();
            return t;
        }

        private static Texture2D CreateBreadSlice(int w, int h, bool isTop)
        {
            Texture2D t = NewTex(w, h);
            Color crust = new Color(0.66f, 0.40f, 0.16f, 1f);
            Color crumb = isTop ? new Color(0.98f, 0.88f, 0.68f, 1f) : new Color(0.96f, 0.84f, 0.60f, 1f);
            RoundBox(t, w * 0.5f, 80, 250, 62, 18, crust);
            RoundBox(t, w * 0.5f, 84, 232, 46, 14, crumb);
            t.Apply();
            return t;
        }

        private static Texture2D CreateHotDogBun(int w, int h)
        {
            Texture2D t = NewTex(w, h);
            Color outl = new Color(0.50f, 0.28f, 0.08f, 1f);
            Color bun = new Color(0.95f, 0.72f, 0.36f, 1f);
            Color inner = new Color(0.99f, 0.90f, 0.70f, 1f);
            RoundBox(t, w * 0.5f, 80, 272, 74, 36, outl);
            RoundBox(t, w * 0.5f, 82, 258, 60, 30, bun);
            RoundBox(t, w * 0.5f, 92, 230, 26, 12, inner);
            t.Apply();
            return t;
        }

        private static Texture2D CreateSausage(int w, int h, bool cooked)
        {
            Texture2D t = NewTex(w, h);
            Color outl = cooked ? new Color(0.32f, 0.12f, 0.06f, 1f) : new Color(0.58f, 0.24f, 0.22f, 1f);
            Color body = cooked ? new Color(0.76f, 0.26f, 0.16f, 1f) : new Color(0.92f, 0.52f, 0.50f, 1f);
            RoundBox(t, w * 0.5f, 80, 262, 54, 26, outl);
            RoundBox(t, w * 0.5f, 82, 248, 42, 20, body);
            if (cooked)
            {
                Capsule(t, new Vector2(96, 98), new Vector2(114, 66), 5f, outl);
                Capsule(t, new Vector2(152, 98), new Vector2(170, 66), 5f, outl);
                Capsule(t, new Vector2(206, 98), new Vector2(224, 66), 5f, outl);
            }
            t.Apply();
            return t;
        }

        private static Texture2D CreateMustardSauce(int w, int h)
        {
            Texture2D t = NewTex(w, h);
            Color outl = new Color(0.72f, 0.48f, 0.02f, 1f);
            Color mustard = new Color(1f, 0.84f, 0.12f, 1f);
            Vector2 prev = Vector2.zero;
            for (int i = 0; i <= 24; i++)
            {
                float x = Mathf.Lerp(58f, w - 58f, i / 24f);
                float y = 80f + Mathf.Sin(i * 0.9f) * 20f;
                Vector2 pt = new Vector2(x, y);
                if (i > 0)
                {
                    Capsule(t, prev, pt, 12f, outl);
                    Capsule(t, prev, pt, 8f, mustard);
                }
                prev = pt;
            }
            t.Apply();
            return t;
        }

        private static Texture2D CreateLemonIce(int w, int h)
        {
            Texture2D t = NewTex(w, h);
            float s = w / 280f;
            // Frosted translucent ice cubes with crisp borders and glossy highlights
            DrawIceCube(t, 102 * s, 148 * s, 70 * s);
            DrawIceCube(t, 178 * s, 166 * s, 60 * s);
            // Bright detailed lemon slice
            DrawLemonWheel(t, 138 * s, 106 * s, 64 * s);
            t.Apply();
            return t;
        }

        private static void DrawIceCube(Texture2D t, float cx, float cy, float size)
        {
            Color border = new Color(0.50f, 0.78f, 0.94f, 0.95f);
            Color body = new Color(0.80f, 0.94f, 1f, 0.88f);
            Color gloss = new Color(1f, 1f, 1f, 0.78f);
            RoundBox(t, cx, cy, size, size, size * 0.22f, border);
            RoundBox(t, cx, cy, size - 8f, size - 8f, size * 0.18f, body);
            RoundBox(t, cx - size * 0.16f, cy + size * 0.18f, size * 0.34f, size * 0.14f, size * 0.06f, gloss);
        }

        private static void DrawLemonWheel(Texture2D t, float cx, float cy, float r)
        {
            Color rindDark = new Color(0.84f, 0.64f, 0.04f, 1f);
            Color rind = new Color(0.99f, 0.84f, 0.14f, 1f);
            Color pith = new Color(1f, 0.98f, 0.86f, 1f);
            Color pulp = new Color(1f, 0.92f, 0.32f, 1f);

            Ellipse(t, cx, cy, r, r, rindDark);
            Ellipse(t, cx, cy, r * 0.92f, r * 0.92f, rind);
            Ellipse(t, cx, cy, r * 0.80f, r * 0.80f, pith);
            Ellipse(t, cx, cy, r * 0.71f, r * 0.71f, pulp);

            for (int i = 0; i < 6; i++)
            {
                float ang = i * Mathf.PI / 3f;
                Vector2 end = new Vector2(cx + Mathf.Cos(ang) * r * 0.72f, cy + Mathf.Sin(ang) * r * 0.72f);
                Capsule(t, new Vector2(cx, cy), end, r * 0.045f, pith);
            }
            Ellipse(t, cx, cy, r * 0.12f, r * 0.12f, pith);
        }

        private static Texture2D CreatePourStream(int w, int h)
        {
            Texture2D t = NewTex(w, h);
            float cx = w * 0.5f;
            Color outer = new Color(0.98f, 0.80f, 0.14f, 0.92f);
            Color core = new Color(1f, 0.95f, 0.48f, 0.95f);
            Color shine = new Color(1f, 1f, 0.86f, 0.75f);

            RoundBox(t, cx, h * 0.5f, 22f, h - 8f, 10f, outer);
            RoundBox(t, cx, h * 0.5f, 12f, h - 12f, 6f, core);
            RoundBox(t, cx - 3f, h * 0.5f, 4f, h - 20f, 2f, shine);
            // Tiny joyful splash droplets at bottom
            Ellipse(t, cx - 18f, 18f, 6f, 6f, outer);
            Ellipse(t, cx + 19f, 26f, 5f, 5f, core);
            Ellipse(t, cx + 12f, 12f, 4f, 4f, shine);
            t.Apply();
            return t;
        }

        private static void DrawTaperedGlass(Texture2D t, float cx, float bottomY, float topY, float halfBot, float halfTop, Color col)
        {
            int y0 = Mathf.Max(0, Mathf.FloorToInt(bottomY));
            int y1 = Mathf.Min(t.height - 1, Mathf.CeilToInt(topY));
            for (int y = y0; y <= y1; y++)
            {
                float ratio = Mathf.Clamp01((y - bottomY) / Mathf.Max(1f, topY - bottomY));
                float hw = Mathf.Lerp(halfBot, halfTop, ratio);
                int x0 = Mathf.Max(0, Mathf.FloorToInt(cx - hw - 1f));
                int x1 = Mathf.Min(t.width - 1, Mathf.CeilToInt(cx + hw + 1f));
                for (int x = x0; x <= x1; x++)
                {
                    float d = Mathf.Abs(x - cx) - hw;
                    float edge = Mathf.Clamp01(1f - d);
                    if (edge > 0f) Blend(t, x, y, col, edge);
                }
            }
        }

        private static Texture2D CreateCup(int w, int h, int fillLevel)
        {
            // fillLevel: 0 = empty glass, 1 = glass + lemon & ice inside, 2 = full lemonade w/ straw & rim lemon
            Texture2D t = NewTex(w, h);
            float cx = w * 0.5f;
            float s = w / 320f;

            float botY = 38f * s;
            float topY = 236f * s;
            float hBot = 62f * s;
            float hTop = 86f * s;

            Color glassEdge = new Color(0.54f, 0.68f, 0.78f, 0.95f);
            Color glassFill = new Color(0.90f, 0.96f, 1f, 0.72f);
            Color shadow = new Color(0.18f, 0.12f, 0.06f, 0.20f);

            // Soft grounded shadow under glass base
            Ellipse(t, cx, botY - 4f * s, hBot * 1.12f, 14f * s, shadow);

            // Candy-striped straw behind front glass rim when full
            if (fillLevel >= 2)
            {
                Vector2 strawBot = new Vector2(cx - 10f * s, 90f * s);
                Vector2 strawTop = new Vector2(cx - 52f * s, 294f * s);
                Capsule(t, strawBot, strawTop, 9f * s, new Color(0.76f, 0.18f, 0.18f, 1f));
                Capsule(t, strawBot, strawTop, 6.5f * s, new Color(1f, 0.96f, 0.94f, 1f));
                for (int i = 0; i < 6; i++)
                {
                    float f0 = 0.08f + i * 0.16f;
                    float f1 = f0 + 0.08f;
                    Capsule(t, Vector2.Lerp(strawBot, strawTop, f0), Vector2.Lerp(strawBot, strawTop, f1), 6.5f * s, new Color(0.96f, 0.30f, 0.28f, 1f));
                }
            }

            // Lemon wheel tucked cleanly on the right rim when full
            if (fillLevel >= 2)
            {
                DrawLemonWheel(t, cx + 64f * s, topY + 2f * s, 42f * s);
            }

            // Glass outer silhouette + thick base
            DrawTaperedGlass(t, cx, botY - 5f * s, topY + 4f * s, hBot + 6f * s, hTop + 6f * s, glassEdge);
            Ellipse(t, cx, botY, hBot + 5f * s, 14f * s, glassEdge);
            DrawTaperedGlass(t, cx, botY + 10f * s, topY, hBot - 3f * s, hTop - 2f * s, glassFill);
            Ellipse(t, cx, botY + 10f * s, hBot - 3f * s, 10f * s, new Color(0.84f, 0.93f, 0.99f, 0.85f));

            // Ice cubes & lemon slice nestled neatly INSIDE glass!
            if (fillLevel == 1)
            {
                DrawLemonWheel(t, cx + 6f * s, 88f * s, 38f * s);
                DrawIceCube(t, cx - 22f * s, 118f * s, 42f * s);
                DrawIceCube(t, cx + 22f * s, 134f * s, 38f * s);
            }

            if (fillLevel >= 2)
            {
                // Rich golden citrus lemonade filled cleanly to the green line
                float liqTop = 200f * s;
                float liqHTop = Mathf.Lerp(hBot, hTop, (liqTop - botY) / (topY - botY)) - 4f * s;
                DrawTaperedGlass(t, cx, botY + 12f * s, liqTop, hBot - 5f * s, liqHTop, new Color(1f, 0.84f, 0.18f, 0.96f));
                // Deeper golden bottom gradient shadow
                DrawTaperedGlass(t, cx, botY + 12f * s, botY + 72f * s, hBot - 5f * s, Mathf.Lerp(hBot, liqHTop, 0.35f), new Color(0.95f, 0.68f, 0.08f, 0.40f));

                // Submerged ice cubes glistening softly through lemonade
                DrawIceCube(t, cx - 22f * s, 174f * s, 38f * s);
                DrawIceCube(t, cx + 20f * s, 162f * s, 36f * s);

                // Bright elliptical meniscus + tiny citrus bubbles
                Ellipse(t, cx, liqTop, liqHTop, 13f * s, new Color(1f, 0.94f, 0.50f, 1f));
                Ellipse(t, cx - 26f * s, liqTop - 2f * s, 5f * s, 4f * s, Color.white);
                Ellipse(t, cx + 16f * s, liqTop - 4f * s, 3.5f * s, 3f * s, Color.white);
                Ellipse(t, cx - 6f * s, 118f * s, 4f * s, 4f * s, new Color(1f, 1f, 0.8f, 0.65f));
                Ellipse(t, cx + 22f * s, 102f * s, 3.5f * s, 3.5f * s, new Color(1f, 1f, 0.8f, 0.60f));
            }

            // Crisp glossy vertical glass reflection streak
            Capsule(t, new Vector2(cx - 42f * s, botY + 26f * s), new Vector2(cx - 58f * s, topY - 18f * s), 6f * s, new Color(1f, 1f, 1f, 0.52f));

            // Elliptical glass top rim
            Ellipse(t, cx, topY, hTop + 5f * s, 14f * s, glassEdge);
            Ellipse(t, cx, topY + 1f * s, hTop - 1f * s, 9.5f * s, new Color(0.95f, 0.99f, 1f, 0.62f));

            // Visible glowing green fill line across the glass when still filling!
            if (fillLevel < 2)
            {
                RoundBox(t, cx, 198f * s, (Mathf.Lerp(hBot, hTop, (198f * s - botY) / (topY - botY)) * 2f) - 10f * s, 5.5f * s, 2.5f * s, new Color(0.18f, 0.78f, 0.34f, 0.90f));
            }

            t.Apply();
            return t;
        }

        private static Texture2D CreateCheeseburgerIcon(int w, int h)
        {
            Texture2D t = NewTex(w, h);
            Blit(t, LoadOrGen("Assets/Art/Ingredients/bun_bottom.png"), 0, -76, 0.56f);
            Blit(t, LoadOrGen("Assets/Art/Ingredients/lettuce.png"), 0, -42, 0.58f);
            Blit(t, LoadOrGen("Assets/Art/Ingredients/tomato.png"), 0, -14, 0.56f);
            Blit(t, LoadOrGen("Assets/Art/Ingredients/cheese.png"), 0, 10, 0.58f);
            Blit(t, LoadOrGen("Assets/Art/Ingredients/patty_cooked.png"), 0, 34, 0.56f);
            Blit(t, LoadOrGen("Assets/Art/Ingredients/bun_top.png"), 0, 74, 0.58f);
            t.Apply();
            return t;
        }

        private static Texture2D CreateFinishedFriesIcon(int w, int h)
        {
            Texture2D t = NewTex(w, h);
            Blit(t, CreateGoldenFries(320, 160), 0, 48, 0.76f);
            Blit(t, CreateFryBox(320, 220), 0, -32, 0.80f);
            t.Apply();
            return t;
        }

        private static Texture2D CreateSandwichIcon(int w, int h)
        {
            Texture2D t = NewTex(w, h);
            Blit(t, CreateBreadSlice(320, 160, false), 0, -56, 0.78f);
            Blit(t, LoadOrGen("Assets/Art/Ingredients/lettuce.png"), 0, -24, 0.62f);
            Blit(t, LoadOrGen("Assets/Art/Ingredients/tomato.png"), 0, 2, 0.58f);
            Blit(t, LoadOrGen("Assets/Art/Ingredients/cheese.png"), 0, 24, 0.60f);
            Blit(t, CreateBreadSlice(320, 160, true), 0, 56, 0.78f);
            t.Apply();
            return t;
        }

        private static Texture2D CreateHotDogIcon(int w, int h)
        {
            Texture2D t = NewTex(w, h);
            Blit(t, CreateHotDogBun(320, 160), 0, -10, 0.90f);
            Blit(t, CreateSausage(320, 160, true), 0, 8, 0.86f);
            Blit(t, CreateMustardSauce(320, 160), 0, 14, 0.78f);
            t.Apply();
            return t;
        }

        private static Texture2D CreateComboIcon(int w, int h)
        {
            Texture2D t = NewTex(w, h);
            Blit(t, CreateFinishedFriesIcon(320, 320), -94, -10, 0.48f);
            Blit(t, CreateCup(320, 320, 2), 102, 8, 0.52f);
            Blit(t, LoadOrGen("Assets/Art/Food/food_burger.png"), 0, -24, 0.54f);
            t.Apply();
            return t;
        }

        private static Texture2D CreateSolidBar(int w, int h)
        {
            Texture2D t = NewTex(w, h);
            RoundBox(t, w * 0.5f, h * 0.5f, w - 2, h - 2, 12, Color.white);
            t.Apply();
            return t;
        }

        private static Texture2D LoadOrGen(string assetPath)
        {
            if (File.Exists(assetPath))
            {
                Texture2D loaded = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                loaded.LoadImage(File.ReadAllBytes(assetPath));
                return loaded;
            }
            return NewTex(64, 64);
        }

        private static void Blit(Texture2D dst, Texture2D src, int ox, int oy, float scale)
        {
            int dw = Mathf.RoundToInt(src.width * scale);
            int dh = Mathf.RoundToInt(src.height * scale);
            int sx = (dst.width - dw) / 2 + ox;
            int sy = (dst.height - dh) / 2 + oy;
            for (int y = 0; y < dh; y++)
                for (int x = 0; x < dw; x++)
                    Blend(dst, sx + x, sy + y, src.GetPixelBilinear((x + 0.5f) / dw, (y + 0.5f) / dh));
            Object.DestroyImmediate(src);
        }
    }
}
