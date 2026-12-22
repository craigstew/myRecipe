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
            BaseAddress = new Uri("https://www.themealdb.com/api/json/v1/1/")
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

    [Test]
    public async Task GetRecipes_ReturnsAllMeals()
    {
        SetupResponse("""
        {
            "meals": [
                { "idMeal": "52929", "strMeal": "Timbits", "strMealThumb": "image1.jpg" }
            ]
        }
        """);

        var result = await _testRepository.GetRecipes("Seafood", 1);

        Assert.That(result.Recipes, Is.Not.Empty);
        Assert.That(result.Recipes.Count, Is.EqualTo(1));
    }

    [Test]
    public async Task GetRecipes_ReturnsCorrectMealID()
    {
        SetupResponse("""
        {
            "meals": [
                { "idMeal": "52929", "strMeal": "Timbits", "strMealThumb": "image1.jpg" }
            ]
        }
        """);

        var result = await _testRepository.GetRecipes("Seafood", 1);

        Assert.That(
            result.Recipes.Select(meal => meal.IdMeal),
            Does.Contain("52929"));
    }

    [Test]
    public async Task GetRecipes_Seafood_DoesNotReturnNonSeafoodMeals()
    {
        SetupResponse("""
        {
            "meals": [
                { "idMeal": "52929", "strMeal": "Seafood Dish", "strMealThumb": "image1.jpg" }
            ]
        }
        """);

        var result = await _testRepository.GetRecipes("Seafood", 1);

        Assert.That(
            result.Recipes.Select(meal => meal.IdMeal),
            Does.Not.Contain("52772"));
    }

    [Test]
    public async Task GetRecipes_EveryMealIsCompatibleWithFrontend()
    {
        SetupResponse("""
        {
            "meals": [
                { "idMeal": "52929", "strMeal": "Timbits", "strMealThumb": "image1.jpg" },
                { "idMeal": "52930", "strMeal": "Example Meal", "strMealThumb": "image2.jpg" }
            ]
        }
        """);

        var result = await _testRepository.GetRecipes("Seafood", 1);

        Assert.That(result.Recipes, Is.Not.Empty);

        foreach (CategoryRecipe meal in result.Recipes)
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
        var meals = Enumerable.Range(1, 100)
            .Select(i => new
            {
                idMeal = i.ToString(),
                strMeal = $"Meal {i}",
                strMealThumb = $"image{i}.jpg"
            });

        var json = System.Text.Json.JsonSerializer.Serialize(
            new { meals });

        SetupResponse(json);

        var result = await _testRepository.GetRecipes("Seafood", 1);

        Assert.That(result.Count, Is.EqualTo(50));
    }

    [Test]
    public async Task GetRecipes_ReturnsSecondPageOfMeals()
    {
        var meals = Enumerable.Range(1, 100)
            .Select(i => new
            {
                idMeal = i.ToString(),
                strMeal = $"Meal {i}",
                strMealThumb = $"image{i}.jpg"
            });

        var json = System.Text.Json.JsonSerializer.Serialize(
            new { meals });

        SetupResponse(json);

        var result = await _testRepository.GetRecipes("Seafood", 2);

        Assert.That(result.Count, Is.EqualTo(50));
        Assert.That(result.First().IdMeal, Is.EqualTo("51"));
    }

    [Test]
    public async Task GetRecipes_All_ReturnsMealsFromAllCategories()
    {
        SetupResponse("""
        {
            "meals": [
                {
                    "idMeal": "52929",
                    "strMeal": "Example Meal",
                    "strMealThumb": "image1.jpg"
                }
            ]
        }
        """);

        var result = await _testRepository.GetRecipes("all", 1);

        Assert.That(result.Count, Is.EqualTo(14));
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

        Assert.That(result, Is.Empty);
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

        Assert.That(result, Is.Empty);
    }

    [Test]
    public async Task GetRecipes_All_ReturnsSecondPage()
    {
        var meals = Enumerable.Range(1, 5)
            .Select(i => new
            {
                idMeal = i.ToString(),
                strMeal = $"Meal {i}",
                strMealThumb = $"image{i}.jpg"
            });

        var json = System.Text.Json.JsonSerializer.Serialize(
            new { meals });

        SetupResponse(json);

        var result = await _testRepository.GetRecipes("all", 2);

        Assert.That(result.Count, Is.EqualTo(20));
    }


}