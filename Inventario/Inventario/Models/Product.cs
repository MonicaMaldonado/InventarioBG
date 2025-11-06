using System.ComponentModel.DataAnnotations;

namespace Inventario.Models
{
    public class Product
    {
         public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string SKU { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<ProductStock> StockEntries { get; set; } = new List<ProductStock>();
    }
}
