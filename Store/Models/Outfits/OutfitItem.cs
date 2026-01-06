using Store.Models.Outfits;
using System.ComponentModel.DataAnnotations;

public class OutfitItem
{
    [Key]
    public int OutfitItemId { get; set; }

    [Required]
    public int OutfitId { get; set; }

    [Required]
    public int ProductId { get; set; }

    public Outfit Outfit { get; set; }
    public Product Product { get; set; }
}
