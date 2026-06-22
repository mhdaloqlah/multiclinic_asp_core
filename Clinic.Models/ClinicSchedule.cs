using System.ComponentModel.DataAnnotations;

using System.ComponentModel.DataAnnotations.Schema;

namespace Clinic.Models
{
    public partial class ClinicSchedule
    {
        public ClinicSchedule()
        {
            Reservations = new HashSet<Appointment>();
        }
        [Key]
        public int ScheduleId { get; set; }
        [Display(Name ="Clinic")]
        public int ClinicId { get; set; }
        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        public DateTime WorkDate { get; set; }
        [Display(Name ="Slot Available")]
        public int SlotAvailable { get; set; }

        public virtual ClinicInfo Clinic { get; set; } = null!;
        public virtual ICollection<Appointment> Reservations { get; set; }
    }
}
