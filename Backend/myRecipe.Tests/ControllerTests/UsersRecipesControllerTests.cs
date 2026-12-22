using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

public class UsersRecipesControllerTests
{
    private Mock<IUsersRecipesService> _mockService;
    private UsersRecipesController _controller;

    [SetUp]
    public void Setup()
    {
        _mockService = new Mock<IUsersRecipesService>();
        _controller = new UsersRecipesController(_mockService.Object);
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

    private static UserRecipe BuildRecipe(int userId, int IdMeal) => new UserRecipe
    {
        IdMeal = IdMeal,
        UserID = userId,
        MealName = "Test Pasta",
        MealCategory = "Pasta",
        MealCountry = "Italian",
        StrInstructions = "Boil pasta. Add sauce.",
        Ingredients = new List<UserRecipeIngredient>
        {
            new() { UserRecipeId = IdMeal, SortOrder = 0, Name = "Pasta", Amount = 200, Unit = "g" },
            new() { UserRecipeId = IdMeal, SortOrder = 1, Name = "Tomato sauce", Amount = 1, Unit = "jar" }
        }
    };

    private static CreateRecipeRequest BuildRequest() => new CreateRecipeRequest
    {
        MealName = "Updated Pasta",
        MealCategory = "Pasta",
        MealCountry = "Italian",
        StrInstructions = "Boil pasta. Add more sauce.",
        Ingredients = new List<RecipeIngredientDto>
        {
            new() { Name = "Pasta", Amount = 200, Unit = "g" },
            new() { Name = "Tomato sauce", Amount = 2, Unit = "jar" }
        }
    };

    // ---------- Authorize attribute ----------

    [TestCase(nameof(UsersRecipesController.GetUsersRecipes))]
    [TestCase(nameof(UsersRecipesController.GetUsersSingleRecipe))]
    [TestCase(nameof(UsersRecipesController.DeleteUsersRecipe))]
    [TestCase(nameof(UsersRecipesController.UpdateUsersRecipe))]
    public void Endpoint_HasAuthorizeAttribute(string methodName)
    {
        var method = typeof(UsersRecipesController).GetMethod(methodName);

        Assert.That(method?.GetCustomAttributes(typeof(AuthorizeAttribute), true), Is.Not.Empty);
    }

    // ---------- GetUsersRecipes ----------

    [Test]
    public async Task GetUsersRecipes_ReturnsOk_WithUsersRecipes()
    {
        // Arrange
        SetUser(new Claim(ClaimTypes.NameIdentifier, "5"));
        var expected = new List<UserRecipe> { BuildRecipe(5, 1), BuildRecipe(5, 2) };

        _mockService
            .Setup(s => s.GetUsersRecipes(5))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.GetUsersRecipes(5);

        // Assert
        Assert.That(result, Is.TypeOf<OkObjectResult>());
        var okResult = result as OkObjectResult;
        Assert.That(okResult?.Value, Is.EqualTo(expected));
    }

    [Test]
    public async Task GetUsersRecipes_UsesSubClaim_WhenNameIdentifierMissing()
    {
        // Arrange
        SetUser(new Claim(JwtRegisteredClaimNames.Sub, "7"));

        _mockService
            .Setup(s => s.GetUsersRecipes(7))
            .ReturnsAsync(new List<UserRecipe>());

        // Act
        var result = await _controller.GetUsersRecipes(7);

        // Assert
        Assert.That(result, Is.TypeOf<OkObjectResult>());
        _mockService.Verify(s => s.GetUsersRecipes(7), Times.Once);
    }

    [Test]
    public async Task GetUsersRecipes_ReturnsUnauthorized_WhenNoUserIdClaim()
    {
        // Arrange
        SetUser();

        // Act
        var result = await _controller.GetUsersRecipes(5);

        // Assert
        Assert.That(result, Is.TypeOf<UnauthorizedResult>());
        _mockService.Verify(s => s.GetUsersRecipes(It.IsAny<int>()), Times.Never);
    }

    [Test]
    public async Task GetUsersRecipes_ReturnsUnauthorized_WhenUserIdClaimNotNumeric()
    {
        // Arrange
        SetUser(new Claim(ClaimTypes.NameIdentifier, "not-a-number"));

        // Act
        var result = await _controller.GetUsersRecipes(5);

        // Assert
        Assert.That(result, Is.TypeOf<UnauthorizedResult>());
        _mockService.Verify(s => s.GetUsersRecipes(It.IsAny<int>()), Times.Never);
    }

    [Test]
    public async Task GetUsersRecipes_ReturnsForbid_WhenUserIdDoesNotMatchLoggedInUser()
    {
        // Arrange
        SetUser(new Claim(ClaimTypes.NameIdentifier, "5"));

        // Act
        var result = await _controller.GetUsersRecipes(99);

        // Assert
        Assert.That(result, Is.TypeOf<ForbidResult>());
        _mockService.Verify(s => s.GetUsersRecipes(It.IsAny<int>()), Times.Never);
    }

    // ---------- GetUsersSingleRecipe ----------

    [Test]
    public async Task GetUsersSingleRecipe_ReturnsOk_WithRecipe()
    {
        // Arrange
        SetUser(new Claim(ClaimTypes.NameIdentifier, "5"));
        var expected = BuildRecipe(5, 10);

        _mockService
            .Setup(s => s.GetUsersSingleRecipe(5, 10))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.GetUsersSingleRecipe(5, 10);

        // Assert
        Assert.That(result, Is.TypeOf<OkObjectResult>());
        var okResult = result as OkObjectResult;
        Assert.That(okResult?.Value, Is.EqualTo(expected));
    }

    [Test]
    public async Task GetUsersSingleRecipe_ReturnsNotFound_WhenServiceReturnsNull()
    {
        // Arrange
        SetUser(new Claim(ClaimTypes.NameIdentifier, "5"));

        _mockService
            .Setup(s => s.GetUsersSingleRecipe(5, 10))
            .ReturnsAsync((UserRecipe?)null);

        // Act
        var result = await _controller.GetUsersSingleRecipe(5, 10);

        // Assert
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    [Test]
    public async Task GetUsersSingleRecipe_ReturnsUnauthorized_WhenNoUserIdClaim()
    {
        // Arrange
        SetUser();

        // Act
        var result = await _controller.GetUsersSingleRecipe(5, 10);

        // Assert
        Assert.That(result, Is.TypeOf<UnauthorizedResult>());
        _mockService.Verify(s => s.GetUsersSingleRecipe(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
    }

    [Test]
    public async Task GetUsersSingleRecipe_ReturnsForbid_WhenUserIdDoesNotMatchLoggedInUser()
    {
        // Arrange
        SetUser(new Claim(ClaimTypes.NameIdentifier, "5"));

        // Act
        var result = await _controller.GetUsersSingleRecipe(99, 10);

        // Assert
        Assert.That(result, Is.TypeOf<ForbidResult>());
        _mockService.Verify(s => s.GetUsersSingleRecipe(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
    }

    // ---------- DeleteUsersRecipe ----------

    [Test]
    public async Task DeleteUsersRecipe_ReturnsOk_WithDeletedRecipe()
    {
        // Arrange
        SetUser(new Claim(ClaimTypes.NameIdentifier, "5"));
        var deleted = BuildRecipe(5, 10);

        _mockService
            .Setup(s => s.DeleteUsersRecipe(5, 10))
            .ReturnsAsync(deleted);

        // Act
        var result = await _controller.DeleteUsersRecipe(5, 10);

        // Assert
        Assert.That(result, Is.TypeOf<OkObjectResult>());
        var okResult = result as OkObjectResult;
        Assert.That(okResult?.Value, Is.EqualTo(deleted));
    }

    [Test]
    public async Task DeleteUsersRecipe_ReturnsNotFound_WhenServiceReturnsNull()
    {
        // Arrange
        SetUser(new Claim(ClaimTypes.NameIdentifier, "5"));

        _mockService
            .Setup(s => s.DeleteUsersRecipe(5, 10))
            .ReturnsAsync((UserRecipe?)null);

        // Act
        var result = await _controller.DeleteUsersRecipe(5, 10);

        // Assert
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    [Test]
    public async Task DeleteUsersRecipe_ReturnsUnauthorized_WhenNoUserIdClaim()
    {
        // Arrange
        SetUser();

        // Act
        var result = await _controller.DeleteUsersRecipe(5, 10);

        // Assert
        Assert.That(result, Is.TypeOf<UnauthorizedResult>());
        _mockService.Verify(s => s.DeleteUsersRecipe(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
    }

    [Test]
    public async Task DeleteUsersRecipe_ReturnsForbid_WhenUserIdDoesNotMatchLoggedInUser()
    {
        // Arrange
        SetUser(new Claim(ClaimTypes.NameIdentifier, "5"));

        // Act
        var result = await _controller.DeleteUsersRecipe(99, 10);

        // Assert
        Assert.That(result, Is.TypeOf<ForbidResult>());
        _mockService.Verify(s => s.DeleteUsersRecipe(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
    }

    // ---------- UpdateUsersRecipe ----------

    [Test]
    public async Task UpdateUsersRecipe_ReturnsOk_WithUpdatedRecipe()
    {
        // Arrange
        SetUser(new Claim(ClaimTypes.NameIdentifier, "5"));
        var request = BuildRequest();
        var updated = BuildRecipe(5, 10);

        _mockService
            .Setup(s => s.UpdateRecipe(5, 10, request))
            .ReturnsAsync(updated);

        // Act
        var result = await _controller.UpdateUsersRecipe(5, 10, request);

        // Assert
        Assert.That(result, Is.TypeOf<OkObjectResult>());
        var okResult = result as OkObjectResult;
        Assert.That(okResult?.Value, Is.EqualTo(updated));
        _mockService.Verify(s => s.UpdateRecipe(5, 10, request), Times.Once);
    }

    [Test]
    public async Task UpdateUsersRecipe_ReturnsNotFound_WhenServiceReturnsNull()
    {
        // Arrange
        SetUser(new Claim(ClaimTypes.NameIdentifier, "5"));
        var request = BuildRequest();

        _mockService
            .Setup(s => s.UpdateRecipe(5, 10, request))
            .ReturnsAsync((UserRecipe?)null);

        // Act
        var result = await _controller.UpdateUsersRecipe(5, 10, request);

        // Assert
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    [Test]
    public async Task UpdateUsersRecipe_ReturnsUnauthorized_WhenNoUserIdClaim()
    {
        // Arrange
        SetUser();

        // Act
        var result = await _controller.UpdateUsersRecipe(5, 10, BuildRequest());

        // Assert
        Assert.That(result, Is.TypeOf<UnauthorizedResult>());
        _mockService.Verify(s => s.UpdateRecipe(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CreateRecipeRequest>()), Times.Never);
    }

    [Test]
    public async Task UpdateUsersRecipe_ReturnsForbid_WhenUserIdDoesNotMatchLoggedInUser()
    {
        // Arrange
        SetUser(new Claim(ClaimTypes.NameIdentifier, "5"));

        // Act
        var result = await _controller.UpdateUsersRecipe(99, 10, BuildRequest());

        // Assert
        Assert.That(result, Is.TypeOf<ForbidResult>());
        _mockService.Verify(s => s.UpdateRecipe(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CreateRecipeRequest>()), Times.Never);
    }
}