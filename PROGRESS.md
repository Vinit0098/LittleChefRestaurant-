# Little Chef Restaurant — Progress Tracker (`PROGRESS.md`)

**Current Phase:** Phase 1 — Code & Editor Generator Ready (Awaiting User Build & Test in Unity)  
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

- [x] **Phase 1: Vertical Slice (Pending User Verification inside Unity)**
  - Created modular Phase 1 C# scripts under `Assets/Scripts/` (`Core`, `Cooking`, `Customers`, `Gameplay`, `Economy`, `UI`).
  - Enforced **Override 1**: Burger = `Bottom Bun → Lettuce → Tomato → Cooked Patty → Top Bun` (NO cheese; Cheese decoy button included so wrong-ingredient hint explicitly teaches regular Burgers have no cheese).
  - Enforced **Override 2**: Gold Coins ONLY (`EconomyManager`).
  - Enforced single-payout safety (`order.isPaid` + `order.isServed` guards in `OrderManager`).
  - Built automated placeholder PNG art generator (`LittleChefPlaceholderArtGenerator.cs`) and one-click scene/prefab/ScriptableObject builder (`LittleChefPhase1Builder.cs` → menu `Little Chef/Phase 1: Build Vertical Slice`).
  - Configured New Input System `InputSystemUIInputModule` with `AssignDefaultActions()` and built-in `LegacyRuntime.ttf` font (no TMP import required).
  - **Requires Unity Editor verification** (run menu item, confirm 0 Console errors, play vertical slice).

## Pending Phases

- [ ] **Phase 2:** Android USB test build setup, Portrait lock, Safe Area & tall-screen responsive UI.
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

---

## Exact Next Step

User runs **`Little Chef → Phase 1: Build Vertical Slice`** inside Unity, presses **Play**, and runs the Phase 1 test checklist. Once verified, commit Phase 1 to Git and begin **Phase 2** (Android USB test build setup + Portrait lock + Safe Area responsive layout).
