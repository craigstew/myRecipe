public class LoginResponse
{
    public string TokenType { get; set; } = string.Empty;
    public string BearerToken { get; set; } = string.Empty;
    public UserResponse User { get; set; } = new();

}