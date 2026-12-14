public interface IRecipeService
{
    Task<Recipe?> GetSeafoodRecipeById(int id);
}

public class RecipeService: IRecipeService
{
    
    private readonly IRecipeRepository _recipeRepository;

    public RecipeService(IRecipeRepository recipeRepository)
    {
        _recipeRepository = recipeRepository;
    }

    public async Task<Recipe?> GetSeafoodRecipeById(int id)
    {
        var seafoodRecipeById = await _recipeRepository.GetSeafoodRecipeById(id);
        return seafoodRecipeById;
    }

}