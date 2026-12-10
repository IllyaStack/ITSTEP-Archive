using System.ComponentModel.DataAnnotations;

namespace HomeworkChekingAsATecher.Models
{
    public class Homework
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(500)]
        [Display(Name = "Назва Домашнього Завдання: ")]
        public string? Name { get; set; }

        [Required]
        [MaxLength(1000)]
        [Display(Name = "Опис Домашнього Завдання: ")]
        public string? Description { get; set; }

        // nav

        public virtual ICollection<HomeworkStudent>? HomeworkStudents { get; set; }

        [Display(Name ="Вчитель Який Створив: ")]
        public int? TeacherId { get; set; }
        [Display(Name = "Вчитель Який Створив: ")]
        public virtual Teacher? Teacher { get; set; }

        [Display(Name = "Предмет: ")]
        public int? CategoryId { get; set; }
        [Display(Name = "Предмет: ")]
        public virtual Category? Category { get; set; }
    }
}
