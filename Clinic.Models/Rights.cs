using System.ComponentModel.DataAnnotations;
namespace Clinic.Models
{
    public class Rights
    {
        [Key]
        public int RightId { get; set; }
        [StringLength(50)]
        public string Screen { get; set; } = null!;
        public bool View { get; set; }
        public bool Edit { get; set; }
        public bool Delete { get; set; }
        public bool Add { get; set; }
        public bool Print { get; set; }
        public bool Detail { get; set; }
        public bool Export { get; set; }
        public int DesignationId { get; set; }
        public virtual Designation Designation { get; set; } = null!;
    }
}
