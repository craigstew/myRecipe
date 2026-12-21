public interface IUsersRecipesService
{
    Task<List<UserRecipe>> GetUsersRecipes(int userId);
    Task<UserRecipe?> GetUsersSingleRecipe(int userId, int IdMeal);
    Task<UserRecipe?> DeleteUsersRecipe(int userId, int IdMeal);
    Task<UserRecipe?> UpdateRecipe(int userId, int IdMeal, CreateRecipeRequest recipe);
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

    public async Task<UserRecipe?> GetUsersSingleRecipe(int userId, int IdMeal)
    {
        var usersSingleRecipe = await _usersRecipesRepository.GetUsersSingleRecipe(userId, IdMeal);

        return usersSingleRecipe;
    }

    public async Task<UserRecipe?> DeleteUsersRecipe(int userId, int IdMeal)
    {
        var deleteUsersRecipe = await _usersRecipesRepository.DeleteUsersRecipe(userId, IdMeal);

        return deleteUsersRecipe;
    }

    public async Task<UserRecipe?> UpdateRecipe(int userId, int IdMeal, CreateRecipeRequest recipe)
    {
        var updateRecipe = await _usersRecipesRepository.UpdateRecipe(userId, IdMeal, recipe);

        return updateRecipe;
    }
}