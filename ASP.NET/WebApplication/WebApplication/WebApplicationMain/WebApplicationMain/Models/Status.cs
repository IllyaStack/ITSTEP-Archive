using System.ComponentModel.DataAnnotations;
namespace WebApplicationMain.Models
{
    public class Status
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Назва статусу:")]
        public string? Name { get; set; }

        [Required]
        [Display(Name = "Cтатус:")]
        public int StatusArticle { get; set; }

        [Required]
        [MaxLength(200)]
        [Display(Name = "Чернетка:")]
        public string? Stuff { get; set; }

        [Required]
        [MaxLength(200)]
        [Display(Name = "Очікування публікації:")]
        public string? PendingPublishing { get; set; }

        [Required]
        [MaxLength(50)]
        [Display(Name = "На модерації:")]
        public string? OnModeration { get; set; }

        public virtual List<Article>? Articles { get; set; }


    }
}
