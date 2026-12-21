public class RecipeAIResponse
{
    public List<string> Recipes { get; set; } = new();

    public string Message { get; set; } = "";

    public bool NeedsMoreIngredients { get; set; }

    public List<Recipe> MatchingRecipes { get; set; } = new();
}