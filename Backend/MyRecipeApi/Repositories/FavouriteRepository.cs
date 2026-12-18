using Microsoft.EntityFrameworkCore;

public interface IFavouriteRepository
{
    Task<bool> FavouriteExists(int userId, string recipeId);
    Task<FavouriteResponse> AddFavourite(UserFavourite favourite);
    Task<UserFavourite?> GetFavourite(int userId, string recipeId);
    Task<FavouriteResponse> DeleteFavourite(UserFavourite favourite);
    Task<List<FavouriteResponse>> GetFavourites(int id);
}

public class FavouriteRepository : IFavouriteRepository
{
    private readonly MyRecipeDbContext _database;

    public FavouriteRepository(MyRecipeDbContext database)
    {
        _database = database;
    }
    public async Task<bool> FavouriteExists(int userId, string recipeId)
    {
        return await _database.UserFavourites.AnyAsync(fav => fav.UserId == userId && fav.IdMeal == recipeId);
            
    }

    public async Task<FavouriteResponse> AddFavourite(UserFavourite favourite)
    {
        _database.UserFavourites.Add(favourite);
        await _database.SaveChangesAsync();

        return new FavouriteResponse
        {
            FavouriteId = favourite.FavouriteId,
            UserId = favourite.UserId,
            IdMeal = favourite.IdMeal,
            CreationTimeStamp = favourite.CreationTimeStamp
        };
    }

    public async Task<UserFavourite?> GetFavourite(int userId, string recipeId)
    {
        return await _database.UserFavourites.FirstOrDefaultAsync(
            fav => fav.UserId == userId && fav.IdMeal == recipeId
        );
    }

    public async Task<FavouriteResponse> DeleteFavourite(UserFavourite favourite)
    {
        _database.UserFavourites.Remove(favourite);
        await _database.SaveChangesAsync();

        return new FavouriteResponse
        {
            FavouriteId = favourite.FavouriteId,
            UserId = favourite.UserId,
            IdMeal = favourite.IdMeal,
            CreationTimeStamp = favourite.CreationTimeStamp
        };
    }

    public async Task<List<FavouriteResponse>> GetFavourites(int id)
    {
        return await _database.UserFavourites.Where(
            fav => fav.UserId == id)
            .Select(fav => new FavouriteResponse
            {
                FavouriteId = fav.FavouriteId,
                UserId = fav.UserId,
                IdMeal = fav.IdMeal,
                CreationTimeStamp = fav.CreationTimeStamp
            })
            .ToListAsync();
    }
}