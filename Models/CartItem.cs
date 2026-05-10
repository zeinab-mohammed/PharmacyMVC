using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmacyMVC.Models
{
    public class CartItem
    {
        public int Id { get; set; }

        [Required, Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        // FKs
        public int CartId { get; set; }
        public int MedicineId { get; set; }

        // Navigation
        public Cart? Cart { get; set; }
        public Medicine? Medicine { get; set; }

        // Computed
        [NotMapped]
        public decimal Subtotal => Medicine != null ? Quantity * Medicine.Price : 0;
    }
}