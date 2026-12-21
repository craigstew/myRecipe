public interface ICategoryRecipeService
{
    Task<List<CategoryRecipe>> GetRecipes(string category, int page);
}

public class CategoryRecipeService: ICategoryRecipeService
{
    
    private readonly ICategoryRecipeRepository _categoryRecipeRepository;

    public CategoryRecipeService(ICategoryRecipeRepository categoryRecipeRepository)
    {
        _categoryRecipeRepository = categoryRecipeRepository;
    }

    public async Task<List<CategoryRecipe>> GetRecipes(string category, int page)
    {
        var allRecipes = await _categoryRecipeRepository.GetRecipes(category, page);
        return allRecipes;
    }

}