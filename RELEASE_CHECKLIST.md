# Little Chef Restaurant — Version 1.0 Release & Acceptance Checklist

Run through all **11 acceptance tests** before shipping your final Android APK/AAB!

*(Tip: Use the temporary yellow **`DEV`** button while testing coins/levels, then remove it at the very end using **`Little Chef → Tools: Remove Test Mod Menu (Before Release)`**!)*

## All 11 Acceptance Tests

- [ ] **1. Correct ingredient order (all 6 foods):**
  - Burger: `Bottom Bun → Lettuce → Tomato → Cooked Patty → Top Bun` (**NO cheese**)
  - Cheeseburger: `Bottom Bun → Lettuce → Tomato → Cheese → Cooked Patty → Top Bun` (**Cheese before Patty**)
  - French Fries: `Raw Potatoes → Golden Fries → Fry Box`
  - Sandwich: `Bottom Bread → Lettuce → Tomato → Cheese → Top Bread`
  - Hot Dog: `Hot Dog Bun → Cooked Sausage → Mustard Sauce`
  - Lemonade: `Cup → Lemon & Ice → Pour Lemonade (green line)`
- [ ] **2. Wrong-ingredient hint:** Tapping Cheese on a regular Burger or tapping out-of-order wiggles softly and shows a friendly hint (zero harsh buzz/penalty).
- [ ] **3. Exact customer serving:** Serving completes the **currently selected** customer order and removes that matching customer from the queue.
- [ ] **4. Single coin award:** Serving an order pays Gold Coins **exactly once** (`order.isPaid` guard).
- [ ] **5. Insufficient-coin block:** Set coins to `0` (`DEV` → `Set Coins = 0`), try buying an upgrade or confirming a paid decoration — confirm blocked cleanly with `0` coins deducted.
- [ ] **6. Upgrade effects verified:** Only **Better Stove** (faster cook speed), **More Tables** (extra patience & seat), and **Better Counter** (counter finish + bonus Gold Coin tip) exist and visibly/mechanically change gameplay. **Zero oven or fridge upgrades.**
- [ ] **7. Level stars & unlocks:** Completing a level pops up 1–3 forgiving stars, bonus coins, unlocks next level (all 30 levels wired!), and triggers achievement rewards (`+100` coins each).
- [ ] **8. Close & reopen save persistence:** Stop Play / close app and reopen → `CONTINUE (Lv X)`, Gold Coins, upgrades, decorations, and Music/SFX toggles all persist.
- [ ] **9. Pause/resume mid-cooking:** Background app or pause mid-cooking → assembled plate, orders, and coins remain intact on resume.
- [ ] **10. Multi-screen safe areas:** Checked on `1080×1920` (16:9), `1080×2400` (20:9), and notched simulated preview — zero clipped or overlapping buttons.
- [ ] **11. 100% offline play:** Enable Airplane Mode on Android phone → game opens, plays, saves, and finishes levels with zero network errors or popups.

## Final Release Build Steps (Inside Unity)
1. Click **Little Chef → Phase 7: Run Compliance & Override Audit** → confirm **`AUDIT PASSED`** in Console.
2. Click **Little Chef → Tools: Remove Test Mod Menu (Before Release)** (removes `DEV` button cleanly!).
3. Open **File → Build Profiles → Android**, uncheck **Development Build**, and click **Build** (or **Build App Bundle (.aab)** for Google Play!).
