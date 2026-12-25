using LittleChefRestaurant.Cooking;
using LittleChefRestaurant.Customers;
using LittleChefRestaurant.Economy;
using LittleChefRestaurant.Gameplay;
using LittleChefRestaurant.UI;
using UnityEngine;

namespace LittleChefRestaurant.Core
{
    /// <summary>
    /// Lightweight high-level coordinator for the Restaurant scene vertical slice.
    /// Keeps individual systems small and focused on one responsibility each.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [Header("Scene Managers")]
        [SerializeField] private EconomyManager economyManager;
        [SerializeField] private OrderManager orderManager;
        [SerializeField] private CookingManager cookingManager;
        [SerializeField] private CustomerController activeCustomer;
        [SerializeField] private UIManager uiManager;

        [Header("Phase 1 Starter Content")]
        [SerializeField] private CustomerData starterCustomerData;
        [SerializeField] private RecipeData starterRecipeData;

        public GameState CurrentState { get; private set; } = GameState.Playing;

        private void Awake()
        {
            Application.targetFrameRate = 60;
        }

        private void Start()
        {
            CurrentState = GameState.Playing;

            if (economyManager != null)
            {
                economyManager.NotifyCurrentBalance();
            }

            StartNewStarterOrder();
        }

        public void StartNewStarterOrder()
        {
            if (orderManager == null || cookingManager == null || starterCustomerData == null || starterRecipeData == null)
            {
                Debug.LogWarning("GameManager is missing Phase 1 references. Run 'Little Chef/Phase 1: Build Vertical Slice'.");
                return;
            }

            ActiveOrder order = orderManager.CreateOrder(starterCustomerData, starterRecipeData);
            if (activeCustomer != null)
            {
                activeCustomer.SetupAndShowOrder(starterCustomerData, order);
            }

            cookingManager.LoadOrder(order);

            if (uiManager != null)
            {
                uiManager.ShowFriendlyHint($"Tap {starterRecipeData.GetStepDisplayName(0)} first to start Benny's Burger!");
            }
        }

        public void ReturnToMainMenu()
        {
            SceneLoader.LoadMainMenu();
        }
    }
}
