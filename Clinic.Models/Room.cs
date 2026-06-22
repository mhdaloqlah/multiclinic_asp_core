using System.ComponentModel.DataAnnotations;
namespace Clinic.Models
{
    public class Room
    {
        public Room()
        {
            Appointments = new HashSet<Appointment>();
        }

        [Key]
        public int RoomId { get; set; }
        [Display(Name ="Room No.")]
        [StringLength(50)]
        public string RoomName { get; set; }
        public int ClinicID { get; set; }
        public virtual ClinicInfo Clinic { get; set; } 
        public virtual ICollection<Appointment> Appointments { get; set; }
    }
}
