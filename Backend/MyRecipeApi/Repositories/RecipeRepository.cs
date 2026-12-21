public interface IRecipeRepository
{
    Task<Recipe?> GetRecipeById(int id);
    Task<List<Recipe>> GetRecipesByIngredients(List<string> ingredients);
}

public class RecipeRepository: IRecipeRepository
{
    private readonly HttpClient _httpClient;

    public RecipeRepository(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Recipe?> GetRecipeById(int id)
    {
        var response = await _httpClient
            .GetFromJsonAsync<RecipeResponse>(
                $"lookup.php?i={id}"
        );

        // TheMealDB wraps lookup results in Meals; expose the selected recipe itself.
        return response?.Meals?.FirstOrDefault();
    }

    public async Task<List<Recipe>> GetRecipesByIngredients(
        List<string> ingredients)
    {
        // store recipe IDs and how often they appear
        var recipeMatches = new Dictionary<string, int>();

        foreach (var ingredient in ingredients)
        {
            var response = await _httpClient.GetFromJsonAsync<RecipeFilterResponse>(
                $"filter.php?i={Uri.EscapeDataString(ingredient)}");

            if (response?.Meals == null)
                continue;

           foreach (var meal in response.Meals)
           {
                if (string.IsNullOrWhiteSpace(meal.IdMeal))
                    continue;

                if (recipeMatches.ContainsKey(meal.IdMeal))
                {
                    recipeMatches[meal.IdMeal]++;
                }
                else
                {
                    recipeMatches[meal.IdMeal] = 1;
                }
            }
        }

        // rank recipes by most ingredient overlap (return 10)
        var bestMatches = recipeMatches
            .OrderByDescending(x => x.Value)
            .Take(10)
            .Select(x => x.Key)
            .ToList();
        
        // get full recipe details for top matches
        var recipes = new List<Recipe>();

        foreach (var id in bestMatches)
        {
            var response = await _httpClient
                .GetFromJsonAsync<RecipeResponse>(
                    $"lookup.php?i={id}");

            var recipe = response?.Meals?.FirstOrDefault();

            if (recipe != null)
                recipes.Add(recipe);
        }

        return recipes;
    }
}
