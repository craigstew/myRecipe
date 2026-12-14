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

    [Test]
    public async Task GetSeafoodRecipeById_ReturnsOkObjectResult_WithValidId()
    {
    int inputId = 52764;

    List<Recipe>? expectedServiceReturn = new List<Recipe>()
    {
        new Recipe
        {
            IdMeal = "52764",
            StrMeal = "Garides Saganaki",
            StrCategory = "Seafood",
            StrArea = "Greek",
            StrInstructions = "Place the prawns in a pot and add enough water to cover. Boil for 5 minutes. Drain, reserving the liquid, and set aside.\r\nHeat 2 tablespoons of oil in a saucepan. Add the onion; cook and stir until soft. Mix in the parsley, wine, tomatoes, garlic and remaining olive oil. Simmer, stirring occasionally, for about 30 minutes, or until the sauce is thickened.\r\nWhile the sauce is simmering, the prawns should become cool enough to handle. First remove the legs by pinching them, and then pull off the shells, leaving the head and tail on.\r\nWhen the sauce has thickened, stir in the prawns. Bring to a simmer again if the sauce has cooled with the prawns, and cook for about 5 minutes. Add the feta and remove from the heat. Let stand until the cheese starts to melt. Serve warm with slices of crusty bread.\r\nThough completely untraditional, you can add a few tablespoons of stock or passata to this recipe to make a delicious pasta sauce. Toss with pasta after adding the feta, and serve.",
            StrMealThumb = "https://themealdb.com",
            StrTags = "Seafood,Shellfish",
            StrYoutube = "https://youtube.com",
            StrIngredient1 = "Raw king prawns",
            StrIngredient2 = "Olive oil",
            StrIngredient3 = "Chopped onion",
            StrIngredient4 = "Freshly chopped parsley",
            StrIngredient5 = "White wine",
            StrIngredient6 = "Chopped tomatoes",
            StrIngredient7 = "Minced garlic",
            StrIngredient8 = "Cubed Feta cheese",
            StrMeasure1 = "500g",
            StrMeasure2 = "3 tablespoons",
            StrMeasure3 = "1",
            StrMeasure4 = "pinch",
            StrMeasure5 = "250ml",
            StrMeasure6 = "1 (400g) tin",
            StrMeasure7 = "1/2 teaspoon",
            StrMeasure8 = "1 (200g) pack"
        }
    };

    _mockService.Setup(
        mock => mock.GetSeafoodRecipeById(inputId)
    ).ReturnsAsync(expectedServiceReturn);

    var result = await _recipeController.GetSeafoodById(inputId);

    Assert.That(result, Is.TypeOf<OkObjectResult>());
    
    var okResult = result as OkObjectResult;
    Assert.That(okResult?.Value, Is.EqualTo(expectedServiceReturn));
}

}