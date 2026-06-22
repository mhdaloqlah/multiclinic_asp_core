using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Clinic.Models;

namespace Clinic.DataAccess
{
    public class ClinicDBContext : DbContext
    {
        public ClinicDBContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<ClinicInfo> Clinics { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Designation> Designations { get; set; }
        public DbSet<Rights> Rights { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Consultation> Consultations { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<AdminAccount> AdminAccounts { get; set; }
        public DbSet<Country> Countries { get; set; }
       
        public DbSet<Patient> Patients { get; set; }

        public DbSet<DoctorSettings> DoctorSettings { get; set; }

        public DbSet<Room> Rooms { get; set; }
    }

}

