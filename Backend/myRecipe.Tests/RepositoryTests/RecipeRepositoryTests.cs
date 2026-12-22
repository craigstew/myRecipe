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

    [Test]
    public async Task GetRecipesByIngredients_ReturnsMatchingRecipes()
    {
        SetupResponses(
            // Chicken ingredient search
            """
            {
                "meals": [
                    { "idMeal": "52772" },
                    { "idMeal": "52773" }
                ]
            }
            """,

            // Full recipe details for 52772
            """
            {
                "meals": [
                    {
                        "idMeal": "52772",
                        "strMeal": "Teriyaki Chicken Casserole",
                        "strMealThumb": "image1.jpg"
                    }
                ]
            }
            """,

            // Full recipe details for 52773
            """
            {
                "meals": [
                    {
                        "idMeal": "52773",
                        "strMeal": "Chicken Curry",
                        "strMealThumb": "image2.jpg"
                    }
                ]
            }
            """
        );

        var result = await _testRepository.GetRecipesByIngredients(
            new List<string> { "Chicken" });

        Assert.That(result, Is.Not.Empty);
        Assert.That(result.Count, Is.EqualTo(2));

        Assert.That(
            result.Select(recipe => recipe.IdMeal),
            Does.Contain("52772"));

        Assert.That(
            result.Select(recipe => recipe.IdMeal),
            Does.Contain("52773"));
    }

    [Test]
    public async Task GetRecipesByIngredients_RanksRecipesByIngredientOverlap()
    {
        SetupResponses(
            // Chicken search
            """
            {
                "meals": [
                    { "idMeal": "52772" },
                    { "idMeal": "52773" }
                ]
            }
            """,

            // Rice search
            """
            {
                "meals": [
                    { "idMeal": "52772" },
                    { "idMeal": "52774" }
                ]
            }
            """,

            // Full details for 52772
            """
            {
                "meals": [
                    {
                        "idMeal": "52772",
                        "strMeal": "Chicken and Rice",
                        "strMealThumb": "image1.jpg"
                    }
                ]
            }
            """,

            // Full details for 52773
            """
            {
                "meals": [
                    {
                        "idMeal": "52773",
                        "strMeal": "Chicken Curry",
                        "strMealThumb": "image2.jpg"
                    }
                ]
            }
            """,

            // Full details for 52774
            """
            {
                "meals": [
                    {
                        "idMeal": "52774",
                        "strMeal": "Rice Dish",
                        "strMealThumb": "image3.jpg"
                    }
                ]
            }
            """
        );

        var result = await _testRepository.GetRecipesByIngredients(
            new List<string> { "Chicken", "Rice" });

        Assert.That(result, Has.Count.EqualTo(3));

        Assert.That(result[0].IdMeal, Is.EqualTo("52772"));
        Assert.That(result[0].StrMeal, Is.EqualTo("Chicken and Rice"));
    }
    [Test]
    public async Task GetRecipesByIngredients_ReturnsEmptyListWhenNoMatches()
    {
        SetupResponses("""
        {
            "meals": null
        }
        """);

        var result = await _testRepository.GetRecipesByIngredients(
            new List<string> { "Chicken" });

        Assert.That(result, Is.Empty);
    }

    [Test]
    public async Task GetRecipesByIngredients_ReturnsMaximumOf10Recipes()
    {
        var meals = string.Join(",",
            Enumerable.Range(1, 12)
                .Select(i => $$"""{"idMeal":"{{i}}"}"""));

        var filterResponse = $$"""
        {
            "meals": [{{meals}}]
        }
        """;

        var recipeResponses = Enumerable.Range(1, 10)
            .Select(i => $$"""
            {
                "meals": [
                    {
                        "idMeal": "{{i}}",
                        "strMeal": "Recipe {{i}}",
                        "strMealThumb": "image{{i}}.jpg"
                    }
                ]
            }
            """)
            .ToArray();

        SetupResponses(
            new[] { filterResponse }
                .Concat(recipeResponses)
                .ToArray());

        var result = await _testRepository.GetRecipesByIngredients(
            new List<string> { "Chicken" });

        Assert.That(result, Has.Count.EqualTo(10));
    }

    [Test]
    public async Task GetRecipeById_ReturnsNullWhenMealsListIsEmpty()
    {
        SetupResponses("""
        {
            "meals": []
        }
        """);

        var result = await _testRepository.GetRecipeById(99999);

        Assert.That(result, Is.Null);
    }
    
    [Test]
    public async Task GetRecipesByIngredients_SkipsMealsWithMissingIDs()
    {
        SetupResponses("""
        {
            "meals": [
                { "idMeal": null },
                { "idMeal": "" },
                { "idMeal": "52772" }
            ]
        }
        """,
        """
        {
            "meals": [
                {
                    "idMeal": "52772",
                    "strMeal": "Chicken Curry",
                    "strMealThumb": "image1.jpg"
                }
            ]
        }
        """);

        var result = await _testRepository.GetRecipesByIngredients(
            new List<string> { "Chicken" });

        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].IdMeal, Is.EqualTo("52772"));
    }

    [Test]
    public async Task GetRecipeById_ReturnsNullWhenResponseIsNull()
    {
        SetupResponses("null");

        var result = await _testRepository.GetRecipeById(99999);

        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task GetRecipesByIngredients_ReturnsEmptyListWhenNoIngredientsProvided()
    {
        var result = await _testRepository.GetRecipesByIngredients(
            new List<string>());

        Assert.That(result, Is.Empty);

        _mockHandler.Protected().Verify(
            "SendAsync",
            Times.Never(),
            ItExpr.IsAny<HttpRequestMessage>(),
            ItExpr.IsAny<CancellationToken>());
    }

    [Test]
    public async Task GetRecipesByIngredients_SkipsRecipesWhenLookupReturnsNull()
    {
        SetupResponses(
            // Ingredient filter returns a recipe ID
            """
            {
                "meals": [
                    { "idMeal": "52772" }
                ]
            }
            """,

            // Full recipe lookup returns no meals
            """
            {
                "meals": null
            }
            """
        );

        var result = await _testRepository.GetRecipesByIngredients(
            new List<string> { "Chicken" });

        Assert.That(result, Is.Empty);
    }

    [Test]
    public async Task GetRecipesByIngredients_SkipsWhenFilterResponseIsNull()
    {
        SetupResponses("null");

        var result = await _testRepository.GetRecipesByIngredients(
            new List<string> { "Chicken" });

        Assert.That(result, Is.Empty);
    }

    [Test]
    public async Task GetRecipesByIngredients_SkipsWhenLookupResponseIsNull()
    {
        SetupResponses(
            """
            {
                "meals": [
                    { "idMeal": "52772" }
                ]
            }
            """,

            "null"
        );

        var result = await _testRepository.GetRecipesByIngredients(
            new List<string> { "Chicken" });

        Assert.That(result, Is.Empty);
    }

    [Test]
    public async Task GetRecipesByIngredients_SkipsWhenLookupMealsIsEmpty()
    {
        SetupResponses(
            """
            {
                "meals": [
                    { "idMeal": "52772" }
                ]
            }
            """,

            """
            {
                "meals": []
            }
            """
        );

        var result = await _testRepository.GetRecipesByIngredients(
            new List<string> { "Chicken" });

        Assert.That(result, Is.Empty);
    }
}