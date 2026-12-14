using Microsoft.EntityFrameworkCore;

namespace myRecipeApi.Contexts;
public class myRecipeDbContext : DbContext
{
    public myRecipeDbContext(DbContextOptions<myRecipeDbContext> options) : base(options) {}
    public DbSet<User> Users { get; set; }
    public DbSet<Recipe> Recipes { get; set; }
}