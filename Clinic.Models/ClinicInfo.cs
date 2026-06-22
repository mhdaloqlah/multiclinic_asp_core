using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Models
{
    [Index(nameof(ClinicName),IsUnique =true)]
    public partial class ClinicInfo
    {
        public ClinicInfo()
        {
            Services = new HashSet<Service>();
            Departments = new HashSet<Department>();
            Designations = new HashSet<Designation>();
            Rooms = new HashSet<Room>();
        }

        [Key]
        public int ClinicId { get; set; }
        [Display(Name = "Clinic Name")]
        [StringLength(200)]
        public string ClinicName { get; set; } = null!;
        [Display(Name = "Owner Name")]
        [StringLength(100)]
        public string? OwnerName { get; set; }
        [Display(Name = "Clinic Permit")]
        [StringLength(50)]
        public string? ClinicPermit { get; set; }
        [Display(Name = "Complete Address")]
        public string? CompleteAddress { get; set; }
        [StringLength(20)]
        public string? Latitude { get; set; }
        [StringLength(20)]

        public string? Longitude { get; set; }
        [StringLength(50)]
        public string? Email { get; set; }
        [StringLength(25)]
        public string? Phone1 { get; set; }
        [StringLength(25)]
        public string? Phone2 { get; set; }
        public bool Status { get; set; }
        public string ClinicPhoto { get; set; } = null!;
        [NotMapped]
        public virtual IFormFile? ImageFile { get; set; }
        public virtual ICollection<Service> Services { get; set; }
        public virtual ICollection<Department> Departments { get; set; }
        public virtual ICollection<Designation> Designations { get; set; }

        public virtual ICollection<Room> Rooms { get; set; }
    }
}
