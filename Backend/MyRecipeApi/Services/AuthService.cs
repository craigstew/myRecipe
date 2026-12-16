using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

public interface IAuthService
{
    Task<LoginResponse> Login(LoginRequest body);
    Task<RegisterResponse> Register(RegisterRequest body);
}

public class AuthService : IAuthService
{
    private readonly IAuthRepository _authRepository;
    private readonly IConfiguration _configuration;
    private readonly IPasswordHelper _passwordHelper;

    public AuthService(
        IAuthRepository authRepository,
        IConfiguration configuration,
        IPasswordHelper passwordHelper)
    {
        _authRepository = authRepository;
        _configuration = configuration;
        _passwordHelper = passwordHelper;
    }

    public async Task<LoginResponse> Login(LoginRequest body)
    {
        var user = await _authRepository.GetUser(body.Email);

        if (user is null || !_passwordHelper.VerifyPassword(user, user.Password, body.Password))
        {
            throw new UnauthorizedAccessException("Invalid Credentials xxxxx");
        }

        return new LoginResponse
        {
            TokenType = "bearer",
            BearerToken = GenerateToken(user.UserID),
            User = new UserResponse
            {
                UserId = user.UserID,
                Email = user.Email,
                Name = user.Name
            }
        };
    }

    public async Task<RegisterResponse> Register(RegisterRequest body)
    {
        if(body.Name == "" || body.Email == "" || body.Password == "")
        {
            throw new InvalidDataException("Missing Fields");
        }
        
        var user = await _authRepository.GetUser(body.Email);

        if(user is not null)
        {
            throw new InvalidDataException("Account Already Exists");
        }

        var register = await _authRepository.RegisterUser(body);
        return register;
    }

    private string GenerateToken(int id)
    {
        // Set JWT:Secret in appsettings.json. Generate a local key with:
        // openssl rand -base64 32
        var secret = _configuration["JWT:Secret"]!;

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256
        );

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, id.ToString())
        };

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: credentials
        );

        var handler = new JwtSecurityTokenHandler();
        return handler.WriteToken(token);
    }
}
