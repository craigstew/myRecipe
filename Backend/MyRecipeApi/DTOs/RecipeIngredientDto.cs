using System.ComponentModel.DataAnnotations;

public class RecipeIngredientDto
{
    [Required]
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.001", "999999.999")]
    public decimal Amount { get; set; }

    [Required]
    [MaxLength(30)]
    public string Unit { get; set; } = string.Empty;
}
