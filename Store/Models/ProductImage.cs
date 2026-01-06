using System.ComponentModel.DataAnnotations;


public class ProductImage
{
    [Key]
    public int ImageId { get; set; }

    [Required]
    public int ProductId { get; set; }

    [Required, StringLength(200)]
    public string ImageUrl { get; set; }

    public bool IsMain { get; set; }
    [StringLength(50)]
    public string ImageType { get; set; }

    public Product Product { get; set; }
}
