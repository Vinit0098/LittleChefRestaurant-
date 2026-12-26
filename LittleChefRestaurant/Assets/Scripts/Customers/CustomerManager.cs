using System.Collections;
using System.Collections.Generic;
using LittleChefRestaurant.Cooking;
using LittleChefRestaurant.Core;
using LittleChefRestaurant.Gameplay;
using UnityEngine;

namespace LittleChefRestaurant.Customers
{
    /// <summary>
    /// Spawns all 6 animal customers into available seats with World 1 starter foods & combos,
    /// tracks active order selection highlights, and refills seats smoothly after serving.
    /// </summary>
    public class CustomerManager : MonoBehaviour
    {
        [Header("Managers")]
        [SerializeField] private OrderManager orderManager;

        [Header("Seats")]
        [SerializeField] private List<SeatController> seats = new List<SeatController>();
        [SerializeField] private int maxSimultaneousCustomers = 3;

        [Header("World 1 Content Pools")]
        [SerializeField] private List<CustomerData> customerPool = new List<CustomerData>();
        [SerializeField] private List<RecipeData> recipePool = new List<RecipeData>();

        [Header("Pacing")]
        [SerializeField] private float refillDelaySeconds = 1.4f;

        private readonly Dictionary<int, CustomerController> orderToCustomer = new Dictionary<int, CustomerController>();
        private int spawnCounter;

        public IReadOnlyList<SeatController> Seats => seats;

        private void Awake()
        {
            for (int i = 0; i < seats.Count; i++)
            {
                if (seats[i] != null && seats[i].CustomerSlot != null)
                {
                    seats[i].CustomerSlot.SetSelectCallback(HandleCustomerSelected);
                }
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

        public void StartInitialCustomers()
        {
            orderToCustomer.Clear();
            int initialCount = Mathf.Min(maxSimultaneousCustomers, GetUnlockedSeatCount());
            for (int i = 0; i < initialCount; i++)
            {
                TrySpawnOneCustomer(preferStarterOrder: i == 0);
            }
        }

        public void NotifyOrderServed(ActiveOrder order)
        {
            if (order == null) return;
            if (orderToCustomer.TryGetValue(order.orderId, out CustomerController customer) && customer != null)
            {
                orderToCustomer.Remove(order.orderId);
                customer.ReceiveFoodAndLeave(() =>
                {
                    StartCoroutine(RefillSeatAfterDelay());
                });
            }
            else
            {
                StartCoroutine(RefillSeatAfterDelay());
            }
        }

        public CustomerController GetCustomerForOrder(ActiveOrder order)
        {
            if (order == null) return null;
            orderToCustomer.TryGetValue(order.orderId, out CustomerController ctrl);
            return ctrl;
        }

        private IEnumerator RefillSeatAfterDelay()
        {
            yield return new WaitForSeconds(refillDelaySeconds);
            if (GetOccupiedCount() < maxSimultaneousCustomers)
            {
                TrySpawnOneCustomer(preferStarterOrder: false);
            }
        }

        private bool TrySpawnOneCustomer(bool preferStarterOrder)
        {
            if (orderManager == null || customerPool == null || customerPool.Count == 0 || recipePool == null || recipePool.Count == 0)
            {
                return false;
            }

            SeatController openSeat = FindFirstOpenSeat();
            if (openSeat == null || openSeat.CustomerSlot == null)
            {
                return false;
            }

            CustomerData chosenCustomer = PickCustomer();
            RecipeData chosenRecipe = PickRecipe(chosenCustomer, preferStarterOrder);
            if (chosenCustomer == null || chosenRecipe == null)
            {
                return false;
            }

            ActiveOrder order = orderManager.CreateOrder(chosenCustomer, chosenRecipe, openSeat.SeatIndex);
            openSeat.CustomerSlot.SetupAndShowOrder(chosenCustomer, order);
            orderToCustomer[order.orderId] = openSeat.CustomerSlot;

            RefreshHighlights(orderManager.CurrentOrder);
            spawnCounter++;
            return true;
        }

        private SeatController FindFirstOpenSeat()
        {
            for (int i = 0; i < seats.Count; i++)
            {
                if (seats[i] != null && seats[i].IsAvailable)
                {
                    return seats[i];
                }
            }
            return null;
        }

        private int GetUnlockedSeatCount()
        {
            int count = 0;
            for (int i = 0; i < seats.Count; i++)
            {
                if (seats[i] != null && seats[i].IsUnlocked) count++;
            }
            return count;
        }

        private int GetOccupiedCount()
        {
            int count = 0;
            for (int i = 0; i < seats.Count; i++)
            {
                if (seats[i] != null && seats[i].IsOccupied) count++;
            }
            return count;
        }

        private CustomerData PickCustomer()
        {
            // Rotate smoothly through all 6 animal customers so kids meet everyone quickly!
            return customerPool[spawnCounter % customerPool.Count];
        }

        private RecipeData PickRecipe(CustomerData customer, bool preferStarterOrder)
        {
            if (preferStarterOrder)
            {
                RecipeData burger = recipePool.Find(r => r != null && r.recipeId == "burger");
                if (burger != null) return burger;
            }

            // Use preferred World 1 recipes ~65% of the time, random World 1 variety ~35%.
            if (customer != null && customer.preferredRecipes != null && customer.preferredRecipes.Count > 0 && Random.value < 0.65f)
            {
                RecipeData pref = customer.preferredRecipes[Random.Range(0, customer.preferredRecipes.Count)];
                if (pref != null) return pref;
            }

            return recipePool[Random.Range(0, recipePool.Count)];
        }

        private void HandleCustomerSelected(ActiveOrder order)
        {
            if (orderManager != null && order != null)
            {
                orderManager.SelectOrder(order);
            }
        }

        private void HandleOrderSelected(ActiveOrder selected)
        {
            RefreshHighlights(selected);
        }

        private void RefreshHighlights(ActiveOrder selected)
        {
            foreach (var kvp in orderToCustomer)
            {
                if (kvp.Value != null)
                {
                    kvp.Value.SetSelectedHighlight(selected != null && kvp.Key == selected.orderId);
                }
            }
        }
    }
}
