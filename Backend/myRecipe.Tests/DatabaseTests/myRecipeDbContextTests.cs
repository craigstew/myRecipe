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
        string testconnectionstring = connectionString.Replace("Database=MyRecipes;", $"Database={TEST_DATABASE};");

        var options = new DbContextOptionsBuilder<MyRecipeDbContext>().UseNpgsql(testconnectionstring).Options;
        
        _db = new MyRecipeDbContext(options);

        Assert.That(_db.Database.GetDbConnection().Database,Is.EqualTo(TEST_DATABASE)); //Added check so doesn't delete main db//

        _db.Database.EnsureDeleted();
        _db.Database.EnsureCreated();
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

    [Test]
    public void Context_CanConnectToTestDatabase() =>
        Assert.That(_db.Database.CanConnect(), Is.True);

    [Test]
    public void Users_AreSeeded() =>
        Assert.That(_db.Users.Count(), Is.GreaterThan(0));

    [Test]
    public void Recipes_AreSeeded() =>
        Assert.That(_db.Recipes.Count(), Is.GreaterThan(0));

    [Test]
    public void RecipeIngredients_AreSeededWithStructuredAmounts() =>
        Assert.That(
            _db.RecipeIngredients.Any(ingredient =>
                ingredient.Name == "penne pasta" &&
                ingredient.Amount == 300 &&
                ingredient.Unit == "g"
            ),
            Is.True
        );

    [Test]
    public void UserFavourites_AreSeeded() =>
        Assert.That(_db.UserFavourites.Count(), Is.GreaterThan(0));

    [Test]
    public void Database_CanBeDropped()
    {
        _db.Database.EnsureDeleted();
        Assert.That(_db.Database.CanConnect(), Is.False);
    }

    [Test]
    public void Database_CanSave()
    {
        var NewUser = new User {Name = "TestName", Email = "TestEmail@gmail.com", Password = "thisisatestpassword123"}; // Hard-coded User //

        _db.Users.Add(NewUser);
        _db.SaveChanges();
        _db.ChangeTracker.Clear();  // To ensure new build straight after so no auto pass for test // 

        var SavedUser = _db.Users.FirstOrDefault(testusercheck => testusercheck.Email == "TestEmail@gmail.com");
        Assert.That(SavedUser, Is.Not.Null); 
        Assert.That(SavedUser.Name, Is.EqualTo("TestName"));
    }
}