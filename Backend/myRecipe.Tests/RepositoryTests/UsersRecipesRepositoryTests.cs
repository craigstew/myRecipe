using Microsoft.EntityFrameworkCore;

public class UsersRecipesRepositoryTests
{
    private const string TEST_DATABASE = "MyRecipe_Tests";
    private MyRecipeDbContext _db;
    private UsersRecipesRepository _repository;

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

        _repository = new UsersRecipesRepository(_db);
    }

    [TearDown]
    public void TearDown()
    {
        _db.Dispose();
    }

    private static UserRecipe BuildRecipe(int userId, int IdMeal) => new UserRecipe
    {
        IdMeal = IdMeal,
        UserID = userId,
        MealName = "Test Pasta",
        MealCategory = "Pasta",
        MealCountry = "Italian",
        StrInstructions = "Boil pasta. Add sauce.",
        StrMealThumb = "https://example.com/pasta.png",
        Ingredients = new List<UserRecipeIngredient>
        {
            new() { UserRecipeId = IdMeal, SortOrder = 0, Name = "Pasta", Amount = 200, Unit = "g" },
            new() { UserRecipeId = IdMeal, SortOrder = 1, Name = "Tomato sauce", Amount = 1, Unit = "jar" }
        }
    };

    private static CreateRecipeRequest BuildUpdateRequest() => new CreateRecipeRequest
    {
        MealName = "Updated Pasta",
        MealCategory = "Dinner",
        MealCountry = "Italian",
        StrInstructions = "Boil pasta. Add more sauce.",
        StrMealThumb = "https://example.com/updated-pasta.png",
        Ingredients = new List<RecipeIngredientDto>
        {
            new() { Name = "Pasta", Amount = 250, Unit = "g" },
            new() { Name = "Extra tomato sauce", Amount = 2, Unit = "jar" }
        }
    };

    [Test]
    public async Task GetUsersRecipes_ReturnsOnlyRecipesForGivenUser()
    {
        _db.Recipes.AddRange(
            BuildRecipe(3, 100001),
            BuildRecipe(3, 100002),
            BuildRecipe(4, 100003)
        );
        await _db.SaveChangesAsync();

        var result = await _repository.GetUsersRecipes(3);

        Assert.That(result, Has.Count.EqualTo(2));
        Assert.That(result.All(recipe => recipe.UserID == 3), Is.True);
        Assert.That(
            result.Select(recipe => recipe.IdMeal),
            Is.EquivalentTo(new[] { 100001, 100002 })
        );
    }

    [Test]
    public async Task GetUsersRecipes_ReturnsEmptyList_WhenUserHasNoRecipes()
    {
        var result = await _repository.GetUsersRecipes(999);

        Assert.That(result, Is.Empty);
    }

    [Test]
    public async Task GetUsersSingleRecipe_ReturnsMatchingRecipe()
    {
        _db.Recipes.Add(BuildRecipe(3, 100001));
        await _db.SaveChangesAsync();

        var result = await _repository.GetUsersSingleRecipe(3, 100001);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.UserID, Is.EqualTo(3));
        Assert.That(result.IdMeal, Is.EqualTo(100001));
    }

    [Test]
    public async Task GetUsersSingleRecipe_ReturnsNull_WhenRecipeDoesNotBelongToUser()
    {
        _db.Recipes.Add(BuildRecipe(3, 100001));
        await _db.SaveChangesAsync();

        var result = await _repository.GetUsersSingleRecipe(4, 100001);

        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task GetUsersSingleRecipe_ReturnsNull_WhenRecipeDoesNotExist()
    {
        var result = await _repository.GetUsersSingleRecipe(3, 999999);

        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task DeleteUsersRecipe_RemovesMatchingRecipe()
    {
        _db.Recipes.Add(BuildRecipe(3, 100001));
        await _db.SaveChangesAsync();

        var deleted = await _repository.DeleteUsersRecipe(3, 100001);

        Assert.That(deleted, Is.Not.Null);
        Assert.That(
            await _db.Recipes.AnyAsync(recipe => recipe.IdMeal == 100001),
            Is.False
        );
    }

    [Test]
    public async Task DeleteUsersRecipe_DoesNotDeleteAnotherUsersRecipe()
    {
        _db.Recipes.Add(BuildRecipe(3, 100001));
        await _db.SaveChangesAsync();

        var deleted = await _repository.DeleteUsersRecipe(4, 100001);

        Assert.That(deleted, Is.Null);
        Assert.That(
            await _db.Recipes.AnyAsync(recipe =>
                recipe.UserID == 3 && recipe.IdMeal == 100001
            ),
            Is.True
        );
    }

    [Test]
    public async Task DeleteUsersRecipe_ReturnsNull_WhenRecipeDoesNotExist()
    {
        var deleted = await _repository.DeleteUsersRecipe(3, 999999);

        Assert.That(deleted, Is.Null);
    }

    [Test]
    public async Task UpdateRecipe_UpdatesAllEditableFields()
    {
        _db.Recipes.Add(BuildRecipe(3, 100001));
        await _db.SaveChangesAsync();

        var request = BuildUpdateRequest();

        var result = await _repository.UpdateRecipe(3, 100001, request);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.MealName, Is.EqualTo(request.MealName));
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

        var savedRecipe = await _db.Recipes
            .SingleAsync(recipe => recipe.IdMeal == 100001);

        Assert.That(savedRecipe.MealName, Is.EqualTo(request.MealName));
        Assert.That(
            savedRecipe.Ingredients.Select(ingredient =>
                (ingredient.Name, ingredient.Amount, ingredient.Unit)),
            Is.EqualTo(request.Ingredients.Select(ingredient =>
                (ingredient.Name, ingredient.Amount, ingredient.Unit)))
        );
    }

    [Test]
    public async Task UpdateRecipe_ReturnsNull_WhenRecipeDoesNotBelongToUser()
    {
        _db.Recipes.Add(BuildRecipe(3, 100001));
        await _db.SaveChangesAsync();

        var result = await _repository.UpdateRecipe(
            4,
            100001,
            BuildUpdateRequest()
        );

        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task UpdateRecipe_ReturnsNull_WhenRecipeDoesNotExist()
    {
        var result = await _repository.UpdateRecipe(
            3,
            999999,
            BuildUpdateRequest()
        );

        Assert.That(result, Is.Null);
    }
}