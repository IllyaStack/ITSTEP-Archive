using System.ComponentModel.DataAnnotations;
using System.Data;

namespace Apteka.Models
{
    public class Pharmacy
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(256)]
        public string? Name { get; set; }

        [Required]
        [StringLength(512)]
        public string? Address { get; set; }

        [StringLength(50)]
        public string? Phone { get; set; }

        // Nav: 
        public virtual ICollection<PharmacyMedicine>? PharmacyMedicines { get; set; }
        public virtual ICollection<Order>? Orders { get; set; }
    }
}
