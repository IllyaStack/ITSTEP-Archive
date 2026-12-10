using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace HomeworkChekingAsATecher.Models
{
    public class ApplicationUsers : IdentityUser
    {
        [MaxLength(100)]
        [Display(Name = "Ім'я: ")]
        public string? FirstName { get; set; }

        [MaxLength(100)]
        [Display(Name = "Фамілія: ")]
        public string? LastName { get; set; }

        [Display(Name = "Предмет: ")]
        public int? CategoryId { get; set; }
        public virtual Category? Category { get; set; }
    }
}
