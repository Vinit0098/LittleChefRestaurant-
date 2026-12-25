using System.Collections.Generic;
using LittleChefRestaurant.Core;
using LittleChefRestaurant.Customers;
using LittleChefRestaurant.Gameplay;
using UnityEngine;

namespace LittleChefRestaurant.Cooking
{
    /// <summary>
    /// Validates ingredient order against the active RecipeData, emits friendly hints,
    /// updates the visual assembly plate, and coordinates serving through OrderManager.
    /// </summary>
    public class CookingManager : MonoBehaviour
    {
        [SerializeField] private OrderManager orderManager;
        [SerializeField] private AssemblyPlate assemblyPlate;
        [SerializeField] private CustomerController activeCustomer;

        private readonly List<IngredientData> addedIngredients = new List<IngredientData>();
        private ActiveOrder activeOrder;

        public ActiveOrder ActiveOrder => activeOrder;
        public int CurrentStepIndex => addedIngredients.Count;

        public int RequiredStepCount =>
            activeOrder != null && activeOrder.recipe != null && activeOrder.recipe.requiredSteps != null
                ? activeOrder.recipe.requiredSteps.Count
                : 0;

        public bool IsRecipeComplete =>
            activeOrder != null &&
            activeOrder.recipe != null &&
            RequiredStepCount > 0 &&
            addedIngredients.Count >= RequiredStepCount;

        public void LoadOrder(ActiveOrder order)
        {
            activeOrder = order;
            ClearPlateInternal(emitHint: false);
            GameEvents.RaisePlateProgressChanged(0, RequiredStepCount);
        }

        public bool TryAddIngredient(IngredientData ingredient)
        {
            if (ingredient == null)
            {
                return false;
            }

            if (activeOrder == null || activeOrder.recipe == null)
            {
                GameEvents.RaiseHintRequested("Waiting for a customer order!");
                return false;
            }

            if (activeOrder.isServed)
            {
                GameEvents.RaiseHintRequested("Already served! Tap New Order to cook again.");
                return false;
            }

            if (IsRecipeComplete)
            {
                GameEvents.RaiseHintRequested($"Your {activeOrder.recipe.displayName} is ready! Tap Serve!");
                return false;
            }

            IngredientData expected = activeOrder.recipe.requiredSteps[addedIngredients.Count];
            if (expected != null && ingredient.ingredientId == expected.ingredientId)
            {
                addedIngredients.Add(ingredient);
                if (assemblyPlate != null)
                {
                    assemblyPlate.AddLayer(ingredient, addedIngredients.Count - 1);
                }

                GameEvents.RaiseIngredientAdded(ingredient);
                GameEvents.RaisePlateProgressChanged(addedIngredients.Count, RequiredStepCount);

                if (IsRecipeComplete)
                {
                    GameEvents.RaiseHintRequested($"Yay! {activeOrder.recipe.displayName} is ready — tap Serve!");
                }
                else
                {
                    string nextName = activeOrder.recipe.GetStepDisplayName(addedIngredients.Count);
                    GameEvents.RaiseHintRequested($"Great job! Next, add {nextName}.");
                }

                return true;
            }

            string friendlyHint = BuildFriendlyWrongHint(ingredient, expected);
            GameEvents.RaiseHintRequested(friendlyHint);
            return false;
        }

        public void ClearPlate()
        {
            if (activeOrder != null && activeOrder.isServed)
            {
                return;
            }

            ClearPlateInternal(emitHint: true);
        }

        public bool TryServeCurrentOrder()
        {
            if (activeOrder == null || orderManager == null)
            {
                return false;
            }

            if (activeOrder.isServed || activeOrder.isPaid)
            {
                GameEvents.RaiseHintRequested("This order is already served and paid!");
                return false;
            }

            if (!IsRecipeComplete)
            {
                string nextName = activeOrder.recipe.GetStepDisplayName(addedIngredients.Count);
                GameEvents.RaiseHintRequested($"Almost there! Add {nextName} before serving.");
                return false;
            }

            if (!MatchesExactRecipeOrder())
            {
                GameEvents.RaiseHintRequested("Let's double-check the order and try again!");
                return false;
            }

            int awarded = orderManager.TryMarkOrderServedAndPay(activeOrder);
            if (awarded <= 0 && activeOrder.isPaid)
            {
                return false;
            }

            if (activeCustomer != null)
            {
                activeCustomer.ReceiveFoodAndCelebrate();
            }

            if (assemblyPlate != null)
            {
                assemblyPlate.ClearPlate();
            }

            GameEvents.RaiseHintRequested($"Yum! {activeOrder.customer.displayName} loved it! +{awarded} Gold Coins!");
            return true;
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

            if (emitHint && activeOrder != null && activeOrder.recipe != null)
            {
                string firstName = activeOrder.recipe.GetStepDisplayName(0);
                GameEvents.RaiseHintRequested($"Fresh plate ready! Start with {firstName}.");
            }
        }

        private bool MatchesExactRecipeOrder()
        {
            if (activeOrder == null || activeOrder.recipe == null || activeOrder.recipe.requiredSteps == null)
            {
                return false;
            }

            List<IngredientData> required = activeOrder.recipe.requiredSteps;
            if (addedIngredients.Count != required.Count)
            {
                return false;
            }

            for (int i = 0; i < required.Count; i++)
            {
                if (addedIngredients[i] == null || required[i] == null)
                {
                    return false;
                }

                if (addedIngredients[i].ingredientId != required[i].ingredientId)
                {
                    return false;
                }
            }

            return true;
        }

        private string BuildFriendlyWrongHint(IngredientData tapped, IngredientData expected)
        {
            string expectedName = expected != null ? expected.displayName : "the next step";

            // Non-negotiable Override 1 clarity: regular Burger has NO cheese.
            if (activeOrder.recipe.recipeId == "burger" && tapped.ingredientId == "cheese")
            {
                return $"Oops! A regular Burger has NO cheese. Try {expectedName} next!";
            }

            if (activeOrder.recipe.requiredSteps != null)
            {
                for (int i = addedIngredients.Count + 1; i < activeOrder.recipe.requiredSteps.Count; i++)
                {
                    IngredientData futureStep = activeOrder.recipe.requiredSteps[i];
                    if (futureStep != null && futureStep.ingredientId == tapped.ingredientId)
                    {
                        return $"Almost! Put {expectedName} on before {tapped.displayName}.";
                    }
                }
            }

            if (addedIngredients.Exists(item => item != null && item.ingredientId == tapped.ingredientId))
            {
                return $"We already have {tapped.displayName}! Try {expectedName} next.";
            }

            return $"Nice try! Let's add {expectedName} next.";
        }
    }
}
