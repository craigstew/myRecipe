public interface ICategoryRecipeRepository
{
    Task<CategoryRecipePage> GetRecipes(string category, int page);
}

public class CategoryRecipeRepository: ICategoryRecipeRepository
{
    private readonly HttpClient _httpClient;

    public CategoryRecipeRepository(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<CategoryRecipePage> GetRecipes(string category, int page)
    {
        const int pageSize = 50;

        if(category == "all")
        {
            var seafoodResponse = await _httpClient
                .GetFromJsonAsync<CategoryRecipeResponse>("filter.php?c=Seafood");

            var breakfastResponse = await _httpClient
                .GetFromJsonAsync<CategoryRecipeResponse>("filter.php?c=Breakfast");

            var beefResponse = await _httpClient
                .GetFromJsonAsync<CategoryRecipeResponse>("filter.php?c=Beef");

            var chickenResponse = await _httpClient
                .GetFromJsonAsync<CategoryRecipeResponse>("filter.php?c=Chicken");

            var dessertResponse = await _httpClient
                .GetFromJsonAsync<CategoryRecipeResponse>("filter.php?c=Dessert");

            var goatResponse = await _httpClient
                .GetFromJsonAsync<CategoryRecipeResponse>("filter.php?c=Goat");

            var lambResponse = await _httpClient
                .GetFromJsonAsync<CategoryRecipeResponse>("filter.php?c=Lamb");

            var miscellaneousResponse = await _httpClient
                .GetFromJsonAsync<CategoryRecipeResponse>("filter.php?c=Miscellaneous");

            var pastaResponse = await _httpClient
                .GetFromJsonAsync<CategoryRecipeResponse>("filter.php?c=Pasta");

            var porkResponse = await _httpClient
                .GetFromJsonAsync<CategoryRecipeResponse>("filter.php?c=Pork");

            var sideResponse = await _httpClient
                .GetFromJsonAsync<CategoryRecipeResponse>("filter.php?c=Side");

            var starterResponse = await _httpClient
                .GetFromJsonAsync<CategoryRecipeResponse>("filter.php?c=Starter");

            var veganResponse = await _httpClient
                .GetFromJsonAsync<CategoryRecipeResponse>("filter.php?c=Vegan");

            var vegetarianResponse = await _httpClient
                .GetFromJsonAsync<CategoryRecipeResponse>("filter.php?c=Vegetarian");

            var recipes = new List<CategoryRecipe>();
            recipes.AddRange(seafoodResponse?.Meals ?? new List<CategoryRecipe>());
            recipes.AddRange(breakfastResponse?.Meals ?? new List<CategoryRecipe>());
            recipes.AddRange(beefResponse?.Meals ?? new List<CategoryRecipe>());
            recipes.AddRange(chickenResponse?.Meals ?? new List<CategoryRecipe>());
            recipes.AddRange(dessertResponse?.Meals ?? new List<CategoryRecipe>());
            recipes.AddRange(goatResponse?.Meals ?? new List<CategoryRecipe>());
            recipes.AddRange(lambResponse?.Meals ?? new List<CategoryRecipe>());
            recipes.AddRange(miscellaneousResponse?.Meals ?? new List<CategoryRecipe>());
            recipes.AddRange(pastaResponse?.Meals ?? new List<CategoryRecipe>());
            recipes.AddRange(porkResponse?.Meals ?? new List<CategoryRecipe>());
            recipes.AddRange(sideResponse?.Meals ?? new List<CategoryRecipe>());
            recipes.AddRange(starterResponse?.Meals ?? new List<CategoryRecipe>());
            recipes.AddRange(veganResponse?.Meals ?? new List<CategoryRecipe>());
            recipes.AddRange(vegetarianResponse?.Meals ?? new List<CategoryRecipe>());

            var random = new Random(42);
            for (var i = recipes.Count - 1; i > 0; i--)
            {
                var j = random.Next(i + 1);
                (recipes[i], recipes[j]) = (recipes[j], recipes[i]);
            }

            return CreatePage(recipes, page, pageSize);
        }

        var response = await _httpClient
            .GetFromJsonAsync<CategoryRecipeResponse>($"filter.php?c={category}");

        var categoryRecipes = response?.Meals ?? new List<CategoryRecipe>();
        return CreatePage(categoryRecipes, page, pageSize);
    }

    private static CategoryRecipePage CreatePage(List<CategoryRecipe> recipes, int page, int pageSize)
    {
        var totalPages = (recipes.Count + pageSize - 1) / pageSize;
        var pageRecipes = recipes
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new CategoryRecipePage(pageRecipes, totalPages);
    }
}