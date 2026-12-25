# Little Chef Restaurant — Version 1.0 Specification (`BLUEPRINT.md`)

> **Tagline:** *"Cook. Serve. Upgrade. Become a Master Chef!"*  
> **Source Status:** Consolidated from the user's Version 1.0 requirements and overrides. (`Little_Chef_Restaurant_Game_Development_Blueprint.docx` was not found in the workspace folder during Phase 0; if added later, cross-check and merge non-conflicting details while keeping every Override below intact.)

---

## 1. Project Overview & Technical Baseline

| Item | Specification |
| --- | --- |
| **Title** | Little Chef Restaurant |
| **Genre** | Kid-friendly 2D restaurant cooking & serving game |
| **Target Audience** | Children aged 6–12 (family-friendly, warm, forgiving, readable) |
| **Engine** | Unity 6.7 LTS (`6000.7.1f1` verified in `ProjectSettings/ProjectVersion.txt`) |
| **Template / Pipeline** | Universal 2D (`com.unity.render-pipelines.universal` `17.7.0`) |
| **Language** | C# (modular, single-responsibility scripts; no monolith `GameManager`) |
| **Input System** | Unity New Input System (`com.unity.inputsystem` `6.7.0`, `activeInputHandler: 1`) |
| **UI Stack** | Unity UI (`com.unity.ugui` `2.7.0`) with Safe Area handling & TextMeshPro |
| **Platform & Orientation** | Android-first, **Portrait** orientation locked |
| **Mode & Connectivity** | Single-player, **100% Offline** (zero accounts, zero network dependency) |
| **Unity Project Path** | `LittleChefRestaurant/LittleChefRestaurant/` (nested inside workspace root) |
| **Workspace Root** | `LittleChefRestaurant/` (holds `BLUEPRINT.md`, `AGENTS.md`, `PROGRESS.md`, Git) |

---

## 2. Non-Negotiable Overrides (Version 1.0)

1. **OVERRIDE 1 — Burger vs. Cheeseburger Order:**
   - **Burger** = `Bottom Bun` → `Lettuce` → `Tomato` → `Cooked Patty` → `Top Bun` (**NO cheese**).
   - **Cheeseburger** = `Bottom Bun` → `Lettuce` → `Tomato` → `Cheese` → `Cooked Patty` → `Top Bun`.
2. **OVERRIDE 2 — Single Currency:**
   - **Gold Coins ONLY** in Version 1.0. Zero gems anywhere in UI, economy, ScriptableObjects, or save files.
3. **OVERRIDE 3 — Upgrades Scope:**
   - Include **ONLY** `Better Stove`, `More Tables`, `Better Counter`, and `Decorations` in Version 1.0.
   - Do **NOT** include oven or refrigerator upgrades.
4. **OVERRIDE 4 — Customer Orders Scope:**
   - All 6 customers order **ONLY** from the 6 World 1 starter foods (and combos composed from them).
5. **OVERRIDE 5 — Child Safety & Original Art:**
   - Zero ads, zero in-app purchases (IAP), zero analytics, zero loot boxes, zero manipulative timers or harsh fail states.
   - Any blueprint images are inspiration only — never copy or embed them.
   - Use clean, original generated placeholder sprites until Phase 6; track every placeholder in a manifest and log final licenses in `CREDITS.md`.

---

## 3. Child-Friendly Design Principles

- **Large touch targets:** Minimum `96×96` px logical reference size (`1080×1920` Canvas Scaler) for interactive ingredients and buttons.
- **Readable typography:** Rounded, high-contrast labels, generous spacing, optional **Large Text / High Readability** toggle in Settings.
- **Forgiving patience:** Slow, gentle customer wait meter (smiling → curious → gently waiting). Customers do **not** angrily storm out with harsh punishment; low patience shows a friendly nudge and pauses softly in Level 1 tutorial.
- **Friendly feedback:** Wrong or out-of-order ingredients trigger a gentle wiggle + positive hint (*"Try putting Lettuce next!"*) — never a buzz, penalty, or game over.
- **No accidental spending:** Decoration Mode offers full live preview with **Confirm** or **Cancel** before any coins are deducted. Upgrade purchases block safely if coins are insufficient.
- **Parent Transparency:** Clear Parent Info / Privacy panel accessible from Main Menu and Settings confirming 100% offline, no ads, no IAP, no data collection.

---

## 4. Screens & UI Flow (Portrait, Safe-Area Responsive)

All screens run on a `CanvasScaler` set to `Scale With Screen Size`, reference resolution `1080×1920`, match `0.5` (with background full-bleed outside the Safe Area and interactive UI constrained inside `SafeAreaFitter`).

| # | Screen | Key Elements |
| --- | --- | --- |
| 1 | **Main Menu** | Game logo, gently animated restaurant background, **Play**, **Continue** (shown/enabled when save exists), **Settings**, quick **Sound Toggle**, **Parent Info / Privacy** button. |
| 2 | **Restaurant Home (Gameplay)** | Cozy restaurant interior, chef avatar, active animal customers & tables, kitchen stations, top bar (Coin Balance, Level & Objective progress, Pause/Menu), bottom bar (Station quick-switch, Upgrade Shop, Decoration Mode). |
| 3 | **Customer Orders** | Speech bubbles / order cards with crisp food icons, combo grouping, quantity badges, and gentle patience ring. Cards remain pinned/visible while inside the Cooking Station. |
| 4 | **Cooking Station** | Active order strip at top, station switcher tabs (Counter / Stove / Fryer / Drink), ingredient tray, prep/assembly plate showing live stacked/state-changed food, step guidance highlight, playful cooking cues (patty flip prompt, lemonade fill line), and **Serve** button. Supports **tap-to-add** (primary) and optional **drag-and-drop**. |
| 5 | **Upgrade Shop** | Cards for **Better Stove**, **More Tables**, and **Better Counter** only. Each shows icon, current level / max level, mechanical effect, Gold Coin price, and safe coin validation. |
| 6 | **Decoration Mode** | Categories: Wall Color, Floor, Tables, Chairs, Plants, Lights, Kitchen Look, Restaurant Sign. Live preview directly on the restaurant scene with **Confirm** (deducts coins & saves) and **Cancel** (reverts completely, 0 coins spent). |
| 7 | **Level Result Screen** | Objective status, customers served, **1–3 forgiving stars**, Gold Coins earned, newly unlocked recipes/items, **Next Level** button, **Return to Menu** button (plus **Replay**). |
| 8 | **Settings** | Music toggle, SFX toggle, Readability / Accessibility options (larger text, reduced motion toggle, extra step hints), Reset Progress (with parent-friendly confirmation), and Parent Info / Privacy panel. |

---

## 5. World 1 Content — Six Starter Foods & Stations

*(Designed with `worldId = "world_1_starter"` so Worlds 2–4 — Italian, Dessert, Indian — can be added later as pure ScriptableObject assets + scene art sets.)*

| # | Food | Stations | Exact Step Sequence | Base Price | Special Cue |
| --- | --- | --- | --- | --- | --- |
| 1 | **Burger** | Counter + Stove | `Bottom Bun` → `Lettuce` → `Tomato` → `Cooked Patty` → `Top Bun` (**NO cheese**) | **15 coins** | Patty sizzle + gentle visual **Flip** cue on stove |
| 2 | **Cheeseburger** | Counter + Stove | `Bottom Bun` → `Lettuce` → `Tomato` → `Cheese` → `Cooked Patty` → `Top Bun` | **20 coins** | Patty flip cue; cheese goes **before** cooked patty |
| 3 | **French Fries** | Fryer + Counter | `Raw Potatoes` → `Fry until ready` → `Serve in Fry Box` | **12 coins** | Bubbling timer bar turns golden when crisp |
| 4 | **Sandwich** | Counter | `Bottom Bread` → `Lettuce` → `Tomato` → `Cheese` → `Top Bread` | **14 coins** | Clean snap-stacking assembly |
| 5 | **Hot Dog** | Stove + Counter | `Hot Dog Bun` → `Cooked Sausage` → `Mustard/Sauce` | **13 coins** | Sausage sizzle + fun sauce drizzle tap |
| 6 | **Lemonade** | Drink Station | `Cup` → `Add Lemon/Ice` → `Pour Lemonade` to visible fill line | **10 coins** | Playful hold/tap pour to glowing green fill zone |

### Combos
- Example Classic Combo: **Burger or Cheeseburger + French Fries + Lemonade** → **~35 coins** (bonus vs. individual total encourages joyful multi-station play).
- Additional World 1 combos (e.g., Sandwich + Lemonade, Hot Dog + Fries) can be defined as `RecipeData` assets with `isCombo = true` and `subRecipes[]`.

### Kitchen Stations (Version 1.0)
1. **Counter (Assembly Station):** Builds Burgers, Cheeseburgers, Sandwiches, Hot Dogs, and boxes Fries.
2. **Stove (Grill Station):** Cooks Beef Patty (with flip cue) and Sausage. Upgraded by **Better Stove** (faster cook speed + extra cooking slots).
3. **Fryer:** Fries Raw Potatoes until golden crisp.
4. **Drink Station:** Prepares Lemonade with visible fill-line pour cue.

---

## 6. Six Animal Customers

| ID | Name | Visual Personality (Original Placeholder → Final) | Favorite Starter Order Pool |
| --- | --- | --- | --- |
| `benny_bear` | Benny Bear | Warm brown bear, friendly apron scarf | Burger, Combos |
| `coco_bunny` | Coco Bunny | Cream bunny, pastel bow | Sandwich, Lemonade |
| `max_fox` | Max Fox | Orange fox, bright teal bandana | Hot Dog, Fries |
| `mimi_cat` | Mimi Cat | Ginger/white cat, cheerful collar | Lemonade, Sandwich |
| `oliver_panda` | Oliver Panda | Classic panda, green leaf badge | Burger, Cheeseburger |
| `leo_lion` | Leo Lion | Golden lion cub, sunny mane | Cheeseburger, Combos |

### Customer State Machine
`Entering` → `TakingSeat` → `ShowingOrder` → `Waiting` (forgiving patience) → `ReceivingFood` → `Eating` → `Reacting` (`Happy` / `GentlyWaiting`) → `Leaving`

- **Active Order Queue:** `OrderManager` tracks every seated customer's order in FIFO arrival order with unique `orderId`s so serving delivers to the **exact matching customer**, preventing mis-delivery or duplicate payouts.

---

## 7. Progression, 30 Levels, Economy & Achievements

### Level Structure (30 Playable Levels — `LevelData` ScriptableObjects)
| Range | Focus | Highlights |
| --- | --- | --- |
| **Levels 1–5** | Learn Burger prep & serving | Level 1: short visual step-by-step tutorial with Benny Bear. Level 5 ("Busy Lunch"): serve **8 customers**, **100 coins** reward. |
| **Levels 6–10** | Fries, Lemonade & simple combos | Introduces Fryer, Drink Station, and first combos (~35 coins). |
| **Levels 11–15** | Multi-customer flow & order queue | 2–3 simultaneous customers, gentle queue management practice. |
| **Levels 16–20** | Unlock Cheeseburger, Sandwich, Hot Dog | Reinforces Cheese-before-Patty rule vs. plain Burger. |
| **Levels 21–25** | Upgrades & extra tables | Encourages Better Stove, More Tables, Better Counter usage. |
| **Levels 26–30** | Master Chef challenges | Combines all 6 foods, combos, multiple customers, and upgraded kitchen. |

### Star Rating (Forgiving 1–3 Stars)
- **1 Star:** Complete level objective (everyone gets at least 1 star on completion — no fail lockout).
- **2 Stars:** Good happy-customer ratio (e.g., ≥ 70% happy reactions).
- **3 Stars:** Great happy-customer ratio (e.g., ≥ 90% happy reactions) or bonus coin target met.

### Economy (Gold Coins ONLY)
- Burger: **15 coins** (paid **exactly once** per served order, guarded by `order.isPaid` flag)
- Combo order: **~35 coins**
- Level completion bonus: **50–100 coins** (Level 5 = 100 coins)
- Achievement reward: **100 coins** each
- Optional Daily Challenge (offline local date check): **~50 coins**

### Upgrades (Version 1.0 ONLY — NO Oven, NO Fridge)
| Upgrade ID | Effect per Level | Visible Change |
| --- | --- | --- |
| `better_stove` | Faster patty/sausage cook speed & extra pan slot (1 → 2 → 3) | Shinier stove sprite + extra visible burner pan |
| `more_tables` | More simultaneous seated customers (2 → 3 → 4) | Extra wooden table & chair prop appears in restaurant |
| `better_counter` | Faster order intake/serve handling & coin tip bonus | Upgraded tiled counter surface + tidy organizer |
| `decorations` | Cozy personalization (8 slots: wall, floor, table, chair, plant, light, kitchen look, sign) | Immediate live scene preview & saved customization |

### Achievements (5 Core — `AchievementData` ScriptableObjects)
1. **First Burger** — Serve your first Burger (`100 coins`)
2. **10 Happy Customers** — Make 10 customers leave happy (`100 coins`)
3. **100 Meals Served** — Serve 100 total meals (`100 coins`)
4. **Restaurant Decorator** — Confirm & apply your first decoration (`100 coins`)
5. **Master Chef** — Complete Level 30 (`100 coins`)

---

## 8. Audio, Animations & Feedback

- **SFX:** Soft button pop, gentle doorbell, cooking sizzle, fryer bubble, liquid pour, food-ready chime, coin pickup, victory tune, recipe unlock chime, friendly wrong-step nudge.
- **Music:** Cheerful, loopable, gentle background track (respects Music toggle).
- **Animations:** Ingredient bounce/slide/snap onto plate, steam puffs on hot food, customer walk bob / idle blink / happy eat / smile, coins flying to coin counter, 1–3 star pop reveal, snappy non-blocking UI transitions (scaled down when Reduced Motion is enabled).

---

## 9. Save System & Android Quality Requirements

- **Storage:** `Application.persistentDataPath/little_chef_save.json`
- **Format:** Versioned offline JSON (`schemaVersion = 1`) via Unity `JsonUtility`.
- **Resilience:** Atomic write (write temp file → backup previous → rename) + automatic recovery if missing or corrupt (falls back to `.bak`, then clean default state without crashing).
- **Saved Data:**
  - `schemaVersion`, `coins` (int — NO gems field)
  - `currentLevelIndex`, `unlockedLevelIndex`, `levelStars[]`, `levelCompleted[]`
  - `unlockedRecipeIds[]`
  - `upgradeLevels[]` (`better_stove`, `more_tables`, `better_counter`)
  - `ownedDecorationIds[]`, `equippedDecorations[]`
  - `achievementProgress[]`, `claimedAchievementIds[]`
  - `totalMealsServed`, `totalHappyCustomers`, `totalBurgersServed`
  - `lastDailyChallengeDate`, `dailyChallengeCompleted`
  - `settings` (`musicEnabled`, `sfxEnabled`, `largeTextEnabled`, `reducedMotion`, `extraHintsEnabled`)
- **Auto-Save Triggers:** Every purchase (upgrade / decoration confirm), achievement claim, settings change, level completion, and `OnApplicationPause(true)` / `OnApplicationQuit()`.
- **App Lifecycle:** Mid-cooking pause saves/freezes timers gracefully on `OnApplicationPause(true)` and resumes without losing the current assembled plate or double-awarding coins.
- **Android Build Quality:**
  - Portrait lock (`Portrait` only).
  - Safe Area support for notches, punch-holes, and tall aspect ratios (`16:9`, `19.5:9`, `20:9`, `21:9`).
  - Target 60 FPS on mid-range, smooth 30+ FPS on low-end Android devices; minimal memory footprint, SpriteAtlas packing in Phase 7, no unnecessary permissions (no `INTERNET` permission required by our code).
  - Testable via USB Android build (Phase 2).

---

## 10. Scene Architecture

| Scene | Purpose | Build Index |
| --- | --- | --- |
| `Assets/Scenes/MainMenu.unity` | Entry scene: logo, animated background, Play/Continue, Settings, Parent Info, persistent core services | 0 |
| `Assets/Scenes/Restaurant.unity` | Gameplay scene: Restaurant interior, Chef, Customers, Tables, Kitchen Stations, HUD, Cooking Station overlay, Upgrade Shop, Decoration Mode, Level Result | 1 |

*(Using 2 clean scenes avoids unnecessary scene reloads during cooking/shopping/decorating, keeps audio seamless, and makes mid-cooking pause/resume rock solid.)*

---

## 11. Folder Structure (`LittleChefRestaurant/Assets/`)

```text
LittleChefRestaurant/Assets/
├── Art/
│   ├── Backgrounds/        # Restaurant wall, floor, exterior window, menu backdrop
│   ├── Characters/         # Chef + 6 animal customers (idle/happy/wait/eat)
│   ├── Food/               # Finished dishes & combo icons
│   ├── Ingredients/        # Raw, cooking, cooked, and assembly-layer sprites
│   ├── Kitchen/            # Counter, Stove, Fryer, Drink Station, Table, Chair, Decor
│   └── UI/                 # Buttons, cards, bubbles, stars, coins, icons, logo
├── Audio/
│   ├── Music/              # Cheerful looping BGM
│   └── SFX/                # Pops, bell, sizzle, bubble, pour, chime, coin, victory
├── Animations/             # Clips & controllers for food bounce, steam, customers, stars
├── Editor/                 # Automated Unity Editor generators (menu items under "Little Chef/")
├── Prefabs/
│   ├── Characters/         # Chef, CustomerBase + 6 configured customer prefabs
│   ├── Decorations/        # Previewable decoration props
│   ├── Food/               # Assembly layer item, FinishedDish icon
│   ├── Stations/           # Counter, Stove, Fryer, DrinkStation, TableSeat
│   └── UI/                 # OrderBubble, UpgradeCard, DecorationCard, CoinFlyIcon, IngredientButton
├── Resources/              # Only minimal runtime-loaded fallbacks if needed (prefer direct refs)
├── Scenes/
│   ├── MainMenu.unity
│   └── Restaurant.unity
├── ScriptableObjects/
│   ├── Achievements/
│   ├── Customers/
│   ├── Decorations/
│   ├── Ingredients/
│   ├── Levels/
│   ├── Recipes/
│   ├── Upgrades/
│   └── Worlds/
└── Scripts/
    ├── Core/               # GameManager, AudioManager, GameEvents, SceneLoader, AppLifecycleHandler
    ├── Gameplay/           # LevelManager, OrderManager, KitchenController, ActiveOrder
    ├── Cooking/            # CookingManager, RecipeData, IngredientData, IngredientController, StationController, AssemblyPlate, CookingMiniInteraction
    ├── Customers/          # CustomerManager, CustomerController, CustomerData, SeatController, CustomerState
    ├── Economy/            # EconomyManager, UpgradeManager, DecorationManager, UpgradeData, DecorationData
    ├── Progression/        # AchievementManager, LevelData, AchievementData, WorldData, DailyChallengeManager
    ├── SaveSystem/         # SaveManager, SaveData, SaveMigrator
    └── UI/                 # UIManager, SafeAreaFitter, screen & popup UI controllers
```

---

## 12. ScriptableObject Schemas

### `WorldData` (Future-proofing for Worlds 2–4)
- `string worldId` (e.g., `"world_1_starter"`, future: `"world_2_italian"`, `"world_3_dessert"`, `"world_4_indian"`)
- `string displayName`
- `int worldOrder`
- `Color themeAccentColor`
- `Sprite worldIcon`
- `bool isUnlockedByDefault`

### `IngredientData`
- `string ingredientId` (e.g., `"bun_bottom"`, `"lettuce"`, `"tomato"`, `"cheese"`, `"patty"`, `"bun_top"`)
- `string displayName`
- `IngredientCategory category` (`Bread`, `Topping`, `Protein`, `Potato`, `Sauce`, `Cup`, `DrinkAddon`, `Liquid`)
- `StationType requiredPrepStation` (`None`, `Stove`, `Fryer`, `DrinkStation`)
- `bool requiresCooking`
- `float baseCookDuration` (seconds; reduced by `Better Stove`)
- `bool requiresFlipCue` (true for patty)
- `bool requiresFillLineCue` (true for lemonade pour)
- `Sprite rawSprite`
- `Sprite cookingSprite`
- `Sprite cookedSprite`
- `Sprite trayIconSprite`
- `float stackHeightOffset` (logical vertical step when stacked on plate)

### `RecipeData`
- `string recipeId` (e.g., `"burger"`, `"cheeseburger"`, `"fries"`, `"sandwich"`, `"hotdog"`, `"lemonade"`, `"combo_classic"`)
- `string worldId`
- `string displayName`
- `int baseCoinPrice` (Burger = `15`, Classic Combo = `35`)
- `bool isCombo`
- `List<IngredientData> requiredSteps` (ordered sequence for single dishes; enforces Burger without cheese and Cheeseburger with cheese before cooked patty)
- `List<RecipeData> comboSubRecipes` (non-empty when `isCombo == true`)
- `List<StationType> usedStations`
- `Sprite finishedSprite`
- `int unlockLevelNumber` (1 = Burger, etc.)
- `string friendlyDescription`

### `CustomerData`
- `string customerId` (e.g., `"benny_bear"`)
- `string displayName`
- `Sprite idleSprite`
- `Sprite walkSprite`
- `Sprite happySprite`
- `Sprite waitingSprite`
- `Sprite eatingSprite`
- `float basePatienceSeconds` (generous, e.g., 60–90s)
- `float walkSpeed`
- `List<RecipeData> preferredRecipes` (World 1 starter foods only in V1.0)
- `Color bubbleTintColor`

### `LevelData`
- `int levelNumber` (1–30)
- `string worldId`
- `string levelTitle` (e.g., `"First Burger"`, `"Busy Lunch"`)
- `int targetCustomersToServe` (Level 5 = `8`)
- `int completionCoinReward` (50–100; Level 5 = `100`)
- `int maxSimultaneousCustomers`
- `float spawnIntervalSeconds`
- `bool hasVisualTutorial` (true on Level 1)
- `List<RecipeData> allowedRecipes`
- `List<CustomerData> allowedCustomers`
- `RecipeData unlocksRecipeOnComplete` (optional)
- `float twoStarHappyRatio` (default `0.70`)
- `float threeStarHappyRatio` (default `0.90`)
- `bool isDailyChallengeTemplate`

### `UpgradeData`
- `string upgradeId` (`"better_stove"`, `"more_tables"`, `"better_counter"`)
- `string displayName`
- `string shortEffectDescription`
- `UpgradeType upgradeType` (`BetterStove`, `MoreTables`, `BetterCounter`)
- `int maxLevel`
- `int[] levelPrices` (Gold Coins per tier)
- `float[] levelEffectValues` (cook speed multiplier / seat count / serve speed & tip bonus)
- `Sprite[] levelIcons`
- `Sprite[] worldUpgradeSprites`

### `DecorationData`
- `string decorationId`
- `string displayName`
- `DecorationSlot slot` (`Wall`, `Floor`, `Table`, `Chair`, `Plant`, `Light`, `KitchenLook`, `Sign`)
- `int coinPrice` (0 for starter default)
- `bool isDefaultOwned`
- `Color previewTint`
- `Sprite previewSprite`
- `Sprite sceneSprite`

### `AchievementData`
- `string achievementId` (`"first_burger"`, `"happy_10"`, `"meals_100"`, `"decorator"`, `"master_chef"`)
- `string title`
- `string description`
- `AchievementMetricType metricType` (`BurgersServed`, `HappyCustomers`, `TotalMealsServed`, `DecorationsApplied`, `LevelCompleted`)
- `int targetValue` (1, 10, 100, 1, 30)
- `int coinReward` (`100`)
- `Sprite badgeIcon`

---

## 13. C# Script Responsibilities

| Folder | Script | Single Responsibility |
| --- | --- | --- |
| `Core` | `GameManager` | Lightweight high-level state coordinator (`MainMenu`, `Playing`, `Paused`, `Shopping`, `Decorating`, `LevelResult`) and cross-manager bootstrapping. |
| `Core` | `AudioManager` | Music & SFX playback with persistent toggles and pooling. |
| `Core` | `GameEvents` | Decoupled C# event hub (order added/served, coins changed, upgrade bought, achievement unlocked) so systems don't tightly couple. |
| `Core` | `SceneLoader` | Safe async transitions between `MainMenu` and `Restaurant`. |
| `Core` | `AppLifecycleHandler` | Hooks `OnApplicationPause` / `OnApplicationFocus` / `OnApplicationQuit` to freeze/resume gameplay and trigger safe auto-save. |
| `Gameplay` | `LevelManager` | Loads active `LevelData`, spawns waves, tracks served count, computes forgiving 1–3 stars, triggers completion & unlocks. |
| `Gameplay` | `OrderManager` | Manages active FIFO order queue, maps `orderId` ↔ `CustomerController` ↔ `RecipeData`, enforces single-payout `isPaid` guard. |
| `Gameplay` | `KitchenController` | Owns references to all kitchen stations (`Counter`, `Stove`, `Fryer`, `DrinkStation`), applies `BetterStove`/`BetterCounter` upgrades visually & mechanically. |
| `Cooking` | `CookingManager` | Validates tapped/dropped ingredient against the active `RecipeData` step list, manages assembly plate state, emits friendly hint on wrong/out-of-order tap, executes `Serve`. |
| `Cooking` | `IngredientController` | Handles tap (and optional drag-and-drop) input on an ingredient button/world item, bounce feedback, and state visuals. |
| `Cooking` | `StationController` | Runs cook/fry/pour progress timers (paused when app pauses), supports flip cue and fill-line cue. |
| `Cooking` | `AssemblyPlate` | Visually stacks/layers sprites of added ingredients and snaps/bounces them onto the plate. |
| `Customers` | `CustomerManager` | Spawns/recycles the 6 animal customers based on `LevelData` and available `SeatController`s (governed by `MoreTables` upgrade). |
| `Customers` | `CustomerController` | Executes the customer state machine (`Enter` → `Seat` → `Order` → `Wait` → `Receive` → `Eat` → `React` → `Leave`) and updates speech bubble visuals. |
| `Customers` | `SeatController` | Tracks occupancy and anchor positions for each table/chair slot. |
| `Economy` | `EconomyManager` | Single source of truth for **Gold Coins** balance (`AddCoins`, `CanAfford`, `TrySpendCoins`), blocks insufficient-coin purchases, persists immediately. |
| `Economy` | `UpgradeManager` | Handles purchase validation, level increments, and applying `Better Stove`, `More Tables`, and `Better Counter` effects. |
| `Economy` | `DecorationManager` | Manages live preview buffer, **Confirm** (charge + save + apply), and **Cancel** (restore equipped snapshot with 0 coins spent). |
| `Progression` | `AchievementManager` | Listens to `GameEvents`, increments progress, unlocks & awards 100-coin rewards once per achievement. |
| `Progression` | `DailyChallengeManager` | Offline local-date optional challenge (~50 coins), never punitive if skipped. |
| `SaveSystem` | `SaveManager` | Versioned JSON read/write to `Application.persistentDataPath`, atomic temp-file swap, backup fallback, corrupt-file recovery. |
| `SaveSystem` | `SaveData` / `SaveMigrator` | Serializable DTOs and version upgrade migration hooks. |
| `UI` | `UIManager` | Coordinates which UI panel is active without bloating gameplay scripts. |
| `UI` | `SafeAreaFitter` | Fits RectTransform anchors to `Screen.safeArea` dynamically across tall phones, notches, and cutouts. |
| `UI` | Screen/Widget UI Controllers | `MainMenuUI`, `GameplayHUD`, `OrderBubbleUI`, `CookingPanelUI`, `UpgradeShopUI`, `DecorationModeUI`, `LevelResultUI`, `SettingsUI`, `ParentInfoUI`, `TutorialOverlayUI`, `CoinFlyFeedback`. |
| `Editor` | Generator Scripts | `LittleChefProjectSetup`, `LittleChefPlaceholderArtGenerator`, `LittleChefAssetGenerator`, `LittleChefSceneBuilder` under Unity top menu **`Little Chef/`**. |

---

## 14. Placeholder Art & Audio Inventory (Generated Original Assets Until Phase 6)

All placeholder sprites will be clean, crisp, child-friendly geometric/flat-illustrated PNGs generated programmatically via Editor scripts (or replaced in Phase 6 using a full manifest + `CREDITS.md`).

### Placeholder Sprites (`Assets/Art/`)
- **Characters:** `chef_idle.png`, `customer_benny_bear.png`, `customer_coco_bunny.png`, `customer_max_fox.png`, `customer_mimi_cat.png`, `customer_oliver_panda.png`, `customer_leo_lion.png` (plus happy/waiting tint/expression overlays in Phase 3/6).
- **Ingredients (`Assets/Art/Ingredients/`):** `bun_bottom.png`, `bun_top.png`, `lettuce.png`, `tomato.png`, `cheese.png`, `patty_raw.png`, `patty_cooking.png`, `patty_cooked.png`, `bread_bottom.png`, `bread_top.png`, `potato_raw.png`, `fries_cooked.png`, `fry_box.png`, `hotdog_bun.png`, `sausage_raw.png`, `sausage_cooked.png`, `mustard_bottle.png`, `cup_empty.png`, `lemon_ice.png`, `lemonade_liquid.png`.
- **Food Icons (`Assets/Art/Food/`):** `food_burger.png`, `food_cheeseburger.png`, `food_fries.png`, `food_sandwich.png`, `food_hotdog.png`, `food_lemonade.png`, `food_combo_classic.png`.
- **Kitchen (`Assets/Art/Kitchen/`):** `station_counter.png`, `station_stove.png`, `station_fryer.png`, `station_drink.png`, `plate_assembly.png`, `table_wood.png`, `chair_wood.png`, `decor_plant.png`, `decor_light.png`, `decor_sign.png`.
- **Backgrounds (`Assets/Art/Backgrounds/`):** `bg_wall_default.png`, `bg_floor_default.png`, `bg_window.png`, `bg_menu.png`.
- **UI (`Assets/Art/UI/`):** `ui_logo.png`, `ui_button_primary.png`, `ui_button_secondary.png`, `ui_card_rounded.png`, `ui_speech_bubble.png`, `ui_coin.png`, `ui_star_filled.png`, `ui_star_empty.png`, `ui_icon_settings.png`, `ui_icon_sound_on.png`, `ui_icon_sound_off.png`, `ui_icon_upgrade.png`, `ui_icon_decor.png`, `ui_icon_pause.png`, `ui_arrow_hint.png`, `ui_steam_puff.png`.

### Placeholder Audio (`Assets/Audio/` — synthesized cleanly in Phase 6 or soft generated tones earlier)
- **Music:** `bgm_little_chef_loop.wav`
- **SFX:** `sfx_button_pop.wav`, `sfx_doorbell.wav`, `sfx_sizzle.wav`, `sfx_fryer_bubble.wav`, `sfx_pour.wav`, `sfx_ready_chime.wav`, `sfx_coin.wav`, `sfx_hint_soft.wav`, `sfx_victory.wav`, `sfx_unlock.wav`.

---

## 15. Phased Milestones & Verification Plan

| Phase | Goal | Exit Verification |
| --- | --- | --- |
| **Phase 0** *(Current)* | Inspect project, write `BLUEPRINT.md`, `AGENTS.md`, `PROGRESS.md`, `.gitignore`, technical plan. No game code yet. | User reviews & approves plan. |
| **Phase 1** | Vertical slice: Main Menu → Restaurant, 1 chef, Benny Bear, 1 Burger order (`Bottom Bun → Lettuce → Tomato → Cooked Patty → Top Bun`), tap-to-add, friendly wrong-ingredient hint, Serve, earn **15 coins exactly once**. | User runs Play Mode via Editor menu generator, passes vertical slice test. |
| **Phase 2** | Android USB test build setup, Portrait lock, Safe Area & tall-screen responsive UI layout (`16:9` → `21:9`). | APK builds & runs cleanly on Android device (or verified Game View device simulator profiles). |
| **Phase 3** | All 6 animal customers, FIFO order queue, forgiving patience, all 6 World 1 starter foods + combos + all 4 stations (with flip cue & fill line). | All 6 recipes & combo orders play end-to-end with multiple customers. |
| **Phase 4** | Levels 1–5 (Level 1 visual tutorial, Level 5 "Busy Lunch" = 8 customers / 100 coins), objectives, forgiving 1–3 stars, Result screen, 5 Achievements, versioned offline `SaveManager`. | Progress persists across close/reopen; corrupt-save fallback verified. |
| **Phase 5** | Upgrade Shop (`Better Stove`, `More Tables`, `Better Counter` ONLY) & Decoration Mode (live preview + Confirm / Cancel), fully saved. | Insufficient-coin block works; upgrades change gameplay visibly; Cancel spends 0 coins. |
| **Phase 6** | Full art/audio manifest, animations, SFX/BGM, Settings toggles (Music, SFX, accessibility), Parent Info/Privacy polish, `CREDITS.md`. | Visual/audio polish verified; every asset licensed/logged. |
| **Phase 7** | Levels 6–30, SpriteAtlas & low-end Android optimization, full pass of all **11 acceptance tests**. | All 11 acceptance tests pass 100% offline. |

### The 11 Phase 7 Acceptance Tests
1. Correct ingredient order succeeds for all 6 foods (including Burger without cheese, Cheeseburger with cheese before cooked patty).
2. Wrong/out-of-order ingredient shows friendly hint without penalty.
3. Serving delivers to the exact matching customer order.
4. Coins are awarded **exactly once** per served order.
5. Insufficient-coin purchase is cleanly blocked (0 coins deducted).
6. Each upgrade visibly or mechanically changes gameplay.
7. Level stars & recipe/level unlocks trigger correctly.
8. Close & reopen persists all saved progress accurately.
9. App pause/resume mid-cooking keeps plate/timers/order intact.
10. Safe Area & UI layout hold across multiple portrait aspect ratios.
11. 100% offline play (Airplane Mode works with zero errors/popups).
