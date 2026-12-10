using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.Http.Headers;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using RainTrails.Models;

namespace RainTrails.Models
{
    public class CartItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name  = "Товар")]
        public int ProductId { get; set; }

        [Required]
        [Display(Name = "Користувач")]
        public string? ApplicationUserId { get; set; }

        // Navigation Propeties:
        [ForeignKey("TicketId")]
        public virtual Ticket? Ticket { get; set; }

        [ForeignKey("ApplicationUserId")]
        public virtual ApplicationUser? ApplicationUser { get; set; }    
    }
}
