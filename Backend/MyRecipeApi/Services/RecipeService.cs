public interface IRecipeService
{
    Task<Recipe?> GetRecipeById(int id);
    Task<List<Recipe>> GetRecipesByIngredients(List<string> ingredients);
}

public class RecipeService: IRecipeService
{
    
    private readonly IRecipeRepository _recipeRepository;

    public RecipeService(IRecipeRepository recipeRepository)
    {
        _recipeRepository = recipeRepository;
    }

    public async Task<Recipe?> GetRecipeById(int id)
    {
        var recipe = await _recipeRepository.GetRecipeById(id);
        return recipe;
    }
    public async Task<List<Recipe>> GetRecipesByIngredients(List<string> ingredients)
    {
        return await _recipeRepository.GetRecipesByIngredients(ingredients);
    }

}