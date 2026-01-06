using System.ComponentModel.DataAnnotations;

public class Size
{
    [Key]
    public int SizeId { get; set; }

    [Required, StringLength(20)]
    public string Name { get; set; }

    public string? Description { get; set; }
    public ICollection<ProductVariant> ProductVariants { get; set; } = new List<ProductVariant>();
}
