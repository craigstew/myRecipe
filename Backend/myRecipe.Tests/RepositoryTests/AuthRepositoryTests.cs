using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity; //Same as AuthRepository//

public class AuthRepositoryTests
{
    private const string TEST_DATABASE = "MyRecipe_Tests";
    private MyRecipeDbContext _db;
    private AuthRepository _repository; 

    [SetUp]
    public void SetUp()
    {
        string connectionString = new MyRecipeDbContext().Database.GetConnectionString()!;
        string testconnectionString = connectionString.Replace("Database=MyRecipes;", $"Database={TEST_DATABASE};");

        var options = new DbContextOptionsBuilder<MyRecipeDbContext>().UseNpgsql(testconnectionString).Options;
        _db = new MyRecipeDbContext(options);

        Assert.That(_db.Database.GetDbConnection().Database, Is.EqualTo(TEST_DATABASE));

        _db.Database.EnsureDeleted();
        _db.Database.EnsureCreated();

        _repository = new AuthRepository(_db, new PasswordHasher<User>()); //Tweaked from FavouriteRecipeRepositoryTests.cs, needed PasswordHasher to work// 
    }

    [TearDown]
    public void TearDown()
    {
        _db.Dispose();
    }

    [Test]
    public async Task GetUser_ReturnsUser_IfEmailExists()
    {
        var result = await _repository.GetUser("mo@kpmg.com"); 

        Assert.That(result, Is.Not.Null);
        Assert.That(result.UserID, Is.EqualTo(3));
        Assert.That(result.Name, Is.EqualTo("Mo"));
    }

        [Test]
    public async Task GetUser_ReturnsNull_IfEmailDoesNotExist()
    {
        var result = await _repository.GetUser("james@kpmg.com"); 

        Assert.That(result, Is.Null);
    }

}