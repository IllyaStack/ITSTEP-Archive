using System.ComponentModel.DataAnnotations;

namespace Novyni365.Models
{
    public class Comment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(512)]
        [Display(Name ="Коментар")]
        public string? Content { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Дата публікації")]
        public DateTime PublishDate { get; set; }

        [Required]
        [DataType(DataType.Time)]
        [Display(Name = "Час публікації")]
        public DateTime PublishTime { get; set; }

        [Required]
        [Display(Name = "Стаття")]
        public int ArticleId { get; set; }
        public virtual Article? Article { get; set; }

        //[Required]
        //[Display(Name = "ID автора")]
        //public string? ApplicationUserId { get; set; }
        //public virtual ApplicationUser? ApplicationUser { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Автор")]
        public string? ApplicationUserName { get; set; }
    }
}
