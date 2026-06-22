using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace Clinic.Models
{
    public partial class Designation
    {
        public Designation()
        {
            Rights = new HashSet<Rights>();
            Users = new HashSet<User>();
        }

        [Key]
        public int DesignationId { get; set; }
        [Display(Name ="Designation Name")]
        [StringLength(100)]
        public string DesignationName { get; set; } = null!;
        public bool Status { get; set; }
        public int ClinicId { get; set; }
        public virtual ClinicInfo Clinic { get; set; }

        public virtual ICollection<Rights> Rights { get; set; }
        public virtual ICollection<User> Users { get; set; }


    }
}
