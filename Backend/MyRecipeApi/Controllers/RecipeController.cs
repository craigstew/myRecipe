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
        var seafoodMeal = await _recipeService.GetSeafoodRecipeById(id);
        return seafoodMeal is null ? NotFound() : Ok(seafoodMeal);
    }
    
}