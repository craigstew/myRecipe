public interface IFavouriteService
{
    Task<bool> AddFavourite(int userId, string IdMeal);
    Task<bool> DeleteFavourite(int userId, string IdMeal);
    Task<List<FavouriteResponse>> GetFavourites(int id);
}

public class FavouriteService : IFavouriteService
{
    private readonly IFavouriteRepository _favouriteRepository;

    public FavouriteService(IFavouriteRepository favouriteRepository)
    {
        _favouriteRepository = favouriteRepository;
    }

    public async Task<bool> AddFavourite(int userId, string recipeId)
    {
        var favAlreadyExists = await _favouriteRepository.FavouriteExists(userId, recipeId);
        if (favAlreadyExists)
        {
            return false;
        }

        var favourite = new UserFavourite
        {
            UserId = userId,
            IdMeal = recipeId
        };

        await _favouriteRepository.AddFavourite(favourite);
        return true;
    }

    public async Task<bool> DeleteFavourite(int userId, string IdMeal)
    {
        var favourite = await _favouriteRepository.GetFavourite(userId, IdMeal);
        if (favourite == null)
        {
            return false;
        }

        await _favouriteRepository.DeleteFavourite(favourite);
        return true;
    }

    public async Task<List<FavouriteResponse>> GetFavourites(int id)
    {
        var userFavourites = await _favouriteRepository.GetFavourites(id);
        return userFavourites;
    }
}