using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Moq;
using NUnit.Framework;

public class CategoryRecipeControllerTests
{
    private Mock<ICategoryRecipeService> _mockService;
    private CategoryRecipeController _controller;

    [SetUp]
    public void Setup()
    {
        _mockService = new Mock<ICategoryRecipeService>();
        _mockService
            .Setup(service => service.GetRecipes(It.IsAny<string>(), It.IsAny<int>()))
            .ReturnsAsync(new CategoryRecipePage(new List<CategoryRecipe>(), 0));
        _controller = new CategoryRecipeController(_mockService.Object);
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
    }

    [Test]
    public async Task GetRecipes_CallsServiceOnce()
    {
        // Act
        await _controller.GetRecipes();

        // Assert
        _mockService.Verify(service => service.GetRecipes("all", 1), Times.Once);
    }

    [Test]
    public async Task GetRecipes_ReturnsOkObjectResult_WithRecipes()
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
            .Setup(service => service.GetRecipes("all", 1))
            .ReturnsAsync(new CategoryRecipePage(expectedRecipes, 3));

        // Act
        var result = await _controller.GetRecipes();

        // Assert
        Assert.That(result, Is.TypeOf<OkObjectResult>());

        var okResult = result as OkObjectResult;
        Assert.That(okResult?.Value, Is.EqualTo(expectedRecipes));
        Assert.That(_controller.Response.Headers["X-Total-Pages"], Is.EqualTo("3"));
    }

    [Test]
    public async Task GetRecipes_ReturnsOkObjectResult_WhenListIsEmpty()
    {
        // Arrange
        var emptyList = new List<CategoryRecipe>();

        _mockService
            .Setup(service => service.GetRecipes("all", 1))
            .ReturnsAsync(new CategoryRecipePage(emptyList, 0));

        // Act
        var result = await _controller.GetRecipes();

        // Assert
        Assert.That(result, Is.TypeOf<OkObjectResult>());

        var okResult = result as OkObjectResult;
        Assert.That(okResult?.Value, Is.Empty);
    }
}
