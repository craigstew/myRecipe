using Moq;
using myRecipeApi.Models;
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
    public async Task GetSeafoodRecipeById_CallsRepositoryOnce_WithCorrectId()
    {
        int inputId = 52764;
        _mockRepository
            .Setup(repo => repo.GetSeafoodRecipeById(inputId))
            .ReturnsAsync((Recipe?)null);

        await _recipeService.GetSeafoodRecipeById(inputId);

        _mockRepository.Verify(
            repo => repo.GetSeafoodRecipeById(inputId),
            Times.Once
        );
    }

    [Test]
    public async Task GetSeafoodRecipeById_ReturnsRecipes_WhenRepositoryFindsMatch()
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
            .Setup(repo => repo.GetSeafoodRecipeById(inputId))
            .ReturnsAsync(expectedRecipe);

        var result = await _recipeService.GetSeafoodRecipeById(inputId);

        Assert.That(result, Is.Not.Null);
        Assert.That(result, Is.SameAs(expectedRecipe));
    }

    [Test]
    public async Task GetSeafoodRecipeById_ReturnsNull_WhenRepositoryReturnsEmpty()
    {
        int inputId = 99999999;


        _mockRepository
            .Setup(repo => repo.GetSeafoodRecipeById(inputId))
            .ReturnsAsync((Recipe?)null);

        var result = await _recipeService.GetSeafoodRecipeById(inputId);

        Assert.That(result, Is.Null);
    }
}
