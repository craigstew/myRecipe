using Moq;
using NUnit.Framework;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;

[TestFixture]
public class RecipeAIServiceTests
{
    private Mock<IRecipeService> _mockRecipeService = new();
    private Mock<IConfiguration> _mockConfiguration = new();

    private RecipeAIService _recipeAIService;
    private HttpClient _httpClient;

    [SetUp]
    public void Setup()
    {
        _mockRecipeService = new Mock<IRecipeService>();
        _mockConfiguration = new Mock<IConfiguration>();

        _mockConfiguration.Setup(x => x["Nvidia:ApiKey"])
            .Returns("test-api-key");

        _mockConfiguration.Setup(x => x["Nvidia:BaseUrl"])
            .Returns("https://test-nvidia-api.com");

        _mockConfiguration.Setup(x => x["Nvidia:Model"])
            .Returns("test-model");

        _httpClient = new HttpClient(
            new FakeHttpMessageHandler(
                _ => new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("{}")
                }));

        _recipeAIService = new RecipeAIService(
            _httpClient,
            _mockConfiguration.Object,
            _mockRecipeService.Object
        );
    }

    [TearDown]
    public void TearDown()
    {
        _httpClient.Dispose();
    }

    private void SetHttpResponse(
        HttpStatusCode statusCode,
        string responseContent)
    {
        _httpClient.Dispose();

        _httpClient = new HttpClient(
            new FakeHttpMessageHandler(
                _ => new HttpResponseMessage(statusCode)
                {
                    Content = new StringContent(
                        responseContent,
                        Encoding.UTF8,
                        "application/json")
                }));

        _recipeAIService = new RecipeAIService(
            _httpClient,
            _mockConfiguration.Object,
            _mockRecipeService.Object
        );
    }

    private void SetupAvailableRecipes()
    {
        _mockRecipeService.Setup(
            x => x.GetRecipesByIngredients(
                It.IsAny<List<string>>())
        ).ReturnsAsync(new List<Recipe>
        {
            new Recipe
            {
                IdMeal = "52772",
                StrMeal = "Garlic Chicken",
                StrIngredient1 = " Chicken ",
                StrIngredient2 = " Garlic ",
                StrIngredient3 = ""
            },
            new Recipe
            {
                IdMeal = "52802",
                StrMeal = "Chicken Soup",
                StrIngredient1 = "Chicken",
                StrIngredient2 = "Water"
            }
        });
    }

    private string CreateNvidiaResponse(string content)
    {
        return JsonSerializer.Serialize(new
        {
            choices = new[]
            {
                new
                {
                    message = new
                    {
                        content = content
                    }
                }
            }
        });
    }


    [Test]
    public void Constructor_CreatesService_WithValidConfiguration()
    {
        // Act
        var service = new RecipeAIService(
            _httpClient,
            _mockConfiguration.Object,
            _mockRecipeService.Object
        );

        // Assert
        Assert.That(service, Is.Not.Null);
    }

    [Test]
    public void Constructor_ThrowsException_WhenApiKeyIsMissing()
    {
        // Arrange
        _mockConfiguration.Setup(x => x["Nvidia:ApiKey"])
            .Returns((string?)null);

        // Assert
        var exception = Assert.Throws<InvalidOperationException>(() =>
            new RecipeAIService(
                _httpClient,
                _mockConfiguration.Object,
                _mockRecipeService.Object
            ));

        Assert.That(exception, Is.Not.Null);
        Assert.That(exception.Message, Is.EqualTo("NVIDIA API key missing."));
    }

    [Test]
    public void Constructor_ThrowsException_WhenBaseUrlIsMissing()
    {
        // Arrange
        _mockConfiguration.Setup(x => x["Nvidia:BaseUrl"])
            .Returns((string?)null);

        // Assert
        var exception = Assert.Throws<InvalidOperationException>(() =>
            new RecipeAIService(
                _httpClient,
                _mockConfiguration.Object,
                _mockRecipeService.Object
            ));

        Assert.That(exception, Is.Not.Null);
        Assert.That(exception.Message, Is.EqualTo("NVIDIA base URL missing."));
    }

    [Test]
    public void Constructor_ThrowsException_WhenModelIsMissing()
    {
        // Arrange
        _mockConfiguration.Setup(x => x["Nvidia:Model"])
            .Returns((string?)null);

        // Assert
        var exception = Assert.Throws<InvalidOperationException>(() =>
            new RecipeAIService(
                _httpClient,
                _mockConfiguration.Object,
                _mockRecipeService.Object
            ));

        Assert.That(exception, Is.Not.Null);
        Assert.That(exception.Message, Is.EqualTo("NVIDIA model missing."));
    }

    [Test]
    public async Task SuggestRecipes_ReturnsNeedsMoreIngredients_WhenIngredientsAreEmpty()
    {
        var ingredients = new List<string>();
        var result = await _recipeAIService.SuggestRecipes(ingredients);

        Assert.That(result.NeedsMoreIngredients, Is.True);

        Assert.That(
            result.Message,
            Is.EqualTo("Please enter a valid ingredient, such as chicken or rice")
        );

        _mockRecipeService.Verify(
            x => x.GetRecipesByIngredients(
                It.IsAny<List<string>>()),
            Times.Never
        );
    }

    [Test]
    public async Task SuggestRecipes_ReturnsNeedsMoreIngredients_WhenIngredientsContainOnlyWhitespace()
    {
        var ingredients = new List<string>
        {
            "",
            " "
        };

        var result = await _recipeAIService.SuggestRecipes(ingredients);

        Assert.That(result.NeedsMoreIngredients, Is.True);

        _mockRecipeService.Verify(
            x => x.GetRecipesByIngredients(
                It.IsAny<List<string>>()),
            Times.Never
        );
    }

    [Test]
    public async Task SuggestRecipes_RemovesDuplicates_AndNormalisesIngredients()
    {
        var ingredients = new List<string>
        {
            " Chicken ",
            "chicken",
            " GARLIC ",
            "Garlic"
        };

        _mockRecipeService.Setup(
            x => x.GetRecipesByIngredients(
                It.IsAny<List<string>>())
        ).ReturnsAsync(new List<Recipe>());

        await _recipeAIService.SuggestRecipes(ingredients);

        _mockRecipeService.Verify(
            x => x.GetRecipesByIngredients(
                It.Is<List<string>>(list =>
                    list.SequenceEqual(new[]{"chicken", "garlic"})
                    )
            ),
            Times.Once
        );
    }

    [Test]
    public async Task SuggestRecipes_ReturnsNeedsMoreIngredients_WhenNoRecipesAreFound()
    {
        var ingredients = new List<string> { "chicken" };

        _mockRecipeService.Setup(
            x => x.GetRecipesByIngredients(ingredients)
        ).ReturnsAsync(new List<Recipe>());

        var result = await _recipeAIService.SuggestRecipes(ingredients);

        Assert.That(result.NeedsMoreIngredients, Is.True);
        Assert.That(
            result.Message,
            Is.EqualTo("I couldn't find any recipes using those ingredients. Try entering some different ingredients.")
        );
    }

    [Test]
    public async Task SuggestRecipes_CallsRepositoryOnce_WithValidIngredients()
    {
        var ingredients = new List<string> { "chicken", "garlic" };

        SetupAvailableRecipes();
        SetHttpResponse(
            HttpStatusCode.OK,
            CreateNvidiaResponse(
                """
                {
                    "recipes": [],
                    "message": "More ingredients needed",
                    "needsMoreIngredients": true
                }
                """
            )
        );

        await _recipeAIService.SuggestRecipes(ingredients);

        _mockRecipeService.Verify(
            x => x.GetRecipesByIngredients(
                It.Is<List<string>>(list =>
                    list.SequenceEqual(ingredients))),
            Times.Once
        );
    }

    [Test]
    public void SuggestRecipes_ThrowsHttpRequestException_WhenApiReturnsBadRequest()
    {
        SetHttpResponse(
            HttpStatusCode.BadRequest,
            """{"error":"Bad request"}"""
        );

        var ingredients = new List<string> {"chicken"};

        _mockRecipeService.Setup(
            x => x.GetRecipesByIngredients(ingredients)
        ).ReturnsAsync(new List<Recipe>
        {
            new Recipe
            {
                IdMeal = "52772",
                StrMeal = "Garlic Chicken"
            }
        });

        Assert.ThrowsAsync<HttpRequestException>(
            async () => await _recipeAIService.SuggestRecipes(ingredients)
        );
    }

    [Test]
    public void SuggestRecipes_ThrowsException_WhenChoicesAreMissing()
    {
        SetHttpResponse(
            HttpStatusCode.OK,
            """{"id":"123"}"""
        );

        SetupAvailableRecipes();

        var exception = Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _recipeAIService.SuggestRecipes(
                new List<string> { "chicken" })
        );

        Assert.That(exception, Is.Not.Null);
        Assert.That(exception.Message, Is.EqualTo("NVIDIA returned no choices."));
    }

    [Test]
    public void SuggestRecipes_ThrowsException_WhenChoicesAreEmpty()
    {
        SetHttpResponse(
            HttpStatusCode.OK,
            """{"choices":[]}"""
        );

        SetupAvailableRecipes();

        Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _recipeAIService.SuggestRecipes(
                new List<string> { "chicken" })
        );
    }

    [Test]
    public async Task SuggestRecipes_ReturnsAIResponse_WhenMoreIngredientsAreNeeded()
    {
        var ingredients = new List<string> {"chicken","garlic"};

        SetupAvailableRecipes();
        SetHttpResponse(
            HttpStatusCode.OK,
            """
            {
                "choices": [
                    {
                        "message": {
                            "content": "{\"recipes\":[],\"message\":\"Please provide more ingredients.\",\"needsMoreIngredients\":true}"
                        }
                    }
                ]
            }
            """
        );

        var result = await _recipeAIService.SuggestRecipes(ingredients);

        Assert.That(result.NeedsMoreIngredients, Is.True);
        Assert.That(
            result.Message,
            Is.EqualTo("Please provide more ingredients.")
        );
        Assert.That(result.Recipes, Is.Empty);
    }

    [Test]
    public async Task SuggestRecipes_ReturnsOnlyMatchingRecipes()
    {
        var ingredients = new List<string>{"chicken", "garlic"};
        var availableRecipes = new List<Recipe>
        {
            new Recipe
            {
                IdMeal = "52772",
                StrMeal = "Garlic Chicken"
            },
            new Recipe
            {
                IdMeal = "52802",
                StrMeal = "Chicken Soup"
            },
            new Recipe
            {
                IdMeal = "52959",
                StrMeal = "Chicken Curry"
            }
        };

        _mockRecipeService.Setup(
            x => x.GetRecipesByIngredients(ingredients)
        ).ReturnsAsync(availableRecipes);

        SetHttpResponse(
            HttpStatusCode.OK,
            """
            {
                "choices": [
                    {
                        "message": {
                            "content": "{\"recipes\":[\"52772\",\"52959\",\"99999\"],\"message\":\"Here are your recipes.\",\"needsMoreIngredients\":false}"
                        }
                    }
                ]
            }
            """
        );

        var result = await _recipeAIService.SuggestRecipes(ingredients);

        Assert.That(result.NeedsMoreIngredients, Is.False);
        Assert.That(result.MatchingRecipes.Count, Is.EqualTo(2));
        Assert.That(
            result.MatchingRecipes.Select(x => x.IdMeal),
            Is.EquivalentTo(new[] { "52772", "52959" })
        );
    }

    [Test]
    public void SuggestRecipes_ThrowsException_WhenContentIsMissing()
    {
        SetupAvailableRecipes();

        SetHttpResponse(
            HttpStatusCode.OK,
            """
            {
                "choices": [
                    {
                        "message": {}
                    }
                ]
            }
            """
        );

        var exception = Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _recipeAIService.SuggestRecipes(
                new List<string> { "chicken" })
        );

        Assert.That(exception, Is.Not.Null);
        Assert.That(exception.Message, Is.EqualTo("NVIDIA response has no content field.")
        );
    }

    [TestCase("")]
    [TestCase("   ")]
    public void SuggestRecipes_ThrowsException_WhenContentIsEmpty(
        string content)
    {
        // Arrange
        SetupAvailableRecipes();

        SetHttpResponse(
            HttpStatusCode.OK,
            CreateNvidiaResponse(content)
        );

        // Act & Assert
        var exception = Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _recipeAIService.SuggestRecipes(
                new List<string> { "chicken" })
        );

        Assert.That(exception, Is.Not.Null);
        Assert.That(exception.Message, Is.EqualTo("NVIDIA returned empty content.")
        );
    }

    [Test]
    public void SuggestRecipes_ThrowsException_WhenContentIsNotAString()
    {
        SetupAvailableRecipes();

        SetHttpResponse(
            HttpStatusCode.OK,
            """
            {
                "choices": [
                    {
                        "message": {
                            "content": 123
                        }
                    }
                ]
            }
            """
        );

        var exception = Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _recipeAIService.SuggestRecipes(
                new List<string> { "chicken" })
        );

        Assert.That(exception, Is.Not.Null);
        Assert.That(exception.Message, Is.EqualTo("NVIDIA returned empty content.")
        );
    }

    [Test]
    public void SuggestRecipes_ThrowsException_WhenAIResponseIsInvalidJson()
    {
        SetupAvailableRecipes();
        SetHttpResponse(
            HttpStatusCode.OK,
            CreateNvidiaResponse("This is not valid JSON")
        );

        var exception = Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _recipeAIService.SuggestRecipes(
                new List<string> { "chicken" })
        );

        Assert.That(exception, Is.Not.Null);
        Assert.That(exception.Message, Is.EqualTo("The AI returned an invalid recipe response.")
        );
    }

    [Test]
    public async Task SuggestRecipes_ReturnsFallback_WhenAIResponseIsNull()
    {
        SetupAvailableRecipes();

        SetHttpResponse(
            HttpStatusCode.OK,
            CreateNvidiaResponse("null")
        );

        var result = await _recipeAIService.SuggestRecipes(new List<string> { "chicken" });

        Assert.That(
            result.Message,
            Is.EqualTo("Sorry, I couldn't generate recipe suggestions. Please try again.")
        );
    }

    [Test]
    public async Task SuggestRecipes_ReturnsFallback_WhenRecipesAreNull()
    {
        SetupAvailableRecipes();

        SetHttpResponse(
            HttpStatusCode.OK,
            CreateNvidiaResponse(
                """
                {
                    "recipes": null,
                    "message": "No recipes found",
                    "needsMoreIngredients": false
                }
                """
            )
        );

        var result = await _recipeAIService.SuggestRecipes( new List<string> { "chicken" });

        Assert.That(
            result.Message,
            Is.EqualTo("I couldn't find suitable recipe suggestions. Try adding some different ingredients.")
        );
    }

    [Test]
    public async Task SuggestRecipes_ReturnsEmptyMatchingRecipes_WhenAIReturnsNoIDs()
    {
        SetupAvailableRecipes();
        SetHttpResponse(
            HttpStatusCode.OK,
            CreateNvidiaResponse(
                """
                {
                    "recipes": [],
                    "message": "No matches",
                    "needsMoreIngredients": false
                }
                """
            )
        );

        var result = await _recipeAIService.SuggestRecipes(new List<string> { "chicken" });

        Assert.That(result.MatchingRecipes, Is.Empty);
    }

    [Test]
    public async Task SuggestRecipes_IgnoresEmptyRecipeIDs()
    {
        SetupAvailableRecipes();

        SetHttpResponse(
            HttpStatusCode.OK,
            CreateNvidiaResponse(
                """
                {
                    "recipes": ["52772", "", " "],
                    "message": "Suggestions",
                    "needsMoreIngredients": false
                }
                """
            )
        );

        var result = await _recipeAIService.SuggestRecipes(new List<string> { "chicken" });

        Assert.That(result.MatchingRecipes.Count, Is.EqualTo(1));
        Assert.That(result.MatchingRecipes[0].IdMeal, Is.EqualTo("52772"));
    }
   
}

public class FakeHttpMessageHandler : HttpMessageHandler
{
    private readonly Func<HttpRequestMessage, HttpResponseMessage> _response;

    public FakeHttpMessageHandler(
        Func<HttpRequestMessage, HttpResponseMessage> response)
    {
        _response = response;
    }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(_response(request));
    }
}
