public interface ICategoryRecipeService
{
    Task<List<CategoryRecipe>> GetSeafoodRecipes();
}

public class CategoryRecipeService: ICategoryRecipeService
{
    
    private readonly ICategoryRecipeRepository _categoryRecipeRepository;

    public CategoryRecipeService(ICategoryRecipeRepository categoryRecipeRepository)
    {
        _categoryRecipeRepository = categoryRecipeRepository;
    }

    public async Task<List<CategoryRecipe>> GetSeafoodRecipes()
    {
        var allSeafoodRecipes = await _categoryRecipeRepository.GetSeafoodRecipes();
        return allSeafoodRecipes;
    }

}