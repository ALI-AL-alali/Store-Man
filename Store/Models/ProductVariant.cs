using System.ComponentModel.DataAnnotations;

public class ProductVariant
{
    [Key]
    public int VariantId { get; set; }

    [Required]
    public int ProductId { get; set; }

    [Required]
    public int SizeId { get; set; }

    [Required]
    public int ColorId { get; set; }

    [Range(0, int.MaxValue)]
    public int StockQuantity { get; set; }

    public Product Product { get; set; }
    public Size Size { get; set; }
    public Color Color { get; set; }
}
