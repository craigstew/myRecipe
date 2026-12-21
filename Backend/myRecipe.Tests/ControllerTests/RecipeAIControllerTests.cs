using Microsoft.AspNetCore.Mvc;
using Moq;

public class RecipeAIControllerTests
{

    private Mock<IRecipeAIService> _mockService;
    private RecipeAIController _recipeAIController;

    [SetUp]
    public void Setup()
    {
        _mockService = new Mock<IRecipeAIService>();
        IRecipeAIService mockServiceObject = _mockService.Object;

        _recipeAIController = new RecipeAIController(mockServiceObject);
    }

    [Test]
    public async Task SuggestRecipes_CallsServiceMethodOnce()
    {
        // Arrange
        var ingredients = new List<string>{"chicken", "garlic", "pasta"};

        var request = new RecipeAIRequest {Ingredients = ingredients};

        var expectedResult = new RecipeAIResponse
        {
            Recipes = new List<string>
            {
                "Garlic Chicken",
                "Chicken Soup",
                "Chicken Stir Fry"
            },
            Message = "Here are three recipes you could try:",
            NeedsMoreIngredients = false,
            MatchingRecipes = new List<Recipe>()
        };

        _mockService.Setup(
            mock => mock.SuggestRecipes(ingredients)
        ).ReturnsAsync(expectedResult);

        // Act
        await _recipeAIController.SuggestRecipes(request);

        // Assert
        _mockService.Verify(mock => mock.SuggestRecipes(It.Is<List<string>>(
            x => x.SequenceEqual(ingredients))), 
            Times.Exactly(1));
    }

    [Test]
    public async Task SuggestRecipes_ReturnsBadRequest_WithEmptyListIngredients()
    {
        var request = new RecipeAIRequest
        {
            Ingredients = []
        };

        var result = await _recipeAIController.SuggestRecipes(request);

        Assert.That(result, Is.TypeOf<BadRequestObjectResult>());

        var badRequest = result as BadRequestObjectResult;
        Assert.That(badRequest?.Value, Is.EqualTo("Please provide some ingredients"));

        _mockService.Verify(
            mock => mock.SuggestRecipes(It.IsAny<List<string>>()),
            Times.Never
        );
    }

    [Test]
    public async Task SuggestRecipes_ReturnsBadRequest_WithNullIngredients()
    {
        var request = new RecipeAIRequest
        {
            Ingredients = null
        };

        var result = await _recipeAIController.SuggestRecipes(request);

        Assert.That(result, Is.TypeOf<BadRequestObjectResult>());

        var badRequest = result as BadRequestObjectResult;
        Assert.That(badRequest?.Value, Is.EqualTo("Please provide some ingredients"));

        _mockService.Verify(
            mock => mock.SuggestRecipes(It.IsAny<List<string>>()),
            Times.Never
        );
    }

    [Test]
    public async Task SuggestRecipes_ReturnsOkObjectResult_WithValidIngredients()
    {
        var ingredients = new List<string>{"chicken", "garlic", "pasta"};

        var request = new RecipeAIRequest {Ingredients = ingredients};

        var expectedResult = new RecipeAIResponse
        {
            Recipes = new List<string>
            {
                "Garlic Chicken",
                "Chicken Soup",
                "Chicken Stir Fry"
            },
            Message = "Here are three recipes you could try:",
            NeedsMoreIngredients = false,
            MatchingRecipes = new List<Recipe>()
        };

        _mockService.Setup(
            mock => mock.SuggestRecipes(ingredients)
        ).ReturnsAsync(expectedResult);
        
        var result = await _recipeAIController.SuggestRecipes(request);

        Assert.That(result, Is.TypeOf<OkObjectResult>());

        var okResult = result as OkObjectResult;
        Assert.That(okResult?.Value, Is.EqualTo(expectedResult));
    }

    [Test]
    public async Task SuggestRecipes_ReturnsBadRequest_WhenMoreThan10IngredientsProvided()
    {
        var request = new RecipeAIRequest
        {
            Ingredients = Enumerable.Range(1, 11)
                .Select(x => $"Ingredient{x}")
                .ToList()
        };

        var result = await _recipeAIController.SuggestRecipes(request);

        Assert.That(result, Is.TypeOf<BadRequestObjectResult>());

        var badRequest = result as BadRequestObjectResult;

        Assert.That(
            badRequest?.Value,
            Is.EqualTo("Please enter no more than 10 ingredients")
        );

        _mockService.Verify(
            mock => mock.SuggestRecipes(It.IsAny<List<string>>()),
            Times.Never
        );
    }

    [Test]
    public async Task SuggestRecipes_ReturnsBadGateway_WhenHttpRequestExceptionOccurs()
    {
        var ingredients = new List<string>{"chicken", "garlic", "pasta"};
        var request = new RecipeAIRequest {Ingredients = ingredients};

        _mockService.Setup(
            mock => mock.SuggestRecipes(ingredients)
        ).ThrowsAsync(new HttpRequestException());

        var result = await _recipeAIController.SuggestRecipes(request);

        Assert.That(result, Is.TypeOf<ObjectResult>());

        var objectResult = result as ObjectResult;
        Assert.That(objectResult?.StatusCode, Is.EqualTo(502));

        _mockService.Verify(
            mock => mock.SuggestRecipes(ingredients),
            Times.Once
        );
    }

    [Test]
    public async Task SuggestRecipes_ReturnsInternalServerError_WhenUnexpectedExceptionOccurs()
    {

        var ingredients = new List<string>{"chicken", "garlic", "pasta"};
        var request = new RecipeAIRequest {Ingredients = ingredients};

        _mockService.Setup(
            mock => mock.SuggestRecipes(ingredients)
        ).ThrowsAsync(new Exception("Unexpected error"));

        var result = await _recipeAIController.SuggestRecipes(request);

        Assert.That(result, Is.TypeOf<ObjectResult>());

        var objectResult = result as ObjectResult;
        Assert.That(objectResult?.StatusCode, Is.EqualTo(500));

        _mockService.Verify(
            mock => mock.SuggestRecipes(ingredients),
            Times.Once
        );
    }

}