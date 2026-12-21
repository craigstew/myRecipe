using Moq;
using NUnit.Framework;

public class RecipeServiceTests
{
    private Mock<IRecipeRepository> _mockRepository;
    private RecipeService _recipeService;

    [SetUp]
    public void Setup()
    {
        _mockRepository = new Mock<IRecipeRepository>();
        _recipeService = new RecipeService(_mockRepository.Object);
    }

    [Test]
    public async Task GetRecipeById_CallsRepositoryOnce_WithCorrectId()
    {
        int inputId = 52764;
        _mockRepository
            .Setup(repo => repo.GetRecipeById(inputId))
            .ReturnsAsync((Recipe?)null);

        await _recipeService.GetRecipeById(inputId);

        _mockRepository.Verify(
            repo => repo.GetRecipeById(inputId),
            Times.Once
        );
    }

    [Test]
    public async Task GetRecipeById_ReturnsRecipes_WhenRepositoryFindsMatch()
    {
        int inputId = 52764;
        var expectedRecipe =
            new Recipe
            {
                IdMeal = "52764",
                StrMeal = "Garides Saganaki",
                StrCategory = "Seafood",
                StrArea = "Greek"
            };

        _mockRepository
            .Setup(repo => repo.GetRecipeById(inputId))
            .ReturnsAsync(expectedRecipe);

        var result = await _recipeService.GetRecipeById(inputId);

        Assert.That(result, Is.Not.Null);
        Assert.That(result, Is.SameAs(expectedRecipe));
    }

    [Test]
    public async Task GetRecipeById_ReturnsNull_WhenRepositoryReturnsEmpty()
    {
        int inputId = 99999999;


        _mockRepository
            .Setup(repo => repo.GetRecipeById(inputId))
            .ReturnsAsync((Recipe?)null);

        var result = await _recipeService.GetRecipeById(inputId);

        Assert.That(result, Is.Null);
    }
}
