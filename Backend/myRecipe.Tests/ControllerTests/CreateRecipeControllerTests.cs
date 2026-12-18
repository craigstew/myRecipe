using Microsoft.AspNetCore.Mvc;
using Moq; 

public class CreateRecipeControllerTests
{
    private Mock<ICreateRecipeService> _mockService;
    private CreateRecipeController _controller; 
    private CreateRecipeRequest _request; 

    [SetUp]
    public void SetUp()
    {
        _mockService = new Mock<ICreateRecipeService>();
        _controller = new CreateRecipeController(_mockService.Object);
        _request = new CreateRecipeRequest
        {
            MealName = "This is a test recipe",
            Ingredients = new List<string> {"Pasta", "Salt", "Vinegar", "Sugar", "Maple Syrup", "Four-leaf clover"},
            IngredientMeasurements = new List<string> {"200g", "1 tsp", "1 tsp", "1 tbps", "2 tsps", "4"}
        };
    }

    private void LoginIDSetTo()
    {
        
    }
} //Jeff. Finish this. // 