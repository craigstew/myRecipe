public interface IFavouriteService
{
    Task<bool> AddFavourite(int userId, string IdMeal);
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
}