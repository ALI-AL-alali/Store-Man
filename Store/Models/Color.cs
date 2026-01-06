using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class Color
{
    [Key]
    public int ColorId { get; set; }

    [Required, StringLength(50)]
    public string Name { get; set; }

    [RegularExpression("^#([A-Fa-f0-9]{6})$")]
    public string HexCode { get; set; }

    public ICollection<ProductVariant> ProductVariants { get; set; } = new List<ProductVariant>();
}