using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Clinic.Models;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Models
{
    public partial class Department
    {
        public Department()
        {
            Users = new HashSet<User>();
        }

        [Key]
        public int DepartmentId { get; set; }
        [Display(Name ="Department Name")]
        [StringLength(50)]
        public string DeptName { get; set; } = null!;
        [Display(Name="Department Code")]
        [StringLength(10)]
        public string? DeptNum { get; set; }
        public bool Status { get; set; }
        [StringLength(200)]
        public string? Notes { get; set; }
        public int ClinicId { get; set; }
        public virtual ClinicInfo Clinic { get; set; }
        public virtual ICollection<User> Users { get; set; }

    }
}
