using Microsoft.AspNetCore.Mvc;
using System.Globalization;

public interface ICategoryRecipeController
{
    Task<IActionResult> GetRecipes(string category = "all", int page = 1);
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
    public async Task<IActionResult> GetRecipes([FromQuery] string category = "all", [FromQuery] int page = 1)
    {
        var result = await _categoryRecipeService.GetRecipes(category, page);
        Response.Headers["X-Total-Pages"] = result.TotalPages.ToString(CultureInfo.InvariantCulture);
        return Ok(result.Recipes);
    }
    
}