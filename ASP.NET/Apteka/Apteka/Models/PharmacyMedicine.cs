using System.ComponentModel.DataAnnotations;
using System.Data;

namespace Apteka.Models
{
    public class PharmacyMedicine
    {
        public int MedicineId { get; set; }
        public int PharmacyId { get; set; }

        [Required]
        public int Quantity { get; set; }

        // Navigation properties
        public virtual Medicine? Medicine { get; set; }
        public virtual Pharmacy? Pharmacy { get; set; }
    }
}
