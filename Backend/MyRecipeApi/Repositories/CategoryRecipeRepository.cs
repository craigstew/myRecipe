public interface ICategoryRecipeRepository
{
    Task<List<CategoryRecipe>> GetSeafoodRecipes();
}

public class CategoryRecipeRepository: ICategoryRecipeRepository
{
    private readonly HttpClient _httpClient;

    public CategoryRecipeRepository(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<CategoryRecipe>>GetSeafoodRecipes()
    {
        var response = await _httpClient
            .GetFromJsonAsync<CategoryRecipeResponse>(
                "filter.php?c=Seafood"
            );

        return response?.Meals ?? new List<CategoryRecipe>();
    }
    
    
}