using Microsoft.EntityFrameworkCore;

public interface IUsersRecipesRepository
{
     Task<List<UserRecipe>>GetUsersRecipes(int userId);
     Task<UserRecipe?> GetUsersSingleRecipe(int userId, int mealId);
}

public class UsersRecipesRepository: IUsersRecipesRepository
{
    private readonly MyRecipeDbContext _database;

    public UsersRecipesRepository(MyRecipeDbContext database)
    {
        _database = database;
    }

    public async Task<List<UserRecipe>> GetUsersRecipes(int userId)
    {
        return await _database.Recipes
            .Where(user => user.UserID == userId)
            .ToListAsync();
    }

    public async Task<UserRecipe?> GetUsersSingleRecipe(int userId, int mealId)
    {
        return await _database.Recipes
            .FirstOrDefaultAsync(recipe => recipe.UserID == userId && recipe.IdMeal == mealId);
    }
}