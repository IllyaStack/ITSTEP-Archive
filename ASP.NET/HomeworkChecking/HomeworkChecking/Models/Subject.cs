using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace HomeworkChecking.Models
{
    public class Subject
    {
        [Key]
        int Id { get; set; }

        [Required]
        [Display(Name = "Назва предмету:")]
        string? Name { get; set; }


    }
}
