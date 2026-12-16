using System.ComponentModel.DataAnnotations;
public class UserFavourites
{
    [Key]
    public int UserId { get; set; }
    [Required]
    public int IdMeal { get; set; }
    public DateTime CreationTimeStamp { get; set; } = DateTime.UtcNow;
}