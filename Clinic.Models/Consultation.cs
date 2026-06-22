using System.ComponentModel.DataAnnotations;

using System.ComponentModel.DataAnnotations.Schema;

namespace Clinic.Models
{
    public class Consultation
    {
        [Key]
        public int ConsultationId { get; set; }
        [Display(Name = "Appointment Code")]
        [StringLength(15)]
        public string appointment_code { get; set; } = null!;
        [StringLength(100)]
        public string Diagnosis { get; set; } = null!;
        [StringLength(100)]
        public string Treatment { get; set; } = null!;
        [Display(Name = "Upload Prescription")]
        public string Upload_Prescription { get; set; } = null!;
        [Display(Name = "Date Of Consultation")]
        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        public DateTime Date_of_consultation { get; set; }
    }
}
