using System.ComponentModel.DataAnnotations;

public class UserRecipeIngredient
{
    public int UserRecipeId { get; set; }
    public int SortOrder { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    [Required]
    public string Unit { get; set; } = string.Empty;
}
