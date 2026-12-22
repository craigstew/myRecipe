using Microsoft.AspNetCore.Mvc;

public interface IAuthController
{
    Task<IActionResult> Login([FromBody] LoginRequest body);
    Task<IActionResult> Register([FromBody] RegisterRequest body);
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
            var login = await _authService.Login(body);

            return Ok(login);
        }
        catch (InvalidDataException error)
        {
            return BadRequest(new
            {
                code = "INVALID",
                message = error.Message
            });
        }
        catch (UnauthorizedAccessException error)
        {
            return Unauthorized(new
            {
                code = "UNAUTHORISED",
                message = error.Message
            });
        }
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest body)
    {
        try
        {
            var register = await _authService.Register(body);

            return Ok(register);
        }
        catch (InvalidDataException error)
        {
            return BadRequest(new
            {
                code = "INVALID",
                message = error.Message
            });
        }
    }
}