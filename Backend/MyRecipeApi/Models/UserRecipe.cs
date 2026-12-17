using System.ComponentModel.DataAnnotations;

public class UserRecipe
{
    [Key]
    public int IdMeal { get; set; }
    public int UserID { get; set; }
    public User User {get; set; }
    public string MealName { get; set; }
    public string MealCategory { get; set; }
    public string MealCountry { get; set; }
    public string StrInstructions { get; set; }
    public string StrMealThumb { get; set; } = "https://static.thenounproject.com/png/food-icon-7535516-512.png";
    public List<string> Ingredients { get; set; }
    public List<string> IngredientMeasurements { get; set; }
}