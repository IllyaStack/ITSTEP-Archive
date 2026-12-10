using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace HomeworkChekingAsATecher.Models
{
    public class Teacher
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Ім'я Вчителя: ")]
        public string? Name { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Фамілія Вчителя: ")]
        public string? Surname { get; set; }

        [Required]
        [Display(Name = "Користувач (акаунт вчителя):")]
        public string UserId { get; set; } = null!;
        public virtual ApplicationUsers? User { get; set; }

        [Required]
        [MaxLength (500)]
        [Display(Name = "Опис Вчителя:")]
        public string? Description { get; set; }    

        [MaxLength(500)]
        [Display(Name = "Фото Вчителя:")]
        public string? ImagePath { get; set; }  

        // nav

        [Display(Name = "Студенти:")]
        public virtual ICollection<StudentTeacher>? StudentTeacher { get; set; }

        [Display(Name = "Домашні Роботи:")]
        public virtual ICollection<Homework>? Homeworks { get; set; }

        [Required]
        [Display(Name = "Предмет: ")]
        public int? CategoryId { get; set; }
        [Display(Name = "Предмет: ")]
        public virtual Category? Category { get; set; }
    }
}
