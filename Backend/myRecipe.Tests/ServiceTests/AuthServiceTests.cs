using Moq;
using NUnit.Framework;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Mvc;

public class AuthServiceTests
{
    private Mock<IAuthRepository> _mockAuthRepository;
    private Mock<IPasswordHelper> _mockPasswordHelper;
    private Mock<IConfiguration> _mockConfiguration;

    private AuthService _authService;

    private const string JwtSecret = "test-secret-key-that-is-super-duper-long-and-valid";

    [SetUp]
    public void Setup()
    {
        _mockAuthRepository = new Mock<IAuthRepository>();
        _mockPasswordHelper = new Mock<IPasswordHelper>();
        _mockConfiguration = new Mock<IConfiguration>();

        _mockConfiguration
            .Setup(config => config["JWT:Secret"])
            .Returns(JwtSecret);

        _authService = new AuthService(
            _mockAuthRepository.Object,
            _mockConfiguration.Object,
            _mockPasswordHelper.Object
        );
    }


    [Test]
    public async Task Login_CallsRepositoryOnce()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "test@example.com",
            Password = "password123"
        };

        var user = new User
        {
            UserID = 1,
            Email = request.Email,
            Name = "Test User",
            Password = "hashed-password"
        };

        _mockAuthRepository
            .Setup(repo => repo.GetUser(request.Email))
            .ReturnsAsync(user);

        _mockPasswordHelper
            .Setup(helper => helper.VerifyPassword(
                user,
                user.Password,
                request.Password))
            .Returns(true);

        // Act
        await _authService.Login(request);

        // Assert
        _mockAuthRepository.Verify(
            repo => repo.GetUser(request.Email), 
            Times.Once);
    }

    [Test]
    public async Task Login_ReturnsLoginResponse_WhenCredentialsAreValid()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "test@example.com",
            Password = "password123"
        };

        var user = new User
        {
            UserID = 1,
            Email = request.Email,
            Name = "Test User",
            Password = "hashed-password"
        };

        _mockAuthRepository
            .Setup(repo => repo.GetUser(request.Email))
            .ReturnsAsync(user);

        _mockPasswordHelper
            .Setup(helper => helper.VerifyPassword(
                user,
                user.Password,
                request.Password))
            .Returns(true);

        // Act
        var result = await _authService.Login(request);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.TokenType, Is.EqualTo("bearer"));
        Assert.That(result.BearerToken, Is.Not.Empty);

        Assert.That(result.User.UserId, Is.EqualTo(user.UserID));
        Assert.That(result.User.Email, Is.EqualTo(user.Email));
        Assert.That(result.User.Name, Is.EqualTo(user.Name));
    }

    [Test]
    public void Login_ThrowsUnauthorizedAccessException_WhenUserDoesNotExist()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "unknown@example.com",
            Password = "password123"
        };

        _mockAuthRepository
            .Setup(repo => repo.GetUser(request.Email))
            .ReturnsAsync((User?)null);

        // Assert
        Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () => await _authService.Login(request)
        );
    }

    [Test]
    public void Login_ThrowsUnauthorizedAccessException_WhenPasswordIsIncorrect()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "test@example.com",
            Password = "wrongPassword"
        };

        var user = new User
        {
            UserID = 1,
            Email = request.Email,
            Name = "Test User",
            Password = "hashed-password"
        };

        _mockAuthRepository
            .Setup(repo => repo.GetUser(request.Email))
            .ReturnsAsync(user);

        _mockPasswordHelper
            .Setup(helper => helper.VerifyPassword(
                user,
                user.Password,
                request.Password))
            .Returns(false);

        // Act & Assert
        Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () => await _authService.Login(request)
        );
    }

    [Test]
    public async Task Login_GeneratesValidJwtToken_WhenCredentialsAreValid()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "test@example.com",
            Password = "password123"
        };

        var user = new User
        {
            UserID = 1,
            Email = request.Email,
            Name = "Test User",
            Password = "hashed-password"
        };

        _mockAuthRepository
            .Setup(repo => repo.GetUser(request.Email))
            .ReturnsAsync(user);

        _mockPasswordHelper
            .Setup(helper => helper.VerifyPassword(
                user,
                user.Password,
                request.Password))
            .Returns(true);

        // Act
        var result = await _authService.Login(request);

        // Assert
        var handler = new JwtSecurityTokenHandler();
        var token = handler.ReadJwtToken(result.BearerToken);

        Assert.That(token, Is.Not.Null);
        Assert.That(token.Claims.First(claim => claim.Type == "sub").Value,
            Is.EqualTo(user.UserID.ToString()));

        Assert.That(token.ValidTo, Is.GreaterThan(DateTime.UtcNow));
        Assert.That(token.Header.Alg, Is.EqualTo("HS256"));
    }

    [Test]
    public async Task Register_CallsRepositoryOnce()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Name = "Ross",
            Email = "ross@example.com",
            Password = "password123"
        };

        var user = new User
        {
            Name = request.Name,
            Email = request.Email
        };

        // Act
        await _authService.Register(request);

        // Assert
        _mockAuthRepository.Verify(
            repo => repo.RegisterUser(request), 
            Times.Once);
    }

    [Test]
    public async Task Register_ReturnsRegisterResponse_WhenCredentialsAreValid()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Name = "Nathan",
            Email = "nathan@example.com",
            Password = "password123"
        };

        var user = new RegisterResponse
        {
            Name = "Nathan",
            Email = "nathan@example.com",
        };

        _mockAuthRepository
            .Setup(repo => repo.RegisterUser(request))
            .ReturnsAsync(user);

        // Act
        var result = await _authService.Register(request);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Name, Is.EqualTo(user.Name));
        Assert.That(result.Email, Is.EqualTo(user.Email));
    }

  [Test]
    public async Task Register_WhenUserAlreadyExistsInDatabase()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Name = "Craig",
            Email = "craig@kpmg.com",
            Password = "password123"
        };

        var existingUser = new User
        {
            Name = "Craig",
            Email = "craig@kpmg.com"
        };

        _mockAuthRepository
            .Setup(repo => repo.GetUser(request.Email))
            .ReturnsAsync(existingUser);

        // Assert
        Assert.ThrowsAsync<InvalidDataException>(
            async () => await _authService.Register(request));

        _mockAuthRepository.Verify(
            repo => repo.GetUser(request.Email),
            Times.Once);

        _mockAuthRepository.Verify(
            repo => repo.RegisterUser(It.IsAny<RegisterRequest>()),
            Times.Never);
    }

    [Test]
    public async Task Register_WhenUsersEmailIsMissing()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Name = "Craig",
            Email = "",
            Password = "password123"
        };

        _mockAuthRepository
            .Setup(repo => repo.RegisterUser(request))
            .ThrowsAsync(new InvalidDataException("Missing Fields"));

        // Assert
        Assert.ThrowsAsync<InvalidDataException>(
            async () => await _authService.Register(request));

        _mockAuthRepository.Verify(
            repo => repo.GetUser(It.IsAny<string>()),
            Times.Never);
    }

      [Test]
    public async Task Register_WhenUsersNameIsMissing()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Name = "",
            Email = "craig@kpmg.com",
            Password = ""
        };

        _mockAuthRepository
            .Setup(repo => repo.RegisterUser(request))
            .ThrowsAsync(new InvalidDataException("Missing Fields"));

        // Assert
        Assert.ThrowsAsync<InvalidDataException>(
            async () => await _authService.Register(request));
        
        _mockAuthRepository.Verify(
            repo => repo.GetUser(It.IsAny<string>()),
            Times.Never);
    }

      [Test]
    public async Task Register_WhenUsersPasswordIsMissing()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Name = "Craig",
            Email = "",
            Password = "password123"
        };

        _mockAuthRepository
            .Setup(repo => repo.RegisterUser(request))
            .ThrowsAsync(new InvalidDataException("Missing Fields"));

        // Assert
        Assert.ThrowsAsync<InvalidDataException>(
            async () => await _authService.Register(request));
        
        _mockAuthRepository.Verify(
            repo => repo.GetUser(It.IsAny<string>()),
            Times.Never);
    }
}