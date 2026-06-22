using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Models
{
    [Index(nameof(Email),IsUnique =true), Index(nameof(Username),IsUnique =true)]
    public class AdminAccount
    {
        [Key]
        public int adminId { get; set; }
        [Display(Name = "Complete Name")]
        [StringLength(100)]
        public string Complete_name { get; set; } = null!;
        [StringLength(50)]
        public string Email { get; set; } = null!;
        [StringLength(50)]
        public string Contact { get; set; } = null!;
        [StringLength(50)]
        public string Username { get; set; } = null!;
        [StringLength(50)]
        public string Password { get; set; } = null!;
        public string? Photo { get; set; }
        [NotMapped]
        public virtual IFormFile ImageFile { get; set; }
    }
}
