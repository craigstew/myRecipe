using Microsoft.EntityFrameworkCore; 

public class MyRecipeDbContextTests
{
    private const string TEST_DATABASE = "MyRecipes_Tests";
    private MyRecipeDbContext _db;  

    [SetUp]
    public void Setup()
    {
        string connectionString = new 
        MyRecipeDbContext().Database.GetConnectionString()!; 
        string testconnectionstring = connectionString.Replace("Database=MyRecipes;", $"Database=(TEST_DATABASE);");

        var options = new DbContextOptionsBuilder<MyRecipeDbContext>().UseNpgsql(testconnectionstring).Options;
        
        _db = new MyRecipeDbContext(options);
    }

    [TearDown]
    public void TearDown()
    {
        _db.Dispose();
    }

    [Test]
    public void Context_UsingTheTestDatabase()
    {
        string databaseName = _db.Database.GetDbConnection().Database;

        Assert.That(databaseName, Is.EqualTo(TEST_DATABASE));
    }
}