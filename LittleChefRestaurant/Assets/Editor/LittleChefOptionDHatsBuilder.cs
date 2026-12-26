using System.Collections.Generic;
using System.IO;
using LittleChefRestaurant.Economy;
using LittleChefRestaurant.Progression;
using LittleChefRestaurant.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LittleChefRestaurant.EditorTools
{
    /// <summary>
    /// Option D Enhancement: Full Chef Wardrobe — 5 Hats x 5 Bold Outfits = 25 mix-and-match looks!
    /// Gold Coins ONLY, zero gems, 100% offline.
    /// Generates modular 3-layer sprites (Outfit torso + Face base + Hat overlay) from chef_idle.png
    /// and syncs them live in the Kitchen, Wardrobe preview, and Main Menu!
    /// </summary>
    public static class LittleChefOptionDHatsBuilder
    {
        private const string RestaurantScenePath = "Assets/Scenes/Restaurant.unity";
        private const string MainMenuScenePath = "Assets/Scenes/MainMenu.unity";
        private const string HatsFolder = "Assets/ScriptableObjects/ChefHats";
        private const string OutfitsFolder = "Assets/ScriptableObjects/ChefOutfits";
        private const string FaceBasePath = "Assets/Art/Characters/chef_face_base.png";

        private static readonly Color32 OutlineCol = new Color32(77, 56, 46, 255);
        private static readonly Color WarmEspresso = new Color(0.28f, 0.16f, 0.08f, 1f);
        private static readonly Color CreamCard = new Color(1f, 0.98f, 0.93f, 1f);
        private static readonly Color SunnyOrange = new Color(0.95f, 0.56f, 0.16f, 1f);
        private static readonly Color SoftPink = new Color(0.93f, 0.36f, 0.54f, 1f);
        private static readonly Color RoyalPurple = new Color(0.42f, 0.32f, 0.78f, 1f);
        private static readonly Color GoldColor = new Color(0.96f, 0.72f, 0.14f, 1f);
        private static readonly Color SoftBlue = new Color(0.26f, 0.60f, 0.86f, 1f);

        [MenuItem("Little Chef/Enhancements/Option D: Add Chef Wardrobe (Hats & Outfits)", false, 103)]
        public static void BuildOptionD()
        {
            GenerateAllWardrobeSprites();
            CreateHatAssets();
            CreateOutfitAssets();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            WireRestaurantScene();
            WireMainMenuScene();

            EditorSceneManager.OpenScene(RestaurantScenePath, OpenSceneMode.Single);
            Debug.Log("Option D added! Chef Wardrobe (5 Hats x 5 Outfits = 25 mix-and-match looks, Gold Coins ONLY) is live!");
        }

        private static void GenerateAllWardrobeSprites()
        {
            string basePath = Path.Combine(Application.dataPath, "Art/Characters/chef_idle.png");
            if (!File.Exists(basePath))
            {
                Debug.LogError("Missing chef_idle.png at " + basePath);
                return;
            }

            Texture2D src = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            src.LoadImage(File.ReadAllBytes(basePath));
            int w = src.width;
            int h = src.height;

            // 1. Face-only base layer (y = 88..202).
            // At y=98 the chin-to-shoulder pinch is x=111..209 (half-width 49px).
            // Clearing pixels outside half-width 48px below y=99 removes 100% of stray Classic shoulders
            // while keeping the entire rounded chin outline intact!
            Texture2D faceBase = ExtractRegion(src, 88, 202);
            for (int y = 88; y < 99; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    if (Mathf.Abs(x - 160) > 48)
                    {
                        faceBase.SetPixel(x, y, Color.clear);
                    }
                }
            }
            faceBase.Apply();
            SaveSprite(FaceBasePath, faceBase, destroyAfter: false);

            // 2. Five Hat Overlay layers (transparent head/body) + 5 full card preview sprites
            Texture2D hatClassicOv = ExtractRegion(src, 200, h);
            Texture2D hatBerryOv = PaintBerryHatOverlay(w, h);
            Texture2D hatBunnyOv = PaintBunnyHatOverlay(w, h);
            Texture2D hatRainbowOv = PaintRainbowHatOverlay(w, h);
            Texture2D hatCrownOv = PaintCrownHatOverlay(w, h);

            Texture2D outfitClassicLayer = ExtractRegion(src, 0, 102);

            SaveSprite("Assets/Art/Characters/chef_hat_overlay_classic.png", hatClassicOv, false);
            SaveSprite("Assets/Art/Characters/chef_hat_overlay_berry.png", hatBerryOv, false);
            SaveSprite("Assets/Art/Characters/chef_hat_overlay_bunny.png", hatBunnyOv, false);
            SaveSprite("Assets/Art/Characters/chef_hat_overlay_rainbow.png", hatRainbowOv, false);
            SaveSprite("Assets/Art/Characters/chef_hat_overlay_crown.png", hatCrownOv, false);

            SaveSprite("Assets/Art/Characters/chef_hat_berry.png", Composite3(outfitClassicLayer, faceBase, hatBerryOv), true);
            SaveSprite("Assets/Art/Characters/chef_hat_bunny.png", Composite3(outfitClassicLayer, faceBase, hatBunnyOv), true);
            SaveSprite("Assets/Art/Characters/chef_hat_rainbow.png", Composite3(outfitClassicLayer, faceBase, hatRainbowOv), true);
            SaveSprite("Assets/Art/Characters/chef_hat_crown.png", Composite3(outfitClassicLayer, faceBase, hatCrownOv), true);

            // 3. Five bold Outfit torso layers + 5 full card preview sprites
            Texture2D outfitFlameLayer = PaintFlameOutfit(w, h);
            Texture2D outfitBerryLayer = PaintBerryOutfit(w, h);
            Texture2D outfitGalaxyLayer = PaintGalaxyOutfit(w, h);
            Texture2D outfitRoyalLayer = PaintRoyalOutfit(w, h);

            SaveSprite("Assets/Art/Characters/chef_outfit_classic.png", outfitClassicLayer, false);
            SaveSprite("Assets/Art/Characters/chef_outfit_flame.png", outfitFlameLayer, false);
            SaveSprite("Assets/Art/Characters/chef_outfit_berry.png", outfitBerryLayer, false);
            SaveSprite("Assets/Art/Characters/chef_outfit_galaxy.png", outfitGalaxyLayer, false);
            SaveSprite("Assets/Art/Characters/chef_outfit_royal.png", outfitRoyalLayer, false);

            SaveSprite("Assets/Art/Characters/chef_outfit_preview_classic.png", Composite3(outfitClassicLayer, faceBase, hatClassicOv), true);
            SaveSprite("Assets/Art/Characters/chef_outfit_preview_flame.png", Composite3(outfitFlameLayer, faceBase, hatClassicOv), true);
            SaveSprite("Assets/Art/Characters/chef_outfit_preview_berry.png", Composite3(outfitBerryLayer, faceBase, hatClassicOv), true);
            SaveSprite("Assets/Art/Characters/chef_outfit_preview_galaxy.png", Composite3(outfitGalaxyLayer, faceBase, hatClassicOv), true);
            SaveSprite("Assets/Art/Characters/chef_outfit_preview_royal.png", Composite3(outfitRoyalLayer, faceBase, hatClassicOv), true);

            // Clean up working textures
            Object.DestroyImmediate(src);
            Object.DestroyImmediate(faceBase);
            Object.DestroyImmediate(hatClassicOv);
            Object.DestroyImmediate(hatBerryOv);
            Object.DestroyImmediate(hatBunnyOv);
            Object.DestroyImmediate(hatRainbowOv);
            Object.DestroyImmediate(hatCrownOv);
            Object.DestroyImmediate(outfitClassicLayer);
            Object.DestroyImmediate(outfitFlameLayer);
            Object.DestroyImmediate(outfitBerryLayer);
            Object.DestroyImmediate(outfitGalaxyLayer);
            Object.DestroyImmediate(outfitRoyalLayer);
        }

        private static Texture2D Blank(int w, int h)
        {
            Texture2D t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            t.SetPixels32(new Color32[w * h]);
            return t;
        }

        private static Texture2D ExtractRegion(Texture2D src, int yMin, int yMax)
        {
            int w = src.width;
            int h = src.height;
            Texture2D t = Blank(w, h);
            Color32[] sPx = src.GetPixels32();
            Color32[] dPx = t.GetPixels32();
            int start = Mathf.Clamp(yMin, 0, h);
            int end = Mathf.Clamp(yMax, 0, h);
            for (int y = start; y < end; y++)
                for (int x = 0; x < w; x++)
                    dPx[y * w + x] = sPx[y * w + x];
            t.SetPixels32(dPx);
            t.Apply();
            return t;
        }

        private static Texture2D Composite3(Texture2D bottom, Texture2D mid, Texture2D top)
        {
            int w = bottom.width;
            int h = bottom.height;
            Texture2D outTex = Blank(w, h);
            Color32[] o = outTex.GetPixels32();
            BlendInto(o, bottom.GetPixels32());
            BlendInto(o, mid.GetPixels32());
            BlendInto(o, top.GetPixels32());
            outTex.SetPixels32(o);
            outTex.Apply();
            return outTex;
        }

        private static void BlendInto(Color32[] dst, Color32[] src)
        {
            for (int i = 0; i < dst.Length; i++)
            {
                float sa = src[i].a / 255f;
                if (sa <= 0.001f) continue;
                float da = dst[i].a / 255f;
                float outA = sa + da * (1f - sa);
                if (outA <= 0.001f) continue;
                byte r = (byte)Mathf.RoundToInt((src[i].r * sa + dst[i].r * da * (1f - sa)) / outA);
                byte g = (byte)Mathf.RoundToInt((src[i].g * sa + dst[i].g * da * (1f - sa)) / outA);
                byte b = (byte)Mathf.RoundToInt((src[i].b * sa + dst[i].b * da * (1f - sa)) / outA);
                dst[i] = new Color32(r, g, b, (byte)Mathf.RoundToInt(outA * 255f));
            }
        }

        // --- HAT OVERLAYS ---
        private static Texture2D PaintBerryHatOverlay(int w, int h)
        {
            Texture2D t = Blank(w, h);
            Color berryDark = new Color(0.84f, 0.24f, 0.38f, 1f);
            Color berryMain = new Color(0.96f, 0.38f, 0.52f, 1f);
            Color berryShine = new Color(1f, 0.68f, 0.76f, 1f);
            Color creamBand = new Color(1f, 0.96f, 0.90f, 1f);
            Color leafGreen = new Color(0.28f, 0.76f, 0.36f, 1f);

            FillOutlineEllipse(t, 160, 246, 86, 52, 8f, berryMain);
            FillEllipse(t, 160, 250, 74, 42, berryDark);
            FillEllipse(t, 156, 258, 66, 36, berryMain);
            FillEllipse(t, 134, 272, 22, 10, berryShine);

            FillEllipse(t, 118, 248, 7, 7, creamBand);
            FillEllipse(t, 148, 260, 7, 7, creamBand);
            FillEllipse(t, 182, 258, 7, 7, creamBand);
            FillEllipse(t, 206, 244, 7, 7, creamBand);
            FillEllipse(t, 166, 240, 6, 6, creamBand);

            FillOutlineEllipse(t, 160, 299, 9, 11, 5f, new Color(0.22f, 0.60f, 0.26f, 1f));
            FillOutlineEllipse(t, 140, 290, 22, 10, 5f, leafGreen);
            FillOutlineEllipse(t, 180, 290, 22, 10, 5f, leafGreen);
            FillOutlineEllipse(t, 160, 288, 16, 10, 5f, leafGreen);

            FillOutlineRoundedBox(t, 160, 212, 142, 30, 12f, 8f, creamBand);
            t.Apply();
            return t;
        }

        private static Texture2D PaintBunnyHatOverlay(int w, int h)
        {
            Texture2D t = Blank(w, h);
            Color fur = new Color(0.98f, 0.96f, 0.94f, 1f);
            Color earPink = new Color(1f, 0.72f, 0.80f, 1f);

            FillOutlineTiltedEllipse(t, 118, 266, 21, 41, -0.22f, 6f, fur);
            FillTiltedEllipse(t, 118, 266, 10, 26, -0.22f, earPink);

            FillOutlineTiltedEllipse(t, 202, 266, 21, 41, 0.22f, 6f, fur);
            FillTiltedEllipse(t, 202, 266, 10, 26, 0.22f, earPink);

            FillOutlineEllipse(t, 120, 240, 34, 28, 7f, fur);
            FillOutlineEllipse(t, 200, 240, 34, 28, 7f, fur);
            FillOutlineEllipse(t, 160, 246, 44, 34, 7f, fur);
            FillEllipse(t, 120, 240, 33, 27, fur);
            FillEllipse(t, 200, 240, 33, 27, fur);
            FillEllipse(t, 160, 246, 43, 33, fur);

            FillOutlineRoundedBox(t, 160, 212, 144, 32, 12f, 8f, fur);
            t.Apply();
            return t;
        }

        private static Texture2D PaintRainbowHatOverlay(int w, int h)
        {
            Texture2D t = Blank(w, h);
            Color[] stripes =
            {
                new Color(0.98f, 0.42f, 0.42f, 1f),
                new Color(0.99f, 0.68f, 0.24f, 1f),
                new Color(1.00f, 0.90f, 0.30f, 1f),
                new Color(0.42f, 0.86f, 0.46f, 1f),
                new Color(0.38f, 0.72f, 0.98f, 1f),
                new Color(0.76f, 0.54f, 0.96f, 1f)
            };

            FillEllipse(t, 114, 256, 47, 41, OutlineCol);
            FillEllipse(t, 206, 256, 47, 41, OutlineCol);
            FillEllipse(t, 160, 268, 53, 45, OutlineCol);

            for (int y = 216; y < 316; y++)
            {
                for (int x = 68; x < 252; x++)
                {
                    if (InEllipse(x, y, 114, 256, 39, 33) || InEllipse(x, y, 206, 256, 39, 33) || InEllipse(x, y, 160, 268, 45, 37))
                    {
                        float u = Mathf.Clamp01((x - 74f) / 172f);
                        int idx = Mathf.Clamp(Mathf.FloorToInt(u * stripes.Length), 0, stripes.Length - 1);
                        t.SetPixel(x, y, stripes[idx]);
                    }
                }
            }

            FillOutlineRoundedBox(t, 160, 212, 144, 32, 12f, 8f, new Color(1f, 0.99f, 0.97f, 1f));
            t.Apply();
            return t;
        }

        private static Texture2D PaintCrownHatOverlay(int w, int h)
        {
            Texture2D t = Blank(w, h);
            Color gold = new Color(1f, 0.80f, 0.16f, 1f);
            Color goldDark = new Color(0.88f, 0.60f, 0.08f, 1f);
            Color goldShine = new Color(1f, 0.94f, 0.56f, 1f);

            FillCrownBody(t, true);
            FillCrownBody(t, false);

            FillRoundedBox(t, 160, 216, 134, 20, 8f, goldDark);
            FillRoundedBox(t, 160, 224, 134, 14, 6f, gold);
            FillEllipse(t, 160, 266, 14, 18, goldShine);

            FillOutlineEllipse(t, 98, 286, 10, 10, 5f, gold);
            FillOutlineEllipse(t, 160, 298, 12, 12, 5f, goldShine);
            FillOutlineEllipse(t, 222, 286, 10, 10, 5f, gold);

            FillOutlineEllipse(t, 118, 222, 9, 9, 4f, new Color(0.95f, 0.30f, 0.38f, 1f));
            FillOutlineEllipse(t, 160, 224, 11, 11, 4f, new Color(0.28f, 0.78f, 0.96f, 1f));
            FillOutlineEllipse(t, 202, 222, 9, 9, 4f, new Color(0.30f, 0.82f, 0.44f, 1f));

            t.Apply();
            return t;
        }

        // --- BOLD, EPIC OUTFIT TORSO LAYERS (y = 0..98) ---
        private static Texture2D PaintFlameOutfit(int w, int h)
        {
            Texture2D t = Blank(w, h);
            Color coatDark = new Color(0.18f, 0.19f, 0.24f, 1f);
            Color coatMid = new Color(0.25f, 0.26f, 0.32f, 1f);
            Color flameOrange = new Color(0.99f, 0.50f, 0.12f, 1f);
            Color flameGold = new Color(1f, 0.80f, 0.20f, 1f);
            Color crimsonScarf = new Color(0.90f, 0.20f, 0.22f, 1f);

            // Bold dark pro chef jacket silhouette
            FillTorsoBody(t, coatDark, coatMid);

            // Fiery orange-gold trim stripe along the bottom & center V
            PaintInsideTorso(t, (x, y) =>
            {
                if (y < 24 && (y + Mathf.Sin(x * 0.22f) * 8f) < 20f) return flameOrange;
                if (y < 14 && (y + Mathf.Sin(x * 0.22f + 1.2f) * 6f) < 12f) return flameGold;
                if (Mathf.Abs(x - 160) < 4) return flameOrange;
                return (Color?)null;
            });

            // Crimson scarf around collar
            FillOutlineRoundedBox(t, 160, 82, 96, 20, 9f, 5f, crimsonScarf);

            // Gleaming double-breasted gold chef buttons
            DrawButtonPair(t, 134, 186, 54, 7f, flameGold);
            DrawButtonPair(t, 134, 186, 30, 7f, flameGold);

            // Sharp gold shoulder stripes
            FillRoundedBox(t, 92, 66, 34, 10, 4f, flameOrange);
            FillRoundedBox(t, 228, 66, 34, 10, 4f, flameOrange);
            t.Apply();
            return t;
        }

        private static Texture2D PaintBerryOutfit(int w, int h)
        {
            Texture2D t = Blank(w, h);
            Color pinkCoat = new Color(0.97f, 0.54f, 0.68f, 1f);
            Color pinkDark = new Color(0.88f, 0.36f, 0.52f, 1f);
            Color creamApron = new Color(1f, 0.97f, 0.91f, 1f);
            Color mintBow = new Color(0.30f, 0.78f, 0.58f, 1f);

            FillTorsoBody(t, pinkDark, pinkCoat);

            // Crisp cream baker apron panel in center
            PaintInsideTorso(t, (x, y) =>
            {
                if (Mathf.Abs(x - 160) < 48 && y < 78) return creamApron;
                return (Color?)null;
            });

            // Cute rosy heart badge on chest
            FillEllipse(t, 152, 42, 10, 10, pinkDark);
            FillEllipse(t, 168, 42, 10, 10, pinkDark);
            for (int y = 24; y <= 40; y++)
            {
                float hw = Mathf.Lerp(1f, 18f, (y - 24f) / 16f);
                for (int x = Mathf.RoundToInt(160 - hw); x <= Mathf.RoundToInt(160 + hw); x++)
                    t.SetPixel(x, y, pinkDark);
            }

            // Adorable mint-green bow tie at collar
            FillOutlineEllipse(t, 140, 82, 18, 10, 4f, mintBow);
            FillOutlineEllipse(t, 180, 82, 18, 10, 4f, mintBow);
            FillOutlineEllipse(t, 160, 82, 9, 9, 4f, new Color(1f, 0.88f, 0.42f, 1f));
            t.Apply();
            return t;
        }

        private static Texture2D PaintGalaxyOutfit(int w, int h)
        {
            Texture2D t = Blank(w, h);
            Color spaceDeep = new Color(0.14f, 0.16f, 0.42f, 1f);
            Color spaceBright = new Color(0.24f, 0.28f, 0.62f, 1f);
            Color cyanGlow = new Color(0.32f, 0.86f, 1f, 1f);
            Color starGold = new Color(1f, 0.90f, 0.34f, 1f);

            FillTorsoBody(t, spaceDeep, spaceBright);

            // Bold diagonal royal-gold sash
            PaintInsideTorso(t, (x, y) =>
            {
                float line = (x - 160) * 0.55f + (y - 44);
                if (Mathf.Abs(line) < 12f) return starGold;
                return (Color?)null;
            });

            // Twinkling stars scattered on suit
            DrawTinyStar(t, 104, 46, starGold);
            DrawTinyStar(t, 128, 22, cyanGlow);
            DrawTinyStar(t, 212, 54, cyanGlow);
            DrawTinyStar(t, 198, 24, starGold);
            DrawTinyStar(t, 160, 60, Color.white);

            // Glowing sky-cyan collar band
            FillOutlineRoundedBox(t, 160, 82, 98, 18, 8f, 5f, cyanGlow);
            t.Apply();
            return t;
        }

        private static Texture2D PaintRoyalOutfit(int w, int h)
        {
            Texture2D t = Blank(w, h);
            Color crimsonDark = new Color(0.62f, 0.10f, 0.16f, 1f);
            Color crimsonMain = new Color(0.84f, 0.16f, 0.24f, 1f);
            Color gold = new Color(1f, 0.80f, 0.18f, 1f);
            Color goldTrim = new Color(0.90f, 0.62f, 0.10f, 1f);
            Color fur = new Color(0.99f, 0.97f, 0.94f, 1f);

            FillTorsoBody(t, crimsonDark, crimsonMain);

            // Regal golden center stripe + trim
            PaintInsideTorso(t, (x, y) =>
            {
                if (Mathf.Abs(x - 160) < 18) return gold;
                if (Mathf.Abs(x - 160) < 23) return goldTrim;
                return (Color?)null;
            });

            // Bold golden shoulder epaulets (gives awesome Master Chef silhouette!)
            FillOutlineRoundedBox(t, 92, 68, 42, 18, 8f, 5f, gold);
            FillOutlineRoundedBox(t, 228, 68, 42, 18, 8f, 5f, gold);

            // Fluffy white royal collar with tiny dark spots
            FillOutlineRoundedBox(t, 160, 82, 114, 22, 10f, 5f, fur);
            FillEllipse(t, 126, 82, 3, 4, OutlineCol);
            FillEllipse(t, 160, 82, 3, 4, OutlineCol);
            FillEllipse(t, 194, 82, 3, 4, OutlineCol);

            // Gleaming ruby & sapphire royal buttons down the center
            FillOutlineEllipse(t, 160, 56, 7, 7, 3f, new Color(0.28f, 0.78f, 0.96f, 1f));
            FillOutlineEllipse(t, 160, 32, 7, 7, 3f, new Color(0.98f, 0.94f, 0.56f, 1f));
            t.Apply();
            return t;
        }

        private static void FillTorsoBody(Texture2D t, Color shadeCol, Color mainCol)
        {
            FillOutlineEllipse(t, 160, 42, 88, 52, 8f, shadeCol);
            FillEllipse(t, 160, 46, 80, 46, mainCol);
        }

        private static void PaintInsideTorso(Texture2D t, System.Func<int, int, Color?> picker)
        {
            for (int y = 0; y < 96; y++)
            {
                for (int x = 70; x < 250; x++)
                {
                    if (!InEllipse(x, y, 160, 42, 84, 48)) continue;
                    Color? c = picker(x, y);
                    if (c.HasValue) t.SetPixel(x, y, c.Value);
                }
            }
        }

        private static void DrawButtonPair(Texture2D t, int lx, int rx, int y, float r, Color fill)
        {
            FillOutlineEllipse(t, lx, y, r, r, 3f, fill);
            FillOutlineEllipse(t, rx, y, r, r, 3f, fill);
        }

        private static void DrawTinyStar(Texture2D t, int cx, int cy, Color col)
        {
            FillEllipse(t, cx, cy, 4, 4, col);
            FillRoundedBox(t, cx, cy, 16, 4, 2, col);
            FillRoundedBox(t, cx, cy, 4, 16, 2, col);
        }

        private static void FillCrownBody(Texture2D t, bool outline)
        {
            float pad = outline ? 8f : 0f;
            Color col = outline ? (Color)OutlineCol : new Color(1f, 0.80f, 0.16f, 1f);
            for (int y = Mathf.FloorToInt(198 - pad * 0.5f); y <= Mathf.CeilToInt(296 + pad); y++)
            {
                for (int x = Mathf.FloorToInt(90 - pad); x <= Mathf.CeilToInt(230 + pad); x++)
                {
                    if (x < 0 || x >= t.width || y < 0 || y >= t.height) continue;
                    float halfW = Mathf.Lerp(64f, 70f, Mathf.Clamp01((y - 200f) / 92f)) + pad;
                    if (Mathf.Abs(x - 160f) > halfW) continue;
                    if (y < 198 - (outline ? 5f : 0f)) continue;
                    if (y <= CrownTopHeight(x) + pad) t.SetPixel(x, y, col);
                }
            }
        }

        private static float CrownTopHeight(float x)
        {
            if (x <= 98f) return 286f;
            if (x <= 128f) return Mathf.Lerp(286f, 246f, (x - 98f) / 30f);
            if (x <= 160f) return Mathf.Lerp(246f, 296f, (x - 128f) / 32f);
            if (x <= 192f) return Mathf.Lerp(296f, 246f, (x - 160f) / 32f);
            if (x <= 222f) return Mathf.Lerp(246f, 286f, (x - 192f) / 30f);
            return 286f;
        }

        private static void SaveSprite(string assetPath, Texture2D tex, bool destroyAfter)
        {
            string fullPath = Path.Combine(Application.dataPath, assetPath.Substring("Assets/".Length));
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
            File.WriteAllBytes(fullPath, tex.EncodeToPNG());
            if (destroyAfter) Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            TextureImporter ti = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (ti != null)
            {
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.alphaIsTransparency = true;
                ti.mipmapEnabled = false;
                ti.maxTextureSize = 512;
                ti.SaveAndReimport();
            }
        }

        private static void CreateHatAssets()
        {
            Directory.CreateDirectory(Path.Combine(Application.dataPath, "ScriptableObjects/ChefHats"));
            CreateHatSO("ChefHat_Classic.asset", "hat_classic", "Classic Toque", "Cozy starter chef hat!", 0, true, "Assets/Art/Characters/chef_idle.png", "Assets/Art/Characters/chef_hat_overlay_classic.png");
            CreateHatSO("ChefHat_Berry.asset", "hat_berry", "Berry Sweet Hat", "Rosy berry baker hat!", 80, false, "Assets/Art/Characters/chef_hat_berry.png", "Assets/Art/Characters/chef_hat_overlay_berry.png");
            CreateHatSO("ChefHat_Bunny.asset", "hat_bunny", "Bunny Ears Hat", "Floppy happy chef ears!", 120, false, "Assets/Art/Characters/chef_hat_bunny.png", "Assets/Art/Characters/chef_hat_overlay_bunny.png");
            CreateHatSO("ChefHat_Rainbow.asset", "hat_rainbow", "Rainbow Chef Hat", "Cheerful rainbow puffs!", 180, false, "Assets/Art/Characters/chef_hat_rainbow.png", "Assets/Art/Characters/chef_hat_overlay_rainbow.png");
            CreateHatSO("ChefHat_Crown.asset", "hat_crown", "Golden Crown", "Shiny Master Chef crown!", 300, false, "Assets/Art/Characters/chef_hat_crown.png", "Assets/Art/Characters/chef_hat_overlay_crown.png");
        }

        private static void CreateHatSO(string file, string id, string name, string desc, int cost, bool free, string previewPath, string overlayPath)
        {
            string path = $"{HatsFolder}/{file}";
            ChefHatData so = AssetDatabase.LoadAssetAtPath<ChefHatData>(path) ?? ScriptableObject.CreateInstance<ChefHatData>();
            if (!AssetDatabase.Contains(so)) AssetDatabase.CreateAsset(so, path);
            so.worldId = "world1"; so.hatId = id; so.displayName = name; so.description = desc; so.coinCost = cost; so.isDefaultFree = free;
            so.chefSprite = AssetDatabase.LoadAssetAtPath<Sprite>(previewPath);
            so.hatOverlaySprite = AssetDatabase.LoadAssetAtPath<Sprite>(overlayPath);
            EditorUtility.SetDirty(so);
        }

        private static void CreateOutfitAssets()
        {
            Directory.CreateDirectory(Path.Combine(Application.dataPath, "ScriptableObjects/ChefOutfits"));
            CreateOutfitSO("ChefOutfit_Classic.asset", "outfit_classic", "Classic Coat", "Clean white starter coat!", 0, true, "Assets/Art/Characters/chef_outfit_classic.png", "Assets/Art/Characters/chef_outfit_preview_classic.png");
            CreateOutfitSO("ChefOutfit_Flame.asset", "outfit_flame", "Sizzle Pro Jacket", "Bold black coat with flames!", 100, false, "Assets/Art/Characters/chef_outfit_flame.png", "Assets/Art/Characters/chef_outfit_preview_flame.png");
            CreateOutfitSO("ChefOutfit_Berry.asset", "outfit_berry", "Sweet Baker Apron", "Heart apron & mint bow tie!", 140, false, "Assets/Art/Characters/chef_outfit_berry.png", "Assets/Art/Characters/chef_outfit_preview_berry.png");
            CreateOutfitSO("ChefOutfit_Galaxy.asset", "outfit_galaxy", "Starlight Chef Suit", "Royal suit with gold sash!", 200, false, "Assets/Art/Characters/chef_outfit_galaxy.png", "Assets/Art/Characters/chef_outfit_preview_galaxy.png");
            CreateOutfitSO("ChefOutfit_Royal.asset", "outfit_royal", "Golden Master Robe", "Grand royal crimson robe!", 320, false, "Assets/Art/Characters/chef_outfit_royal.png", "Assets/Art/Characters/chef_outfit_preview_royal.png");
        }

        private static void CreateOutfitSO(string file, string id, string name, string desc, int cost, bool free, string layerPath, string previewPath)
        {
            string path = $"{OutfitsFolder}/{file}";
            ChefOutfitData so = AssetDatabase.LoadAssetAtPath<ChefOutfitData>(path) ?? ScriptableObject.CreateInstance<ChefOutfitData>();
            if (!AssetDatabase.Contains(so)) AssetDatabase.CreateAsset(so, path);
            so.worldId = "world1"; so.outfitId = id; so.displayName = name; so.description = desc; so.coinCost = cost; so.isDefaultFree = free;
            so.outfitLayerSprite = AssetDatabase.LoadAssetAtPath<Sprite>(layerPath);
            so.previewChefSprite = AssetDatabase.LoadAssetAtPath<Sprite>(previewPath);
            EditorUtility.SetDirty(so);
        }

        private static List<ChefHatData> LoadAllHats() => new List<ChefHatData>
        {
            AssetDatabase.LoadAssetAtPath<ChefHatData>($"{HatsFolder}/ChefHat_Classic.asset"),
            AssetDatabase.LoadAssetAtPath<ChefHatData>($"{HatsFolder}/ChefHat_Berry.asset"),
            AssetDatabase.LoadAssetAtPath<ChefHatData>($"{HatsFolder}/ChefHat_Bunny.asset"),
            AssetDatabase.LoadAssetAtPath<ChefHatData>($"{HatsFolder}/ChefHat_Rainbow.asset"),
            AssetDatabase.LoadAssetAtPath<ChefHatData>($"{HatsFolder}/ChefHat_Crown.asset")
        };

        private static List<ChefOutfitData> LoadAllOutfits() => new List<ChefOutfitData>
        {
            AssetDatabase.LoadAssetAtPath<ChefOutfitData>($"{OutfitsFolder}/ChefOutfit_Classic.asset"),
            AssetDatabase.LoadAssetAtPath<ChefOutfitData>($"{OutfitsFolder}/ChefOutfit_Flame.asset"),
            AssetDatabase.LoadAssetAtPath<ChefOutfitData>($"{OutfitsFolder}/ChefOutfit_Berry.asset"),
            AssetDatabase.LoadAssetAtPath<ChefOutfitData>($"{OutfitsFolder}/ChefOutfit_Galaxy.asset"),
            AssetDatabase.LoadAssetAtPath<ChefOutfitData>($"{OutfitsFolder}/ChefOutfit_Royal.asset")
        };

        private static void WireRestaurantScene()
        {
            Scene scene = EditorSceneManager.OpenScene(RestaurantScenePath, OpenSceneMode.Single);
            GameObject mgrRoot = GameObject.Find("Managers");
            Transform canvasTr = GameObject.Find("RestaurantCanvas")?.transform;
            if (mgrRoot == null || canvasTr == null) return;

            List<ChefHatData> hats = LoadAllHats();
            List<ChefOutfitData> outfits = LoadAllOutfits();
            Sprite faceBase = AssetDatabase.LoadAssetAtPath<Sprite>(FaceBasePath);
            EconomyManager econ = mgrRoot.GetComponent<EconomyManager>();

            ChefHatManager hatMgr = mgrRoot.GetComponent<ChefHatManager>() ?? mgrRoot.AddComponent<ChefHatManager>();
            SerializedObject hmSO = new SerializedObject(hatMgr);
            hmSO.FindProperty("economyManager").objectReferenceValue = econ;
            FillList(hmSO.FindProperty("allHats"), hats);
            FillList(hmSO.FindProperty("allOutfits"), outfits);
            hmSO.ApplyModifiedPropertiesWithoutUndo();

            // Live 3-layer Chef avatar in the kitchen (behind AssemblyPlate!)
            Transform counterPanel = GameObject.Find("CounterPanel")?.transform;
            if (counterPanel != null)
            {
                Transform oldAvatar = counterPanel.Find("ChefKitchenAvatar");
                if (oldAvatar != null) Object.DestroyImmediate(oldAvatar.gameObject);

                GameObject avatarGo = new GameObject("ChefKitchenAvatar", typeof(RectTransform), typeof(Image));
                avatarGo.transform.SetParent(counterPanel, false);
                avatarGo.transform.SetAsFirstSibling();
                avatarGo.GetComponent<RectTransform>().SetRect(new Vector2(0.145f, 0.785f), new Vector2(190f, 190f));
                Image aImg = avatarGo.GetComponent<Image>();
                aImg.sprite = faceBase; aImg.preserveAspect = true; aImg.raycastTarget = false;
                Build3LayerSync(avatarGo, faceBase, hats, outfits);
            }

            // Tabbed Wardrobe UI
            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null) uiFont = Font.CreateDynamicFontFromOSFont("Arial", 32);
            Sprite rounded = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/ui_rounded_rect.png");

            Transform oldPanel = canvasTr.Find("ChefHatPanel");
            if (oldPanel != null) Object.DestroyImmediate(oldPanel.gameObject);

            GameObject panel = new GameObject("ChefHatPanel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(canvasTr, false);
            RectTransform pRt = panel.GetComponent<RectTransform>();
            pRt.anchorMin = Vector2.zero; pRt.anchorMax = Vector2.one; pRt.offsetMin = Vector2.zero; pRt.offsetMax = Vector2.zero;
            panel.GetComponent<Image>().color = new Color(0.14f, 0.10f, 0.06f, 0.70f);

            GameObject card = Card("WardrobeCard", panel.transform, rounded, CreamCard, new Vector2(0.5f, 0.5f), new Vector2(920f, 1420f));
            Txt("Title", card.transform, uiFont, "Chef Wardrobe", 42, FontStyle.Bold, WarmEspresso, TextAnchor.MiddleCenter).rectTransform.SetRect(new Vector2(0.5f, 0.955f), new Vector2(800f, 56f));
            Text coinsTxt = Txt("CoinsText", card.transform, uiFont, "0 Coins", 28, FontStyle.Bold, GoldColor, TextAnchor.MiddleCenter);
            coinsTxt.rectTransform.SetRect(new Vector2(0.5f, 0.910f), new Vector2(400f, 40f));

            // 3-Layer Hero Preview (Draw order: Parent=Outfit -> Child0=FaceBase -> Child1=HatOverlay)
            GameObject previewBg = Card("HeroPreviewCard", card.transform, rounded, new Color(1f, 0.93f, 0.76f, 1f), new Vector2(0.5f, 0.805f), new Vector2(540f, 224f));
            GameObject heroRootGo = new GameObject("HeroChefRoot", typeof(RectTransform), typeof(Image));
            heroRootGo.transform.SetParent(previewBg.transform, false);
            heroRootGo.GetComponent<RectTransform>().SetRect(new Vector2(0.5f, 0.59f), new Vector2(160f, 160f));
            Image heroOutfit = heroRootGo.GetComponent<Image>(); heroOutfit.sprite = outfits[0]?.outfitLayerSprite; heroOutfit.preserveAspect = true; heroOutfit.raycastTarget = false;
            Image heroFace = CreateLayerChild("FaceBase", heroRootGo.transform, faceBase, asFirstSibling: true);
            Image heroHat = CreateLayerChild("HatOverlay", heroRootGo.transform, hats[0]?.hatOverlaySprite, asFirstSibling: false);
            Text heroNameTxt = Txt("HeroLookName", previewBg.transform, uiFont, "Classic Toque  +  Classic Coat", 22, FontStyle.Bold, WarmEspresso, TextAnchor.MiddleCenter);
            heroNameTxt.rectTransform.SetRect(new Vector2(0.5f, 0.12f), new Vector2(510f, 40f));

            // Tabs
            Button hatsTab = Btn("HatsTabButton", card.transform, uiFont, rounded, "HATS (5)", SoftPink, Color.white, 26, new Vector2(0.28f, 0.695f), new Vector2(360f, 64f));
            Button outfitsTab = Btn("OutfitsTabButton", card.transform, uiFont, rounded, "OUTFITS (5)", RoyalPurple, Color.white, 26, new Vector2(0.72f, 0.695f), new Vector2(360f, 64f));

            Text fbTxt = Txt("FeedbackText", card.transform, uiFont, "Mix & match Hats + Outfits with Gold Coins!", 22, FontStyle.Bold, SoftBlue, TextAnchor.MiddleCenter);
            fbTxt.rectTransform.SetRect(new Vector2(0.5f, 0.642f), new Vector2(840f, 38f));

            GameObject hatsList = new GameObject("HatsListRoot", typeof(RectTransform));
            hatsList.transform.SetParent(card.transform, false);
            Stretch(hatsList.GetComponent<RectTransform>());

            GameObject outfitsList = new GameObject("OutfitsListRoot", typeof(RectTransform));
            outfitsList.transform.SetParent(card.transform, false);
            Stretch(outfitsList.GetComponent<RectTransform>());

            ChefHatShopUI shopUI = panel.AddComponent<ChefHatShopUI>();
            SerializedObject sSO = new SerializedObject(shopUI);
            sSO.FindProperty("hatManager").objectReferenceValue = hatMgr;
            sSO.FindProperty("economyManager").objectReferenceValue = econ;
            sSO.FindProperty("panelRoot").objectReferenceValue = panel;
            sSO.FindProperty("heroOutfitImage").objectReferenceValue = heroOutfit;
            sSO.FindProperty("heroFaceImage").objectReferenceValue = heroFace;
            sSO.FindProperty("heroHatOverlayImage").objectReferenceValue = heroHat;
            sSO.FindProperty("heroNameText").objectReferenceValue = heroNameTxt;
            sSO.FindProperty("hatsTabButton").objectReferenceValue = hatsTab;
            sSO.FindProperty("hatsTabImage").objectReferenceValue = hatsTab.GetComponent<Image>();
            sSO.FindProperty("outfitsTabButton").objectReferenceValue = outfitsTab;
            sSO.FindProperty("outfitsTabImage").objectReferenceValue = outfitsTab.GetComponent<Image>();
            sSO.FindProperty("hatsListRoot").objectReferenceValue = hatsList;
            sSO.FindProperty("outfitsListRoot").objectReferenceValue = outfitsList;
            sSO.FindProperty("coinsText").objectReferenceValue = coinsTxt;
            sSO.FindProperty("feedbackText").objectReferenceValue = fbTxt;
            Button closeBtn = Btn("CloseButton", card.transform, uiFont, rounded, "Close", SoftBlue, Color.white, 30, new Vector2(0.5f, 0.050f), new Vector2(320f, 72f));
            sSO.FindProperty("closeButton").objectReferenceValue = closeBtn;

            // Populate 5 Hat Cards
            SerializedProperty hProp = sSO.FindProperty("cards");
            hProp.ClearArray();
            for (int i = 0; i < hats.Count; i++)
            {
                ChefHatData h = hats[i];
                if (h == null) continue;
                BuildCardRow(hatsList.transform, $"HatRow_{h.hatId}", 0.562f - i * 0.105f, uiFont, rounded, h.displayName, h.description, h.chefSprite, h.isDefaultFree ? "WEAR" : $"{h.coinCost} Coins", hProp, i, h);
            }

            // Populate 5 Outfit Cards
            SerializedProperty oProp = sSO.FindProperty("outfitCards");
            oProp.ClearArray();
            for (int i = 0; i < outfits.Count; i++)
            {
                ChefOutfitData o = outfits[i];
                if (o == null) continue;
                BuildCardRow(outfitsList.transform, $"OutfitRow_{o.outfitId}", 0.562f - i * 0.105f, uiFont, rounded, o.displayName, o.description, o.previewChefSprite, o.isDefaultFree ? "WEAR" : $"{o.coinCost} Coins", oProp, i, o);
            }

            outfitsList.SetActive(false);
            sSO.ApplyModifiedPropertiesWithoutUndo();
            panel.SetActive(false);

            // Wire Quick Menu button cleanly (preserving DailyMenuBadge!)
            QuickMenuUI qmUI = Object.FindAnyObjectByType<QuickMenuUI>(FindObjectsInactive.Include);
            if (qmUI != null)
            {
                Transform qmCard = qmUI.transform.Find("QuickMenuCard");
                if (qmCard != null)
                {
                    qmCard.GetComponent<RectTransform>().sizeDelta = new Vector2(680f, 920f);
                    SetY(qmCard, "Title", 0.94f, 540f, 46f);
                    SetY(qmCard, "MenuShopButton", 0.815f, 560f, 88f);
                    SetY(qmCard, "MenuDecorButton", 0.695f, 560f, 88f);
                    SetY(qmCard, "MenuLevelMapButton", 0.58f, 560f, 68f);
                    SetY(qmCard, "MenuStickerBookButton", 0.485f, 560f, 68f);
                    SetY(qmCard, "MenuDailyButton", 0.39f, 560f, 68f);

                    Transform oldH = qmCard.Find("MenuChefHatsButton");
                    if (oldH != null) Object.DestroyImmediate(oldH.gameObject);
                    Button hatsBtn = Btn("MenuChefHatsButton", qmCard, uiFont, rounded, "Chef Wardrobe (Hats & Outfits)", SoftPink, Color.white, 24, new Vector2(0.5f, 0.295f), new Vector2(560f, 68f));

                    SetY(qmCard, "MenuSettingsButton", 0.195f, 560f, 62f);
                    SetY(qmCard, "CloseQuickMenu", 0.075f, 260f, 52f);

                    SerializedObject qmSO = new SerializedObject(qmUI);
                    qmSO.FindProperty("chefHatsButton").objectReferenceValue = hatsBtn;
                    qmSO.FindProperty("chefHatShopUI").objectReferenceValue = shopUI;
                    qmSO.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(qmUI);
                }
            }

            foreach (Button b in Object.FindObjectsByType<Button>(FindObjectsInactive.Include))
                if (b.GetComponent<ButtonPopSFX>() == null) b.gameObject.AddComponent<ButtonPopSFX>();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, RestaurantScenePath);
        }

        private static void WireMainMenuScene()
        {
            Scene scene = EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);
            List<ChefHatData> hats = LoadAllHats();
            List<ChefOutfitData> outfits = LoadAllOutfits();
            Sprite faceBase = AssetDatabase.LoadAssetAtPath<Sprite>(FaceBasePath);

            GameObject chefHero = GameObject.Find("ChefHero");
            if (chefHero != null)
            {
                Build3LayerSync(chefHero, faceBase, hats, outfits);
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene, MainMenuScenePath);
            }
        }

        private static void Build3LayerSync(GameObject hostGo, Sprite faceBase, List<ChefHatData> hats, List<ChefOutfitData> outfits)
        {
            Transform oldO = hostGo.transform.Find("OutfitLayer"); if (oldO != null) Object.DestroyImmediate(oldO.gameObject);
            Transform oldF = hostGo.transform.Find("FaceBase"); if (oldF != null) Object.DestroyImmediate(oldF.gameObject);
            Transform oldH = hostGo.transform.Find("HatOverlay"); if (oldH != null) Object.DestroyImmediate(oldH.gameObject);

            // Exact back-to-front uGUI draw order:
            // Parent Image = Outfit -> Child 0 = FaceBase -> Child 1 = HatOverlay
            Image outfitImg = hostGo.GetComponent<Image>();
            if (outfits[0] != null && outfits[0].outfitLayerSprite != null && outfitImg != null)
            {
                outfitImg.sprite = outfits[0].outfitLayerSprite;
                outfitImg.preserveAspect = true;
            }

            Image faceImg = CreateLayerChild("FaceBase", hostGo.transform, faceBase, asFirstSibling: true);
            Image hatImg = CreateLayerChild("HatOverlay", hostGo.transform, hats[0]?.hatOverlaySprite, asFirstSibling: false);

            ChefHatAvatarSync sync = hostGo.GetComponent<ChefHatAvatarSync>() ?? hostGo.AddComponent<ChefHatAvatarSync>();
            SerializedObject sSO = new SerializedObject(sync);
            FillList(sSO.FindProperty("hatCatalog"), hats);
            FillList(sSO.FindProperty("outfitCatalog"), outfits);
            sSO.FindProperty("outfitLayerImage").objectReferenceValue = outfitImg;
            sSO.FindProperty("faceLayerImage").objectReferenceValue = faceImg;
            sSO.FindProperty("hatOverlayImage").objectReferenceValue = hatImg;
            sSO.FindProperty("faceBaseSprite").objectReferenceValue = faceBase;
            sSO.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(sync);
        }

        private static Image CreateLayerChild(string name, Transform parent, Sprite spr, bool asFirstSibling)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            if (asFirstSibling) go.transform.SetAsFirstSibling();
            else go.transform.SetAsLastSibling();
            Stretch(go.GetComponent<RectTransform>());
            Image im = go.GetComponent<Image>();
            im.sprite = spr;
            im.preserveAspect = true;
            im.raycastTarget = false;
            return im;
        }

        private static void BuildCardRow(Transform parent, string name, float y, Font f, Sprite rounded, string title, string desc, Sprite preview, string btnLabel, SerializedProperty listProp, int index, Object dataRef)
        {
            GameObject row = Card(name, parent, rounded, new Color(1f, 0.97f, 0.90f, 1f), new Vector2(0.5f, y), new Vector2(840f, 126f));
            GameObject icGo = new GameObject("Preview", typeof(RectTransform), typeof(Image));
            icGo.transform.SetParent(row.transform, false);
            icGo.GetComponent<RectTransform>().SetRect(new Vector2(0.11f, 0.5f), new Vector2(106f, 106f));
            Image icImg = icGo.GetComponent<Image>(); icImg.sprite = preview; icImg.preserveAspect = true; icImg.raycastTarget = false;

            Text nTxt = Txt("Name", row.transform, f, title, 27, FontStyle.Bold, WarmEspresso, TextAnchor.MiddleLeft);
            nTxt.rectTransform.SetRect(new Vector2(0.42f, 0.65f), new Vector2(390f, 42f));
            Text dTxt = Txt("Desc", row.transform, f, desc, 21, FontStyle.Normal, new Color(0.48f, 0.34f, 0.22f, 1f), TextAnchor.MiddleLeft);
            dTxt.rectTransform.SetRect(new Vector2(0.42f, 0.34f), new Vector2(390f, 38f));

            Button aBtn = Btn("ActionButton", row.transform, f, rounded, btnLabel, SunnyOrange, Color.white, 24, new Vector2(0.84f, 0.5f), new Vector2(210f, 74f));

            listProp.InsertArrayElementAtIndex(index);
            SerializedProperty elem = listProp.GetArrayElementAtIndex(index);
            elem.FindPropertyRelative("data").objectReferenceValue = dataRef;
            elem.FindPropertyRelative("bgImage").objectReferenceValue = row.GetComponent<Image>();
            elem.FindPropertyRelative("previewImage").objectReferenceValue = icImg;
            elem.FindPropertyRelative("nameText").objectReferenceValue = nTxt;
            elem.FindPropertyRelative("descText").objectReferenceValue = dTxt;
            elem.FindPropertyRelative("actionButton").objectReferenceValue = aBtn;
            elem.FindPropertyRelative("actionButtonImage").objectReferenceValue = aBtn.GetComponent<Image>();
            elem.FindPropertyRelative("actionButtonText").objectReferenceValue = aBtn.GetComponentInChildren<Text>();
        }

        private static void FillList<T>(SerializedProperty prop, List<T> items) where T : Object
        {
            prop.ClearArray();
            for (int i = 0; i < items.Count; i++) { prop.InsertArrayElementAtIndex(i); prop.GetArrayElementAtIndex(i).objectReferenceValue = items[i]; }
        }

        // --- Drawing Helpers ---
        private static bool InEllipse(float x, float y, float cx, float cy, float rx, float ry) { float dx = (x - cx) / rx; float dy = (y - cy) / ry; return dx * dx + dy * dy <= 1f; }
        private static void FillEllipse(Texture2D t, float cx, float cy, float rx, float ry, Color col)
        {
            int x0 = Mathf.Max(0, Mathf.FloorToInt(cx - rx - 1)), x1 = Mathf.Min(t.width - 1, Mathf.CeilToInt(cx + rx + 1));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(cy - ry - 1)), y1 = Mathf.Min(t.height - 1, Mathf.CeilToInt(cy + ry + 1));
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) if (InEllipse(x, y, cx, cy, rx, ry)) t.SetPixel(x, y, col);
        }
        private static void FillOutlineEllipse(Texture2D t, float cx, float cy, float rx, float ry, float b, Color fill) { FillEllipse(t, cx, cy, rx + b, ry + b, OutlineCol); FillEllipse(t, cx, cy, rx, ry, fill); }
        private static void FillTiltedEllipse(Texture2D t, float cx, float cy, float rx, float ry, float ang, Color col)
        {
            float cs = Mathf.Cos(-ang), sn = Mathf.Sin(-ang), r = Mathf.Max(rx, ry) + 2f;
            int x0 = Mathf.Max(0, Mathf.FloorToInt(cx - r)), x1 = Mathf.Min(t.width - 1, Mathf.CeilToInt(cx + r));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(cy - r)), y1 = Mathf.Min(t.height - 1, Mathf.CeilToInt(cy + r));
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) { float dx = x - cx, dy = y - cy; float lx = dx * cs - dy * sn, ly = dx * sn + dy * cs; if ((lx / rx) * (lx / rx) + (ly / ry) * (ly / ry) <= 1f) t.SetPixel(x, y, col); }
        }
        private static void FillOutlineTiltedEllipse(Texture2D t, float cx, float cy, float rx, float ry, float ang, float b, Color fill) { FillTiltedEllipse(t, cx, cy, rx + b, ry + b, ang, OutlineCol); FillTiltedEllipse(t, cx, cy, rx, ry, ang, fill); }
        private static void FillRoundedBox(Texture2D t, float cx, float cy, float w, float h, float r, Color col)
        {
            float hw = w * 0.5f, hh = h * 0.5f;
            int x0 = Mathf.Max(0, Mathf.FloorToInt(cx - hw - 1)), x1 = Mathf.Min(t.width - 1, Mathf.CeilToInt(cx + hw + 1));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(cy - hh - 1)), y1 = Mathf.Min(t.height - 1, Mathf.CeilToInt(cy + hh + 1));
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) { float dx = Mathf.Max(0f, Mathf.Abs(x - cx) - (hw - r)), dy = Mathf.Max(0f, Mathf.Abs(y - cy) - (hh - r)); if (dx * dx + dy * dy <= r * r) t.SetPixel(x, y, col); }
        }
        private static void FillOutlineRoundedBox(Texture2D t, float cx, float cy, float w, float h, float r, float b, Color fill) { FillRoundedBox(t, cx, cy, w + b * 2f, h + b * 2f, r + b, OutlineCol); FillRoundedBox(t, cx, cy, w, h, r, fill); }

        // --- UI Helpers ---
        private static void Stretch(RectTransform rt) { rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero; }
        private static void SetY(Transform p, string n, float y, float w, float h) { Transform t = p.Find(n); if (t != null) t.GetComponent<RectTransform>().SetRect(new Vector2(0.5f, y), new Vector2(w, h)); }
        private static GameObject Card(string n, Transform p, Sprite s, Color c, Vector2 a, Vector2 sz) { var go = new GameObject(n, typeof(RectTransform), typeof(Image)); go.transform.SetParent(p, false); go.GetComponent<RectTransform>().SetRect(a, sz); var im = go.GetComponent<Image>(); im.sprite = s; im.type = s != null ? Image.Type.Sliced : Image.Type.Simple; im.color = c; return go; }
        private static Button Btn(string n, Transform p, Font f, Sprite s, string label, Color bg, Color fg, int fs, Vector2 a, Vector2 sz) { var go = Card(n, p, s, bg, a, sz); var b = go.AddComponent<Button>(); b.targetGraphic = go.GetComponent<Image>(); var t = Txt("Label", go.transform, f, label, fs, FontStyle.Bold, fg, TextAnchor.MiddleCenter); t.rectTransform.anchorMin = Vector2.zero; t.rectTransform.anchorMax = Vector2.one; t.rectTransform.offsetMin = new Vector2(6, 4); t.rectTransform.offsetMax = new Vector2(-6, -4); return b; }
        private static Text Txt(string n, Transform p, Font f, string txt, int fs, FontStyle st, Color c, TextAnchor al) { var go = new GameObject(n, typeof(RectTransform), typeof(Text)); go.transform.SetParent(p, false); var t = go.GetComponent<Text>(); t.font = f; t.text = txt; t.fontSize = fs; t.fontStyle = st; t.color = c; t.alignment = al; t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow; t.raycastTarget = false; return t; }
        private static void SetRect(this RectTransform rt, Vector2 a, Vector2 sz) { rt.anchorMin = a; rt.anchorMax = a; rt.pivot = new Vector2(0.5f, 0.5f); rt.anchoredPosition = Vector2.zero; rt.sizeDelta = sz; }
    }
}
