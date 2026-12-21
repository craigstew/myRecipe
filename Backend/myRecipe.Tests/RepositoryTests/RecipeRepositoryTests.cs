[Explicit("These tests call the real MealDB API")] //Explicit to prevent these tests running alongside full test suite and needlessly calling external API // 
[Category("RealAPI")] //Category so they can be called manually instead// 

public class RecipeRepositoryTests
{
    private RecipeRepository _testrepository;

    [SetUp]
    public void SetUp()
    {   
        HttpClient httpClient = new HttpClient { BaseAddress = new Uri("https://www.themealdb.com/api/json/v1/1/")};
        _testrepository = new RecipeRepository(httpClient);
    }

    [Test]
    public async Task GetSeafoodRecipeByID_ReturnsStrMeal_IfItExists_ContactRealAPI()
    {
        Recipe? result = await _testrepository.GetSeafoodRecipeById(52772);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.IdMeal, Is.EqualTo("52772"));
        Assert.That(result.StrMeal, Is.EqualTo("Teriyaki Chicken Casserole"));
    }

    [Test]
    public async Task GetSeafoodRecipeByID_ReturnsNull_IfItDoesNotExist_ContactRealAPI()
    {
        Recipe? result = await _testrepository.GetSeafoodRecipeById(999999);

        Assert.That(result, Is.Null);
    }
}
