using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

public class CreateRecipeControllerTests
{
    private Mock<ICreateRecipeService> _mockService;
    private CreateRecipeController _controller;

    [SetUp]
    public void Setup()
    {
        _mockService = new Mock<ICreateRecipeService>();
        _controller = new CreateRecipeController(_mockService.Object);
    }

    private void SetUser(params Claim[] claims)
    {
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth"))
            }
        };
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
    public async Task CreateRecipe_CallsServiceOnce_WithBodyAndUserIdFromClaim()
    {
        var request = BuildRequest();
        SetUser(new Claim(ClaimTypes.NameIdentifier, "5"));

        await _controller.CreateRecipe(request);

        _mockService.Verify(s => s.CreateUserRecipe(request, 5), Times.Once);
    }

    [Test]
    public async Task CreateRecipe_ReturnsOkObjectResult_WithCreatedRecipe()
    {
        var request = BuildRequest();
        SetUser(new Claim(ClaimTypes.NameIdentifier, "5"));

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

        _mockService.Setup(s => s.CreateUserRecipe(request, 5)).ReturnsAsync(expected);

        var result = await _controller.CreateRecipe(request);

        Assert.That(result, Is.TypeOf<OkObjectResult>());
        Assert.That((result as OkObjectResult)?.Value, Is.EqualTo(expected));
    }

    [Test]
    public async Task CreateRecipe_UsesSubClaim_WhenNameIdentifierMissing()
    {
        var request = BuildRequest();
        SetUser(new Claim(JwtRegisteredClaimNames.Sub, "7"));

        await _controller.CreateRecipe(request);

        _mockService.Verify(s => s.CreateUserRecipe(request, 7), Times.Once);
    }

    [Test]
    public async Task CreateRecipe_ReturnsUnauthorized_WhenNoUserIdClaim()
    {
        SetUser();

        var result = await _controller.CreateRecipe(BuildRequest());

        Assert.That(result, Is.TypeOf<UnauthorizedResult>());
        _mockService.Verify(s => s.CreateUserRecipe(It.IsAny<CreateRecipeRequest>(), It.IsAny<int>()), Times.Never);
    }

    [Test]
    public async Task CreateRecipe_ReturnsUnauthorized_WhenUserIdClaimNotNumeric()
    {
        SetUser(new Claim(ClaimTypes.NameIdentifier, "not-a-number"));

        var result = await _controller.CreateRecipe(BuildRequest());

        Assert.That(result, Is.TypeOf<UnauthorizedResult>());
        _mockService.Verify(s => s.CreateUserRecipe(It.IsAny<CreateRecipeRequest>(), It.IsAny<int>()), Times.Never);
    }

    [Test]
    public void CreateRecipe_HasAuthorizeAttribute()
    {
        var method = typeof(CreateRecipeController).GetMethod(nameof(CreateRecipeController.CreateRecipe));

        Assert.That(method?.GetCustomAttributes(typeof(AuthorizeAttribute), true), Is.Not.Empty);
    }

    [Test]
    public async Task CreateRecipe_Returns500_WhenServiceReturnsNull()
    {
        // Arrange
        var request = BuildRequest();
        SetUser(new Claim(ClaimTypes.NameIdentifier, "5"));

        _mockService
            .Setup(s => s.CreateUserRecipe(request, 5))
            .ReturnsAsync((CreateRecipeResponse?)null);

        // Act
        var result = await _controller.CreateRecipe(request);

        // Assert
        Assert.That(result, Is.TypeOf<ObjectResult>());

        var objectResult = result as ObjectResult;
        Assert.That(objectResult?.StatusCode, Is.EqualTo(500));
    }


}