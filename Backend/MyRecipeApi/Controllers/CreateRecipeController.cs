using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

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

    [Authorize]
    [HttpPost("recipes/create")]
    public async Task<IActionResult> CreateRecipe(CreateRecipeRequest body)
    {
        var UserIDClaim = User.FindFirst(ClaimTypes.NameIdentifier)
                      ?? User.FindFirst(JwtRegisteredClaimNames.Sub);

        if (UserIDClaim == null || !int.TryParse(UserIDClaim.Value, out var userId))
        {
            return Unauthorized();
        }
        
        var createdRecipe = await _createRecipeService.CreateUserRecipe(body, userId);

        if (createdRecipe == null)
        {
            return StatusCode(500, new { error = "Internal Server Error", message = "Recipe could not be created." });
        }

        return Ok(createdRecipe);
    }
    
}