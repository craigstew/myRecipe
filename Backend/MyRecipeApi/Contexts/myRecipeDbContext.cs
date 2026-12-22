using Microsoft.EntityFrameworkCore;

public class MyRecipeDbContext: DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<UserRecipe> Recipes { get; set; }
    public DbSet<UserFavourite> UserFavourites { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
        optionsBuilder.UseNpgsql(Utils.CONNECTION_STRING);
        }
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var users = Utils.DeserializeFromFile<List<User>>("./Data/Users.json");
        var recipes = Utils.DeserializeFromFile<List<UserRecipe>>("./Data/Recipes.json");
        var userFavourites = Utils.DeserializeFromFile<List<UserFavourite>>("./Data/UserFavourites.json");

        modelBuilder.Entity<User>().HasData(users.ToArray());
        modelBuilder.Entity<UserRecipe>().HasData(recipes.ToArray());
        modelBuilder.Entity<UserFavourite>().HasData(userFavourites.ToArray());
    }

    public MyRecipeDbContext() {}
    public MyRecipeDbContext(DbContextOptions<MyRecipeDbContext> options) : base(options) {}
}
