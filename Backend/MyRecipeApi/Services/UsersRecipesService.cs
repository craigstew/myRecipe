public interface IUsersRecipesService
{
    Task<List<UserRecipe>> GetUsersRecipes(int userId);
    Task<UserRecipe?> GetUsersSingleRecipe(int userId, int mealId);
    Task<UserRecipe?> DeleteUsersRecipe(int userId, int mealId);
    Task<UserRecipe?> UpdateRecipe(int userId, int mealId, CreateRecipeRequest recipe);
}

public class UsersRecipesService: IUsersRecipesService
{
    
    private readonly IUsersRecipesRepository _usersRecipesRepository;

    public UsersRecipesService(IUsersRecipesRepository usersRecipesRepository)
    {
        _usersRecipesRepository = usersRecipesRepository;
    }

    public async Task<List<UserRecipe>> GetUsersRecipes(int userId)
    {
        var usersRecipes = await _usersRecipesRepository.GetUsersRecipes(userId);

        return usersRecipes;
    }

    public async Task<UserRecipe?> GetUsersSingleRecipe(int userId, int mealId)
    {
        var usersSingleRecipe = await _usersRecipesRepository.GetUsersSingleRecipe(userId, mealId);

        return usersSingleRecipe;
    }

    public async Task<UserRecipe?> DeleteUsersRecipe(int userId, int mealId)
    {
        var deleteUsersRecipe = await _usersRecipesRepository.DeleteUsersRecipe(userId, mealId);

        return deleteUsersRecipe;
    }

    public async Task<UserRecipe?> UpdateRecipe(int userId, int mealId, CreateRecipeRequest recipe)
    {
        var updateRecipe = await _usersRecipesRepository.UpdateRecipe(userId, mealId, recipe);

        return updateRecipe;
    }
}