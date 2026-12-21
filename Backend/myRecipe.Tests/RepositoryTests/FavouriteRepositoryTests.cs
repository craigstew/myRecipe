using Microsoft.EntityFrameworkCore;

public class FavouriteRepositoryTests
{
    private const string TEST_DATABASE = "MyRecipe_Tests";
    private MyRecipeDbContext _db;
    private FavouriteRepository _repository; 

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

        _repository = new FavouriteRepository(_db);
    }

    [TearDown]
    public void TearDown()
    {
        _db.Dispose();
    }

}