# Little Chef Restaurant — Permanent Project Rules (`AGENTS.md`)

Read this file at the start of every session before modifying anything.

## 1. Environment & Paths
- **Workspace root:** `c:\Users\vinti\Downloads\LittleChefRestaurant`
- **Unity project root (nested!):** `c:\Users\vinti\Downloads\LittleChefRestaurant\LittleChefRestaurant`
- **Unity version:** `6000.7.1f1` (Unity 6.7 LTS), Universal 2D (`URP 17.7.0`), `uGUI 2.7.0`.
- **Input system:** **New Input System ONLY** (`com.unity.inputsystem 6.7.0`, `activeInputHandler: 1`). Never call legacy `UnityEngine.Input`. Always use `InputSystemUIInputModule` on `EventSystem`.
- **User skill level:** Complete beginner in Unity. After every phase, explain **every single click** inside Unity in simple, beginner-friendly words.

## 2. Non-Negotiable Version 1.0 Overrides
1. **Burger vs. Cheeseburger:**
   - **Burger** = `Bottom Bun` → `Lettuce` → `Tomato` → `Cooked Patty` → `Top Bun` (**NO cheese**).
   - **Cheeseburger** = `Bottom Bun` → `Lettuce` → `Tomato` → `Cheese` → `Cooked Patty` → `Top Bun`.
2. **Gold Coins ONLY:** Zero gems anywhere in UI, scripts, ScriptableObjects, or save data.
3. **Upgrades Scope:** ONLY `Better Stove`, `More Tables`, `Better Counter`, and `Decorations`. **NO** oven or refrigerator upgrades.
4. **Orders Scope:** All 6 animal customers (`Benny Bear`, `Coco Bunny`, `Max Fox`, `Mimi Cat`, `Oliver Panda`, `Leo Lion`) order ONLY from the 6 World 1 starter foods (and combos made from them).
5. **Child Safety & Original Art:** Zero ads, zero IAP, zero analytics, zero loot boxes, zero accounts, **100% offline**. Never use blueprint images directly. Use original generated placeholder sprites until Phase 6 and maintain an asset manifest + `CREDITS.md`.

## 3. Architecture & Coding Rules
- **Modular C# only:** No giant all-in-one `GameManager`. Follow the folder layout and single-responsibility class list in `BLUEPRINT.md`.
- **Data-driven ScriptableObjects:** All Recipes, Ingredients, Customers, Levels, Upgrades, Decorations, Achievements, and Worlds live in `Assets/ScriptableObjects/` with `worldId` tags so Worlds 2–4 (Italian, Dessert, Indian) can be added later without rewriting core systems.
- **Editor automation first:** Always provide/update Unity Editor scripts under `Assets/Editor/` (menu prefix `Little Chef/`) to generate scenes, prefabs, UI layouts, placeholder PNGs, and ScriptableObjects automatically so the user does minimal manual Inspector wiring.
- **Single-payout safety:** Never award coins twice for the same order (`order.isPaid` guard in `OrderManager`).
- **Offline safe save:** Versioned JSON via `JsonUtility` in `Application.persistentDataPath` with temp-file swap + `.bak` fallback + corrupt-file recovery. Never call network APIs.
- **Do not break Unity `.meta` files:** Let Unity generate/update `.meta` files when moving or importing, or preserve existing `.meta` files carefully.

## 4. Strict Phased Workflow
- Build **strictly ONE phase at a time**.
- Never write code for future phases early.
- Never claim something compiles/works unless verified (be honest if a step requires user verification inside the Unity Editor).
- Update `PROGRESS.md` at the end of every phase.
- Create a Git commit **only after** the phase passes the user's test.
- Always end each phase report with:
  1. What was built
  2. Files created / modified
  3. Click-by-click steps to run it in Unity (beginner-friendly)
  4. Exact test steps for the user to verify before moving on
