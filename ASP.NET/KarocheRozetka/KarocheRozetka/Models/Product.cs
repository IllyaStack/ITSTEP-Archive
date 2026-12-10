using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KarocheRozetka.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Назва")]
        public string? Name { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Опис")]
        public string? Discription { get; set; }

        [Required]
        [Display(Name = "Ціна")]
        public double Price { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Зображення")]
        public string? Image {  get; set; }

        [Required]
        [Display(Name = "Наявність")]
        public bool IsAvailable { get; set; }

        [Required]
        [Display(Name = "Кількість")]
        public int Quantity { get; set; }

        [Required]
        [Display(Name = "Категорія")]
        public int CategoryId { get; set; }

        [Required]
        [Display(Name = "Виробник")]
        public int ProducerId { get; set; }

        // Navigation Properties:
        [ForeignKey("CategoryId")]
        public virtual Category? Category { get; set; }

        [ForeignKey("ProducerId")]
        public virtual Producer? Producer { get; set; }

        public virtual List<OrderItem>? OrderItems { get; set; }

        public virtual List<CartItem>? CartItems { get; set; }
    }
}
