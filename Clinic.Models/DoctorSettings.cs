using System.ComponentModel.DataAnnotations;


namespace Clinic.Models
{
    public class DoctorSettings
    {
        [Key]
        public int Id { get; set; }
        public string DayName { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int UserId { get; set; }
        public virtual User User { get; set; }

    }
}
