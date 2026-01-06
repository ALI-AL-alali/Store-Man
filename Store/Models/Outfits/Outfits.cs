using System.ComponentModel.DataAnnotations;

namespace Store.Models.Outfits
{
    public class Outfit
    {
        [Key]
        public int OutfitId { get; set; }

        [Required, StringLength(150)]
        public string Name { get; set; }

        public string Description { get; set; }
        public ICollection<OutfitItem> Items { get; set; } = new List<OutfitItem>();
    }
}
