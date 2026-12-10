using System.ComponentModel.DataAnnotations;

namespace HomeworkChekingAsATecher.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        [Display(Name = "Назва Предмету: ")]
        public string? Name { get; set; }

        // nav

        public virtual ICollection<Teacher>? Teachers { get; set; }
        public virtual ICollection<Homework>? Homeworks { get; set; }

    }
}
