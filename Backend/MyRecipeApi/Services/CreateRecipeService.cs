public interface ICreateRecipeService
{
   Task<CreateRecipeResponse?> CreateUserRecipe(CreateRecipeRequest body, int userId);
}

public class CreateRecipeService: ICreateRecipeService
{
    
    private readonly ICreateRecipeRepository _createRecipeRepository;

    public CreateRecipeService(ICreateRecipeRepository createRecipeRepository)
    {
        _createRecipeRepository = createRecipeRepository;
    }

    public async Task<CreateRecipeResponse?> CreateUserRecipe(CreateRecipeRequest body, int userId)
    {
        var createdRecipe = await _createRecipeRepository.CreateUserRecipe(body, userId);
        return createdRecipe;
    }

}