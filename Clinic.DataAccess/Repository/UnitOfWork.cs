using Clinic.DataAccess.Repository.IRepository;

using Microsoft.Extensions.Logging;
namespace Clinic.DataAccess.Repository
{
    public class UnitOfWork : IUnitOfwork, IDisposable
    {
        private readonly ClinicDBContext _context;
        private readonly ILogger _logger;

        public ITreatmentRepository Treatments { get; private set; }
        public IRoomRepository Rooms { get; private set; }
        public IUserRepository Users { get; private set; }
        public IRightRepository Rights { get; private set; }
        public IdesignationRepository Designations { get; private set; }

        public IDepartmentRepository Departments { get; private set; }
        public IAdminAccountRepository AdminAccounts { get; private set; }
        public IClinicRepository Clinics { get; private set; }

        public IClinicScheduleRepository ClinicSchedules { get; private set; }
        public IServiceRepository Services { get; private set; }

        public IConsultationRepository Consultations { get; private set; }

        public ICountryRepository Countries { get; private set; }
        public IPatientRepository Patients { get; private set; }

        public IAppointmentRepository Appointments { get; private set; }


        public UnitOfWork(ClinicDBContext context, ILoggerFactory loggerFactory)
        {
            _context = context;
            _logger = loggerFactory.CreateLogger("logs");

            Treatments = new TreatmentRepository(_context, _logger);
            Rooms = new RoomRepository(_context, _logger);
            Users = new UserRepository(context, _logger);
            Rights = new RightsRepository(context, _logger);
            Designations = new DesignationRepository(context, _logger);
            Departments = new DepartmentRepository(context, _logger);
            AdminAccounts = new AdminAccountRepository(context, _logger);
            Patients = new PatientRepository(context, _logger);
            Clinics = new ClinicRepository(context, _logger);
            ClinicSchedules = new ClinicScheduleRepository(context, _logger);
            Services = new ServiceRepository(context, _logger);
            Consultations = new ConsultationRepository(context, _logger);
            Appointments = new AppointmentRepository(context, _logger);
            Countries = new CountryRepository(context, _logger);
        }

        public void SaveChangesAsync()
        {
            _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
