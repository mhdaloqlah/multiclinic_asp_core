using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Models
{
    [Index(nameof(Email), IsUnique = true), Index(nameof(Username), IsUnique = true)]
    public class User
    {

        public User()
        {
            DoctorSettings = new HashSet<DoctorSettings>();
            Appointments = new HashSet<Appointment>();
        }
        [Key]
        [Display(Name = "Doctor ID")]
        public int UserId { get; set; }
        [Display(Name ="Department")]
        public int DepartmentId { get; set; }
        [Display(Name ="Designation")]
        public int? DesignationId { get; set; }
        [Display(Name = "First Name")]
        [StringLength(50)]
        public string FirstName { get; set; } = null!;
        [Display(Name = "Middle Name")]
        [StringLength(50)]
        public string? MiddleName { get; set; }
        [Display(Name = "Last Name")]
        [StringLength(50)]
        public string LastName { get; set; } = null!;
        [Display(Name = "Birth Date")]
        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        public DateTime? BirthDate { get; set; }
        [StringLength(10)]
        public string Gender { get; set; } = null!;
        [StringLength(50)]
        public string? Nationality { get; set; }
        [Display(Name = "Identity No.")]
        [StringLength(50)]
        public string? Proof_of_identity { get; set; }
        [StringLength(50)]
        public string? Specialization { get; set; } = null!;

        public bool IsDoctor { get; set; }
        [Display(Name = "Complete Address")]
        [StringLength(250)]
        public string? CompleteAddress { get; set; }
        [Display(Name = "Contact No 1")]
        [StringLength(50)]
        public string ContactNumber1 { get; set; } = null!;
        [Display(Name = "Contact No 2")]
        [StringLength(50)]
        public string? ContactNumber2 { get; set; } = null!;
        [StringLength(50)]
        public string Email { get; set; }
        [StringLength(50)]
        public string Username { get; set; } 
        [StringLength(50)]
        public string Password { get; set; } 
        public bool Status { get; set; }
        public string? Photo { get; set; }
        [NotMapped]
        public virtual IFormFile? ImageFile { get; set; }
        public string? PhotoSignture { get; set; }
        [NotMapped]
        public virtual IFormFile? ImageFileSignture { get; set; }
        [NotMapped]
        public string FullName
        {
            get { return FirstName + " " + LastName; }
        }
        public virtual Department Department { get; set; } = null!;
        public virtual Designation Designation { get; set; } = null!;

        public virtual ICollection<Appointment> Appointments { get; set; }

        public virtual ICollection<DoctorSettings> DoctorSettings { get; set; }
    }
}
