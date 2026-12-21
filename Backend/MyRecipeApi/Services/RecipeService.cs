public interface IRecipeService
{
    Task<Recipe?> GetRecipeById(int id);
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

}