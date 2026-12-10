using System.ComponentModel.DataAnnotations;
using System.Data;

namespace Apteka.Models
{
    public enum OrderStatus
    {
        New,
        Confirmed,
        Pending, Cancelled, Completed
    }

    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int PharmacyId { get; set; }

        [Required]
        [StringLength(100)]
        public string? CustomerFirstName { get; set; }

        [Required]
        [StringLength(100)]
        public string? CustomerLastName { get; set; }

        [Required]
        [StringLength(256)]
        public string? ShippingAddress { get; set; }

        [Required]
        [StringLength(50)]
        public string? PhoneNumber { get; set; }

        [Required]
        public double TotalAmount { get; set; }

        [Required]
        public DateTime? OrderDate { get; set; } = DateTime.Now;

        [Required]
        public OrderStatus Status { get; set; } = OrderStatus.New;

        // Navigation properties

        public virtual Pharmacy? Pharmacy { get; set; }
        public virtual ICollection<OrderItem>? OrderItems { get; set; }
    }
}