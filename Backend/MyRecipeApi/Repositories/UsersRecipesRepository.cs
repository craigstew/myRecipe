using Microsoft.EntityFrameworkCore;

public interface IUsersRecipesRepository
{
     Task<List<UserRecipe>>GetUsersRecipes(int userId);
     Task<UserRecipe?> GetUsersSingleRecipe(int userId, int mealId);
     Task<UserRecipe?> DeleteUsersRecipe(int userId, int mealId);
     Task<UserRecipe?> UpdateRecipe(int userId, int mealId, CreateRecipeRequest recipe);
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

    public async Task<UserRecipe?> DeleteUsersRecipe(int userId, int mealId)
    {
        var recipe = await _database.Recipes
            .FirstOrDefaultAsync(recipe => recipe.UserID == userId && recipe.IdMeal == mealId);

        if (recipe is null)
        {
            return null;
        }

        _database.Recipes.Remove(recipe);
        await _database.SaveChangesAsync();

        return recipe;
    }

    public async Task<UserRecipe?> UpdateRecipe(int userId, int mealId, CreateRecipeRequest recipe)
    {
        var existingRecipe = await _database.Recipes
            .FirstOrDefaultAsync(recipe => recipe.UserID == userId && recipe.IdMeal == mealId);

        if (existingRecipe is null)
        {
            return null;
        }

        existingRecipe.MealName = recipe.MealName;
        existingRecipe.MealCategory = recipe.MealCategory;
        existingRecipe.MealCountry = recipe.MealCountry;
        existingRecipe.StrInstructions = recipe.StrInstructions;
        existingRecipe.StrMealThumb = recipe.StrMealThumb;
        existingRecipe.Ingredients = recipe.Ingredients;
        existingRecipe.IngredientMeasurements = recipe.IngredientMeasurements;

        await _database.SaveChangesAsync();

        return existingRecipe;
    }
}