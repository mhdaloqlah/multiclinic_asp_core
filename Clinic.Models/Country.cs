using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Models
{
    [Index(nameof(Code), IsUnique =true)]
    public partial class Country
    {
        public Country()
        {
            Patients = new HashSet<Patient>();
        }

        [Key]
        public int CountryId { get; set; }
        [StringLength(10)]
        public string Code { get; set; } = null!;
        [StringLength(10)]

        public string NatCode { get; set; } = null!;
        [StringLength(50)]

        public string Edesc { get; set; } = null!;
        [StringLength(50)]

        public string Adesc { get; set; } = null!;
        [StringLength(50)]

        public string EnatDesc { get; set; } = null!;
        [StringLength(50)]

        public string AnatDesc { get; set; } = null!;
        [StringLength(10)]

        public string Gmt { get; set; } = null!;
        [StringLength(10)]

        public string Isocode { get; set; } = null!;
        [StringLength(10)]

        public string TelecomCode { get; set; } = null!;
        [StringLength(10)]

        public string VoiceFile { get; set; } = null!;

        public bool Enabled { get; set; }

        public virtual ICollection<Patient> Patients { get; set; }
    }
}
