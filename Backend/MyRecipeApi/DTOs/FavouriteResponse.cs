public class FavouriteResponse
{
    public int FavouriteId { get; set; }
    public int UserId { get; set; }
    public string IdMeal { get; set; } = string.Empty;
    public DateTime CreationTimeStamp { get; set; }

}