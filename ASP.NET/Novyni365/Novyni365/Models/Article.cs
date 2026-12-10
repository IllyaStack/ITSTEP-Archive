using System.ComponentModel.DataAnnotations;

namespace Novyni365.Models
{
    public class Article
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        [Display(Name = "Назва статті:")]
        public string? Title { get; set; }

        [Required]
        [MaxLength(500)]
        [Display(Name = "Опис статті:")]
        public string? Description { get; set; }

        [Required]
        [MaxLength(200)]
        [Display(Name = "Контент статті:")]
        public string? Content { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Дата публікації:")]
        public DateTime? PublishDate { get; set; }

        [Required]
        [DataType(DataType.Time)]
        [Display(Name = "Час публікації:")]
        public DateTime? PublishTime { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Зображення:")]
        public string? ImagePath { get; set; }
        
        [Required]
        public int CategoryId { get; set; }

        [Required]
        public int StatusId { get; set; }

        [Display(Name = "Категорія:")]
        public virtual Category? Category { get; set; }
        
        [Display(Name = "Статус:")]
        public virtual Status? Status { get; set; }
    }
}
