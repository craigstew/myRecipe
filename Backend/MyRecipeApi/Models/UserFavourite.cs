using System.ComponentModel.DataAnnotations;
public class UserFavourite
{
    [Key]
    public int FavouriteId { get; set; }
    [Required]
    public int UserId { get; set; }
    [Required]
    public string IdMeal { get; set; } = string.Empty;
    public DateTime CreationTimeStamp { get; set; } = DateTime.UtcNow;
}