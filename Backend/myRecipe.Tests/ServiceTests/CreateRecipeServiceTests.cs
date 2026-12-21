using Moq;

public class CreateRecipeServiceTests
{
    private Mock<ICreateRecipeRepository> _mockRepository;
    private CreateRecipeService _service;

    [SetUp]
    public void Setup()
    {
        _mockRepository = new Mock<ICreateRecipeRepository>();
        _service = new CreateRecipeService(_mockRepository.Object);
    }

    private static CreateRecipeRequest BuildRequest() => new CreateRecipeRequest
    {
        MealName = "Test Pasta",
        MealCategory = "Pasta",
        MealCountry = "Italian",
        StrInstructions = "Boil pasta. Add sauce.",
        Ingredients = new List<string> { "Pasta", "Tomato sauce" },
        IngredientMeasurements = new List<string> { "200g", "1 jar" }
    };

    [Test]
    public async Task CreateUserRecipe_CallsRepositoryOnce_WithBodyAndUserId()
    {
        // Arrange
        var request = BuildRequest();

        _mockRepository
            .Setup(r => r.CreateUserRecipe(request, 5))
            .ReturnsAsync(new CreateRecipeResponse());

        // Act
        await _service.CreateUserRecipe(request, 5);

        // Assert
        _mockRepository.Verify(r => r.CreateUserRecipe(request, 5), Times.Once);
    }

    [Test]
    public async Task CreateUserRecipe_ReturnsCreatedRecipeFromRepository()
    {
        // Arrange
        var request = BuildRequest();
        var expected = new CreateRecipeResponse
        {
            IdMeal = "100001",
            UserID = 5,
            MealName = request.MealName,
            MealCategory = request.MealCategory,
            MealCountry = request.MealCountry,
            StrInstructions = request.StrInstructions,
            Ingredients = request.Ingredients,
            IngredientMeasurements = request.IngredientMeasurements
        };

        _mockRepository
            .Setup(r => r.CreateUserRecipe(request, 5))
            .ReturnsAsync(expected);

        // Act
        var result = await _service.CreateUserRecipe(request, 5);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public async Task CreateUserRecipe_ReturnsNull_WhenRepositoryReturnsNull()
    {
        // Arrange
        var request = BuildRequest();

        _mockRepository
            .Setup(r => r.CreateUserRecipe(request, 5))
            .ReturnsAsync((CreateRecipeResponse?)null);

        // Act
        var result = await _service.CreateUserRecipe(request, 5);

        // Assert
        Assert.That(result, Is.Null);
    }
}