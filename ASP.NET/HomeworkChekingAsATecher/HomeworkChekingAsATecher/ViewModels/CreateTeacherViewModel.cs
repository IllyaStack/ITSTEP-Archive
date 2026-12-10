using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HomeworkChekingAsATecher.ViewModels
{
    public class CreateTeacherViewModel
    {

        [Required]
        [Display(Name = "Предмет:")]
        public int CategoryId { get; set; }
        public List<SelectListItem>? Categories { get; set; }

        [Required]
        [Display(Name = "Користувач:")]
        public string UserId { get; set; } = null!;
        public List<SelectListItem>? Users { get; set; }
    }
}
