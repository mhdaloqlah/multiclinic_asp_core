using System.ComponentModel.DataAnnotations;
namespace Clinic.Models
{
    public class Treatment
    {
        public Treatment()
        {

        }
        [Key]
        public int TreatmentId { get; set; }
        public string TreatmentDesc { get; set; }
        public string TreetmentText { get; set; }
        public int AppointmentId { get; set; }
        public int patientId { get; set; }
        public virtual Appointment Appointment { get; set; }
    }
}
