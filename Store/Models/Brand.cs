using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


public class Brand
{
    [Key]
    public int BrandId { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; }

    [StringLength(200)]
    public string LogoImage { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
