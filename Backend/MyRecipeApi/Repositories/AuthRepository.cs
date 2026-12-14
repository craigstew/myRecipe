public interface IAuthRepository
{
    Task<string?> GetUser(string email);
}

public class AuthRepository : IAuthRepository
{
    public async Task<string?> GetUser(string email)
    {
        if (email != "jeff@kpmg.com")
        {
            return null;
        }

        return "Success";
    }
}