using LittleChefRestaurant.Cooking;
using LittleChefRestaurant.Customers;
using LittleChefRestaurant.Economy;
using LittleChefRestaurant.Gameplay;
using LittleChefRestaurant.UI;
using UnityEngine;

namespace LittleChefRestaurant.Core
{
    /// <summary>
    /// Lightweight high-level coordinator for the Restaurant scene.
    /// Delegates customers, order queue, cooking stations, economy, and UI cleanly.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [Header("Scene Managers")]
        [SerializeField] private EconomyManager economyManager;
        [SerializeField] private OrderManager orderManager;
        [SerializeField] private CustomerManager customerManager;
        [SerializeField] private KitchenController kitchenController;
        [SerializeField] private CookingManager cookingManager;
        [SerializeField] private LevelManager levelManager;
        [SerializeField] private UIManager uiManager;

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

            if (levelManager != null)
            {
                levelManager.StartCurrentSavedLevel();
            }
            else if (customerManager != null)
            {
                customerManager.StartInitialCustomers();
            }
        }

        public void ReturnToMainMenu()
        {
            SceneLoader.LoadMainMenu();
        }
    }
}
