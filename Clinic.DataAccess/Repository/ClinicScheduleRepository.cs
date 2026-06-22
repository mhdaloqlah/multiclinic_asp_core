using Clinic.DataAccess.Repository.IRepository;
using Clinic.Models;
using Microsoft.Extensions.Logging;

namespace Clinic.DataAccess.Repository
{
    public class ClinicScheduleRepository : Repository<ClinicSchedule>, IClinicScheduleRepository
    {
        public ClinicScheduleRepository(ClinicDBContext context, ILogger logger) : base(context, logger)
        {
        }
    }
}
