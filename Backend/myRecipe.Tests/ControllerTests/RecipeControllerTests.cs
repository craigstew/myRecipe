using Moq;

public class RecipeControllerTests
{
    [Test]
    public async Task GetSeafoodRecipeById_CallsServiceMethodOnce()
    {
        // Arrange
        Mock<IRecipeService> mockService = new Mock<IRecipeService>();
        IRecipeService mockServiceObject = mockService.Object;

        RecipeController recipeController = new RecipeController(mockServiceObject);

        int inputId = 2;

        // Act
        await recipeController.GetSeafoodById(inputId);

        // Assert
        mockService.Verify(mock => mock.GetSeafoodRecipeById(inputId), Times.Exactly(1));
    }
}