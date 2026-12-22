using Microsoft.EntityFrameworkCore;

public class MyRecipeDbContext: DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<UserRecipe> Recipes { get; set; }
    public DbSet<UserRecipeIngredient> RecipeIngredients { get; set; }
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
        modelBuilder.Entity<UserRecipe>()
            .Property(recipe => recipe.LegacyIngredients)
            .HasColumnName("Ingredients");
        modelBuilder.Entity<UserRecipe>()
            .Property(recipe => recipe.LegacyIngredientMeasurements)
            .HasColumnName("IngredientMeasurements");
        modelBuilder.Entity<UserRecipe>()
            .HasMany(recipe => recipe.Ingredients)
            .WithOne()
            .HasForeignKey(ingredient => ingredient.UserRecipeId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<UserRecipeIngredient>()
            .HasKey(ingredient => new { ingredient.UserRecipeId, ingredient.SortOrder });
        modelBuilder.Entity<UserRecipeIngredient>()
            .Property(ingredient => ingredient.Amount)
            .HasPrecision(12, 3);

        modelBuilder.Entity<UserRecipe>().HasData(recipes.Select(recipe => new
        {
            recipe.IdMeal,
            recipe.UserID,
            recipe.MealName,
            recipe.MealCategory,
            recipe.MealCountry,
            recipe.StrInstructions,
            recipe.StrMealThumb,
            recipe.LegacyIngredients,
            recipe.LegacyIngredientMeasurements
        }).ToArray());
        modelBuilder.Entity<UserRecipeIngredient>()
            .HasData(recipes.SelectMany(recipe => recipe.Ingredients).ToArray());
        modelBuilder.Entity<UserFavourite>().HasData(userFavourites.ToArray());
    }

    public MyRecipeDbContext() {}
    public MyRecipeDbContext(DbContextOptions<MyRecipeDbContext> options) : base(options) {}
}
