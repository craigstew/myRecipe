public class LoginResponse
{
    public string TokenType { get; set; }
    public string BearerToken { get; set; }
    public UserResponse User { get; set; }

}