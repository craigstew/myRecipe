using Microsoft.AspNetCore.Mvc;

public interface ICreateRecipeController
{
    Task<IActionResult> CreateRecipe(CreateRecipeRequest body);
}

[ApiController]
[Route("api")]
public class CreateRecipeController : ControllerBase, ICreateRecipeController
{
    private readonly ICreateRecipeService _createRecipeService;

    public CreateRecipeController(ICreateRecipeService createRecipeService)
    {
        _createRecipeService = createRecipeService;
    }

    [HttpPost("recipes/create")]
    public async Task<IActionResult> CreateRecipe(CreateRecipeRequest body)
    {
        var createdRecipe = await _createRecipeService.CreateUserRecipe(body);

        return Ok(createdRecipe);
    }
    
}