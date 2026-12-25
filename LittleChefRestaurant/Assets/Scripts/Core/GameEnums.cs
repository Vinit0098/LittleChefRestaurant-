namespace LittleChefRestaurant.Core
{
    public enum GameState
    {
        MainMenu = 0,
        Playing = 1
    }

    public enum IngredientCategory
    {
        Bread = 0,
        Topping = 1,
        Protein = 2,
        Cheese = 3,
        Potato = 4,
        Sauce = 5,
        Cup = 6,
        DrinkAddon = 7,
        Liquid = 8
    }

    public enum StationType
    {
        None = 0,
        Counter = 1,
        Stove = 2,
        Fryer = 3,
        DrinkStation = 4
    }

    public enum CustomerState
    {
        Entering = 0,
        TakingSeat = 1,
        ShowingOrder = 2,
        Waiting = 3,
        ReceivingFood = 4,
        Eating = 5,
        Reacting = 6,
        Leaving = 7
    }
}
