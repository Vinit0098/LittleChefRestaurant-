using System.Collections.Generic;
using LittleChefRestaurant.Core;
using UnityEngine;

namespace LittleChefRestaurant.Gameplay
{
    /// <summary>
    /// Owns the 4 kitchen station panels (Counter, Stove, Fryer, DrinkStation),
    /// handles switching between them, and checks cooked-item readiness cleanly.
    /// </summary>
    public class KitchenController : MonoBehaviour
    {
        [Header("Station Panels")]
        [SerializeField] private GameObject counterPanel;
        [SerializeField] private GameObject stovePanel;
        [SerializeField] private GameObject fryerPanel;
        [SerializeField] private GameObject drinkPanel;

        [Header("Interactive Stations")]
        [SerializeField] private List<LittleChefRestaurant.Cooking.StationController> stations = new List<LittleChefRestaurant.Cooking.StationController>();

        public StationType CurrentStation { get; private set; } = StationType.Counter;

        private void Start()
        {
            SwitchToStation(StationType.Counter);
        }

        public void SwitchToStation(StationType target)
        {
            CurrentStation = target;
            if (counterPanel != null) counterPanel.SetActive(target == StationType.Counter);
            if (stovePanel != null) stovePanel.SetActive(target == StationType.Stove);
            if (fryerPanel != null) fryerPanel.SetActive(target == StationType.Fryer);
            if (drinkPanel != null) drinkPanel.SetActive(target == StationType.DrinkStation);
            GameEvents.RaiseStationChanged(target);
        }

        public bool IsPreparedItemReady(string ingredientId)
        {
            for (int i = 0; i < stations.Count; i++)
            {
                if (stations[i] != null && stations[i].ReadyIngredientId == ingredientId && stations[i].IsReady)
                {
                    return true;
                }
            }
            return false;
        }

        public void ConsumePreparedItem(string ingredientId)
        {
            for (int i = 0; i < stations.Count; i++)
            {
                if (stations[i] != null && stations[i].ReadyIngredientId == ingredientId && stations[i].IsReady)
                {
                    stations[i].ConsumeReadyItem();
                    return;
                }
            }
        }
    }
}
