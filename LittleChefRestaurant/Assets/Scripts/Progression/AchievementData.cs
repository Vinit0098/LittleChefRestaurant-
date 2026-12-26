using UnityEngine;

namespace LittleChefRestaurant.Progression
{
    public enum AchievementMetricType
    {
        BurgersServed = 0,
        HappyCustomers = 1,
        TotalMealsServed = 2,
        DecorationsApplied = 3,
        HighestLevelCompleted = 4
    }

    /// <summary>
    /// Data-driven achievement definition. Awards Gold Coins ONLY (100 coins each).
    /// </summary>
    [CreateAssetMenu(menuName = "Little Chef/Achievement Data", fileName = "Achievement_")]
    public class AchievementData : ScriptableObject
    {
        public string achievementId;
        public string title;
        public string description;
        public AchievementMetricType metricType;
        public int targetValue = 1;
        public int coinReward = 100;
        public Sprite badgeIcon;
    }
}
