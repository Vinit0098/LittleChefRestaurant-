using System.IO;
using UnityEditor;
using UnityEngine;

namespace LittleChefRestaurant.EditorTools
{
    /// <summary>
    /// Generates rich, original, child-friendly illustrated PNG sprites (higher resolution,
    /// perspective shading, gradients, highlights, and friendly smiles).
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

            // Characters (warm curved smiles + sparkling eyes)
            SaveSprite("Assets/Art/Characters/chef_idle.png", CreateChefTexture(320, 320), Vector4.zero);
            SaveSprite("Assets/Art/Characters/customer_benny_bear.png", CreateBearTexture(320, 320, false), Vector4.zero);
            SaveSprite("Assets/Art/Characters/customer_benny_bear_happy.png", CreateBearTexture(320, 320, true), Vector4.zero);

            // High-detail perspective Burger ingredients + Cheese decoy (Override 1)
            SaveSprite("Assets/Art/Ingredients/bun_bottom.png", CreateBottomBunTexture(384, 192), Vector4.zero);
            SaveSprite("Assets/Art/Ingredients/lettuce.png", CreateLettuceTexture(384, 192), Vector4.zero);
            SaveSprite("Assets/Art/Ingredients/tomato.png", CreateTomatoTexture(384, 192), Vector4.zero);
            SaveSprite("Assets/Art/Ingredients/cheese.png", CreateCheeseTexture(384, 192), Vector4.zero);
            SaveSprite("Assets/Art/Ingredients/patty_cooked.png", CreatePattyTexture(384, 192), Vector4.zero);
            SaveSprite("Assets/Art/Ingredients/bun_top.png", CreateTopBunTexture(384, 192), Vector4.zero);

            // Finished Burger icon (strictly NO cheese!)
            SaveSprite("Assets/Art/Food/food_burger.png", CreateBurgerIconTexture(384, 384), Vector4.zero);

            // Kitchen (plate center precisely aligned for stacked burger)
            SaveSprite("Assets/Art/Kitchen/plate_assembly.png", CreatePlateTexture(480, 200), Vector4.zero);
            SaveSprite("Assets/Art/Kitchen/station_counter.png", CreateCounterTexture(512, 160), Vector4.zero);

            // Background
            SaveSprite("Assets/Art/Backgrounds/bg_wall_default.png", CreateWallTexture(512, 512), Vector4.zero);

            // UI
            SaveSprite("Assets/Art/UI/ui_coin.png", CreateCoinTexture(160, 160), Vector4.zero);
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
            tex.SetPixels32(new Color32[w * h]);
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

        private static void DrawEllipseGradient(Texture2D tex, float cx, float cy, float rx, float ry, Color bottomCol, Color topCol)
        {
            int x0 = Mathf.Max(0, Mathf.FloorToInt(cx - rx - 2));
            int x1 = Mathf.Min(tex.width - 1, Mathf.CeilToInt(cx + rx + 2));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(cy - ry - 2));
            int y1 = Mathf.Min(tex.height - 1, Mathf.CeilToInt(cy + ry + 2));

            for (int y = y0; y <= y1; y++)
            {
                float t = Mathf.Clamp01((y - (cy - ry)) / (2f * ry));
                Color c = Color.Lerp(bottomCol, topCol, t);
                for (int x = x0; x <= x1; x++)
                {
                    float nx = (x - cx) / rx;
                    float ny = (y - cy) / ry;
                    float d = Mathf.Sqrt(nx * nx + ny * ny);
                    float edge = Mathf.Clamp01((1.01f - d) * Mathf.Min(rx, ry));
                    if (edge > 0f) BlendPixel(tex, x, y, c, edge);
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

        private static void DrawCapsule(Texture2D tex, Vector2 a, Vector2 b, float radius, Color col)
        {
            Vector2 ab = b - a;
            float lenSq = Mathf.Max(0.0001f, ab.sqrMagnitude);
            int x0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.x, b.x) - radius - 2));
            int x1 = Mathf.Min(tex.width - 1, Mathf.CeilToInt(Mathf.Max(a.x, b.x) + radius + 2));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.y, b.y) - radius - 2));
            int y1 = Mathf.Min(tex.height - 1, Mathf.CeilToInt(Mathf.Max(a.y, b.y) + radius + 2));

            for (int y = y0; y <= y1; y++)
            {
                for (int x = x0; x <= x1; x++)
                {
                    Vector2 p = new Vector2(x, y);
                    float h = Mathf.Clamp01(Vector2.Dot(p - a, ab) / lenSq);
                    float d = Vector2.Distance(p, a + ab * h);
                    float edge = Mathf.Clamp01(radius + 0.5f - d);
                    if (edge > 0f) BlendPixel(tex, x, y, col, edge);
                }
            }
        }

        private static void DrawSmileArc(Texture2D tex, float cx, float cy, float rx, float ry, float thickness, Color col)
        {
            const int segments = 16;
            Vector2 prev = Vector2.zero;
            for (int i = 0; i <= segments; i++)
            {
                float angle = Mathf.Lerp(Mathf.PI * 1.15f, Mathf.PI * 1.85f, i / (float)segments);
                Vector2 pt = new Vector2(cx + Mathf.Cos(angle) * rx, cy + Mathf.Sin(angle) * ry);
                if (i > 0) DrawCapsule(tex, prev, pt, thickness, col);
                prev = pt;
            }
        }

        private static void DrawRoundedRectGradient(Texture2D tex, float cx, float cy, float w, float h, float r, Color bottomCol, Color topCol)
        {
            float hx = w * 0.5f - r;
            float hy = h * 0.5f - r;
            int x0 = Mathf.Max(0, Mathf.FloorToInt(cx - w * 0.5f - 2));
            int x1 = Mathf.Min(tex.width - 1, Mathf.CeilToInt(cx + w * 0.5f + 2));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(cy - h * 0.5f - 2));
            int y1 = Mathf.Min(tex.height - 1, Mathf.CeilToInt(cy + h * 0.5f + 2));

            for (int y = y0; y <= y1; y++)
            {
                float t = Mathf.Clamp01((y - (cy - h * 0.5f)) / h);
                Color c = Color.Lerp(bottomCol, topCol, t);
                for (int x = x0; x <= x1; x++)
                {
                    float dx = Mathf.Max(Mathf.Abs(x - cx) - hx, 0f);
                    float dy = Mathf.Max(Mathf.Abs(y - cy) - hy, 0f);
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float edge = Mathf.Clamp01(r + 0.5f - d);
                    if (edge > 0f) BlendPixel(tex, x, y, c, edge);
                }
            }
        }

        private static void FillPolygonSoft(Texture2D tex, Vector2[] pts, Color bottomCol, Color topCol, float minY, float maxY)
        {
            float minX = pts[0].x, maxX = pts[0].x;
            for (int i = 1; i < pts.Length; i++)
            {
                minX = Mathf.Min(minX, pts[i].x);
                maxX = Mathf.Max(maxX, pts[i].x);
            }

            int x0 = Mathf.Max(0, Mathf.FloorToInt(minX - 2));
            int x1 = Mathf.Min(tex.width - 1, Mathf.CeilToInt(maxX + 2));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(minY - 2));
            int y1 = Mathf.Min(tex.height - 1, Mathf.CeilToInt(maxY + 2));

            for (int y = y0; y <= y1; y++)
            {
                float t = Mathf.Clamp01((y - minY) / Mathf.Max(1f, maxY - minY));
                Color c = Color.Lerp(bottomCol, topCol, t);
                for (int x = x0; x <= x1; x++)
                {
                    if (PointInPolygon(x + 0.5f, y + 0.5f, pts))
                    {
                        BlendPixel(tex, x, y, c, 1f);
                    }
                }
            }
        }

        private static bool PointInPolygon(float px, float py, Vector2[] pts)
        {
            bool inside = false;
            for (int i = 0, j = pts.Length - 1; i < pts.Length; j = i++)
            {
                bool intersect = ((pts[i].y > py) != (pts[j].y > py)) &&
                    (px < (pts[j].x - pts[i].x) * (py - pts[i].y) / (pts[j].y - pts[i].y + 0.0001f) + pts[i].x);
                if (intersect) inside = !inside;
            }
            return inside;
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
            float cx = w * 0.5f;
            Color shadow = new Color(0.20f, 0.10f, 0.04f, 0.22f);
            Color outline = new Color(0.46f, 0.23f, 0.07f, 1f);
            Color crustDark = new Color(0.76f, 0.43f, 0.14f, 1f);
            Color crustMid = new Color(0.92f, 0.63f, 0.26f, 1f);
            Color crustLight = new Color(0.98f, 0.78f, 0.44f, 1f);
            Color crumb = new Color(0.99f, 0.90f, 0.68f, 1f);
            Color crumbEdge = new Color(0.94f, 0.74f, 0.40f, 1f);

            // Soft grounded shadow directly beneath bun center
            DrawEllipse(tex, cx, 42, 140, 22, shadow);

            // Curved brioche heel silhouette
            DrawEllipse(tex, cx, 64, 142, 34, outline);
            DrawRoundedBox(tex, cx, 82, 286, 48, 22, outline);
            DrawEllipseGradient(tex, cx, 66, 134, 28, crustDark, crustMid);
            DrawRoundedRectGradient(tex, cx, 82, 274, 42, 19, crustDark, crustLight);

            // Warm toasted top flat face (cut side)
            DrawEllipse(tex, cx, 98, 136, 28, outline);
            DrawEllipseGradient(tex, cx, 99, 129, 23, crumbEdge, crumb);
            // Subtle glossy specular rim on front curve
            DrawCapsule(tex, new Vector2(cx - 88, 60), new Vector2(cx - 12, 54), 5f, new Color(1f, 0.90f, 0.62f, 0.55f));
            // Tiny toasted pores on cut bread surface
            Random.InitState(101);
            for (int i = 0; i < 24; i++)
            {
                float px = cx + Random.Range(-96f, 96f);
                float py = 99f + Random.Range(-11f, 11f);
                DrawEllipse(tex, px, py, Random.Range(2f, 4f), Random.Range(1.2f, 2.5f), new Color(0.84f, 0.62f, 0.30f, 0.35f));
            }

            tex.Apply();
            return tex;
        }

        private static Texture2D CreateTopBunTexture(int w, int h)
        {
            Texture2D tex = NewTex(w, h);
            float cx = w * 0.5f;
            Color outline = new Color(0.45f, 0.22f, 0.06f, 1f);
            Color baseDark = new Color(0.74f, 0.39f, 0.11f, 1f);
            Color golden = new Color(0.94f, 0.61f, 0.20f, 1f);
            Color honey = new Color(0.99f, 0.78f, 0.39f, 1f);
            Color gloss = new Color(1f, 0.93f, 0.70f, 0.58f);
            Color rim = new Color(0.98f, 0.87f, 0.62f, 1f);
            Color seedShadow = new Color(0.58f, 0.30f, 0.08f, 0.55f);
            Color seed = new Color(1f, 0.96f, 0.82f, 1f);

            // Tall fluffy brioche dome
            DrawEllipse(tex, cx, 72, 152, 92, outline);
            DrawEllipseGradient(tex, cx, 74, 144, 84, baseDark, golden);

            // Flatten cleanly along bottom cut edge
            for (int y = 0; y < 56; y++)
            {
                for (int x = 0; x < w; x++) tex.SetPixel(x, y, Color.clear);
            }

            // Soft toasted lower rim
            DrawEllipse(tex, cx, 58, 144, 24, outline);
            DrawEllipseGradient(tex, cx, 60, 137, 19, baseDark, rim);
            DrawEllipseGradient(tex, cx, 74, 138, 66, golden, honey);

            // Smooth bakery highlight curve (upper left)
            DrawEllipse(tex, cx - 36, 118, 68, 28, gloss);
            DrawEllipse(tex, cx - 50, 128, 34, 13, new Color(1f, 0.98f, 0.88f, 0.45f));

            // Natural toasted sesame seeds with tiny drop shadows
            Vector2[] seeds =
            {
                new Vector2(cx - 72, 102), new Vector2(cx - 42, 126), new Vector2(cx - 10, 138),
                new Vector2(cx + 26, 132), new Vector2(cx + 62, 114), new Vector2(cx + 88, 92),
                new Vector2(cx - 32, 92),  new Vector2(cx + 8, 102),  new Vector2(cx + 42, 90),
                new Vector2(cx - 88, 86),  new Vector2(cx + 12, 120), new Vector2(cx - 56, 112)
            };

            foreach (Vector2 s in seeds)
            {
                DrawEllipse(tex, s.x + 1.5f, s.y - 2f, 8.5f, 4.8f, seedShadow);
                DrawEllipse(tex, s.x, s.y, 7.5f, 4.2f, seed);
            }

            tex.Apply();
            return tex;
        }

        private static Texture2D CreateLettuceTexture(int w, int h)
        {
            Texture2D tex = NewTex(w, h);
            float cx = w * 0.5f;
            Color outline = new Color(0.11f, 0.36f, 0.11f, 1f);
            Color deep = new Color(0.19f, 0.56f, 0.18f, 1f);
            Color leafMid = new Color(0.37f, 0.78f, 0.25f, 1f);
            Color leafBright = new Color(0.62f, 0.92f, 0.38f, 1f);
            Color vein = new Color(0.84f, 0.97f, 0.68f, 0.65f);

            // Ruffled organic multi-lobe silhouette
            Vector2[] lobes =
            {
                new Vector2(cx - 122, 86), new Vector2(cx - 94, 72), new Vector2(cx - 60, 82),
                new Vector2(cx - 24, 68),  new Vector2(cx + 14, 78), new Vector2(cx + 50, 68),
                new Vector2(cx + 86, 80),  new Vector2(cx + 120, 74)
            };

            foreach (Vector2 p in lobes) DrawEllipse(tex, p.x, p.y, 38, 28, outline);
            DrawEllipse(tex, cx, 94, 148, 30, outline);

            // Deep shadowed underside
            foreach (Vector2 p in lobes) DrawEllipseGradient(tex, p.x, p.y + 3, 32, 23, deep, leafMid);
            DrawEllipseGradient(tex, cx, 95, 140, 25, deep, leafMid);

            // Sunlit crispy top ruffles
            foreach (Vector2 p in lobes)
            {
                DrawEllipse(tex, p.x, p.y + 10, 22, 12, leafBright);
                DrawCapsule(tex, new Vector2(p.x, p.y + 16), new Vector2(p.x, p.y - 4), 2.2f, vein);
            }

            tex.Apply();
            return tex;
        }

        private static Texture2D CreateTomatoTexture(int w, int h)
        {
            Texture2D tex = NewTex(w, h);
            float cx = w * 0.5f;
            // Two overlapping juicy heirloom tomato slices in perspective!
            DrawOneTomatoSlice(tex, cx - 54, 88, 92, 42);
            DrawOneTomatoSlice(tex, cx + 52, 82, 92, 42);
            tex.Apply();
            return tex;
        }

        private static void DrawOneTomatoSlice(Texture2D tex, float cx, float cy, float rx, float ry)
        {
            Color skinDark = new Color(0.56f, 0.08f, 0.07f, 1f);
            Color skin = new Color(0.84f, 0.16f, 0.14f, 1f);
            Color flesh = new Color(0.96f, 0.29f, 0.22f, 1f);
            Color gel = new Color(0.76f, 0.12f, 0.10f, 0.85f);
            Color pith = new Color(1f, 0.62f, 0.52f, 0.85f);
            Color seed = new Color(1f, 0.89f, 0.48f, 1f);

            // Thick slice edge
            DrawEllipse(tex, cx, cy - 12, rx, ry, skinDark);
            DrawRoundedBox(tex, cx, cy - 6, rx * 2f - 4f, 22, 10, skinDark);
            DrawEllipseGradient(tex, cx, cy - 8, rx - 6, ry - 6, skinDark, skin);

            // Top juicy face
            DrawEllipse(tex, cx, cy + 4, rx, ry, skinDark);
            DrawEllipseGradient(tex, cx, cy + 5, rx - 7, ry - 6, skin, flesh);

            // Inner seed pockets + golden seeds
            DrawEllipse(tex, cx - rx * 0.36f, cy + 5, rx * 0.26f, ry * 0.46f, gel);
            DrawEllipse(tex, cx + rx * 0.36f, cy + 5, rx * 0.26f, ry * 0.46f, gel);
            DrawEllipse(tex, cx, cy + 5, rx * 0.16f, ry * 0.34f, pith);

            DrawEllipse(tex, cx - rx * 0.42f, cy + 7, 5f, 3f, seed);
            DrawEllipse(tex, cx - rx * 0.28f, cy + 2, 5f, 3f, seed);
            DrawEllipse(tex, cx + rx * 0.28f, cy + 7, 5f, 3f, seed);
            DrawEllipse(tex, cx + rx * 0.42f, cy + 2, 5f, 3f, seed);

            // Specular wet sheen
            DrawEllipse(tex, cx - rx * 0.28f, cy + ry * 0.46f, 22, 6, new Color(1f, 0.86f, 0.84f, 0.65f));
        }

        private static Texture2D CreateCheeseTexture(int w, int h)
        {
            Texture2D tex = NewTex(w, h);
            float cx = w * 0.5f;
            Color outline = new Color(0.72f, 0.41f, 0.03f, 1f);
            Color cheddarDark = new Color(0.95f, 0.62f, 0.08f, 1f);
            Color cheddarBright = new Color(1f, 0.84f, 0.20f, 1f);
            Color sheen = new Color(1f, 0.95f, 0.58f, 0.62f);

            // Melted angled perspective cheddar slice with soft hanging corner drip
            Vector2[] outer =
            {
                new Vector2(cx - 144, 102), new Vector2(cx - 12, 128),
                new Vector2(cx + 144, 98),  new Vector2(cx + 88, 66),
                new Vector2(cx + 38, 34),   new Vector2(cx - 12, 68),
                new Vector2(cx - 98, 64)
            };
            Vector2[] inner =
            {
                new Vector2(cx - 134, 101), new Vector2(cx - 12, 120),
                new Vector2(cx + 134, 97),  new Vector2(cx + 82, 72),
                new Vector2(cx + 38, 44),   new Vector2(cx - 10, 74),
                new Vector2(cx - 94, 70)
            };

            FillPolygonSoft(tex, outer, outline, outline, 32, 130);
            FillPolygonSoft(tex, inner, cheddarDark, cheddarBright, 42, 122);
            // Smooth rounded drip tip
            DrawEllipse(tex, cx + 38, 44, 10, 10, outline);
            DrawEllipse(tex, cx + 38, 48, 7, 7, cheddarDark);
            // Glossy dairy highlight
            DrawCapsule(tex, new Vector2(cx - 86, 100), new Vector2(cx + 46, 106), 7f, sheen);

            tex.Apply();
            return tex;
        }

        private static Texture2D CreatePattyTexture(int w, int h)
        {
            Texture2D tex = NewTex(w, h);
            float cx = w * 0.5f;
            Color outline = new Color(0.20f, 0.09f, 0.04f, 1f);
            Color meatDark = new Color(0.36f, 0.16f, 0.07f, 1f);
            Color meatMid = new Color(0.52f, 0.25f, 0.12f, 1f);
            Color sear = new Color(0.23f, 0.09f, 0.04f, 0.85f);
            Color juice = new Color(0.70f, 0.42f, 0.24f, 0.55f);

            // Hand-formed plump organic patty edge
            DrawEllipse(tex, cx, 78, 152, 42, outline);
            DrawRoundedBox(tex, cx, 88, 294, 52, 24, outline);
            DrawEllipseGradient(tex, cx, 82, 144, 34, meatDark, meatMid);
            DrawRoundedRectGradient(tex, cx, 90, 282, 42, 20, meatDark, meatMid);

            // Subtle organic meat bumps around perimeter
            Random.InitState(42);
            for (int i = 0; i < 42; i++)
            {
                float bx = cx + Random.Range(-124f, 124f);
                float by = Random.Range(64f, 108f);
                Color speckle = Random.value > 0.5f ? meatDark : juice;
                DrawEllipse(tex, bx, by, Random.Range(3f, 8f), Random.Range(2f, 4f), speckle);
            }

            // Diagonal flame-grilled sear marks
            DrawCapsule(tex, new Vector2(cx - 88, 112), new Vector2(cx - 56, 72), 6f, sear);
            DrawCapsule(tex, new Vector2(cx - 34, 116), new Vector2(cx - 2, 70), 6.5f, sear);
            DrawCapsule(tex, new Vector2(cx + 22, 116), new Vector2(cx + 52, 72), 6.5f, sear);
            DrawCapsule(tex, new Vector2(cx + 76, 110), new Vector2(cx + 102, 76), 5.5f, sear);

            // Warm glossy sizzle highlights
            DrawEllipse(tex, cx - 28, 108, 42, 8, new Color(0.84f, 0.58f, 0.38f, 0.38f));

            tex.Apply();
            return tex;
        }

        private static Texture2D CreateBurgerIconTexture(int w, int h)
        {
            Texture2D tex = NewTex(w, h);
            // Strictly Burger = Bottom Bun -> Lettuce -> Tomato -> Cooked Patty -> Top Bun (NO cheese!)
            BlitCentered(tex, CreateBottomBunTexture(384, 192), 0, -90, 0.80f);
            BlitCentered(tex, CreateLettuceTexture(384, 192), 0, -48, 0.84f);
            BlitCentered(tex, CreateTomatoTexture(384, 192), 0, -14, 0.80f);
            BlitCentered(tex, CreatePattyTexture(384, 192), 0, 22, 0.81f);
            BlitCentered(tex, CreateTopBunTexture(384, 192), 0, 74, 0.81f);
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
            float cx = w * 0.5f;
            float s = w / 256f;
            Color outline = new Color(0.30f, 0.16f, 0.08f, 1f);
            Color furDark = new Color(0.56f, 0.34f, 0.17f, 1f);
            Color furLight = new Color(0.74f, 0.49f, 0.28f, 1f);
            Color innerEar = new Color(0.94f, 0.74f, 0.56f, 1f);
            Color muzzle = new Color(0.97f, 0.88f, 0.73f, 1f);
            Color nose = new Color(0.24f, 0.14f, 0.10f, 1f);
            Color cheek = happy ? new Color(0.98f, 0.48f, 0.50f, 0.85f) : new Color(0.98f, 0.60f, 0.58f, 0.68f);
            Color shirt = new Color(0.24f, 0.62f, 0.88f, 1f);

            // Cozy sweater
            DrawEllipse(tex, cx, 36 * s, 78 * s, 52 * s, outline);
            DrawEllipseGradient(tex, cx, 38 * s, 70 * s, 46 * s, new Color(0.16f, 0.48f, 0.74f, 1f), shirt);

            // Ears
            DrawEllipse(tex, 66 * s, 200 * s, 34 * s, 34 * s, outline);
            DrawEllipse(tex, 190 * s, 200 * s, 34 * s, 34 * s, outline);
            DrawEllipseGradient(tex, 66 * s, 200 * s, 26 * s, 26 * s, furDark, furLight);
            DrawEllipseGradient(tex, 190 * s, 200 * s, 26 * s, 26 * s, furDark, furLight);
            DrawEllipse(tex, 66 * s, 198 * s, 14 * s, 14 * s, innerEar);
            DrawEllipse(tex, 190 * s, 198 * s, 14 * s, 14 * s, innerEar);

            // Head
            DrawEllipse(tex, cx, 134 * s, 84 * s, 76 * s, outline);
            DrawEllipseGradient(tex, cx, 136 * s, 76 * s, 68 * s, furDark, furLight);

            // Muzzle & nose
            DrawEllipse(tex, cx, 114 * s, 36 * s, 25 * s, muzzle);
            DrawEllipse(tex, cx, 125 * s, 12 * s, 8 * s, nose);
            DrawEllipse(tex, cx - 3 * s, 127 * s, 3.5f * s, 2 * s, new Color(1f, 1f, 1f, 0.6f));

            // Rosy cheeks
            DrawEllipse(tex, 80 * s, 116 * s, 16 * s, 10 * s, cheek);
            DrawEllipse(tex, 176 * s, 116 * s, 16 * s, 10 * s, cheek);

            if (happy)
            {
                DrawSmileArc(tex, 96 * s, 144 * s, 11 * s, -7 * s, 3.5f * s, nose);
                DrawSmileArc(tex, 160 * s, 144 * s, 11 * s, -7 * s, 3.5f * s, nose);
                DrawEllipse(tex, cx, 104 * s, 18 * s, 12 * s, new Color(0.84f, 0.28f, 0.30f, 1f));
                DrawRoundedBox(tex, cx, 111 * s, 38 * s, 10 * s, 4 * s, muzzle);
            }
            else
            {
                DrawEllipse(tex, 96 * s, 148 * s, 9.5f * s, 11.5f * s, nose);
                DrawEllipse(tex, 160 * s, 148 * s, 9.5f * s, 11.5f * s, nose);
                DrawEllipse(tex, 99 * s, 152 * s, 3.5f * s, 3.5f * s, Color.white);
                DrawEllipse(tex, 163 * s, 152 * s, 3.5f * s, 3.5f * s, Color.white);
                DrawSmileArc(tex, cx, 110 * s, 15 * s, 8 * s, 2.8f * s, nose);
            }

            tex.Apply();
            return tex;
        }

        private static Texture2D CreateChefTexture(int w, int h)
        {
            Texture2D tex = NewTex(w, h);
            float cx = w * 0.5f;
            float s = w / 256f;
            Color outline = new Color(0.30f, 0.22f, 0.18f, 1f);
            Color skinDark = new Color(0.94f, 0.72f, 0.56f, 1f);
            Color skinLight = new Color(0.99f, 0.84f, 0.69f, 1f);
            Color coat = new Color(0.98f, 0.98f, 0.99f, 1f);
            Color hatShadow = new Color(0.86f, 0.89f, 0.95f, 1f);
            Color scarf = new Color(0.95f, 0.32f, 0.26f, 1f);
            Color cheek = new Color(0.98f, 0.56f, 0.55f, 0.72f);

            // Coat
            DrawEllipse(tex, cx, 34 * s, 76 * s, 52 * s, outline);
            DrawEllipseGradient(tex, cx, 36 * s, 68 * s, 46 * s, hatShadow, coat);
            DrawRoundedBox(tex, cx, 66 * s, 62 * s, 18 * s, 8 * s, scarf);

            // Face
            DrawEllipse(tex, cx, 122 * s, 62 * s, 56 * s, outline);
            DrawEllipseGradient(tex, cx, 124 * s, 55 * s, 50 * s, skinDark, skinLight);

            // Bright friendly eyes & warm curved smile
            DrawEllipse(tex, 106 * s, 128 * s, 7.5f * s, 9.5f * s, outline);
            DrawEllipse(tex, 150 * s, 128 * s, 7.5f * s, 9.5f * s, outline);
            DrawEllipse(tex, 108 * s, 132 * s, 3f * s, 3f * s, Color.white);
            DrawEllipse(tex, 152 * s, 132 * s, 3f * s, 3f * s, Color.white);
            DrawEllipse(tex, 88 * s, 110 * s, 13 * s, 8 * s, cheek);
            DrawEllipse(tex, 168 * s, 110 * s, 13 * s, 8 * s, cheek);
            DrawSmileArc(tex, cx, 108 * s, 17 * s, 10 * s, 3f * s, outline);

            // Puffy Chef Toque Hat
            DrawEllipse(tex, 88 * s, 206 * s, 36 * s, 32 * s, outline);
            DrawEllipse(tex, cx, 218 * s, 42 * s, 34 * s, outline);
            DrawEllipse(tex, 168 * s, 206 * s, 36 * s, 32 * s, outline);
            DrawRoundedBox(tex, cx, 178 * s, 114 * s, 38 * s, 10 * s, outline);

            DrawEllipseGradient(tex, 88 * s, 206 * s, 29 * s, 25 * s, hatShadow, coat);
            DrawEllipseGradient(tex, cx, 218 * s, 35 * s, 27 * s, hatShadow, coat);
            DrawEllipseGradient(tex, 168 * s, 206 * s, 29 * s, 25 * s, hatShadow, coat);
            DrawRoundedBox(tex, cx, 178 * s, 102 * s, 28 * s, 8 * s, coat);

            tex.Apply();
            return tex;
        }

        private static Texture2D CreatePlateTexture(int w, int h)
        {
            Texture2D tex = NewTex(w, h);
            float cx = w * 0.5f;
            float cy = h * 0.5f;
            Color shadow = new Color(0.18f, 0.12f, 0.06f, 0.24f);
            Color outerRim = new Color(0.76f, 0.80f, 0.85f, 1f);
            Color rimLight = new Color(0.95f, 0.96f, 0.98f, 1f);
            Color goldTrim = new Color(0.94f, 0.70f, 0.26f, 1f);
            Color innerWellShadow = new Color(0.89f, 0.91f, 0.94f, 1f);
            Color innerWell = new Color(1f, 1f, 0.99f, 1f);

            // Grounded soft shadow directly underneath the plate
            DrawEllipse(tex, cx, cy - 16, 224, 62, shadow);
            // Outer porcelain thickness
            DrawEllipseGradient(tex, cx, cy - 2, 224, 64, outerRim, rimLight);
            // Warm gold diner pinstripe
            DrawEllipse(tex, cx, cy + 2, 198, 52, goldTrim);
            // Clean white plate well centered exactly at (cx, cy + 4)
            DrawEllipseGradient(tex, cx, cy + 4, 186, 46, innerWellShadow, innerWell);

            tex.Apply();
            return tex;
        }

        private static Texture2D CreateCounterTexture(int w, int h)
        {
            Texture2D tex = NewTex(w, h);
            Color trim = new Color(0.56f, 0.33f, 0.16f, 1f);
            Color top = new Color(0.96f, 0.91f, 0.82f, 1f);
            Color front = new Color(0.82f, 0.55f, 0.31f, 1f);
            Color frontDark = new Color(0.72f, 0.45f, 0.23f, 1f);
            Color stripe = new Color(0.68f, 0.42f, 0.21f, 1f);

            DrawRoundedRectGradient(tex, w * 0.5f, 50, w - 4, 100, 12, frontDark, front);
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
            float cx = w * 0.5f;
            float s = w / 128f;
            Color outline = new Color(0.70f, 0.42f, 0.04f, 1f);
            Color goldDark = new Color(0.92f, 0.64f, 0.08f, 1f);
            Color goldBright = new Color(1f, 0.86f, 0.22f, 1f);
            Color shine = new Color(1f, 0.96f, 0.60f, 1f);

            DrawEllipse(tex, cx, cx, 58 * s, 58 * s, outline);
            DrawEllipseGradient(tex, cx, cx, 50 * s, 50 * s, goldDark, goldBright);
            DrawEllipse(tex, cx, cx, 35 * s, 35 * s, outline);
            DrawEllipseGradient(tex, cx, cx, 30 * s, 30 * s, goldBright, shine);
            DrawRoundedBox(tex, cx, cx, 14 * s, 38 * s, 6 * s, outline);
            tex.Apply();
            return tex;
        }
    }
}
