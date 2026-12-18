using Moq;
using NUnit.Framework;

public class FavouriteServiceTests
{
    private Mock<IFavouriteRepository> _mockRepository;
    private FavouriteService _service;

    [SetUp]
    public void Setup()
    {
        _mockRepository = new Mock<IFavouriteRepository>();
        _service = new FavouriteService(_mockRepository.Object);
    }

    [Test]
    public async Task AddFavourite_CallsFavouriteExistsOnce()
    {
        // Arrange
        var userId = 1;
        var recipeId = "52772";

        _mockRepository
            .Setup(repository => repository.FavouriteExists(userId, recipeId))
            .ReturnsAsync(false);

        // Act
        await _service.AddFavourite(userId, recipeId);

        // Assert
        _mockRepository.Verify(
            repository => repository.FavouriteExists(userId, recipeId),
            Times.Once);
    }

    [Test]
    public async Task AddFavourite_ReturnsFalse_WhenFavouriteAlreadyExists()
    {
        // Arrange
        var userId = 1;
        var recipeId = "52772";

        _mockRepository
            .Setup(repository => repository.FavouriteExists(userId, recipeId))
            .ReturnsAsync(true);

        // Act
        var result = await _service.AddFavourite(userId, recipeId);

        // Assert
        Assert.That(result, Is.False);
    }

    [Test]
    public async Task AddFavourite_CallsRepository_WhenFavouriteDoesNotExist()
    {
        // Arrange
        var userId = 1;
        var recipeId = "52772";

        _mockRepository
            .Setup(repository => repository.FavouriteExists(userId, recipeId))
            .ReturnsAsync(false);

        // Act
        await _service.AddFavourite(userId, recipeId);

        // Assert
        _mockRepository.Verify(
            repository => repository.AddFavourite(
                It.Is<UserFavourite>(f =>
                    f.UserId == userId &&
                    f.IdMeal == recipeId)),
            Times.Once);
    }

    [Test]
    public async Task AddFavourite_DoesNotCallAddFavourite_WhenFavouriteAlreadyExists()
    {
        // Arrange
        var userId = 1;
        var recipeId = "52772";

        _mockRepository
            .Setup(repository => repository.FavouriteExists(userId, recipeId))
            .ReturnsAsync(true);

        // Act
        await _service.AddFavourite(userId, recipeId);

        // Assert
        _mockRepository.Verify(
            repository => repository.AddFavourite(
                It.IsAny<UserFavourite>()),
            Times.Never);
    }

    [Test]
    public async Task AddFavourite_ReturnsTrue_WhenFavouriteIsAdded()
    {
        // Arrange
        var userId = 1;
        var recipeId = "52772";

        _mockRepository
            .Setup(repository => repository.FavouriteExists(userId, recipeId))
            .ReturnsAsync(false);

        // Act
        var result = await _service.AddFavourite(userId, recipeId);

        // Assert
        Assert.That(result, Is.True);
    }

    [Test]
    public async Task DeleteFavourite_CallsGetFavouriteOnce()
    {
        // Arrange
        var userId = 1;
        var recipeId = "52772";

        var favourite = new UserFavourite
        {
            UserId = userId,
            IdMeal = recipeId
        };

        _mockRepository
            .Setup(repository => repository.GetFavourite(userId, recipeId))
            .ReturnsAsync(favourite);

        // Act
        await _service.DeleteFavourite(userId, recipeId);

        // Assert
        _mockRepository.Verify(
            repository => repository.GetFavourite(userId, recipeId),
            Times.Once);
    }

    [Test]
    public async Task DeleteFavourite_ReturnsFalse_WhenFavouriteDoesNotExist()
    {
        // Arrange
        var userId = 1;
        var recipeId = "52772";

        _mockRepository
            .Setup(repository => repository.GetFavourite(userId, recipeId))
            .ReturnsAsync((UserFavourite?)null);

        // Act
        var result = await _service.DeleteFavourite(userId, recipeId);

        // Assert
        Assert.That(result, Is.False);
    }

    [Test]
    public async Task DeleteFavourite_CallsRepository_WhenFavouriteExists()
    {
        // Arrange
        var userId = 1;
        var recipeId = "52772";

        var favourite = new UserFavourite
        {
            UserId = userId,
            IdMeal = recipeId
        };

        _mockRepository
            .Setup(repository => repository.GetFavourite(userId, recipeId))
            .ReturnsAsync(favourite);

        // Act
        await _service.DeleteFavourite(userId, recipeId);

        // Assert
        _mockRepository.Verify(
            repository => repository.DeleteFavourite(favourite),
            Times.Once);
    }

    [Test]
    public async Task DeleteFavourite_DoesNotCallDeleteFavourite_WhenFavouriteDoesNotExist()
    {
        // Arrange
        var userId = 1;
        var recipeId = "52772";

        _mockRepository
            .Setup(repository => repository.GetFavourite(userId, recipeId))
            .ReturnsAsync((UserFavourite?)null);

        // Act
        await _service.DeleteFavourite(userId, recipeId);

        // Assert
        _mockRepository.Verify(
            repository => repository.DeleteFavourite(
                It.IsAny<UserFavourite>()),
            Times.Never);
    }

    [Test]
    public async Task DeleteFavourite_ReturnsTrue_WhenFavouriteIsDeleted()
    {
        // Arrange
        var userId = 1;
        var recipeId = "52772";

        var favourite = new UserFavourite
        {
            UserId = userId,
            IdMeal = recipeId
        };

        _mockRepository
            .Setup(repository => repository.GetFavourite(userId, recipeId))
            .ReturnsAsync(favourite);

        // Act
        var result = await _service.DeleteFavourite(userId, recipeId);

        // Assert
        Assert.That(result, Is.True);
    }

    [Test]
    public async Task GetFavourites_CallsRepositoryOnce()
    {
        // Arrange
        var userId = 1;

        _mockRepository
            .Setup(repository => repository.GetFavourites(userId))
            .ReturnsAsync(new List<FavouriteResponse>());

        // Act
        await _service.GetFavourites(userId);

        // Assert
        _mockRepository.Verify(
            repository => repository.GetFavourites(userId),
            Times.Once);
    }

    [Test]
    public async Task GetFavourites_ReturnsFavourites()
    {
        // Arrange
        var userId = 1;

        var favourites = new List<FavouriteResponse>
        {
            new FavouriteResponse
            {
                FavouriteId = 5,
                UserId = 1,
                IdMeal = "52772",
                CreationTimeStamp = DateTime.UtcNow
            },
            new FavouriteResponse
            {
                FavouriteId = 6,
                UserId = 1,
                IdMeal = "52813",
                CreationTimeStamp = DateTime.UtcNow
            }
        };

        _mockRepository
            .Setup(repository => repository.GetFavourites(userId))
            .ReturnsAsync(favourites);

        // Act
        var result = await _service.GetFavourites(userId);

        // Assert
        Assert.That(result, Is.EqualTo(favourites));
    }

    [Test]
    public async Task GetFavourites_ReturnsEmptyList_WhenNoFavouritesExist()
    {
        // Arrange
        var userId = 1;

        _mockRepository
            .Setup(repository => repository.GetFavourites(userId))
            .ReturnsAsync(new List<FavouriteResponse>());

        // Act
        var result = await _service.GetFavourites(userId);

        // Assert
        Assert.That(result, Is.Empty);
    }
}
