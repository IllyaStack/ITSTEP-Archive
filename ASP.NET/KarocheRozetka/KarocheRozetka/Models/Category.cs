using System.ComponentModel.DataAnnotations;

namespace KarocheRozetka.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name ="Категорія:")]
        public string? CategoryName { get; set; }

        // NavProps

        public virtual List<Product>? Products { get; set; }
    }
}
