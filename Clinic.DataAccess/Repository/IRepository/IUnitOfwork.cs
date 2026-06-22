

namespace Clinic.DataAccess.Repository.IRepository
{
    public interface IUnitOfwork
    {
        ITreatmentRepository Treatments { get; }
        IRoomRepository Rooms { get; }
        IUserRepository Users { get; }
        IRightRepository Rights { get; }
        IdesignationRepository Designations { get; }

        IDepartmentRepository Departments { get; }


        ICountryRepository Countries { get; }

        IPatientRepository Patients { get; }

        IAdminAccountRepository AdminAccounts { get; }

        IClinicRepository Clinics { get; }
        IClinicScheduleRepository ClinicSchedules { get; }
        IServiceRepository Services { get; }
        IConsultationRepository Consultations { get; }
        IAppointmentRepository Appointments { get; }

        void SaveChangesAsync();
        void Dispose();
    }
}
