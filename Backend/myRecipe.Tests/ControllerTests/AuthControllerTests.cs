using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;

public class AuthControllerTests
{
    private Mock<IAuthService> _mockAuthService;
    private AuthController _controller;

    [SetUp]
    public void Setup()
    {
        _mockAuthService = new Mock<IAuthService>();
        _controller = new AuthController(_mockAuthService.Object);
    }

    [Test]
    public async Task Login_CallsServiceOnce()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "test@example.com",
            Password = "password123"
        };

        _mockAuthService
            .Setup(service => service.Login(request))
            .ReturnsAsync(new LoginResponse());

        // Act
        await _controller.Login(request);

        // Assert
        _mockAuthService.Verify(
            service => service.Login(request),
            Times.Once
        );
    }

    [Test]
    public async Task Login_ReturnsOkObjectResult_WithLoginResponse()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "test@example.com",
            Password = "Password123!"
        };

        var expectedResponse = new LoginResponse
        {
            TokenType = "bearer",
            BearerToken = "test-jwt-token",
            User = new UserResponse
            {
                UserId = 1,
                Email = "test@example.com",
                Name = "Test User"
            }
        };

        _mockAuthService
            .Setup(service => service.Login(request))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Login(request);

        // Assert
        Assert.That(result, Is.TypeOf<OkObjectResult>());

        var okResult = result as OkObjectResult;

        Assert.That(okResult?.Value, Is.EqualTo(expectedResponse));
    }

    [Test]
    public async Task Login_ReturnsUnauthorized_WhenCredentialsAreInvalid()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "test@example.com",
            Password = "WrongPassword123!"
        };

        _mockAuthService
            .Setup(service => service.Login(request))
            .ThrowsAsync(new UnauthorizedAccessException("Invalid Credentials"));

        // Act
        var result = await _controller.Login(request);

        // Assert
        Assert.That(result, Is.TypeOf<UnauthorizedObjectResult>());

        var unauthorizedResult = result as UnauthorizedObjectResult;

        Assert.That(unauthorizedResult?.Value, Is.Not.Null);

        var response = unauthorizedResult.Value;

        Assert.That(
            response.GetType().GetProperty("code")?.GetValue(response),
            Is.EqualTo("UNAUTHORISED")
        );

        Assert.That(
            response.GetType().GetProperty("message")?.GetValue(response),
            Is.EqualTo("Invalid Credentials")
        );
    }

    [Test]
    public async Task Login_ReturnsBadRequest_WhenRequestIsInvalid()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "invalid-email",
            Password = ""
        };

        _mockAuthService
            .Setup(service => service.Login(request))
            .ThrowsAsync(new InvalidDataException("Invalid login request"));

        // Act
        var result = await _controller.Login(request);

        // Assert
        Assert.That(result, Is.TypeOf<BadRequestObjectResult>());

        var badRequestResult = result as BadRequestObjectResult;

        Assert.That(badRequestResult?.Value, Is.Not.Null);

        var response = badRequestResult.Value;

        Assert.That(
            response.GetType().GetProperty("code")?.GetValue(response),
            Is.EqualTo("INVALID")
        );

        Assert.That(
            response.GetType().GetProperty("message")?.GetValue(response),
            Is.EqualTo("Invalid login request")
        );
    }

    [Test]
    public async Task RegisterUser_CallsServiceMethodOnce()
    {
        // Arrange
        RegisterRequest newUser = new RegisterRequest
        {
            Name = "John",
            Email = "john@kpmg.com",
            Password = "password"
        };

        // Act
        await _controller.Register(newUser);

        // Assert
        _mockAuthService.Verify(mock => mock.Register(newUser), Times.Exactly(1));

    }

    [Test]
    public async Task RegisterUser_OkResponse()
    {
        // Arrange
        RegisterRequest newUser = new RegisterRequest
        {
            Name = "michael",
            Email = "michael@kpmg.com",
            Password = "password"
        };

        _mockAuthService.Setup(mock => mock.Register(newUser))
            .ReturnsAsync(new RegisterResponse
            {
                Name = newUser.Name,
                Email = newUser.Email
            });
            
        // Act
        var createdUser = await _controller.Register(newUser);

        // Assert
        Assert.That(createdUser, Is.TypeOf<OkObjectResult>());

        var okResult = (OkObjectResult)createdUser;
        var userDetails = (RegisterResponse)okResult.Value!;

        Assert.That(userDetails.Name, Is.EqualTo("michael"));
        Assert.That(userDetails.Email, Is.EqualTo("michael@kpmg.com"));

    }

    [Test]
    public async Task RegisterUser_AlreadyExistsInDatabase()
    {
        // Arrange
        RegisterRequest newUser = new RegisterRequest
        {
            Name = "Craig",
            Email = "craig@kpmg.com",
            Password = "password123"
        };

        _mockAuthService.Setup(mock => mock.Register(newUser))
            .ThrowsAsync(new InvalidDataException("Account Already Exists"));

        // Act
        var createdUser = await _controller.Register(newUser);

        // Assert
        Assert.That(createdUser, Is.TypeOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task RegisterUser_MissingField()
    {
        // Arrange
        RegisterRequest newUser = new RegisterRequest
        {
            Name = "",
            Email = "craig@kpmg.com",
            Password = "password123"
        };

        _mockAuthService.Setup(mock => mock.Register(newUser))
            .ThrowsAsync(new InvalidDataException("Missing Fields"));

        // Act
        var createdUser = await _controller.Register(newUser);

        // Assert
        Assert.That(createdUser, Is.TypeOf<BadRequestObjectResult>());
    }
}
