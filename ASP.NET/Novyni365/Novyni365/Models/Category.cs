using System.ComponentModel.DataAnnotations;

namespace Novyni365.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Назва категорії:")]
        public string? Name { get; set; }

        [Required]
        [MaxLength(500)]
        [Display(Name = "Опис:")]
        public string? Description { get; set; }

        public virtual List<Article>? Articles { get; set; }
    }
}
