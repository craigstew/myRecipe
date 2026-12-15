using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

public interface IAuthRepository
{
    Task<User?> GetUser(string email);
    Task<RegisterResponse> RegisterUser(RegisterRequest body);
}

public class AuthRepository : IAuthRepository
{
    private readonly MyRecipeDbContext _database;
    public AuthRepository(MyRecipeDbContext database)
    {
        _database = database;
    }
    public async Task<User?> GetUser(string email)
    {
        return await _database.Users.FirstOrDefaultAsync(user => user.Email == email);
    }

    public async Task<RegisterResponse> RegisterUser(RegisterRequest body)
    {
        var user = new User{Name = body.Name, Email = body.Email, Password = body.Password};
        
        _database.Users.Add(user);
        await _database.SaveChangesAsync();

        return new RegisterResponse
        {
            UserId = user.UserID.ToString(),
            Name = user.Name,
            Email = user.Email,
            CreationTimeStamp = user.CreationTimeStamp
        };
    }
}
