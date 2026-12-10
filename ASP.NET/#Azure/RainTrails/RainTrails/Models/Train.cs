using System.ComponentModel.DataAnnotations;

namespace RainTrails.Models
{
    public class Train
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        [Display(Name = "Назва Потягу: ")]
        public string? Name { get; set; }

        [Required]
        [Display(Name = "Номер Потягу: ")]
        public int? Number { get; set; }

        [Required]
        [MaxLength(150)]
        [Display(Name = "Перша Зупинка: ")]
        public string? FirstStation { get; set; }

        [Required]
        [MaxLength(50)]
        [Display(Name = "Друга Зупинка: ")]
        public string? LastStation { get; set; }

        [Required]
        [MaxLength(50)]
        [Display(Name = "Час Відходу: ")]
        public string? WhenGoes {  get; set; }

        [Required]
        [MaxLength(50)]
        [Display(Name = "Час приходу: ")]
        public string? WhenComes {  get; set; }

        //nav 
        public virtual ICollection<Ticket>? Tickets { get; set; }

    }
}
