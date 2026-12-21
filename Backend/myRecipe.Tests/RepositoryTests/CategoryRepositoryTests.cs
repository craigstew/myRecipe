[Explicit("These tests call the real MealDB API")] //Explicit to prevent these tests running alongside full test suite and needlessly calling external API // 
[Category("RealAPI")] //Category so they can be called manually instead// 

public class CategoryRepositoryTests
{
    private CategoryRecipeRepository _testrepository;

    [SetUp]
    public void SetUp()
    {   
        HttpClient httpClient = new HttpClient { BaseAddress = new Uri("https://www.themealdb.com/api/json/v1/1/")};
        _testrepository = new CategoryRecipeRepository(httpClient);
    }

    [Test]
    public async Task GetRecipes_ReturnsAllMeals_ContactRealAPI()
    {
        List<CategoryRecipe> result = await _testrepository.GetRecipes("all", 1);

        Assert.That(result, Is.Not.Empty); //Repository always returns list, even empty list so cant use Not.Null// 
    }

    [Test]
    public async Task GetRecipes_KnownMealID_ContactRealAPI()
    {
        List<CategoryRecipe> result = await _testrepository.GetRecipes("all", 1);

        Assert.That(result.Select(mealcheck => mealcheck.IdMeal), Does.Contain("52929")); //52929 is Timbits on MealDb, a dessert dish//
    }

    [Test]
    public async Task GetSeafoodRecipes_NonSeafoodMeal_FilteredOut_ContactRealAPI()
    {
        List<CategoryRecipe> result = await _testrepository.GetRecipes("Seafood", 1);

        Assert.That(result.Select(mealcheck => mealcheck.IdMeal), Does.Not.Contain("52772")); //52772 is Teriyaki Chicken Casserole on MealDb hence should not be filtered by GetSeafoodRecipes//
    }

    [Test]
    public async Task GetRecipes_EveryMealIsCompatibleWithFrontend_Check_ContactRealAPI() //CAREFUL, this will call API a lot of times//
    {
        List<CategoryRecipe> result = await _testrepository.GetRecipes("all", 1);

        foreach(CategoryRecipe meal in result)
        {
            Assert.That(meal.IdMeal, Is.Not.Null);
            Assert.That(meal.StrMeal, Is.Not.Null);
            Assert.That(meal.StrMealThumb, Is.Not.Null);
        }
    }
}