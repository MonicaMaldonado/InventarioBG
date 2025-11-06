using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventario.Models
{
    public class ProductStock
    {       
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string LotNumber { get; set; } = string.Empty;

        [Required]
        public DateTime EntryDate { get; set; } = DateTime.UtcNow;

        [Required]
        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }

        [Required]
        [Range(0.01, (double)decimal.MaxValue)]
        public decimal Price { get; set; }

        // Clave foránea para la relación con Product
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "El ProductId es obligatorio.")]
        public int ProductId { get; set; }

    }
}
