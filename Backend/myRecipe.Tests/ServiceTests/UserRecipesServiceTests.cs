using Moq;

public class UsersRecipesServiceTests
{
    private Mock<IUsersRecipesRepository> _mockRepository;
    private UsersRecipesService _service;

    [SetUp]
    public void Setup()
    {
        _mockRepository = new Mock<IUsersRecipesRepository>();
        _service = new UsersRecipesService(_mockRepository.Object);
    }

    private static UserRecipe BuildRecipe(int userId, int IdMeal) => new UserRecipe
    {
        IdMeal = IdMeal,
        UserID = userId,
        MealName = "Test Pasta",
        MealCategory = "Pasta",
        MealCountry = "Italian",
        StrInstructions = "Boil pasta. Add sauce.",
        Ingredients = new List<UserRecipeIngredient>
        {
            new() { UserRecipeId = IdMeal, SortOrder = 0, Name = "Pasta", Amount = 200, Unit = "g" },
            new() { UserRecipeId = IdMeal, SortOrder = 1, Name = "Tomato sauce", Amount = 1, Unit = "jar" }
        }
    };

    private static CreateRecipeRequest BuildRequest() => new CreateRecipeRequest
    {
        MealName = "Updated Pasta",
        MealCategory = "Pasta",
        MealCountry = "Italian",
        StrInstructions = "Boil pasta. Add more sauce.",
        Ingredients = new List<RecipeIngredientDto>
        {
            new() { Name = "Pasta", Amount = 200, Unit = "g" },
            new() { Name = "Tomato sauce", Amount = 2, Unit = "jar" }
        }
    };

    // ---------- GetUsersRecipes ----------

    [Test]
    public async Task GetUsersRecipes_CallsRepositoryOnce_WithUserId()
    {
        // Arrange
        _mockRepository
            .Setup(r => r.GetUsersRecipes(5))
            .ReturnsAsync(new List<UserRecipe>());

        // Act
        await _service.GetUsersRecipes(5);

        // Assert
        _mockRepository.Verify(r => r.GetUsersRecipes(5), Times.Once);
    }

    [Test]
    public async Task GetUsersRecipes_ReturnsRecipesFromRepository()
    {
        // Arrange
        var expected = new List<UserRecipe> { BuildRecipe(5, 1), BuildRecipe(5, 2) };

        _mockRepository
            .Setup(r => r.GetUsersRecipes(5))
            .ReturnsAsync(expected);

        // Act
        var result = await _service.GetUsersRecipes(5);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public async Task GetUsersRecipes_ReturnsEmptyList_WhenUserHasNoRecipes()
    {
        // Arrange
        _mockRepository
            .Setup(r => r.GetUsersRecipes(5))
            .ReturnsAsync(new List<UserRecipe>());

        // Act
        var result = await _service.GetUsersRecipes(5);

        // Assert
        Assert.That(result, Is.Empty);
    }

    // ---------- GetUsersSingleRecipe ----------

    [Test]
    public async Task GetUsersSingleRecipe_CallsRepositoryOnce_WithUserIdAndIdMeal()
    {
        // Arrange
        _mockRepository
            .Setup(r => r.GetUsersSingleRecipe(5, 10))
            .ReturnsAsync(BuildRecipe(5, 10));

        // Act
        await _service.GetUsersSingleRecipe(5, 10);

        // Assert
        _mockRepository.Verify(r => r.GetUsersSingleRecipe(5, 10), Times.Once);
    }

    [Test]
    public async Task GetUsersSingleRecipe_ReturnsRecipeFromRepository()
    {
        // Arrange
        var expected = BuildRecipe(5, 10);

        _mockRepository
            .Setup(r => r.GetUsersSingleRecipe(5, 10))
            .ReturnsAsync(expected);

        // Act
        var result = await _service.GetUsersSingleRecipe(5, 10);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public async Task GetUsersSingleRecipe_ReturnsNull_WhenRepositoryReturnsNull()
    {
        // Arrange
        _mockRepository
            .Setup(r => r.GetUsersSingleRecipe(5, 10))
            .ReturnsAsync((UserRecipe?)null);

        // Act
        var result = await _service.GetUsersSingleRecipe(5, 10);

        // Assert
        Assert.That(result, Is.Null);
    }

    // ---------- DeleteUsersRecipe ----------

    [Test]
    public async Task DeleteUsersRecipe_CallsRepositoryOnce_WithUserIdAndIdMeal()
    {
        // Arrange
        _mockRepository
            .Setup(r => r.DeleteUsersRecipe(5, 10))
            .ReturnsAsync(BuildRecipe(5, 10));

        // Act
        await _service.DeleteUsersRecipe(5, 10);

        // Assert
        _mockRepository.Verify(r => r.DeleteUsersRecipe(5, 10), Times.Once);
    }

    [Test]
    public async Task DeleteUsersRecipe_ReturnsDeletedRecipeFromRepository()
    {
        // Arrange
        var expected = BuildRecipe(5, 10);

        _mockRepository
            .Setup(r => r.DeleteUsersRecipe(5, 10))
            .ReturnsAsync(expected);

        // Act
        var result = await _service.DeleteUsersRecipe(5, 10);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public async Task DeleteUsersRecipe_ReturnsNull_WhenRepositoryReturnsNull()
    {
        // Arrange
        _mockRepository
            .Setup(r => r.DeleteUsersRecipe(5, 10))
            .ReturnsAsync((UserRecipe?)null);

        // Act
        var result = await _service.DeleteUsersRecipe(5, 10);

        // Assert
        Assert.That(result, Is.Null);
    }

    // ---------- UpdateRecipe ----------

    [Test]
    public async Task UpdateRecipe_CallsRepositoryOnce_WithUserIdIdMealAndRequest()
    {
        // Arrange
        var request = BuildRequest();

        _mockRepository
            .Setup(r => r.UpdateRecipe(5, 10, request))
            .ReturnsAsync(BuildRecipe(5, 10));

        // Act
        await _service.UpdateRecipe(5, 10, request);

        // Assert
        _mockRepository.Verify(r => r.UpdateRecipe(5, 10, request), Times.Once);
    }

    [Test]
    public async Task UpdateRecipe_ReturnsUpdatedRecipeFromRepository()
    {
        // Arrange
        var request = BuildRequest();
        var expected = BuildRecipe(5, 10);

        _mockRepository
            .Setup(r => r.UpdateRecipe(5, 10, request))
            .ReturnsAsync(expected);

        // Act
        var result = await _service.UpdateRecipe(5, 10, request);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public async Task UpdateRecipe_ReturnsNull_WhenRepositoryReturnsNull()
    {
        // Arrange
        var request = BuildRequest();

        _mockRepository
            .Setup(r => r.UpdateRecipe(5, 10, request))
            .ReturnsAsync((UserRecipe?)null);

        // Act
        var result = await _service.UpdateRecipe(5, 10, request);

        // Assert
        Assert.That(result, Is.Null);
    }
}