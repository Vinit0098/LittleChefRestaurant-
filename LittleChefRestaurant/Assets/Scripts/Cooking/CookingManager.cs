using System.Collections.Generic;
using LittleChefRestaurant.Core;
using LittleChefRestaurant.Customers;
using LittleChefRestaurant.Gameplay;
using UnityEngine;

namespace LittleChefRestaurant.Cooking
{
    /// <summary>
    /// Validates ingredient order for all 6 World 1 starter foods AND combo sub-recipes.
    /// Checks StationController readiness for cooked items (patty, sausage, fries, lemonade),
    /// emits friendly override-aware hints, and coordinates single-payout serving.
    /// </summary>
    public class CookingManager : MonoBehaviour
    {
        [SerializeField] private OrderManager orderManager;
        [SerializeField] private CustomerManager customerManager;
        [SerializeField] private KitchenController kitchenController;
        [SerializeField] private AssemblyPlate assemblyPlate;

        private readonly List<IngredientData> addedIngredients = new List<IngredientData>();
        private ActiveOrder activeOrder;
        private RecipeData activeSubRecipe;
        private int activeComboIndex = -1;

        public ActiveOrder ActiveOrder => activeOrder;
        public RecipeData ActiveSubRecipe => activeSubRecipe;
        public int CurrentStepIndex => addedIngredients.Count;

        public int RequiredStepCount =>
            activeSubRecipe != null && activeSubRecipe.requiredSteps != null
                ? activeSubRecipe.requiredSteps.Count
                : 0;

        public bool IsCurrentItemComplete =>
            activeSubRecipe != null &&
            RequiredStepCount > 0 &&
            addedIngredients.Count >= RequiredStepCount;

        public bool IsRecipeComplete
        {
            get
            {
                if (activeOrder == null || activeOrder.recipe == null) return false;
                if (activeOrder.recipe.HasComboItems)
                {
                    return activeOrder.AreAllComboItemsDone();
                }
                return IsCurrentItemComplete;
            }
        }

        private void OnEnable()
        {
            GameEvents.OnOrderSelected += HandleOrderSelected;
        }

        private void OnDisable()
        {
            GameEvents.OnOrderSelected -= HandleOrderSelected;
        }

        public void LoadOrder(ActiveOrder order)
        {
            activeOrder = order;
            if (activeOrder == null || activeOrder.recipe == null)
            {
                activeSubRecipe = null;
                activeComboIndex = -1;
                ClearPlateInternal(emitHint: false);
                return;
            }

            if (activeOrder.recipe.HasComboItems)
            {
                activeComboIndex = activeOrder.GetNextIncompleteComboIndex();
                activeSubRecipe = activeOrder.GetCurrentActiveSubRecipe();
            }
            else
            {
                activeComboIndex = -1;
                activeSubRecipe = activeOrder.recipe;
            }

            ClearPlateInternal(emitHint: false);
            SuggestStationForNextStep();
            ShowNextStepHint();
        }

        public bool TryAddIngredient(IngredientData ingredient)
        {
            if (ingredient == null) return false;

            if (activeOrder == null || activeSubRecipe == null)
            {
                GameEvents.RaiseHintRequested("Waiting for a customer order!");
                return false;
            }

            if (activeOrder.isServed)
            {
                GameEvents.RaiseHintRequested("Already served! Tap another customer order.");
                return false;
            }

            if (IsRecipeComplete)
            {
                GameEvents.RaiseHintRequested($"Everything for {activeOrder.recipe.displayName} is ready! Tap SERVE!");
                return false;
            }

            if (IsCurrentItemComplete)
            {
                AdvanceComboItemOrPromptServe();
                return false;
            }

            IngredientData expected = activeSubRecipe.requiredSteps[addedIngredients.Count];
            if (expected != null && ingredient.ingredientId == expected.ingredientId)
            {
                // If this step needs cooking on Stove / Fryer / DrinkStation, verify it's ready!
                if (expected.requiresCooking &&
                    expected.requiredPrepStation != StationType.None &&
                    expected.requiredPrepStation != StationType.Counter &&
                    kitchenController != null &&
                    !kitchenController.IsPreparedItemReady(expected.ingredientId))
                {
                    GameEvents.RaiseSuggestedStationChanged(expected.requiredPrepStation);
                    GameEvents.RaiseHintRequested($"First make {expected.displayName} at the {GetStationFriendlyName(expected.requiredPrepStation)}!");
                    return false;
                }

                if (expected.requiresCooking && kitchenController != null)
                {
                    kitchenController.ConsumePreparedItem(expected.ingredientId);
                }

                addedIngredients.Add(ingredient);
                if (assemblyPlate != null)
                {
                    assemblyPlate.AddLayer(ingredient, addedIngredients.Count - 1);
                }

                GameEvents.RaiseIngredientAdded(ingredient);
                GameEvents.RaisePlateProgressChanged(addedIngredients.Count, RequiredStepCount);

                if (IsCurrentItemComplete)
                {
                    if (activeOrder.recipe.HasComboItems && activeComboIndex >= 0 && activeComboIndex < activeOrder.comboItemsDone.Count)
                    {
                        activeOrder.comboItemsDone[activeComboIndex] = true;
                        AdvanceComboItemOrPromptServe();
                    }
                    else
                    {
                        GameEvents.RaiseHintRequested($"Yay! {activeSubRecipe.displayName} is ready — tap SERVE!");
                        GameEvents.RaiseSuggestedStationChanged(StationType.Counter);
                    }
                }
                else
                {
                    SuggestStationForNextStep();
                    ShowNextStepHint();
                }

                return true;
            }

            string friendlyHint = BuildFriendlyWrongHint(ingredient, expected);
            GameEvents.RaiseHintRequested(friendlyHint);
            return false;
        }

        public void ClearPlate()
        {
            if (activeOrder != null && activeOrder.isServed) return;
            ClearPlateInternal(emitHint: true);
        }

        public bool TryServeCurrentOrder()
        {
            if (activeOrder == null || orderManager == null) return false;

            if (activeOrder.isServed || activeOrder.isPaid)
            {
                GameEvents.RaiseHintRequested("This order is already served and paid!");
                return false;
            }

            if (!IsRecipeComplete)
            {
                SuggestStationForNextStep();
                ShowNextStepHint();
                return false;
            }

            ActiveOrder servedOrder = activeOrder;
            int awarded = orderManager.TryMarkOrderServedAndPay(servedOrder);
            if (awarded <= 0 && servedOrder.isPaid)
            {
                return false;
            }

            if (customerManager != null)
            {
                customerManager.NotifyOrderServed(servedOrder);
            }

            if (assemblyPlate != null)
            {
                assemblyPlate.ClearPlate();
            }

            addedIngredients.Clear();
            GameEvents.RaiseHintRequested($"Yum! {servedOrder.customer.displayName} loved it! +{awarded} Gold Coins!");

            ActiveOrder nextOrder = orderManager.GetNextWaitingOrder();
            if (nextOrder != null)
            {
                LoadOrder(nextOrder);
            }
            else
            {
                activeOrder = null;
                activeSubRecipe = null;
                GameEvents.RaisePlateProgressChanged(0, 0);
            }

            return true;
        }

        private void AdvanceComboItemOrPromptServe()
        {
            int nextIdx = activeOrder.GetNextIncompleteComboIndex();
            if (nextIdx >= 0)
            {
                activeComboIndex = nextIdx;
                activeSubRecipe = activeOrder.recipe.comboSubRecipes[nextIdx];
                ClearPlateInternal(emitHint: false);
                SuggestStationForNextStep();
                GameEvents.RaiseHintRequested($"Awesome! Next in Combo: make {activeSubRecipe.displayName}!");
            }
            else
            {
                GameEvents.RaiseHintRequested($"Combo complete! Tap SERVE for +{activeOrder.rewardCoins} Gold Coins!");
                GameEvents.RaiseSuggestedStationChanged(StationType.Counter);
            }
        }

        private void HandleOrderSelected(ActiveOrder order)
        {
            LoadOrder(order);
        }

        private void ClearPlateInternal(bool emitHint)
        {
            addedIngredients.Clear();
            if (assemblyPlate != null)
            {
                assemblyPlate.ClearPlate();
            }

            GameEvents.RaisePlateCleared();
            GameEvents.RaisePlateProgressChanged(0, RequiredStepCount);

            if (emitHint && activeSubRecipe != null)
            {
                SuggestStationForNextStep();
                GameEvents.RaiseHintRequested($"Fresh plate! Start with {activeSubRecipe.GetStepDisplayName(0)}.");
            }
        }

        private void SuggestStationForNextStep()
        {
            if (activeSubRecipe == null || activeSubRecipe.requiredSteps == null || addedIngredients.Count >= activeSubRecipe.requiredSteps.Count)
            {
                GameEvents.RaiseSuggestedStationChanged(StationType.Counter);
                return;
            }

            IngredientData next = activeSubRecipe.requiredSteps[addedIngredients.Count];
            if (next != null &&
                next.requiresCooking &&
                next.requiredPrepStation != StationType.None &&
                next.requiredPrepStation != StationType.Counter &&
                kitchenController != null &&
                !kitchenController.IsPreparedItemReady(next.ingredientId))
            {
                GameEvents.RaiseSuggestedStationChanged(next.requiredPrepStation);
            }
            else
            {
                GameEvents.RaiseSuggestedStationChanged(StationType.Counter);
            }
        }

        private void ShowNextStepHint()
        {
            if (activeSubRecipe == null || addedIngredients.Count >= activeSubRecipe.requiredSteps.Count) return;
            IngredientData next = activeSubRecipe.requiredSteps[addedIngredients.Count];
            if (next == null) return;

            if (next.requiresCooking &&
                next.requiredPrepStation != StationType.None &&
                next.requiredPrepStation != StationType.Counter &&
                kitchenController != null &&
                !kitchenController.IsPreparedItemReady(next.ingredientId))
            {
                GameEvents.RaiseHintRequested($"Tap {GetStationFriendlyName(next.requiredPrepStation)} to prepare {next.displayName}!");
            }
            else
            {
                GameEvents.RaiseHintRequested($"Next step: tap {next.displayName}!");
            }
        }

        private string BuildFriendlyWrongHint(IngredientData tapped, IngredientData expected)
        {
            string expectedName = expected != null ? expected.displayName : "the next step";

            // Non-negotiable Override 1 clarity: regular Burger has NO cheese!
            if (activeSubRecipe != null && activeSubRecipe.recipeId == "burger" && tapped.ingredientId == "cheese")
            {
                return $"A regular Burger has NO cheese! Try {expectedName} next!";
            }

            if (activeSubRecipe != null && activeSubRecipe.recipeId == "cheeseburger" && tapped.ingredientId == "patty_cooked" && expected != null && expected.ingredientId == "cheese")
            {
                return "On a Cheeseburger, Cheese goes BEFORE the Cooked Patty!";
            }

            if (activeSubRecipe != null && activeSubRecipe.requiredSteps != null)
            {
                for (int i = addedIngredients.Count + 1; i < activeSubRecipe.requiredSteps.Count; i++)
                {
                    IngredientData future = activeSubRecipe.requiredSteps[i];
                    if (future != null && future.ingredientId == tapped.ingredientId)
                    {
                        return $"Almost! Put {expectedName} before {tapped.displayName}.";
                    }
                }
            }

            return $"Nice try! Let's add {expectedName} next.";
        }

        private static string GetStationFriendlyName(StationType station)
        {
            return station switch
            {
                StationType.Stove => "Stove",
                StationType.Fryer => "Fryer",
                StationType.DrinkStation => "Drinks",
                _ => "Counter"
            };
        }
    }
}
