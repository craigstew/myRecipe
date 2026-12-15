using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using myRecipeApi.Models;

public class CategoryRecipeControllerTests
{
    private Mock<ICategoryRecipeService> _mockService;
    private CategoryRecipeController _controller;

    [SetUp]
    public void Setup()
    {
        _mockService = new Mock<ICategoryRecipeService>();
        _controller = new CategoryRecipeController(_mockService.Object);
    }

    [Test]
    public async Task GetAllSeafood_CallsServiceOnce()
    {
        // Act
        await _controller.GetAllSeafood();

        // Assert
        _mockService.Verify(service => service.GetSeafoodRecipes(), Times.Once);
    }

    [Test]
    public async Task GetAllSeafood_ReturnsOkObjectResult_WithRecipes()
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

        _mockService
            .Setup(service => service.GetSeafoodRecipes())
            .ReturnsAsync(expectedRecipes);

        // Act
        var result = await _controller.GetAllSeafood();

        // Assert
        Assert.That(result, Is.TypeOf<OkObjectResult>());

        var okResult = result as OkObjectResult;
        Assert.That(okResult?.Value, Is.EqualTo(expectedRecipes));
    }

    [Test]
    public async Task GetAllSeafood_ReturnsOkObjectResult_WhenListIsEmpty()
    {
        // Arrange
        var emptyList = new List<CategoryRecipe>();

        _mockService
            .Setup(service => service.GetSeafoodRecipes())
            .ReturnsAsync(emptyList);

        // Act
        var result = await _controller.GetAllSeafood();

        // Assert
        Assert.That(result, Is.TypeOf<OkObjectResult>());

        var okResult = result as OkObjectResult;
        Assert.That(okResult?.Value, Is.Empty);
    }
}
