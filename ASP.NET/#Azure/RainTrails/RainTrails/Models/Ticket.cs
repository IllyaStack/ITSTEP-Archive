using System.ComponentModel.DataAnnotations;

namespace RainTrails.Models
{
    public class Ticket
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        [Display(Name = "Білет:")]
        public string? Title { get; set; }

        [Required]
        [MaxLength(150)]
        [Display(Name = "Опис Білету:")]
        public string? Description { get; set; }

        [Required]
        [Display(Name = "Номер Білету:")]
        public int? Number { get; set; }

        [Required]
        [Display(Name = "Ціна Білету:")]
        public int? Price { get; set; }

        //nav

        [Required]
        [Display(Name = "Потяг: ")]
        public int? TrainId { get; set; }    

        [Display(Name = "Потяг: ")]
        public virtual Train? Train { get; set; }

        public virtual List<OrderItem>? OrderItems { get; set; }

        public virtual List<CartItem>? CartItems { get; set; }
    }
}
