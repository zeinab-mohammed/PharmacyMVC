using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmacyMVC.Models
{
    public enum OrderStatus
    {
        Pending,
        Confirmed,
        Dispensed,
        Cancelled
    }

    public class Order
    {
        public int Id { get; set; }

        [Display(Name = "Order Date")]
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Total Amount")]
        public decimal TotalAmount { get; set; }

        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        [MaxLength(300)]
        public string? Notes { get; set; }

        // FK
        [Required]
        public string UserId { get; set; } = string.Empty;

        // Navigation
        public ApplicationUser? User { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}