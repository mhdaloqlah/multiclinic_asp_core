using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Clinic.Models;


namespace Clinic.Models
{
    public partial class Patient
    {
        public Patient()
        {
            Reservations = new HashSet<Appointment>();
        }

        [Key]
        public int PatientId { get; set; }
        [Display(Name = "First Name")]
        [StringLength(50)]
        public string FirstName { get; set; } = null!;
        [Display(Name = "Middle Name")]
        [StringLength(50)]
        public string? MiddleName { get; set; } 
        [Display(Name = "Last Name")]
        [StringLength(50)]
        public string LastEname { get; set; } = null!;
        [Display(Name = "Birth Date")]
        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        public DateTime? BirthDate { get; set; }
        [StringLength(10)]
        public string Gender { get; set; }
        [StringLength(50)]
        public string Nationality { get; set; }=null!;
        [Display(Name = "Identity No.")]
        [StringLength(50)]
        public string? Proof_of_identity { get; set; } 
        
        [Display(Name = "Complete Address")]
        [StringLength(250)]
        public string? CompleteAddress { get; set; }
        [Display(Name = "Contact No 1")]
        [StringLength(50)]
        public string? ContactNumber1 { get; set; } 
        [Display(Name = "Contact No 2")]
        [StringLength(50)]
        public string? ContactNumber2 { get; set; }
        [StringLength(50)]
        public string? Email { get; set; }
        [StringLength(50)]
        public string? InsuranceNumber { get; set; }
		[StringLength(50)]
		public string? InsuranceCompany { get; set; }
		public bool Status { get; set; }

        [NotMapped]
        public string FullName
        {
            get { return FirstName + " " + LastEname; }
        }
        public virtual Country? NationalityNavigation { get; set; }
        public virtual ICollection<Appointment> Reservations { get; set; }
    }
}
