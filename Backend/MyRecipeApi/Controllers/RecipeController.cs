using Microsoft.AspNetCore.Mvc;

public interface IRecipeController
{
    Task<IActionResult> GetSeafoodById(int id);
}

[ApiController]
[Route("api")]
public class RecipeController : ControllerBase, IRecipeController
{
    private readonly IRecipeService _recipeService;

    public RecipeController(IRecipeService recipeService)
    {
        _recipeService = recipeService;
    }

    [HttpGet("recipes/{id}")]
    public async Task<IActionResult> GetSeafoodById(int id)
    {
        var seafoodMealById = await _recipeService.GetSeafoodRecipeById(id);

        // Add check so that an empty list or non-existent id returns a NotFoundReult
        if (seafoodMealById == null || seafoodMealById.Count == 0)
    {
        return NotFound();
    }
    
        return Ok(seafoodMealById);
    }
    
}