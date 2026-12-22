public interface ICategoryRecipeService
{
    Task<CategoryRecipePage> GetRecipes(string category, int page);
}

public class CategoryRecipeService: ICategoryRecipeService
{
    
    private readonly ICategoryRecipeRepository _categoryRecipeRepository;

    public CategoryRecipeService(ICategoryRecipeRepository categoryRecipeRepository)
    {
        _categoryRecipeRepository = categoryRecipeRepository;
    }

    public async Task<CategoryRecipePage> GetRecipes(string category, int page)
    {
        return await _categoryRecipeRepository.GetRecipes(category, page);
    }

}