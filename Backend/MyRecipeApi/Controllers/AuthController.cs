using Microsoft.AspNetCore.Mvc;

public interface IAuthController
{
    Task<IActionResult> Login([FromBody] LoginRequest body);
}

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase, IAuthController
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest body)
    {
        try
        {
            var result = await _authService.Login(body);

            return Ok(result);
        }
        catch (UnauthorizedAccessException error)
        {
            return Unauthorized(new
            {
                code = "UNAUTHORISED",
                message = error.Message
            });
        }
        catch (ArgumentException error)
        {
            return BadRequest(new
            {
                code = "BAD_REQUEST",
                message = error.Message
            });
        }
    }
}