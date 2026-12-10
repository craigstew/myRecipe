using Microsoft.AspNetCore.Mvc;

public interface ICategoryRecipeController
{
    Task<IActionResult> GetAllSeafood();
}

[ApiController]
[Route("api")]
public class CategoryRecipeController : ControllerBase, ICategoryRecipeController
{
    private readonly ICategoryRecipeService _categoryRecipeService;

    public CategoryRecipeController(ICategoryRecipeService categoryRecipeService)
    {
        _categoryRecipeService = categoryRecipeService;
    }

    [HttpGet("recipes")]
    public async Task<IActionResult> GetAllSeafood()
    {
        var allSeafoodMeals = await _categoryRecipeService.GetSeafoodRecipes();
        return Ok(allSeafoodMeals);
    }
    
}