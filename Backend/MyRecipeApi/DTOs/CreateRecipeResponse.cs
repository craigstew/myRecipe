using System.ComponentModel.DataAnnotations;

public class CreateRecipeResponse
{
    public string IdMeal { get; set; } = string.Empty;
    public int UserID { get; set; }
    public string MealName { get; set; } = string.Empty;
    public string MealCategory { get; set; } = string.Empty;
    public string MealCountry { get; set; } = string.Empty;
    public string StrInstructions { get; set; } = string.Empty;
    public string StrMealThumb { get; set; } = "https://static.thenounproject.com/png/food-icon-7535516-512.png";
    public List<RecipeIngredientDto> Ingredients { get; set; } = new();
}