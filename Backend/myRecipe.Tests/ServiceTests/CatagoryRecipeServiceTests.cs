using Moq;
using NUnit.Framework;

public class CategoryRecipeServiceTests
{
    private Mock<ICategoryRecipeRepository> _mockRepository;
    private CategoryRecipeService _service;

    [SetUp]
    public void Setup()
    {
        _mockRepository = new Mock<ICategoryRecipeRepository>();
        _service = new CategoryRecipeService(_mockRepository.Object);
    }

    [Test]
    public async Task GetSeafoodRecipes_CallsRepositoryOnce()
    {
        // Act
        await _service.GetRecipes("all", 1);

        // Assert
        _mockRepository.Verify(repo => repo.GetRecipes("all", 1), Times.Once);
    }

    [Test]
    public async Task GetSeafoodRecipes_ReturnsRecipes_FromRepository()
    {
        // Arrange
        var expectedRecipes = new List<CategoryRecipe>
        {
            new CategoryRecipe
            {
                IdMeal = "52764",
                StrMeal = "Garides Saganaki",
                StrMealThumb = "https://www.themealdb.com/images/media/meals/wuvryu1468232995.jpg"
            }
        };

        _mockRepository
            .Setup(repo => repo.GetRecipes("all", 1))
            .ReturnsAsync(expectedRecipes);

        // Act
        var result = await _service.GetRecipes("all", 1);

        // Assert
        Assert.That(result, Is.EqualTo(expectedRecipes));
    }
}
