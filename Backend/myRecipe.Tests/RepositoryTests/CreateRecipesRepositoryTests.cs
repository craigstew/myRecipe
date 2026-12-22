using Microsoft.EntityFrameworkCore;

public class CreateRecipesRepositoryTests
{
    private const string TEST_DATABASE = "MyRecipe_Tests";
    private MyRecipeDbContext _db;
    private CreateRecipeRepository _repository;

    [SetUp]
    public void SetUp()
    {
        string connectionString = new MyRecipeDbContext().Database.GetConnectionString()!;
        string testConnectionString = connectionString.Replace(
            "Database=MyRecipes;",
            $"Database={TEST_DATABASE};"
        );

        var options = new DbContextOptionsBuilder<MyRecipeDbContext>()
            .UseNpgsql(testConnectionString)
            .Options;

        _db = new MyRecipeDbContext(options);

        Assert.That(
            _db.Database.GetDbConnection().Database,
            Is.EqualTo(TEST_DATABASE)
        );

        _db.Database.EnsureDeleted();
        _db.Database.EnsureCreated();

        _repository = new CreateRecipeRepository(_db);
    }

    [TearDown]
    public void TearDown()
    {
        _db.Dispose();
    }

    private static CreateRecipeRequest BuildRequest() => new CreateRecipeRequest
    {
        MealName = "Test Pasta",
        MealCategory = "Pasta",
        MealCountry = "Italian",
        StrInstructions = "Boil pasta. Add sauce.",
        StrMealThumb = "https://example.com/pasta.png",
        Ingredients = new List<RecipeIngredientDto>
        {
            new() { Name = "Pasta", Amount = 200, Unit = "g" },
            new() { Name = "Tomato sauce", Amount = 1, Unit = "jar" }
        }
    };

    [Test]
    public async Task CreateUserRecipe_SavesRecipeToDatabase()
    {
        var request = BuildRequest();

        var result = await _repository.CreateUserRecipe(request, 3);

        Assert.That(result, Is.Not.Null);
        Assert.That(
            await _db.Recipes.AnyAsync(recipe =>
                recipe.IdMeal.ToString() == result!.IdMeal
            ),
            Is.True
        );
    }

    [Test]
    public async Task CreateUserRecipe_SavesAllRequestFields()
    {
        var request = BuildRequest();

        var result = await _repository.CreateUserRecipe(request, 3);

        Assert.That(result, Is.Not.Null);

        var savedRecipe = await _db.Recipes
            .Include(recipe => recipe.Ingredients)
            .SingleAsync(recipe => recipe.IdMeal.ToString() == result!.IdMeal);

        Assert.That(savedRecipe.UserID, Is.EqualTo(3));
        Assert.That(savedRecipe.MealName, Is.EqualTo(request.MealName));
        Assert.That(savedRecipe.MealCategory, Is.EqualTo(request.MealCategory));
        Assert.That(savedRecipe.MealCountry, Is.EqualTo(request.MealCountry));
        Assert.That(savedRecipe.StrInstructions, Is.EqualTo(request.StrInstructions));
        Assert.That(savedRecipe.StrMealThumb, Is.EqualTo(request.StrMealThumb));
        Assert.That(
            savedRecipe.Ingredients.Select(ingredient =>
                (ingredient.Name, ingredient.Amount, ingredient.Unit)),
            Is.EqualTo(request.Ingredients.Select(ingredient =>
                (ingredient.Name, ingredient.Amount, ingredient.Unit)))
        );
    }

    [Test]
    public async Task CreateUserRecipe_ReturnsCreatedRecipeResponse()
    {
        var request = BuildRequest();

        var result = await _repository.CreateUserRecipe(request, 3);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.UserID, Is.EqualTo(3));
        Assert.That(result.IdMeal, Is.Not.Null.And.Not.Empty);
        Assert.That(result.MealName, Is.EqualTo(request.MealName));
        Assert.That(result.MealCategory, Is.EqualTo(request.MealCategory));
        Assert.That(result.MealCountry, Is.EqualTo(request.MealCountry));
        Assert.That(result.StrInstructions, Is.EqualTo(request.StrInstructions));
        Assert.That(result.StrMealThumb, Is.EqualTo(request.StrMealThumb));
        Assert.That(
            result.Ingredients.Select(ingredient =>
                (ingredient.Name, ingredient.Amount, ingredient.Unit)),
            Is.EqualTo(request.Ingredients.Select(ingredient =>
                (ingredient.Name, ingredient.Amount, ingredient.Unit)))
        );
    }
}