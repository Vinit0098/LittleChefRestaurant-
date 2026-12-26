using UnityEngine;

namespace LittleChefRestaurant.Customers
{
    /// <summary>
    /// Tracks occupancy and UI anchor placement for a single restaurant dining seat.
    /// </summary>
    public class SeatController : MonoBehaviour
    {
        [SerializeField] private int seatIndex;
        [SerializeField] private bool isUnlocked = true;
        [SerializeField] private CustomerController customerSlot;

        public int SeatIndex => seatIndex;
        public bool IsUnlocked => isUnlocked;
        public bool IsOccupied => customerSlot != null && customerSlot.IsActiveCustomer;
        public CustomerController CustomerSlot => customerSlot;

        public void SetUnlocked(bool unlocked)
        {
            isUnlocked = unlocked;
            gameObject.SetActive(unlocked);
        }

        public bool IsAvailable => isUnlocked && !IsOccupied;
    }
}
