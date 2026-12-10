using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace WebApplicationMain.Models
{
    public class Category
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        [Display(Name = "Назва категорії:")]
        public string? Name { get; set; }

        [Required]
        [MaxLength(300)]
        [Display(Name = "Опис категорії:")]
        public string? Description { get; set; }

        public virtual List<Article>? Articles { get; set; }
    }
}
