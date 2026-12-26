# Little Chef Restaurant — Progress Tracker (`PROGRESS.md`)

**Current Phase:** Phase 5 — Upgrade Shop & Decoration Mode Ready (Awaiting User Build & Test in Unity)  
**Unity Version:** `6000.7.1f1` (Universal 2D, `URP 17.7.0`, New Input System `6.7.0`)  
**Unity Project Path:** `LittleChefRestaurant/LittleChefRestaurant/`

---

## Completed Phases

- [x] **Phase 0: Project Inspection, Spec Consolidation & Technical Plan**
  - Inspected nested Unity project folder, `ProjectVersion.txt`, `Packages/manifest.json`, `ProjectSettings.asset`, `EditorBuildSettings.asset`, and `Assets/`.
  - Confirmed `Little_Chef_Restaurant_Game_Development_Blueprint.docx` is not present in the workspace folder.
  - Created `BLUEPRINT.md`, `AGENTS.md`, `PROGRESS.md`, and `.gitignore`.
  - Initialized Git repository (no commit yet — waiting for Phase 0 approval).
  - **Zero game code written** as instructed.

- [x] **Phase 1: Vertical Slice (Built in Unity & Committed to Git)**
  - Created modular Phase 1 C# scripts under `Assets/Scripts/` (`Core`, `Cooking`, `Customers`, `Gameplay`, `Economy`, `UI`).
  - Built in Unity (`MainMenu.unity`, `Restaurant.unity`, ScriptableObjects, prefabs, and placeholder sprites generated cleanly).
  - Committed baseline to Git before starting Phase 2.
- [x] **Phase 2: Android USB Test Build Setup & Safe-Area Responsive Layout (Verified & Committed)**
  - Added `SafeAreaFitter.cs` & `ResponsiveCanvasScaler.cs`, configured Portrait lock & offline Android settings (`com.littlechef.restaurant`, API 26+, ARM64, IL2CPP, ASTC, `forceInternetPermission = false`).
  - Upgraded Burger ingredients, smiling Chef/Benny Bear, and porcelain plate alignment (`baseStartY = 16`). Committed to Git (`0200735`).
- [x] **Phase 3: All 6 Customers, Order Queue, Forgiving Patience & All 6 Starter Foods (Verified & Committed)**
  - Fixed Frame 1 ingredient-tray event-order bug, upgraded tapered Lemonade glass + live pouring stream + green fill line, fixed Unity 6.7 `NewScene` asset loading, and added `[AutoStaticsCleanup]`. Committed to Git.
- [x] **Phase 4: Levels 1–5, Tutorial, Results, Achievements & Offline Save (Verified & Committed)**
  - Fixed `LevelResultUI` coroutine activation & `Awake` guard, cleared Unity 6.7 `FindFirstObjectByType` deprecation warnings. Committed to Git (`96c1e6f`).
- [x] **Phase 5: Upgrade Shop & Decoration Mode (Pending User Verification)**
  - Added `UpgradeData` + `UpgradeManager` + `UpgradeShopUI` for **ONLY** `Better Stove`, `More Tables`, and `Better Counter` (**Override 3**: NO oven, NO fridge!).
  - Added `DecorationData` + `DecorationManager` + `DecorationModeUI` with live restaurant preview, safe **Confirm** (deducts coins & saves + triggers `Restaurant Decorator` achievement), and **Cancel** (reverts completely, 0 coins spent!).
  - Extended `SaveData` with upgrades, owned decorations, and equipped selections.
  - Built one-click Editor generator (`LittleChefPhase5Builder.cs` → `Little Chef/Phase 5: Setup Upgrades & Decoration Mode`).

## Pending Phases

- [ ] **Phase 6:** Full art/audio asset manifest, animations, SFX/music, Settings toggles, Parent Info/Privacy polish, `CREDITS.md`.
- [ ] **Phase 7:** Levels 6–30, low-end Android optimization, full pass of all 11 acceptance tests.

---

## Files Created / Modified

### Phase 0
- **Created:** `BLUEPRINT.md` — Consolidated Version 1.0 technical specification & all 5 overrides.
- **Created:** `AGENTS.md` — Permanent project rules & Unity/architecture constraints.
- **Created:** `PROGRESS.md` — This progress log.
- **Created:** `.gitignore` — Unity-safe Git ignore rules targeting `LittleChefRestaurant/`.
- **Initialized:** `.git/` (no commit created yet).

---

## Findings & Known Issues / Notes

1. **Nested Unity project folder:** Workspace root is `c:\Users\vinti\Downloads\LittleChefRestaurant`, while the actual Unity project is inside `LittleChefRestaurant\LittleChefRestaurant\`. Documented in `AGENTS.md` so scripts and Editor tools always target the right folder.
2. **Blueprint `.docx` not found:** `Little_Chef_Restaurant_Game_Development_Blueprint.docx` was not inside the workspace folder. If you copy it into the workspace folder, we can compare and merge any extra non-conflicting notes while keeping all 5 overrides.
3. **New Input System only:** `ProjectSettings.asset` has `activeInputHandler: 1` (New Input System only, legacy Input disabled). Phase 1 Editor scene builder will automatically add `InputSystemUIInputModule` to `EventSystem`.
4. **Orientation & Package Name still at template defaults (scheduled for Phase 2):**
   - `defaultScreenOrientation: 4` (Auto Rotation) → will lock to Portrait in Phase 2.
   - `defaultScreenWidth/Height: 1920×1080` → will switch to Portrait `1080×1920` in Phase 2.
   - `applicationIdentifier.Android: com.DefaultCompany.urp_2d` → will update to a clean unique ID (e.g., `com.littlechef.restaurant`) in Phase 2.
   - `companyName: DefaultCompany` → will update in Phase 2.
5. **Known Bugs:** None (no game code yet).

### Phase 1
- **Created Scripts (`LittleChefRestaurant/Assets/Scripts/`):**
  - `Core/GameEnums.cs`, `Core/GameEvents.cs`, `Core/SceneLoader.cs`, `Core/GameManager.cs`
  - `Cooking/IngredientData.cs`, `Cooking/RecipeData.cs`, `Cooking/IngredientController.cs`, `Cooking/AssemblyPlate.cs`, `Cooking/CookingManager.cs`
  - `Customers/CustomerData.cs`, `Customers/CustomerController.cs`
  - `Gameplay/ActiveOrder.cs`, `Gameplay/OrderManager.cs`
  - `Economy/EconomyManager.cs`
  - `UI/MainMenuUI.cs`, `UI/GameplayHUD.cs`, `UI/UIManager.cs`
- **Created Editor Tools (`LittleChefRestaurant/Assets/Editor/`):**
  - `LittleChefPlaceholderArtGenerator.cs` — Generates 16 original flat-illustrated placeholder PNG sprites.
  - `LittleChefPhase1Builder.cs` — One-click `Little Chef/Phase 1: Build Vertical Slice` builder generating folders, sprites, ScriptableObjects, prefabs, `MainMenu.unity`, `Restaurant.unity`, and Build Settings.
- **Updated:** `PROGRESS.md`.

### Phase 2
- **Created Scripts (`LittleChefRestaurant/Assets/Scripts/UI/`):**
  - `SafeAreaFitter.cs` — Dynamic `Screen.safeArea` fitter with optional Editor notch simulation.
  - `ResponsiveCanvasScaler.cs` — Smart aspect switcher (Match Width for tall phones, Match Height for tablets).
- **Created Editor Tool (`LittleChefRestaurant/Assets/Editor/`):**
  - `LittleChefPhase2Builder.cs` — Configures Android Portrait PlayerSettings, offline hygiene (`forceInternetPermission = false`), upgrades both scenes with `SafeAreaRoot`, and builds `Builds/Android/LittleChefRestaurant_Test.apk`.
- **Updated:** `PROGRESS.md`.

### Phase 3
- **Created Scripts:**
  - `Customers/SeatController.cs`, `Customers/CustomerManager.cs`
  - `Cooking/StationController.cs`, `Gameplay/KitchenController.cs`, `UI/OrderBubbleUI.cs`
- **Updated Scripts:**
  - `Cooking/RecipeData.cs`, `Cooking/IngredientController.cs`, `Cooking/CookingManager.cs`
  - `Core/GameEvents.cs`, `Core/GameManager.cs`
  - `Customers/CustomerController.cs`, `Gameplay/ActiveOrder.cs`, `Gameplay/OrderManager.cs`, `UI/GameplayHUD.cs`
- **Created Editor Tools:**
  - `Editor/LittleChefPhase3ArtGenerator.cs`
  - `Editor/LittleChefPhase3Builder.cs`
- **Updated:** `PROGRESS.md`.

### Phase 4
- **Created Scripts:**
  - `SaveSystem/SaveData.cs`, `SaveSystem/SaveManager.cs`, `Core/AppLifecycleHandler.cs`
  - `Progression/LevelData.cs`, `Progression/AchievementData.cs`, `Progression/AchievementManager.cs`
  - `Gameplay/LevelManager.cs`, `UI/TutorialOverlayUI.cs`, `UI/LevelResultUI.cs`
- **Updated Scripts:**
  - `Core/GameEvents.cs`, `Core/GameManager.cs`, `Economy/EconomyManager.cs`, `Customers/CustomerManager.cs`, `UI/MainMenuUI.cs`, `UI/GameplayHUD.cs`
- **Created Editor Tool:**
  - `Editor/LittleChefPhase4Builder.cs`
- **Updated:** `PROGRESS.md`.

### Phase 5
- **Created Scripts:**
  - `Economy/UpgradeData.cs`, `Economy/UpgradeManager.cs`
  - `Economy/DecorationData.cs`, `Economy/DecorationManager.cs`
  - `UI/UpgradeShopUI.cs`, `UI/DecorationModeUI.cs`
- **Updated Scripts:**
  - `SaveSystem/SaveData.cs`, `Cooking/StationController.cs`, `Gameplay/OrderManager.cs`
- **Created Editor Tool:**
  - `Editor/LittleChefPhase5Builder.cs`
- **Updated:** `PROGRESS.md`.

---

## Exact Next Step

User runs **`Little Chef → Phase 5: Setup Upgrades & Decoration Mode`** (with Play Mode **OFF**!), verifies insufficient-coin block, real upgrade effects, Decoration live preview & Cancel (0 coins), Confirm save persistence, and `Restaurant Decorator` achievement. Once verified, commit Phase 5 and begin **Phase 6** (art/audio manifest, SFX/music, Settings toggles, Parent Info/Privacy, `CREDITS.md`).
