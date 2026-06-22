using System.ComponentModel.DataAnnotations;
namespace Clinic.Models
{
    public partial class Service
    {
        public Service()
        {
            Reservations = new HashSet<Appointment>();
        }
        [Key]
        public int ServiceId { get; set; }
        [Display(Name ="Clinic")]
        public int ClinicId { get; set; }
       
        [Display(Name ="Service Name")]
        [StringLength(100)]
        public string ServiceName { get; set; } = null!;
        [Display(Name ="Description")]
        [StringLength(200)]
        public string? ServiceDescription { get; set; }
        public float Amount { get; set; }
        public bool Status { get; set; }
        public virtual ClinicInfo clinic { get; set; }
        public virtual ICollection<Appointment> Reservations { get; set; }

    }
}
