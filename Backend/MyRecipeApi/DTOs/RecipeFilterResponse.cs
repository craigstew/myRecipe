public class RecipeFilterResponse
{
    public List<Meal>? Meals { get; set; }

    public class Meal
    {
        public string IdMeal { get; set; }
        public string StrMeal { get; set; }
        public string StrMealThumb { get; set; }
    }
}