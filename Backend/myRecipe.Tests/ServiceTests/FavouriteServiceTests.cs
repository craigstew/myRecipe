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
}
