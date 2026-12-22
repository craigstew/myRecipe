public class RecipeFilterResponse
{
    public List<Meal>? Meals { get; set; }

    public class Meal
    {
        public string IdMeal { get; set; } = string.Empty;
        public string StrMeal { get; set; } = string.Empty;
        public string StrMealThumb { get; set; } = string.Empty;
    }
}