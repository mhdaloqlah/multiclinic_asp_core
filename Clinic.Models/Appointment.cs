using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design.Serialization;


namespace Clinic.Models
{
    public class Appointment
    {

        public Appointment()
        {
            Treatments = new HashSet<Treatment>();
        }
        [Key]
        public int AppointmentId { get; set; }
             
        [Display(Name ="Patient")]
        public int PatientId { get; set; }
        [Display(Name ="Doctor")]
        public int UserId { get; set; }
        [Display(Name ="Service")]
        public int ServiceId { get; set; }
        [Display(Name="Reserved By")]
        public int UserWhoReserveId { get; set; }
        public int ClinicId { get; set; }
        [Display(Name ="In/Out")]
        [StringLength(50)]
        public string InOut { get; set; }
        public int RoomId { get; set; }
        [Display(Name ="Date")]
        [DisplayFormat(ApplyFormatInEditMode =true,DataFormatString ="{0:yyyy-MM-dd}")]
        public DateTime DateAppointment { get; set; }
        public float timeFrom { get; set; }
        public float timeTo { get; set; }
        [DisplayFormat(DataFormatString ="{0:HH:mm}")]
        public DateTime dateTimeFrom { get; set; }
        public DateTime dateTimeTo { get; set; }
        [Display(Name ="Type")]
        [StringLength(50)]
        public string AppointmentType { get; set; }
        [Display(Name ="Emergency Type")]
        [StringLength(50)]
        public string EmergencyType { get; set; }
        public int Ellegibilty { get; set; }
        [StringLength(200)]
        public string Status { get; set; }
        [Display(Name = "Reason For Vistiting")]
        [StringLength(500)]
        public string? ReasonForVisiting { get; set; }
        public bool AppointmentStatus { get; set; }
        public float PriceMoney { get; set; }
        [StringLength(200)]
        public string? InsuranceNumber { get; set; } = null!;
        public virtual User User { get; set; } = null!;

        public virtual Patient Patient { get; set; } = null!;

        public virtual Service Service { get; set; } = null!;

        public virtual Room Room { get; set; } = null!;
        public virtual ICollection<Treatment> Treatments { get; set; }

    }
}
