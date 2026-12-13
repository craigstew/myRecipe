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
    public async Task GetSeafoodRecipeById_CallsRepositoryOnce_WithCorrectId()
    {
        int inputId = 52764;
        _mockRepository
            .Setup(repo => repo.GetSeafoodRecipesById(inputId))
            .ReturnsAsync(new List<Recipe>());

        await _recipeService.GetSeafoodRecipeById(inputId);

        _mockRepository.Verify(
            repo => repo.GetSeafoodRecipesById(inputId), 
            Times.Once
        );
    }

    [Test]
    public async Task GetSeafoodRecipeById_ReturnsRecipes_WhenRepositoryFindsMatch()
    {
        int inputId = 52764;
        var expectedRecipes = new List<Recipe>
        {
            new Recipe
            {
                IdMeal = "52764",
                StrMeal = "Garides Saganaki",
                StrCategory = "Seafood",
                StrArea = "Greek"
            }
        };

        _mockRepository
            .Setup(repo => repo.GetSeafoodRecipesById(inputId))
            .ReturnsAsync(expectedRecipes);

        var result = await _recipeService.GetSeafoodRecipeById(inputId);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result, Is.EqualTo(expectedRecipes));
    }

    [Test]
    public async Task GetSeafoodRecipeById_ReturnsEmptyList_WhenRepositoryReturnsEmpty()
    {
        int inputId = 99999999;
        var emptyList = new List<Recipe>();

        _mockRepository
            .Setup(repo => repo.GetSeafoodRecipesById(inputId))
            .ReturnsAsync(emptyList);

        var result = await _recipeService.GetSeafoodRecipeById(inputId);

        Assert.That(result, Is.Empty);
    }
}
