using Microsoft.EntityFrameworkCore;

namespace myRecipeApi.Contexts;
public class myRecipeDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Recipe> recipes { get; set; }
}