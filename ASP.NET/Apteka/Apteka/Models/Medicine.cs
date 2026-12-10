using System.ComponentModel.DataAnnotations;
using System.Data;

namespace Apteka.Models
{
    public class Medicine
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(256)]
        public string? Name { get; set; }


        [StringLength(1024)]
        public string? Description { get; set; }

        [Required]
        public int Price { get; set; }


        public bool IsAvailable { get; set; }

        [StringLength(256)]
        public string? Manufacturer { get; set; }

        // Nav:
        public virtual ICollection<PharmacyMedicine>? PharmacyMedicines { get; set; }
    }
}
