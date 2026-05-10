using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmacyMVC.Models
{
    public class OrderItem
    {
        public int Id { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }  // السعر وقت الشراء

        // FKs
        public int OrderId { get; set; }
        public int MedicineId { get; set; }

        // Navigation
        public Order? Order { get; set; }
        public Medicine? Medicine { get; set; }

        // Computed
        [NotMapped]
        public decimal Subtotal => Quantity * UnitPrice;
    }
}