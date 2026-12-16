using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

public interface IAuthRepository
{
    Task<User?> GetUser(string email);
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
}
