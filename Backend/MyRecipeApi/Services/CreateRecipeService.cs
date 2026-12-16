public interface ICreateRecipeService
{
   Task<CreateRecipeResponse?> CreateUserRecipe(CreateRecipeRequest body);
}

public class CreateRecipeService: ICreateRecipeService
{
    
    private readonly ICreateRecipeRepository _createRecipeRepository;

    public CreateRecipeService(ICreateRecipeRepository createRecipeRepository)
    {
        _createRecipeRepository = createRecipeRepository;
    }

    public async Task<CreateRecipeResponse?> CreateUserRecipe(CreateRecipeRequest body)
    {
        var createdRecipe = await _createRecipeRepository.CreateUserRecipe(body);
        return createdRecipe;
    }

}