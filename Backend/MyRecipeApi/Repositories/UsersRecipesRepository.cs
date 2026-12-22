using Microsoft.EntityFrameworkCore;

public interface IUsersRecipesRepository
{
     Task<List<UserRecipe>>GetUsersRecipes(int userId);
     Task<UserRecipe?> GetUsersSingleRecipe(int userId, int IdMeal);
     Task<UserRecipe?> DeleteUsersRecipe(int userId, int IdMeal);
     Task<UserRecipe?> UpdateRecipe(int userId, int IdMeal, CreateRecipeRequest recipe);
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
            .Include(recipe => recipe.Ingredients.OrderBy(ingredient => ingredient.SortOrder))
            .ToListAsync();
    }

    public async Task<UserRecipe?> GetUsersSingleRecipe(int userId, int IdMeal)
    {
        return await _database.Recipes
            .Include(recipe => recipe.Ingredients.OrderBy(ingredient => ingredient.SortOrder))
            .FirstOrDefaultAsync(recipe => recipe.UserID == userId && recipe.IdMeal == IdMeal);
    }

    public async Task<UserRecipe?> DeleteUsersRecipe(int userId, int IdMeal)
    {
        var recipe = await _database.Recipes
            .FirstOrDefaultAsync(recipe => recipe.UserID == userId && recipe.IdMeal == IdMeal);

        if (recipe is null)
        {
            return null;
        }

        _database.Recipes.Remove(recipe);
        await _database.SaveChangesAsync();

        return recipe;
    }

    public async Task<UserRecipe?> UpdateRecipe(int userId, int IdMeal, CreateRecipeRequest recipe)
    {
        var existingRecipe = await _database.Recipes
            .Include(recipe => recipe.Ingredients)
            .FirstOrDefaultAsync(recipe => recipe.UserID == userId && recipe.IdMeal == IdMeal);

        if (existingRecipe is null)
        {
            return null;
        }

        existingRecipe.MealName = recipe.MealName;
        existingRecipe.MealCategory = recipe.MealCategory;
        existingRecipe.MealCountry = recipe.MealCountry;
        existingRecipe.StrInstructions = recipe.StrInstructions;
        existingRecipe.StrMealThumb = recipe.StrMealThumb;
        _database.RecipeIngredients.RemoveRange(existingRecipe.Ingredients);
        existingRecipe.Ingredients = recipe.Ingredients
            .Select((ingredient, index) => new UserRecipeIngredient
            {
                UserRecipeId = IdMeal,
                SortOrder = index,
                Name = ingredient.Name,
                Amount = ingredient.Amount,
                Unit = ingredient.Unit
            })
            .ToList();

        await _database.SaveChangesAsync();

        return existingRecipe;
    }
}