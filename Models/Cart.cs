namespace PharmacyMVC.Models
{
    public class Cart
    {
        public int Id { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // FK (1-to-1 with User)
        public string UserId { get; set; } = string.Empty;

        // Navigation
        public ApplicationUser? User { get; set; }
        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}