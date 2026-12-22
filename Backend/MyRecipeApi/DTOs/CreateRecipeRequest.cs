using System.ComponentModel.DataAnnotations;

public class CreateRecipeRequest
{
    [Required]
    public string MealName { get; set; } = string.Empty;
    [Required]
    public string MealCategory { get; set; } = string.Empty;
    [Required]
    public string MealCountry { get; set; } = string.Empty;
    [Required]
    public string StrInstructions { get; set; } = string.Empty;
    public string StrMealThumb { get; set; } = "https://static.thenounproject.com/png/food-icon-7535516-512.png";
    [Required]
    [MinLength(1)]
    public List<RecipeIngredientDto> Ingredients { get; set; } = new();

}