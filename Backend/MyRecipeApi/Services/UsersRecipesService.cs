public interface IUsersRecipesService
{
    Task<List<UserRecipe?>> GetUsersRecipes(int userId);
    Task<UserRecipe?> GetUsersSingleRecipe(int userId, int mealId);
}

public class UsersRecipesService: IUsersRecipesService
{
    
    private readonly IUsersRecipesRepository _usersRecipesRepository;

    public UsersRecipesService(IUsersRecipesRepository usersRecipesRepository)
    {
        _usersRecipesRepository = usersRecipesRepository;
    }

    public async Task<List<UserRecipe?>> GetUsersRecipes(int userId)
    {
        var usersRecipes = await _usersRecipesRepository.GetUsersRecipes(userId);

        return usersRecipes;
    }

    public async Task<UserRecipe?> GetUsersSingleRecipe(int userId, int mealId)
    {
        var usersSingleRecipe = await _usersRecipesRepository.GetUsersSingleRecipe(userId, mealId);

        return usersSingleRecipe;
    }
}