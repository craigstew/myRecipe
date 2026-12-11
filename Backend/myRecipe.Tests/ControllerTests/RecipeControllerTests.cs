using Microsoft.AspNetCore.Mvc;
using Moq;

public class RecipeControllerTests
{

    private Mock<IRecipeService> _mockService;
    private RecipeController _recipeController;

    [SetUp]
    public void Setup()
    {
        _mockService = new Mock<IRecipeService>();
        IRecipeService mockServiceObject = _mockService.Object;

        _recipeController = new RecipeController(mockServiceObject);
    }

    [Test]
    public async Task GetSeafoodRecipeById_CallsServiceMethodOnce()
    {
        // Arrange
        int inputId = 2;

        // Act
        await _recipeController.GetSeafoodById(inputId);

        // Assert
        _mockService.Verify(mock => mock.GetSeafoodRecipeById(inputId), Times.Exactly(1));
    }

    [Test]
    public void GetSeafoodRecipeById_ReturnsNotFoundResult_WithInvalidId()
    {
        int inputId = 99999999;
        List<Recipe>? expectedServiceReturn = new List<Recipe>();

        _mockService.Setup(
            mock => mock.GetSeafoodRecipeById(inputId)
        ).ReturnsAsync(expectedServiceReturn);


        var result = _recipeController.GetSeafoodById(inputId);

        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }
}