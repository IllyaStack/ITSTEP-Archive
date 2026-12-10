using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KarocheRozetka.Models
{
    public class OrderItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Замовлення")]
        public int OrderId { get; set; }

        [Required]
        [Display(Name = "Продукт")]
        public int ProductId { get; set; }

        // Navigation Properties:

        [ForeignKey("OrderId")]
        public virtual Order? Order { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }

    }
}
