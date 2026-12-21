using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api")]
public class RecipeAIController : ControllerBase
{
    private readonly IRecipeAIService _recipeAIService;

    public RecipeAIController(IRecipeAIService recipeAIService)
    {
        _recipeAIService = recipeAIService;
    }

    [HttpPost("recipes/ai/suggest")]
    public async Task<IActionResult> SuggestRecipes(
        [FromBody] RecipeAIRequest request)
    {
        if (request.Ingredients == null ||
            !request.Ingredients.Any())
        {
            return BadRequest("Please provide some ingredients");
        }
        // limit number of ingredients to speed up request
        if (request.Ingredients.Count > 10)
        {
            return BadRequest("Please enter no more than 10 ingredients");
        }

        try
        {
            var result = await _recipeAIService.SuggestRecipes(
                request.Ingredients);

            return Ok(result);
        }
        catch (HttpRequestException)
        {
            return StatusCode(502, new
            {
                error = "The recipe suggestion service is unavailable."
            });
        }
        catch (Exception)
        {
            return StatusCode(500, new
            {
                error = "An unexpected error occurred while generating recipe suggestions."
            });
        }
    }
}