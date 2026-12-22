using System.Net;
using System.Text;
using Moq;
using Moq.Protected;
using NUnit.Framework;

[TestFixture]
public class RecipeRepositoryTests
{
    private RecipeRepository _testRepository;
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

        _testRepository = new RecipeRepository(httpClient);
    }

    private HttpResponseMessage CreateResponse(string json)
    {
        return new HttpResponseMessage
        {
            StatusCode = HttpStatusCode.OK,
            Content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json")
        };
    }

    private void SetupResponses(params string[] jsonResponses)
    {
        var sequence = _mockHandler
            .Protected()
            .SetupSequence<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>());

        foreach (var json in jsonResponses)
        {
            sequence.ReturnsAsync(CreateResponse(json));
        }
    }

    [Test]
    public async Task GetRecipeById_ReturnsCorrectRecipe()
    {
        SetupResponses("""
        {
            "meals": [
                {
                    "idMeal": "52772",
                    "strMeal": "Teriyaki Chicken Casserole",
                    "strMealThumb": "image1.jpg"
                }
            ]
        }
        """);

        var result = await _testRepository.GetRecipeById(52772);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.IdMeal, Is.EqualTo("52772"));
        Assert.That(
            result.StrMeal,
            Is.EqualTo("Teriyaki Chicken Casserole"));
    }

    [Test]
    public async Task GetRecipeById_ReturnsNullWhenRecipeNotFound()
    {
        SetupResponses("""
        {
            "meals": null
        }
        """);

        var result = await _testRepository.GetRecipeById(99999);

        Assert.That(result, Is.Null);
    }
    
}