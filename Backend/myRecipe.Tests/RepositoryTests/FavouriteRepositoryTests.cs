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

    [Test]
    public async Task FavouriteExists_ReturnsTrue_IfUserHasFavouriteRecipe()
    {
        var result = await _repository.FavouriteExists(2, "52772");

        Assert.That(result, Is.True);
    }

    [Test]
    public async Task FavouriteDoesNotExist_ReturnsFalse_IfUserDoesNotHaveFavouriteRecipe()
    {
        var result = await _repository.FavouriteExists(4, "52772"); // UserID 4 (Nikki) only has 52774 as favourite // 

        Assert.That(result, Is.False);
    }

    [Test]
    public async Task GetFavourite_ReturnsFavourite_IfItExists()
    {
        var result = await _repository.GetFavourite(2, "52772");

        Assert.That(result, Is.Not.Null);
        Assert.That(result.UserId, Is.EqualTo(2));
        Assert.That(result.IdMeal, Is.EqualTo("52772"));
    }

    [Test]
    public async Task GetFavourite_ReturnsNull_IfItDoesNotExist()
    {
        var result = await _repository.GetFavourite(3, "52772");

        Assert.That(result, Is.Null);
    }


    [Test] 
    public async Task ReturnAllFavouritesForGivenUserID()
    {
        var result = await _repository.GetFavourites(2);

        Assert.That(result.Select(favourites => favourites.IdMeal), Is.EquivalentTo(new[] {"52772", "52774"}));
    }

    [Test]
    public async Task ReturnEmptyListWhenUserHasNoFavourites()
    {
        var result = await _repository.GetFavourites(3);

        Assert.That(result.Select(favourites => favourites.IdMeal), Is.Empty);
    }

    [Test]
    public async Task AddFavourite_SaveFavouriteToDb_CheckDb()
    {
        var addingtestfavourite = new UserFavourite {UserId = 3, IdMeal = "12345"};

        var result = await _repository.AddFavourite(addingtestfavourite);

        Assert.That(result.UserId, Is.EqualTo(3));
        Assert.That(result.IdMeal, Is.EqualTo("12345"));
        Assert.That(await _db.UserFavourites.AnyAsync(favouriteadd => favouriteadd.FavouriteId == result.FavouriteId), Is.True); //Checks test db for any instand of IdMeal 12345//
    }

    [Test] 
    public async Task DeleteFavourite_CheckDb()
    {
        var deletingtestfavourite = await _repository.GetFavourite(2, "52772");

        Assert.That(deletingtestfavourite, Is.Not.Null);
        await _repository.DeleteFavourite(deletingtestfavourite);

        Assert.That(await _repository.FavouriteExists(2, "52772"), Is.False);
    }

}