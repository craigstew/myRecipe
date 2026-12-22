using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

public class UserRecipe
{
    [Key]
    public int IdMeal { get; set; }
    public int UserID { get; set; }

    public User? User {get; set; } 
    public string MealName { get; set; } = string.Empty;
    public string MealCategory { get; set; } = string.Empty;
    public string MealCountry { get; set; } = string.Empty;
    public string StrInstructions { get; set; } = string.Empty;
    public string StrMealThumb { get; set; } = "https://static.thenounproject.com/png/food-icon-7535516-512.png";
    public List<UserRecipeIngredient> Ingredients { get; set; } = new();

    [JsonIgnore]
    public List<string> LegacyIngredients { get; set; } = new();

    [JsonIgnore]
    public List<string> LegacyIngredientMeasurements { get; set; } = new();
}