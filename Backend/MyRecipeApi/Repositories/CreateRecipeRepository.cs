public interface ICreateRecipeRepository
{
    Task<CreateRecipeResponse?>CreateUserRecipe(CreateRecipeRequest body, int userId);
}

public class CreateRecipeRepository: ICreateRecipeRepository
{
    private readonly MyRecipeDbContext _database;

    public CreateRecipeRepository(MyRecipeDbContext database)
    {
        _database = database;
    }

    public async Task<CreateRecipeResponse?>CreateUserRecipe(CreateRecipeRequest body, int userId)
    {
        var newRecipe = new UserRecipe
        {
            UserID = userId,
            MealName = body.MealName,
            MealCategory = body.MealCategory,
            MealCountry = body.MealCountry,
            StrInstructions = body.StrInstructions,
            StrMealThumb = body.StrMealThumb,
            Ingredients = body.Ingredients.Select((ingredient, index) => new UserRecipeIngredient
            {
                Name = ingredient.Name,
                Amount = ingredient.Amount,
                Unit = ingredient.Unit,
                SortOrder = index
            }).ToList()
        };

        _database.Recipes.Add(newRecipe);
        await _database.SaveChangesAsync();

        return new CreateRecipeResponse
        {
            IdMeal = newRecipe.IdMeal.ToString(),
            UserID = newRecipe.UserID,
            MealName = body.MealName,
            MealCategory = body.MealCategory,
            MealCountry = body.MealCountry,
            StrInstructions = body.StrInstructions,
            StrMealThumb = body.StrMealThumb,
            Ingredients = body.Ingredients
        };

    }
}