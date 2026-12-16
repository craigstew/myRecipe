public interface ICreateRecipeRepository
{
    Task<CreateRecipeResponse?>CreateUserRecipe(CreateRecipeRequest body);
}

public class CreateRecipeRepository: ICreateRecipeRepository
{
    private readonly MyRecipeDbContext _database;

    public CreateRecipeRepository(MyRecipeDbContext database)
    {
        _database = database;
    }

    public async Task<CreateRecipeResponse?>CreateUserRecipe(CreateRecipeRequest body)
    {
        var newRecipe = new UserRecipe
        {
            UserID = body.UserID,
            MealName = body.MealName,
            MealCategory = body.MealCategory,
            MealCountry = body.MealCountry,
            StrInstructions = body.StrInstructions,
            StrMealThumb = body.StrMealThumb,
            Ingredients = body.Ingredients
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