using System.ComponentModel.DataAnnotations;

public class CreateRecipeRequest
{
    [Required]
    public string MealName { get; set; }
    [Required]
    public string MealCategory { get; set; }
    [Required]
    public string MealCountry { get; set; }
    [Required]
    public string StrInstructions { get; set; }
    public string StrMealThumb { get; set; } = "https://static.thenounproject.com/png/food-icon-7535516-512.png";
    [Required]
    public List<string> Ingredients { get; set; }
    [Required]
    public List<string> IngredientMeasurements { get; set; }

}