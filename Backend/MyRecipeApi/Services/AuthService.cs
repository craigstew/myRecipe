public interface IAuthService
{
    Task<LoginResponse> Login(LoginRequest body);
}

public class AuthService : IAuthService
{
    private readonly IAuthRepository _authRepository;

    public AuthService(IAuthRepository authRepository)
    {
        _authRepository = authRepository;
    }

    public async Task<LoginResponse> Login(LoginRequest body)
    {
        var user = await _authRepository.GetUser(body.Email);

        if (user == null)
        {
            throw new UnauthorizedAccessException("Invalid Credentials");
        }

        return new LoginResponse
        {
            TokenType = "bearer",
            BearerToken = "12345",
            User = new UserResponse
            {
                UserId = 1,
                Email = "AmeliaPeters@pwc.com",
                Name = "Nikki Peters Germal Shihab"
            }
        };
    }
}