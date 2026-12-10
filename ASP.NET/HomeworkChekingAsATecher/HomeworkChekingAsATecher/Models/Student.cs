using System.ComponentModel.DataAnnotations;

namespace HomeworkChekingAsATecher.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Ім'я Студента: ")]
        public string? Name { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Фамілія Студента: ")]
        public string? Surname { get; set; }

        [Required]
        [Display(Name = "Користувач (акаунт студента):")]
        public string UserId { get; set; } = null!;
        public virtual ApplicationUsers? User { get; set; }

        [MaxLength(500)]
        [Display(Name = "Фото Студента: ")]
        public string? ImagePath { get; set; }

        // nav
        [Display(Name = "Домашні Завдання Студентів: ")]
        public virtual ICollection<HomeworkStudent>? HomeworkStudents { get; set; }

        [Display(Name = "Вчителі Студента: ")]
        public virtual ICollection<StudentTeacher>? StudentTeacher { get; set; }
    }
}
