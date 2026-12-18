using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

public interface IFavouriteController
{
    Task<IActionResult> AddFavourite(string recipeId);
}

[ApiController]
[Route("api")]
public class FavouriteController : ControllerBase, IFavouriteController
{
    private readonly IFavouriteService _favouriteService;

    public FavouriteController(IFavouriteService favouriteService)
    {
        _favouriteService = favouriteService;
    }

    [Authorize]
    [HttpPost("recipes/{recipeId}/favourite")]
    public async Task<IActionResult> AddFavourite(string recipeId)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)
                      ?? User.FindFirst(JwtRegisteredClaimNames.Sub);

        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
        {
            return Unauthorized();
        }

        var success = await _favouriteService.AddFavourite(userId, recipeId);
        return success is false ? Conflict("Recipe has already been favourited") : Ok("Favourite added");

    }

    [Authorize]
    [HttpDelete("recipes/{recipeId}/favourite/delete")]
    public async Task<IActionResult> DeleteFavourite(string recipeId)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)
                      ?? User.FindFirst(JwtRegisteredClaimNames.Sub);

        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
        {
            return Unauthorized();
        }

        var success = await _favouriteService.DeleteFavourite(userId, recipeId);
        return success is false ? Conflict("Favourite not found") : Ok("Favourite removed");

    }

    [Authorize]
    [HttpGet("users/{id}/favourites")]
    public async Task<IActionResult> GetFavourites(int id)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)
                      ?? User.FindFirst(JwtRegisteredClaimNames.Sub);

        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
        {
            return Unauthorized();
        }

        if (userId != id)
        {
            return Forbid("You cannot see other user's favourites");
        }

        var userFavourites = await _favouriteService.GetFavourites(userId);
        return Ok(userFavourites);

    }
    
}