using Clinic.DataAccess.Repository.IRepository;
using Clinic.Models;
using Microsoft.Extensions.Logging;

namespace Clinic.DataAccess.Repository
{
    public class AppointmentRepository : Repository<Appointment>, IAppointmentRepository
    {
        public AppointmentRepository(ClinicDBContext context, ILogger logger) : base(context, logger)
        {
        }
    }
}
