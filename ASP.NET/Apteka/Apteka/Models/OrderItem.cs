using System.ComponentModel.DataAnnotations;
using System.Data;

namespace Apteka.Models
{
    public class OrderItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int OrderId { get; set; }

        [Required]
        public int MedicineId { get; set; }

        [Required]
        [StringLength(256)]
        public string? MedicineName { get; set; }


        [Required]
        public double PricePerUnit { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        public double TotalItemAmout { get; set; }

        // Navigation properties
        public virtual Order? Order { get; set; }
        public virtual Medicine? Medicine { get; set; }
    }
}