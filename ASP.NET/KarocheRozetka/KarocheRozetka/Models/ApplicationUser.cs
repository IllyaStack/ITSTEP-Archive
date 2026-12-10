using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace KarocheRozetka.Models
{
    public class ApplicationUser : IdentityUser
    {
        [MaxLength(100)]
        public string? FirstName { get; set; }

        [MaxLength(100)]
        public string? LastName { get; set; }

        // Nav:
        public virtual List<Order>? Orders { get; set; }
        public virtual List<CartItem>? CartItems { get; set; }
    }
}