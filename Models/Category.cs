using System.ComponentModel.DataAnnotations;

namespace PharmacyMVC.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        [Display(Name = "Category Name")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? Description { get; set; }

        // Navigation
        public ICollection<Medicine> Medicines { get; set; } = new List<Medicine>();
    }
}