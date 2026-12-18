using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

public interface IUsersRecipesController
{
    Task<IActionResult> GetUsersRecipes(int userId);
    Task<IActionResult> GetUsersSingleRecipe(int userId, int mealId);
}

[ApiController]
[Route("api")]
public class UsersRecipesController : ControllerBase, IUsersRecipesController
{
    private readonly IUsersRecipesService _usersRecipesService;

    public UsersRecipesController(IUsersRecipesService usersRecipesService)
    {
        _usersRecipesService = usersRecipesService;
    }

    [Authorize]
    [HttpGet("profile/{userId}/recipes")]
    public async Task<IActionResult> GetUsersRecipes(int userId)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)
            ?? User.FindFirst(JwtRegisteredClaimNames.Sub);

        if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out var authenticatedUserId))
        {
            return Unauthorized();
        }

        if (userId != authenticatedUserId)
        {
            return Forbid();
        }

        var usersRecipes = await _usersRecipesService.GetUsersRecipes(userId);

        return Ok(usersRecipes);
    }

    [Authorize]
    [HttpGet("profile/{userId}/recipe/{mealId}")]
    public async Task<IActionResult> GetUsersSingleRecipe(int userId, int mealId)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)
            ?? User.FindFirst(JwtRegisteredClaimNames.Sub);

        if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out var authenticatedUserId))
        {
            return Unauthorized();
        }

        if (userId != authenticatedUserId)
        {
            return Forbid();
        }

        var usersSingleRecipe = await _usersRecipesService.GetUsersSingleRecipe(userId, mealId);

        return usersSingleRecipe is null ? NotFound() : Ok(usersSingleRecipe);
    }

}