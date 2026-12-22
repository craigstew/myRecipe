using System.Net;
using System.Text;
using System.Text.Json;
using Moq;
using Moq.Protected;
using NUnit.Framework;

[TestFixture]
public class CategoryRepositoryTests
{
    private CategoryRecipeRepository _testRepository;
    private Mock<HttpMessageHandler> _mockHandler;

    [SetUp]
    public void SetUp()
    {
        _mockHandler = new Mock<HttpMessageHandler>();

        var httpClient = new HttpClient(_mockHandler.Object)
        {
            BaseAddress = new Uri(
                "https://www.themealdb.com/api/json/v1/1/")
        };

        _testRepository = new CategoryRecipeRepository(httpClient);
    }

    private void SetupResponse(string json)
    {
        _mockHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(() => new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json")
            });
    }

    private string GenerateMealsJson(int count)
    {
        var meals = Enumerable.Range(1, count)
            .Select(i => new
            {
                idMeal = i.ToString(),
                strMeal = $"Meal {i}",
                strMealThumb = $"image{i}.jpg"
            });

        return JsonSerializer.Serialize(new { meals });
    }

    [Test]
    public async Task GetRecipes_ReturnsAllMeals()
    {
        SetupResponse(GenerateMealsJson(10));

        var result = await _testRepository.GetRecipes("Seafood", 1);

        Assert.That(result.Recipes, Has.Count.EqualTo(10));
    }

    [Test]
    public async Task GetRecipes_ReturnsCorrectMealID()
    {
        SetupResponse("""
        {
            "meals": [
                {
                    "idMeal": "52929",
                    "strMeal": "Timbits",
                    "strMealThumb": "image1.jpg"
                }
            ]
        }
        """);

        var result = await _testRepository.GetRecipes("Seafood", 1);

        Assert.That(
            result.Recipes.Select(meal => meal.IdMeal),
            Does.Contain("52929"));
    }

    [Test]
    public async Task GetRecipes_DoesNotReturnUnrequestedMeals()
    {
        SetupResponse("""
        {
            "meals": [
                {
                    "idMeal": "52929",
                    "strMeal": "Seafood Dish",
                    "strMealThumb": "image1.jpg"
                }
            ]
        }
        """);

        var result = await _testRepository.GetRecipes("Seafood", 1);

        Assert.That(result.Recipes, Has.Count.EqualTo(1));
        Assert.That(
            result.Recipes.Select(meal => meal.IdMeal),
            Does.Not.Contain("52772"));
    }

    [Test]
    public async Task GetRecipes_EveryMealIsCompatibleWithFrontend()
    {
        SetupResponse(GenerateMealsJson(5));

        var result = await _testRepository.GetRecipes("Seafood", 1);

        Assert.That(result.Recipes, Is.Not.Empty);

        foreach (var meal in result.Recipes)
        {
            Assert.Multiple(() =>
            {
                Assert.That(meal.IdMeal, Is.Not.Null.And.Not.Empty);
                Assert.That(meal.StrMeal, Is.Not.Null.And.Not.Empty);
                Assert.That(meal.StrMealThumb, Is.Not.Null.And.Not.Empty);
            });
        }
    }

    [Test]
    public async Task GetRecipes_ReturnsMaximumOf50Meals()
    {
        SetupResponse(GenerateMealsJson(100));

        var result = await _testRepository.GetRecipes("Seafood", 1);

        Assert.That(result.Recipes, Has.Count.EqualTo(50));
        Assert.That(result.TotalPages, Is.EqualTo(2));
    }

    [Test]
    public async Task GetRecipes_ReturnsSecondPageOfMeals()
    {
        SetupResponse(GenerateMealsJson(100));

        var result = await _testRepository.GetRecipes("Seafood", 2);

        Assert.That(result.Recipes, Has.Count.EqualTo(50));
        Assert.That(result.Recipes.First().IdMeal, Is.EqualTo("51"));
    }

    [Test]
    public async Task GetRecipes_ReturnsCorrectTotalPages()
    {
        SetupResponse(GenerateMealsJson(120));

        var result = await _testRepository.GetRecipes("Seafood", 1);

        Assert.That(result.TotalPages, Is.EqualTo(3));
    }

    [Test]
    public async Task GetRecipes_ReturnsOneTotalPageWhenLessThan50Meals()
    {
        SetupResponse(GenerateMealsJson(20));

        var result = await _testRepository.GetRecipes("Seafood", 1);

        Assert.That(result.TotalPages, Is.EqualTo(1));
    }

    [Test]
    public async Task GetRecipes_ReturnsEmptyListWhenMealsAreNull()
    {
        SetupResponse("""
        {
            "meals": null
        }
        """);

        var result = await _testRepository.GetRecipes("Seafood", 1);

        Assert.That(result.Recipes, Is.Empty);
        Assert.That(result.TotalPages, Is.EqualTo(0));
    }

    [Test]
    public async Task GetRecipes_ReturnsEmptyListWhenNoMealsExist()
    {
        SetupResponse("""
        {
            "meals": []
        }
        """);

        var result = await _testRepository.GetRecipes("Seafood", 1);

        Assert.That(result.Recipes, Is.Empty);
    }

    [Test]
    public async Task GetRecipes_ReturnsEmptyListWhenPageIsOutOfRange()
    {
        SetupResponse(GenerateMealsJson(10));

        var result = await _testRepository.GetRecipes("Seafood", 2);

        Assert.That(result.Recipes, Is.Empty);
    }

    [Test]
    public void GetRecipes_ThrowsExceptionWhenPageIsZero()
    {
        Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            async () => await _testRepository.GetRecipes("Seafood", 0));
    }

    [Test]
    public void GetRecipes_ThrowsExceptionWhenPageIsNegative()
    {
        Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            async () => await _testRepository.GetRecipes("Seafood", -1));
    }

    [Test]
    public async Task GetRecipes_RequestsCorrectCategory()
    {
        SetupResponse(GenerateMealsJson(1));

        await _testRepository.GetRecipes("Seafood", 1);

        _mockHandler
            .Protected()
            .Verify(
                "SendAsync",
                Times.Once(),
                ItExpr.Is<HttpRequestMessage>(
                    request => request.RequestUri!.ToString()
                        .Contains("c=Seafood")),
                ItExpr.IsAny<CancellationToken>());
    }

    [Test]
    public async Task GetRecipes_HandlesCategoryWithSpaces()
    {
        SetupResponse(GenerateMealsJson(1));

        await _testRepository.GetRecipes("Miscellaneous", 1);

        _mockHandler
            .Protected()
            .Verify(
                "SendAsync",
                Times.Once(),
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>());
    }
}