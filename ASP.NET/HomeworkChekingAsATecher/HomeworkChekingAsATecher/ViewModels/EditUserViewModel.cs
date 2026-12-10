using System.ComponentModel.DataAnnotations;
using HomeworkChekingAsATecher.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HomeworkChekingAsATecher.ViewModels
{
    public class EditUserViewModel
    {
        public string? Id { get; set; }

        [MaxLength(100)]
        [Display(Name = "Пошта: ")]
        public string? Email { get; set; }

        [MaxLength(100)]
        [Display(Name = "Ім'я: ")]
        public string? FirstName { get; set; }

        [MaxLength(100)]
        [Display(Name = "Фамілія: ")]
        public string? LastName { get; set; }

        [Display(Name = "Предмет:")]
        public int? CategoryId { get; set; }

        // Список предметів для випадаючого списку
        public List<SelectListItem>? AvailableCategories { get; set; }
    }
}
