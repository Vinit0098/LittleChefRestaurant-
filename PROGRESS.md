# Little Chef Restaurant — Progress Tracker (`PROGRESS.md`)

**Current Phase:** Phase 2 — Android Setup & Safe Area Ready (Awaiting User Build & Test in Unity)  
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
- [x] **Phase 2: Android USB Test Build Setup & Safe-Area Responsive Layout (Pending User Verification)**
  - Added `SafeAreaFitter.cs` (with optional Editor notch simulator) to keep all interactive UI away from notches, punch-holes, and gesture bars while backgrounds stay full-bleed.
  - Added `ResponsiveCanvasScaler.cs` (Match Width on tall phones like `19.5:9` / `20:9` / `21:9`, Match Height on wider tablets like `3:4`) to prevent clipping on every aspect ratio.
  - Added `LittleChefPhase2Builder.cs` (`Little Chef/Phase 2: Apply Android & Safe Area Setup` and `Little Chef/Phase 2: Build Android Debug APK (USB Test)`) configuring Portrait lock, `com.littlechef.restaurant`, Android 8.0+ (`API 26`), ARM64, IL2CPP, ASTC, and `forceInternetPermission = false`.
  - Confirmed `AndroidPlayer` playback engine is installed in Unity `6000.7.1f1`.

## Pending Phases

- [ ] **Phase 3:** All 6 customers, order queue, forgiving patience, all 6 starter foods & stations + combos.
- [ ] **Phase 4:** Levels 1–5 (Level 1 tutorial, Level 5 "Busy Lunch"), objectives, 1–3 stars, Result screen, 5 Achievements, versioned offline `SaveManager`.
- [ ] **Phase 5:** Upgrade Shop (Better Stove, More Tables, Better Counter ONLY) + Decoration Mode (preview & Confirm/Cancel), fully saved.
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

---

## Exact Next Step

User runs **`Little Chef → Phase 2: Apply Android & Safe Area Setup`**, verifies tall/notched screen layouts (and optionally builds/installs the USB test APK), then approves moving to **Phase 3** (all 6 customers, FIFO order queue, forgiving patience, all 6 starter foods + 4 stations + combos).
