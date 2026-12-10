using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KarocheRozetka.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name ="№ замовлення")]
        public string? OrderNo { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Ім'я замовника")]
        public string? PersonName { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Tелефон замовника")]
        public string? PhoneNo { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Електронна пошта замовника")]
        public string? Email {  get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Адреса замовника")]
        public string? Address { get; set; }

        [Required]
        [Display(Name = "Дата замовлення")]
        public DateTime? OrderDate { get; set; }

        [Required]
        [Display(Name = "Користувач")]
        public string? ApplicationUserId { get; set; }

        // Navigation Properties:
        [ForeignKey("ApplicationUserId")]
        public virtual ApplicationUser? ApplicationUser { get; set; }

        public virtual List<OrderItem>? OrderItems { get; set; }
    }
}
