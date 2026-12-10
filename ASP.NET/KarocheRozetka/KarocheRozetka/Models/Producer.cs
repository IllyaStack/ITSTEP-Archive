using System.ComponentModel.DataAnnotations;

namespace KarocheRozetka.Models
{
    public class Producer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Виробник:")]
        public string? ProducerName { get; set; }

        // NavProps

        public virtual List<Product>? Products { get; set; }
    }
}
