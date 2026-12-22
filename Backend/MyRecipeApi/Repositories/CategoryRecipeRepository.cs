public interface ICategoryRecipeRepository
{
    Task<CategoryRecipePage> GetRecipes(string category, int page);
}

public class CategoryRecipeRepository : ICategoryRecipeRepository
{
    private const int PageSize = 50;

    private static readonly string[] Categories =
    [
        "Seafood", "Breakfast", "Beef", "Chicken", "Dessert", "Goat", "Lamb",
        "Miscellaneous", "Pasta", "Pork", "Side", "Starter", "Vegan", "Vegetarian"
    ];

    private readonly HttpClient _httpClient;

    public CategoryRecipeRepository(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<CategoryRecipePage> GetRecipes(string category, int page)
    {
        if (page < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(page), "Page must be greater than zero.");
        }

        var recipes = category.Equals("all", StringComparison.OrdinalIgnoreCase)
            ? await GetAllRecipes()
            : await GetCategoryRecipes(category);

        return CreatePage(recipes, page);
    }

    private async Task<List<CategoryRecipe>> GetAllRecipes()
    {
        var requests = Categories.Select(GetCategoryRecipes);

        var results = await Task.WhenAll(requests);

        var recipes = results
            .SelectMany(result => result)
            .ToList();

        Shuffle(recipes);

        return recipes;
    }

    private async Task<List<CategoryRecipe>> GetCategoryRecipes(string category)
    {
        var response = await _httpClient.GetFromJsonAsync<CategoryRecipeResponse>(
            $"filter.php?c={Uri.EscapeDataString(category)}");

        return response?.Meals ?? [];
    }

    private static CategoryRecipePage CreatePage(List<CategoryRecipe> recipes, int page)
    {
        var totalPages = (int)Math.Ceiling(
            (double)recipes.Count / PageSize);

        var pageRecipes = recipes
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToList();

        return new CategoryRecipePage(pageRecipes, totalPages);
    }

    private static void Shuffle(List<CategoryRecipe> recipes)
    {
        var random = new Random();

        for (var i = recipes.Count - 1; i > 0; i--)
        {
            var j = random.Next(i + 1);

            (recipes[i], recipes[j]) = (recipes[j], recipes[i]);
        }
    }
}