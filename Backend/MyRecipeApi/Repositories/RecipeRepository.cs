public interface IRecipeRepository
{
    Task<Recipe?> GetSeafoodRecipeById(int id);
}

public class RecipeRepository: IRecipeRepository
{
    private readonly HttpClient _httpClient;

    public RecipeRepository(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Recipe?> GetSeafoodRecipeById(int id)
    {
        var response = await _httpClient
            .GetFromJsonAsync<RecipeResponse>(
                $"lookup.php?i={id}"
        );

        return response?.Meals?.FirstOrDefault();
    }
}