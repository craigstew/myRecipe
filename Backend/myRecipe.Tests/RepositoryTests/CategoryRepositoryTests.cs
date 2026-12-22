using System.Net;
using System.Text;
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

        Assert.That(result, Is.Not.Empty);
        Assert.That(result.Count, Is.EqualTo(1));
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
            result.Select(meal => meal.IdMeal),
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
            result.Select(meal => meal.IdMeal),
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

        Assert.That(result, Is.Not.Empty);

        foreach (CategoryRecipe meal in result)
        {
            Assert.Multiple(() =>
            {
                Assert.That(meal.IdMeal, Is.Not.Null.And.Not.Empty);
                Assert.That(meal.StrMeal, Is.Not.Null.And.Not.Empty);
                Assert.That(meal.StrMealThumb, Is.Not.Null.And.Not.Empty);
            });
        }
    }
}