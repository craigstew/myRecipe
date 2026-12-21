using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;

public class FavouriteControllerTests
{
    private Mock<IFavouriteService> _mockService;
    private FavouriteController _controller;

    [SetUp]
    public void Setup()
    {
        _mockService = new Mock<IFavouriteService>();
        _controller = new FavouriteController(_mockService.Object);
    }

    [Test]
    public async Task AddFavourite_CallsServiceOnce()
    {
        // Arrange
        var userId = 1;
        var recipeId = "52772";

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString())
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var user = new ClaimsPrincipal(identity);

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = user
            }
        };

        _mockService.Setup(
            service => service.AddFavourite(userId, recipeId))
            .ReturnsAsync(true);


        // Act
        var result = await _controller.AddFavourite(recipeId);

        // Assert
        _mockService.Verify(
            service => service.AddFavourite(userId, recipeId),
            Times.Once);
    }

    [Test]
    public async Task AddFavourite_ReturnsOkObjectResult_WhenFavouriteAdded()
    {
        // Arrange
        var userId = 1;
        var recipeId = "52772";

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString())
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var user = new ClaimsPrincipal(identity);

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = user
            }
        };

        _mockService.Setup(
            service => service.AddFavourite(userId, recipeId))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.AddFavourite(recipeId);

        // Assert
        Assert.That(result, Is.TypeOf<OkObjectResult>());

        var okResult = result as OkObjectResult;
        Assert.That(okResult?.Value, Is.EqualTo("Favourite added"));
    }

    [Test]
    public async Task AddFavourite_ReturnsConflict_WhenAlreadyFavourited()
    {
        // Arrange
        var userId = 1;
        var recipeId = "52772";

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString())
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var user = new ClaimsPrincipal(identity);

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = user
            }
        };

        _mockService.Setup(
            service => service.AddFavourite(userId, recipeId))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.AddFavourite(recipeId);

        // Assert
        Assert.That(result, Is.TypeOf<ConflictObjectResult>());

        var conflictResult = result as ConflictObjectResult;
        Assert.That(conflictResult?.Value, Is.EqualTo("Recipe has already been favourited"));
    }

    [Test]
    public async Task AddFavourite_ReturnsUnauthorized_WhenNoUserIdClaim()
    {
        // Arrange
        var recipeId = "52772";

        var identity = new ClaimsIdentity();
        var user = new ClaimsPrincipal(identity);

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = user
            }
        };

        // Act
        var result = await _controller.AddFavourite(recipeId);

        // Assert
        Assert.That(result, Is.TypeOf<UnauthorizedResult>());

        _mockService.Verify(
            service => service.AddFavourite(It.IsAny<int>(), It.IsAny<string>()),
            Times.Never);
    }

    [Test]
    public async Task AddFavourite_ReturnsUnauthorised_WhenUserIdIsInvalid()
    {
        // Arrange
        var recipeId = "52772";

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier,"invalid")
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var user = new ClaimsPrincipal(identity);

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = user
            }
        };

        // Act
        var result = await _controller.AddFavourite(recipeId);

        // Assert
        Assert.That(result, Is.TypeOf<UnauthorizedResult>());

        _mockService.Verify(
            service => service.AddFavourite(It.IsAny<int>(), It.IsAny<string>()),
            Times.Never);
    }

    [Test]
    public async Task DeleteFavourite_CallsServiceOnce()
    {
        // Arrange
        var userId = 1;
        var recipeId = "52772";

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString())
        };

        var identity = new ClaimsIdentity(claims, "TestAuth");
        var user = new ClaimsPrincipal(identity);

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = user
            }
        };

        _mockService.Setup(
            service => service.DeleteFavourite(userId, recipeId))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.DeleteFavourite(recipeId);

        // Assert
        _mockService.Verify(
            service => service.DeleteFavourite(userId, recipeId),
            Times.Once);
    }

    [Test]
    public async Task DeleteFavourite_ReturnsOkObjectResult_WhenFavouriteDeleted()
    {
        // Arrange
        var userId = 1;
        var recipeId = "52772";

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString())
        };

        var identity = new ClaimsIdentity(claims, "TestAuth");
        var user = new ClaimsPrincipal(identity);

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = user
            }
        };

        _mockService.Setup(
            service => service.DeleteFavourite(userId, recipeId))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.DeleteFavourite(recipeId);

        // Assert
        Assert.That(result, Is.TypeOf<OkObjectResult>());

        var okResult = result as OkObjectResult;
        Assert.That(okResult?.Value, Is.EqualTo("Favourite removed"));
    }

    [Test]
    public async Task DeleteFavourite_ReturnsConflict_WhenFavouriteDoesNotExist()
    {
        // Arrange
        var userId = 1;
        var recipeId = "52772";

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString())
        };

        var identity = new ClaimsIdentity(claims, "TestAuth");
        var user = new ClaimsPrincipal(identity);

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = user
            }
        };

        _mockService.Setup(
            service => service.DeleteFavourite(userId, recipeId))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.DeleteFavourite(recipeId);

        // Assert
        Assert.That(result, Is.TypeOf<ConflictObjectResult>());

        var conflictResult = result as ConflictObjectResult;
        Assert.That(conflictResult?.Value, Is.EqualTo("Favourite not found"));
    }

    [Test]
    public async Task DeleteFavourite_ReturnsUnauthorized_WhenNoUserIdClaim()
    {
        // Arrange
        var recipeId = "52772";

        var identity = new ClaimsIdentity();
        var user = new ClaimsPrincipal(identity);

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = user
            }
        };

        // Act
        var result = await _controller.DeleteFavourite(recipeId);

        // Assert
        Assert.That(result, Is.TypeOf<UnauthorizedResult>());

        _mockService.Verify(
            service => service.DeleteFavourite(It.IsAny<int>(), It.IsAny<string>()),
            Times.Never);
    }

    [Test]
    public async Task DeleteFavourite_ReturnsUnauthorized_WhenUserIdIsInvalid()
    {
        // Arrange
        var recipeId = "52772";

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, "invalid")
        };

        var identity = new ClaimsIdentity(claims, "TestAuth");
        var user = new ClaimsPrincipal(identity);

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = user
            }
        };

        // Act
        var result = await _controller.DeleteFavourite(recipeId);

        // Assert
        Assert.That(result, Is.TypeOf<UnauthorizedResult>());

        _mockService.Verify(
            service => service.DeleteFavourite(It.IsAny<int>(), It.IsAny<string>()),
            Times.Never);
    }

    [Test]
    public async Task GetFavourites_CallsServiceOnce()
    {
        // Arrange
        var userId = 1;

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString())
        };

        var identity = new ClaimsIdentity(claims, "TestAuth");

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(identity)
            }
        };

        _mockService.Setup(service => service.GetFavourites(userId))
            .ReturnsAsync(new List<FavouriteResponse>());

        // Act
        await _controller.GetFavourites(userId);

        // Assert
        _mockService.Verify(
            service => service.GetFavourites(userId),
            Times.Once);
    }

    [Test]
    public async Task GetFavourites_ReturnsOk_WhenFavouritesExist()
    {
        // Arrange
        var id = 1;

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, id.ToString())
        };

        var identity = new ClaimsIdentity(claims, "TestAuth");
        var user = new ClaimsPrincipal(identity);

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = user
            }
        };

        var favourites = new List<FavouriteResponse>
        {
            new FavouriteResponse
            {
                FavouriteId = 5,
                IdMeal = "52772"
            }
        };

        _mockService.Setup(
            service => service.GetFavourites(id))
            .ReturnsAsync(favourites);

        // Act
        var result = await _controller.GetFavourites(id);

        // Assert
        Assert.That(result, Is.TypeOf<OkObjectResult>());

        var okResult = result as OkObjectResult;
        Assert.That(okResult?.Value, Is.EqualTo(favourites));
    }

    [Test]
    public async Task GetFavourites_ReturnsEmptyList_WhenNoFavouritesExist()
    {
        // Arrange
        var userId = 1;

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString())
        };

        var identity = new ClaimsIdentity(claims, "TestAuth");

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(identity)
            }
        };

        _mockService.Setup(service => service.GetFavourites(userId))
            .ReturnsAsync(new List<FavouriteResponse>());

        // Act
        var result = await _controller.GetFavourites(userId);

        // Assert
        Assert.That(result, Is.TypeOf<OkObjectResult>());

        var okResult = result as OkObjectResult;

        Assert.That(okResult?.Value, Is.Empty);
    }

    [Test]
    public async Task GetFavourites_ReturnsUnauthorized_WhenNoUserIdClaim()
    {
        // Arrange
        var identity = new ClaimsIdentity();
        var user = new ClaimsPrincipal(identity);

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = user
            }
        };

        // Act
        var result = await _controller.GetFavourites(1);

        // Assert
        Assert.That(result, Is.TypeOf<UnauthorizedResult>());

        _mockService.Verify(
            service => service.GetFavourites(It.IsAny<int>()),
            Times.Never);
    }

    [Test]
    public async Task GetFavourites_ReturnsUnauthorized_WhenUserIdIsInvalid()
    {
        // Arrange
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, "invalid")
        };

        var identity = new ClaimsIdentity(claims, "TestAuth");

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(identity)
            }
        };

        // Act
        var result = await _controller.GetFavourites(1);

        // Assert
        Assert.That(result, Is.TypeOf<UnauthorizedResult>());

        _mockService.Verify(
            service => service.GetFavourites(It.IsAny<int>()),
            Times.Never);
    }

    [Test]
    public async Task GetFavourites_ReturnsForbidden_WhenRequestingAnotherUsersFavourites()
    {
        // Arrange
        var authenticatedUserId = 1;
        var requestedUserId = 2;

        var claims = new List<Claim>
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                authenticatedUserId.ToString())
        };

        var identity = new ClaimsIdentity(claims, "TestAuth");

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(identity)
            }
        };

        // Act
        var result = await _controller.GetFavourites(requestedUserId);

        // Assert
        Assert.That(result, Is.TypeOf<ForbidResult>());

        _mockService.Verify(
            service => service.GetFavourites(It.IsAny<int>()),
            Times.Never);
    }

}
