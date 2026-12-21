using Microsoft.AspNetCore.Mvc;

public interface IRecipeController
{
    Task<IActionResult> GetRecipeById(int id);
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
    public async Task<IActionResult> GetRecipeById(int id)
    {
        var recipe = await _recipeService.GetRecipeById(id);
        return recipe is null ? NotFound() : Ok(recipe);
    }
    
}