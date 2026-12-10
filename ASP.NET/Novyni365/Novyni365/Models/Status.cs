using System.ComponentModel.DataAnnotations;

namespace Novyni365.Models
{
    public class Status
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        [Display(Name = "Статус:")]
        public string? Name { get; set; }

        public virtual List<Article>? Articles { get; set; }
    }
}
